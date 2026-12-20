# T-137 — Юнит-тесты на ComfyUI-пресеты, Material Maker, UE5 LevelSequence и закрытие пробелов аудита

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** фича / тесты
- **Оценка:** 0.5 дня

## Симптом или цель

Покрыть xUnit-тестами сканирование `Scripts/comfyui_*.json`, подстановку `__MODEL__`, передачу `--workflow`/`--model`, все 12 шаблонов Material Maker, `LevelSequence` пропсов и пробелы из аудита (`QuoteArgument`, `AsyncRelayCommand`, `floorZ` с `InvariantCulture`).

## Критерии приёмки

1. `dotnet test Universal3DHub/Universal3DHub.sln -c Release` — все тесты зелёные, 0 предупреждений.
