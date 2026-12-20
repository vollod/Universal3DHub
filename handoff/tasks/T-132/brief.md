# T-132 — Шаблоны ComfyUI (`Scripts/comfyui_*.json`) и поддержка `__MODEL__` в `Scripts/i23d_worker.py`

- **Статус:** в работе
- **База:** `9ba19d2`
- **Тип:** фича
- **Оценка:** 0.5 дня

## Симптом или цель

Воркер `Scripts/i23d_worker.py` не принимает выбор пресета по имени и имени файла весов `--model`, а в `Scripts/comfyui_image_to_3d_workflow.json` модель захардкожена. Нужны пресеты качества и быстрого меша (`comfyui_hy3d_quality.json`, `comfyui_hy3d_fast.json`).

## Что уже известно

- `Scripts/i23d_worker.py:436-440` уже имеет `--workflow` с полным путём по умолчанию, но без резолва короткого имени из `Scripts/` и без `--model`.
- `Scripts/i23d_worker.py:286-296` вызывает `substitute_workflow_tokens(...)` без токена `__MODEL__`.
- `Scripts/comfyui_image_to_3d_workflow.json:4` содержит `"model": "hunyuan3d-dit-v2-0-fp16.safetensors"` в ноде `"10"` (`Hy3DModelLoader`).

## Ограничения

- Не ломать существующие токены `__IMAGE__`, `__SEED__`, `__QUALITY__`, `__LOW_VRAM__`, `__CPU_OFFLOAD__`, `__OUTPUT_PREFIX__`.
- Если в шаблоне жёстко прописано имя модели без `__MODEL__`, оставлять его без изменений.
- Только stdlib Python 3 в `Scripts/i23d_worker.py`.

## Критерии приёмки

1. `python -m py_compile Scripts/i23d_worker.py` и `python -m pyflakes Scripts/i23d_worker.py` (если установлен) без ошибок.
2. Все три JSON (`comfyui_image_to_3d_workflow.json`, `comfyui_hy3d_quality.json`, `comfyui_hy3d_fast.json`) валидны и содержат `__MODEL__`, `__IMAGE__`, `__SEED__`, `__OUTPUT_PREFIX__`.
3. `comfyui_hy3d_fast.json` не содержит `Hy3DRenderMultiView`, `Hy3DSampleMultiView`, `Hy3DBakeFromMultiview`, но содержит `Hy3DExportMesh` с `filename_prefix: "__OUTPUT_PREFIX__"`.
4. `python Scripts/i23d_worker.py --spec ... --workflow comfyui_hy3d_fast.json --model hunyuan3d-dit-v2-mini-turbo.safetensors --dry-run` отрабатывает с кодом `0`.
