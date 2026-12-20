# T-138 — Актуализация веб-инспектора (`src/utils/projectFiles.ts`) и документации (`README.md`, `AGENTS.md`)

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** документация / UI
- **Оценка:** 0.25 дня

## Симптом или цель

Обновить список файлов в `src/utils/projectFiles.ts` (пресеты ComfyUI, `material_maker_worker.py`, 12 `.ptex`, `tools/verify.cmd`) и актуализировать `README.md` и `AGENTS.md`.

## Ограничения

- Не изменять число документов базы знаний (`21`) и скиллов (`17`).

## Критерии приёмки

1. `npm run lint && npm run build` проходят без ошибок.
2. `dotnet test Universal3DHub/Universal3DHub.sln -c Release` проходит (включая проверку числа документов/скиллов).
