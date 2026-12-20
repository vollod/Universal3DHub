# T-136 — Доработка скриптов проверки и унификация ответов мостов (техдолг аудита)

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** рефакторинг
- **Оценка:** 0.5 дня

## Симптом или цель

Добавить проверки Python (`compileall`, `pyflakes`) и веб-инспектора (`npm run lint`, `npm run build`) в `tools/verify.ps1`, создать `tools/verify.cmd` для Windows 10 без `pwsh`, выровнять формат JSON-ответов мостов (`ok`, `error`, `warnings`, `appliedCount`) и убрать/покрыть тестами неиспользуемые методы в `LiveBridgeService.cs`.

## Ограничения

- В `Scripts/daz_live_exec.dsa` строго ES5.
- В `Scripts/UnityLiveBridge.cs` команда `exec` запрещена.

## Критерии приёмки

1. `tools/verify.cmd` и `tools/verify.ps1` проходят все проверки.
2. ES5-линтер и проверка отсутствия `exec` в Unity зелёные.
