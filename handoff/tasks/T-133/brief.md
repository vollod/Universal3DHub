# T-133 — Настройки и UI выбора пресета ComfyUI и 3D-модели в C#

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** фича
- **Оценка:** 0.5 дня

## Симптом или цель

Добавить настройки `ComfyUiWorkflowPreset` и `ComfyUiModelName`, динамическое сканирование `Scripts/comfyui_*.json`, выбор пресета/модели в UI настроек и панели Image-to-3D и передачу `--workflow` и `--model` в `Scripts/i23d_worker.py`.

## Что уже известно

- Требуется согласование с CLI-контрактом `Scripts/i23d_worker.py` из `T-132`.

## Ограничения

- Использовать `ProcessRunnerService.QuoteArgument` и `CultureInfo.InvariantCulture`.
- Сохранять исключение `__pycache__` в `.csproj`.

## Критерии приёмки

1. `dotnet build Universal3DHub/Universal3DHub.sln -c Release -r win-x64` — 0 ошибок, 0 предупреждений.
2. `dotnet test Universal3DHub/Universal3DHub.sln -c Release` — все тесты зелёные.
