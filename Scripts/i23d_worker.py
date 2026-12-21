#!/usr/bin/env python3
"""CLI-воркер пакетной генерации 3D-ассетов по фото/скриншоту (Фаза 3, T-125).

Использование:
    python Scripts/i23d_worker.py --spec path/to/i23d_spec.json [--report path/to/i23d_report.json]
                                  [--comfy-url http://127.0.0.1:8188]
                                  [--gradio-url http://127.0.0.1:7861]
                                  [--workflow comfyui_image_to_3d_workflow.json]
                                  [--model hunyuan3d-dit-v2-0-fp16.safetensors]
                                  [--timeout 1800] [--dry-run]

Принципы:
- Только stdlib Python 3 (без жёстких зависимостей от тяжёлых ML-пакетов в оркестраторе).
- Строго двухфазная дисциплина: отказывается запускать генерацию, если spec.status != "approved"
  (кроме режима --dry-run).
- Облачный бэкенд запрещён, если spec.allowCloudBackend != true.
- Пакетный прогон ВСЕХ seeds за один запуск воркера (без пинг-понга с LLM в VRAM).
- Эмитит JSON-строки heartbeat/progress в stdout и всегда записывает i23d_report.json.
"""

from __future__ import annotations

import argparse
import base64
import hashlib
import json
import mimetypes
import os
import socket
import ssl
import struct
import sys
import time
import urllib.error
import urllib.parse
import urllib.request
import uuid
from datetime import datetime, timezone
from pathlib import Path
from typing import Any

DEFAULT_COMFYUI_WORKFLOW = "comfyui_image_to_3d_workflow.json"
DEFAULT_COMFYUI_MODEL = "hunyuan3d-dit-v2-0-fp16.safetensors"


def resolve_workflow_path(raw_workflow: str, scripts_dir: Path | None = None) -> Path:
    base_dir = scripts_dir or Path(__file__).resolve().parent
    candidate_str = (raw_workflow or "").strip() or DEFAULT_COMFYUI_WORKFLOW
    candidate = Path(candidate_str)
    if candidate.is_file():
        return candidate.resolve()
    in_scripts = base_dir / candidate_str
    if in_scripts.is_file():
        return in_scripts.resolve()
    if not candidate_str.lower().endswith(".json"):
        in_scripts_json = base_dir / f"{candidate_str}.json"
        if in_scripts_json.is_file():
            return in_scripts_json.resolve()
    if not candidate.is_absolute():
        return in_scripts.resolve()
    return candidate.resolve()


def resolve_effective_model(raw_model: str | None) -> str:
    cleaned = (raw_model or "").strip()
    return cleaned if cleaned else DEFAULT_COMFYUI_MODEL


def utc_now_iso() -> str:
    return datetime.now(timezone.utc).isoformat()


def format_elapsed(seconds: float) -> str:
    total = max(0, int(round(seconds)))
    mins, secs = divmod(total, 60)
    hrs, mins = divmod(mins, 60)
    if hrs > 0:
        return f"{hrs}ч {mins:02d}м {secs:02d}с"
    if mins > 0:
        return f"{mins}м {secs:02d}с"
    return f"{secs}с"


def emit_progress(
    phase: str,
    percent: float,
    message: str,
    seed: int | None = None,
    *,
    seed_index: int | None = None,
    seed_total: int | None = None,
    node_id: str | None = None,
    node_name: str | None = None,
    step: int | None = None,
    max_steps: int | None = None,
    elapsed_seconds: float | None = None,
) -> None:
    payload: dict[str, Any] = {
        "type": "progress",
        "phase": phase,
        "progress": round(max(0.0, min(100.0, percent)), 1),
        "message": message,
        "timestampUtc": utc_now_iso(),
    }
    if seed is not None:
        payload["seed"] = seed
    if seed_index is not None:
        payload["seedIndex"] = seed_index
    if seed_total is not None:
        payload["seedTotal"] = seed_total
    if node_id:
        payload["nodeId"] = node_id
    if node_name:
        payload["nodeName"] = node_name
    if step is not None:
        payload["step"] = int(step)
    if max_steps is not None:
        payload["maxSteps"] = int(max_steps)
    if elapsed_seconds is not None:
        payload["elapsedSeconds"] = round(max(0.0, float(elapsed_seconds)), 1)
    print(json.dumps(payload, ensure_ascii=False), flush=True)


def compute_sha256(path: Path) -> str:
    if not path.is_file():
        return ""
    h = hashlib.sha256()
    with path.open("rb") as fh:
        for chunk in iter(lambda: fh.read(65536), b""):
            h.update(chunk)
    return h.hexdigest()


def write_json(path: Path, data: dict[str, Any]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")


def http_get_json(url: str, timeout: float = 5.0) -> tuple[bool, Any, str]:
    req = urllib.request.Request(url, headers={"Accept": "application/json", "User-Agent": "Universal3DHub-i23d"})
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            raw = resp.read().decode("utf-8", errors="replace")
            return True, json.loads(raw) if raw.strip() else {}, ""
    except urllib.error.HTTPError as exc:
        return False, None, f"HTTP {exc.code}: {exc.reason}"
    except Exception as exc:  # noqa: BLE001
        return False, None, str(exc)


def http_post_json(url: str, body: dict[str, Any], timeout: float = 30.0) -> tuple[bool, Any, str]:
    data = json.dumps(body).encode("utf-8")
    req = urllib.request.Request(
        url,
        data=data,
        method="POST",
        headers={"Content-Type": "application/json", "Accept": "application/json", "User-Agent": "Universal3DHub-i23d"},
    )
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            raw = resp.read().decode("utf-8", errors="replace")
            return True, json.loads(raw) if raw.strip() else {}, ""
    except urllib.error.HTTPError as exc:
        detail = ""
        try:
            detail = exc.read().decode("utf-8", errors="replace")[:400]
        except Exception:  # noqa: BLE001
            pass
        return False, None, f"HTTP {exc.code}: {exc.reason} {detail}".strip()
    except Exception as exc:  # noqa: BLE001
        return False, None, str(exc)


def free_comfyui_vram(base_url: str, timeout: float = 10.0) -> tuple[bool, str]:
    url = f"{base_url.rstrip('/')}/free"
    ok, _resp, err = http_post_json(
        url,
        {"unload_models": True, "free_memory": True},
        timeout=timeout,
    )
    return ok, err


def upload_image_comfyui(base_url: str, image_path: Path, timeout: float = 30.0) -> tuple[bool, str, str]:
    boundary = f"----U3DHBoundary{int(time.time() * 1000)}"
    mime_type = mimetypes.guess_type(str(image_path))[0] or "image/png"
    file_bytes = image_path.read_bytes()

    parts = [
        f"--{boundary}\r\n".encode("utf-8"),
        f'Content-Disposition: form-data; name="image"; filename="{image_path.name}"\r\n'.encode("utf-8"),
        f"Content-Type: {mime_type}\r\n\r\n".encode("utf-8"),
        file_bytes,
        b"\r\n",
        f"--{boundary}\r\n".encode("utf-8"),
        b'Content-Disposition: form-data; name="overwrite"\r\n\r\ntrue\r\n',
        f"--{boundary}--\r\n".encode("utf-8"),
    ]
    payload = b"".join(parts)
    url = base_url.rstrip("/") + "/upload/image"
    req = urllib.request.Request(
        url,
        data=payload,
        method="POST",
        headers={"Content-Type": f"multipart/form-data; boundary={boundary}", "User-Agent": "Universal3DHub-i23d"},
    )
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            data = json.loads(resp.read().decode("utf-8", errors="replace"))
            name = data.get("name") or image_path.name
            subfolder = data.get("subfolder") or ""
            return True, f"{subfolder}/{name}".lstrip("/"), ""
    except Exception as exc:  # noqa: BLE001
        return False, "", str(exc)


def extract_comfy_node_names(raw_workflow: Any) -> dict[str, str]:
    names: dict[str, str] = {}
    if not isinstance(raw_workflow, dict):
        return names
    for node_id, node_def in raw_workflow.items():
        if not isinstance(node_def, dict):
            continue
        meta = node_def.get("_meta")
        title = ""
        if isinstance(meta, dict):
            title = str(meta.get("title") or "").strip()
        class_type = str(node_def.get("class_type") or "").strip()
        label = title or class_type
        if label:
            names[str(node_id)] = label
    return names


def substitute_workflow_tokens(obj: Any, tokens: dict[str, Any]) -> Any:
    if isinstance(obj, dict):
        return {k: substitute_workflow_tokens(v, tokens) for k, v in obj.items() if k != "_meta"}
    if isinstance(obj, list):
        return [substitute_workflow_tokens(v, tokens) for v in obj]
    if isinstance(obj, str):
        if obj in tokens:
            return tokens[obj]
        replaced = obj
        for tok, val in tokens.items():
            if tok in replaced:
                replaced = replaced.replace(tok, str(val))
        return replaced
    return obj


class ComfyWsClient:
    """Минимальный RFC 6455 WebSocket-клиент на stdlib для чтения прогресса ComfyUI (/ws)."""

    def __init__(self, sock: socket.socket, initial_buf: bytes = b"") -> None:
        self._sock = sock
        self._buf = bytearray(initial_buf)
        self._frag_buf = bytearray()
        self._frag_opcode: int | None = None
        self.closed = False

    @classmethod
    def connect(cls, base_url: str, client_id: str, timeout: float = 3.0) -> "ComfyWsClient | None":
        try:
            parsed = urllib.parse.urlparse(base_url.strip())
            scheme = parsed.scheme.lower()
            host = parsed.hostname
            if not host:
                return None
            use_tls = scheme in ("https", "wss")
            port = parsed.port or (443 if use_tls else 80)
            base_path = parsed.path.rstrip("/")
            ws_path = f"{base_path}/ws?{urllib.parse.urlencode({'clientId': client_id})}"

            raw_sock = socket.create_connection((host, port), timeout=timeout)
            sock: socket.socket
            if use_tls:
                ctx = ssl.create_default_context()
                sock = ctx.wrap_socket(raw_sock, server_hostname=host)
            else:
                sock = raw_sock
            sock.settimeout(timeout)

            nonce = base64.b64encode(os.urandom(16)).decode("ascii")
            host_header = f"{host}:{port}" if parsed.port else host
            req_lines = [
                f"GET {ws_path} HTTP/1.1",
                f"Host: {host_header}",
                "Upgrade: websocket",
                "Connection: Upgrade",
                f"Sec-WebSocket-Key: {nonce}",
                "Sec-WebSocket-Version: 13",
                "User-Agent: Universal3DHub-i23d",
                "",
                "",
            ]
            sock.sendall("\r\n".join(req_lines).encode("ascii"))

            buf = bytearray()
            while b"\r\n\r\n" not in buf:
                chunk = sock.recv(4096)
                if not chunk:
                    sock.close()
                    return None
                buf.extend(chunk)
                if len(buf) > 32768:
                    sock.close()
                    return None

            header_end = buf.index(b"\r\n\r\n")
            header_text = buf[:header_end].decode("latin-1", errors="replace")
            remainder = bytes(buf[header_end + 4:])
            status_line = header_text.split("\r\n", 1)[0]
            if " 101 " not in status_line and not status_line.endswith(" 101"):
                sock.close()
                return None

            return cls(sock, remainder)
        except Exception:  # noqa: BLE001
            return None

    def close(self) -> None:
        if self.closed:
            return
        self.closed = True
        try:
            self._send_masked_frame(0x8, b"")
        except Exception:  # noqa: BLE001
            pass
        try:
            self._sock.close()
        except Exception:  # noqa: BLE001
            pass

    def _send_masked_frame(self, opcode: int, payload: bytes) -> None:
        mask_key = os.urandom(4)
        length = len(payload)
        header = bytearray([0x80 | (opcode & 0x0F)])
        if length < 126:
            header.append(0x80 | length)
        elif length <= 0xFFFF:
            header.append(0x80 | 126)
            header.extend(struct.pack("!H", length))
        else:
            header.append(0x80 | 127)
            header.extend(struct.pack("!Q", length))
        header.extend(mask_key)
        masked = bytes(b ^ mask_key[i % 4] for i, b in enumerate(payload))
        self._sock.sendall(bytes(header) + masked)

    def _try_pop_frame(self) -> tuple[bool, int, bytes] | None:
        if len(self._buf) < 2:
            return None
        b0 = self._buf[0]
        b1 = self._buf[1]
        fin = (b0 & 0x80) != 0
        opcode = b0 & 0x0F
        masked = (b1 & 0x80) != 0
        length = b1 & 0x7F
        offset = 2

        if length == 126:
            if len(self._buf) < offset + 2:
                return None
            length = struct.unpack("!H", self._buf[offset:offset + 2])[0]
            offset += 2
        elif length == 127:
            if len(self._buf) < offset + 8:
                return None
            length = struct.unpack("!Q", self._buf[offset:offset + 8])[0]
            offset += 8

        mask_key = b""
        if masked:
            if len(self._buf) < offset + 4:
                return None
            mask_key = bytes(self._buf[offset:offset + 4])
            offset += 4

        if len(self._buf) < offset + length:
            return None

        payload = bytes(self._buf[offset:offset + length])
        del self._buf[:offset + length]
        if masked and mask_key:
            payload = bytes(b ^ mask_key[i % 4] for i, b in enumerate(payload))
        return fin, opcode, payload

    def recv_json(self, timeout: float = 0.35) -> dict[str, Any] | None:
        if self.closed:
            return None
        self._sock.settimeout(max(0.05, timeout))
        deadline = time.monotonic() + max(0.05, timeout)
        while True:
            frame = self._try_pop_frame()
            if frame is None:
                if time.monotonic() >= deadline and len(self._buf) == 0:
                    return None
                try:
                    chunk = self._sock.recv(8192)
                except (socket.timeout, TimeoutError, BlockingIOError):
                    return None
                except Exception:  # noqa: BLE001
                    self.closed = True
                    return None
                if not chunk:
                    self.closed = True
                    return None
                self._buf.extend(chunk)
                continue

            fin, opcode, payload = frame
            if opcode == 0x8:  # close
                self.closed = True
                return None
            if opcode == 0x9:  # ping -> pong
                try:
                    self._send_masked_frame(0xA, payload[:125])
                except Exception:  # noqa: BLE001
                    pass
                continue
            if opcode == 0xA:  # pong
                continue
            if opcode == 0x2:  # binary preview frame — пропускаем
                continue

            if opcode in (0x1, 0x0):
                if opcode == 0x1 and not fin:
                    self._frag_opcode = 0x1
                    self._frag_buf = bytearray(payload)
                    continue
                if opcode == 0x0:
                    if self._frag_opcode is None:
                        continue
                    self._frag_buf.extend(payload)
                    if not fin:
                        continue
                    payload = bytes(self._frag_buf)
                    self._frag_buf.clear()
                    self._frag_opcode = None

                try:
                    obj = json.loads(payload.decode("utf-8", errors="replace"))
                    if isinstance(obj, dict):
                        return obj
                except Exception:  # noqa: BLE001
                    pass
                continue


MESH_EXTENSIONS = (".glb", ".gltf", ".obj", ".fbx")
IMAGE_EXTENSIONS = (".png", ".jpg", ".jpeg", ".webp")


def check_comfy_file_exists(
    base_url: str,
    filename: str,
    subfolder: str = "",
    file_type: str = "output",
    timeout: float = 10.0,
) -> bool:
    query = urllib.parse.urlencode({"filename": filename, "subfolder": subfolder, "type": file_type})
    url = f"{base_url.rstrip('/')}/view?{query}"
    req = urllib.request.Request(url, method="HEAD", headers={"User-Agent": "Universal3DHub-i23d"})
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            return 200 <= getattr(resp, "status", 200) < 300
    except urllib.error.HTTPError as exc:
        if exc.code in (405, 501):
            try:
                get_req = urllib.request.Request(url, method="GET", headers={"User-Agent": "Universal3DHub-i23d"})
                with urllib.request.urlopen(get_req, timeout=timeout) as resp:
                    return 200 <= getattr(resp, "status", 200) < 300
            except Exception:  # noqa: BLE001
                return False
        return False
    except Exception:  # noqa: BLE001
        return False


def download_comfy_file(base_url: str, filename: str, subfolder: str, file_type: str, target_path: Path, timeout: float = 60.0) -> bool:
    query = urllib.parse.urlencode({"filename": filename, "subfolder": subfolder, "type": file_type})
    url = f"{base_url.rstrip('/')}/view?{query}"
    try:
        with urllib.request.urlopen(url, timeout=timeout) as resp:
            payload = resp.read()
            if not payload:
                return False
            target_path.parent.mkdir(parents=True, exist_ok=True)
            target_path.write_bytes(payload)
            return True
    except Exception:  # noqa: BLE001
        return False


def _is_raw_mesh_name(filename: str) -> bool:
    stem = Path(filename).stem.lower()
    return "_raw" in stem or stem.endswith("raw")


def collect_comfy_history_refs(hist_outputs: Any) -> tuple[list[tuple[str, str, str]], list[tuple[str, str, str]]]:
    mesh_refs: list[tuple[str, str, str]] = []
    image_refs: list[tuple[str, str, str]] = []
    seen_meshes: set[tuple[str, str, str]] = set()
    seen_images: set[tuple[str, str, str]] = set()

    def _add_mesh(fname: str, subfolder: str, ftype: str) -> None:
        key = (fname, subfolder, ftype)
        if fname and key not in seen_meshes:
            seen_meshes.add(key)
            mesh_refs.append(key)

    def _add_image(fname: str, subfolder: str, ftype: str) -> None:
        key = (fname, subfolder, ftype)
        if fname and key not in seen_images:
            seen_images.add(key)
            image_refs.append(key)

    def _walk(node: Any) -> None:
        if isinstance(node, dict):
            if "filename" in node or "name" in node:
                fname = str(node.get("filename") or node.get("name") or "").strip()
                if fname:
                    sub = str(node.get("subfolder") or "").strip()
                    ftype = str(node.get("type") or "output").strip() or "output"
                    ext = Path(fname).suffix.lower()
                    if ext in MESH_EXTENSIONS:
                        _add_mesh(fname, sub, ftype)
                    elif ext in IMAGE_EXTENSIONS:
                        _add_image(fname, sub, ftype)
            for v in node.values():
                _walk(v)
        elif isinstance(node, list):
            for item in node:
                _walk(item)
        elif isinstance(node, str):
            norm = node.strip().replace("\\", "/")
            if norm and Path(norm).suffix.lower() in MESH_EXTENSIONS:
                if "/" in norm:
                    sub, fname = norm.rsplit("/", 1)
                else:
                    sub, fname = "", norm
                _add_mesh(fname, sub, "output")

    _walk(hist_outputs)
    mesh_refs.sort(key=lambda r: (1 if _is_raw_mesh_name(r[0]) else 0))
    return mesh_refs, image_refs


def extract_comfy_export_prefixes(prompt_graph: dict[str, Any], default_prefix: str) -> list[tuple[str, str]]:
    targets: list[tuple[str, str]] = []
    seen: set[tuple[str, str]] = set()

    def _add(prefix: str, ext: str) -> None:
        key = (prefix.strip(), ext.strip().lower())
        if key[0] and key not in seen:
            seen.add(key)
            targets.append(key)

    if isinstance(prompt_graph, dict):
        for node_def in prompt_graph.values():
            if not isinstance(node_def, dict):
                continue
            inputs = node_def.get("inputs")
            if not isinstance(inputs, dict):
                continue
            prefix = inputs.get("filename_prefix")
            if not isinstance(prefix, str) or not prefix.strip():
                continue
            class_type = str(node_def.get("class_type") or "").lower()
            raw_fmt = str(inputs.get("file_format") or inputs.get("format") or "glb").strip().lstrip(".").lower()
            ext = raw_fmt if f".{raw_fmt}" in MESH_EXTENSIONS else "glb"
            if ("file_format" in inputs and f".{raw_fmt}" in MESH_EXTENSIONS) or any(
                kw in class_type for kw in ("export", "save", "3d", "mesh", "glb")
            ):
                _add(prefix, ext)

    targets.sort(key=lambda pair: (1 if pair[0].lower().endswith("_raw") else 0))
    _add(default_prefix, "glb")
    _add(f"{default_prefix}_raw", "glb")
    return targets


def probe_and_download_comfy_mesh_by_prefix(
    base_url: str,
    prompt_graph: dict[str, Any],
    default_prefix: str,
    seed_dir: Path,
) -> str:
    for prefix, ext in extract_comfy_export_prefixes(prompt_graph, default_prefix):
        norm = prefix.replace("\\", "/").strip("/")
        if "/" in norm:
            subfolder, name_prefix = norm.rsplit("/", 1)
        else:
            subfolder, name_prefix = "", norm

        for fmt_pattern in (f"{name_prefix}_{{c:05d}}_.{ext}", f"{name_prefix}_{{c:05d}}.{ext}"):
            first_hit: int | None = None
            for c in range(1, 6):
                candidate_name = fmt_pattern.format(c=c)
                if check_comfy_file_exists(base_url, candidate_name, subfolder, "output"):
                    first_hit = c
                    break
            if first_hit is not None:
                last_hit = first_hit
                for c in range(first_hit + 1, first_hit + 51):
                    candidate_name = fmt_pattern.format(c=c)
                    if check_comfy_file_exists(base_url, candidate_name, subfolder, "output"):
                        last_hit = c
                    else:
                        break
                latest_name = fmt_pattern.format(c=last_hit)
                target = seed_dir / Path(latest_name).name
                if download_comfy_file(base_url, latest_name, subfolder, "output", target):
                    return str(target)

        for exact_name in (f"{name_prefix}.{ext}", f"hy3dtemp_.{ext}"):
            if check_comfy_file_exists(base_url, exact_name, subfolder, "output"):
                target = seed_dir / Path(exact_name).name
                if download_comfy_file(base_url, exact_name, subfolder, "output", target):
                    return str(target)

    return ""


def resolve_effective_seeds(spec: dict[str, Any]) -> list[int]:
    for comp in spec.get("components") or []:
        if str(comp.get("part", "")).lower() == "mesh" and comp.get("enabled", True):
            comp_seeds = comp.get("seeds") or []
            if comp_seeds:
                return [int(s) for s in comp_seeds]
    raw = spec.get("seeds") or []
    if raw:
        return [int(s) for s in raw]
    return [101, 202, 303] if str(spec.get("quality", "draft")).lower() == "best" else [101]


def resolve_rig_source(spec: dict[str, Any]) -> str:
    for comp in spec.get("components") or []:
        if str(comp.get("part", "")).lower() == "rig":
            if not comp.get("enabled", False):
                return "not_required"
            return str(comp.get("source") or "blender_rigging")
    return "not_required"


def build_provenance(
    spec: dict[str, Any],
    backend_kind: str,
    model_name: str,
    model_license: str,
    selected_seed: int,
    ref_sha256: str,
    notes: str = "",
) -> dict[str, Any]:
    ref = spec.get("reference") or {}
    return {
        "backendModel": model_name,
        "backendKind": backend_kind,
        "license": model_license,
        "seed": int(selected_seed),
        "referenceImagePath": str(ref.get("imagePath") or ""),
        "referenceSha256": ref_sha256,
        "generatedAtUtc": utc_now_iso(),
        "quality": str(spec.get("quality") or "draft").lower(),
        "mode": str(spec.get("mode") or "FullMeshAndPbr"),
        "assetKind": str(spec.get("assetKind") or "StaticProp"),
        "exportTarget": str(spec.get("exportTarget") or "Blender"),
        "isStaticPropOutput": True,
        "rigSource": resolve_rig_source(spec),
        "notes": notes,
    }


def make_base_report(spec: dict[str, Any]) -> dict[str, Any]:
    return {
        "schemaVersion": 1,
        "specId": str(spec.get("specId") or ""),
        "jobId": str(spec.get("jobId") or ""),
        "ok": False,
        "error": "",
        "backendUsed": "",
        "modelName": "",
        "modelLicense": "",
        "quality": str(spec.get("quality") or "draft").lower(),
        "selectedSeed": None,
        "selectedMeshPath": "",
        "candidates": [],
        "generatedTextures": {},
        "warnings": [],
        "totalElapsedSeconds": 0.0,
        "completedAtUtc": utc_now_iso(),
        "provenance": None,
    }


def validate_spec_for_execution(spec: dict[str, Any], dry_run: bool) -> list[str]:
    errs: list[str] = []
    status = str(spec.get("status") or "").lower()
    if not dry_run and status != "approved":
        errs.append(
            f"Спека имеет статус '{status}', ожидается 'approved'. Подтвердите план перед запуском воркера."
        )
    backend = str(spec.get("backend") or "auto").lower()
    if backend == "cloud_api" and not bool(spec.get("allowCloudBackend", False)):
        errs.append("Облачный бэкенд запрещён без явного разрешения (allowCloudBackend = true).")

    for comp in spec.get("components") or []:
        if str(comp.get("part", "")).lower() == "rig" and comp.get("enabled", False):
            src = str(comp.get("source") or "").strip().lower()
            if src == "i23d_worker":
                errs.append(
                    "Воркер image-to-3D не создаёт риг напрямую: укажите честный источник для rig (blender_rigging / fit_clothing_layers)."
                )
    return errs


def check_comfyui_history(base_url: str, prompt_id: str) -> tuple[bool, dict[str, Any] | None, str]:
    ok_h, h_resp, _ = http_get_json(f"{base_url.rstrip('/')}/history/{prompt_id}", timeout=10.0)
    if not ok_h or not isinstance(h_resp, dict) or prompt_id not in h_resp:
        return False, None, ""
    entry = h_resp[prompt_id] or {}
    status_info = entry.get("status") if isinstance(entry.get("status"), dict) else {}
    if str(status_info.get("status_str") or "").lower() == "error":
        comfy_exec_error = ""
        for msg in status_info.get("messages") or []:
            if isinstance(msg, (list, tuple)) and len(msg) >= 2 and msg[0] == "execution_error" and isinstance(msg[1], dict):
                node_type = msg[1].get("node_type") or "node"
                exc_msg = str(msg[1].get("exception_message") or "").strip()
                comfy_exec_error = f"{node_type}: {exc_msg}" if exc_msg else str(node_type)
                break
        if not comfy_exec_error:
            comfy_exec_error = "ComfyUI вернул статус ошибки выполнения графа."
        return True, None, comfy_exec_error
    return True, (entry.get("outputs") or {}), ""


def check_comfyui_queue_hint(base_url: str, prompt_id: str) -> str:
    ok_q, q_resp, _ = http_get_json(f"{base_url.rstrip('/')}/queue", timeout=4.0)
    if not ok_q or not isinstance(q_resp, dict):
        return ""
    for item in q_resp.get("queue_running") or []:
        if isinstance(item, (list, tuple)) and len(item) >= 2 and str(item[1]) == prompt_id:
            return "выполняется в ComfyUI"
    pending = q_resp.get("queue_pending") or []
    for pos, item in enumerate(pending, start=1):
        if isinstance(item, (list, tuple)) and len(item) >= 2 and str(item[1]) == prompt_id:
            return f"в очереди (позиция {pos}/{len(pending)})"
    return ""


def run_comfyui_batch(
    spec: dict[str, Any],
    base_url: str,
    workflow_path: Path,
    output_dir: Path,
    seeds: list[int],
    ref_path: Path,
    deadline: float,
    model_name: str = DEFAULT_COMFYUI_MODEL,
) -> tuple[bool, list[dict[str, Any]], dict[str, str], list[str], str]:
    warnings: list[str] = []
    if not workflow_path.is_file():
        return False, [], {}, warnings, f"Не найден workflow ComfyUI: {workflow_path}"

    raw_workflow = json.loads(workflow_path.read_text(encoding="utf-8-sig"))
    node_names = extract_comfy_node_names(raw_workflow)

    emit_progress("comfyui_upload", 7.0, f"Загрузка референса {ref_path.name} в ComfyUI...")
    ok_up, uploaded_name, err_up = upload_image_comfyui(base_url, ref_path)
    if not ok_up:
        return False, [], {}, warnings, f"Не удалось загрузить референс в ComfyUI: {err_up}"

    asset_slug = "".join(ch if ch.isalnum() or ch in ("_", "-") else "_" for ch in str(spec.get("assetName") or "Asset"))
    quality = str(spec.get("quality") or "draft").lower()
    low_vram = bool(spec.get("lowVramMode", True))
    cpu_offload = bool(spec.get("cpuOffload", True))
    effective_model = resolve_effective_model(model_name)

    candidates: list[dict[str, Any]] = []
    generated_textures: dict[str, str] = {}
    client_id = uuid.uuid4().hex
    ws_client = ComfyWsClient.connect(base_url, client_id, timeout=3.0)
    seed_count = max(1, len(seeds))

    try:
        for idx, seed in enumerate(seeds):
            remaining = deadline - time.monotonic()
            if remaining <= 0:
                warnings.append(f"Таймаут достигнут перед seed={seed}.")
                break

            if ws_client is None or ws_client.closed:
                ws_client = ComfyWsClient.connect(base_url, client_id, timeout=3.0)

            seed_start = time.monotonic()
            seed_start_pct = 10.0 + (idx / seed_count) * 80.0
            seed_span_pct = 80.0 / seed_count
            emit_progress(
                "comfyui_seed",
                seed_start_pct,
                f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: постановка задачи...",
                seed=seed,
                seed_index=idx + 1,
                seed_total=seed_count,
                elapsed_seconds=0.0,
            )

            prompt_graph = substitute_workflow_tokens(
                raw_workflow,
                {
                    "__IMAGE__": uploaded_name,
                    "__SEED__": int(seed),
                    "__MODEL__": effective_model,
                    "__QUALITY__": quality,
                    "__LOW_VRAM__": low_vram,
                    "__CPU_OFFLOAD__": cpu_offload,
                    "__OUTPUT_PREFIX__": f"{asset_slug}_s{seed}",
                },
            )
            prompt_payload: dict[str, Any] = {"prompt": prompt_graph, "client_id": client_id}
            ok_p, p_resp, err_p = http_post_json(f"{base_url.rstrip('/')}/prompt", prompt_payload)
            if not ok_p or not isinstance(p_resp, dict) or "prompt_id" not in p_resp:
                warnings.append(f"ComfyUI /prompt ошибка для seed={seed}: {err_p or p_resp}")
                continue

            prompt_id = str(p_resp["prompt_id"])
            total_nodes = max(1, len(prompt_graph)) if isinstance(prompt_graph, dict) else 1
            completed_nodes: set[str] = set()
            current_node_id = ""
            current_node_name = ""
            current_step = 0
            current_max_steps = 0
            hist_outputs: dict[str, Any] | None = None
            comfy_exec_error = ""
            last_history_poll = 0.0
            last_emit_ts = time.monotonic()
            last_ws_event_ts = 0.0
            ws_done = False

            def _compute_seed_pct() -> float:
                node_frac = (float(current_step) / float(current_max_steps)) if current_max_steps > 0 else 0.0
                intra = min(0.96, max(0.02, (len(completed_nodes) + node_frac) / float(total_nodes)))
                return seed_start_pct + intra * seed_span_pct

            while time.monotonic() < deadline:
                if ws_client is not None and not ws_client.closed:
                    for _ in range(16):
                        ws_msg = ws_client.recv_json(timeout=0.35)
                        if ws_msg is None:
                            break
                        msg_type = str(ws_msg.get("type") or "")
                        data = ws_msg.get("data")
                        if not isinstance(data, dict):
                            continue
                        msg_pid = data.get("prompt_id")
                        if msg_pid is not None and str(msg_pid) != prompt_id:
                            continue

                        last_ws_event_ts = time.monotonic()
                        elapsed = last_ws_event_ts - seed_start

                        if msg_type == "execution_start":
                            emit_progress(
                                "comfyui_exec",
                                max(seed_start_pct + 1.0, _compute_seed_pct()),
                                f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: запуск графа ({format_elapsed(elapsed)})",
                                seed=seed,
                                seed_index=idx + 1,
                                seed_total=seed_count,
                                elapsed_seconds=elapsed,
                            )
                            last_emit_ts = last_ws_event_ts
                        elif msg_type == "execution_cached":
                            for nid in data.get("nodes") or []:
                                completed_nodes.add(str(nid))
                        elif msg_type == "executing":
                            raw_node = data.get("node")
                            if raw_node is None:
                                if current_node_id:
                                    completed_nodes.add(current_node_id)
                                ws_done = True
                                break
                            new_nid = str(raw_node)
                            if current_node_id and current_node_id != new_nid:
                                completed_nodes.add(current_node_id)
                            if new_nid != current_node_id:
                                current_node_id = new_nid
                                current_node_name = node_names.get(new_nid) or str(data.get("display_node") or f"Node {new_nid}")
                                current_step = 0
                                current_max_steps = 0
                                emit_progress(
                                    "comfyui_node",
                                    _compute_seed_pct(),
                                    f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: {current_node_name} ({format_elapsed(elapsed)})",
                                    seed=seed,
                                    seed_index=idx + 1,
                                    seed_total=seed_count,
                                    node_id=current_node_id,
                                    node_name=current_node_name,
                                    elapsed_seconds=elapsed,
                                )
                                last_emit_ts = last_ws_event_ts
                        elif msg_type == "progress":
                            try:
                                val = int(data.get("value") or 0)
                                mx = int(data.get("max") or 0)
                            except (TypeError, ValueError):
                                val, mx = 0, 0
                            nid = str(data.get("node") or current_node_id or "")
                            if nid and nid != current_node_id:
                                if current_node_id:
                                    completed_nodes.add(current_node_id)
                                current_node_id = nid
                                current_node_name = node_names.get(nid) or current_node_name or f"Node {nid}"
                            current_step = val
                            current_max_steps = mx
                            now = time.monotonic()
                            if mx > 0 and (val == mx or val <= 1 or (now - last_emit_ts) >= 0.35):
                                stage = current_node_name or "Рендер"
                                emit_progress(
                                    "comfyui_step",
                                    _compute_seed_pct(),
                                    f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: {stage} — шаг {val}/{mx} ({format_elapsed(elapsed)})",
                                    seed=seed,
                                    seed_index=idx + 1,
                                    seed_total=seed_count,
                                    node_id=current_node_id,
                                    node_name=stage,
                                    step=val,
                                    max_steps=mx,
                                    elapsed_seconds=elapsed,
                                )
                                last_emit_ts = now
                        elif msg_type == "progress_state":
                            nodes_map = data.get("nodes")
                            if isinstance(nodes_map, dict):
                                active_nid = ""
                                active_val = 0
                                active_mx = 0
                                for nid, nstate in nodes_map.items():
                                    if not isinstance(nstate, dict):
                                        continue
                                    st = str(nstate.get("state") or "").lower()
                                    if st == "finished":
                                        completed_nodes.add(str(nid))
                                    elif st == "running" and not active_nid:
                                        active_nid = str(nid)
                                        active_val = int(nstate.get("value") or 0)
                                        active_mx = int(nstate.get("max") or 0)
                                if active_nid:
                                    current_node_id = active_nid
                                    current_node_name = node_names.get(active_nid) or current_node_name or f"Node {active_nid}"
                                    current_step = active_val
                                    current_max_steps = active_mx
                                    now = time.monotonic()
                                    if active_mx > 0 and (active_val == active_mx or (now - last_emit_ts) >= 0.4):
                                        emit_progress(
                                            "comfyui_step",
                                            _compute_seed_pct(),
                                            f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: {current_node_name} — шаг {active_val}/{active_mx} ({format_elapsed(elapsed)})",
                                            seed=seed,
                                            seed_index=idx + 1,
                                            seed_total=seed_count,
                                            node_id=current_node_id,
                                            node_name=current_node_name,
                                            step=active_val,
                                            max_steps=active_mx,
                                            elapsed_seconds=elapsed,
                                        )
                                        last_emit_ts = now
                        elif msg_type == "execution_error":
                            node_type = str(data.get("node_type") or node_names.get(str(data.get("node_id") or "")) or "node")
                            exc_msg = str(data.get("exception_message") or "").strip()
                            comfy_exec_error = f"{node_type}: {exc_msg}" if exc_msg else node_type
                            break
                else:
                    time.sleep(1.5)

                if comfy_exec_error:
                    break

                now = time.monotonic()
                if ws_done or (now - last_history_poll) >= 2.0:
                    last_history_poll = now
                    found_hist, outputs, hist_err = check_comfyui_history(base_url, prompt_id)
                    if found_hist:
                        comfy_exec_error = hist_err
                        hist_outputs = outputs
                        break

                if (now - last_emit_ts) >= 5.0 and (now - last_ws_event_ts) >= 5.0:
                    elapsed = now - seed_start
                    q_hint = check_comfyui_queue_hint(base_url, prompt_id)
                    stage_text = current_node_name or q_hint or "выполняется в ComfyUI"
                    if current_max_steps > 0:
                        msg_text = f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: {stage_text} — шаг {current_step}/{current_max_steps} ({format_elapsed(elapsed)})"
                    else:
                        msg_text = f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: {stage_text} ({format_elapsed(elapsed)})"
                    emit_progress(
                        "comfyui_wait",
                        _compute_seed_pct(),
                        msg_text,
                        seed=seed,
                        seed_index=idx + 1,
                        seed_total=seed_count,
                        node_id=current_node_id,
                        node_name=current_node_name or None,
                        step=current_step if current_max_steps > 0 else None,
                        max_steps=current_max_steps if current_max_steps > 0 else None,
                        elapsed_seconds=elapsed,
                    )
                    last_emit_ts = now

            if comfy_exec_error:
                warnings.append(f"ComfyUI ошибка выполнения для seed={seed}: {comfy_exec_error}")
                continue

            if hist_outputs is None:
                warnings.append(f"Таймаут ожидания ComfyUI для seed={seed} (prompt_id={prompt_id}).")
                continue

            seed_dir = output_dir / f"seed_{seed}"
            seed_dir.mkdir(parents=True, exist_ok=True)
            mesh_path = ""
            previews: list[str] = []

            emit_progress(
                "comfyui_download",
                seed_start_pct + seed_span_pct * 0.97,
                f"ComfyUI [{idx + 1}/{seed_count}, seed={seed}]: скачивание готового меша...",
                seed=seed,
                seed_index=idx + 1,
                seed_total=seed_count,
                elapsed_seconds=time.monotonic() - seed_start,
            )

            mesh_refs, image_refs = collect_comfy_history_refs(hist_outputs)
            for fname, subfolder, file_type in mesh_refs:
                target = seed_dir / Path(fname).name
                if download_comfy_file(base_url, fname, subfolder, file_type, target):
                    if not mesh_path:
                        mesh_path = str(target)

            if not mesh_path:
                output_prefix = f"{asset_slug}_s{seed}"
                mesh_path = probe_and_download_comfy_mesh_by_prefix(base_url, prompt_graph, output_prefix, seed_dir)

            for fname, subfolder, file_type in image_refs:
                target = seed_dir / Path(fname).name
                if download_comfy_file(base_url, fname, subfolder, file_type, target):
                    previews.append(str(target))
                    lower = fname.lower()
                    if ("_d." in lower or "albedo" in lower or "diffuse" in lower) and "D" not in generated_textures:
                        generated_textures["D"] = str(target)

            candidates.append(
                {
                    "seed": int(seed),
                    "meshPath": mesh_path,
                    "previewImages": previews,
                    "triangleCount": 0,
                    "vertexCount": 0,
                    "hasVertexColors": str(spec.get("mode", "")).lower() == "meshwithvertexcolor",
                    "hasUv": bool(mesh_path),
                    "qaScore": round(1.0 if mesh_path else 0.0, 3),
                    "elapsedSeconds": round(time.monotonic() - seed_start, 2),
                    "notes": f"prompt_id={prompt_id}" if mesh_path else "Меш не найден в ответах ComfyUI.",
                }
            )
    finally:
        if ws_client is not None:
            ws_client.close()
        ok_free, err_free = free_comfyui_vram(base_url)
        if ok_free:
            emit_progress("comfyui_free", 90.0, "ComfyUI: модели выгружены из VRAM (POST /free).")
        else:
            warnings.append(f"ComfyUI POST /free не подтвердил выгрузку VRAM: {err_free}")

    ok_any = any(c.get("meshPath") for c in candidates)
    err_msg = "" if ok_any else "ComfyUI не вернул ни одного готового 3D-файла (.glb/.obj/.fbx)."
    return ok_any, candidates, generated_textures, warnings, err_msg


def run_gradio_batch(
    spec: dict[str, Any],
    base_url: str,
    seeds: list[int],
    deadline: float,
) -> tuple[bool, list[dict[str, Any]], dict[str, str], list[str], str]:
    warnings: list[str] = []
    ok_cfg, cfg_data, err_cfg = http_get_json(f"{base_url.rstrip('/')}/config", timeout=5.0)
    if not ok_cfg:
        return False, [], {}, warnings, f"Gradio/Pinokio недоступен ({base_url}): {err_cfg}"

    api_hint = ""
    if isinstance(cfg_data, dict):
        api_hint = str(cfg_data.get("title") or cfg_data.get("version") or "gradio")

    # Проверяем наличие endpoints, не выдумывая несовместимую схему запроса.
    warnings.append(
        f"Обнаружен локальный Gradio/Pinokio ({api_hint}), но адаптер конкретного API-метода "
        f"требует настройки под выбранный workflow (seeds={seeds}, remaining={int(max(0, deadline - time.monotonic()))}s)."
    )
    return False, [], {}, warnings, "Gradio/Pinokio обнаружен, настройте ComfyUI workflow или конкретный endpoint Gradio."


def run_dry_run_batch(
    spec: dict[str, Any],
    output_dir: Path,
    seeds: list[int],
    workflow_path: Path | None = None,
    model_name: str = DEFAULT_COMFYUI_MODEL,
) -> tuple[list[dict[str, Any]], dict[str, str]]:
    output_dir.mkdir(parents=True, exist_ok=True)
    candidates: list[dict[str, Any]] = []
    effective_model = resolve_effective_model(model_name)
    for idx, seed in enumerate(seeds):
        emit_progress("dry_run_seed", 20.0 + (idx / max(1, len(seeds))) * 70.0, f"Dry-run симуляция seed={seed}", seed=seed)
        mesh_stub = output_dir / f"dry_run_seed_{seed}.json"
        write_json(
            mesh_stub,
            {
                "dryRun": True,
                "seed": int(seed),
                "assetName": spec.get("assetName"),
                "workflow": workflow_path.name if workflow_path else DEFAULT_COMFYUI_WORKFLOW,
                "model": effective_model,
                "lowVramMode": bool(spec.get("lowVramMode", True)),
                "cpuOffload": bool(spec.get("cpuOffload", True)),
                "note": "Тестовый маркер без вызова GPU.",
            },
        )
        candidates.append(
            {
                "seed": int(seed),
                "meshPath": str(mesh_stub),
                "previewImages": [],
                "triangleCount": 0,
                "vertexCount": 0,
                "hasVertexColors": str(spec.get("mode", "")).lower() == "meshwithvertexcolor",
                "hasUv": True,
                "qaScore": round(0.8 + (idx * 0.01), 3),
                "elapsedSeconds": 0.01,
                "notes": "dry-run (GPU не вызывался)",
            }
        )
    return candidates, {}


def main() -> int:
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    if hasattr(sys.stderr, "reconfigure"):
        sys.stderr.reconfigure(encoding="utf-8", errors="replace")

    parser = argparse.ArgumentParser(description="Universal 3D Hub — локальный воркер image-to-3D")
    parser.add_argument("--spec", required=True, help="Путь к i23d_spec.json")
    parser.add_argument("--report", default="", help="Путь к выходному i23d_report.json")
    parser.add_argument("--comfy-url", default="http://127.0.0.1:8188", help="URL локального ComfyUI")
    parser.add_argument("--gradio-url", default="http://127.0.0.1:7861", help="URL локального Gradio/Pinokio")
    parser.add_argument(
        "--workflow",
        default=DEFAULT_COMFYUI_WORKFLOW,
        help="Имя пресета из Scripts/ или полный путь к шаблону workflow ComfyUI",
    )
    parser.add_argument(
        "--model",
        default="",
        help=f"Имя файла весов 3D-модели для подстановки в __MODEL__ (по умолчанию {DEFAULT_COMFYUI_MODEL})",
    )
    parser.add_argument("--timeout", type=int, default=0, help="Таймаут в секундах (по умолчанию из спеки, макс 1800)")
    parser.add_argument("--dry-run", action="store_true", help="Тестовый прогон без обращения к GPU-серверу")
    args = parser.parse_args()

    started = time.monotonic()
    workflow_path = resolve_workflow_path(args.workflow, Path(__file__).resolve().parent)
    effective_model = resolve_effective_model(args.model)
    spec_path = Path(args.spec).resolve()
    if not spec_path.is_file():
        print(f"Спека не найдена: {spec_path}", file=sys.stderr)
        return 2

    spec = json.loads(spec_path.read_text(encoding="utf-8-sig"))
    report_path = Path(args.report).resolve() if args.report else spec_path.parent / "i23d_report.json"
    output_dir = spec_path.parent / "candidates"
    report = make_base_report(spec)

    validation_errors = validate_spec_for_execution(spec, args.dry_run)
    if validation_errors:
        report["error"] = " | ".join(validation_errors)
        report["completedAtUtc"] = utc_now_iso()
        write_json(report_path, report)
        emit_progress("error", 0.0, report["error"])
        return 2

    if not args.dry_run:
        spec["status"] = "running"
        spec["updatedAtUtc"] = utc_now_iso()
        write_json(spec_path, spec)

    ref_info = spec.get("reference") or {}
    ref_path = Path(str(ref_info.get("imagePath") or ""))
    ref_sha = str(ref_info.get("sha256") or "") or compute_sha256(ref_path)
    seeds = resolve_effective_seeds(spec)
    timeout_s = args.timeout if args.timeout > 0 else int(spec.get("timeoutSeconds") or 1800)
    timeout_s = max(60, min(1800, timeout_s))
    deadline = started + timeout_s

    emit_progress(
        "start",
        5.0,
        f"Старт пакетной генерации: seeds={seeds}, low_vram={spec.get('lowVramMode', True)}, cpu_offload={spec.get('cpuOffload', True)}",
    )

    if args.dry_run:
        candidates, textures = run_dry_run_batch(spec, output_dir, seeds, workflow_path, effective_model)
        best = max(candidates, key=lambda c: float(c.get("qaScore") or 0.0)) if candidates else None
        report["ok"] = bool(candidates)
        report["backendUsed"] = "dry_run"
        report["modelName"] = effective_model
        report["modelLicense"] = "MIT"
        report["candidates"] = candidates
        report["generatedTextures"] = textures
        report["selectedSeed"] = best["seed"] if best else None
        report["selectedMeshPath"] = best["meshPath"] if best else ""
        report["totalElapsedSeconds"] = round(time.monotonic() - started, 2)
        report["completedAtUtc"] = utc_now_iso()
        if best:
            report["provenance"] = build_provenance(
                spec,
                backend_kind="dry_run",
                model_name=effective_model,
                model_license="MIT",
                selected_seed=int(best["seed"]),
                ref_sha256=ref_sha,
                notes=f"Dry-run проверка схемы без GPU (workflow={workflow_path.name}).",
            )
        write_json(report_path, report)
        emit_progress("done", 100.0, f"Dry-run завершён: {len(candidates)} кандидатов.")
        return 0

    if not ref_path.is_file():
        report["error"] = f"Референсное изображение не найдено: {ref_path}"
        report["totalElapsedSeconds"] = round(time.monotonic() - started, 2)
        report["completedAtUtc"] = utc_now_iso()
        write_json(report_path, report)
        emit_progress("error", 0.0, report["error"])
        return 2

    requested_backend = str(spec.get("backend") or "auto").lower()
    errors: list[str] = []
    ok = False
    candidates: list[dict[str, Any]] = []
    textures: dict[str, str] = {}
    warnings: list[str] = []
    backend_used = ""

    if requested_backend in ("auto", "comfyui"):
        ok_sys, _sys_info, err_sys = http_get_json(f"{args.comfy_url.rstrip('/')}/system_stats", timeout=4.0)
        if ok_sys:
            ok, candidates, textures, warnings, err_msg = run_comfyui_batch(
                spec,
                args.comfy_url,
                workflow_path,
                output_dir,
                seeds,
                ref_path,
                deadline,
                model_name=effective_model,
            )
            backend_used = "comfyui"
            if err_msg:
                errors.append(err_msg)
        else:
            errors.append(f"ComfyUI ({args.comfy_url}) недоступен: {err_sys}")

    if not ok and requested_backend in ("auto", "gradio_pinokio"):
        ok_g, cand_g, tex_g, warn_g, err_g = run_gradio_batch(spec, args.gradio_url, seeds, deadline)
        warnings.extend(warn_g)
        if ok_g:
            ok = True
            candidates = cand_g
            textures = tex_g
            backend_used = "gradio_pinokio"
        elif err_g:
            errors.append(err_g)

    report["ok"] = ok
    report["backendUsed"] = backend_used or requested_backend
    report["modelName"] = effective_model if backend_used == "comfyui" else backend_used
    report["modelLicense"] = "verify-local-model-license"
    report["candidates"] = candidates
    report["generatedTextures"] = textures
    report["warnings"] = warnings
    report["totalElapsedSeconds"] = round(time.monotonic() - started, 2)
    report["completedAtUtc"] = utc_now_iso()

    if ok and candidates:
        valid_candidates = [c for c in candidates if c.get("meshPath")]
        best = max(valid_candidates or candidates, key=lambda c: float(c.get("qaScore") or 0.0))
        report["selectedSeed"] = best["seed"]
        report["selectedMeshPath"] = best["meshPath"]
        report["provenance"] = build_provenance(
            spec,
            backend_kind=backend_used,
            model_name=report["modelName"],
            model_license=report["modelLicense"],
            selected_seed=int(best["seed"]),
            ref_sha256=ref_sha,
            notes="Статический меш без рига; кости/одежда добавляются отдельным шагом.",
        )
        write_json(report_path, report)
        emit_progress("done", 100.0, f"Готово: выбран seed={best['seed']}, кандидатов={len(candidates)}", seed=int(best["seed"]))
        return 0

    report["error"] = " | ".join(errors) if errors else "Не удалось получить ответ от локального image-to-3D бэкенда."
    write_json(report_path, report)
    emit_progress("error", 0.0, report["error"])
    return 2


if __name__ == "__main__":
    raise SystemExit(main())
