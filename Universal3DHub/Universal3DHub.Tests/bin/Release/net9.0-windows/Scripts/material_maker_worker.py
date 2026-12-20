#!/usr/bin/env python3
"""
Universal 3D Hub — Material Maker CLI Worker (T-135)

Опциональный CLI-адаптер для процедурной генерации и редактирования PBR-материалов
через Material Maker (`material_maker.exe --export-material`) с использованием
пресетов `Scripts/material_maker_presets/*.ptex`.

Использование:
  python Scripts/material_maker_worker.py --list-presets
  python Scripts/material_maker_worker.py --preset leather --out-dir ./out --prefix T_Belt --size 1024 --target unreal --dry-run
  python Scripts/material_maker_worker.py --exe "C:/Tools/MaterialMaker/material_maker.exe" --preset metal --out-dir ./out --params-json "{\"roughness\": 0.25}" --report ./mm_report.json
"""

from __future__ import annotations

import argparse
import json
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path
from typing import Any

DEFAULT_PRESET_DIR_NAME = "material_maker_presets"
TARGET_EXPORT_MAP = {
    "unreal": "unreal",
    "ue5": "unreal",
    "ue5inzoi": "unreal",
    "inzoi": "unreal",
    "modkit": "unreal",
    "max": "unreal",
    "3dsmax": "unreal",
    "unity": "unity",
    "unityurp": "unity",
    "unity_urp": "unity",
    "unityhdrp": "unity_hdrp",
    "unity_hdrp": "unity_hdrp",
    "blender": "blender",
    "daz": "blender",
    "godot": "godot",
}

MAP_SUFFIX_RULES: list[tuple[str, tuple[str, ...]]] = [
    ("ORM", ("_orm", "_arm")),
    ("MaskMap", ("_maskmap",)),
    ("D", ("_albedo", "_basecolor", "_base_color", "_diffuse", "_color", "_col", "_d")),
    ("N", ("_normal", "_norm", "_nrm", "_n")),
    ("R", ("_roughness", "_rough", "_r")),
    ("M", ("_metallic", "_metalness", "_metal", "_met", "_m")),
    ("AO", ("_ao", "_occlusion", "_ambient_occlusion")),
    ("E", ("_emission", "_emissive", "_emit", "_e")),
    ("A", ("_alpha", "_opacity", "_mask", "_a")),
    ("H", ("_depth", "_height", "_disp", "_displacement", "_h")),
]


def get_presets_dir(explicit_dir: str = "") -> Path:
    if explicit_dir and explicit_dir.strip():
        return Path(explicit_dir.strip())
    return Path(__file__).resolve().parent / DEFAULT_PRESET_DIR_NAME


def list_presets(presets_dir: Path) -> list[str]:
    if not presets_dir.is_dir():
        return []
    return sorted(p.stem for p in presets_dir.glob("*.ptex") if p.is_file())


def resolve_preset_path(raw_preset: str, presets_dir: Path) -> Path:
    candidate = (raw_preset or "").strip()
    if not candidate:
        raise FileNotFoundError("Не указано имя или путь пресета Material Maker (--preset).")

    direct = Path(candidate)
    if direct.is_file():
        return direct.resolve()

    name_with_ext = candidate if candidate.lower().endswith(".ptex") else f"{candidate}.ptex"
    in_presets = presets_dir / name_with_ext
    if in_presets.is_file():
        return in_presets.resolve()

    raise FileNotFoundError(f"Пресет Material Maker не найден: {candidate} (искали в {presets_dir})")


def load_ptex_graph(preset_path: Path) -> dict[str, Any]:
    with preset_path.open("r", encoding="utf-8") as f:
        data = json.load(f)
    if not isinstance(data, dict) or "nodes" not in data:
        raise ValueError(f"Файл {preset_path} не является корректным JSON-графом Material Maker (.ptex).")
    return data


def apply_parameter_overrides(graph: dict[str, Any], overrides: dict[str, Any]) -> tuple[int, list[str]]:
    """Применяет переопределения параметров на уровне графа и дочерних нод."""
    if not overrides:
        return 0, []

    applied = 0
    warnings: list[str] = []
    root_params = graph.get("parameters")
    if not isinstance(root_params, dict):
        root_params = {}
        graph["parameters"] = root_params

    nodes = graph.get("nodes") if isinstance(graph.get("nodes"), list) else []

    for raw_key, value in overrides.items():
        key = str(raw_key).strip()
        if not key:
            continue
        matched = False

        if key in root_params:
            root_params[key] = value
            matched = True
            applied += 1

        for node in nodes:
            if not isinstance(node, dict):
                continue
            n_params = node.get("parameters")
            if isinstance(n_params, dict) and key in n_params:
                n_params[key] = value
                matched = True
                applied += 1
            elif node.get("name") == key and isinstance(n_params, dict) and "value" in n_params:
                n_params["value"] = value
                matched = True
                applied += 1

        if not matched:
            # Допускаем запись в корневой словарь параметров с явным предупреждением
            root_params[key] = value
            warnings.append(f"Параметр '{key}' отсутствует в базовом графе; добавлен в root.parameters.")

    return applied, warnings


def normalize_mm_target(raw_target: str) -> str:
    norm = (raw_target or "unreal").strip().lower().replace("-", "_").replace(" ", "")
    return TARGET_EXPORT_MAP.get(norm, "unreal")


def classify_exported_maps(out_dir: Path, before_files: set[Path] | None = None) -> dict[str, str]:
    maps: dict[str, str] = {}
    if not out_dir.is_dir():
        return maps

    candidates = sorted(p for p in out_dir.iterdir() if p.is_file() and p.suffix.lower() in {".png", ".tga", ".exr"})
    if before_files:
        new_ones = [p for p in candidates if p.resolve() not in before_files]
        if new_ones:
            candidates = new_ones

    for path in candidates:
        stem_low = path.stem.lower()
        for map_key, suffixes in MAP_SUFFIX_RULES:
            if any(stem_low.endswith(sfx) for sfx in suffixes):
                maps.setdefault(map_key, str(path.resolve()))
                break
    return maps


def write_report(report_path: str, payload: dict[str, Any]) -> None:
    if not report_path or not report_path.strip():
        return
    target = Path(report_path.strip())
    target.parent.mkdir(parents=True, exist_ok=True)
    with target.open("w", encoding="utf-8") as f:
        json.dump(payload, f, ensure_ascii=False, indent=2)


def parse_overrides(params_json: str, params_file: str) -> dict[str, Any]:
    merged: dict[str, Any] = {}
    if params_file and params_file.strip():
        pf = Path(params_file.strip())
        if not pf.is_file():
            raise FileNotFoundError(f"Файл параметров не найден: {pf}")
        with pf.open("r", encoding="utf-8") as f:
            loaded = json.load(f)
        if isinstance(loaded, dict):
            merged.update(loaded)
    if params_json and params_json.strip():
        parsed = json.loads(params_json)
        if not isinstance(parsed, dict):
            raise ValueError("--params-json должен быть JSON-объектом.")
        merged.update(parsed)
    return merged


def run_worker(args: argparse.Namespace) -> dict[str, Any]:
    presets_dir = get_presets_dir(args.presets_dir)
    if args.list_presets:
        return {
            "ok": True,
            "error": "",
            "warnings": [],
            "presetsDir": str(presets_dir),
            "presets": list_presets(presets_dir),
        }

    warnings: list[str] = []
    size = max(256, min(4096, int(args.size or 1024)))
    mm_target = normalize_mm_target(args.target)
    out_dir = Path(args.out_dir).resolve() if args.out_dir else Path.cwd() / "mm_output"
    out_dir.mkdir(parents=True, exist_ok=True)
    prefix = (args.prefix or "T_Material").strip() or "T_Material"

    preset_path = resolve_preset_path(args.preset, presets_dir)
    graph = load_ptex_graph(preset_path)
    overrides = parse_overrides(args.params_json, args.params_file)
    applied_count, override_warnings = apply_parameter_overrides(graph, overrides)
    warnings.extend(override_warnings)

    save_ptex_path = Path(args.save_ptex).resolve() if (args.save_ptex and args.save_ptex.strip()) else None
    temp_dir: tempfile.TemporaryDirectory[str] | None = None

    try:
        if save_ptex_path is not None:
            save_ptex_path.parent.mkdir(parents=True, exist_ok=True)
            working_ptex = save_ptex_path
        else:
            temp_dir = tempfile.TemporaryDirectory(prefix="u3dh_mm_")
            working_ptex = Path(temp_dir.name) / f"{preset_path.stem}_work.ptex"

        with working_ptex.open("w", encoding="utf-8") as f:
            json.dump(graph, f, ensure_ascii=False, indent=2)

        if args.dry_run:
            return {
                "ok": True,
                "error": "",
                "warnings": warnings,
                "dryRun": True,
                "preset": preset_path.stem,
                "presetPath": str(preset_path),
                "savedPtexPath": str(save_ptex_path) if save_ptex_path else "",
                "outputDir": str(out_dir),
                "prefix": prefix,
                "size": size,
                "target": mm_target,
                "appliedCount": applied_count,
                "maps": {},
            }

        exe_raw = (args.exe or "").strip()
        if not exe_raw:
            exe_raw = shutil.which("material_maker") or shutil.which("material_maker.exe") or ""
        if not exe_raw or not Path(exe_raw).is_file():
            return {
                "ok": False,
                "error": (
                    "Material Maker не найден (опционально). Укажите путь к material_maker.exe "
                    "в настройках (MaterialMakerExePath) или используйте генерацию текстур SD/Flux."
                ),
                "warnings": warnings,
                "dryRun": False,
                "preset": preset_path.stem,
                "presetPath": str(preset_path),
                "savedPtexPath": str(save_ptex_path) if save_ptex_path else "",
                "outputDir": str(out_dir),
                "prefix": prefix,
                "size": size,
                "target": mm_target,
                "appliedCount": applied_count,
                "maps": {},
            }

        before_files = {p.resolve() for p in out_dir.iterdir() if p.is_file()}
        cmd = [
            exe_raw,
            "--export-material",
            "-t", mm_target,
            "-o", str(out_dir),
            "-s", str(size),
            str(working_ptex),
        ]
        timeout_sec = max(15, min(900, int(args.timeout or 180)))
        proc = subprocess.run(
            cmd,
            cwd=str(out_dir),
            capture_output=True,
            text=True,
            encoding="utf-8",
            errors="replace",
            timeout=timeout_sec,
        )
        if proc.returncode != 0:
            err_detail = (proc.stderr or proc.stdout or "").strip()
            return {
                "ok": False,
                "error": f"Material Maker завершился с кодом {proc.returncode}: {err_detail}",
                "warnings": warnings,
                "dryRun": False,
                "preset": preset_path.stem,
                "presetPath": str(preset_path),
                "savedPtexPath": str(save_ptex_path) if save_ptex_path else "",
                "outputDir": str(out_dir),
                "prefix": prefix,
                "size": size,
                "target": mm_target,
                "appliedCount": applied_count,
                "maps": {},
            }

        maps = classify_exported_maps(out_dir, before_files)
        if not maps:
            warnings.append("Material Maker завершился успешно, но PNG/TGA/EXR карты в выходной папке не распознаны.")

        return {
            "ok": True,
            "error": "",
            "warnings": warnings,
            "dryRun": False,
            "preset": preset_path.stem,
            "presetPath": str(preset_path),
            "savedPtexPath": str(save_ptex_path) if save_ptex_path else "",
            "outputDir": str(out_dir),
            "prefix": prefix,
            "size": size,
            "target": mm_target,
            "appliedCount": applied_count,
            "maps": maps,
            "exePath": exe_raw,
            "stdout": (proc.stdout or "").strip(),
        }
    finally:
        if temp_dir is not None:
            temp_dir.cleanup()


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(description="Universal 3D Hub — Material Maker CLI Worker")
    parser.add_argument("--list-presets", action="store_true", help="Вывести список доступных пресетов .ptex")
    parser.add_argument("--presets-dir", default="", help="Папка с пресетами .ptex (по умолчанию Scripts/material_maker_presets)")
    parser.add_argument("--exe", default="", help="Путь к material_maker.exe")
    parser.add_argument("--preset", default="", help="Имя пресета (leather, metal, ...) или путь к .ptex")
    parser.add_argument("--out-dir", default="", help="Выходная папка для PBR-карт")
    parser.add_argument("--prefix", default="T_Material", help="Префикс выходного набора карт")
    parser.add_argument("--size", type=int, default=1024, help="Разрешение текстур (256..4096)")
    parser.add_argument("--target", default="unreal", help="Целевой профиль экспорта Material Maker (unreal/unity/unity_hdrp/blender/godot)")
    parser.add_argument("--params-json", default="", help="JSON-строка переопределения параметров")
    parser.add_argument("--params-file", default="", help="Путь к JSON-файлу с параметрами")
    parser.add_argument("--save-ptex", default="", help="Сохранить отредактированный .ptex по указанному пути")
    parser.add_argument("--report", default="", help="Путь к выходному JSON-отчёту")
    parser.add_argument("--timeout", type=int, default=180, help="Таймаут вызова Material Maker (сек.)")
    parser.add_argument("--dry-run", action="store_true", help="Проверить граф и параметры без запуска material_maker.exe")
    return parser


def main(argv: list[str] | None = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    try:
        report = run_worker(args)
    except Exception as ex:
        report = {
            "ok": False,
            "error": str(ex),
            "warnings": [],
            "dryRun": bool(args.dry_run),
            "appliedCount": 0,
            "maps": {},
        }
    write_report(args.report, report)
    print(json.dumps(report, ensure_ascii=False))
    return 0 if report.get("ok") else 1


if __name__ == "__main__":
    sys.exit(main())
