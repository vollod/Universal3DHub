# T-135 — Интеграция Material Maker (настройка пути, 12 шаблонов `.ptex`, CLI-экспорт и агент-инструмент)

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** фича
- **Оценка:** 1 день

## Симптом или цель

Добавить опциональную интеграцию Material Maker: настройка `MaterialMakerExePath`, 12 базовых шаблонов `.ptex` (`leather`, `fabric`, `metal`, `wood`, `plastic`, `ground`, `stone`, `sand`, `smoke`, `fog`, `glass`, `concrete`), `Scripts/material_maker_worker.py`, `MaterialMakerService.cs` и инструмент Копилота `generate_or_edit_pbr_material`.

## Что уже известно

- Отсутствие `material_maker.exe` не должно блокировать работу хаба.

## Ограничения

- Использовать `ProcessRunnerService.QuoteArgument` и `CultureInfo.InvariantCulture`.
- Выходные карты стыковать с `TexturePipelineService` (DirectX `_N`, `_ORM` для ModKit/UE5).

## Критерии приёмки

1. Все 12 `.ptex` валидный JSON.
2. `python -m py_compile Scripts/material_maker_worker.py` OK.
3. `dotnet build` + `dotnet test` зелёные.
