# T-134 — UE5: покадровая анимация пропсов через `LevelSequence` в `_apply_baked_animation`

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** фича
- **Оценка:** 0.5 дня

## Симптом или цель

Расширить `_apply_baked_animation` в `Scripts/ue5_live_bridge.py` поддержкой покадровых ключей `Location`/`Rotation`/`Scale` для пропсов через `unreal.LevelSequence` и `MovieScene3DTransformSection` внутри `ScopedEditorTransaction`.

## Что уже известно

- При отсутствии `props` сохраняется текущее поведение (только `AnimSequence`).
- Если `LevelSequence` недоступен в сборке UE5, выдаётся понятный `warning` с fallback на последний кадр без падения.

## Ограничения

- Все изменения уровня/ассетов в `ScopedEditorTransaction`.
- Не менять общее количество скиллов (`17`) и документов (`21`).

## Критерии приёмки

1. `python -m py_compile Scripts/ue5_live_bridge.py` и `python -m pyflakes Scripts/ue5_live_bridge.py` OK.
2. `Docs/skills/ue5_rigging_and_materials.md` актуализирован.
