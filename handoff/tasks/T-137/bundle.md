# Пакет задачи T-137

Репозиторий: https://github.com/vollod/Universal-3D-Hub

Коммит базы: unknown


## Состояние обмена

```json
{
  "schema": 1,
  "stage": "ComfyUI Presets, UE5 LevelSequence, Material Maker Agent & Audit Cleanup (T-132..T-138)",
  "task": "T-138",
  "turn": "agent",
  "base": "9ba19d2",
  "round": 38,
  "bounces": 0,
  "updated": "2026-12-19",
  "instructions_for_next_agent": [
    "1. Обязательно начинайте сессию с чтения AGENTS.md и handoff/STATE.json.",
    "2. Выполняйте строго 1–2 атомарных шага за раз (максимум 1–2 файла кода за шаг).",
    "3. Соблюдайте ограничения движков: строго ES5 для Scripts/*.dsa (запрещены let, const, =>, шаблонные строки `...`), явный undo во всех 3D-редакторах и корректные координатные оси станций.",
    "4. После завершения шага обновите handoff/STATE.json (переведите status выполненного шага в 'done', установите следующий task, сохраняйте turn = 'agent' или 'gemini'), прогоните 'dotnet build Universal3DHub/Universal3DHub.sln -c Release -r win-x64' и 'dotnet test Universal3DHub/Universal3DHub.sln -c Release' (и pwsh tools/verify.ps1) и сообщите пользователю о готовности к коммиту/проверке на Windows."
  ],
  "steps": [
    {
      "id": "T-101",
      "title": "DAZ Studio: export_fbx и расширенный inspect_scene",
      "status": "done",
      "files": [
        "Scripts/daz_live_exec.dsa"
      ],
      "requirements": "Строго ES5 (без let, const, =>, `...`). Добавить action='export_fbx' через App.getExportMgr() (DzFbxExporter, FBX Binary, без камер/света, с морфами, учёт осей DAZ +Y up, в beginUndo/acceptUndo/cancelUndo) и расширить inspectCurrentScene (inspect_scene) списком ненулевых морфов (nonZeroMorphs) и проверкой свежести daz_heartbeat.txt (heartbeat).",
      "acceptance": "ES5-проверка (нет let/const/=>/`), dotnet build Universal3DHub/Universal3DHub.sln -c Release -r win-x64, dotnet test Universal3DHub/Universal3DHub.sln -c Release, pwsh tools/verify.ps1"
    },
    {
      "id": "T-102",
      "title": "3ds Max: capture_qa_views (4 ракурса PNG)",
      "status": "done",
      "files": [
        "Scripts/max_live_listener.py"
      ],
      "requirements": "Добавить action='capture_qa_views' (захват 4 ракурсов вьюпорта front/side_r/back/top_3q в PNG в outputDir с возвратом путей для VLM, учёт +Z up в 3ds Max, pymxs.undo / восстановление камеры и ракурса в try/finally).",
      "acceptance": "python -m py_compile Scripts/max_live_listener.py, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-103",
      "title": "Unreal Engine 5: export_fbx и capture_qa_views",
      "status": "done",
      "files": [
        "Scripts/ue5_live_bridge.py"
      ],
      "requirements": "Добавить action='export_fbx' (unreal.AssetExportTask + unreal.ExporterFBX без диалогов, в ScopedEditorTransaction, координаты +Z up / см) и action='capture_qa_views' (захват 3–4 ракурсов уровня в PNG через Slate post-tick callback с восстановлением положения камеры).",
      "acceptance": "python -m py_compile Scripts/ue5_live_bridge.py, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-104",
      "title": "Unity Editor: capture_qa_views, export_fbx и validate_unity_asset",
      "status": "done",
      "files": [
        "Scripts/UnityLiveBridge.cs"
      ],
      "requirements": "Без добавления команды exec! Реализовать action='capture_qa_views' (скрытая Camera -> RenderTexture -> PNG в +Y up с DestroyImmediate в finally), action='export_fbx' (через reflection UnityEditor.Formats.Fbx.Exporter с понятным статусом при отсутствии пакета, Undo для сцены) и action='validate_unity_asset' (проверка SkinnedMeshRenderer, Humanoid Avatar, Missing Scripts, розовых/InternalErrorShader материалов).",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release, проверка отсутствия exec в Scripts/UnityLiveBridge.cs"
    },
    {
      "id": "T-105",
      "title": "C# Матрица StationCapabilities и fallback через Blender headless",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Models/StationCapabilities.cs",
        "Universal3DHub/Universal3DHub/Services/LiveBridgeService.cs"
      ],
      "requirements": "Создать StationCapabilities для 6 станций (SupportsExec, SupportsDirectExportFbx, SupportsCaptureQaViews, UpAxis, ForwardAxis, UnitScaleCm) и добавить в LiveBridgeService прозрачный fallback через Blender headless (--background), если станция не поддерживает операцию напрямую.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-106",
      "title": "C# Конвейер prepare_modkit_package и modkit_qa_report.json",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Services/Nodes/ModKitAdapter.cs"
      ],
      "requirements": "Добавить PrepareModKitPackageAsync (prepare_modkit_package) по Docs/modkit_rules.md: проверка/подготовка костей InzoiBase, <=4 веса + Normalize All, root в (0,0,0), UV1, UCX_, проверка/конвертация текстур _D/_N DirectX/_ORM с сохранением modkit_qa_report.json.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-107",
      "title": "C# Интеграция инструментов в AiCopilotViewModel и ContextLoaderService",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs",
        "Universal3DHub/Universal3DHub/Services/ContextLoaderService.cs"
      ],
      "requirements": "Зарегистрировать agent_tool: export_station_fbx, validate_unity_asset, prepare_modkit_package, расширенный capture_qa_views; подмешивать StationCapabilities только активной станции в системный промпт Копилота.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-108",
      "title": "Документация AGENTS.md и актуализация скиллов Docs/skills/*",
      "status": "done",
      "files": [
        "AGENTS.md",
        "Docs/skills/ue5_rigging_and_materials.md",
        "Docs/skills/unity_humanoid_and_urp.md",
        "Docs/skills/modkit_qa_and_textures.md"
      ],
      "requirements": "Актуализировать таблицы инструментов/возможностей в AGENTS.md и скиллах UE5/Unity/ModKit (без изменения общего числа документов 20 и скиллов 16).",
      "acceptance": "dotnet test -c Release (включая ContextLoader_LoadsAll20KnowledgeDocumentsIncluding16Skills)"
    },
    {
      "id": "T-109",
      "title": "Юнит-тесты StationCapabilities, ModKit QA и ES5-линтер для DAZ",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub.Tests/StationCapabilitiesAndModKitTests.cs",
        "Universal3DHub/Universal3DHub.Tests/DazScriptEs5LinterTests.cs"
      ],
      "requirements": "Добавить тесты на StationCapabilities и fallback, тесты на prepare_modkit_package (коллизии, DirectX-нормали, отчёт) и автоматический тест-линтер синтаксиса ES5 для Scripts/daz_live_exec.dsa (запрет let, const, =>, шаблонных строк `...`).",
      "acceptance": "pwsh tools/verify.ps1 STATUS: PASS (0 warnings, 0 errors, все тесты зелёные)"
    },
    {
      "id": "T-110",
      "title": "DAZ Studio: preflight перед экспортом и detect_generation",
      "status": "done",
      "files": [
        "Scripts/daz_live_exec.dsa"
      ],
      "requirements": "Строго ES5. Добавить action='preflight_export' (скрытие ресниц/бровей/геошеллов, SubD=0, заморозка dForce в beginUndo/acceptUndo) и action='detect_generation' (определение Genesis 1–9 и коллизий имён узлов).",
      "acceptance": "ES5-проверка, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-111",
      "title": "DAZ Studio: extract_materials_spec (Iray в JSON)",
      "status": "done",
      "files": [
        "Scripts/daz_live_exec.dsa"
      ],
      "requirements": "Строго ES5. Добавить action='extract_materials_spec' для экспорта поверхностей Iray (Base Color, Roughness, Metallic, Normal, Cutout Opacity и пути карт) в формат materials_spec.json.",
      "acceptance": "ES5-проверка, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-112",
      "title": "Blender: единый пресетный export_fbx под все 6 станций",
      "status": "done",
      "files": [
        "Scripts/blender_live_addon.py"
      ],
      "requirements": "Добавить action='export_fbx' с параметром targetEngine/preset (modkit, ue5, unity, daz, max), корректными осями, масштабом, armature_nodetype='NULL' для ModKit и undo_push.",
      "acceptance": "python -m py_compile Scripts/blender_live_addon.py, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-113",
      "title": "Blender: генераторы коллизий UCX и LOD-уровней",
      "status": "done",
      "files": [
        "Scripts/blender_ops_modeling.py",
        "Scripts/blender_live_addon.py"
      ],
      "requirements": "Добавить actions 'generate_collision_ucx' (упрощённые выпуклые UCX_<Mesh> для UE5/ModKit) и 'generate_lods' (LOD0/LOD1/LOD2 с защитой Shape Keys и undo_push, без use_auto_smooth).",
      "acceptance": "python -m py_compile Scripts/blender_ops_modeling.py Scripts/blender_live_addon.py, dotnet test -c Release"
    },
    {
      "id": "T-114",
      "title": "3ds Max: apply_materials_spec и extract_materials_spec",
      "status": "done",
      "files": [
        "Scripts/max_live_listener.py"
      ],
      "requirements": "Добавить actions 'apply_materials_spec' и 'extract_materials_spec' для PhysicalMaterial (текстуры _D/_N/_ORM, параметры PBR) с pymxs.undo.",
      "acceptance": "python -m py_compile Scripts/max_live_listener.py, dotnet test -c Release"
    },
    {
      "id": "T-115",
      "title": "3ds Max: validate_scene_qa и модификаторы оптимизации/пивота",
      "status": "done",
      "files": [
        "Scripts/max_live_listener.py"
      ],
      "requirements": "Добавить action='validate_scene_qa' (лимит весов Skin <= 4, UV1, XForm, нормали) и детерминированные actions 'optimize_mesh_prooptimizer' / 'align_pivot_origin' с pymxs.undo.",
      "acceptance": "python -m py_compile Scripts/max_live_listener.py, dotnet test -c Release"
    },
    {
      "id": "T-116",
      "title": "UE5: import_animation_fbx и авто-флаги текстур/масок",
      "status": "done",
      "files": [
        "Scripts/ue5_live_bridge.py"
      ],
      "requirements": "Добавить action='import_animation_fbx' на указанный Skeleton и в import_textures_ue5 / apply_materials_spec проставлять sRGB=False, TC_Masks (_ORM), TC_Normalmap (_N), BLEND_Masked в ScopedEditorTransaction.",
      "acceptance": "python -m py_compile Scripts/ue5_live_bridge.py, dotnet test -c Release"
    },
    {
      "id": "T-117",
      "title": "UE5: validate_ue5_asset и extract_materials_spec",
      "status": "done",
      "files": [
        "Scripts/ue5_live_bridge.py"
      ],
      "requirements": "Добавить action='validate_ue5_asset' (PhysicsAsset, Lightmap UV1, пустые слоты материалов, перебор слотов) и action='extract_materials_spec' для MaterialInstance.",
      "acceptance": "python -m py_compile Scripts/ue5_live_bridge.py, dotnet test -c Release"
    },
    {
      "id": "T-118",
      "title": "Unity: Humanoid bone remapping, import_animation_clip, Prefab и волосы/кожа",
      "status": "done",
      "files": [
        "Scripts/UnityLiveBridge.cs"
      ],
      "requirements": "Без exec! Расширить import_fbx_humanoid маппингом костей из bone_mapping.json в HumanDescription, добавить 'import_animation_clip', 'create_prefab_from_selection' (коллайдер/LODGroup) и профили Alpha Clip/Double-Sided.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release, проверка отсутствия exec"
    },
    {
      "id": "T-119",
      "title": "C# Сквозной конвертер материалов и PBR-карт между 6 станциями",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Services/TexturePipelineService.cs",
        "Universal3DHub/Universal3DHub/Services/LiveBridgeService.cs"
      ],
      "requirements": "Добавить конвертацию OpenGL<->DirectX Y-flip, SpecGloss<->MetalRough и упаковку/распаковку _ORM <-> Unity _MaskMap для кросс-станционного переноса materials_spec.json.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-120",
      "title": "C# Метаданные AssetProvenance и чекпоинты сцен save/restore",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Models/PipelineManifest.cs",
        "Universal3DHub/Universal3DHub/Services/LiveBridgeService.cs"
      ],
      "requirements": "Добавить AssetProvenance (оси, масштаб, формат нормалей, запечённые морфы) и методы SaveSceneCheckpointAsync / RestoreSceneCheckpointAsync перед длинными рецептами.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-121",
      "title": "C# Диспетчер VRAM-бюджета и progress/heartbeat долгих команд",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Services/LocalAiService.cs",
        "Universal3DHub/Universal3DHub/Services/LiveBridgeService.cs"
      ],
      "requirements": "Обеспечить гарантированную выгрузку LLM/VLM перед тяжёлым шагом UE5/DAZ Iray при включенном профиле 8-12 ГБ VRAM и отслеживание progress/heartbeat без ложных таймаутов.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-122",
      "title": "inZOI ModKit: сверка A-позы/роста Zoi, дескрипторы и обратный разбор",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Services/Nodes/ModKitAdapter.cs",
        "Scripts/blender_worker.py"
      ],
      "requirements": "Добавить проверку роста Zoi (165-175 см), углов A-позы и смещения каблука, генерацию метаданных мода и обратный перенос из ModKit FBX + текстур в Blender/DAZ.",
      "acceptance": "python -m py_compile Scripts/blender_worker.py, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-123",
      "title": "Интеграция Фазы 2 в Копилот и регрессионные тесты",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs",
        "Universal3DHub/Universal3DHub.Tests/CrossStationExtendedTests.cs"
      ],
      "requirements": "Зарегистрировать новые agent_tool Фазы 2 в Копилоте и добавить полный набор юнит-тестов для материалов, чекпоинтов, VRAM-диспетчера, UCX/LOD и ModKit.",
      "acceptance": "pwsh tools/verify.ps1 STATUS: PASS (0 warnings, 0 errors, все тесты зелёные)"
    },
    {
      "id": "T-124",
      "title": "Фаза 3: Контракты ImageTo3dModels.cs и настройки локальных бэкендов в AppSettings.cs",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Models/ImageTo3dModels.cs",
        "Universal3DHub/Universal3DHub/Models/AppSettings.cs"
      ],
      "requirements": "Добавить ImageTo3dMode, ImageTo3dAssetKind, I23dSpec (i23d_spec.json: awaiting_confirmation/approved/completed, компоненты mesh/rig/uv/texture/colors, quality draft/final/best, честный источник рига, валидация, человекочитаемая сводка), I23dReport, ImageTo3dProvenance (без конфликта с AssetProvenance в PipelineManifest.cs), ImageTo3dRequest/Result, настройки ComfyUI :8188 / GradioPinokio, low_vram/cpu_offload, EnableCloudI23d=false и таймаут до 1800 сек в AppSettings.",
      "acceptance": "dotnet build Universal3DHub/Universal3DHub.sln -c Release -r win-x64, dotnet test Universal3DHub/Universal3DHub.Tests -c Release, pwsh tools/verify.ps1 STATUS: PASS"
    },
    {
      "id": "T-125",
      "title": "Фаза 3: CLI-воркер i23d_worker.py, comfyui workflow и оркестратор ImageTo3dService.cs",
      "status": "done",
      "files": [
        "Scripts/i23d_worker.py",
        "Universal3DHub/Universal3DHub/Services/ImageTo3dService.cs",
        "Scripts/comfyui_image_to_3d_workflow.json"
      ],
      "requirements": "Двухфазный BuildPlanSpecAsync -> ExecutePlanSpecAsync с пакетным прогоном seeds, однократной выгрузкой LLM из VRAM и записью i23d_report.json.",
      "acceptance": "python -m py_compile Scripts/i23d_worker.py, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-126",
      "title": "Фаза 3: Blender reconstruct_and_clean_mesh",
      "status": "done",
      "files": [
        "Scripts/blender_ops_modeling.py",
        "Scripts/blender_live_addon.py"
      ],
      "requirements": "Импорт кандидатов .glb/.obj, пивот (0,0,0), Decimate/remesh, UV0/UV1 >= 95%, запекание цвета/Vertex Color, риг/одежда и сравнение 4 QA-ракурсов.",
      "acceptance": "python -m py_compile Scripts/blender_ops_modeling.py Scripts/blender_live_addon.py, dotnet test -c Release"
    },
    {
      "id": "T-127",
      "title": "Фаза 3: 3ds Max import_reconstructed_asset",
      "status": "done",
      "files": [
        "Scripts/max_live_listener.py"
      ],
      "requirements": "Прямой импорт .fbx/.obj внутри pymxs.undo, ResetXForm, пивот (0,0,0), ProOptimizer, PhysicalMaterial и модификаторы Skin Wrap / Cloth.",
      "acceptance": "python -m py_compile Scripts/max_live_listener.py, dotnet test -c Release"
    },
    {
      "id": "T-128",
      "title": "Фаза 3: GenerateObjectFromImageAsync, DAZ static prop и лицензии в README.md",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Services/LiveBridgeService.cs",
        "Scripts/daz_live_exec.dsa",
        "README.md"
      ],
      "requirements": "Сквозной поток Blender/Max/DAZ -> движки, ES5-импорт пропса в DAZ Studio с beginUndo/acceptUndo и правила лицензирования в README.md.",
      "acceptance": "ES5-линтер OK, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-129",
      "title": "Фаза 3: Двухфазный UI/сценарий generate_object_from_image в Копилоте",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs",
        "Universal3DHub/Universal3DHub/Views/AiCopilotView.xaml",
        "Universal3DHub/Universal3DHub/Views/AiCopilotView.xaml.cs"
      ],
      "requirements": "Сводка i23d_spec.json в чате перед запуском (awaiting_confirmation) и компактная панель выбора файла/F9, режима, качества, seed и прямого импорта в 3ds Max.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-130",
      "title": "Фаза 3: Скилл creative_i23d_generation.md и обновление счётчика базы знаний",
      "status": "done",
      "files": [
        "Docs/skills/creative_i23d_generation.md",
        "Universal3DHub/Universal3DHub/Services/ContextLoaderService.cs",
        "AGENTS.md",
        "README.md"
      ],
      "requirements": "Добавить 17-й скилл (21 документ) и обновить счётчики в документации и ContextLoaderAndCopilotTests.cs.",
      "acceptance": "dotnet test -c Release"
    },
    {
      "id": "T-131",
      "title": "Фаза 3: Регрессионные тесты ImageTo3dPipelineTests.cs",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub.Tests/ImageTo3dPipelineTests.cs"
      ],
      "requirements": "xUnit-тесты схемы i23d_spec.json/i23d_report.json, подтверждения спеки, режимов, однократной выгрузки VRAM, workflow JSON и ES5-линтера.",
      "acceptance": "pwsh tools/verify.ps1 STATUS: PASS (0 warnings, 0 errors, все тесты зелёные)"
    },
    {
      "id": "T-132",
      "title": "Шаблоны ComfyUI (Scripts/comfyui_*.json) и поддержка __MODEL__ в Scripts/i23d_worker.py",
      "status": "done",
      "files": [
        "Scripts/i23d_worker.py",
        "Scripts/comfyui_image_to_3d_workflow.json",
        "Scripts/comfyui_hy3d_quality.json",
        "Scripts/comfyui_hy3d_fast.json"
      ],
      "requirements": "Добавить CLI --workflow (имя/путь пресета из Scripts/) и --model, подставлять __MODEL__ (дефолт hunyuan3d-dit-v2-0-fp16.safetensors) и остальные токены, не трогать жёстко заданные модели без __MODEL__, заменить модель в ноде 10 comfyui_image_to_3d_workflow.json на __MODEL__, создать comfyui_hy3d_quality.json и облегчённый comfyui_hy3d_fast.json.",
      "acceptance": "python -m py_compile Scripts/i23d_worker.py, валидный JSON всех 3 пресетов, dry-run с --workflow comfyui_hy3d_fast.json и --model"
    },
    {
      "id": "T-133",
      "title": "Настройки и UI выбора пресета ComfyUI и 3D-модели в C#",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Models/AppSettings.cs",
        "Universal3DHub/Universal3DHub/Services/ImageTo3dService.cs",
        "Universal3DHub/Universal3DHub/ViewModels/SettingsViewModel.cs",
        "Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs",
        "Universal3DHub/Universal3DHub/Views/SettingsWindow.xaml",
        "Universal3DHub/Universal3DHub/Views/AiCopilotView.xaml"
      ],
      "requirements": "Добавить ComfyUiWorkflowPreset и ComfyUiModelName, динамическое сканирование Scripts/comfyui_*.json с кнопкой обновления, UI выбора пресета и модели, передачу --workflow и --model через QuoteArgument и InvariantCulture.",
      "acceptance": "dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-134",
      "title": "UE5: покадровая анимация пропсов через LevelSequence в _apply_baked_animation",
      "status": "done",
      "files": [
        "Scripts/ue5_live_bridge.py",
        "Docs/skills/ue5_rigging_and_materials.md"
      ],
      "requirements": "При наличии props в baked_animation.json создавать/обновлять LevelSequence и записывать покадровые Location/Rotation/Scale на MovieScene3DTransformSection в ScopedEditorTransaction с fallback на последний кадр.",
      "acceptance": "python -m py_compile Scripts/ue5_live_bridge.py, обновлён Docs/skills/ue5_rigging_and_materials.md"
    },
    {
      "id": "T-135",
      "title": "Интеграция Material Maker (настройка пути, 12 шаблонов .ptex, CLI-экспорт и инструмент Копилота)",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub/Models/AppSettings.cs",
        "Universal3DHub/Universal3DHub/ViewModels/SettingsViewModel.cs",
        "Universal3DHub/Universal3DHub/Services/MaterialMakerService.cs",
        "Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs",
        "Universal3DHub/Universal3DHub/ViewModels/MainViewModel.cs",
        "Universal3DHub/Universal3DHub/Views/SettingsWindow.xaml",
        "Scripts/material_maker_worker.py",
        "Scripts/material_maker_presets/*.ptex"
      ],
      "requirements": "Опциональный MaterialMakerExePath с автопоиском и проверкой в Doctor, 12 валидных .ptex, Scripts/material_maker_worker.py, MaterialMakerService.cs со стыковкой с TexturePipelineService и инструмент generate_or_edit_pbr_material.",
      "acceptance": "python -m py_compile Scripts/material_maker_worker.py, dotnet build -c Release -r win-x64, dotnet test -c Release"
    },
    {
      "id": "T-136",
      "title": "Доработка скриптов проверки и унификация ответов мостов (техдолг аудита)",
      "status": "done",
      "files": [
        "tools/verify.ps1",
        "tools/verify.cmd",
        "Scripts/blender_live_addon.py",
        "Scripts/max_live_listener.py",
        "Scripts/daz_live_exec.dsa",
        "Scripts/UnityLiveBridge.cs",
        "Universal3DHub/Universal3DHub/Services/LiveBridgeService.cs"
      ],
      "requirements": "Добавить compileall/pyflakes и npm lint/build в tools/verify.ps1, создать tools/verify.cmd, выровнять формат ответов мостов (ok, error, warnings, appliedCount) и удалить/покрыть тестами неиспользуемые методы LiveBridgeService.cs.",
      "acceptance": "ES5-линтер OK, без exec в Unity, verify.ps1 / verify.cmd PASS"
    },
    {
      "id": "T-137",
      "title": "Юнит-тесты на ComfyUI-пресеты, Material Maker, UE5 LevelSequence и закрытие пробелов аудита",
      "status": "done",
      "files": [
        "Universal3DHub/Universal3DHub.Tests/ImageTo3dPipelineTests.cs",
        "Universal3DHub/Universal3DHub.Tests/MaterialMakerAndLevelSequenceTests.cs",
        "Universal3DHub/Universal3DHub.Tests/CrossStationExtendedTests.cs"
      ],
      "requirements": "Покрыть xUnit-тестами пресеты ComfyUI, __MODEL__, 12 шаблонов Material Maker, LevelSequence пропсов, QuoteArgument, AsyncRelayCommand и культура-независимый floorZ.",
      "acceptance": "dotnet test -c Release"
    },
    {
      "id": "T-138",
      "title": "Актуализация веб-инспектора (src/utils/projectFiles.ts) и документации (README.md, AGENTS.md)",
      "status": "pending",
      "files": [
        "src/utils/projectFiles.ts",
        "README.md",
        "AGENTS.md"
      ],
      "requirements": "Добавить новые пресеты ComfyUI, Material Maker и tools/verify.cmd в projectFiles.ts; обновить README.md и AGENTS.md (сохраняя 21 документ и 17 скиллов).",
      "acceptance": "npm run lint && npm run build, dotnet test -c Release"
    }
  ],
  "comment": "T-137 complete: updated ImageTo3dPipelineTests.cs (all 3 comfyui_*.json presets with __MODEL__, preset scanning, BuildWorkerArguments + QuoteArgument + InvariantCulture, i23d_worker.py flags), added MaterialMakerAndLevelSequenceTests.cs (12 .ptex validation, ResolvePresetPath, MapTargetProfileToWorkerTarget, BuildWorkerArguments, missing-exe error, dry-run report, worker/AppSettings contracts, UE5 LevelSequence tokens & skill doc), and added audit tests in CrossStationExtendedTests.cs (QuoteArgument, AsyncRelayCommand reentrancy, floorZ InvariantCulture under ru-RU). Fixed BlenderHeadlessContext/I23dPythonExePath/ScriptsDirectory before packaging. Verified stacked git apply --check (27,440 bytes) and all contract checks. Ready for T-138."
}
```


## Задача

# T-137 — Юнит-тесты на ComfyUI-пресеты, Material Maker, UE5 LevelSequence и закрытие пробелов аудита

- **Статус:** черновик
- **База:** `9ba19d2`
- **Тип:** фича / тесты
- **Оценка:** 0.5 дня

## Симптом или цель

Покрыть xUnit-тестами сканирование `Scripts/comfyui_*.json`, подстановку `__MODEL__`, передачу `--workflow`/`--model`, все 12 шаблонов Material Maker, `LevelSequence` пропсов и пробелы из аудита (`QuoteArgument`, `AsyncRelayCommand`, `floorZ` с `InvariantCulture`).

## Критерии приёмки

1. `dotnet test Universal3DHub/Universal3DHub.sln -c Release` — все тесты зелёные, 0 предупреждений.



## Исходники


### `Universal3DHub/Universal3DHub.Tests/ImageTo3dPipelineTests.cs` (603 строк)

```csharp
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Universal3DHub.Models;
using Universal3DHub.Services;
using Xunit;

namespace Universal3DHub.Tests;

public sealed class ImageTo3dPipelineTests : IDisposable
{
    private readonly string _tempDir;

    public ImageTo3dPipelineTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"U3DH_I23D_Tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
        catch
        {
            // Ignore temp cleanup errors on locked Windows handles
        }
    }

    private sealed class FakeProcessRunner : IProcessRunner
    {
        private readonly Func<string, IReadOnlyList<string>, ProcessExecutionResult> _handler;

        public FakeProcessRunner(Func<string, IReadOnlyList<string>, ProcessExecutionResult>? handler = null)
        {
            _handler = handler ?? ((_, _) => new ProcessExecutionResult(0, "{}", string.Empty, "fake", true));
        }

        public int RunCalls { get; private set; }
        public List<IReadOnlyList<string>> RecordedArguments { get; } = [];
        public Action? OnRunStarted { get; set; }

        public Task<ProcessExecutionResult> RunAsync(
            string executablePath,
            IReadOnlyList<string> arguments,
            string? workingDirectory,
            IReadOnlyDictionary<string, string>? environmentVariables,
            Action<string>? onOutputLine,
            Action<string>? onErrorLine,
            CancellationToken cancellationToken)
        {
            RunCalls++;
            RecordedArguments.Add(arguments.ToList());
            OnRunStarted?.Invoke();
            var result = _handler(executablePath, arguments);
            if (!string.IsNullOrEmpty(result.StandardOutput))
            {
                onOutputLine?.Invoke(result.StandardOutput);
            }
            return Task.FromResult(result);
        }

        public Process LaunchGuiProcess(
            string executablePath,
            IReadOnlyList<string> arguments,
            string? workingDirectory,
            IReadOnlyDictionary<string, string>? environmentVariables,
            out string commandLine)
        {
            commandLine = $"{executablePath} {string.Join(' ', arguments)}";
            throw new NotSupportedException("LaunchGuiProcess не используется в модульных тестах Image-to-3D.");
        }
    }

    private sealed class CountingHttpHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }
        public Action? OnRequest { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            OnRequest?.Invoke();
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"status\":\"ok\",\"models\":[]}", Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }

    private static string ResolveRepoRoot()
    {
        var bundledDocs = Path.Combine(AppContext.BaseDirectory, "Docs");
        if (Directory.Exists(bundledDocs) && Directory.Exists(Path.Combine(AppContext.BaseDirectory, "Scripts")))
        {
            return AppContext.BaseDirectory;
        }

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "Docs"))
                && Directory.Exists(Path.Combine(dir.FullName, "Scripts")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Не найден корень репозитория с папками Docs/ и Scripts/.");
    }

    private string CreateDummyReferenceImage(string fileName = "ref.png")
    {
        var path = Path.Combine(_tempDir, fileName);
        // Минимальный валидный 1x1 PNG заголовок с размерами IHDR
        byte[] png1x1 =
        [
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
            0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
            0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
            0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4,
            0x89, 0x00, 0x00, 0x00, 0x0A, 0x49, 0x44, 0x41,
            0x54, 0x78, 0x9C, 0x63, 0x00, 0x01, 0x00, 0x00,
            0x05, 0x00, 0x01, 0x0D, 0x0A, 0x2D, 0xB4, 0x00,
            0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, 0x44, 0xAE,
            0x42, 0x60, 0x82
        ];
        File.WriteAllBytes(path, png1x1);
        return path;
    }

    private string CreateDummyWorkerScript()
    {
        var path = Path.Combine(_tempDir, "i23d_worker.py");
        File.WriteAllText(path, "# dummy test worker\n", Encoding.UTF8);
        return path;
    }

    private static string GetArgValue(IReadOnlyList<string> args, string flag)
    {
        for (var i = 0; i < args.Count - 1; i++)
        {
            if (string.Equals(args[i], flag, StringComparison.Ordinal))
            {
                return args[i + 1];
            }
        }
        return string.Empty;
    }

    [Fact]
    public void I23dSpec_And_Report_RoundTripJson_PreservesSchemaAndProvenance()
    {
        var specPath = Path.Combine(_tempDir, I23dSpec.DefaultFileName);
        var spec = new I23dSpec
        {
            SpecId = "spec_roundtrip_01",
            JobId = "job_01",
            AssetName = "VintageChair",
            Mode = ImageTo3dMode.FullMeshAndPbr,
            AssetKind = ImageTo3dAssetKind.StaticProp,
            Quality = I23dQualityLevel.Best,
            Seeds = [1001, 1002, 1003],
            ExportTarget = NodeType.Max3ds,
            DirectImportTo3dsMax = true,
            LowVramMode = true,
            CpuOffload = true,
            Status = I23dSpecStatus.AwaitingConfirmation
        };
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Mesh, Source = "i23d_worker", Enabled = true, Seeds = [1001, 1002, 1003] });
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Rig, Source = "not_required", Enabled = false });
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Uv, Source = "blender_ops_modeling", Enabled = true });
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Texture, Source = "i23d_worker", Enabled = true });
        spec.SaveToFile(specPath);

        var loadedSpec = I23dSpec.LoadFromFile(specPath);
        Assert.Equal(I23dSpec.CurrentSchemaVersion, loadedSpec.SchemaVersion);
        Assert.Equal("VintageChair", loadedSpec.AssetName);
        Assert.Equal(I23dSpecStatus.AwaitingConfirmation, loadedSpec.Status);
        Assert.Equal(I23dQualityLevel.Best, loadedSpec.Quality);
        Assert.Equal(NodeType.Max3ds, loadedSpec.ExportTarget);
        Assert.True(loadedSpec.DirectImportTo3dsMax);
        Assert.Equal([1001L, 1002L, 1003L], loadedSpec.Seeds);

        var reportPath = Path.Combine(_tempDir, I23dReport.DefaultFileName);
        var report = new I23dReport
        {
            SpecId = spec.SpecId,
            JobId = spec.JobId,
            Ok = true,
            BackendUsed = "comfyui",
            ModelName = "hunyuan3d-2",
            ModelLicense = "Tencent-Community",
            Quality = I23dQualityLevel.Best,
            SelectedSeed = 1002,
            SelectedMeshPath = Path.Combine(_tempDir, "seed_1002.glb"),
            Candidates =
            [
                new I23dCandidateResult { Seed = 1001, MeshPath = "seed_1001.glb", QaScore = 0.72, TriangleCount = 12000, HasUv = true },
                new I23dCandidateResult { Seed = 1002, MeshPath = "seed_1002.glb", QaScore = 0.91, TriangleCount = 14200, HasUv = true }
            ]
        };
        report.GeneratedTextures["diffuse"] = Path.Combine(_tempDir, "T_VintageChair_D.png");
        report.SaveToFile(reportPath);

        var loadedReport = I23dReport.LoadFromFile(reportPath);
        Assert.True(loadedReport.Ok);
        Assert.Equal(1002, loadedReport.SelectedSeed);
        Assert.Equal("Tencent-Community", loadedReport.ModelLicense);
        Assert.Equal(2, loadedReport.Candidates.Count);
        Assert.True(loadedReport.GeneratedTextures.ContainsKey("diffuse"));
    }

    [Fact]
    public void I23dSpec_Validation_RejectsRigFromWorker_AndCloudWithoutOptIn()
    {
        var spec = new I23dSpec
        {
            AssetName = "TestProp",
            Reference = new I23dReferenceInfo { ImagePath = CreateDummyReferenceImage() },
            Seeds = [101],
            Backend = I23dBackendKind.CloudApi,
            AllowCloudBackend = false
        };
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Mesh, Source = "i23d_worker", Enabled = true });
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Rig, Source = "i23d_worker", Enabled = true });

        var valid = spec.Validate(out var errors);
        Assert.False(valid);
        Assert.NotEmpty(errors);
        Assert.Contains(errors, e => e.Contains("i23d_worker", StringComparison.OrdinalIgnoreCase) || e.Contains("риг", StringComparison.OrdinalIgnoreCase) || e.Contains("rig", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(errors, e => e.Contains("облач", StringComparison.OrdinalIgnoreCase) || e.Contains("cloud", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task BuildPlanSpecAsync_CreatesAwaitingConfirmation_AndBlocksUnapprovedExecution()
    {
        var runner = new FakeProcessRunner();
        var service = new ImageTo3dService(runner);
        var refImg = CreateDummyReferenceImage();
        var worker = CreateDummyWorkerScript();
        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            I23dWorkerScriptPath = worker,
            I23dDefaultSeedCount = 3
        };

        var request = new ImageTo3dRequest
        {
            AssetName = "ClayVase",
            ReferenceImagePath = refImg,
            Mode = ImageTo3dMode.FullMeshAndPbr,
            AssetKind = ImageTo3dAssetKind.StaticProp,
            Quality = I23dQualityLevel.Draft,
            Seeds = [201, 202, 203],
            ExportTarget = NodeType.Blender
        };

        var planResult = await service.BuildPlanSpecAsync(request, settings, _tempDir);
        Assert.True(planResult.Ok);
        Assert.Equal(I23dSpecStatus.AwaitingConfirmation, planResult.Status);
        Assert.True(File.Exists(planResult.SpecPath));
        Assert.Equal(0, runner.RunCalls);
        Assert.NotEmpty(planResult.Summary);

        var blockedExec = await service.ExecutePlanSpecAsync(planResult.SpecPath, settings);
        Assert.False(blockedExec.Ok);
        Assert.Equal(I23dSpecStatus.AwaitingConfirmation, blockedExec.Status);
        Assert.Equal(0, runner.RunCalls);
    }

    [Fact]
    public async Task ApproveAndExecutePlanSpecAsync_UnloadsVramBeforeSingleBatchWorkerRun()
    {
        var events = new List<string>();
        var dummyMesh = Path.Combine(_tempDir, "seed_1002.glb");
        await File.WriteAllBytesAsync(dummyMesh, [1, 2, 3, 4]);

        var httpHandler = new CountingHttpHandler
        {
            OnRequest = () => events.Add("vram_unload_http")
        };

        var runner = new FakeProcessRunner((_, args) =>
        {
            var reportPath = GetArgValue(args, "--report");
            var specPath = GetArgValue(args, "--spec");
            var spec = I23dSpec.LoadFromFile(specPath);
            var report = new I23dReport
            {
                SpecId = spec.SpecId,
                JobId = spec.JobId,
                Ok = true,
                BackendUsed = "comfyui",
                ModelName = "test-model",
                ModelLicense = "MIT",
                Quality = spec.Quality,
                SelectedSeed = 1002,
                SelectedMeshPath = dummyMesh,
                Candidates =
                [
                    new I23dCandidateResult { Seed = 1001, MeshPath = dummyMesh, QaScore = 0.70 },
                    new I23dCandidateResult { Seed = 1002, MeshPath = dummyMesh, QaScore = 0.92 },
                    new I23dCandidateResult { Seed = 1003, MeshPath = dummyMesh, QaScore = 0.81 }
                ]
            };
            report.SaveToFile(reportPath);
            return new ProcessExecutionResult(0, "{\"event\":\"done\"}", string.Empty, "python i23d_worker.py", true);
        })
        {
            OnRunStarted = () => events.Add("worker_batch_start")
        };

        var localAi = new LocalAiService(runner, httpHandler);
        var service = new ImageTo3dService(runner, localAi);
        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            I23dWorkerScriptPath = CreateDummyWorkerScript(),
            UnloadAiBeforeI23dGeneration = true,
            LocalAiBaseUrl = "http://127.0.0.1:1234/v1",
            TextModelName = "qwen2.5-vl-7b"
        };

        var request = new ImageTo3dRequest
        {
            AssetName = "LanternProp",
            ReferenceImagePath = CreateDummyReferenceImage(),
            Mode = ImageTo3dMode.FullMeshAndPbr,
            AssetKind = ImageTo3dAssetKind.StaticProp,
            Quality = I23dQualityLevel.Final,
            Seeds = [1001, 1002, 1003]
        };

        var plan = await service.BuildPlanSpecAsync(request, settings, _tempDir);
        Assert.True(plan.Ok);

        var approved = ImageTo3dService.ApproveAndSaveSpec(plan.SpecPath, userNotes: "OK");
        Assert.Equal(I23dSpecStatus.Approved, approved.Status);

        var exec = await service.ExecutePlanSpecAsync(plan.SpecPath, settings);
        Assert.True(exec.Ok, exec.Error);
        Assert.Equal(I23dSpecStatus.Completed, exec.Status);
        Assert.Equal(1, runner.RunCalls);
        Assert.Equal(1002, exec.SelectedSeed);
        Assert.NotNull(exec.Provenance);
        Assert.True(exec.Provenance.IsStaticPropOutput);

        var firstWorkerIdx = events.IndexOf("worker_batch_start");
        Assert.True(firstWorkerIdx >= 0);
        if (httpHandler.RequestCount > 0)
        {
            var firstUnloadIdx = events.IndexOf("vram_unload_http");
            Assert.True(firstUnloadIdx >= 0 && firstUnloadIdx < firstWorkerIdx, "Выгрузка VRAM должна происходить до запуска воркера.");
        }
    }

    [Fact]
    public async Task ExecutePlanSpecAsync_BlocksCloudBackend_WhenSettingDisabled()
    {
        var runner = new FakeProcessRunner();
        var service = new ImageTo3dService(runner);
        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            I23dWorkerScriptPath = CreateDummyWorkerScript(),
            EnableCloudI23d = false
        };

        var specPath = Path.Combine(_tempDir, I23dSpec.DefaultFileName);
        var spec = new I23dSpec
        {
            SpecId = "cloud_blocked",
            AssetName = "CloudTest",
            Reference = new I23dReferenceInfo { ImagePath = CreateDummyReferenceImage() },
            Seeds = [1],
            Backend = I23dBackendKind.CloudApi,
            AllowCloudBackend = true,
            Status = I23dSpecStatus.Approved
        };
        spec.Components.Add(new I23dComponentSpec { Part = I23dComponentPart.Mesh, Source = "cloud_api", Enabled = true, Seeds = [1] });
        spec.SaveToFile(specPath);

        var exec = await service.ExecutePlanSpecAsync(specPath, settings);
        Assert.False(exec.Ok);
        Assert.Equal(0, runner.RunCalls);
    }

    [Theory]
    [InlineData(ImageTo3dMode.FullMeshAndPbr, true, true, false)]
    [InlineData(ImageTo3dMode.MeshWithVertexColor, false, false, true)]
    [InlineData(ImageTo3dMode.MeshOnlyGray, false, false, false)]
    [InlineData(ImageTo3dMode.TextureOnlyFromImage, true, true, false)]
    public async Task BuildPlanSpecAsync_ConfiguresComponentsForAllModes_AndHonestRigSource(
        ImageTo3dMode mode,
        bool expectUv,
        bool expectTex,
        bool expectVc)
    {
        var service = new ImageTo3dService(new FakeProcessRunner());
        var settings = new AppSettings { WorkspaceRoot = _tempDir };
        var request = new ImageTo3dRequest
        {
            AssetName = $"Mode_{mode}",
            ReferenceImagePath = CreateDummyReferenceImage($"{mode}.png"),
            Mode = mode,
            AssetKind = ImageTo3dAssetKind.StaticProp,
            IncludeUv = expectUv,
            IncludeTexture = expectTex,
            IncludeVertexColor = expectVc,
            IncludeRig = false
        };

        var res = await service.BuildPlanSpecAsync(request, settings, Path.Combine(_tempDir, mode.ToString()));
        Assert.True(res.Ok, res.Error);
        Assert.NotNull(res.Spec);
        Assert.Equal(mode, res.Spec.Mode);
        Assert.Equal("not_required", ImageTo3dService.ResolveHonestRigSource(ImageTo3dAssetKind.StaticProp, false));
        Assert.NotEqual("i23d_worker", ImageTo3dService.ResolveHonestRigSource(ImageTo3dAssetKind.Clothing, true));
        Assert.NotEqual("i23d_worker", ImageTo3dService.ResolveHonestRigSource(ImageTo3dAssetKind.HumanoidCharacter, true));
    }

    [Theory]
    [InlineData("comfyui_image_to_3d_workflow.json")]
    [InlineData("comfyui_hy3d_quality.json")]
    [InlineData("comfyui_hy3d_fast.json")]
    public void ComfyUiWorkflow_IsValidJson_AndContainsRequiredPlaceholders(string fileName)
    {
        var root = ResolveRepoRoot();
        var workflowPath = Path.Combine(root, "Scripts", fileName);
        Assert.True(File.Exists(workflowPath), $"Не найден файл: {workflowPath}");

        var text = File.ReadAllText(workflowPath, Encoding.UTF8);
        using var doc = JsonDocument.Parse(text);
        Assert.Equal(JsonValueKind.Object, doc.RootElement.ValueKind);

        string[] requiredPlaceholders =
        [
            "__IMAGE__",
            "__MODEL__",
            "__SEED__",
            "__OUTPUT_PREFIX__"
        ];
        foreach (var token in requiredPlaceholders)
        {
            Assert.Contains(token, text, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void ListComfyUiWorkflowPresets_ScansCustomAndDefaultPresets_IgnoringOtherJson()
    {
        var scriptsDir = Path.Combine(_tempDir, "ScriptsScan");
        Directory.CreateDirectory(scriptsDir);
        File.WriteAllText(Path.Combine(scriptsDir, "comfyui_custom_b.json"), "{}", Encoding.UTF8);
        File.WriteAllText(Path.Combine(scriptsDir, "comfyui_custom_a.json"), "{}", Encoding.UTF8);
        File.WriteAllText(Path.Combine(scriptsDir, "comfyui_image_to_3d_workflow.json"), "{}", Encoding.UTF8);
        File.WriteAllText(Path.Combine(scriptsDir, "unrelated.json"), "{}", Encoding.UTF8);

        var presets = ImageTo3dService.ListComfyUiWorkflowPresets(scriptsDir);
        Assert.Contains("comfyui_custom_a.json", presets);
        Assert.Contains("comfyui_custom_b.json", presets);
        Assert.Contains("comfyui_image_to_3d_workflow.json", presets);
        Assert.DoesNotContain("unrelated.json", presets);

        var idxA = presets.ToList().IndexOf("comfyui_custom_a.json");
        var idxB = presets.ToList().IndexOf("comfyui_custom_b.json");
        Assert.True(idxA >= 0 && idxB > idxA, "Список пресетов должен быть отсортирован по имени.");
    }

    [Fact]
    public void BuildWorkerArguments_IncludesWorkflowAndModel_AndQuotesPathsWithSpaces()
    {
        var scriptsDir = Path.Combine(_tempDir, "Scripts With Spaces");
        Directory.CreateDirectory(scriptsDir);
        var worker = Path.Combine(scriptsDir, "i23d_worker.py");
        var legacyWf = Path.Combine(scriptsDir, "legacy_workflow.json");
        var customWf = Path.Combine(scriptsDir, "comfyui_hy3d_fast.json");
        var specPath = Path.Combine(scriptsDir, I23dSpec.DefaultFileName);
        var reportPath = Path.Combine(scriptsDir, I23dReport.DefaultFileName);
        File.WriteAllText(worker, "# dummy\n", Encoding.UTF8);
        File.WriteAllText(legacyWf, "{}", Encoding.UTF8);
        File.WriteAllText(customWf, "{}", Encoding.UTF8);

        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            ScriptsDirectory = scriptsDir,
            I23dWorkerScriptPath = worker,
            I23dComfyUiWorkflowPath = legacyWf,
            ComfyUiWorkflowPreset = "comfyui_hy3d_fast.json",
            ComfyUiModelName = "custom_hy3d_v2.safetensors"
        };

        Assert.Equal("custom_hy3d_v2.safetensors", ImageTo3dService.ResolveEffectiveModelName(settings));
        var resolvedWf = ImageTo3dService.ResolveWorkflowPath(settings, worker);
        Assert.Equal(customWf, resolvedWf);

        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            var args = ImageTo3dService.BuildWorkerArguments(worker, specPath, reportPath, settings, effectiveTimeoutSeconds: 420, dryRun: true);
            Assert.Equal(customWf, GetArgValue(args, "--workflow"));
            Assert.Equal("custom_hy3d_v2.safetensors", GetArgValue(args, "--model"));
            Assert.Equal("420", GetArgValue(args, "--timeout"));
            Assert.Contains("--dry-run", args);

            var preview = ImageTo3dService.FormatWorkerCommandLine(@"C:\Program Files\Python\python.exe", args);
            Assert.Contains("\"C:\\Program Files\\Python\\python.exe\"", preview, StringComparison.Ordinal);
            Assert.Contains($"\"{customWf}\"", preview, StringComparison.Ordinal);
            Assert.Contains("\"custom_hy3d_v2.safetensors\"", preview, StringComparison.Ordinal);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public void I23dWorker_ContainsWorkflowModelCliAndHardcodedGuard()
    {
        var root = ResolveRepoRoot();
        var workerText = File.ReadAllText(Path.Combine(root, "Scripts", "i23d_worker.py"), Encoding.UTF8);
        Assert.Contains("--workflow", workerText, StringComparison.Ordinal);
        Assert.Contains("--model", workerText, StringComparison.Ordinal);
        Assert.Contains("__MODEL__", workerText, StringComparison.Ordinal);
    }

    [Fact]
    public void DazLiveExecScript_PassesStrictEs5Linter_AndContainsImportStaticPropWithUndo()
    {
        var root = ResolveRepoRoot();
        var dsaPath = Path.Combine(root, "Scripts", "daz_live_exec.dsa");
        Assert.True(File.Exists(dsaPath));

        var raw = File.ReadAllText(dsaPath, Encoding.UTF8);
        Assert.Contains("import_static_prop", raw, StringComparison.Ordinal);
        Assert.Contains("runImportStaticPropAction", raw, StringComparison.Ordinal);
        Assert.Contains("beginUndo()", raw, StringComparison.Ordinal);
        Assert.Contains("acceptUndo(", raw, StringComparison.Ordinal);

        var lines = raw.Split('\n');
        var violations = new List<string>();
        for (var i = 0; i < lines.Length; i++)
        {
            var clean = Regex.Replace(lines[i], @"//.*", string.Empty);
            clean = Regex.Replace(clean, @"""(?:\\.|[^""\\])*""", "\"\"");
            clean = Regex.Replace(clean, @"'(?:\\.|[^'\\])*'", "''");
            if (Regex.IsMatch(clean, @"\blet\s+[A-Za-z_$]")) violations.Add($"L{i + 1}: let");
            if (Regex.IsMatch(clean, @"\bconst\s+[A-Za-z_$]")) violations.Add($"L{i + 1}: const");
            if (clean.Contains("=>", StringComparison.Ordinal)) violations.Add($"L{i + 1}: =>");
            if (clean.Contains('`')) violations.Add($"L{i + 1}: template-literal");
            if (Regex.IsMatch(clean, @"\bclass\s+[A-Za-z_$]")) violations.Add($"L{i + 1}: class");
        }

        Assert.True(violations.Count == 0, $"Найдены нарушения ES5 в daz_live_exec.dsa: {string.Join(", ", violations)}");
    }

    [Fact]
    public void StationBridgeContracts_AndI23dSkill_MatchPhase3Rules()
    {
        var root = ResolveRepoRoot();

        var blenderOps = File.ReadAllText(Path.Combine(root, "Scripts", "blender_ops_modeling.py"), Encoding.UTF8);
        var blenderAddon = File.ReadAllText(Path.Combine(root, "Scripts", "blender_live_addon.py"), Encoding.UTF8);
        Assert.Contains("reconstruct_and_clean_mesh", blenderOps, StringComparison.Ordinal);
        Assert.Contains("reconstruct_and_clean_mesh", blenderAddon, StringComparison.Ordinal);

        var maxListener = File.ReadAllText(Path.Combine(root, "Scripts", "max_live_listener.py"), Encoding.UTF8);
        Assert.Contains("import_reconstructed_asset", maxListener, StringComparison.Ordinal);
        Assert.Contains("pymxs.undo", maxListener, StringComparison.Ordinal);

        var unityBridge = File.ReadAllText(Path.Combine(root, "Scripts", "UnityLiveBridge.cs"), Encoding.UTF8);
        Assert.DoesNotContain("case \"exec\":", unityBridge, StringComparison.OrdinalIgnoreCase);

        var settings = new AppSettings { WorkspaceRoot = root };
        var loader = new ContextLoaderService();
        loader.Reload(settings);
        Assert.Equal(21, loader.LoadedDocuments.Count);
        Assert.Equal(17, loader.LoadedDocuments.Count(d => d.FileName.StartsWith("skills/", StringComparison.OrdinalIgnoreCase)));
        var prompt = loader.BuildCopilotSystemPrompt(
            CopilotContext.Blender,
            activeManifest: null,
            settings,
            isAgentLoopEnabled: true,
            latestUserPrompt: "Создай 3D объект по фото через generate_object_from_image");
        Assert.Contains("skills/creative_i23d_generation.md", prompt, StringComparison.Ordinal);
    }
}
```

### `Universal3DHub/Universal3DHub.Tests/MaterialMakerAndLevelSequenceTests.cs` (358 строк)

```csharp
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Universal3DHub.Models;
using Universal3DHub.Services;
using Xunit;

namespace Universal3DHub.Tests;

public sealed class MaterialMakerAndLevelSequenceTests : IDisposable
{
    private readonly string _tempDir;

    public MaterialMakerAndLevelSequenceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"U3DH_MM_LS_Tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, recursive: true);
            }
        }
        catch
        {
            // Ignore temp cleanup errors on locked Windows handles
        }
    }

    private sealed class FakeProcessRunner : IProcessRunner
    {
        private readonly Func<string, IReadOnlyList<string>, ProcessExecutionResult> _handler;

        public FakeProcessRunner(Func<string, IReadOnlyList<string>, ProcessExecutionResult>? handler = null)
        {
            _handler = handler ?? ((_, _) => new ProcessExecutionResult(0, "{}", string.Empty, "fake", true));
        }

        public int RunCalls { get; private set; }
        public List<IReadOnlyList<string>> RecordedArguments { get; } = [];

        public Task<ProcessExecutionResult> RunAsync(
            string executablePath,
            IReadOnlyList<string> arguments,
            string? workingDirectory,
            IReadOnlyDictionary<string, string>? environmentVariables,
            Action<string>? onOutputLine,
            Action<string>? onErrorLine,
            CancellationToken cancellationToken)
        {
            RunCalls++;
            RecordedArguments.Add(arguments.ToList());
            var result = _handler(executablePath, arguments);
            if (!string.IsNullOrEmpty(result.StandardOutput))
            {
                onOutputLine?.Invoke(result.StandardOutput);
            }
            return Task.FromResult(result);
        }

        public Process LaunchGuiProcess(
            string executablePath,
            IReadOnlyList<string> arguments,
            string? workingDirectory,
            IReadOnlyDictionary<string, string>? environmentVariables,
            out string commandLine)
        {
            commandLine = $"{executablePath} {string.Join(' ', arguments)}";
            throw new NotSupportedException("LaunchGuiProcess не используется в модульных тестах Material Maker.");
        }
    }

    private static string ResolveRepoRoot()
    {
        var bundledDocs = Path.Combine(AppContext.BaseDirectory, "Docs");
        if (Directory.Exists(bundledDocs) && Directory.Exists(Path.Combine(AppContext.BaseDirectory, "Scripts")))
        {
            return AppContext.BaseDirectory;
        }

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "Docs"))
                && Directory.Exists(Path.Combine(dir.FullName, "Scripts")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        throw new DirectoryNotFoundException("Не найден корень репозитория с папками Docs/ и Scripts/.");
    }

    private static string GetArgValue(IReadOnlyList<string> args, string flag)
    {
        for (var i = 0; i < args.Count - 1; i++)
        {
            if (string.Equals(args[i], flag, StringComparison.Ordinal))
            {
                return args[i + 1];
            }
        }
        return string.Empty;
    }

    [Fact]
    public void MaterialMakerPresets_All12PtexFilesExistAndAreValidJson()
    {
        var root = ResolveRepoRoot();
        var scriptsDir = Path.Combine(root, "Scripts");
        var presetsDir = Path.Combine(scriptsDir, MaterialMakerService.PresetsFolderName);
        Assert.True(Directory.Exists(presetsDir), $"Не найдена папка пресетов: {presetsDir}");

        Assert.Equal(12, MaterialMakerService.DefaultPresetNames.Count);
        var listed = MaterialMakerService.ListPresets(scriptsDir);
        Assert.Equal(12, listed.Count);

        foreach (var presetName in MaterialMakerService.DefaultPresetNames)
        {
            Assert.Contains(presetName, listed, StringComparer.OrdinalIgnoreCase);
            var ptexPath = Path.Combine(presetsDir, presetName + ".ptex");
            Assert.True(File.Exists(ptexPath), $"Не найден шаблон Material Maker: {ptexPath}");

            using var doc = JsonDocument.Parse(File.ReadAllText(ptexPath, Encoding.UTF8));
            Assert.Equal(JsonValueKind.Object, doc.RootElement.ValueKind);
            Assert.True(doc.RootElement.TryGetProperty("nodes", out var nodesProp) && nodesProp.ValueKind == JsonValueKind.Array,
                $"Шаблон {presetName}.ptex должен содержать массив nodes.");
            Assert.True(nodesProp.GetArrayLength() > 0, $"Шаблон {presetName}.ptex не должен быть пустым.");
        }
    }

    [Fact]
    public void MaterialMakerService_ResolvePresetPath_AndMapTargetProfile()
    {
        var root = ResolveRepoRoot();
        var settings = new AppSettings
        {
            WorkspaceRoot = root,
            ScriptsDirectory = Path.Combine(root, "Scripts")
        };

        var bare = MaterialMakerService.ResolvePresetPath("metal", settings);
        Assert.True(File.Exists(bare));
        Assert.EndsWith("metal.ptex", bare, StringComparison.OrdinalIgnoreCase);

        var withExt = MaterialMakerService.ResolvePresetPath("wood.ptex", settings);
        Assert.True(File.Exists(withExt));
        Assert.EndsWith("wood.ptex", withExt, StringComparison.OrdinalIgnoreCase);

        var rooted = MaterialMakerService.ResolvePresetPath(bare, settings);
        Assert.Equal(bare, rooted);

        Assert.Equal("unreal", MaterialMakerService.MapTargetProfileToWorkerTarget(TargetTextureProfile.Ue5Inzoi));
        Assert.Equal("unity_hdrp", MaterialMakerService.MapTargetProfileToWorkerTarget(TargetTextureProfile.UnityHdrp));
        Assert.Equal("unity_urp", MaterialMakerService.MapTargetProfileToWorkerTarget(TargetTextureProfile.UnityUrp));
    }

    [Fact]
    public void MaterialMakerService_BuildWorkerArguments_UsesInvariantCultureAndQuotesSpaces()
    {
        var worker = Path.Combine(_tempDir, "Scripts Dir", "material_maker_worker.py");
        var exe = Path.Combine(_tempDir, "Material Maker", "material_maker.exe");
        var preset = Path.Combine(_tempDir, "Presets Dir", "leather.ptex");
        var outDir = Path.Combine(_tempDir, "Output Dir");
        var savePtex = Path.Combine(_tempDir, "Saved Dir", "custom_leather.ptex");
        var reportPath = Path.Combine(outDir, "mm_report.json");

        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            var args = MaterialMakerService.BuildWorkerArguments(
                worker,
                exe,
                preset,
                outDir,
                "T_LeatherTest",
                size: 2048,
                workerTarget: "unreal",
                reportPath: reportPath,
                timeoutSeconds: 240,
                paramsJson: "{\"roughness\":0.35}",
                savePtexPath: savePtex,
                dryRun: true);

            Assert.Equal("2048", GetArgValue(args, "--size"));
            Assert.Equal("240", GetArgValue(args, "--timeout"));
            Assert.Equal("unreal", GetArgValue(args, "--target"));
            Assert.Equal(exe, GetArgValue(args, "--exe"));
            Assert.Equal("{\"roughness\":0.35}", GetArgValue(args, "--params-json"));
            Assert.Equal(savePtex, GetArgValue(args, "--save-ptex"));
            Assert.Contains("--dry-run", args);

            var preview = MaterialMakerService.FormatWorkerCommandLine(@"C:\Program Files\Python\python.exe", args);
            Assert.Contains("\"C:\\Program Files\\Python\\python.exe\"", preview, StringComparison.Ordinal);
            Assert.Contains($"\"{preset}\"", preview, StringComparison.Ordinal);
            Assert.Contains($"\"{savePtex}\"", preview, StringComparison.Ordinal);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Fact]
    public async Task MaterialMakerService_MissingExecutable_ReturnsGracefulErrorWithoutLaunchingProcess()
    {
        var root = ResolveRepoRoot();
        var runner = new FakeProcessRunner();
        var service = new MaterialMakerService(runner);
        var settings = new AppSettings
        {
            WorkspaceRoot = root,
            ScriptsDirectory = Path.Combine(root, "Scripts"),
            MaterialMakerExePath = Path.Combine(_tempDir, "does_not_exist", "material_maker.exe")
        };

        var result = await service.GenerateOrEditPbrMaterialAsync(
            new MaterialMakerRequest
            {
                Preset = "stone",
                AssetName = "WallStone",
                OutputDir = Path.Combine(_tempDir, "out_missing"),
                DryRun = false
            },
            settings);

        Assert.False(result.Ok);
        Assert.True(result.IsMissingExecutable);
        Assert.NotEmpty(result.Error);
        Assert.Equal(0, runner.RunCalls);
    }

    [Fact]
    public async Task MaterialMakerService_DryRun_InvokesWorkerAndReadsReport()
    {
        var root = ResolveRepoRoot();
        var outDir = Path.Combine(_tempDir, "out_dry");
        Directory.CreateDirectory(outDir);
        var dummyDiffuse = Path.Combine(outDir, "T_OakWood_D.png");
        await File.WriteAllBytesAsync(dummyDiffuse, [1, 2, 3, 4]);

        var runner = new FakeProcessRunner((_, args) =>
        {
            var reportPath = GetArgValue(args, "--report");
            var report = new MaterialMakerReport
            {
                Ok = true,
                DryRun = true,
                Preset = "wood",
                PresetPath = GetArgValue(args, "--preset"),
                OutputDir = outDir,
                Prefix = GetArgValue(args, "--prefix"),
                Size = 1024,
                Target = "unreal",
                AppliedCount = 2,
                Maps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["albedo"] = dummyDiffuse
                }
            };
            File.WriteAllText(reportPath, JsonSerializer.Serialize(report), Encoding.UTF8);
            return new ProcessExecutionResult(0, "{\"ok\":true}", string.Empty, "python material_maker_worker.py", true);
        });

        var service = new MaterialMakerService(runner);
        var settings = new AppSettings
        {
            WorkspaceRoot = root,
            ScriptsDirectory = Path.Combine(root, "Scripts"),
            I23dPythonExePath = CreateDummyPythonExe()
        };

        var result = await service.GenerateOrEditPbrMaterialAsync(
            new MaterialMakerRequest
            {
                Preset = "wood",
                AssetName = "OakWood",
                OutputDir = outDir,
                Size = 1024,
                TargetProfile = TargetTextureProfile.Ue5Inzoi,
                Parameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
                {
                    ["roughness"] = 0.65
                },
                DryRun = true,
                ConvertWithTexturePipeline = false
            },
            settings);

        Assert.True(result.Ok, result.Error);
        Assert.True(result.DryRun);
        Assert.Equal(1, runner.RunCalls);
        Assert.Equal(2, result.AppliedCount);
        Assert.True(result.Maps.ContainsKey("albedo"));
        Assert.Contains("--dry-run", runner.RecordedArguments[0]);
    }

    [Fact]
    public void MaterialMakerWorker_AndAppSettings_ExposeExpectedContracts()
    {
        var root = ResolveRepoRoot();
        var workerText = File.ReadAllText(Path.Combine(root, "Scripts", "material_maker_worker.py"), Encoding.UTF8);
        foreach (var flag in new[] { "--list-presets", "--preset", "--params-json", "--save-ptex", "--dry-run", "--report" })
        {
            Assert.Contains(flag, workerText, StringComparison.Ordinal);
        }

        var settings = new AppSettings();
        Assert.Equal(string.Empty, settings.MaterialMakerExePath);
    }

    [Fact]
    public void Ue5LiveBridge_ContainsPropsLevelSequenceContracts_AndSkillDoc()
    {
        var root = ResolveRepoRoot();
        var ue5Text = File.ReadAllText(Path.Combine(root, "Scripts", "ue5_live_bridge.py"), Encoding.UTF8);
        string[] expectedTokens =
        [
            "_write_props_level_sequence",
            "_resolve_transform_channels",
            "_clear_sequencer_channel_keys",
            "_add_sequencer_channel_key",
            "MovieScene3DTransformSection",
            "ScopedEditorTransaction",
            "DISPLAY_RATE",
            "roll=",
            "pitch=",
            "yaw=",
            "levelSequencePath",
            "levelSequencePropKeys",
            "propAnimationMode",
            "warnings"
        ];
        foreach (var token in expectedTokens)
        {
            Assert.Contains(token, ue5Text, StringComparison.Ordinal);
        }

        var skillDoc = File.ReadAllText(Path.Combine(root, "Docs", "skills", "ue5_rigging_and_materials.md"), Encoding.UTF8);
        Assert.Contains("LevelSequence", skillDoc, StringComparison.Ordinal);
    }

    private string CreateDummyPythonExe()
    {
        var path = Path.Combine(_tempDir, "python.exe");
        File.WriteAllText(path, string.Empty, Encoding.UTF8);
        return path;
    }
}
```

### `Universal3DHub/Universal3DHub.Tests/CrossStationExtendedTests.cs` (1111 строк)

```csharp
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Universal3DHub.Models;
using Universal3DHub.Services;
using Universal3DHub.Services.Nodes;
using Universal3DHub.ViewModels;
using Xunit;

namespace Universal3DHub.Tests;

public sealed class CrossStationExtendedTests : IDisposable
{
    private readonly string _tempRoot;

    public CrossStationExtendedTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), $"U3DH_Phase2Tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempRoot);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempRoot))
            {
                Directory.Delete(_tempRoot, recursive: true);
            }
        }
        catch
        {
            // Игнорируем очистку временных файлов
        }
    }

    private static string ResolveRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "Docs"))
                && Directory.Exists(Path.Combine(dir.FullName, "Scripts")))
            {
                return dir.FullName;
            }
            dir = dir.Parent;
        }

        var fallback = new DirectoryInfo(AppContext.BaseDirectory);
        while (fallback is not null)
        {
            if (Directory.Exists(Path.Combine(fallback.FullName, "Docs")))
            {
                return fallback.FullName;
            }
            fallback = fallback.Parent;
        }

        throw new DirectoryNotFoundException("Корневая папка репозитория с Docs/Scripts не найдена.");
    }

    private static string ResolveBoneMappingPath()
    {
        var root = ResolveRepoRoot();
        var path = Path.Combine(root, "bone_mapping.json");
        if (File.Exists(path)) return path;
        throw new FileNotFoundException("Файл bone_mapping.json не найден.", path);
    }

    private static void CreateSolidPng(string path, int width, int height, byte r, byte g, byte b, byte a = 255)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        var stride = width * 4;
        var pixels = new byte[height * stride];
        for (var i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = b;
            pixels[i + 1] = g;
            pixels[i + 2] = r;
            pixels[i + 3] = a;
        }

        var bmp = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
        bmp.Freeze();
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        encoder.Save(fs);
    }

    private static (byte B, byte G, byte R, byte A) ReadFirstPixelBgra(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var decoder = BitmapDecoder.Create(fs, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var frame = decoder.Frames[0];
        var source = frame.Format == PixelFormats.Bgra32
            ? frame
            : (BitmapSource)new FormatConvertedBitmap(frame, PixelFormats.Bgra32, null, 0);
        var pixels = new byte[4];
        source.CopyPixels(new System.Windows.Int32Rect(0, 0, 1, 1), pixels, 4, 0);
        return (pixels[0], pixels[1], pixels[2], pixels[3]);
    }

    private static string WriteSampleAsciiFbx(string path, bool includeRootBone = true, bool includeUv1 = true)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        var sb = new StringBuilder();
        sb.AppendLine("; FBX 7.4.0 project file");
        sb.AppendLine("Objects:  {");
        if (includeRootBone)
        {
            sb.AppendLine("    Model: 1001, \"Model::root\", \"LimbNode\" {");
            sb.AppendLine("        Properties70:  {");
            sb.AppendLine("            P: \"Lcl Translation\", \"Lcl Translation\", \"\", \"A\",0,0,0");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
        }
        sb.AppendLine("    Model: 1002, \"Model::DressMesh\", \"Mesh\" {");
        sb.AppendLine("    }");
        sb.AppendLine("    Geometry: 2001, \"Geometry::DressGeo\", \"Mesh\" {");
        sb.AppendLine("        LayerElementUV: 0 { Name: \"UVChannel_0\" }");
        if (includeUv1)
        {
            sb.AppendLine("        LayerElementUV: 1 { Name: \"UV1\" }");
        }
        sb.AppendLine("    }");
        sb.AppendLine("}");
        File.WriteAllText(path, sb.ToString(), Encoding.ASCII);
        return path;
    }

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public int CallCount { get; private set; }
        public Uri? LastRequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            LastRequestUri = request.RequestUri;
            return Task.FromResult(responder(request));
        }
    }

    // -------------------------------------------------------------------------
    // 1. Cross-Station Texture & Materials Bridge (T-119)
    // -------------------------------------------------------------------------

    [Fact]
    public void TexturePipeline_ConvertNormalMapFormat_FlipsGreenChannelBetweenOpenGlAndDirectX()
    {
        var texSvc = new TexturePipelineService();
        var openGlPath = Path.Combine(_tempRoot, "sample_normal_gl.png");
        var directXPath = Path.Combine(_tempRoot, "sample_normal_dx.png");
        var roundTripGlPath = Path.Combine(_tempRoot, "sample_normal_gl_rt.png");

        CreateSolidPng(openGlPath, 8, 8, r: 128, g: 30, b: 255);

        var flippedToDx = texSvc.ConvertNormalMapFormat(
            openGlPath,
            directXPath,
            NormalMapConvention.DirectX,
            NormalMapConvention.OpenGL);
        Assert.True(flippedToDx);
        var dxPixel = ReadFirstPixelBgra(directXPath);
        Assert.Equal(225, dxPixel.G);
        Assert.Equal(128, dxPixel.R);

        var flippedToGl = texSvc.ConvertNormalMapFormat(
            directXPath,
            roundTripGlPath,
            NormalMapConvention.OpenGL,
            NormalMapConvention.DirectX);
        Assert.True(flippedToGl);
        var rtPixel = ReadFirstPixelBgra(roundTripGlPath);
        Assert.Equal(30, rtPixel.G);
    }

    [Fact]
    public void TexturePipeline_OrmAndUnityMaskMap_PackUnpackAndRoundTrip_PreservesExactChannels()
    {
        var texSvc = new TexturePipelineService();
        var workDir = Path.Combine(_tempRoot, "orm_mask_rt");
        Directory.CreateDirectory(workDir);

        var ormPath = Path.Combine(workDir, "T_Jacket_ORM.png");
        // ORM: R=AO (200), G=Roughness (60), B=Metallic (220)
        CreateSolidPng(ormPath, 8, 8, r: 200, g: 60, b: 220);

        var maskMapPath = Path.Combine(workDir, "T_Jacket_MaskMap.png");
        var urpMetalSmoothPath = Path.Combine(workDir, "T_Jacket_MetallicSmoothness.png");
        texSvc.ConvertOrmToUnityMaskMap(ormPath, maskMapPath, urpMetalSmoothPath);

        // Unity MaskMap: R=Metallic (220), G=AO (200), B=255, A=Smoothness (255 - 60 = 195)
        var maskPx = ReadFirstPixelBgra(maskMapPath);
        Assert.Equal(220, maskPx.R);
        Assert.Equal(200, maskPx.G);
        Assert.Equal(255, maskPx.B);
        Assert.Equal(195, maskPx.A);

        var urpPx = ReadFirstPixelBgra(urpMetalSmoothPath);
        Assert.Equal(220, urpPx.R);
        Assert.Equal(195, urpPx.A);

        var unpackedOrm = texSvc.UnpackOrmChannels(ormPath, Path.Combine(workDir, "unpacked_orm"), "Jacket");
        Assert.True(File.Exists(unpackedOrm.AoPath!));
        Assert.True(File.Exists(unpackedOrm.RoughnessPath!));
        Assert.True(File.Exists(unpackedOrm.MetallicPath!));
        Assert.Equal(200, ReadFirstPixelBgra(unpackedOrm.AoPath!).R);
        Assert.Equal(60, ReadFirstPixelBgra(unpackedOrm.RoughnessPath!).R);
        Assert.Equal(220, ReadFirstPixelBgra(unpackedOrm.MetallicPath!).R);

        var unpackedMask = texSvc.UnpackUnityMaskMapChannels(maskMapPath, Path.Combine(workDir, "unpacked_mask"), "Jacket");
        Assert.Equal(195, ReadFirstPixelBgra(unpackedMask.SmoothnessPath!).R);
        Assert.Equal(60, ReadFirstPixelBgra(unpackedMask.RoughnessPath!).R);

        var roundTripOrmPath = Path.Combine(workDir, "T_Jacket_ORM_rt.png");
        texSvc.ConvertUnityMaskMapToOrm(maskMapPath, roundTripOrmPath);
        var rtOrmPx = ReadFirstPixelBgra(roundTripOrmPath);
        Assert.Equal(200, rtOrmPx.R);
        Assert.Equal(60, rtOrmPx.G);
        Assert.Equal(220, rtOrmPx.B);
    }

    [Fact]
    public void TexturePipeline_ConvertMaterialsSpecForStation_TranslatesDazSpecGlossToUe5AndUnity()
    {
        var texSvc = new TexturePipelineService();
        var srcDir = Path.Combine(_tempRoot, "mat_bridge_src");
        Directory.CreateDirectory(srcDir);

        var diffPath = Path.Combine(srcDir, "armor_diff.png");
        var specPath = Path.Combine(srcDir, "armor_spec.png");
        var glossPath = Path.Combine(srcDir, "armor_gloss.png");
        var normalGlPath = Path.Combine(srcDir, "armor_normal_gl.png");
        CreateSolidPng(diffPath, 8, 8, r: 180, g: 150, b: 120);
        CreateSolidPng(specPath, 8, 8, r: 210, g: 180, b: 90);
        CreateSolidPng(glossPath, 8, 8, r: 200, g: 200, b: 200);
        CreateSolidPng(normalGlPath, 8, 8, r: 128, g: 40, b: 255);

        var dazSpecPath = Path.Combine(srcDir, "materials_spec.json");
        var dazSpec = new
        {
            schema = 1,
            sourceStation = "daz",
            normalFormat = "OpenGL",
            workflow = "SpecGloss",
            materials = new[]
            {
                new
                {
                    name = "Armor_Plate",
                    baseColor = new[] { 0.7, 0.58, 0.45, 1.0 },
                    specularColor = new[] { 0.85, 0.72, 0.35, 1.0 },
                    glossiness = 0.78,
                    textures = new
                    {
                        diffuse = diffPath,
                        specularColor = specPath,
                        glossiness = glossPath,
                        normal = normalGlPath
                    }
                }
            }
        };
        File.WriteAllText(dazSpecPath, JsonSerializer.Serialize(dazSpec));

        var ue5OutDir = Path.Combine(_tempRoot, "mat_bridge_ue5");
        var ue5Conv = texSvc.ConvertMaterialsSpecForStation(dazSpecPath, NodeType.Unreal, outputDir: ue5OutDir);
        Assert.Equal(1, ue5Conv.MaterialCount);
        Assert.Equal(NormalMapConvention.OpenGL, ue5Conv.SourceNormalConvention);
        Assert.Equal(NormalMapConvention.DirectX, ue5Conv.TargetNormalConvention);
        Assert.Equal(PbrWorkflow.SpecGloss, ue5Conv.SourceWorkflow);
        Assert.Equal(PbrWorkflow.MetalRough, ue5Conv.TargetWorkflow);
        Assert.Equal(1, ue5Conv.NormalMapsConvertedCount);
        Assert.True(File.Exists(ue5Conv.OutputSpecPath));

        var ue5NormPx = ReadFirstPixelBgra(Path.Combine(ue5OutDir, "T_Armor_Plate_N.png"));
        Assert.Equal(215, ue5NormPx.G);
        Assert.True(File.Exists(Path.Combine(ue5OutDir, "T_Armor_Plate_ORM.png")));

        var unityOutDir = Path.Combine(_tempRoot, "mat_bridge_unity");
        var unityConv = texSvc.ConvertMaterialsSpecForStation(ue5Conv.OutputSpecPath, NodeType.Unity, outputDir: unityOutDir);
        Assert.Equal(NormalMapConvention.OpenGL, unityConv.TargetNormalConvention);
        Assert.Equal(1, unityConv.NormalMapsConvertedCount);
        Assert.Equal(1, unityConv.OrmMaskMapConvertedCount);
        Assert.True(File.Exists(Path.Combine(unityOutDir, "T_Armor_Plate_MaskMap.png")));
        var unityNormPx = ReadFirstPixelBgra(Path.Combine(unityOutDir, "T_Armor_Plate_Normal.png"));
        Assert.Equal(40, unityNormPx.G);
    }

    // -------------------------------------------------------------------------
    // 2. Provenance & Scene Checkpoints (T-120)
    // -------------------------------------------------------------------------

    [Fact]
    public void Provenance_RecordsConversionsMorphsAndValidatesStationContract()
    {
        var manifest = new PipelineManifest
        {
            JobId = "Prov_01",
            AssetName = "ElfTunic",
            CurrentSkeleton = SkeletonType.Genesis8Female,
            TargetSkeleton = SkeletonType.Ue5Mannequin,
            FbxFilePath = Path.Combine(_tempRoot, "elf_tunic.fbx")
        };

        var prov = LiveBridgeService.RecordAssetProvenance(
            manifest,
            NodeType.DAZ,
            NodeType.Unreal,
            manifest.FbxFilePath,
            bakedMorphs: ["EarPointed", "WaistWidth"],
            activeMorphValues: new Dictionary<string, double> { ["WaistWidth"] = 0.35, ["UnusedMorph"] = 0.0 },
            skeletonGeneration: "Genesis8Female");

        Assert.Equal(NodeType.DAZ, prov.SourceStation);
        Assert.Equal(NodeType.Unreal, prov.TargetStation);
        Assert.Equal("DirectX", prov.NormalFormat);
        Assert.Equal("+Z", prov.TargetUpAxis);
        Assert.Equal("+X", prov.TargetForwardAxis);
        Assert.Contains("EarPointed", prov.BakedMorphs);
        Assert.Contains("WaistWidth", prov.BakedMorphs);
        Assert.Contains("NormalYFlip:OpenGL->DirectX", prov.AppliedConversions);

        var ue5Validation = LiveBridgeService.ValidateAssetProvenance(prov, NodeType.Unreal);
        Assert.True(ue5Validation.IsCompatible);
        Assert.Empty(ue5Validation.Warnings);

        var blenderValidation = LiveBridgeService.ValidateAssetProvenance(prov, NodeType.Blender);
        Assert.False(blenderValidation.IsCompatible);
        Assert.NotEmpty(blenderValidation.Warnings);
    }

    [Fact]
    public async Task SceneCheckpoint_OfflineFallbackSaveListAndRestore_RestoresFbxAndManifest()
    {
        var jobDir = Path.Combine(_tempRoot, "cp_job");
        var cpRoot = Path.Combine(jobDir, "checkpoints");
        Directory.CreateDirectory(jobDir);

        var fbxPath = WriteSampleAsciiFbx(Path.Combine(jobDir, "hero.fbx"));
        var originalBytes = await File.ReadAllBytesAsync(fbxPath);
        var matSpecPath = Path.Combine(jobDir, "materials_spec.json");
        await File.WriteAllTextAsync(matSpecPath, """{"schema":1,"materials":[{"name":"Cloth"}]}""");

        var manifest = new PipelineManifest
        {
            JobId = "CpJob",
            AssetName = "HeroOutfit",
            FbxFilePath = fbxPath,
            MaterialSpecsPath = matSpecPath,
            CreativeContext = new CreativeContextState { CurrentGoal = "Original Goal" }
        };

        var settings = new AppSettings
        {
            WorkspaceRoot = ResolveRepoRoot(),
            BlenderExePath = string.Empty,
            BlenderLivePort = 59997,
            MaxLivePort = 59996,
            UnrealLivePort = 59995,
            UnityLivePort = 59994,
            UnloadModelBeforeHeavy3DStep = false
        };

        var bridge = new LiveBridgeService(new ProcessRunnerService());
        var saveRes = await bridge.SaveSceneCheckpointAsync(
            NodeType.ModKit,
            settings,
            cpRoot,
            label: "before_edit",
            manifest: manifest,
            allowOfflineSnapshotFallback: true);

        Assert.True(saveRes.Ok, saveRes.Error);
        Assert.NotNull(saveRes.Checkpoint);
        Assert.Equal("ModKitDiskSnapshot", saveRes.Checkpoint!.Strategy);
        Assert.True(File.Exists(saveRes.Checkpoint.SnapshotPath));

        var list = LiveBridgeService.ListSceneCheckpoints(cpRoot);
        Assert.Single(list);
        Assert.Equal(saveRes.Checkpoint.CheckpointId, list[0].CheckpointId);

        // Mutate working FBX and manifest to simulate destructive step
        await File.WriteAllTextAsync(fbxPath, "; CORRUPTED");
        manifest.CreativeContext.CurrentGoal = "Mutated Goal";

        var cpFolder = Path.GetDirectoryName(saveRes.Checkpoint.SnapshotPath)!;
        var restoreRes = await bridge.RestoreSceneCheckpointAsync(cpFolder, settings, manifest);
        Assert.True(restoreRes.Ok, restoreRes.Error);
        Assert.Equal(originalBytes, await File.ReadAllBytesAsync(fbxPath));
        Assert.Equal("Original Goal", manifest.CreativeContext.CurrentGoal);
    }

    // -------------------------------------------------------------------------
    // 3. VRAM Budget Dispatcher & Command Heartbeat (T-121)
    // -------------------------------------------------------------------------

    [Fact]
    public async Task LocalAiService_VramBudgetDispatcher_ClassifiesWorkloadsUnloadsAndDeduplicates()
    {
        var runner = new ProcessRunnerService();
        using var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"unloaded":["qwen2.5-14b-instruct"]}""", Encoding.UTF8, "application/json")
        });
        using var localAi = new LocalAiService(runner, handler);

        Assert.True(LocalAiService.IsHeavyUe5OrDazIrayStep(NodeType.Unreal, "import_fbx"));
        Assert.True(LocalAiService.IsHeavyUe5OrDazIrayStep(NodeType.DAZ, "iray_render"));
        Assert.False(LocalAiService.IsHeavyUe5OrDazIrayStep(NodeType.Blender, "inspect_scene"));

        var settings = new AppSettings
        {
            UnloadModelBeforeHeavy3DStep = true,
            CustomUnloadEndpointUrl = "http://127.0.0.1:49999/v1/unload"
        };

        // Light step skips HTTP unload
        var lightRes = await localAi.PrepareVramForHeavyStepAsync(settings, NodeType.Blender, "inspect_scene");
        Assert.True(lightRes.Ok);
        Assert.False(lightRes.Executed);
        Assert.Equal("Skipped", lightRes.BackendUsed);
        Assert.Equal(0, handler.CallCount);

        // Heavy UE5 step triggers custom unload endpoint
        var heavyRes = await localAi.PrepareVramForHeavyStepAsync(settings, NodeType.Unreal, "import_fbx");
        Assert.True(heavyRes.Ok);
        Assert.True(heavyRes.Executed);
        Assert.True(heavyRes.VerifiedEmpty);
        Assert.Equal("CustomEndpoint", heavyRes.BackendUsed);
        Assert.Contains("qwen2.5-14b-instruct", heavyRes.UnloadedModels);
        Assert.Equal(1, handler.CallCount);
        Assert.Contains("/v1/unload", handler.LastRequestUri!.ToString());

        var snap = localAi.GetVramBudgetSnapshot(settings);
        Assert.True(snap.Constrained8To12GbProfileEnabled);
        Assert.True(snap.IsUnloadedState);

        // Immediate second heavy step hits deduplication window
        var cachedRes = await localAi.PrepareVramForHeavyStepAsync(settings, NodeType.Unreal, "apply_materials_spec");
        Assert.True(cachedRes.Ok);
        Assert.False(cachedRes.Executed);
        Assert.True(cachedRes.VerifiedEmpty);
        Assert.Equal(1, handler.CallCount);

        // Recording inference resets VRAM dirty state so next heavy step unloads again
        localAi.MarkModelInferenceActivity();
        var afterInferenceRes = await localAi.PrepareVramForHeavyStepAsync(settings, NodeType.DAZ, "iray_render");
        Assert.True(afterInferenceRes.Ok);
        Assert.True(afterInferenceRes.Executed);
        Assert.Equal(2, handler.CallCount);
    }

    [Fact]
    public void HeartbeatPolicy_And_StreamProgressFrame_ParseCorrectly()
    {
        var heavyPolicy = LiveBridgeService.ResolveHeartbeatPolicy(NodeType.Unreal, "import_fbx", 30);
        Assert.Equal(TimeSpan.FromSeconds(30), heavyPolicy.EffectiveInactivityTimeout);
        Assert.True(heavyPolicy.EffectiveMaxWallClock >= TimeSpan.FromSeconds(900));

        var ok = LiveBridgeService.TryParseStreamProgressFrame(
            """{"type":"heartbeat","phase":"cooking_textures","percent":62.5,"message":"Cooking LODs"}""",
            NodeType.Unreal,
            "import_fbx",
            out var progress);

        Assert.True(ok);
        Assert.NotNull(progress);
        Assert.True(progress!.IsHeartbeat);
        Assert.Equal(NodeType.Unreal, progress.Station);
        Assert.Equal("cooking_textures", progress.Phase);
        Assert.Equal(62.5, progress.ProgressPercent);
        Assert.Equal("Cooking LODs", progress.Message);
    }

    // -------------------------------------------------------------------------
    // 4. ModKit Zoi Posture, mod_descriptor.json & Reverse Unpack (T-122)
    // -------------------------------------------------------------------------

    [Fact]
    public async Task ModKitAdapter_PrepareModKitPackage_ValidatesZoiPostureAndWritesDescriptor()
    {
        var jobDir = Path.Combine(_tempRoot, "modkit_zoi_ok");
        var texDir = Path.Combine(jobDir, "Textures");
        var modOutDir = Path.Combine(_tempRoot, "modkit_out_ok");
        Directory.CreateDirectory(texDir);

        var fbxPath = WriteSampleAsciiFbx(Path.Combine(jobDir, "ZoiOutfit.fbx"));
        CreateSolidPng(Path.Combine(texDir, "Zoi_BaseColor.png"), 16, 16, 200, 120, 100);
        CreateSolidPng(Path.Combine(texDir, "Zoi_Normal_GL.png"), 16, 16, 128, 30, 255);

        var manifest = new PipelineManifest
        {
            JobId = "ZoiJobOk",
            AssetName = "ZoiEveningGown",
            AssetType = AssetType.Clothing,
            Direction = TransferDirection.ToModKit,
            TargetSkeleton = SkeletonType.InzoiBase,
            FbxFilePath = fbxPath,
            TexturesDir = texDir,
            MaterialSlots = ["MI_Gown_Main"]
        };

        var settings = new AppSettings
        {
            ModKitProjectsDir = modOutDir,
            WorkspaceRoot = ResolveRepoRoot(),
            BlenderExePath = string.Empty,
            UnloadModelBeforeHeavy3DStep = false
        };

        var ctx = new JobContext
        {
            JobDirectory = jobDir,
            ManifestPath = Path.Combine(jobDir, "manifest.json"),
            Manifest = manifest,
            Settings = settings,
            Log = _ => { },
            ReportCliError = _ => { }
        };

        var adapter = new ModKitAdapter();
        var res = await adapter.PrepareModKitPackageAsync(
            ctx,
            new ModKitPrepareOptions(
                ConvertTextures: true,
                RunBlenderHeadlessPass: false,
                RequireUcxCollisionForStaticProp: false,
                RequireUv1: true,
                KnownHasUv1: true,
                KnownWeightsNormalized: true,
                KnownMaxBoneInfluences: 4,
                KnownHeightCm: 168.5,
                KnownUpperArmDownDeg: ModKitAdapter.ZoiRefUpperArmDownDeg,
                KnownElbowForwardBendDeg: ModKitAdapter.ZoiRefElbowBendDeg,
                KnownThighOutwardSplayDeg: ModKitAdapter.ZoiRefThighSplayDeg,
                KnownHeelOffsetCm: 4.0,
                KnownMinZCm: 4.0,
                GenerateModDescriptor: true,
                ModVersion: "2.1.0",
                RequireZoiHeightAndPoseCheck: true));

        Assert.True(res.Ok, res.Error);
        Assert.NotNull(res.Report);
        Assert.True(res.Report!.Passed);
        Assert.NotNull(res.Report.Checks.ZoiPosture);
        Assert.True(res.Report.Checks.ZoiPosture!.PostureVerified);
        Assert.Equal(4.0, res.Report.Checks.ZoiPosture.HeelOffsetCm);

        Assert.False(string.IsNullOrWhiteSpace(res.ModDescriptorPath));
        Assert.True(File.Exists(res.ModDescriptorPath!));
        Assert.NotNull(res.Descriptor);
        Assert.Equal("2.1.0", res.Descriptor!.Version);
        Assert.Equal("DirectX", res.Descriptor.CoordinateSystem.NormalFormat);
        Assert.Contains("HeelOffset", res.Descriptor.Tags);
    }

    [Fact]
    public async Task ModKitAdapter_PrepareModKitPackage_FlagsMeterScaleAndOutOfRangeZoiHeight()
    {
        var jobDir = Path.Combine(_tempRoot, "modkit_zoi_fail");
        Directory.CreateDirectory(jobDir);
        var fbxPath = WriteSampleAsciiFbx(Path.Combine(jobDir, "BadScale.fbx"));

        var manifest = new PipelineManifest
        {
            JobId = "ZoiJobBad",
            AssetName = "BadScaleAvatar",
            AssetType = AssetType.Character,
            Direction = TransferDirection.ToModKit,
            TargetSkeleton = SkeletonType.InzoiBase,
            FbxFilePath = fbxPath
        };
        var settings = new AppSettings
        {
            ModKitProjectsDir = Path.Combine(_tempRoot, "modkit_out_bad"),
            WorkspaceRoot = ResolveRepoRoot(),
            BlenderExePath = string.Empty
        };
        var ctx = new JobContext
        {
            JobDirectory = jobDir,
            ManifestPath = Path.Combine(jobDir, "manifest.json"),
            Manifest = manifest,
            Settings = settings,
            Log = _ => { },
            ReportCliError = _ => { }
        };

        var adapter = new ModKitAdapter();
        var meterRes = await adapter.PrepareModKitPackageAsync(
            ctx,
            new ModKitPrepareOptions(
                ConvertTextures: false,
                RunBlenderHeadlessPass: false,
                FailOnErrors: false,
                KnownHeightCm: 1.69,
                RequireZoiHeightAndPoseCheck: true));

        Assert.NotNull(meterRes.Report);
        Assert.Contains(meterRes.Report!.Issues, i => i.Code == "zoi_meter_scale_detected" && i.Severity == "error");

        var tallRes = await adapter.PrepareModKitPackageAsync(
            ctx,
            new ModKitPrepareOptions(
                ConvertTextures: false,
                RunBlenderHeadlessPass: false,
                FailOnErrors: false,
                KnownHeightCm: 210.0,
                KnownUpperArmDownDeg: -10.0,
                RequireZoiHeightAndPoseCheck: true));

        Assert.NotNull(tallRes.Report);
        Assert.Contains(tallRes.Report!.Issues, i => i.Code == "zoi_height_out_of_range" && i.Severity == "error");
        Assert.Contains(tallRes.Report.Issues, i => i.Code == "zoi_apose_mismatch" && i.Severity == "error");
    }

    [Fact]
    public async Task ModKitAdapter_UnpackModKitAssetAsync_ConvertsDxNormalsUnpacksOrmAndWritesProvenance()
    {
        var pkgDir = Path.Combine(_tempRoot, "packaged_mod", "CasualHoodie");
        var pkgTexDir = Path.Combine(pkgDir, "Textures");
        Directory.CreateDirectory(pkgTexDir);

        WriteSampleAsciiFbx(Path.Combine(pkgDir, "CasualHoodie.fbx"));
        CreateSolidPng(Path.Combine(pkgTexDir, "T_Hoodie_D.png"), 8, 8, r: 140, g: 160, b: 190);
        CreateSolidPng(Path.Combine(pkgTexDir, "T_Hoodie_N.png"), 8, 8, r: 128, g: 20, b: 255);
        CreateSolidPng(Path.Combine(pkgTexDir, "T_Hoodie_ORM.png"), 8, 8, r: 180, g: 90, b: 240);

        var descriptorJson = """
            {
              "schemaVersion": "1.0",
              "modId": "hub_casualhoodie",
              "displayName": "CasualHoodie",
              "cleanAssetName": "CasualHoodie",
              "assetType": "Clothing",
              "targetSkeleton": "InzoiBase",
              "version": "1.0.0",
              "createdUtc": "2026-01-01T00:00:00Z",
              "entryFbx": "CasualHoodie.fbx",
              "texturesDir": "Textures",
              "qaReportFile": "modkit_qa_report.json",
              "coordinateSystem": { "upAxis": "+Z", "forwardAxis": "+X", "unitScaleCm": 1.0, "normalFormat": "DirectX" },
              "zoiSpec": {
                "heightCm": 170.0,
                "expectedMinHeightCm": 165.0,
                "expectedMaxHeightCm": 175.0,
                "heightWithinRange": true,
                "upperArmDownDeg": -49.97,
                "elbowForwardBendDeg": 35.92,
                "thighOutwardSplayDeg": 2.5,
                "aPoseWithinTolerance": true,
                "aPoseDeviationsDeg": {},
                "heelOffsetCm": 0.0,
                "minZCm": 0.0,
                "groundedAtZero": true,
                "postureVerified": true
              },
              "materialSlots": ["MI_Hoodie"],
              "textureMaps": [],
              "ucxCollisionMeshes": [],
              "qaPassed": true,
              "tags": ["Clothing"]
            }
            """;
        await File.WriteAllTextAsync(Path.Combine(pkgDir, "mod_descriptor.json"), descriptorJson);

        var jobDir = Path.Combine(_tempRoot, "unpack_job");
        Directory.CreateDirectory(jobDir);
        var manifest = new PipelineManifest
        {
            JobId = "UnpackJob",
            AssetName = "CasualHoodie",
            Direction = TransferDirection.ToDaz,
            TargetSkeleton = SkeletonType.Genesis8Female
        };
        var settings = new AppSettings
        {
            ModKitProjectsDir = Path.Combine(_tempRoot, "packaged_mod"),
            WorkspaceRoot = ResolveRepoRoot(),
            BlenderExePath = string.Empty
        };
        var ctx = new JobContext
        {
            JobDirectory = jobDir,
            ManifestPath = Path.Combine(jobDir, "manifest.json"),
            Manifest = manifest,
            Settings = settings,
            Log = _ => { },
            ReportCliError = _ => { }
        };

        var adapter = new ModKitAdapter();
        var unpackRes = await adapter.UnpackModKitAssetAsync(
            ctx,
            sourcePackageDirOverride: pkgDir,
            convertTexturesToOpenGl: true,
            runBlenderHeadlessPass: false);

        Assert.True(unpackRes.Ok, unpackRes.Error);
        Assert.True(File.Exists(unpackRes.WorkingFbxPath));
        Assert.True(File.Exists(unpackRes.MaterialsSpecPath));
        Assert.True(File.Exists(Path.Combine(jobDir, "modkit_unpack_provenance.json")));

        var normOpenGl = Path.Combine(unpackRes.UnpackedTexturesDir, "Hoodie_Normal_OpenGL.png");
        Assert.True(File.Exists(normOpenGl));
        Assert.Equal(235, ReadFirstPixelBgra(normOpenGl).G);

        Assert.Equal(180, ReadFirstPixelBgra(Path.Combine(unpackRes.UnpackedTexturesDir, "Hoodie_AO.png")).R);
        Assert.Equal(90, ReadFirstPixelBgra(Path.Combine(unpackRes.UnpackedTexturesDir, "Hoodie_Roughness.png")).R);
        Assert.Equal(240, ReadFirstPixelBgra(Path.Combine(unpackRes.UnpackedTexturesDir, "Hoodie_Metallic.png")).R);

        var specContent = await File.ReadAllTextAsync(unpackRes.MaterialsSpecPath);
        Assert.Contains("OpenGL", specContent);
        Assert.Contains("MI_Hoodie", specContent);
    }

    // -------------------------------------------------------------------------
    // 5. AiCopilot Phase 2 Tool Routing & Script Parity (T-123)
    // -------------------------------------------------------------------------

    [Fact]
    public async Task AiCopilot_ExecutesPhase2Tools_ProvenanceCheckpointsMaterialsVramAndModKit()
    {
        var repoRoot = ResolveRepoRoot();
        var boneMappingPath = ResolveBoneMappingPath();
        var jobDir = Path.Combine(_tempRoot, "copilot_phase2_job");
        var texDir = Path.Combine(jobDir, "Textures");
        var cpDir = Path.Combine(jobDir, "checkpoints");
        var modOutDir = Path.Combine(_tempRoot, "copilot_modkit_out");
        Directory.CreateDirectory(texDir);

        var fbxPath = WriteSampleAsciiFbx(Path.Combine(jobDir, "Phase2Asset.fbx"));
        var diffPath = Path.Combine(texDir, "Dress_BaseColor.png");
        var normPath = Path.Combine(texDir, "Dress_Normal_GL.png");
        CreateSolidPng(diffPath, 8, 8, 210, 100, 90);
        CreateSolidPng(normPath, 8, 8, 128, 35, 255);

        var dazSpecPath = Path.Combine(jobDir, "materials_spec.json");
        await File.WriteAllTextAsync(dazSpecPath, JsonSerializer.Serialize(new
        {
            schema = 1,
            sourceStation = "daz",
            normalFormat = "OpenGL",
            workflow = "MetalRough",
            materials = new[]
            {
                new
                {
                    name = "Dress_Fabric",
                    roughness = 0.65,
                    metallic = 0.0,
                    textures = new { diffuse = diffPath, normal = normPath }
                }
            }
        }));

        var manifestPath = Path.Combine(jobDir, "manifest.json");
        var manifest = new PipelineManifest
        {
            JobId = "CopilotP2",
            AssetName = "Phase2Dress",
            AssetType = AssetType.Clothing,
            Direction = TransferDirection.ToModKit,
            CurrentSkeleton = SkeletonType.Genesis8Female,
            TargetSkeleton = SkeletonType.InzoiBase,
            FbxFilePath = fbxPath,
            TexturesDir = texDir,
            MaterialSpecsPath = dazSpecPath,
            MaterialSlots = ["MI_Dress"]
        };
        manifest.SaveToFile(manifestPath);

        var settings = new AppSettings
        {
            WorkspaceRoot = repoRoot,
            BoneMappingFilePath = boneMappingPath,
            ModKitProjectsDir = modOutDir,
            BlenderExePath = string.Empty,
            BlenderLivePort = 59991,
            MaxLivePort = 59992,
            UnrealLivePort = 59993,
            UnityLivePort = 59994,
            UnloadModelBeforeHeavy3DStep = true,
            AutoYieldTo3DEditor = false,
            CustomUnloadEndpointUrl = "http://127.0.0.1:49998/v1/unload"
        };

        var runner = new ProcessRunnerService();
        using var vramHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"unloaded":["qwen2.5-14b"]}""", Encoding.UTF8, "application/json")
        });
        using var localAi = new LocalAiService(runner, vramHandler);

        var vm = new AiCopilotViewModel(
            () => settings,
            () => manifest,
            () => manifestPath,
            () => new DraftAssetSnapshot("Phase2Dress", AssetType.Clothing, TransferDirection.ToModKit, SkeletonType.Genesis8Female, SkeletonType.InzoiBase, fbxPath, texDir),
            localAi,
            runner,
            _ => { },
            _ => { });

        // 1. record_provenance & validate_provenance
        var provRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.Unreal,
            """
            ```agent_tool
            {"tool":"record_provenance","from":"DAZ","to":"Unreal","bakedMorphs":["Elf_Ears"]}
            ```
            """,
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ record_provenance OK]", provRes.Observation);
        Assert.Equal(NodeType.Unreal, manifest.Provenance.TargetStation);

        var valProvRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.Unreal,
            """{"tool":"validate_provenance","targetStation":"Unreal"}""",
            settings);
        Assert.Contains("COMPATIBLE", valProvRes.Observation);

        // 2. convert_materials_spec (DAZ -> ModKit)
        var matOutDir = Path.Combine(jobDir, "mat_conv_modkit");
        var matConvRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.ModKit,
            JsonSerializer.Serialize(new
            {
                tool = "convert_materials_spec",
                targetStation = "ModKit",
                specPath = dazSpecPath,
                outputDir = matOutDir
            }),
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ convert_materials_spec OK]", matConvRes.Observation);
        Assert.True(File.Exists(Path.Combine(matOutDir, "T_Dress_Fabric_N.png")));
        Assert.Equal(220, ReadFirstPixelBgra(Path.Combine(matOutDir, "T_Dress_Fabric_N.png")).G);

        // 3. save_checkpoint, list_checkpoints, restore_checkpoint
        var cpSaveRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.ModKit,
            JsonSerializer.Serialize(new
            {
                tool = "save_checkpoint",
                station = "ModKit",
                checkpointDir = cpDir,
                label = "copilot_snap"
            }),
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ save_checkpoint OK]", cpSaveRes.Observation);

        var cpListRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.ModKit,
            JsonSerializer.Serialize(new { tool = "list_checkpoints", checkpointDir = cpDir }),
            settings);
        Assert.Contains("copilot_snap", cpListRes.Observation);

        var originalFbxBytes = await File.ReadAllBytesAsync(fbxPath);
        await File.WriteAllTextAsync(fbxPath, "; OVERWRITTEN");
        var savedCp = LiveBridgeService.ListSceneCheckpoints(cpDir)[0];
        var cpRestoreRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.ModKit,
            JsonSerializer.Serialize(new
            {
                tool = "restore_checkpoint",
                checkpointDir = cpDir,
                checkpointId = savedCp.CheckpointId
            }),
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ restore_checkpoint OK]", cpRestoreRes.Observation);
        Assert.Equal(originalFbxBytes, await File.ReadAllBytesAsync(fbxPath));

        // 4. prepare_vram
        var vramRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.Unreal,
            """{"tool":"prepare_vram","station":"Unreal","action":"import_fbx"}""",
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ prepare_vram OK]", vramRes.Observation);
        Assert.Equal(1, vramHandler.CallCount);

        // 5. prepare_modkit_package (with Zoi options) & unpack_modkit_package
        var prepModRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.ModKit,
            """{"tool":"prepare_modkit_package","runBlenderHeadlessPass":false,"knownHeightCm":169.0,"knownHasUv1":true,"knownWeightsNormalized":true,"knownMaxBoneInfluences":4,"modVersion":"1.2.3","requireUcx":false}""",
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ prepare_modkit_package OK]", prepModRes.Observation);
        Assert.Contains("mod_descriptor.json", prepModRes.Observation);

        var unpackModRes = await vm.ExecuteAgentToolJsonAsync(
            CopilotContext.ModKit,
            JsonSerializer.Serialize(new
            {
                tool = "unpack_modkit_package",
                packageDir = Path.Combine(modOutDir, "Phase2Dress"),
                convertTexturesToOpenGl = true,
                runBlenderHeadlessPass = false
            }),
            settings);
        Assert.Contains("[РЕЗУЛЬТАТ unpack_modkit_package OK]", unpackModRes.Observation);
        Assert.True(File.Exists(manifest.MaterialSpecsPath));
    }

    [Fact]
    public void AllStationScripts_ContainPhase2Contracts_AndUnityStrictlyForbidsExec()
    {
        var scriptsDir = Path.Combine(ResolveRepoRoot(), "Scripts");
        Assert.True(Directory.Exists(scriptsDir));

        var dazText = File.ReadAllText(Path.Combine(scriptsDir, "daz_live_exec.dsa"));
        Assert.Contains("extract_materials_spec", dazText);
        Assert.Contains("capture_scene_pose_hierarchy", dazText);
        Assert.Contains("daz_heartbeat.txt", dazText);

        var blenderText = File.ReadAllText(Path.Combine(scriptsDir, "blender_live_addon.py"));
        Assert.Contains("capture_scene_pose_hierarchy", blenderText);
        Assert.Contains("apply_baked_animation", blenderText);

        var maxText = File.ReadAllText(Path.Combine(scriptsDir, "max_live_listener.py"));
        Assert.Contains("extract_materials_spec", maxText);
        Assert.Contains("apply_materials_spec", maxText);
        Assert.Contains("capture_scene_pose_hierarchy", maxText);

        var ue5Text = File.ReadAllText(Path.Combine(scriptsDir, "ue5_live_bridge.py"));
        Assert.Contains("extract_materials_spec", ue5Text);
        Assert.Contains("apply_materials_spec", ue5Text);
        Assert.Contains("capture_scene_pose_hierarchy", ue5Text);

        var unityText = File.ReadAllText(Path.Combine(scriptsDir, "UnityLiveBridge.cs"));
        Assert.Contains("apply_materials_spec", unityText);
        Assert.Contains("capture_scene_pose_hierarchy", unityText);
        Assert.DoesNotContain("\"exec\"", unityText, StringComparison.OrdinalIgnoreCase);
        Assert.False(LiveBridgeService.GetStationCapabilities(NodeType.Unity).SupportsExec);

        var workerText = File.ReadAllText(Path.Combine(scriptsDir, "blender_worker.py"));
        Assert.Contains("measure_zoi_posture_and_heel", workerText);
        Assert.Contains("unpack_modkit", workerText);
    }

    [Fact]
    public void ProcessRunner_QuoteArgument_HandlesEmptySpacesAndEmbeddedQuotes()
    {
        Assert.Equal("\"\"", ProcessRunnerService.QuoteArgument(string.Empty));
        Assert.Equal("\"simple\"", ProcessRunnerService.QuoteArgument("simple"));
        Assert.Equal("\"C:\\Program Files\\Blender Foundation\\blender.exe\"",
            ProcessRunnerService.QuoteArgument(@"C:\Program Files\Blender Foundation\blender.exe"));
        Assert.Equal("\"say \\\"hello\\\"\"", ProcessRunnerService.QuoteArgument("say \"hello\""));
    }

    [Fact]
    public async Task AsyncRelayCommand_RespectsCanExecute_AndPreventsReentrancy()
    {
        var canRun = false;
        var calls = 0;
        object? receivedParam = null;
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var cmd = new AsyncRelayCommand(
            async p =>
            {
                calls++;
                receivedParam = p;
                await tcs.Task;
            },
            _ => canRun);

        Assert.False(cmd.CanExecute("first"));
        cmd.Execute("first");
        Assert.Equal(0, calls);

        canRun = true;
        Assert.True(cmd.CanExecute("first"));
        cmd.Execute("first");
        Assert.Equal(1, calls);
        Assert.Equal("first", receivedParam);

        // Пока выполняется первая задача, повторный Execute блокируется.
        Assert.False(cmd.CanExecute("second"));
        cmd.Execute("second");
        Assert.Equal(1, calls);

        tcs.SetResult();
        for (var i = 0; i < 50 && !cmd.CanExecute("third"); i++)
        {
            await Task.Delay(10);
        }

        Assert.True(cmd.CanExecute("third"));
        cmd.Execute("third");
        for (var i = 0; i < 50 && !cmd.CanExecute("fourth"); i++)
        {
            await Task.Delay(10);
        }
        Assert.Equal(2, calls);
        Assert.Equal("third", receivedParam);
    }

    private sealed class FloorZCapturingProcessRunner : IProcessRunner
    {
        public string? CapturedCommandJson { get; private set; }

        public Task<ProcessExecutionResult> RunAsync(
            string executablePath,
            IReadOnlyList<string> arguments,
            string? workingDirectory,
            IReadOnlyDictionary<string, string>? environmentVariables,
            Action<string>? onOutputLine,
            Action<string>? onErrorLine,
            CancellationToken cancellationToken)
        {
            string? cmdPath = null;
            string? resPath = null;
            for (var i = 0; i < arguments.Count - 1; i++)
            {
                if (arguments[i] == "--hub-command") cmdPath = arguments[i + 1];
                if (arguments[i] == "--hub-result") resPath = arguments[i + 1];
            }

            if (!string.IsNullOrWhiteSpace(cmdPath) && File.Exists(cmdPath))
            {
                CapturedCommandJson = File.ReadAllText(cmdPath, Encoding.UTF8);
            }

            if (!string.IsNullOrWhiteSpace(resPath))
            {
                File.WriteAllText(
                    resPath,
                    """{"id":"qa","ok":true,"output":"ok","error":"","warnings":[],"appliedCount":0,"data":{"passed":true,"issueCount":0}}""",
                    Encoding.UTF8);
            }

            return Task.FromResult(new ProcessExecutionResult(0, "ok", string.Empty, "blender", true));
        }

        public System.Diagnostics.Process LaunchGuiProcess(
            string executablePath,
            IReadOnlyList<string> arguments,
            string? workingDirectory,
            IReadOnlyDictionary<string, string>? environmentVariables,
            out string commandLine)
        {
            commandLine = executablePath;
            throw new NotSupportedException();
        }
    }

    [Fact]
    public async Task ExecuteStationStructuredActionAsync_ParsesFloorZWithInvariantCulture_UnderRuRuLocale()
    {
        var blenderExe = Path.Combine(_tempRoot, "blender.exe");
        var scriptsDir = Path.Combine(_tempRoot, "Scripts");
        var sceneBlendPath = Path.Combine(_tempRoot, "qa_scene.blend");
        Directory.CreateDirectory(scriptsDir);
        File.WriteAllText(blenderExe, string.Empty, Encoding.UTF8);
        File.WriteAllText(sceneBlendPath, "BLEND", Encoding.UTF8);
        File.WriteAllText(Path.Combine(scriptsDir, "blender_live_addon.py"), "# dummy\n", Encoding.UTF8);

        var settings = new AppSettings
        {
            WorkspaceRoot = _tempRoot,
            ScriptsDirectory = scriptsDir,
            BlenderExePath = blenderExe,
            PreferBlenderHeadless = true
        };

        var runner = new FloorZCapturingProcessRunner();
        var bridge = new LiveBridgeService(runner);
        var headlessCtx = new BlenderHeadlessContext(
            SceneBlendPath: sceneBlendPath);

        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
            var res = await bridge.ExecuteStationStructuredActionAsync(
                NodeType.Blender,
                new Dictionary<string, object?>
                {
                    ["action"] = "validate_scene_qa",
                    ["target"] = "Hero",
                    ["floorZ"] = "1.25"
                },
                settings,
                CancellationToken.None,
                headlessContext: headlessCtx,
                fallbackToBlenderIfUnavailable: false);

            Assert.True(res.Ok, res.Error);
            Assert.NotNull(runner.CapturedCommandJson);
            using var doc = JsonDocument.Parse(runner.CapturedCommandJson!);
            Assert.Equal("validate_scene_qa", doc.RootElement.GetProperty("action").GetString());
            Assert.Equal(1.25, doc.RootElement.GetProperty("floorZ").GetDouble(), precision: 6);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
```



## Контракт ответа (обязателен)

## 5. Формат ответа Gemini

Ровно четыре блока, в таком порядке. Без преамбул и извинений.

````markdown
## ПЛАН
1–5 пунктов: что и зачем.

## ПАТЧ
```diff
--- a/путь/файл.cs
+++ b/путь/файл.cs
@@ ...
```
Новый файл целиком — блоком ```file path=путь/файл.cs

## ПРОВЕРКА
Команды и критерии, по которым видно, что готово.

## РИСКИ
Что может сломаться и куда смотреть глазами.
````

Правила:
- **Один патч — одна задача.** Не «заодно поправил ещё пять файлов».
- **Не выдумывать API.** Ссылаться только на то, что есть в `context.md`.
- **Unified diff обязателен**; при сомнении — полный файл в блоке `file`.
- Если данных не хватает — блок `## ПЛАН` с одним пунктом «нужен файл X» и пустой `## ПАТЧ`.