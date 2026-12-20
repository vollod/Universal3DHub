# Пакет задачи T-135

Репозиторий: https://github.com/vollod/Universal-3D-Hub

Коммит базы: unknown


## Состояние обмена

```json
{
  "schema": 1,
  "stage": "ComfyUI Presets, UE5 LevelSequence, Material Maker Agent & Audit Cleanup (T-132..T-138)",
  "task": "T-136",
  "turn": "agent",
  "base": "9ba19d2",
  "round": 36,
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
      "status": "pending",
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
      "status": "pending",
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
  "comment": "T-135 complete: added optional MaterialMakerExePath (AppSettings, SettingsWindow browse+autodetect, Doctor [INFO]), 12 valid .ptex presets in Scripts/material_maker_presets/, Scripts/material_maker_worker.py, MaterialMakerService.cs (QuoteArgument, InvariantCulture, TexturePipelineService hook), and Copilot tool generate_or_edit_pbr_material. Verified py_compile, 12 .ptex JSON, dry-run override, missing-exe fallback, XML/CS balance, and git apply --check. Ready for T-136."
}
```


## Задача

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



## Исходники


### `Universal3DHub/Universal3DHub/Models/AppSettings.cs` (363 строк)

```csharp
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Universal3DHub.Models;

public sealed class AppSettings
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    // Интерфейс и поведение окна
    public AppThemeMode ThemeMode { get; set; } = AppThemeMode.System;
    public bool AutoYieldTo3DEditor { get; set; } = true;
    public double? FloatingCommandLeft { get; set; }
    public double? FloatingCommandTop { get; set; }
    public double FloatingCommandWidth { get; set; } = 420;
    public double FloatingCommandHeight { get; set; } = 310;

    // Рабочие директории
    public string WorkspaceRoot { get; set; } = @"D:\Ai_Box\3D_Hub_Workspace";
    public string ScriptsDirectory { get; set; } = @"D:\Ai_Box\3D_Hub_Workspace\Scripts";
    public string BoneMappingFilePath { get; set; } = Path.Combine(AppContext.BaseDirectory, "bone_mapping.json");

    // Исполняемые файлы 3D-пакетов и личные библиотеки DAZ
    public string BlenderExePath { get; set; } = @"C:\Program Files\Blender Foundation\Blender 4.2\blender.exe";
    public string MaxExePath { get; set; } = @"C:\Program Files\Autodesk\3ds Max 2024\3dsmax.exe";
    public string MaxBatchExePath { get; set; } = @"C:\Program Files\Autodesk\3ds Max 2024\3dsmaxbatch.exe";
    public string DazExePath { get; set; } = @"C:\Program Files\DAZ 3D\DAZStudio4\DAZStudio.exe";
    public string MaterialMakerExePath { get; set; } = string.Empty;
    public string DazCustomLibrary1Dir { get; set; } = string.Empty;
    public string DazCustomLibrary2Dir { get; set; } = string.Empty;
    public string ModKitProjectsDir { get; set; } = @"D:\inZOI_ModKit\Projects";
    public string UnrealProjectsDir { get; set; } = @"D:\UE5_Projects\Imported";
    public string UnityProjectsDir { get; set; } = @"D:\Unity_Projects\MyProject\Assets\Imported";

    // Эталонные FBX-меши и скелет inZOI для автоподгонки одежды и переноса весов (Этап 3)
    public string ZoiFemaleBodyFbxPath { get; set; } = @"D:\inZOI_ModKit\Reference\Zoi_Female_Body.fbx";
    public string ZoiMaleBodyFbxPath { get; set; } = @"D:\inZOI_ModKit\Reference\Zoi_Male_Body.fbx";
    public string ZoiBaseSkeletonFbxPath { get; set; } = @"D:\inZOI_ModKit\Reference\Zoi_Base_Skeleton.fbx";

    // Настройки скелета и скиннинга
    public bool ForceMergeTwistToParent { get; set; } = false;
    public bool PreservePectoralBones { get; set; } = false;
    public bool ExportAnatomicalMeshes { get; set; } = false;
    public bool ExportMorphs { get; set; } = false;
    public bool PreserveCustomProportions { get; set; } = false;
    public int MaxBoneInfluencesPerVertex { get; set; } = 4;
    public int TargetAnimationFps { get; set; } = 30;
    public bool AutoConvertTexturesToUe5Pbr { get; set; } = true;
    public TargetTextureProfile TextureProfile { get; set; } = TargetTextureProfile.Ue5Inzoi;

    // Локальный ИИ (OpenAI-compatible API: LM Studio / Ollama / AgentOrchestrator) и Live Bridge
    public string LocalAiBaseUrl { get; set; } = "http://localhost:1234/v1";
    public string TextModelName { get; set; } = "qwen2.5-coder-14b-instruct";
    public string VlmModelName { get; set; } = "qwen2.5-vl-7b-instruct";
    public string LocalAiApiKey { get; set; } = "lm-studio";
    public bool UnloadModelBeforeHeavy3DStep { get; set; } = true;
    public string CustomUnloadEndpointUrl { get; set; } = string.Empty;
    public bool UseAgentOrchestratorFastForCopilot { get; set; } = true;
    public bool PreferBlenderHeadless { get; set; } = true;
    public string LocalSdBaseUrl { get; set; } = "http://127.0.0.1:7860";
    public string LocalSdBackend { get; set; } = "auto";
    public int LocalSdDefaultSize { get; set; } = 1024;
    public int LocalSdSteps { get; set; } = 20;
    public bool UnloadAiBeforeSdGeneration { get; set; } = true;

    // Генерация 3D по фото/скриншоту (Фаза 3: локальные бэкенды ComfyUI :8188 / GradioPinokio; облачные выключены по умолчанию)
    public const int DefaultI23dTimeoutSeconds = 1800;
    public const int MinI23dTimeoutSeconds = 60;
    public const int MaxI23dTimeoutSecondsLimit = 1800;
    public const int DefaultI23dSeedCount = 3;
    public const int MinI23dSeedCount = 1;
    public const int MaxI23dSeedCountLimit = 8;
    public const string DefaultComfyUiWorkflowPreset = "comfyui_image_to_3d_workflow.json";
    public const string DefaultComfyUiModelName = "hunyuan3d-dit-v2-0-fp16.safetensors";

    public string I23dBackend { get; set; } = "auto";
    public string I23dComfyUiBaseUrl { get; set; } = "http://127.0.0.1:8188";
    public string I23dComfyUiWorkflowPath { get; set; } = string.Empty;
    public string ComfyUiWorkflowPreset { get; set; } = DefaultComfyUiWorkflowPreset;
    public string ComfyUiModelName { get; set; } = DefaultComfyUiModelName;
    public string I23dGradioPinokioBaseUrl { get; set; } = "http://127.0.0.1:7861";
    public string I23dPythonExePath { get; set; } = "python";
    public string I23dWorkerScriptPath { get; set; } = string.Empty;
    public bool I23dLowVramMode { get; set; } = true;
    public bool I23dCpuOffload { get; set; } = true;
    public bool UnloadAiBeforeI23dGeneration { get; set; } = true;
    public bool EnableCloudI23d { get; set; } = false;
    public string CloudI23dBaseUrl { get; set; } = string.Empty;
    public int I23dTimeoutSeconds { get; set; } = DefaultI23dTimeoutSeconds;
    public int I23dDefaultSeedCount { get; set; } = DefaultI23dSeedCount;
    public I23dQualityLevel I23dDefaultQuality { get; set; } = I23dQualityLevel.Draft;
    public ImageTo3dMode I23dDefaultMode { get; set; } = ImageTo3dMode.FullMeshAndPbr;
    public bool I23dDirectImportTo3dsMax { get; set; } = false;

    public const int DefaultMaxCopilotAgentSteps = 14;
    public const int MinCopilotAgentSteps = 5;
    public const int MaxCopilotAgentStepsLimit = 30;

    public int AiTimeoutSeconds { get; set; } = 120;
    public int MaxAiRetries { get; set; } = 2;
    public int MaxCopilotAgentSteps { get; set; } = DefaultMaxCopilotAgentSteps;
    public int BlenderLivePort { get; set; } = 17346;
    public int MaxLivePort { get; set; } = 17347;
    public int UnrealLivePort { get; set; } = 17348;
    public int UnityLivePort { get; set; } = 17349;

    public string InboxDir => Path.Combine(WorkspaceRoot, "Inbox");
    public string StagingDir => Path.Combine(WorkspaceRoot, "Staging");
    public string OutboxDir => Path.Combine(WorkspaceRoot, "Outbox");
    public string BackupsDir => Path.Combine(WorkspaceRoot, "Backups");

    public void EnsureWorkspaceDirectories()
    {
        Directory.CreateDirectory(WorkspaceRoot);
        Directory.CreateDirectory(InboxDir);
        Directory.CreateDirectory(StagingDir);
        Directory.CreateDirectory(OutboxDir);
        Directory.CreateDirectory(BackupsDir);
        Directory.CreateDirectory(ScriptsDirectory);

        SyncBundledScripts();
        SyncBundledDocsIfMissing();
    }

    private void SyncBundledScripts()
    {
        var bundledScriptsDir = Path.Combine(AppContext.BaseDirectory, "Scripts");
        SyncBundledDirectoryWithBackup(
            bundledScriptsDir,
            ScriptsDirectory,
            Path.Combine(BackupsDir, "Scripts"),
            SearchOption.TopDirectoryOnly);
    }

    public static int SyncBundledDirectoryWithBackup(
        string sourceDir,
        string destDir,
        string backupsDir,
        SearchOption searchOption = SearchOption.TopDirectoryOnly)
    {
        if (string.IsNullOrWhiteSpace(sourceDir) || !Directory.Exists(sourceDir))
        {
            return 0;
        }

        Directory.CreateDirectory(destDir);
        var updatedCount = 0;

        foreach (var srcFile in Directory.GetFiles(sourceDir, "*.*", searchOption))
        {
            var relPath = Path.GetRelativePath(sourceDir, srcFile);
            var destFile = Path.Combine(destDir, relPath);
            var destParent = Path.GetDirectoryName(destFile);
            if (!string.IsNullOrWhiteSpace(destParent))
            {
                Directory.CreateDirectory(destParent);
            }

            if (!File.Exists(destFile))
            {
                File.Copy(srcFile, destFile, overwrite: false);
                updatedCount++;
                continue;
            }

            if (FilesHaveIdenticalContent(srcFile, destFile))
            {
                continue;
            }

            Directory.CreateDirectory(backupsDir);
            var baseName = Path.GetFileNameWithoutExtension(destFile);
            var ext = Path.GetExtension(destFile);
            var stamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff");
            var backupPath = Path.Combine(backupsDir, $"{baseName}_{stamp}{ext}.bak");
            var suffix = 1;
            while (File.Exists(backupPath))
            {
                backupPath = Path.Combine(backupsDir, $"{baseName}_{stamp}_{suffix++}{ext}.bak");
            }

            File.Copy(destFile, backupPath, overwrite: false);
            File.Copy(srcFile, destFile, overwrite: true);
            updatedCount++;
        }

        return updatedCount;
    }

    private static bool FilesHaveIdenticalContent(string firstPath, string secondPath)
    {
        var firstInfo = new FileInfo(firstPath);
        var secondInfo = new FileInfo(secondPath);
        if (firstInfo.Length != secondInfo.Length)
        {
            return false;
        }

        using var firstStream = File.OpenRead(firstPath);
        using var secondStream = File.OpenRead(secondPath);
        var firstHash = SHA256.HashData(firstStream);
        var secondHash = SHA256.HashData(secondStream);
        return firstHash.AsSpan().SequenceEqual(secondHash);
    }

    private void SyncBundledDocsIfMissing()
    {
        var bundledDocsDir = Path.Combine(AppContext.BaseDirectory, "Docs");
        if (!Directory.Exists(bundledDocsDir)) return;

        var targetDocsDir = Path.Combine(WorkspaceRoot, "Docs");
        Directory.CreateDirectory(targetDocsDir);
        foreach (var srcFile in Directory.GetFiles(bundledDocsDir, "*.*", SearchOption.AllDirectories))
        {
            var relPath = Path.GetRelativePath(bundledDocsDir, srcFile);
            var destFile = Path.Combine(targetDocsDir, relPath);
            var destParent = Path.GetDirectoryName(destFile);
            if (!string.IsNullOrWhiteSpace(destParent))
            {
                Directory.CreateDirectory(destParent);
            }
            if (!File.Exists(destFile))
            {
                File.Copy(srcFile, destFile, overwrite: false);
            }
        }
    }

    public static int NormalizeCopilotAgentSteps(int value)
    {
        return value <= 0
            ? DefaultMaxCopilotAgentSteps
            : Math.Clamp(value, MinCopilotAgentSteps, MaxCopilotAgentStepsLimit);
    }

    public static int NormalizeSdResolution(int size)
    {
        if (size <= 0)
        {
            return 1024;
        }

        var clamped = Math.Clamp(size, 256, 2048);
        return Math.Clamp((int)Math.Round(clamped / 64.0) * 64, 256, 2048);
    }

    public static int NormalizeSdSteps(int steps)
    {
        return steps <= 0
            ? 20
            : Math.Clamp(steps, 1, 80);
    }

    public static int NormalizeI23dTimeoutSeconds(int seconds)
    {
        return seconds <= 0
            ? DefaultI23dTimeoutSeconds
            : Math.Clamp(seconds, MinI23dTimeoutSeconds, MaxI23dTimeoutSecondsLimit);
    }

    public static int NormalizeI23dSeedCount(int count)
    {
        return count <= 0
            ? DefaultI23dSeedCount
            : Math.Clamp(count, MinI23dSeedCount, MaxI23dSeedCountLimit);
    }

    public void NormalizeCopilotSettings()
    {
        MaxCopilotAgentSteps = NormalizeCopilotAgentSteps(MaxCopilotAgentSteps);
        LocalSdDefaultSize = NormalizeSdResolution(LocalSdDefaultSize);
        LocalSdSteps = NormalizeSdSteps(LocalSdSteps);
        I23dTimeoutSeconds = NormalizeI23dTimeoutSeconds(I23dTimeoutSeconds);
        I23dDefaultSeedCount = NormalizeI23dSeedCount(I23dDefaultSeedCount);
        ComfyUiWorkflowPreset = string.IsNullOrWhiteSpace(ComfyUiWorkflowPreset)
            ? DefaultComfyUiWorkflowPreset
            : ComfyUiWorkflowPreset.Trim();
        ComfyUiModelName = string.IsNullOrWhiteSpace(ComfyUiModelName)
            ? DefaultComfyUiModelName
            : ComfyUiModelName.Trim();
        MaterialMakerExePath = MaterialMakerExePath?.Trim() ?? string.Empty;
    }

    public AppSettings Clone()
    {
        var json = JsonSerializer.Serialize(this, JsonOptions);
        return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
    }

    public static string GetDefaultSettingsFilePath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, "Universal3DHub", "settings.json");
    }

    public static AppSettings Load(string? filePath = null)
    {
        var target = filePath ?? GetDefaultSettingsFilePath();
        if (!File.Exists(target))
        {
            var defaults = new AppSettings();
            defaults.ResolveBoneMappingDefault();
            defaults.NormalizeCopilotSettings();
            return defaults;
        }

        try
        {
            var json = File.ReadAllText(target);
            var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            loaded.ResolveBoneMappingDefault();
            loaded.NormalizeCopilotSettings();
            return loaded;
        }
        catch
        {
            var fallback = new AppSettings();
            fallback.ResolveBoneMappingDefault();
            fallback.NormalizeCopilotSettings();
            return fallback;
        }
    }

    public void Save(string? filePath = null)
    {
        NormalizeCopilotSettings();

        var target = filePath ?? GetDefaultSettingsFilePath();
        var dir = Path.GetDirectoryName(target);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var json = JsonSerializer.Serialize(this, JsonOptions);
        File.WriteAllText(target, json);
    }

    private void ResolveBoneMappingDefault()
    {
        if (!string.IsNullOrWhiteSpace(BoneMappingFilePath) && File.Exists(BoneMappingFilePath))
        {
            return;
        }

        var localCandidate = Path.Combine(AppContext.BaseDirectory, "bone_mapping.json");
        if (File.Exists(localCandidate))
        {
            BoneMappingFilePath = localCandidate;
            return;
        }

        var workspaceCandidate = Path.Combine(WorkspaceRoot, "bone_mapping.json");
        if (File.Exists(workspaceCandidate))
        {
            BoneMappingFilePath = workspaceCandidate;
        }
    }
}
```

### `Universal3DHub/Universal3DHub/ViewModels/SettingsViewModel.cs` (385 строк)

```csharp
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using Universal3DHub.Models;
using Universal3DHub.Services;

namespace Universal3DHub.ViewModels;

public sealed class SettingsViewModel : ObservableObject, IDisposable
{
    private readonly LocalAiService _localAiService;
    private string _aiTestResult = "Проверка не выполнялась.";
    private string _bridgeInstallResult = string.Empty;

    public SettingsViewModel(AppSettings currentSettings)
    {
        EditableSettings = currentSettings.Clone();
        _localAiService = new LocalAiService(new ProcessRunnerService());

        BrowseFolderCommand = new RelayCommand(param =>
        {
            if (param is string key) BrowseFolder(key);
        });
        BrowseFileCommand = new RelayCommand(param =>
        {
            if (param is string key) BrowseFile(key);
        });
        ApplyAiPresetCommand = new RelayCommand(param =>
        {
            if (param is string presetKey) ApplyAiPreset(presetKey);
        });
        TestAiConnectionCommand = new AsyncRelayCommand(TestAiConnectionAsync);
        InstallBlenderAddonCommand = new RelayCommand(InstallBlenderAddon);
        InstallUnityBridgeCommand = new RelayCommand(InstallUnityBridge);
        InstallUe5BridgeCommand = new RelayCommand(InstallUe5Bridge);
        RefreshComfyUiPresetsCommand = new RelayCommand(RefreshComfyUiPresets);
        AutoDetectMaterialMakerCommand = new RelayCommand(AutoDetectMaterialMaker);

        RefreshComfyUiPresets();
    }

    public AppSettings EditableSettings { get; }
    public IReadOnlyList<ThemeOption> AvailableThemes => ThemeService.AvailableOptions;
    public IReadOnlyList<TargetTextureProfile> AvailableTextureProfiles { get; } = Enum.GetValues<TargetTextureProfile>();
    public ObservableCollection<string> AvailableComfyUiWorkflowPresets { get; } = [];
    public IReadOnlyList<string> AvailableComfyUiModels => ImageTo3dService.DefaultComfyUiModelPresets;

    public string AiTestResult
    {
        get => _aiTestResult;
        private set => SetProperty(ref _aiTestResult, value);
    }

    public string BridgeInstallResult
    {
        get => _bridgeInstallResult;
        private set => SetProperty(ref _bridgeInstallResult, value);
    }

    public RelayCommand BrowseFolderCommand { get; }
    public RelayCommand BrowseFileCommand { get; }
    public RelayCommand ApplyAiPresetCommand { get; }
    public AsyncRelayCommand TestAiConnectionCommand { get; }
    public RelayCommand InstallBlenderAddonCommand { get; }
    public RelayCommand InstallUnityBridgeCommand { get; }
    public RelayCommand InstallUe5BridgeCommand { get; }
    public RelayCommand RefreshComfyUiPresetsCommand { get; }
    public RelayCommand AutoDetectMaterialMakerCommand { get; }

    private void AutoDetectMaterialMaker()
    {
        var detected = MaterialMakerService.AutoDetectMaterialMakerExe();
        if (!string.IsNullOrWhiteSpace(detected))
        {
            EditableSettings.MaterialMakerExePath = detected;
            OnPropertyChanged(nameof(EditableSettings));
            BridgeInstallResult = $"OK: Material Maker найден автоматически: {detected}";
        }
        else
        {
            BridgeInstallResult = "Material Maker не найден автоматически (опционально — можно указать путь вручную).";
        }
    }

    public void RefreshComfyUiPresets()
    {
        var currentPreset = string.IsNullOrWhiteSpace(EditableSettings.ComfyUiWorkflowPreset)
            ? AppSettings.DefaultComfyUiWorkflowPreset
            : EditableSettings.ComfyUiWorkflowPreset.Trim();

        var presets = ImageTo3dService.ListComfyUiWorkflowPresets(EditableSettings);
        AvailableComfyUiWorkflowPresets.Clear();
        foreach (var preset in presets)
        {
            AvailableComfyUiWorkflowPresets.Add(preset);
        }

        if (!AvailableComfyUiWorkflowPresets.Any(p => string.Equals(p, currentPreset, StringComparison.OrdinalIgnoreCase)))
        {
            AvailableComfyUiWorkflowPresets.Add(currentPreset);
        }

        EditableSettings.ComfyUiWorkflowPreset = AvailableComfyUiWorkflowPresets
            .FirstOrDefault(p => string.Equals(p, currentPreset, StringComparison.OrdinalIgnoreCase))
            ?? AppSettings.DefaultComfyUiWorkflowPreset;

        if (string.IsNullOrWhiteSpace(EditableSettings.ComfyUiModelName))
        {
            EditableSettings.ComfyUiModelName = AppSettings.DefaultComfyUiModelName;
        }

        OnPropertyChanged(nameof(EditableSettings));
    }

    private void ApplyAiPreset(string presetKey)
    {
        string label;
        switch (presetKey.Trim().ToLowerInvariant())
        {
            case "agentorchestrator":
                EditableSettings.LocalAiBaseUrl = "http://127.0.0.1:5055/v1";
                EditableSettings.TextModelName = "agent-orchestrator-auto";
                EditableSettings.VlmModelName = "agent-orchestrator-vision";
                EditableSettings.LocalAiApiKey = string.Empty;
                EditableSettings.CustomUnloadEndpointUrl = "http://127.0.0.1:5055/v1/unload";
                EditableSettings.UnloadModelBeforeHeavy3DStep = true;
                EditableSettings.UseAgentOrchestratorFastForCopilot = true;
                EditableSettings.AiTimeoutSeconds = 450;
                label = "Agent Orchestrator (:5055, auto + vision + /v1/unload; если включена авторизация сервера, укажите AO_LOCAL_API_KEY в поле API Key)";
                break;

            case "strata":
                EditableSettings.LocalAiBaseUrl = "http://127.0.0.1:8080/v1";
                EditableSettings.TextModelName = "qwen4-35b-a3b";
                EditableSettings.VlmModelName = "qwen2.5-vl-7b-instruct";
                EditableSettings.LocalAiApiKey = string.Empty;
                EditableSettings.CustomUnloadEndpointUrl = string.Empty;
                EditableSettings.UnloadModelBeforeHeavy3DStep = true;
                EditableSettings.AiTimeoutSeconds = 300;
                label = "Strata (:8080, qwen4-35b-a3b)";
                break;

            case "ollama":
                EditableSettings.LocalAiBaseUrl = "http://localhost:11434/v1";
                EditableSettings.TextModelName = "qwen2.5-coder:14b";
                EditableSettings.VlmModelName = "qwen2.5vl:7b";
                EditableSettings.LocalAiApiKey = "ollama";
                EditableSettings.CustomUnloadEndpointUrl = string.Empty;
                EditableSettings.UnloadModelBeforeHeavy3DStep = true;
                EditableSettings.AiTimeoutSeconds = 180;
                label = "Ollama (:11434)";
                break;

            case "openai":
                EditableSettings.LocalAiBaseUrl = "https://api.openai.com/v1";
                EditableSettings.TextModelName = "gpt-4o-mini";
                EditableSettings.VlmModelName = "gpt-4o-mini";
                if (EditableSettings.LocalAiApiKey is "lm-studio" or "ollama")
                {
                    EditableSettings.LocalAiApiKey = string.Empty;
                }
                EditableSettings.CustomUnloadEndpointUrl = string.Empty;
                EditableSettings.UnloadModelBeforeHeavy3DStep = false;
                EditableSettings.AiTimeoutSeconds = 120;
                label = "OpenAI API (укажите ваш API Key)";
                break;

            default:
                EditableSettings.LocalAiBaseUrl = "http://localhost:1234/v1";
                EditableSettings.TextModelName = "qwen3.5-9B-super-coder.Q4_0.gguf";
                EditableSettings.VlmModelName = "qwen2.5-vl-7b-instruct";
                EditableSettings.LocalAiApiKey = "lm-studio";
                EditableSettings.CustomUnloadEndpointUrl = string.Empty;
                EditableSettings.UnloadModelBeforeHeavy3DStep = true;
                EditableSettings.AiTimeoutSeconds = 180;
                label = "LM Studio (:1234)";
                break;
        }

        OnPropertyChanged(nameof(EditableSettings));
        AiTestResult = $"Применён пресет: {label}.";
    }

    private async Task TestAiConnectionAsync()
    {
        AiTestResult = "Проверка соединения...";
        var (ok, message) = await _localAiService.TestConnectionAsync(EditableSettings, CancellationToken.None);
        AiTestResult = ok ? $"OK: {message}" : $"ОШИБКА: {message}";
    }

    private void BrowseFolder(string key)
    {
        var dialog = new OpenFolderDialog { Title = "Выберите папку" };
        if (dialog.ShowDialog() != true) return;

        switch (key)
        {
            case nameof(AppSettings.WorkspaceRoot):
                EditableSettings.WorkspaceRoot = dialog.FolderName;
                break;
            case nameof(AppSettings.ScriptsDirectory):
                EditableSettings.ScriptsDirectory = dialog.FolderName;
                RefreshComfyUiPresets();
                break;
            case nameof(AppSettings.DazCustomLibrary1Dir):
                EditableSettings.DazCustomLibrary1Dir = dialog.FolderName;
                break;
            case nameof(AppSettings.DazCustomLibrary2Dir):
                EditableSettings.DazCustomLibrary2Dir = dialog.FolderName;
                break;
            case nameof(AppSettings.ModKitProjectsDir):
                EditableSettings.ModKitProjectsDir = dialog.FolderName;
                break;
            case nameof(AppSettings.UnrealProjectsDir):
                EditableSettings.UnrealProjectsDir = dialog.FolderName;
                break;
            case nameof(AppSettings.UnityProjectsDir):
                EditableSettings.UnityProjectsDir = dialog.FolderName;
                break;
        }
        OnPropertyChanged(nameof(EditableSettings));
    }

    private void BrowseFile(string key)
    {
        var isExe = key.EndsWith("ExePath", StringComparison.Ordinal);
        var isJson = key == nameof(AppSettings.BoneMappingFilePath);
        var filter = isExe
            ? "Executable (*.exe)|*.exe|All files (*.*)|*.*"
            : isJson
                ? "JSON files (*.json)|*.json|All files (*.*)|*.*"
                : "FBX files (*.fbx)|*.fbx|All files (*.*)|*.*";

        var dialog = new OpenFileDialog { Filter = filter };
        if (dialog.ShowDialog() != true) return;

        switch (key)
        {
            case nameof(AppSettings.BlenderExePath):
                EditableSettings.BlenderExePath = dialog.FileName;
                break;
            case nameof(AppSettings.MaxExePath):
                EditableSettings.MaxExePath = dialog.FileName;
                break;
            case nameof(AppSettings.MaxBatchExePath):
                EditableSettings.MaxBatchExePath = dialog.FileName;
                break;
            case nameof(AppSettings.DazExePath):
                EditableSettings.DazExePath = dialog.FileName;
                break;
            case nameof(AppSettings.MaterialMakerExePath):
                EditableSettings.MaterialMakerExePath = dialog.FileName;
                break;
            case nameof(AppSettings.BoneMappingFilePath):
                EditableSettings.BoneMappingFilePath = dialog.FileName;
                break;
            case nameof(AppSettings.ZoiFemaleBodyFbxPath):
                EditableSettings.ZoiFemaleBodyFbxPath = dialog.FileName;
                break;
            case nameof(AppSettings.ZoiMaleBodyFbxPath):
                EditableSettings.ZoiMaleBodyFbxPath = dialog.FileName;
                break;
            case nameof(AppSettings.ZoiBaseSkeletonFbxPath):
                EditableSettings.ZoiBaseSkeletonFbxPath = dialog.FileName;
                break;
        }
        OnPropertyChanged(nameof(EditableSettings));
    }

    private string? ResolveScriptFile(string fileName)
    {
        var candidates = new[]
        {
            Path.Combine(EditableSettings.ScriptsDirectory, fileName),
            Path.Combine(AppContext.BaseDirectory, "Scripts", fileName)
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    private void InstallBlenderAddon()
    {
        var src = ResolveScriptFile("blender_live_addon.py");
        if (src is null)
        {
            BridgeInstallResult = "Ошибка: Scripts/blender_live_addon.py не найден.";
            return;
        }

        try
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var blenderRoot = Path.Combine(appData, "Blender Foundation", "Blender");
            var versionDirs = Directory.Exists(blenderRoot)
                ? Directory.GetDirectories(blenderRoot).ToList()
                : [];

            if (versionDirs.Count == 0)
            {
                var fallbackDir = Path.Combine(blenderRoot, "4.2");
                Directory.CreateDirectory(fallbackDir);
                versionDirs.Add(fallbackDir);
            }

            var installed = new List<string>();
            foreach (var verDir in versionDirs)
            {
                var addonsDir = Path.Combine(verDir, "scripts", "addons");
                Directory.CreateDirectory(addonsDir);
                var dest = Path.Combine(addonsDir, "blender_live_addon.py");
                File.Copy(src, dest, overwrite: true);
                installed.Add(Path.GetFileName(verDir));
            }

            BridgeInstallResult = $"OK: аддон установлен для Blender ({string.Join(", ", installed)}). Включите «Universal 3D Hub: Live Command Bridge» в Preferences -> Add-ons.";
        }
        catch (Exception ex)
        {
            BridgeInstallResult = $"Ошибка установки аддона Blender: {ex.Message}";
        }
    }

    private void InstallUnityBridge()
    {
        var src = ResolveScriptFile("UnityLiveBridge.cs");
        if (src is null)
        {
            BridgeInstallResult = "Ошибка: Scripts/UnityLiveBridge.cs не найден.";
            return;
        }

        try
        {
            var startDir = EditableSettings.UnityProjectsDir;
            var dir = new DirectoryInfo(startDir);
            DirectoryInfo? assetsDir = null;
            while (dir is not null)
            {
                if (dir.Name.Equals("Assets", StringComparison.OrdinalIgnoreCase))
                {
                    assetsDir = dir;
                    break;
                }
                dir = dir.Parent;
            }

            var targetAssetsPath = assetsDir?.FullName ?? Path.Combine(startDir, "Assets");
            var editorDir = Path.Combine(targetAssetsPath, "Editor");
            Directory.CreateDirectory(editorDir);
            var dest = Path.Combine(editorDir, "UnityLiveBridge.cs");
            File.Copy(src, dest, overwrite: true);
            BridgeInstallResult = $"OK: UnityLiveBridge.cs скопирован в {dest}";
        }
        catch (Exception ex)
        {
            BridgeInstallResult = $"Ошибка установки UnityLiveBridge.cs: {ex.Message}";
        }
    }

    private void InstallUe5Bridge()
    {
        var src = ResolveScriptFile("ue5_live_bridge.py");
        if (src is null)
        {
            BridgeInstallResult = "Ошибка: Scripts/ue5_live_bridge.py не найден.";
            return;
        }

        try
        {
            Directory.CreateDirectory(EditableSettings.UnrealProjectsDir);
            var dest = Path.Combine(EditableSettings.UnrealProjectsDir, "ue5_live_bridge.py");
            File.Copy(src, dest, overwrite: true);
            Clipboard.SetText(dest);
            BridgeInstallResult = $"OK: ue5_live_bridge.py скопирован в {dest} (путь скопирован в буфер обмена для UE5 Startup Scripts).";
        }
        catch (Exception ex)
        {
            BridgeInstallResult = $"Ошибка копирования ue5_live_bridge.py: {ex.Message}";
        }
    }

    /// <summary>Освобождает LocalAiService (HttpClient, SemaphoreSlim), созданный для диалога настроек.</summary>
    public void Dispose() => _localAiService.Dispose();
}
```

### `Universal3DHub/Universal3DHub/Services/MaterialMakerService.cs` (608 строк)

```csharp
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Universal3DHub.Models;

namespace Universal3DHub.Services;

public sealed class MaterialMakerRequest
{
    public string Preset { get; set; } = "metal";
    public string AssetName { get; set; } = "Material";
    public string OutputDir { get; set; } = string.Empty;
    public int Size { get; set; } = 1024;
    public TargetTextureProfile TargetProfile { get; set; } = TargetTextureProfile.Ue5Inzoi;
    public Dictionary<string, object?> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public string? SavePtexPath { get; set; }
    public int TimeoutSeconds { get; set; } = 180;
    public bool DryRun { get; set; }
    public bool ConvertWithTexturePipeline { get; set; } = true;
}

public sealed class MaterialMakerReport
{
    [JsonPropertyName("ok")]
    public bool Ok { get; set; }

    [JsonPropertyName("error")]
    public string Error { get; set; } = string.Empty;

    [JsonPropertyName("warnings")]
    public List<string> Warnings { get; set; } = [];

    [JsonPropertyName("dryRun")]
    public bool DryRun { get; set; }

    [JsonPropertyName("preset")]
    public string Preset { get; set; } = string.Empty;

    [JsonPropertyName("presetPath")]
    public string PresetPath { get; set; } = string.Empty;

    [JsonPropertyName("savedPtexPath")]
    public string SavedPtexPath { get; set; } = string.Empty;

    [JsonPropertyName("outputDir")]
    public string OutputDir { get; set; } = string.Empty;

    [JsonPropertyName("prefix")]
    public string Prefix { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public int Size { get; set; }

    [JsonPropertyName("target")]
    public string Target { get; set; } = string.Empty;

    [JsonPropertyName("appliedCount")]
    public int AppliedCount { get; set; }

    [JsonPropertyName("maps")]
    public Dictionary<string, string> Maps { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class MaterialMakerResult
{
    public bool Ok { get; init; }
    public string Error { get; init; } = string.Empty;
    public List<string> Warnings { get; init; } = [];
    public bool IsMissingExecutable { get; init; }
    public bool DryRun { get; init; }
    public string Preset { get; init; } = string.Empty;
    public string PresetPath { get; init; } = string.Empty;
    public string SavedPtexPath { get; init; } = string.Empty;
    public string OutputDir { get; init; } = string.Empty;
    public string ExePathUsed { get; init; } = string.Empty;
    public string CommandPreview { get; init; } = string.Empty;
    public int AppliedCount { get; init; }
    public Dictionary<string, string> Maps { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public TextureConversionSummary? TextureSummary { get; init; }
}

/// <summary>
/// Опциональная интеграция Material Maker (T-135):
/// автопоиск `material_maker.exe`, список 12 базовых пресетов `Scripts/material_maker_presets/*.ptex`,
/// вызов `Scripts/material_maker_worker.py` и стыковка выходных карт с `TexturePipelineService`
/// (DirectX `_N`, `_ORM` для ModKit/UE5 и OpenGL `_Normal`/`_MaskMap` для Unity).
/// </summary>
public sealed class MaterialMakerService
{
    public const string PresetsFolderName = "material_maker_presets";

    public static IReadOnlyList<string> DefaultPresetNames { get; } =
    [
        "concrete",
        "fabric",
        "fog",
        "glass",
        "ground",
        "leather",
        "metal",
        "plastic",
        "sand",
        "smoke",
        "stone",
        "wood"
    ];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IProcessRunner _processRunner;

    public MaterialMakerService(IProcessRunner processRunner)
    {
        ArgumentNullException.ThrowIfNull(processRunner);
        _processRunner = processRunner;
    }

    public static string? AutoDetectMaterialMakerExe()
    {
        var candidateExeNames = OperatingSystem.IsWindows()
            ? new[] { "material_maker.exe", "material-maker.exe" }
            : new[] { "material_maker", "material-maker" };

        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var sep = OperatingSystem.IsWindows() ? ';' : ':';
        foreach (var dir in pathEnv.Split(sep, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            foreach (var exeName in candidateExeNames)
            {
                try
                {
                    var full = Path.Combine(dir, exeName);
                    if (File.Exists(full))
                    {
                        return full;
                    }
                }
                catch
                {
                    // Пропускаем некорректные записи PATH.
                }
            }
        }

        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);

        string[] candidateDirs =
        [
            Path.Combine(programFiles, "Material Maker"),
            Path.Combine(programFilesX86, "Material Maker"),
            Path.Combine(localAppData, "Programs", "Material Maker"),
            @"C:\Tools\MaterialMaker",
            @"C:\Tools\Material Maker",
            @"D:\Tools\MaterialMaker",
            @"D:\MaterialMaker"
        ];

        foreach (var dir in candidateDirs)
        {
            if (string.IsNullOrWhiteSpace(dir))
            {
                continue;
            }

            foreach (var exeName in candidateExeNames)
            {
                try
                {
                    var full = Path.Combine(dir, exeName);
                    if (File.Exists(full))
                    {
                        return full;
                    }
                }
                catch
                {
                    // Игнорируем недоступные пути.
                }
            }
        }

        return null;
    }

    public static string ResolveEffectiveExePath(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var configured = settings.MaterialMakerExePath?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
        {
            return configured;
        }

        var detected = AutoDetectMaterialMakerExe();
        if (!string.IsNullOrWhiteSpace(detected))
        {
            return detected;
        }

        return configured;
    }

    public static IReadOnlyList<string> ListPresets(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return ListPresets(settings.ScriptsDirectory);
    }

    public static IReadOnlyList<string> ListPresets(string? scriptsDirectory)
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var candidateDirs = new List<string>();
        if (!string.IsNullOrWhiteSpace(scriptsDirectory))
        {
            candidateDirs.Add(Path.Combine(scriptsDirectory.Trim(), PresetsFolderName));
        }
        candidateDirs.Add(Path.Combine(AppContext.BaseDirectory, "Scripts", PresetsFolderName));

        foreach (var dir in candidateDirs.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Directory.Exists(dir))
            {
                continue;
            }

            try
            {
                foreach (var file in Directory.GetFiles(dir, "*.ptex", SearchOption.TopDirectoryOnly))
                {
                    var stem = Path.GetFileNameWithoutExtension(file);
                    if (!string.IsNullOrWhiteSpace(stem))
                    {
                        found.Add(stem);
                    }
                }
            }
            catch
            {
                // Пропускаем недоступную директорию.
            }
        }

        if (found.Count == 0)
        {
            return DefaultPresetNames;
        }

        return found
            .OrderBy(static name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string ResolvePresetPath(string presetOrPath, AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var trimmed = presetOrPath?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            return string.Empty;
        }

        if (Path.IsPathRooted(trimmed) && File.Exists(trimmed))
        {
            return trimmed;
        }

        var fileName = trimmed.EndsWith(".ptex", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : trimmed + ".ptex";

        string[] baseDirs =
        [
            Path.Combine(settings.ScriptsDirectory ?? string.Empty, PresetsFolderName),
            Path.Combine(AppContext.BaseDirectory, "Scripts", PresetsFolderName)
        ];

        foreach (var dir in baseDirs)
        {
            if (string.IsNullOrWhiteSpace(dir))
            {
                continue;
            }

            var candidate = Path.Combine(dir, fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return Path.Combine(settings.ScriptsDirectory ?? string.Empty, PresetsFolderName, fileName);
    }

    public static string ResolveWorkerScriptPath(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var inWorkspace = Path.Combine(settings.ScriptsDirectory, "material_maker_worker.py");
        if (File.Exists(inWorkspace))
        {
            return inWorkspace;
        }

        var bundled = Path.Combine(AppContext.BaseDirectory, "Scripts", "material_maker_worker.py");
        return File.Exists(bundled) ? bundled : inWorkspace;
    }

    public static string MapTargetProfileToWorkerTarget(TargetTextureProfile profile)
    {
        return profile switch
        {
            TargetTextureProfile.UnityHdrp => "unity_hdrp",
            TargetTextureProfile.UnityUrp => "unity_urp",
            _ => "unreal"
        };
    }

    public static int NormalizeTextureSize(int size)
    {
        if (size <= 0)
        {
            return 1024;
        }

        return Math.Clamp(size, 256, 4096);
    }

    public static List<string> BuildWorkerArguments(
        string workerScript,
        string exePath,
        string presetPath,
        string outputDir,
        string prefix,
        int size,
        string workerTarget,
        string reportPath,
        int timeoutSeconds,
        string? paramsJson = null,
        string? savePtexPath = null,
        bool dryRun = false)
    {
        var args = new List<string>
        {
            workerScript,
            "--preset", presetPath,
            "--out-dir", outputDir,
            "--prefix", prefix,
            "--size", NormalizeTextureSize(size).ToString(CultureInfo.InvariantCulture),
            "--target", workerTarget,
            "--timeout", Math.Clamp(timeoutSeconds <= 0 ? 180 : timeoutSeconds, 15, 900).ToString(CultureInfo.InvariantCulture),
            "--report", reportPath
        };

        if (!string.IsNullOrWhiteSpace(exePath))
        {
            args.Add("--exe");
            args.Add(exePath);
        }

        if (!string.IsNullOrWhiteSpace(paramsJson))
        {
            args.Add("--params-json");
            args.Add(paramsJson);
        }

        if (!string.IsNullOrWhiteSpace(savePtexPath))
        {
            args.Add("--save-ptex");
            args.Add(savePtexPath);
        }

        if (dryRun)
        {
            args.Add("--dry-run");
        }

        return args;
    }

    public static string FormatWorkerCommandLine(string pythonExe, IReadOnlyList<string> args)
    {
        var parts = new List<string>(args.Count + 1)
        {
            ProcessRunnerService.QuoteArgument(pythonExe)
        };
        foreach (var arg in args)
        {
            parts.Add(ProcessRunnerService.QuoteArgument(arg));
        }
        return string.Join(' ', parts);
    }

    public async Task<MaterialMakerResult> GenerateOrEditPbrMaterialAsync(
        MaterialMakerRequest request,
        AppSettings settings,
        TexturePipelineService? texturePipeline = null,
        Action<string>? log = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(settings);

        var sink = log ?? (_ => { });
        var effectiveExe = ResolveEffectiveExePath(settings);
        var presetPath = ResolvePresetPath(request.Preset, settings);
        var outputDir = string.IsNullOrWhiteSpace(request.OutputDir)
            ? Path.Combine(settings.StagingDir, $"MM_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{SanitizeToken(request.AssetName)}")
            : request.OutputDir.Trim();
        var prefix = $"T_{SanitizeToken(request.AssetName)}";

        if (string.IsNullOrWhiteSpace(presetPath) || !File.Exists(presetPath))
        {
            return new MaterialMakerResult
            {
                Ok = false,
                Error = $"Пресет Material Maker '{request.Preset}' не найден в Scripts/{PresetsFolderName}. Доступные: {string.Join(", ", ListPresets(settings))}.",
                Preset = request.Preset,
                PresetPath = presetPath,
                OutputDir = outputDir
            };
        }

        if (!request.DryRun && (string.IsNullOrWhiteSpace(effectiveExe) || !File.Exists(effectiveExe)))
        {
            return new MaterialMakerResult
            {
                Ok = false,
                IsMissingExecutable = true,
                Error = "Material Maker не установлен или не указан путь MaterialMakerExePath (опционально). Укажите material_maker.exe в Настройках либо используйте generate_pbr_texture (SD/Flux).",
                Preset = Path.GetFileNameWithoutExtension(presetPath),
                PresetPath = presetPath,
                OutputDir = outputDir,
                ExePathUsed = effectiveExe
            };
        }

        var workerScript = ResolveWorkerScriptPath(settings);
        if (!File.Exists(workerScript))
        {
            return new MaterialMakerResult
            {
                Ok = false,
                Error = $"Скрипт воркера material_maker_worker.py не найден: {workerScript}",
                Preset = Path.GetFileNameWithoutExtension(presetPath),
                PresetPath = presetPath,
                OutputDir = outputDir
            };
        }

        Directory.CreateDirectory(outputDir);
        var reportPath = Path.Combine(outputDir, "mm_report.json");
        var paramsJson = request.Parameters.Count > 0
            ? JsonSerializer.Serialize(request.Parameters, JsonOptions)
            : null;
        var workerTarget = MapTargetProfileToWorkerTarget(request.TargetProfile);
        var args = BuildWorkerArguments(
            workerScript,
            effectiveExe,
            presetPath,
            outputDir,
            prefix,
            request.Size,
            workerTarget,
            reportPath,
            request.TimeoutSeconds,
            paramsJson,
            request.SavePtexPath,
            request.DryRun);

        var pythonExe = string.IsNullOrWhiteSpace(settings.I23dPythonExePath) ? "python" : settings.I23dPythonExePath.Trim();
        var preview = FormatWorkerCommandLine(pythonExe, args);
        sink($"[MaterialMaker] Запуск ({request.TargetProfile}, size={NormalizeTextureSize(request.Size).ToString(CultureInfo.InvariantCulture)}, dryRun={request.DryRun}): {preview}");

        var procRes = await _processRunner.RunAsync(
            pythonExe,
            args,
            outputDir,
            environmentVariables: null,
            onOutputLine: line => { if (!string.IsNullOrWhiteSpace(line)) sink($"[MaterialMaker] {line}"); },
            onErrorLine: line => { if (!string.IsNullOrWhiteSpace(line)) sink($"[MaterialMaker:stderr] {line}"); },
            ct).ConfigureAwait(false);

        MaterialMakerReport? report = null;
        if (File.Exists(reportPath))
        {
            try
            {
                var json = await File.ReadAllTextAsync(reportPath, ct).ConfigureAwait(false);
                report = JsonSerializer.Deserialize<MaterialMakerReport>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                sink($"[MaterialMaker] Не удалось прочитать mm_report.json: {ex.Message}");
            }
        }

        var ok = procRes.IsSuccess && report is { Ok: true };
        if (!ok)
        {
            return new MaterialMakerResult
            {
                Ok = false,
                Error = !string.IsNullOrWhiteSpace(report?.Error)
                    ? report.Error
                    : !string.IsNullOrWhiteSpace(procRes.StandardError)
                        ? procRes.StandardError.Trim()
                        : $"material_maker_worker.py завершился с кодом {procRes.ExitCode.ToString(CultureInfo.InvariantCulture)}.",
                Warnings = report?.Warnings ?? [],
                DryRun = request.DryRun,
                Preset = Path.GetFileNameWithoutExtension(presetPath),
                PresetPath = presetPath,
                SavedPtexPath = report?.SavedPtexPath ?? request.SavePtexPath ?? string.Empty,
                OutputDir = outputDir,
                ExePathUsed = effectiveExe,
                CommandPreview = preview,
                AppliedCount = report?.AppliedCount ?? 0,
                Maps = report?.Maps ?? new(StringComparer.OrdinalIgnoreCase)
            };
        }

        var warnings = report is not null ? new List<string>(report.Warnings) : [];
        var maps = report?.Maps is not null
            ? new Dictionary<string, string>(report.Maps, StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        TextureConversionSummary? texSummary = null;
        if (!request.DryRun && request.ConvertWithTexturePipeline && texturePipeline is not null && maps.Count > 0)
        {
            try
            {
                var texCtx = new JobContext
                {
                    JobDirectory = outputDir,
                    ManifestPath = string.Empty,
                    Manifest = new PipelineManifest
                    {
                        JobId = $"MM_{DateTime.UtcNow:yyyyMMdd_HHmmss}",
                        AssetName = SanitizeToken(request.AssetName),
                        TexturesDir = outputDir
                    },
                    Settings = settings,
                    Log = sink,
                    ReportCliError = sink
                };

                texSummary = texturePipeline.ProcessForTarget(texCtx, request.TargetProfile);
                if (request.TargetProfile == TargetTextureProfile.Ue5Inzoi
                    && maps.TryGetValue("N", out var srcNormal)
                    && File.Exists(srcNormal))
                {
                    var dxNormal = Path.Combine(outputDir, $"{prefix}_N.png");
                    if (!string.Equals(Path.GetFullPath(srcNormal), Path.GetFullPath(dxNormal), StringComparison.OrdinalIgnoreCase))
                    {
                        texturePipeline.ConvertNormalMapFormat(srcNormal, dxNormal, NormalMapConvention.DirectX, NormalMapConvention.Auto);
                        maps["N"] = dxNormal;
                    }
                }
            }
            catch (Exception ex)
            {
                warnings.Add($"Ошибка постобработки TexturePipelineService: {ex.Message}");
            }
        }

        return new MaterialMakerResult
        {
            Ok = true,
            Warnings = warnings,
            DryRun = request.DryRun,
            Preset = report?.Preset ?? Path.GetFileNameWithoutExtension(presetPath),
            PresetPath = report?.PresetPath ?? presetPath,
            SavedPtexPath = report?.SavedPtexPath ?? request.SavePtexPath ?? string.Empty,
            OutputDir = outputDir,
            ExePathUsed = effectiveExe,
            CommandPreview = preview,
            AppliedCount = report?.AppliedCount ?? 0,
            Maps = maps,
            TextureSummary = texSummary
        };
    }

    private static string SanitizeToken(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return "Material";
        }

        var chars = raw.Trim()
            .Select(ch => char.IsLetterOrDigit(ch) || ch is '_' or '-' ? ch : '_')
            .ToArray();
        var cleaned = new string(chars).Trim('_');
        return string.IsNullOrWhiteSpace(cleaned) ? "Material" : cleaned;
    }
}
```

### `Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs` (4947 строк)

```csharp
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media.Imaging;
using Universal3DHub.Models;
using Universal3DHub.Services;
using Universal3DHub.Services.Nodes;

namespace Universal3DHub.ViewModels;

public sealed partial class AiCopilotViewModel : ObservableObject
{
    private readonly Func<AppSettings> _getSettings;
    private readonly Func<PipelineManifest?> _getActiveManifest;
    private readonly Func<string?> _getActiveManifestPath;
    private readonly Func<DraftAssetSnapshot> _getDraftAssetInfo;
    private readonly LocalAiService _localAiService;
    private readonly ContextLoaderService _contextLoader;
    private readonly WindowCaptureService _windowCapture;
    private readonly LiveBridgeService _liveBridge;
    private readonly TexturePipelineService _texturePipeline;
    private readonly GenerativeTextureService _generativeTexture;
    private readonly MaterialMakerService _materialMaker;
    private readonly BoneMappingService _boneMappingService;
    private readonly AnimationSolverService _animationSolver;
    private readonly ModKitAdapter _modKitAdapter;
    private readonly UnrealAdapter _unrealAdapter;
    private readonly UnityAdapter _unityAdapter;
    private readonly Action<string> _appendMainLog;
    private readonly Action<string> _reportCliError;
    private readonly Action? _yieldFocusTo3D;

    private static readonly JsonSerializerOptions BioSolverJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions IndentedJsonOptions = new()
    {
        WriteIndented = true
    };

    private CopilotContext _selectedContext = CopilotContext.DAZ;
    private CopilotContext _transitionTargetContext = CopilotContext.Blender;
    private string _inputText = string.Empty;
    private bool _isSending;
    private bool _isAgentLoopEnabled = true;
    private string? _latestSceneSnapshotJson;
    private string? _pendingScreenshotBase64;
    private BitmapSource? _pendingScreenshotThumbnail;
    private string _pendingScreenshotTitle = string.Empty;
    private WindowCaptureResult? _pendingAgentQaCapture;
    private string _i23dReferencePath = string.Empty;
    private string _i23dReferenceSourceKind = "file";
    private string _i23dAssetName = string.Empty;
    private ImageTo3dMode _i23dMode = ImageTo3dMode.FullMeshAndPbr;
    private ImageTo3dAssetKind _i23dAssetKind = ImageTo3dAssetKind.StaticProp;
    private I23dQualityLevel _i23dQuality = I23dQualityLevel.Draft;
    private int _i23dSeedCount = AppSettings.DefaultI23dSeedCount;
    private bool _i23dDirectImportTo3dsMax;
    private string _comfyUiWorkflowPreset = AppSettings.DefaultComfyUiWorkflowPreset;
    private string _comfyUiModelName = AppSettings.DefaultComfyUiModelName;
    private string _pendingI23dSpecPath = string.Empty;
    private string _pendingI23dSummary = string.Empty;
    private string _docsStatusText = string.Empty;
    private string _bridgeStatusSummary = "Мосты не проверены";
    private bool _blenderOnline;
    private bool _maxOnline;
    private bool _dazWatchOnline;
    private bool _unrealOnline;
    private bool _unityOnline;
    private string _lastCopilotError = string.Empty;
    private string _floatingAgentStepStatus = "Готов • DAZ";
    private string _latestAgentOutputText = string.Empty;
    private readonly List<AgentHandoffNote> _sessionHandoffs = [];
    private CancellationTokenSource? _chatCts;

    private sealed record AgentToolRequest(string Tool, string Query, string Code, string RawJson);

    public AiCopilotViewModel(
        Func<AppSettings> getSettings,
        Func<PipelineManifest?> getActiveManifest,
        Func<string?> getActiveManifestPath,
        Func<DraftAssetSnapshot> getDraftAssetInfo,
        LocalAiService localAiService,
        IProcessRunner processRunner,
        Action<string> appendMainLog,
        Action<string> reportCliError,
        Action? yieldFocusTo3D = null,
        GenerativeTextureService? generativeTextureService = null)
    {
        _getSettings = getSettings;
        _getActiveManifest = getActiveManifest;
        _getActiveManifestPath = getActiveManifestPath;
        _getDraftAssetInfo = getDraftAssetInfo;
        _localAiService = localAiService;
        _contextLoader = new ContextLoaderService();
        _windowCapture = new WindowCaptureService();
        _liveBridge = new LiveBridgeService(processRunner);
        _liveBridge.AttachVramBudgetDispatcher(_localAiService);
        _texturePipeline = new TexturePipelineService();
        _generativeTexture = generativeTextureService ?? new GenerativeTextureService();
        _materialMaker = new MaterialMakerService(processRunner);
        _boneMappingService = new BoneMappingService();
        _animationSolver = new AnimationSolverService(_boneMappingService);
        _modKitAdapter = new ModKitAdapter();
        _unrealAdapter = new UnrealAdapter(_texturePipeline, _liveBridge);
        _unityAdapter = new UnityAdapter(_texturePipeline, _liveBridge);
        _appendMainLog = appendMainLog;
        _reportCliError = reportCliError;
        _yieldFocusTo3D = yieldFocusTo3D;

        ReloadDocs();

        SendMessageCommand = new AsyncRelayCommand(SendMessageAsync, () => !IsSending && (!string.IsNullOrWhiteSpace(InputText) || HasPendingScreenshot));
        StopGenerationCommand = new RelayCommand(() => _chatCts?.Cancel(), () => IsSending);
        CaptureScreenshotCommand = new RelayCommand(CaptureActiveWindowScreenshot);
        ClearScreenshotCommand = new RelayCommand(ClearPendingScreenshot, () => HasPendingScreenshot);
        ExecuteCodeBlockCommand = new AsyncRelayCommand(ExecuteCodeBlockAsync);
        CopyCodeBlockCommand = new RelayCommand(CopyCodeBlock);
        CheckBridgesCommand = new AsyncRelayCommand(CheckLiveBridgesAsync);
        InspectActiveSceneCommand = new AsyncRelayCommand(InspectActiveSceneAsync, () => !IsSending);
        SelectStationCommand = new RelayCommand(param =>
        {
            if (param is CopilotContext target && !IsSending)
            {
                SwitchActiveAgentStation(target, recordHandoffIfWorked: true);
            }
        }, _ => !IsSending);
        TransitionToAgentCommand = new AsyncRelayCommand(TransitionToTargetAgentAsync, () => !IsSending && TransitionTargetContext != SelectedContext);
        ReloadDocsCommand = new RelayCommand(ReloadDocs);
        ClearChatCommand = new RelayCommand(() =>
        {
            Messages.Clear();
            _latestSceneSnapshotJson = null;
            _sessionHandoffs.Clear();
            LatestAgentOutputText = string.Empty;
            FloatingAgentStepStatus = $"Готов • {ActiveStationShortName}";
            SaveCopilotHistorySafe();
        }, () => Messages.Count > 0 && !IsSending);
        UnloadVramCommand = new AsyncRelayCommand(UnloadVramAsync, () => !IsSending);
        SelectI23dImageCommand = new RelayCommand(SelectI23dImageFile, () => !IsSending);
        UseScreenshotForI23dCommand = new RelayCommand(UseScreenshotForI23d, () => !IsSending);
        PrepareI23dPlanCommand = new AsyncRelayCommand(PrepareI23dPlanAsync, () => !IsSending && !string.IsNullOrWhiteSpace(I23dReferencePath));
        ConfirmI23dRunCommand = new AsyncRelayCommand(ConfirmI23dRunAsync, () => !IsSending && HasPendingI23dSpec);
        CancelI23dPlanCommand = new RelayCommand(CancelI23dPlan, () => !IsSending && HasPendingI23dSpec);
        RefreshComfyUiPresetsCommand = new RelayCommand(RefreshComfyUiPresets);

        LoadCopilotHistorySafe();
        if (Messages.Count == 0)
        {
            Messages.Add(new CopilotChatMessage
            {
                Role = "assistant",
                Context = CopilotContext.DAZ,
                RawText = "Готов к работе! В каждый момент активен 1 профильный Агент-Помощник (DAZ 3D / Blender 4.2–5.2 / 3ds Max / ModKit / Unreal UE5 / Unity) с общей памятью проекта (CreativeContext).\n" +
                          "• Переключайте станцию сверху или используйте «Передать →», чтобы Universal 3D Hub отключил предыдущую станцию (экономия 8 ГБ VRAM), перенёс FBX/текстуры и передал эстафету.\n" +
                          "• Скриншот активного окна: F9 (или Ctrl+Shift+F9).",
                Segments =
                [
                    new CopilotSegment
                    {
                        Text = "Готов к работе! В каждый момент активен 1 профильный Агент-Помощник (DAZ 3D / Blender 4.2–5.2 / 3ds Max / ModKit / Unreal UE5 / Unity) с общей памятью проекта (CreativeContext).\n" +
                               "• Переключайте станцию сверху или используйте «Передать →», чтобы Universal 3D Hub отключил предыдущую станцию (экономия 8 ГБ VRAM), перенёс FBX/текстуры и передал эстафету.\n" +
                               "• Скриншот активного окна: F9 (или Ctrl+Shift+F9)."
                    }
                ]
            });
        }

        _latestAgentOutputText = Messages.LastOrDefault(m => !m.IsUser)?.RawText ?? string.Empty;
        _floatingAgentStepStatus = $"Готов • {ActiveStationShortName}";
    }

    public ObservableCollection<CopilotChatMessage> Messages { get; } = [];

    public IReadOnlyList<CopilotContext> AvailableContexts { get; } = Enum.GetValues<CopilotContext>();

    public IReadOnlyList<CopilotContext> AvailableTransitionTargets { get; } =
    [
        CopilotContext.DAZ,
        CopilotContext.Blender,
        CopilotContext.Max3ds,
        CopilotContext.ModKit,
        CopilotContext.Unreal,
        CopilotContext.Unity
    ];

    public CopilotContext SelectedContext
    {
        get => _selectedContext;
        set
        {
            if (_selectedContext == value) return;
            SwitchActiveAgentStation(value, recordHandoffIfWorked: true);
        }
    }

    public CopilotContext TransitionTargetContext
    {
        get => _transitionTargetContext;
        set
        {
            if (SetProperty(ref _transitionTargetContext, value))
            {
                RelayCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsDazActive => SelectedContext == CopilotContext.DAZ;
    public bool IsBlenderActive => SelectedContext == CopilotContext.Blender;
    public bool IsMaxActive => SelectedContext == CopilotContext.Max3ds;
    public bool IsModKitActive => SelectedContext == CopilotContext.ModKit;
    public bool IsUnrealActive => SelectedContext == CopilotContext.Unreal;
    public bool IsUnityActive => SelectedContext == CopilotContext.Unity;
    public bool IsGeneralActive => SelectedContext == CopilotContext.General;

    public string ActiveStationShortName => GetShortStationName(SelectedContext);

    public string ActiveAgentStatusText
    {
        get
        {
            var stations = new[]
            {
                CopilotContext.DAZ,
                CopilotContext.Blender,
                CopilotContext.Max3ds,
                CopilotContext.ModKit,
                CopilotContext.Unreal,
                CopilotContext.Unity
            };
            var activeLabel = GetShortStationName(SelectedContext);
            var idle = stations.Where(s => s != SelectedContext).Select(GetShortStationName);
            return $"Активен: {activeLabel} | Отключены: {string.Join(", ", idle)}";
        }
    }

    public bool IsAgentLoopEnabled
    {
        get => _isAgentLoopEnabled;
        set => SetProperty(ref _isAgentLoopEnabled, value);
    }

    public string InputText
    {
        get => _inputText;
        set
        {
            if (SetProperty(ref _inputText, value))
            {
                RelayCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsSending
    {
        get => _isSending;
        private set
        {
            if (SetProperty(ref _isSending, value))
            {
                RelayCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool HasPendingScreenshot => !string.IsNullOrWhiteSpace(_pendingScreenshotBase64);

    public BitmapSource? PendingScreenshotThumbnail
    {
        get => _pendingScreenshotThumbnail;
        private set => SetProperty(ref _pendingScreenshotThumbnail, value);
    }

    public string PendingScreenshotTitle
    {
        get => _pendingScreenshotTitle;
        private set => SetProperty(ref _pendingScreenshotTitle, value);
    }

    public string DocsStatusText
    {
        get => _docsStatusText;
        private set => SetProperty(ref _docsStatusText, value);
    }

    public string FloatingAgentStepStatus
    {
        get => _floatingAgentStepStatus;
        private set => SetProperty(ref _floatingAgentStepStatus, value);
    }

    public string LatestAgentOutputText
    {
        get => _latestAgentOutputText;
        private set
        {
            if (SetProperty(ref _latestAgentOutputText, value))
            {
                OnPropertyChanged(nameof(HasLatestAgentOutput));
            }
        }
    }

    public bool HasLatestAgentOutput => !string.IsNullOrWhiteSpace(_latestAgentOutputText);

    public string BridgeStatusSummary
    {
        get => _bridgeStatusSummary;
        private set => SetProperty(ref _bridgeStatusSummary, value);
    }

    public bool BlenderOnline
    {
        get => _blenderOnline;
        private set => SetProperty(ref _blenderOnline, value);
    }

    public bool MaxOnline
    {
        get => _maxOnline;
        private set => SetProperty(ref _maxOnline, value);
    }

    public bool DazWatchOnline
    {
        get => _dazWatchOnline;
        private set => SetProperty(ref _dazWatchOnline, value);
    }

    public bool UnrealOnline
    {
        get => _unrealOnline;
        private set => SetProperty(ref _unrealOnline, value);
    }

    public bool UnityOnline
    {
        get => _unityOnline;
        private set => SetProperty(ref _unityOnline, value);
    }

    public string LastCopilotError
    {
        get => _lastCopilotError;
        private set => SetProperty(ref _lastCopilotError, value);
    }

    public AsyncRelayCommand SendMessageCommand { get; }
    public RelayCommand StopGenerationCommand { get; }
    public RelayCommand CaptureScreenshotCommand { get; }
    public RelayCommand ClearScreenshotCommand { get; }
    public AsyncRelayCommand ExecuteCodeBlockCommand { get; }
    public RelayCommand CopyCodeBlockCommand { get; }
    public AsyncRelayCommand CheckBridgesCommand { get; }
    public AsyncRelayCommand InspectActiveSceneCommand { get; }
    public RelayCommand SelectStationCommand { get; }
    public AsyncRelayCommand TransitionToAgentCommand { get; }
    public RelayCommand ReloadDocsCommand { get; }
    public RelayCommand ClearChatCommand { get; }
    public AsyncRelayCommand UnloadVramCommand { get; }
    public RelayCommand SelectI23dImageCommand { get; }
    public RelayCommand UseScreenshotForI23dCommand { get; }
    public AsyncRelayCommand PrepareI23dPlanCommand { get; }
    public AsyncRelayCommand ConfirmI23dRunCommand { get; }
    public RelayCommand CancelI23dPlanCommand { get; }
    public RelayCommand RefreshComfyUiPresetsCommand { get; }

    public static IReadOnlyList<ImageTo3dMode> I23dModeOptions { get; } = Enum.GetValues<ImageTo3dMode>();
    public static IReadOnlyList<ImageTo3dAssetKind> I23dAssetKindOptions { get; } = Enum.GetValues<ImageTo3dAssetKind>();
    public static IReadOnlyList<I23dQualityLevel> I23dQualityOptions { get; } = Enum.GetValues<I23dQualityLevel>();
    public ObservableCollection<string> AvailableComfyUiWorkflowPresets { get; } = [];
    public IReadOnlyList<string> AvailableComfyUiModels => ImageTo3dService.DefaultComfyUiModelPresets;

    public string I23dReferencePath
    {
        get => _i23dReferencePath;
        set
        {
            if (SetProperty(ref _i23dReferencePath, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(I23dReferenceLabel));
                RelayCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string I23dReferenceLabel => string.IsNullOrWhiteSpace(_i23dReferencePath)
        ? "Фото не выбрано"
        : Path.GetFileName(_i23dReferencePath);

    public string I23dAssetName
    {
        get => _i23dAssetName;
        set => SetProperty(ref _i23dAssetName, value ?? string.Empty);
    }

    public ImageTo3dMode I23dMode
    {
        get => _i23dMode;
        set => SetProperty(ref _i23dMode, value);
    }

    public ImageTo3dAssetKind I23dAssetKind
    {
        get => _i23dAssetKind;
        set => SetProperty(ref _i23dAssetKind, value);
    }

    public I23dQualityLevel I23dQuality
    {
        get => _i23dQuality;
        set => SetProperty(ref _i23dQuality, value);
    }

    public int I23dSeedCount
    {
        get => _i23dSeedCount;
        set => SetProperty(ref _i23dSeedCount, Math.Clamp(value, AppSettings.MinI23dSeedCount, AppSettings.MaxI23dSeedCountLimit));
    }

    public bool I23dDirectImportTo3dsMax
    {
        get => _i23dDirectImportTo3dsMax;
        set => SetProperty(ref _i23dDirectImportTo3dsMax, value);
    }

    public string ComfyUiWorkflowPreset
    {
        get => _comfyUiWorkflowPreset;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var normalized = value.Trim();
            if (SetProperty(ref _comfyUiWorkflowPreset, normalized))
            {
                _getSettings().ComfyUiWorkflowPreset = normalized;
            }
        }
    }

    public string ComfyUiModelName
    {
        get => _comfyUiModelName;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var normalized = value.Trim();
            if (SetProperty(ref _comfyUiModelName, normalized))
            {
                _getSettings().ComfyUiModelName = normalized;
            }
        }
    }

    public string PendingI23dSpecPath
    {
        get => _pendingI23dSpecPath;
        private set
        {
            if (SetProperty(ref _pendingI23dSpecPath, value ?? string.Empty))
            {
                OnPropertyChanged(nameof(HasPendingI23dSpec));
                RelayCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string PendingI23dSummary
    {
        get => _pendingI23dSummary;
        private set => SetProperty(ref _pendingI23dSummary, value ?? string.Empty);
    }

    public bool HasPendingI23dSpec => !string.IsNullOrWhiteSpace(_pendingI23dSpecPath);

    public void RefreshComfyUiPresets()
    {
        var settings = _getSettings();
        var currentPreset = string.IsNullOrWhiteSpace(settings.ComfyUiWorkflowPreset)
            ? AppSettings.DefaultComfyUiWorkflowPreset
            : settings.ComfyUiWorkflowPreset.Trim();
        var currentModel = ImageTo3dService.ResolveEffectiveModelName(settings);

        var presets = ImageTo3dService.ListComfyUiWorkflowPresets(settings);
        AvailableComfyUiWorkflowPresets.Clear();
        foreach (var preset in presets)
        {
            AvailableComfyUiWorkflowPresets.Add(preset);
        }

        if (!AvailableComfyUiWorkflowPresets.Any(p => string.Equals(p, currentPreset, StringComparison.OrdinalIgnoreCase)))
        {
            AvailableComfyUiWorkflowPresets.Add(currentPreset);
        }

        var matchedPreset = AvailableComfyUiWorkflowPresets
            .FirstOrDefault(p => string.Equals(p, currentPreset, StringComparison.OrdinalIgnoreCase))
            ?? AppSettings.DefaultComfyUiWorkflowPreset;

        _comfyUiWorkflowPreset = matchedPreset;
        settings.ComfyUiWorkflowPreset = matchedPreset;
        OnPropertyChanged(nameof(ComfyUiWorkflowPreset));

        _comfyUiModelName = currentModel;
        settings.ComfyUiModelName = currentModel;
        OnPropertyChanged(nameof(ComfyUiModelName));
    }

    public void ReloadDocs()
    {
        _contextLoader.Reload(_getSettings());
        DocsStatusText = _contextLoader.DocsSummaryText;
        RefreshComfyUiPresets();
        _appendMainLog($"[Copilot] База знаний обновлена: {DocsStatusText}");
    }

    public void AppendExternalNote(string text, CopilotContext context = CopilotContext.General)
    {
        AddSystemNote(text, context);
    }

    private void SwitchActiveAgentStation(CopilotContext nextStation, bool recordHandoffIfWorked, string? explicitHandoffSummary = null)
    {
        var previous = _selectedContext;
        if (previous == nextStation)
        {
            return;
        }

        if (recordHandoffIfWorked)
        {
            var lastAssist = Messages.LastOrDefault(m => !m.IsUser && m.Context == previous)?.RawText;
            var summary = !string.IsNullOrWhiteSpace(explicitHandoffSummary)
                ? explicitHandoffSummary
                : (!string.IsNullOrWhiteSpace(lastAssist)
                    ? TruncateOneLine(lastAssist, 260)
                    : $"Сеанс Агента {GetShortStationName(previous)} завершён пользователем.");

            RecordHandoffNote(previous, nextStation, summary);
        }

        _selectedContext = nextStation;
        _latestSceneSnapshotJson = null;

        var manifest = _getActiveManifest();
        if (manifest is not null)
        {
            manifest.ActiveAgent = nextStation.ToString();
            PersistManifestSafe(manifest);
        }

        OnPropertyChanged(nameof(SelectedContext));
        OnPropertyChanged(nameof(IsDazActive));
        OnPropertyChanged(nameof(IsBlenderActive));
        OnPropertyChanged(nameof(IsMaxActive));
        OnPropertyChanged(nameof(IsModKitActive));
        OnPropertyChanged(nameof(IsUnrealActive));
        OnPropertyChanged(nameof(IsUnityActive));
        OnPropertyChanged(nameof(IsGeneralActive));
        OnPropertyChanged(nameof(ActiveStationShortName));
        OnPropertyChanged(nameof(ActiveAgentStatusText));

        TransitionTargetContext = SuggestNextStation(nextStation);
        if (!IsSending)
        {
            FloatingAgentStepStatus = $"Готов • {ActiveStationShortName}";
        }
        RelayCommand.RaiseCanExecuteChanged();
        _appendMainLog($"[Hub] Отключён Агент {GetShortStationName(previous)} -> Активирован Агент {GetShortStationName(nextStation)}.");
    }

    private void RecordHandoffNote(CopilotContext from, CopilotContext to, string summary)
    {
        var note = new AgentHandoffNote
        {
            FromAgent = GetShortStationName(from),
            ToAgent = GetShortStationName(to),
            Summary = summary,
            Timestamp = DateTime.Now.ToString("HH:mm:ss")
        };

        _sessionHandoffs.Add(note);
        if (_sessionHandoffs.Count > 12)
        {
            _sessionHandoffs.RemoveAt(0);
        }

        var manifest = _getActiveManifest();
        if (manifest is not null)
        {
            manifest.HandoffHistory.Add(note);
            manifest.CreativeContext ??= new CreativeContextState();
            manifest.CreativeContext.StationWorkLog.Add($"[{note.Timestamp}] {note.FromAgent}: {TruncateOneLine(summary, 180)}");
            if (manifest.CreativeContext.StationWorkLog.Count > 20)
            {
                manifest.CreativeContext.StationWorkLog.RemoveAt(0);
            }
            PersistManifestSafe(manifest);
        }
    }

    private void PersistManifestSafe(PipelineManifest manifest)
    {
        var path = _getActiveManifestPath();
        if (string.IsNullOrWhiteSpace(path)) return;
        try
        {
            manifest.SaveToFile(path);
        }
        catch
        {
            // Игнорируем временную блокировку файла
        }
    }

    private static CopilotContext SuggestNextStation(CopilotContext current) => current switch
    {
        CopilotContext.DAZ => CopilotContext.Blender,
        CopilotContext.Blender => CopilotContext.Unreal,
        CopilotContext.Max3ds => CopilotContext.Unreal,
        CopilotContext.Unreal => CopilotContext.ModKit,
        CopilotContext.Unity => CopilotContext.Blender,
        CopilotContext.ModKit => CopilotContext.Blender,
        _ => CopilotContext.DAZ
    };

    private static string GetShortStationName(CopilotContext ctx) => ctx switch
    {
        CopilotContext.DAZ => "DAZ 3D",
        CopilotContext.Blender => "Blender",
        CopilotContext.Max3ds => "3ds Max",
        CopilotContext.ModKit => "inZOI ModKit",
        CopilotContext.Unreal => "Unreal UE5",
        CopilotContext.Unity => "Unity",
        _ => "Hub"
    };

    public void CaptureActiveWindowScreenshot()
    {
        try
        {
            var cap = _windowCapture.CaptureActiveOrContextWindow(SelectedContext);
            _pendingScreenshotBase64 = cap.Base64Png;
            PendingScreenshotThumbnail = cap.Thumbnail;
            PendingScreenshotTitle = $"{cap.WindowTitle} ({cap.Width}x{cap.Height})";
            OnPropertyChanged(nameof(HasPendingScreenshot));
            RelayCommand.RaiseCanExecuteChanged();
            _appendMainLog($"[Copilot] Захвачен скриншот окна: {PendingScreenshotTitle}");
        }
        catch (Exception ex)
        {
            LastCopilotError = $"Ошибка захвата скриншота: {ex.Message}";
            _reportCliError(LastCopilotError);
            _appendMainLog($"[Copilot ERR] {LastCopilotError}");
        }
    }

    private void ClearPendingScreenshot()
    {
        _pendingScreenshotBase64 = null;
        PendingScreenshotThumbnail = null;
        PendingScreenshotTitle = string.Empty;
        OnPropertyChanged(nameof(HasPendingScreenshot));
        RelayCommand.RaiseCanExecuteChanged();
    }

    private async Task InspectActiveSceneAsync()
    {
        IsSending = true;
        try
        {
            var res = await InspectStationInternalAsync(SelectedContext, _getSettings(), CancellationToken.None);
            if (!res.Ok)
            {
                LastCopilotError = $"[Inspector/{SelectedContext}] {res.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"Не удалось прочитать сцену {GetShortStationName(SelectedContext)}: {res.Error}", SelectedContext);
                return;
            }

            _latestSceneSnapshotJson = res.DataJson;
            var summary = string.IsNullOrWhiteSpace(res.DataJson)
                ? res.Output
                : $"{res.Output}\nСнимок загружен в контекст Агента {GetShortStationName(SelectedContext)}.";

            AddSystemNote(summary, SelectedContext);
            _appendMainLog($"[Inspector/{SelectedContext}] {res.Output}");
        }
        catch (Exception ex)
        {
            LastCopilotError = ex.ToString();
            _reportCliError(LastCopilotError);
            AddSystemNote($"Ошибка инспектора {GetShortStationName(SelectedContext)}: {ex.Message}", SelectedContext);
        }
        finally
        {
            IsSending = false;
        }
    }

    private async Task<LiveExecutionResult> InspectStationInternalAsync(
        CopilotContext station,
        AppSettings settings,
        CancellationToken ct)
    {
        switch (station)
        {
            case CopilotContext.DAZ:
                return await _liveBridge.InspectDazSceneAsync(settings, ct);
            case CopilotContext.Blender:
                return await _liveBridge.InspectBlenderSceneAsync(
                    settings,
                    ct,
                    headlessContext: BuildBlenderHeadlessContext(settings));
            case CopilotContext.Max3ds:
                return await _liveBridge.InspectMaxSceneAsync(settings, ct);
            case CopilotContext.Unreal:
                return await _liveBridge.InspectUnrealSceneAsync(settings, ct);
            case CopilotContext.Unity:
            {
                var draft = _getDraftAssetInfo();
                return await _liveBridge.InspectUnityWorkspaceOrLiveAsync(
                    settings,
                    _getActiveManifest(),
                    draft.SourceFbxPath,
                    draft.TexturesDir,
                    draft.AssetName,
                    ct);
            }
            case CopilotContext.ModKit:
            {
                var draft = _getDraftAssetInfo();
                return await _liveBridge.InspectModKitWorkspaceAsync(
                    settings,
                    _getActiveManifest(),
                    draft.SourceFbxPath,
                    draft.TexturesDir,
                    draft.AssetName,
                    ct);
            }
            default:
            {
                var status = await _liveBridge.CheckStatusesAsync(settings, ct);
                var draft = _getDraftAssetInfo();
                var qa = await _liveBridge.InspectModKitWorkspaceAsync(
                    settings,
                    _getActiveManifest(),
                    draft.SourceFbxPath,
                    draft.TexturesDir,
                    draft.AssetName,
                    ct);
                var summary = $"Мосты: Blender={(status.BlenderOnline ? "ON" : "OFF")}, Max={(status.MaxOnline ? "ON" : "OFF")}, UE5={(status.UnrealOnline ? "ON" : "OFF")}, Unity={(status.UnityOnline ? "ON" : "OFF")}, DAZ={(status.DazWatchOnline ? "Watch" : "Queue")}.\n{qa.Output}";
                return new LiveExecutionResult(true, summary, string.Empty, qa.DataJson);
            }
        }
    }

    private async Task TransitionToTargetAgentAsync()
    {
        var target = TransitionTargetContext;
        if (target == SelectedContext)
        {
            return;
        }

        IsSending = true;
        try
        {
            var msg = await ExecuteHubTransitionInternalAsync(
                SelectedContext,
                target,
                reason: "Запрос пользователя на переход между программами",
                CancellationToken.None);
            AddSystemNote(msg, target);
        }
        catch (Exception ex)
        {
            LastCopilotError = ex.ToString();
            _reportCliError(LastCopilotError);
            AddSystemNote($"Ошибка перехода через Hub: {ex.Message}", SelectedContext);
        }
        finally
        {
            IsSending = false;
        }
    }

    private async Task<string> ExecuteHubTransitionInternalAsync(
        CopilotContext from,
        CopilotContext to,
        string reason,
        CancellationToken ct)
    {
        var settings = _getSettings();
        settings.EnsureWorkspaceDirectories();
        var ctx = BuildEffectiveJobContext(settings);
        var logLines = new List<string>
        {
            $"[Hub Диспетчер] Переход: {GetShortStationName(from)} -> {GetShortStationName(to)} ({reason})"
        };

        // 1. Выгружаем модель из VRAM перед операциями экспорта/импорта при включенной опции
        await _localAiService.UnloadVramModelAsync(settings, _appendMainLog, ct);

        // 2. Экспорт из исходящего живого моста (если это Blender или 3ds Max и мост онлайн)
        var workingFbx = ctx.Manifest.FbxFilePath;
        if (from == CopilotContext.Blender)
        {
            var ping = await _liveBridge.CheckStatusesAsync(settings, ct);
            if (ping.BlenderOnline)
            {
                var exportAction = to switch
                {
                    CopilotContext.Unity => "export_unity_fbx",
                    CopilotContext.Unreal => "export_ue5_fbx",
                    _ => "export_modkit_fbx"
                };
                var expRes = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                    new Dictionary<string, object?> { ["action"] = exportAction, ["path"] = workingFbx },
                    settings,
                    ct,
                    headlessContext: BuildBlenderHeadlessContext(settings));
                logLines.Add(expRes.Ok
                    ? $"[Hub/Export Blender ({exportAction})] {expRes.Output}"
                    : $"[Hub/Export Blender WARN] {expRes.Error}");
            }
        }
        else if (from == CopilotContext.Max3ds)
        {
            var ping = await _liveBridge.CheckStatusesAsync(settings, ct);
            if (ping.MaxOnline)
            {
                var expRes = await _liveBridge.ExecuteMaxStructuredActionAsync(
                    new Dictionary<string, object?> { ["action"] = "export_fbx", ["path"] = workingFbx },
                    settings,
                    ct);
                logLines.Add(expRes.Ok
                    ? $"[Hub/Export 3dsMax] {expRes.Output}"
                    : $"[Hub/Export 3dsMax WARN] {expRes.Error}");
            }
        }

        // 3. Проверка FBX и контракта
        var qa = await _liveBridge.InspectModKitWorkspaceAsync(
            settings,
            ctx.Manifest,
            workingFbx,
            ctx.Manifest.TexturesDir,
            ctx.Manifest.AssetName,
            ct);
        logLines.Add($"[Hub Validate] {qa.Output}");

        // 4. Перенос в целевую станцию (ModKit / Unreal / Unity / Blender / 3ds Max)
        if (to == CopilotContext.ModKit && File.Exists(workingFbx))
        {
            var mkRes = await _modKitAdapter.ImportFromWorkspaceAsync(ctx, StepExecutionMode.Auto, ct);
            logLines.Add(mkRes.Success
                ? $"[Hub -> ModKit] {mkRes.Message}"
                : $"[Hub -> ModKit ERR] {mkRes.Message}");
        }
        else if (to == CopilotContext.Unreal && File.Exists(workingFbx))
        {
            var ueRes = await _unrealAdapter.ImportFromWorkspaceAsync(ctx, StepExecutionMode.Auto, ct);
            logLines.Add(ueRes.Success
                ? $"[Hub -> Unreal UE5] {ueRes.Message}"
                : $"[Hub -> Unreal UE5 ERR] {ueRes.Message}");
        }
        else if (to == CopilotContext.Unity && File.Exists(workingFbx))
        {
            var unityRes = await _unityAdapter.ImportFromWorkspaceAsync(ctx, StepExecutionMode.Auto, ct);
            logLines.Add(unityRes.Success
                ? $"[Hub -> Unity] {unityRes.Message}"
                : $"[Hub -> Unity ERR] {unityRes.Message}");
        }
        else if (to == CopilotContext.Blender && File.Exists(workingFbx))
        {
            var ping = await _liveBridge.CheckStatusesAsync(settings, ct);
            if (ping.BlenderOnline)
            {
                var impRes = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                    new Dictionary<string, object?> { ["action"] = "import_fbx", ["path"] = workingFbx },
                    settings,
                    ct,
                    headlessContext: BuildBlenderHeadlessContext(settings));
                logLines.Add(impRes.Ok
                    ? $"[Hub -> Blender Import] {impRes.Output}"
                    : $"[Hub -> Blender Import WARN] {impRes.Error}");
            }
            else
            {
                logLines.Add($"[Hub -> Blender] Мост Blender офлайн — откройте Blender с аддоном или запустите шаг Blender в маршруте. FBX готов: {workingFbx}");
            }
        }
        else if (to == CopilotContext.Max3ds && File.Exists(workingFbx))
        {
            var ping = await _liveBridge.CheckStatusesAsync(settings, ct);
            if (ping.MaxOnline)
            {
                var impRes = await _liveBridge.ExecuteMaxStructuredActionAsync(
                    new Dictionary<string, object?> { ["action"] = "import_fbx", ["path"] = workingFbx },
                    settings,
                    ct);
                logLines.Add(impRes.Ok
                    ? $"[Hub -> 3ds Max Import] {impRes.Output}"
                    : $"[Hub -> 3ds Max Import WARN] {impRes.Error}");
            }
            else
            {
                logLines.Add($"[Hub -> 3ds Max] Мост Max офлайн — запустите Scripts/max_live_listener.py. FBX готов: {workingFbx}");
            }
        }
        else if (!File.Exists(workingFbx))
        {
            logLines.Add($"[Hub INFO] Рабочий FBX пока отсутствует ({workingFbx}) — переключаем только активного помощника.");
        }

        if (ctx.Manifest.CreativeContext is not null && to is CopilotContext.ModKit or CopilotContext.Unreal or CopilotContext.Unity)
        {
            ctx.Manifest.CreativeContext.TargetEngineProfile = to switch
            {
                CopilotContext.Unreal => "Ue5Mannequin",
                CopilotContext.Unity => "UnityHumanoid",
                _ => "InzoiBase"
            };
            PersistManifestSafe(ctx.Manifest);
        }

        // 5. Отключаем старого агента, записываем эстафету и подключаем нового агента
        var handoffSummary = $"{reason}. {qa.Output}";
        SwitchActiveAgentStation(to, recordHandoffIfWorked: true, explicitHandoffSummary: handoffSummary);

        // 6. Снимаем свежий снимок новой станции (если она живая или ModKit/Unity)
        var inspectNew = await InspectStationInternalAsync(to, settings, ct);
        if (inspectNew.Ok)
        {
            _latestSceneSnapshotJson = inspectNew.DataJson;
            if (!string.IsNullOrWhiteSpace(inspectNew.DataJson))
            {
                UpdateCreativeContextFromObservation(to, inspectNew.DataJson);
            }
            logLines.Add($"[Hub -> Агент {GetShortStationName(to)}] Снимок загружен: {inspectNew.Output}");
        }

        var fullReport = string.Join(Environment.NewLine, logLines);
        _appendMainLog(fullReport);
        return fullReport;
    }

    private JobContext BuildEffectiveJobContext(AppSettings settings)
    {
        var active = _getActiveManifest();
        var activePath = _getActiveManifestPath();
        if (active is not null && !string.IsNullOrWhiteSpace(activePath))
        {
            return new JobContext
            {
                JobDirectory = Path.GetDirectoryName(activePath) ?? settings.StagingDir,
                ManifestPath = activePath,
                Manifest = active,
                Settings = settings,
                Log = _appendMainLog,
                ReportCliError = _reportCliError
            };
        }

        var draft = _getDraftAssetInfo();
        var safeAsset = Regex.Replace(string.IsNullOrWhiteSpace(draft.AssetName) ? "ModKit_Asset" : draft.AssetName.Trim(), @"[^A-Za-z0-9_\-]+", "_");
        var stagingDir = Path.Combine(settings.StagingDir, $"Interactive_{safeAsset}");
        var stagingTexDir = Path.Combine(stagingDir, "Textures");
        Directory.CreateDirectory(stagingDir);
        Directory.CreateDirectory(stagingTexDir);

        var stagingFbx = Path.Combine(stagingDir, "current.fbx");
        if (!string.IsNullOrWhiteSpace(draft.SourceFbxPath) && File.Exists(draft.SourceFbxPath))
        {
            if (!File.Exists(stagingFbx) || File.GetLastWriteTimeUtc(draft.SourceFbxPath) > File.GetLastWriteTimeUtc(stagingFbx))
            {
                File.Copy(draft.SourceFbxPath, stagingFbx, overwrite: true);
            }
        }

        if (!string.IsNullOrWhiteSpace(draft.TexturesDir) && Directory.Exists(draft.TexturesDir))
        {
            foreach (var file in Directory.GetFiles(draft.TexturesDir, "*.*", SearchOption.TopDirectoryOnly))
            {
                var dest = Path.Combine(stagingTexDir, Path.GetFileName(file));
                if (!File.Exists(dest))
                {
                    File.Copy(file, dest, overwrite: false);
                }
            }
        }

        var manifest = new PipelineManifest
        {
            JobId = $"Live_{safeAsset}",
            AssetName = safeAsset,
            AssetType = draft.AssetType,
            Direction = draft.Direction,
            CurrentSkeleton = draft.CurrentSkeleton,
            TargetSkeleton = draft.TargetSkeleton,
            FbxFilePath = File.Exists(stagingFbx) ? stagingFbx : draft.SourceFbxPath,
            TexturesDir = Directory.Exists(draft.TexturesDir) ? draft.TexturesDir : stagingTexDir,
            ActiveAgent = SelectedContext.ToString(),
            HandoffHistory = [.. _sessionHandoffs]
        };

        return new JobContext
        {
            JobDirectory = stagingDir,
            ManifestPath = Path.Combine(stagingDir, "manifest.json"),
            Manifest = manifest,
            Settings = settings,
            Log = _appendMainLog,
            ReportCliError = _reportCliError
        };
    }

    private async Task SendMessageAsync()
    {
        var prompt = InputText.Trim();
        if (string.IsNullOrWhiteSpace(prompt) && !HasPendingScreenshot)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(prompt))
        {
            prompt = "Проанализируй приложенный скриншот и подскажи следующие шаги.";
        }

        var activeStation = SelectedContext;
        var userMsg = new CopilotChatMessage
        {
            Role = "user",
            Context = activeStation,
            RawText = prompt,
            ScreenshotBase64 = _pendingScreenshotBase64,
            ScreenshotThumbnail = PendingScreenshotThumbnail,
            CapturedWindowTitle = PendingScreenshotTitle,
            Segments = [new CopilotSegment { Text = prompt }]
        };

        Messages.Add(userMsg);
        InputText = string.Empty;
        ClearPendingScreenshot();
        SaveCopilotHistorySafe();
        IsSending = true;
        _chatCts = new CancellationTokenSource();

        try
        {
            var settings = _getSettings();
            var stationShort = GetShortStationName(activeStation);
            FloatingAgentStepStatus = $"Запрос • {stationShort}";

            if (!IsAgentLoopEnabled)
            {
                var systemPrompt = _contextLoader.BuildCopilotSystemPrompt(
                    activeStation,
                    _getActiveManifest(),
                    settings,
                    isAgentLoopEnabled: false,
                    latestSceneSnapshot: _latestSceneSnapshotJson,
                    latestUserPrompt: prompt,
                    handoffs: GetCombinedHandoffs());

                var streamMsg = new CopilotChatMessage
                {
                    Role = "assistant",
                    Context = activeStation,
                    RawText = "Генерация ответа...",
                    Segments = [new CopilotSegment { Text = "Генерация ответа..." }]
                };
                Messages.Add(streamMsg);
                FloatingAgentStepStatus = $"Генерация • {stationShort}";

                var lastUiUpdate = DateTime.UtcNow;
                var rawReply = await _localAiService.StreamCopilotChatAsync(
                    Messages.Take(Messages.Count - 1).ToList(),
                    systemPrompt,
                    settings,
                    accumulated =>
                    {
                        var now = DateTime.UtcNow;
                        if ((now - lastUiUpdate).TotalMilliseconds < 75) return;
                        lastUiUpdate = now;
                        var preview = LocalAiService.StripThinkBlocks(accumulated);
                        if (string.IsNullOrWhiteSpace(preview)) preview = "Модель размышляет...";
                        RunOnUiThread(() =>
                        {
                            streamMsg.RawText = preview;
                            streamMsg.Segments = [new CopilotSegment { Text = preview }];
                            LatestAgentOutputText = preview;
                        });
                    },
                    _chatCts.Token,
                    activeContext: activeStation,
                    modelOverride: ResolveCopilotModelOverride(settings));

                var reply = LocalAiService.StripThinkBlocks(rawReply);
                streamMsg.RawText = reply;
                streamMsg.Segments = ParseMessageSegments(reply, activeStation);
                LatestAgentOutputText = reply;
                FloatingAgentStepStatus = $"Готово • {stationShort}";
                LastCopilotError = string.Empty;
                SaveCopilotHistorySafe();
                return;
            }

            await RunAgentLoopAsync(activeStation, settings, _chatCts.Token);
            SaveCopilotHistorySafe();
        }
        catch (OperationCanceledException)
        {
            _appendMainLog("[Copilot] Генерация остановлена пользователем.");
            FloatingAgentStepStatus = $"Остановлено • {GetShortStationName(SelectedContext)}";
            AddSystemNote("Генерация ответа остановлена пользователем.", SelectedContext);
            SaveCopilotHistorySafe();
        }
        catch (Exception ex)
        {
            var errMsg = $"Ошибка LocalAI в чате копилота: {ex.Message}";
            LastCopilotError = ex.ToString();
            _reportCliError(errMsg);
            _appendMainLog($"[Copilot ERR] {errMsg}");
            FloatingAgentStepStatus = $"Ошибка • {GetShortStationName(SelectedContext)}";
            AddSystemNote(errMsg, SelectedContext);
        }
        finally
        {
            _chatCts?.Dispose();
            _chatCts = null;
            IsSending = false;
        }
    }

    private static string? ResolveCopilotModelOverride(AppSettings settings) =>
        settings.UseAgentOrchestratorFastForCopilot &&
        settings.LocalAiBaseUrl.Contains(":5055", StringComparison.OrdinalIgnoreCase)
            ? "agent-orchestrator-fast"
            : null;

    private IReadOnlyList<AgentHandoffNote> GetCombinedHandoffs()
    {
        var manifest = _getActiveManifest();
        return manifest is { HandoffHistory.Count: > 0 } ? manifest.HandoffHistory : _sessionHandoffs;
    }

    private async Task RunAgentLoopAsync(CopilotContext station, AppSettings settings, CancellationToken ct)
    {
        var maxIterations = AppSettings.NormalizeCopilotAgentSteps(settings.MaxCopilotAgentSteps);
        var conversation = Messages.ToList();
        var originalUserPrompt = conversation.LastOrDefault(m => m.IsUser)?.RawText ?? string.Empty;
        var modelOverride = ResolveCopilotModelOverride(settings);
        string? lastToolSignature = null;
        var consecutiveToolCount = 0;

        var stationLabel = GetShortStationName(station);
        var lastCompletedStep = 0;

        for (var step = 1; step <= maxIterations; step++)
        {
            ct.ThrowIfCancellationRequested();
            lastCompletedStep = step;
            FloatingAgentStepStatus = $"Шаг {step}/{maxIterations} • {stationLabel} (анализ...)";

            var systemPrompt = _contextLoader.BuildCopilotSystemPrompt(
                station,
                _getActiveManifest(),
                settings,
                isAgentLoopEnabled: true,
                latestSceneSnapshot: _latestSceneSnapshotJson,
                latestUserPrompt: originalUserPrompt,
                handoffs: GetCombinedHandoffs());

            var assistantMsg = new CopilotChatMessage
            {
                Role = "assistant",
                Context = station,
                RawText = $"[Шаг {step}/{maxIterations}] Анализ и подготовка...",
                Segments = [new CopilotSegment { Text = $"[Шаг {step}/{maxIterations}] Анализ и подготовка..." }]
            };
            Messages.Add(assistantMsg);
            if (string.IsNullOrWhiteSpace(LatestAgentOutputText))
            {
                LatestAgentOutputText = assistantMsg.RawText;
            }

            var lastUiUpdate = DateTime.UtcNow;
            var rawReply = await _localAiService.StreamCopilotChatAsync(
                conversation,
                systemPrompt,
                settings,
                accumulated =>
                {
                    var now = DateTime.UtcNow;
                    if ((now - lastUiUpdate).TotalMilliseconds < 75) return;
                    lastUiUpdate = now;
                    var stripped = LocalAiService.StripThinkBlocks(accumulated);
                    var hasContent = !string.IsNullOrWhiteSpace(stripped);
                    var preview = hasContent ? stripped : $"[Шаг {step}/{maxIterations}] Модель размышляет...";
                    RunOnUiThread(() =>
                    {
                        assistantMsg.RawText = preview;
                        assistantMsg.Segments = [new CopilotSegment { Text = preview }];
                        FloatingAgentStepStatus = hasContent
                            ? $"Шаг {step}/{maxIterations} • {stationLabel} (ответ ИИ...)"
                            : $"Шаг {step}/{maxIterations} • {stationLabel} (размышляет...)";
                        if (hasContent)
                        {
                            LatestAgentOutputText = stripped;
                        }
                    });
                },
                ct,
                activeContext: station,
                modelOverride: modelOverride);

            var reply = LocalAiService.StripThinkBlocks(rawReply);
            var toolReq = TryParseAgentToolRequest(reply);
            var segments = ParseMessageSegments(reply, station);

            if (toolReq is not null && !string.IsNullOrWhiteSpace(toolReq.Code) && !segments.Any(s => s.IsCode))
            {
                var (lang, targetNode) = toolReq.Tool.Trim().ToLowerInvariant() switch
                {
                    "exec_blender" => ("python", NodeType.Blender),
                    "exec_max" => ("pymxs", NodeType.Max3ds),
                    "exec_ue5" => ("ue5", NodeType.Unreal),
                    _ => ("daz", NodeType.DAZ)
                };
                segments.Add(new CopilotSegment
                {
                    CodeBlock = new CopilotCodeBlock
                    {
                        Language = lang,
                        TargetTool = targetNode,
                        Code = toolReq.Code
                    }
                });
            }

            assistantMsg.RawText = reply;
            assistantMsg.Segments = segments;
            conversation.Add(assistantMsg);
            LastCopilotError = string.Empty;
            if (!string.IsNullOrWhiteSpace(reply))
            {
                LatestAgentOutputText = reply;
            }

            if (toolReq is not null)
            {
                var loopCheck = EvaluateConsecutiveToolCall(toolReq.Tool, toolReq.RawJson, lastToolSignature, consecutiveToolCount);
                lastToolSignature = loopCheck.Signature;
                consecutiveToolCount = loopCheck.RepeatCount;

                if (loopCheck.IsDuplicateLoop)
                {
                    if (loopCheck.ShouldBreakLoop)
                    {
                        FloatingAgentStepStatus = $"Остановлено • {stationLabel} ({step}/{maxIterations})";
                        AddSystemNote($"[Агент {stationLabel} {step}/{maxIterations}] Цикл остановлен: повторный вызов '{toolReq.Tool}' с теми же параметрами.", station);
                        return;
                    }

                    AddSystemNote($"[Агент {stationLabel} {step}/{maxIterations}] Предотвращён повтор вызова '{toolReq.Tool}'.", station);
                    var loopHint = $"[СТОП-ПЕТЛЯ Шаг {step}/{maxIterations}] Инструмент '{toolReq.Tool}' с теми же параметрами вызван повторно подряд и пропущен. Используй уже полученный результат: вызови другой инструмент/параметры или сформируй финальный ответ пользователю.";
                    conversation.Add(new CopilotChatMessage
                    {
                        Role = "user",
                        Context = station,
                        RawText = loopHint,
                        Segments = [new CopilotSegment { Text = loopHint }]
                    });
                    continue;
                }

                _pendingAgentQaCapture = null;
                var msgCountBeforeTool = Messages.Count;
                var (observation, shouldStopLoop) = await ExecuteAgentToolAsync(station, toolReq, step, maxIterations, settings, assistantMsg);
                if (Messages.Count == msgCountBeforeTool && !string.IsNullOrWhiteSpace(observation))
                {
                    LatestAgentOutputText = TruncateForContext(observation, 1800);
                }

                if (shouldStopLoop)
                {
                    _pendingAgentQaCapture = null;
                    break;
                }

                var qaCapture = _pendingAgentQaCapture;
                _pendingAgentQaCapture = null;
                conversation.Add(new CopilotChatMessage
                {
                    Role = "user",
                    Context = station,
                    RawText = observation,
                    ScreenshotBase64 = qaCapture?.Base64Png,
                    ScreenshotThumbnail = qaCapture?.Thumbnail,
                    CapturedWindowTitle = qaCapture?.WindowTitle,
                    Segments = [new CopilotSegment { Text = observation }]
                });
                continue;
            }

            lastToolSignature = null;
            consecutiveToolCount = 0;

            // Если модель в авто-цикле сразу выдала блок кода (DAZ / Blender / 3ds Max / UE5), выполняем его с Undo
            var expectedToolNode = station switch
            {
                CopilotContext.DAZ => NodeType.DAZ,
                CopilotContext.Blender => NodeType.Blender,
                CopilotContext.Max3ds => NodeType.Max3ds,
                CopilotContext.Unreal => NodeType.Unreal,
                _ => (NodeType?)null
            };

            var autoBlock = expectedToolNode is null
                ? null
                : segments.Select(s => s.CodeBlock).FirstOrDefault(b => b is not null && b.TargetTool == expectedToolNode.Value);

            if (autoBlock is null)
            {
                break;
            }

            FloatingAgentStepStatus = $"Шаг {step}/{maxIterations} • {stationLabel} → выполнение кода";
            await ExecuteCodeBlockAsync(autoBlock);
            if (!string.IsNullOrWhiteSpace(autoBlock.ExecutionOutput))
            {
                LatestAgentOutputText = autoBlock.ExecutionOutput;
            }
            if (autoBlock.ExecutionSucceeded)
            {
                break;
            }

            var fixPrompt = $"[Агент {stationLabel} Шаг {step}/{maxIterations}] Скрипт завершился с ошибкой:\n{autoBlock.ExecutionOutput}\nИсправь код и попробуй снова.";
            conversation.Add(new CopilotChatMessage
            {
                Role = "user",
                Context = station,
                RawText = fixPrompt,
                Segments = [new CopilotSegment { Text = fixPrompt }]
            });
        }

        FloatingAgentStepStatus = lastCompletedStep > 0
            ? $"Готово • {GetShortStationName(SelectedContext)} (шаг {lastCompletedStep}/{maxIterations})"
            : $"Готово • {GetShortStationName(SelectedContext)}";
    }

    private static string GetDefaultCopilotHistoryPath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, "Universal3DHub", "copilot_history.json");
    }

    private void LoadCopilotHistorySafe()
    {
        try
        {
            var path = GetDefaultCopilotHistoryPath();
            if (!File.Exists(path)) return;
            var json = File.ReadAllText(path);
            var saved = JsonSerializer.Deserialize<List<PersistedCopilotMessage>>(json);
            if (saved is null || saved.Count == 0) return;

            foreach (var item in saved.TakeLast(30))
            {
                var segments = item.Role.Equals("user", StringComparison.OrdinalIgnoreCase)
                    ? [new CopilotSegment { Text = item.RawText }]
                    : ParseMessageSegments(item.RawText, item.Context);

                Messages.Add(new CopilotChatMessage
                {
                    Role = item.Role,
                    RawText = item.RawText,
                    Context = item.Context,
                    Timestamp = item.Timestamp,
                    Segments = segments
                });
            }
        }
        catch
        {
            // Игнорируем поврежденный кэш истории
        }
    }

    private void SaveCopilotHistorySafe()
    {
        try
        {
            var snapshot = Messages
                .TakeLast(40)
                .Select(m => new PersistedCopilotMessage(m.Role, m.RawText, m.Context, m.Timestamp))
                .ToList();
            var json = JsonSerializer.Serialize(snapshot, IndentedJsonOptions);

            var defaultPath = GetDefaultCopilotHistoryPath();
            var dir = Path.GetDirectoryName(defaultPath);
            if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(defaultPath, json);

            var manifestPath = _getActiveManifestPath();
            var jobDir = string.IsNullOrWhiteSpace(manifestPath) ? null : Path.GetDirectoryName(manifestPath);
            if (!string.IsNullOrWhiteSpace(jobDir) && Directory.Exists(jobDir))
            {
                File.WriteAllText(Path.Combine(jobDir, "copilot_history.json"), json);
            }
        }
        catch
        {
            // Не прерываем чат из-за ошибки записи кэша
        }
    }

    private async Task<(string Observation, bool StopLoop)> ExecuteAgentToolAsync(
        CopilotContext station,
        AgentToolRequest req,
        int step,
        int maxSteps,
        AppSettings settings,
        CopilotChatMessage assistantMsg)
    {
        var toolLower = req.Tool.Trim().ToLowerInvariant();
        var stationLabel = GetShortStationName(station);
        FloatingAgentStepStatus = $"Шаг {step}/{maxSteps} • {stationLabel} → {toolLower}";

        if (toolLower == "inspect_scene")
        {
            _appendMainLog($"[Агент {stationLabel} {step}/{maxSteps}] Инспекция сцены / проекта...");
            var res = await InspectStationInternalAsync(station, settings, CancellationToken.None);
            if (res.Ok)
            {
                _latestSceneSnapshotJson = res.DataJson;
                if (!string.IsNullOrWhiteSpace(res.DataJson))
                {
                    UpdateCreativeContextFromObservation(station, res.DataJson);
                }
                AddSystemNote($"[Агент {stationLabel} {step}/{maxSteps}] {res.Output}", station);
                return ($"[РЕЗУЛЬТАТ inspect_scene]:\n{TruncateForContext(res.DataJson ?? res.Output, 6500)}", false);
            }

            AddSystemNote($"[Агент {stationLabel} {step}/{maxSteps}] Ошибка инспекции: {res.Error}", station);
            return ($"[ОШИБКА inspect_scene]: {res.Error}", false);
        }

        if (toolLower == "request_hub_handoff")
        {
            using var doc = JsonDocument.Parse(req.RawJson);
            var toRaw = doc.RootElement.TryGetProperty("to", out var toProp) ? toProp.GetString() ?? string.Empty : string.Empty;
            var reason = doc.RootElement.TryGetProperty("reason", out var rProp) ? rProp.GetString() ?? "Запрос агента" : "Запрос агента";
            if (!TryParseTargetContext(toRaw, out var targetContext))
            {
                return ($"[ОШИБКА request_hub_handoff]: Неизвестная целевая станция '{toRaw}'. Доступны: DAZ, Blender, Max3ds, ModKit, Unreal, Unity.", false);
            }

            var report = await ExecuteHubTransitionInternalAsync(station, targetContext, reason, CancellationToken.None);
            AddSystemNote(report, targetContext);
            return (report, true);
        }

        if (toolLower is "capture_qa_views" or "render_qa_check")
        {
            var effectiveStation = station;
            string? target = null;
            string? focus = null;
            string? outputDirOverride = null;
            var prefix = "qa";
            var fallbackToBlender = true;
            IReadOnlyList<string>? views = null;
            try
            {
                using var doc = JsonDocument.Parse(req.RawJson);
                var root = doc.RootElement;
                if (root.TryGetProperty("station", out var sProp) && sProp.ValueKind == JsonValueKind.String)
                {
                    var sRaw = sProp.GetString();
                    if (!string.IsNullOrWhiteSpace(sRaw) && TryParseTargetContext(sRaw, out var parsedStation))
                    {
                        effectiveStation = parsedStation;
                    }
                }
                if (root.TryGetProperty("target", out var tProp) && tProp.ValueKind == JsonValueKind.String) target = tProp.GetString();
                if (root.TryGetProperty("focus", out var fProp) && fProp.ValueKind == JsonValueKind.String) focus = fProp.GetString();
                if (root.TryGetProperty("outputDir", out var oProp) && oProp.ValueKind == JsonValueKind.String) outputDirOverride = oProp.GetString();
                if (root.TryGetProperty("prefix", out var pProp) && pProp.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(pProp.GetString()))
                {
                    prefix = pProp.GetString()!.Trim();
                }
                if (root.TryGetProperty("fallbackToBlender", out var fbProp) && fbProp.ValueKind is JsonValueKind.True or JsonValueKind.False)
                {
                    fallbackToBlender = fbProp.GetBoolean();
                }
                if (root.TryGetProperty("views", out var vProp) && vProp.ValueKind == JsonValueKind.Array)
                {
                    views = vProp.EnumerateArray()
                        .Select(e => e.GetString())
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Cast<string>()
                        .ToArray();
                }
            }
            catch
            {
                // Необязательные параметры QA-проверки
            }

            var targetNode = MapContextToNodeType(effectiveStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Укажите конкретную станцию (DAZ, Blender, Max3ds, ModKit, Unreal, Unity).", false);
            }

            var effectiveLabel = GetShortStationName(effectiveStation);
            var qaDir = string.IsNullOrWhiteSpace(outputDirOverride)
                ? ResolveQaViewsOutputDir(settings, _getActiveManifest())
                : outputDirOverride.Trim();
            Directory.CreateDirectory(qaDir);
            _appendMainLog($"[{effectiveLabel} Agent {step}/{maxSteps}] Авто-рендер QA ракурсов ({toolLower}) в {qaDir}...");

            var res = await _liveBridge.CaptureStationQaViewsAsync(
                targetNode.Value,
                settings,
                qaDir,
                target,
                views,
                prefix,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                fallbackToBlenderIfUnavailable: fallbackToBlender);

            if (!res.Ok)
            {
                LastCopilotError = $"[{effectiveLabel} Agent/{toolLower}] {res.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] Ошибка QA-рендера: {res.Error}", effectiveStation);
                return ($"[ОШИБКА {toolLower}]: {res.Error}", false);
            }

            var capturedViews = LiveBridgeService.ParseQaCaptureViews(res.DataJson);
            if (capturedViews.Count == 0)
            {
                capturedViews = LiveBridgeService.BuildExpectedQaViewPaths(qaDir, prefix: prefix, views: views)
                    .Where(v => File.Exists(v.Path))
                    .ToArray();
            }

            var hasVlm = !string.IsNullOrWhiteSpace(settings.VlmModelName);
            WindowCaptureResult? collage = null;
            if (hasVlm && capturedViews.Count > 0)
            {
                try
                {
                    var collagePath = Path.Combine(qaDir, "qa_collage.png");
                    collage = _windowCapture.ComposeQaCollageFromFiles(capturedViews, collagePath);
                }
                catch (Exception ex)
                {
                    _appendMainLog($"[{effectiveLabel} QA WARN] Не удалось склеить коллаж: {ex.Message}");
                }
            }

            _pendingAgentQaCapture = collage;
            var attachedText = collage is not null ? " + коллаж прикреплён для VLM" : string.Empty;
            AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] {res.Output}{attachedText}", effectiveStation);
            var prompt = BuildQaVlmObservationPrompt(effectiveStation, target, focus, capturedViews, collage is not null);
            return (prompt, false);
        }

        if (toolLower == "validate_scene_qa")
        {
            var effectiveStation = station;
            string? target = null;
            string? assetPath = null;
            var floorZ = 0.0;
            var fallbackToBlender = true;
            try
            {
                using var doc = JsonDocument.Parse(req.RawJson);
                var root = doc.RootElement;
                if (root.TryGetProperty("station", out var sProp) && sProp.ValueKind == JsonValueKind.String)
                {
                    var sRaw = sProp.GetString();
                    if (!string.IsNullOrWhiteSpace(sRaw) && TryParseTargetContext(sRaw, out var parsedStation))
                    {
                        effectiveStation = parsedStation;
                    }
                }
                if (root.TryGetProperty("target", out var tProp) && tProp.ValueKind == JsonValueKind.String) target = tProp.GetString();
                if (root.TryGetProperty("assetPath", out var aProp) && aProp.ValueKind == JsonValueKind.String) assetPath = aProp.GetString();
                if (root.TryGetProperty("floorZ", out var fProp) && fProp.TryGetDouble(out var parsedFloor)) floorZ = parsedFloor;
                if (root.TryGetProperty("fallbackToBlender", out var fbProp) && fbProp.ValueKind is JsonValueKind.True or JsonValueKind.False)
                {
                    fallbackToBlender = fbProp.GetBoolean();
                }
            }
            catch
            {
                // Необязательные параметры validate_scene_qa
            }

            var targetNode = MapContextToNodeType(effectiveStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА validate_scene_qa]: Укажите конкретную станцию (DAZ, Blender, Max3ds, ModKit, Unreal, Unity).", false);
            }

            var effectiveLabel = GetShortStationName(effectiveStation);
            _appendMainLog($"[{effectiveLabel} Agent {step}/{maxSteps}] Запуск геометрических QA-валидаторов...");
            var res = await _liveBridge.ValidateStationSceneQaAsync(
                targetNode.Value,
                settings,
                target,
                assetPath,
                floorZ,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                fallbackToBlenderIfUnavailable: fallbackToBlender);

            if (!res.Ok)
            {
                LastCopilotError = $"[{effectiveLabel} Agent/validate_scene_qa] {res.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] Ошибка QA-валидации: {res.Error}", effectiveStation);
                return ($"[ОШИБКА validate_scene_qa]: {res.Error}", false);
            }

            var report = LiveBridgeService.ParseSceneQaReport(res.DataJson);
            var formatted = report is not null
                ? LiveBridgeService.FormatSceneQaSummary(report)
                : (string.IsNullOrWhiteSpace(res.DataJson) ? res.Output : $"{res.Output}\nData:\n{TruncateForContext(res.DataJson, 3500)}");

            AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] {res.Output}", effectiveStation);
            return ($"[РЕЗУЛЬТАТ validate_scene_qa ({effectiveLabel})]:\n{TruncateForContext(formatted, 5500)}", false);
        }

        if (toolLower == "validate_unity_asset")
        {
            Dictionary<string, object?> rawDict;
            try
            {
                rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            }
            catch
            {
                rawDict = [];
            }

            var target = TryReadJsonString(rawDict, "target");
            var assetPath = TryReadJsonString(rawDict, "assetPath") ?? TryReadJsonString(rawDict, "path");
            var stationOverride = TryReadJsonString(rawDict, "station");
            var fallbackToBlender = TryReadJsonBool(rawDict, "fallbackToBlender") ?? true;

            if (station != CopilotContext.Unity
                && station != CopilotContext.General
                && string.IsNullOrWhiteSpace(stationOverride)
                && string.IsNullOrWhiteSpace(assetPath))
            {
                return ($"[ОШИБКА validate_unity_asset]: Инструмент предназначен для станции Unity (текущая станция: {station}; переключитесь на Unity или передайте assetPath / station=\"Unity\").", false);
            }

            _appendMainLog($"[Unity Agent {step}/{maxSteps}] Валидация Unity ассета ({assetPath ?? target ?? "выделение/сцена"})...");
            var res = await _liveBridge.ValidateStationSceneQaAsync(
                NodeType.Unity,
                settings,
                target,
                assetPath,
                floorZ: 0.0,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                fallbackToBlenderIfUnavailable: fallbackToBlender);

            if (res.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.Unity, "validate_unity_asset", res.Output);
                AddSystemNote($"[Unity Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Unity);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ validate_unity_asset OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[Unity Agent/validate_unity_asset] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Unity Agent {step}/{maxSteps}] Ошибка валидации Unity: {res.Error}", CopilotContext.Unity);
            return ($"[ОШИБКА validate_unity_asset]: {res.Error}", false);
        }

        if (toolLower is "export_station_fbx" or "export_fbx")
        {
            Dictionary<string, object?> rawDict;
            try
            {
                rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            }
            catch
            {
                rawDict = [];
            }

            var effectiveStation = station;
            var stationOverride = TryReadJsonString(rawDict, "station");
            if (!string.IsNullOrWhiteSpace(stationOverride) && TryParseTargetContext(stationOverride, out var parsedStation))
            {
                effectiveStation = parsedStation;
            }

            var targetNode = MapContextToNodeType(effectiveStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Выберите конкретную станцию (DAZ, Blender, Max3ds, ModKit, Unreal, Unity) или передайте параметр station.", false);
            }

            var exportPath = TryReadJsonString(rawDict, "path")
                ?? TryReadJsonString(rawDict, "exportPath")
                ?? TryReadJsonString(rawDict, "outputPath")
                ?? _getActiveManifest()?.FbxFilePath;

            if (string.IsNullOrWhiteSpace(exportPath))
            {
                return ($"[ОШИБКА {toolLower}]: Для экспорта FBX требуется непустой параметр path (или активный Manifest с FbxFilePath).", false);
            }

            var target = TryReadJsonString(rawDict, "target") ?? TryReadJsonString(rawDict, "assetPath");
            var selectedOnly = TryReadJsonBool(rawDict, "selectedOnly") ?? false;
            var bakeAnim = TryReadJsonBool(rawDict, "bakeAnim") ?? true;
            var fallbackToBlender = TryReadJsonBool(rawDict, "fallbackToBlender") ?? true;

            var effectiveLabel = GetShortStationName(effectiveStation);
            _appendMainLog($"[{effectiveLabel} Agent {step}/{maxSteps}] Сквозной экспорт FBX в {exportPath}...");

            var res = await _liveBridge.ExportStationFbxAsync(
                targetNode.Value,
                settings,
                exportPath,
                target,
                selectedOnly,
                bakeAnim,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                fallbackToBlenderIfUnavailable: fallbackToBlender);

            if (res.Ok)
            {
                RecordCreativeToolSuccess(effectiveStation, "export_station_fbx", res.Output);
                AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] {res.Output}", effectiveStation);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ export_station_fbx ({effectiveLabel}) OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[{effectiveLabel} Agent/export_station_fbx] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] Ошибка экспорта FBX: {res.Error}", effectiveStation);
            return ($"[ОШИБКА export_station_fbx]: {res.Error}", false);
        }

        if (PipelineRecipeService.IsRecipeToolName(toolLower))
        {
            var plan = PipelineRecipeService.CompileFromJson(req.RawJson, station);
            if (!plan.IsValid)
            {
                var errMsg = string.Join("; ", plan.Errors);
                AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка валидации рецепта: {errMsg}", station);
                return ($"[ОШИБКА run_recipe]: {errMsg}", false);
            }

            var recipeId = plan.RecipeType.HasValue ? PipelineRecipeService.ToRecipeId(plan.RecipeType.Value) : "recipe";
            var recipeStationContext = plan.TargetStation == NodeType.DAZ ? CopilotContext.DAZ : CopilotContext.Blender;
            var recipeStationLabel = GetShortStationName(recipeStationContext);
            var stepLogs = new List<string>();
            if (plan.Warnings.Count > 0)
            {
                stepLogs.Add("Предупреждения: " + string.Join(" ", plan.Warnings));
            }

            var blenderHeadlessCtx = plan.TargetStation == NodeType.Blender
                ? BuildBlenderHeadlessContext(settings)
                : null;
            var activeJobDir = !string.IsNullOrWhiteSpace(blenderHeadlessCtx?.SceneBlendPath)
                ? Path.GetDirectoryName(blenderHeadlessCtx.SceneBlendPath)
                : null;

            _appendMainLog($"[{recipeStationLabel} Agent {step}/{maxSteps}] Запуск JSON-рецепта '{recipeId}' ({plan.Steps.Count} шаг.)...");
            for (var i = 0; i < plan.Steps.Count; i++)
            {
                var recipeStep = plan.Steps[i];
                var stepPayload = recipeStep.Payload;
                if (recipeStep.TargetStation == NodeType.Blender
                    && recipeStep.Action is "material_texture_swap" or "assign_pbr_material"
                    && !string.IsNullOrWhiteSpace(activeJobDir)
                    && !stepPayload.ContainsKey("jobDir")
                    && !stepPayload.ContainsKey("taskDir")
                    && !stepPayload.ContainsKey("materialsSpecPath"))
                {
                    stepPayload = new Dictionary<string, object?>(stepPayload, StringComparer.OrdinalIgnoreCase)
                    {
                        ["jobDir"] = activeJobDir
                    };
                }
                else if (recipeStep.TargetStation == NodeType.Blender
                    && recipeStep.Action == "convert_genesis"
                    && !string.IsNullOrWhiteSpace(settings.BoneMappingFilePath)
                    && !stepPayload.ContainsKey("boneMappingPath"))
                {
                    stepPayload = new Dictionary<string, object?>(stepPayload, StringComparer.OrdinalIgnoreCase)
                    {
                        ["boneMappingPath"] = settings.BoneMappingFilePath.Trim()
                    };
                }

                var stepRes = recipeStep.TargetStation == NodeType.Blender
                    ? await _liveBridge.ExecuteBlenderStructuredActionAsync(
                        stepPayload,
                        settings,
                        CancellationToken.None,
                        headlessContext: blenderHeadlessCtx)
                    : await _liveBridge.ExecuteDazStructuredActionAsync(stepPayload, settings, CancellationToken.None);

                if (!stepRes.Ok)
                {
                    LastCopilotError = $"[{recipeStationLabel} Agent/run_recipe:{recipeId}/{recipeStep.Action}] {stepRes.Error}";
                    _reportCliError(LastCopilotError);
                    AddSystemNote($"[{recipeStationLabel} Agent {step}/{maxSteps}] Ошибка рецепта {recipeId} на шаге {i + 1}/{plan.Steps.Count} ({recipeStep.Action}): {stepRes.Error}", recipeStationContext);
                    var partialLog = stepLogs.Count > 0 ? $"\nВыполненные шаги:\n{string.Join('\n', stepLogs)}" : string.Empty;
                    return ($"[ОШИБКА run_recipe ({recipeId}) на шаге {i + 1}/{plan.Steps.Count} ({recipeStep.Action})]: {stepRes.Error}{partialLog}", false);
                }

                RecordCreativeToolSuccess(recipeStationContext, $"{recipeId}:{recipeStep.Action}", stepRes.Output);
                stepLogs.Add($"Шаг {i + 1}/{plan.Steps.Count} ({recipeStep.Action}): {stepRes.Output}");
            }

            SceneQaReport? qaReport = null;
            if (plan.ValidateQa)
            {
                var qaRes = plan.TargetStation == NodeType.Blender
                    ? await _liveBridge.ValidateBlenderSceneQaAsync(
                        settings,
                        plan.Target,
                        plan.FloorZ,
                        CancellationToken.None,
                        headlessContext: BuildBlenderHeadlessContext(settings))
                    : await _liveBridge.ValidateDazSceneQaAsync(settings, plan.Target, plan.FloorZ, CancellationToken.None);

                if (!qaRes.Ok)
                {
                    stepLogs.Add($"QA-валидация: ошибка — {qaRes.Error}");
                }
                else
                {
                    qaReport = LiveBridgeService.ParseSceneQaReport(qaRes.DataJson);
                    stepLogs.Add(qaReport is not null
                        ? LiveBridgeService.FormatSceneQaSummary(qaReport)
                        : $"QA-валидация: {qaRes.Output}");
                }
            }

            var shouldRenderQa = plan.RenderQa || (plan.RenderQaOnFail && qaReport is { Passed: false });
            if (shouldRenderQa)
            {
                var qaDir = ResolveQaViewsOutputDir(settings, _getActiveManifest());
                Directory.CreateDirectory(qaDir);
                var renderRes = plan.TargetStation == NodeType.Blender
                    ? await _liveBridge.CaptureBlenderQaViewsAsync(
                        settings,
                        qaDir,
                        plan.Target,
                        ct: CancellationToken.None,
                        headlessContext: BuildBlenderHeadlessContext(settings))
                    : await _liveBridge.CaptureDazQaViewsAsync(settings, qaDir, plan.Target, ct: CancellationToken.None);

                if (renderRes.Ok)
                {
                    var capturedViews = LiveBridgeService.ParseQaCaptureViews(renderRes.DataJson);
                    if (capturedViews.Count == 0)
                    {
                        capturedViews = LiveBridgeService.BuildExpectedQaViewPaths(qaDir)
                            .Where(v => File.Exists(v.Path))
                            .ToArray();
                    }

                    WindowCaptureResult? collage = null;
                    if (!string.IsNullOrWhiteSpace(settings.VlmModelName) && capturedViews.Count > 0)
                    {
                        try
                        {
                            var collagePath = Path.Combine(qaDir, "qa_collage.png");
                            collage = _windowCapture.ComposeQaCollageFromFiles(capturedViews, collagePath);
                        }
                        catch (Exception ex)
                        {
                            _appendMainLog($"[{recipeStationLabel} QA WARN] Не удалось склеить коллаж: {ex.Message}");
                        }
                    }

                    _pendingAgentQaCapture = collage;
                    stepLogs.Add(BuildQaVlmObservationPrompt(
                        recipeStationContext,
                        plan.Target,
                        plan.QaFocus ?? $"проверка рецепта {recipeId}",
                        capturedViews,
                        collage is not null));
                }
                else
                {
                    stepLogs.Add($"[render_qa_check WARN]: {renderRes.Error}");
                }
            }

            YieldFocusIfEnabled();
            AddSystemNote($"[{recipeStationLabel} Agent {step}/{maxSteps}] Рецепт '{recipeId}' выполнен ({plan.Steps.Count} шаг.).", recipeStationContext);
            return ($"[РЕЗУЛЬТАТ run_recipe '{recipeId}' ({recipeStationLabel}) OK]:\n{TruncateForContext(string.Join('\n', stepLogs), 6500)}", false);
        }

        // --- DAZ & Blender Morph/ShapeKey Inspection Tools ---
        if (toolLower is "search_morphs" or "get_active_morphs")
        {
            var target = string.Empty;
            string? category = null;
            var activeOnly = toolLower == "get_active_morphs";
            var limit = activeOnly ? 80 : 40;
            try
            {
                using var doc = JsonDocument.Parse(req.RawJson);
                var root = doc.RootElement;
                if (root.TryGetProperty("target", out var tProp))
                {
                    target = tProp.GetString() ?? string.Empty;
                }
                if (root.TryGetProperty("category", out var cProp))
                {
                    category = cProp.GetString();
                }
                if (root.TryGetProperty("activeOnly", out var aProp) && aProp.ValueKind is JsonValueKind.True or JsonValueKind.False)
                {
                    activeOnly = aProp.GetBoolean();
                }
                if (root.TryGetProperty("limit", out var lProp) && lProp.TryGetInt32(out var parsedLim) && parsedLim > 0)
                {
                    limit = parsedLim;
                }
            }
            catch
            {
                // Необязательные параметры search_morphs / get_active_morphs
            }

            if (station == CopilotContext.Blender)
            {
                var blenderAction = activeOnly ? "get_active_shape_keys" : "search_shape_keys";
                _appendMainLog($"[Blender Agent {step}/{maxSteps}] Поиск Shape Keys ({blenderAction})...");
                var bPayload = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
                {
                    ["action"] = blenderAction,
                    ["query"] = req.Query,
                    ["target"] = target,
                    ["category"] = category ?? string.Empty,
                    ["activeOnly"] = activeOnly,
                    ["limit"] = limit
                };
                var bRes = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                    bPayload,
                    settings,
                    CancellationToken.None,
                    headlessContext: BuildBlenderHeadlessContext(settings));
                if (bRes.Ok)
                {
                    AddSystemNote($"[Blender Agent {step}/{maxSteps}] {bRes.Output}", CopilotContext.Blender);
                    return ($"[РЕЗУЛЬТАТ {toolLower} (Blender)]:\n{TruncateForContext(bRes.DataJson ?? bRes.Output, 6500)}", false);
                }

                AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка {toolLower}: {bRes.Error}", CopilotContext.Blender);
                return ($"[ОШИБКА {toolLower}]: {bRes.Error}", false);
            }

            _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Быстрый поиск морфов в памяти сцены: '{req.Query}'...");
            var res = toolLower == "get_active_morphs"
                ? await _liveBridge.GetDazActiveMorphsAsync(target, settings, CancellationToken.None, limit, category, req.Query)
                : await _liveBridge.SearchDazMorphsAsync(req.Query, target, settings, CancellationToken.None, limit, category, activeOnly);
            if (res.Ok)
            {
                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] {toolLower} '{req.Query}': {res.Output}", CopilotContext.DAZ);
                return ($"[РЕЗУЛЬТАТ {toolLower}('{req.Query}')]:\n{TruncateForContext(res.DataJson ?? res.Output, 6500)}", false);
            }

            AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка {toolLower} '{req.Query}': {res.Error}", CopilotContext.DAZ);
            return ($"[ОШИБКА {toolLower}]: {res.Error}", false);
        }

        if (toolLower == "search_library")
        {
            string? category = null;
            string? generation = null;
            string? gender = null;
            var limit = 25;
            var forceRefresh = false;

            try
            {
                using var doc = JsonDocument.Parse(req.RawJson);
                var root = doc.RootElement;
                if (root.TryGetProperty("category", out var cProp)) category = cProp.GetString();
                if (root.TryGetProperty("generation", out var gProp)) generation = gProp.GetString();
                if (root.TryGetProperty("gender", out var genProp)) gender = genProp.GetString();
                if (root.TryGetProperty("limit", out var lProp) && lProp.TryGetInt32(out var parsedLimit) && parsedLimit > 0)
                {
                    limit = parsedLimit;
                }
                if (root.TryGetProperty("refresh", out var rProp) && rProp.ValueKind is JsonValueKind.True or JsonValueKind.False)
                {
                    forceRefresh = rProp.GetBoolean();
                }
            }
            catch
            {
                // Необязательные параметры фильтрации
            }

            _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Поиск в библиотеке DAZ: '{req.Query}'...");
            var res = await _liveBridge.SearchDazLibraryAsync(
                req.Query,
                settings,
                CancellationToken.None,
                limit,
                category,
                generation,
                gender,
                forceRefresh);
            if (res.Ok)
            {
                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Поиск '{req.Query}': {res.Output}", CopilotContext.DAZ);
                return ($"[РЕЗУЛЬТАТ search_library('{req.Query}')]:\n{TruncateForContext(res.DataJson ?? res.Output, 5500)}", false);
            }

            AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка поиска '{req.Query}': {res.Error}", CopilotContext.DAZ);
            return ($"[ОШИБКА search_library]: {res.Error}", false);
        }

        if (toolLower is "set_morphs" or "load_and_fit" or "pose_and_keyframe" or "import_3d_file")
        {
            _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Вызов инструмента {toolLower} (с Undo)...");
            var payload = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            payload.Remove("tool");
            payload["action"] = toolLower;

            var res = await _liveBridge.ExecuteDazStructuredActionAsync(payload, settings, CancellationToken.None);
            if (res.Ok)
            {
                RecordCreativeToolSuccess(station, toolLower, res.Output);
                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] {toolLower}: {res.Output}", CopilotContext.DAZ);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ {toolLower} OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[DAZ Agent/{toolLower}] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка {toolLower}: {res.Error}", CopilotContext.DAZ);
            return ($"[ОШИБКА {toolLower}]: {res.Error}\nЛог: {res.Output}", false);
        }

        if (toolLower is "solve_bio_transition" or "solve_bio")
        {
            return await ExecuteSolveBioTransitionToolAsync(req.RawJson, station, settings, step, maxSteps);
        }

        if (toolLower is "pose_to_pose_animate" or "animate_pose_to_pose" or "pose_to_pose_animation")
        {
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var requestedStation = rawDict.GetValueOrDefault("station")?.ToString()?.Trim();
            var targetIsDaz = string.Equals(requestedStation, "daz", StringComparison.OrdinalIgnoreCase)
                || string.Equals(requestedStation, "dazstudio", StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrWhiteSpace(requestedStation) && station == CopilotContext.DAZ);
            var targetIsBlender = string.Equals(requestedStation, "blender", StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrWhiteSpace(requestedStation) && station == CopilotContext.Blender);

            if (!targetIsDaz && !targetIsBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Анимация pose_to_pose_animate поддерживается в Blender и DAZ Studio (текущая станция: {station}). Укажите `station: \"blender\"` / `\"daz\"` или передайте эстафету через `request_hub_handoff`.", false);
            }

            if (targetIsDaz)
            {
                var dazPayload = LiveBridgeService.BuildDazPoseAnimatePayload(rawDict);
                _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Анимация pose_to_pose_animate (30 FPS + Undo)...");
                var res = await _liveBridge.ExecuteDazStructuredActionAsync(dazPayload, settings, CancellationToken.None);
                if (res.Ok)
                {
                    RecordCreativeToolSuccess(CopilotContext.DAZ, "pose_to_pose_animate", res.Output);
                    AddSystemNote($"[DAZ Agent {step}/{maxSteps}] {res.Output}", CopilotContext.DAZ);
                    YieldFocusIfEnabled();
                    var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                    return ($"[РЕЗУЛЬТАТ pose_to_pose_animate OK]: {res.Output}{dataNote}", false);
                }

                LastCopilotError = $"[DAZ Agent/pose_to_pose_animate] {res.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка pose_to_pose_animate: {res.Error}", CopilotContext.DAZ);
                return ($"[ОШИБКА pose_to_pose_animate]: {res.Error}\nЛог: {res.Output}", false);
            }

            var blenderPayload = LiveBridgeService.BuildBlenderPoseAnimatePayload(rawDict);
            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Анимация pose_to_pose_animate (Slotted Actions / IK)...");
            var bRes = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                blenderPayload,
                settings,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings));
            if (bRes.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.Blender, "pose_to_pose_animate", bRes.Output);
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {bRes.Output}", CopilotContext.Blender);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(bRes.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(bRes.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ pose_to_pose_animate OK]: {bRes.Output}{dataNote}", false);
            }

            LastCopilotError = $"[Blender Agent/pose_to_pose_animate] {bRes.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка pose_to_pose_animate: {bRes.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА pose_to_pose_animate]: {bRes.Error}", false);
        }

        if (toolLower is "inspect_scene_spatial" or "spatial_inspect" or "inspect_spatial")
        {
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var requestedStation = rawDict.GetValueOrDefault("station")?.ToString()?.Trim();
            var targetIsDaz = string.Equals(requestedStation, "daz", StringComparison.OrdinalIgnoreCase)
                || string.Equals(requestedStation, "dazstudio", StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrWhiteSpace(requestedStation) && station == CopilotContext.DAZ);
            var targetIsBlender = string.Equals(requestedStation, "blender", StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrWhiteSpace(requestedStation) && station == CopilotContext.Blender);

            if (!targetIsDaz && !targetIsBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Пространственный анализ `inspect_scene_spatial` поддерживается в Blender и DAZ Studio (текущая станция: {station}).", false);
            }

            if (targetIsDaz)
            {
                _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Пространственный анализ сцены (world_bbox)...");
                var res = await _liveBridge.InspectDazSceneSpatialAsync(settings, rawDict, CancellationToken.None);
                if (res.Ok)
                {
                    AddSystemNote($"[DAZ Agent {step}/{maxSteps}] {res.Output}", CopilotContext.DAZ);
                    return ($"[РЕЗУЛЬТАТ inspect_scene_spatial (DAZ)]:\n{TruncateForContext(res.DataJson ?? res.Output, 5500)}", false);
                }

                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка inspect_scene_spatial: {res.Error}", CopilotContext.DAZ);
                return ($"[ОШИБКА inspect_scene_spatial]: {res.Error}", false);
            }

            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Пространственный анализ сцены (world_bbox)...");
            var bRes = await _liveBridge.InspectBlenderSceneSpatialAsync(
                settings,
                rawDict,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings));
            if (bRes.Ok)
            {
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {bRes.Output}", CopilotContext.Blender);
                return ($"[РЕЗУЛЬТАТ inspect_scene_spatial (Blender)]:\n{TruncateForContext(bRes.DataJson ?? bRes.Output, 5500)}", false);
            }

            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка inspect_scene_spatial: {bRes.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА inspect_scene_spatial]: {bRes.Error}", false);
        }

        if (toolLower is "fit_pose_to_surface" or "semantic_pose_in_scene" or "semantic_pose")
        {
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var requestedStation = rawDict.GetValueOrDefault("station")?.ToString()?.Trim();
            var targetIsDaz = string.Equals(requestedStation, "daz", StringComparison.OrdinalIgnoreCase)
                || string.Equals(requestedStation, "dazstudio", StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrWhiteSpace(requestedStation) && station == CopilotContext.DAZ);
            var targetIsBlender = string.Equals(requestedStation, "blender", StringComparison.OrdinalIgnoreCase)
                || (string.IsNullOrWhiteSpace(requestedStation) && station == CopilotContext.Blender);

            if (!targetIsDaz && !targetIsBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Смысловое позирование `fit_pose_to_surface` поддерживается в Blender и DAZ Studio (текущая станция: {station}).", false);
            }

            var targetStationCtx = targetIsDaz ? CopilotContext.DAZ : CopilotContext.Blender;
            var labelPrefix = targetIsDaz ? "DAZ Agent" : "Blender Agent";
            _appendMainLog($"[{labelPrefix} {step}/{maxSteps}] Смысловое позирование fit_pose_to_surface...");

            var res = targetIsDaz
                ? await _liveBridge.ExecuteDazFitPoseToSurfaceAsync(settings, rawDict, CancellationToken.None)
                : await _liveBridge.ExecuteBlenderFitPoseToSurfaceAsync(
                    settings,
                    rawDict,
                    CancellationToken.None,
                    headlessContext: BuildBlenderHeadlessContext(settings));

            if (res.Ok)
            {
                RecordCreativeToolSuccess(targetStationCtx, "fit_pose_to_surface", res.Output);
                AddSystemNote($"[{labelPrefix} {step}/{maxSteps}] {res.Output}", targetStationCtx);
                YieldFocusIfEnabled();

                var qaNote = string.Empty;
                if (!string.IsNullOrWhiteSpace(res.DataJson))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(res.DataJson);
                        if (doc.RootElement.TryGetProperty("qaReport", out var qaProp) && qaProp.ValueKind == JsonValueKind.Object)
                        {
                            var qaReport = LiveBridgeService.ParseSceneQaReport(qaProp.GetRawText());
                            if (qaReport is not null)
                            {
                                qaNote = $"\nQA:\n{LiveBridgeService.FormatSceneQaSummary(qaReport)}";
                            }
                        }
                    }
                    catch
                    {
                        // Необязательный разбор вложенного qaReport
                    }
                }

                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ fit_pose_to_surface OK]: {res.Output}{qaNote}{dataNote}", false);
            }

            LastCopilotError = $"[{labelPrefix}/fit_pose_to_surface] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{labelPrefix} {step}/{maxSteps}] Ошибка fit_pose_to_surface: {res.Error}", targetStationCtx);
            return ($"[ОШИБКА fit_pose_to_surface]: {res.Error}", false);
        }

        if (toolLower is "wardrobe_action" or "daz_wardrobe" or "list_attached_items" or "remove_or_hide_items" or "equip_and_fit")
        {
            if (station == CopilotContext.Blender)
            {
                return ($"[ОШИБКА {toolLower}]: Инструмент '{toolLower}' управляет слоями гардероба в DAZ Studio. Для кросс-поколенческой посадки в Blender используйте `fit_clothing_cross_gen` или передайте эстафету через `request_hub_handoff` -> `DAZ`.", false);
            }

            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var explicitSub = toolLower is "list_attached_items" or "remove_or_hide_items" or "equip_and_fit"
                ? toolLower
                : (rawDict.GetValueOrDefault("subAction")?.ToString()
                    ?? rawDict.GetValueOrDefault("operation")?.ToString()
                    ?? rawDict.GetValueOrDefault("mode")?.ToString()
                    ?? "list_attached_items");

            var payload = LiveBridgeService.BuildDazWardrobePayload(explicitSub, rawDict);
            var isReadOnly = string.Equals(explicitSub, "list_attached_items", StringComparison.OrdinalIgnoreCase)
                || string.Equals(explicitSub, "list", StringComparison.OrdinalIgnoreCase)
                || string.Equals(explicitSub, "inventory", StringComparison.OrdinalIgnoreCase);

            _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Гардероб ({explicitSub})...");
            var res = await _liveBridge.ExecuteDazStructuredActionAsync(payload, settings, CancellationToken.None);
            if (res.Ok)
            {
                if (!isReadOnly)
                {
                    RecordCreativeToolSuccess(CopilotContext.DAZ, $"wardrobe:{explicitSub}", res.Output);
                    YieldFocusIfEnabled();
                }

                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] wardrobe:{explicitSub}: {res.Output}", CopilotContext.DAZ);
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 4500)}";
                return ($"[РЕЗУЛЬТАТ wardrobe_action ({explicitSub}) OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[DAZ Agent/wardrobe:{explicitSub}] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка wardrobe:{explicitSub}: {res.Error}", CopilotContext.DAZ);
            return ($"[ОШИБКА wardrobe_action ({explicitSub})]: {res.Error}\nЛог: {res.Output}", false);
        }

        if (toolLower is "fit_clothing_layers" or "fit_layers" or "layered_fit_clothing" or "rigid_bone_attach" or "attach_rigid_to_bone" or "bone_attach_rigid")
        {
            if (station == CopilotContext.DAZ)
            {
                return ($"[ОШИБКА {toolLower}]: Послойная подгонка Shrinkwrap и жёсткое крепление украшений '{toolLower}' выполняются в Blender. В DAZ используйте `wardrobe_action` или передайте эстафету через `request_hub_handoff` -> `Blender`.", false);
            }

            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var isRigid = toolLower is "rigid_bone_attach" or "attach_rigid_to_bone" or "bone_attach_rigid";
            var payload = isRigid
                ? LiveBridgeService.BuildBlenderRigidBoneAttachPayload(rawDict)
                : LiveBridgeService.BuildBlenderFitLayersPayload(rawDict);
            var actName = payload.GetValueOrDefault("action")?.ToString() ?? toolLower;

            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Выполнение {actName}...");
            var res = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                payload,
                settings,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings));

            if (res.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.Blender, actName, res.Output);
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Blender);
                YieldFocusIfEnabled();

                var qaNote = string.Empty;
                if (!isRigid && !string.IsNullOrWhiteSpace(res.DataJson))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(res.DataJson);
                        if (doc.RootElement.TryGetProperty("qaReport", out var qaProp) && qaProp.ValueKind == JsonValueKind.Object)
                        {
                            var qaReport = LiveBridgeService.ParseSceneQaReport(qaProp.GetRawText());
                            if (qaReport is not null)
                            {
                                qaNote = $"\nQA:\n{LiveBridgeService.FormatSceneQaSummary(qaReport)}";
                            }
                        }
                    }
                    catch
                    {
                        // Необязательный разбор вложенного qaReport
                    }
                }

                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ {actName} OK]: {res.Output}{qaNote}{dataNote}", false);
            }

            LastCopilotError = $"[Blender Agent/{actName}] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка {actName}: {res.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА {actName}]: {res.Error}", false);
        }

        if (toolLower is "convert_genesis" or "genesis_convert" or "convert_daz_generation")
        {
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var requestedStation = rawDict.GetValueOrDefault("station")?.ToString()?.Trim();
            var explicitBlender = string.Equals(requestedStation, "blender", StringComparison.OrdinalIgnoreCase);

            if (station == CopilotContext.DAZ && !explicitBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Конвертация поколений DAZ Genesis <-> Genesis (T/A-Pose, Apply Pose as Rest Pose и ремаппинг костей) выполняется в Blender. Укажите `\"station\": \"blender\"` или передайте эстафету через `request_hub_handoff` -> `Blender`.", false);
            }

            if (station != CopilotContext.Blender && !explicitBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Инструмент `{toolLower}` выполняется в Blender (текущая станция: {station}). Укажите `\"station\": \"blender\"` или передайте эстафету в Blender.", false);
            }

            var payload = LiveBridgeService.BuildConvertGenesisPayload(rawDict, settings.BoneMappingFilePath);
            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Конвертация Genesis <-> Genesis (convert_genesis)...");
            var res = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                payload,
                settings,
                CancellationToken.None,
                timeoutMs: 120000,
                headlessContext: BuildBlenderHeadlessContext(settings));

            if (res.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.Blender, "convert_genesis", res.Output);
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Blender);
                YieldFocusIfEnabled();

                var qaNote = string.Empty;
                if (!string.IsNullOrWhiteSpace(res.DataJson))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(res.DataJson);
                        if (doc.RootElement.TryGetProperty("qaReport", out var qaProp) && qaProp.ValueKind == JsonValueKind.Object)
                        {
                            var qaReport = LiveBridgeService.ParseSceneQaReport(qaProp.GetRawText());
                            if (qaReport is not null)
                            {
                                qaNote = $"\nQA:\n{LiveBridgeService.FormatSceneQaSummary(qaReport)}";
                            }
                        }
                    }
                    catch
                    {
                        // Необязательный разбор вложенного qaReport
                    }
                }

                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ convert_genesis OK]: {res.Output}{qaNote}{dataNote}", false);
            }

            LastCopilotError = $"[Blender Agent/convert_genesis] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка convert_genesis: {res.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА convert_genesis]: {res.Error}", false);
        }

        if (toolLower is "assemble_hybrid_creature" or "assemble_hybrid")
        {
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var requestedStation = rawDict.GetValueOrDefault("station")?.ToString()?.Trim();
            var explicitBlender = string.Equals(requestedStation, "blender", StringComparison.OrdinalIgnoreCase);

            if (station == CopilotContext.DAZ && !explicitBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Сборка гибридных существ (обрезка, стыковка мешей и join арматур) выполняется в Blender. Укажите `\"station\": \"blender\"` или передайте эстафету через `request_hub_handoff` -> `Blender`.", false);
            }

            if (station != CopilotContext.Blender && !explicitBlender)
            {
                return ($"[ОШИБКА {toolLower}]: Инструмент `{toolLower}` выполняется в Blender (текущая станция: {station}). Укажите `\"station\": \"blender\"` или передайте эстафету в Blender.", false);
            }

            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Сборка гибридного существа ({toolLower})...");
            var res = await _liveBridge.ExecuteBlenderAssembleHybridCreatureAsync(
                settings,
                rawDict,
                CancellationToken.None,
                timeoutMs: 120000,
                headlessContext: BuildBlenderHeadlessContext(settings));

            if (res.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.Blender, "assemble_hybrid_creature", res.Output);
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Blender);
                YieldFocusIfEnabled();

                var qaNote = string.Empty;
                if (!string.IsNullOrWhiteSpace(res.DataJson))
                {
                    try
                    {
                        using var doc = JsonDocument.Parse(res.DataJson);
                        if (doc.RootElement.TryGetProperty("qaReport", out var qaProp) && qaProp.ValueKind == JsonValueKind.Object)
                        {
                            var qaReport = LiveBridgeService.ParseSceneQaReport(qaProp.GetRawText());
                            if (qaReport is not null)
                            {
                                qaNote = $"\nQA:\n{LiveBridgeService.FormatSceneQaSummary(qaReport)}";
                            }
                        }
                    }
                    catch
                    {
                        // Необязательный разбор вложенного qaReport
                    }
                }

                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ assemble_hybrid_creature OK]: {res.Output}{qaNote}{dataNote}", false);
            }

            LastCopilotError = $"[Blender Agent/assemble_hybrid_creature] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка assemble_hybrid_creature: {res.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА assemble_hybrid_creature]: {res.Error}", false);
        }

        if (toolLower is "set_surface_material" or "daz_material_swap" or "list_surfaces"
            || (station == CopilotContext.DAZ && toolLower is "material_texture_swap" or "swap_material" or "set_material_pbr"))
        {
            if (station == CopilotContext.Blender)
            {
                return ($"[ОШИБКА {toolLower}]: Инструмент '{toolLower}' управляет Iray/PBR-поверхностями в DAZ Studio. Для Blender используйте `material_texture_swap` или передайте эстафету через `request_hub_handoff` -> `DAZ`.", false);
            }

            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            if (toolLower == "list_surfaces" && !rawDict.ContainsKey("subAction"))
            {
                rawDict["subAction"] = "list_surfaces";
            }

            var payload = LiveBridgeService.BuildDazMaterialSwapPayload(rawDict);
            var isReadOnly = string.Equals(payload.GetValueOrDefault("subAction")?.ToString(), "list_surfaces", StringComparison.OrdinalIgnoreCase);

            _appendMainLog($"[DAZ Agent {step}/{maxSteps}] Выполнение set_surface_material...");
            var res = await _liveBridge.ExecuteDazStructuredActionAsync(payload, settings, CancellationToken.None);
            if (res.Ok)
            {
                if (!isReadOnly)
                {
                    RecordCreativeToolSuccess(CopilotContext.DAZ, "set_surface_material", res.Output);
                    YieldFocusIfEnabled();
                }

                AddSystemNote($"[DAZ Agent {step}/{maxSteps}] {res.Output}", CopilotContext.DAZ);
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ set_surface_material OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[DAZ Agent/set_surface_material] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[DAZ Agent {step}/{maxSteps}] Ошибка set_surface_material: {res.Error}", CopilotContext.DAZ);
            return ($"[ОШИБКА set_surface_material]: {res.Error}\nЛог: {res.Output}", false);
        }

        if (toolLower is "material_texture_swap" or "swap_material" or "set_material_pbr")
        {
            var rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            var headlessCtx = BuildBlenderHeadlessContext(settings);
            var jobDir = !string.IsNullOrWhiteSpace(headlessCtx.SceneBlendPath)
                ? Path.GetDirectoryName(headlessCtx.SceneBlendPath)
                : null;
            var payload = LiveBridgeService.BuildBlenderMaterialSwapPayload(rawDict, jobDir);

            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Выполнение material_texture_swap...");
            var res = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                payload,
                settings,
                CancellationToken.None,
                headlessContext: headlessCtx);

            if (res.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.Blender, "material_texture_swap", res.Output);
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Blender);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ material_texture_swap OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[Blender Agent/material_texture_swap] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка material_texture_swap: {res.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА material_texture_swap]: {res.Error}", false);
        }

        // --- Blender & 3ds Max Structured Actions ---
        if (toolLower == "blender_action")
        {
            var payload = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            payload.Remove("tool");
            var actName = payload.GetValueOrDefault("action")?.ToString() ?? "blender_action";
            _appendMainLog($"[Blender Agent {step}/{maxSteps}] Выполнение action={actName}...");
            var res = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                payload,
                settings,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings));
            if (res.Ok)
            {
                RecordCreativeToolSuccess(station, actName, res.Output);
                AddSystemNote($"[Blender Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Blender);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ blender_action OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[Blender Agent] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Blender Agent {step}/{maxSteps}] Ошибка: {res.Error}", CopilotContext.Blender);
            return ($"[ОШИБКА blender_action]: {res.Error}", false);
        }

        if (toolLower == "max_action")
        {
            var payload = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            payload.Remove("tool");
            var actName = payload.GetValueOrDefault("action")?.ToString() ?? "max_action";
            _appendMainLog($"[Max Agent {step}/{maxSteps}] Выполнение action={actName}...");
            var res = await _liveBridge.ExecuteMaxStructuredActionAsync(payload, settings, CancellationToken.None);
            if (res.Ok)
            {
                RecordCreativeToolSuccess(station, actName, res.Output);
                AddSystemNote($"[Max Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Max3ds);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ max_action OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[Max Agent] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Max Agent {step}/{maxSteps}] Ошибка: {res.Error}", CopilotContext.Max3ds);
            return ($"[ОШИБКА max_action]: {res.Error}", false);
        }

        // --- Unreal Engine 5 & Unity Structured Actions ---
        if (toolLower == "ue5_action")
        {
            var payload = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            payload.Remove("tool");
            var actName = payload.GetValueOrDefault("action")?.ToString() ?? "ue5_action";
            _appendMainLog($"[UE5 Agent {step}/{maxSteps}] Выполнение action={actName}...");
            var res = await _liveBridge.ExecuteUnrealStructuredActionAsync(payload, settings, CancellationToken.None);
            if (res.Ok)
            {
                RecordCreativeToolSuccess(station, actName, res.Output);
                AddSystemNote($"[UE5 Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Unreal);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ ue5_action OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[UE5 Agent] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[UE5 Agent {step}/{maxSteps}] Ошибка: {res.Error}", CopilotContext.Unreal);
            return ($"[ОШИБКА ue5_action]: {res.Error}", false);
        }

        if (toolLower == "unity_action")
        {
            var payload = JsonSerializer.Deserialize<Dictionary<string, object?>>(req.RawJson) ?? [];
            payload.Remove("tool");
            var actName = payload.GetValueOrDefault("action")?.ToString() ?? "unity_action";
            _appendMainLog($"[Unity Agent {step}/{maxSteps}] Выполнение action={actName}...");
            var res = await _liveBridge.ExecuteUnityStructuredActionAsync(payload, settings, CancellationToken.None);
            if (res.Ok)
            {
                RecordCreativeToolSuccess(station, actName, res.Output);
                AddSystemNote($"[Unity Agent {step}/{maxSteps}] {res.Output}", CopilotContext.Unity);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ unity_action OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[Unity Agent] {res.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[Unity Agent {step}/{maxSteps}] Ошибка: {res.Error}", CopilotContext.Unity);
            return ($"[ОШИБКА unity_action]: {res.Error}", false);
        }

        // --- Engine Texture & Generative PBR Tools ---
        if (toolLower is "generate_object_from_image" or "image_to_3d" or "i23d_generate")
        {
            return await ExecuteGenerateObjectFromImageToolAsync(req.RawJson, station, settings, step, maxSteps);
        }

        if (toolLower is "generate_pbr_texture" or "generate_texture" or "sd_generate_texture")
        {
            return await ExecuteGeneratePbrTextureToolAsync(req.RawJson, station, settings, step, maxSteps);
        }

        if (toolLower is "generate_or_edit_pbr_material" or "material_maker_generate" or "mm_generate_material")
        {
            return await ExecuteGenerateOrEditPbrMaterialToolAsync(req.RawJson, station, settings, step, maxSteps);
        }

        if (toolLower == "convert_textures_ue5")
        {
            _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Конвертация текстур в UE5 PBR...");
            var ctx = BuildEffectiveJobContext(settings);
            var summary = _texturePipeline.ProcessForTarget(ctx, TargetTextureProfile.Ue5Inzoi);
            var note = $"UE5 PBR готово: _D={summary.ConvertedDiffuseCount}, DirectX _N={summary.ConvertedNormalCount}, _ORM={summary.PackedOrmCount}, _M={summary.ConvertedMaskCount}.";
            RecordCreativeToolSuccess(station, toolLower, note);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] {note}", station);
            return ($"[РЕЗУЛЬТАТ convert_textures_ue5]: {note}", false);
        }

        if (toolLower == "convert_textures_unity")
        {
            var unityProfile = settings.TextureProfile == TargetTextureProfile.UnityHdrp
                ? TargetTextureProfile.UnityHdrp
                : TargetTextureProfile.UnityUrp;
            _appendMainLog($"[Unity Agent {step}/{maxSteps}] Конвертация текстур под {unityProfile}...");
            var ctx = BuildEffectiveJobContext(settings);
            var summary = _texturePipeline.ProcessForTarget(ctx, unityProfile);
            var note = $"Unity ({unityProfile}) готово: _Albedo={summary.ConvertedDiffuseCount}, OpenGL _Normal={summary.ConvertedNormalCount}, _MaskMap={summary.PackedOrmCount}.";
            RecordCreativeToolSuccess(station, toolLower, note);
            AddSystemNote($"[Unity Agent {step}/{maxSteps}] {note}", CopilotContext.Unity);
            return ($"[РЕЗУЛЬТАТ convert_textures_unity]: {note}", false);
        }

        if (toolLower == "prepare_modkit_package")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);

            _appendMainLog($"[ModKit Agent {step}/{maxSteps}] Сборка и QA-валидация пакета inZOI ModKit (prepare_modkit_package)...");
            var ctx = BuildEffectiveJobContext(settings);
            var options = new ModKitPrepareOptions(
                ConvertTextures: TryReadJsonBool(rawDict, "convertTextures")
                    ?? (settings.AutoConvertTexturesToUe5Pbr && ctx.Manifest.Direction != TransferDirection.ToDaz),
                RunBlenderHeadlessPass: TryReadJsonBool(rawDict, "runBlenderHeadlessPass") ?? true,
                RequireUcxCollisionForStaticProp: TryReadJsonBool(rawDict, "requireUcxCollisionForStaticProp")
                    ?? TryReadJsonBool(rawDict, "requireUcx")
                    ?? true,
                RequireUv1: TryReadJsonBool(rawDict, "requireUv1") ?? true,
                FailOnErrors: TryReadJsonBool(rawDict, "failOnErrors") ?? false,
                KnownHasUv1: TryReadJsonBool(rawDict, "knownHasUv1"),
                KnownWeightsNormalized: TryReadJsonBool(rawDict, "knownWeightsNormalized"),
                KnownMaxBoneInfluences: TryReadJsonInt(rawDict, "knownMaxBoneInfluences"),
                KnownHeightCm: TryReadJsonDouble(rawDict, "knownHeightCm") ?? TryReadJsonDouble(rawDict, "heightCm"),
                KnownUpperArmDownDeg: TryReadJsonDouble(rawDict, "knownUpperArmDownDeg") ?? TryReadJsonDouble(rawDict, "upperArmDownDeg"),
                KnownElbowForwardBendDeg: TryReadJsonDouble(rawDict, "knownElbowForwardBendDeg") ?? TryReadJsonDouble(rawDict, "elbowForwardBendDeg"),
                KnownThighOutwardSplayDeg: TryReadJsonDouble(rawDict, "knownThighOutwardSplayDeg") ?? TryReadJsonDouble(rawDict, "thighOutwardSplayDeg"),
                KnownHeelOffsetCm: TryReadJsonDouble(rawDict, "knownHeelOffsetCm") ?? TryReadJsonDouble(rawDict, "heelOffsetCm"),
                KnownMinZCm: TryReadJsonDouble(rawDict, "knownMinZCm") ?? TryReadJsonDouble(rawDict, "minZCm"),
                GenerateModDescriptor: TryReadJsonBool(rawDict, "generateModDescriptor") ?? true,
                ModVersion: TryReadJsonString(rawDict, "modVersion") ?? TryReadJsonString(rawDict, "version") ?? "1.0.0",
                RequireZoiHeightAndPoseCheck: TryReadJsonBool(rawDict, "requireZoiHeightAndPoseCheck") ?? false);

            var mkRes = await _modKitAdapter.PrepareModKitPackageAsync(
                ctx,
                options,
                liveBridgeService: _liveBridge,
                ct: CancellationToken.None);

            var descriptorLine = string.IsNullOrWhiteSpace(mkRes.ModDescriptorPath)
                ? string.Empty
                : $"\nDescriptor: {mkRes.ModDescriptorPath}";
            var reportNote = string.IsNullOrWhiteSpace(mkRes.ReportJson)
                ? string.Empty
                : $"\nQA-отчёт ({mkRes.ReportPath}):\n{TruncateForContext(mkRes.ReportJson, 3500)}";

            if (mkRes.Ok)
            {
                RecordCreativeToolSuccess(CopilotContext.ModKit, "prepare_modkit_package", mkRes.Summary);
                AddSystemNote($"[ModKit Agent {step}/{maxSteps}] {mkRes.Summary} (QA: {mkRes.ReportPath})", CopilotContext.ModKit);
                return ($"[РЕЗУЛЬТАТ prepare_modkit_package OK]: {mkRes.Summary}\nПакет: {mkRes.PackageDir}\nFBX: {mkRes.StagedFbxPath}{descriptorLine}{reportNote}", false);
            }

            LastCopilotError = $"[ModKit Agent/prepare_modkit_package] {mkRes.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[ModKit Agent {step}/{maxSteps}] Ошибка подготовки ModKit: {mkRes.Error}", CopilotContext.ModKit);
            return ($"[ОШИБКА prepare_modkit_package]: {mkRes.Error}{reportNote}", false);
        }

        if (toolLower is "unpack_modkit_package" or "unpack_modkit")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var packageDirOverride = TryReadJsonString(rawDict, "packageDir")
                ?? TryReadJsonString(rawDict, "sourcePackageDir")
                ?? TryReadJsonString(rawDict, "path");
            var convertToOpenGl = TryReadJsonBool(rawDict, "convertTexturesToOpenGl")
                ?? TryReadJsonBool(rawDict, "convertTextures")
                ?? true;
            var runBlenderPass = TryReadJsonBool(rawDict, "runBlenderHeadlessPass") ?? false;

            _appendMainLog($"[ModKit Agent {step}/{maxSteps}] Обратный разбор пакета inZOI ModKit ({toolLower})...");
            var ctx = BuildEffectiveJobContext(settings);
            var unpackRes = await _modKitAdapter.UnpackModKitAssetAsync(
                ctx,
                sourcePackageDirOverride: packageDirOverride,
                convertTexturesToOpenGl: convertToOpenGl,
                runBlenderHeadlessPass: runBlenderPass,
                liveBridgeService: _liveBridge,
                ct: CancellationToken.None);

            if (unpackRes.Ok)
            {
                if (_getActiveManifest() is { } activeManifest && ReferenceEquals(activeManifest, ctx.Manifest))
                {
                    PersistManifestSafe(activeManifest);
                }
                RecordCreativeToolSuccess(CopilotContext.ModKit, "unpack_modkit_package", unpackRes.Summary);
                AddSystemNote($"[ModKit Agent {step}/{maxSteps}] {unpackRes.Summary}", CopilotContext.ModKit);
                return ($"[РЕЗУЛЬТАТ unpack_modkit_package OK]: {unpackRes.Summary}\nWorkingFBX: {unpackRes.WorkingFbxPath}\nTextures: {unpackRes.UnpackedTexturesDir}\nMaterialsSpec: {unpackRes.MaterialsSpecPath}\nConverted: {unpackRes.ConvertedTextures.Count}", false);
            }

            LastCopilotError = $"[ModKit Agent/{toolLower}] {unpackRes.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[ModKit Agent {step}/{maxSteps}] Ошибка unpack ModKit: {unpackRes.Error}", CopilotContext.ModKit);
            return ($"[ОШИБКА {toolLower}]: {unpackRes.Error}", false);
        }

        // --- Cross-Station Materials Spec Tools (Phase 2) ---
        if (toolLower == "extract_materials_spec")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var effectiveStation = ResolveEffectiveStation(rawDict, station);
            var targetNode = MapContextToNodeType(effectiveStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Укажите конкретную станцию (DAZ, Blender, Max3ds, ModKit, Unreal, Unity).", false);
            }

            var ctx = BuildEffectiveJobContext(settings);
            var outputSpecPath = TryReadJsonString(rawDict, "outputSpecPath")
                ?? TryReadJsonString(rawDict, "specPath")
                ?? TryReadJsonString(rawDict, "path")
                ?? Path.Combine(ctx.JobDirectory, $"materials_spec_{targetNode.Value}.json");
            var target = TryReadJsonString(rawDict, "target");
            var slotPattern = TryReadJsonString(rawDict, "slotPattern");
            var fallbackToBlender = TryReadJsonBool(rawDict, "fallbackToBlender") ?? true;

            var effectiveLabel = GetShortStationName(effectiveStation);
            _appendMainLog($"[{effectiveLabel} Agent {step}/{maxSteps}] Извлечение materials_spec.json...");
            var res = await _liveBridge.ExtractStationMaterialsSpecAsync(
                targetNode.Value,
                settings,
                outputSpecPath,
                target,
                slotPattern,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                fallbackToBlenderIfUnavailable: fallbackToBlender);

            if (res.Ok)
            {
                if (File.Exists(outputSpecPath))
                {
                    ctx.Manifest.MaterialSpecsPath = outputSpecPath;
                    if (_getActiveManifest() is { } activeManifest && ReferenceEquals(activeManifest, ctx.Manifest))
                    {
                        PersistManifestSafe(activeManifest);
                    }
                }
                RecordCreativeToolSuccess(effectiveStation, "extract_materials_spec", res.Output);
                AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] {res.Output}", effectiveStation);
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nSpec:\n{TruncateForContext(res.DataJson, 3500)}";
                return ($"[РЕЗУЛЬТАТ extract_materials_spec OK]: {res.Output}\nФайл: {outputSpecPath}{dataNote}", false);
            }

            LastCopilotError = $"[{effectiveLabel} Agent/extract_materials_spec] {res.Error}";
            _reportCliError(LastCopilotError);
            return ($"[ОШИБКА extract_materials_spec]: {res.Error}", false);
        }

        if (toolLower == "apply_materials_spec")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var effectiveStation = ResolveEffectiveStation(rawDict, station, "targetStation", "to", "station");
            var targetNode = MapContextToNodeType(effectiveStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Укажите конкретную целевую станцию (DAZ, Blender, Max3ds, ModKit, Unreal, Unity).", false);
            }

            var specPath = TryReadJsonString(rawDict, "specPath")
                ?? TryReadJsonString(rawDict, "path")
                ?? _getActiveManifest()?.MaterialSpecsPath;
            if (string.IsNullOrWhiteSpace(specPath))
            {
                return ($"[ОШИБКА {toolLower}]: Не указан путь specPath к materials_spec.json.", false);
            }

            var texturesDir = TryReadJsonString(rawDict, "texturesDir");
            var materialsDir = TryReadJsonString(rawDict, "materialsDir");
            var sourceNode = TryParseNodeTypeToken(TryReadJsonString(rawDict, "sourceStation") ?? TryReadJsonString(rawDict, "from"));
            var workflowOverride = ParsePbrWorkflowToken(TryReadJsonString(rawDict, "workflow") ?? TryReadJsonString(rawDict, "targetWorkflow"));
            var autoConvertMaps = TryReadJsonBool(rawDict, "autoConvertMaps") ?? true;
            var fallbackToBlender = TryReadJsonBool(rawDict, "fallbackToBlender") ?? true;

            var effectiveLabel = GetShortStationName(effectiveStation);
            _appendMainLog($"[{effectiveLabel} Agent {step}/{maxSteps}] Применение materials_spec.json...");
            var res = await _liveBridge.ApplyMaterialsSpecToStationAsync(
                targetNode.Value,
                settings,
                specPath,
                texturesDir,
                materialsDir,
                sourceNode,
                workflowOverride,
                autoConvertMaps,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                fallbackToBlenderIfUnavailable: fallbackToBlender);

            if (res.Ok)
            {
                RecordCreativeToolSuccess(effectiveStation, "apply_materials_spec", res.Output);
                AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] {res.Output}", effectiveStation);
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ apply_materials_spec OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[{effectiveLabel} Agent/apply_materials_spec] {res.Error}";
            _reportCliError(LastCopilotError);
            return ($"[ОШИБКА apply_materials_spec]: {res.Error}", false);
        }

        if (toolLower == "convert_materials_spec")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var targetStation = ResolveEffectiveStation(rawDict, station, "targetStation", "to", "station");
            var targetNode = MapContextToNodeType(targetStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Укажите целевую станцию (DAZ, Blender, Max3ds, ModKit, Unreal, Unity).", false);
            }

            var specPath = TryReadJsonString(rawDict, "specPath")
                ?? TryReadJsonString(rawDict, "sourceSpecPath")
                ?? TryReadJsonString(rawDict, "path")
                ?? _getActiveManifest()?.MaterialSpecsPath;
            if (string.IsNullOrWhiteSpace(specPath))
            {
                return ($"[ОШИБКА {toolLower}]: Не указан путь specPath к materials_spec.json.", false);
            }

            var outputDir = TryReadJsonString(rawDict, "outputDir");
            var outputSpecPath = TryReadJsonString(rawDict, "outputSpecPath");
            var sourceNode = TryParseNodeTypeToken(TryReadJsonString(rawDict, "sourceStation") ?? TryReadJsonString(rawDict, "from"));
            var workflowOverride = ParsePbrWorkflowToken(TryReadJsonString(rawDict, "workflow") ?? TryReadJsonString(rawDict, "targetWorkflow"));

            try
            {
                var conv = _liveBridge.ConvertMaterialsSpecForStation(
                    specPath,
                    targetNode.Value,
                    outputDir,
                    outputSpecPath,
                    sourceNode,
                    workflowOverride);
                var note = $"Материалы конвертированы для {targetNode.Value}: {conv.MaterialCount} шт., NormalFlip={conv.NormalMapsConvertedCount}, ORM/MaskMap={conv.OrmMaskMapConvertedCount}, WorkflowConv={conv.WorkflowConvertedCount}.";
                RecordCreativeToolSuccess(targetStation, "convert_materials_spec", note);
                AddSystemNote($"[{GetShortStationName(targetStation)} Agent {step}/{maxSteps}] {note}", targetStation);
                return ($"[РЕЗУЛЬТАТ convert_materials_spec OK]: {note}\nOutputSpec: {conv.OutputSpecPath}\nOutputDir: {conv.OutputDir}", false);
            }
            catch (Exception ex)
            {
                LastCopilotError = $"[{GetShortStationName(targetStation)} Agent/convert_materials_spec] {ex.Message}";
                _reportCliError(LastCopilotError);
                return ($"[ОШИБКА convert_materials_spec]: {ex.Message}", false);
            }
        }

        if (toolLower is "transfer_materials" or "transfer_materials_between_stations")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var sourceStation = ResolveEffectiveStation(rawDict, station, "from", "sourceStation");
            var targetStation = ResolveEffectiveStation(rawDict, station, "to", "targetStation", "station");
            var sourceNode = MapContextToNodeType(sourceStation);
            var targetNode = MapContextToNodeType(targetStation);
            if (sourceNode is null || targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Укажите исходную (from) и целевую (to) станции.", false);
            }

            var ctx = BuildEffectiveJobContext(settings);
            var workDir = TryReadJsonString(rawDict, "workDir")
                ?? TryReadJsonString(rawDict, "outputDir")
                ?? Path.Combine(ctx.JobDirectory, $"Materials_{sourceNode.Value}_To_{targetNode.Value}");
            var target = TryReadJsonString(rawDict, "target");
            var workflowOverride = ParsePbrWorkflowToken(TryReadJsonString(rawDict, "workflow") ?? TryReadJsonString(rawDict, "targetWorkflow"));

            _appendMainLog($"[Hub Agent {step}/{maxSteps}] Сквозной перенос материалов {sourceNode.Value} -> {targetNode.Value}...");
            var res = await _liveBridge.TransferMaterialsBetweenStationsAsync(
                sourceNode.Value,
                targetNode.Value,
                settings,
                workDir,
                target,
                workflowOverride,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings));

            if (res.Ok)
            {
                RecordCreativeToolSuccess(targetStation, "transfer_materials", res.Output);
                AddSystemNote($"[{GetShortStationName(targetStation)} Agent {step}/{maxSteps}] {res.Output}", targetStation);
                return ($"[РЕЗУЛЬТАТ transfer_materials OK ({sourceNode.Value} -> {targetNode.Value})]: {res.Output}", false);
            }

            LastCopilotError = $"[Hub Agent/{toolLower}] {res.Error}";
            _reportCliError(LastCopilotError);
            return ($"[ОШИБКА {toolLower}]: {res.Error}", false);
        }

        // --- Scene Checkpoints & Provenance Tools (Phase 2) ---
        if (toolLower is "save_checkpoint" or "save_scene_checkpoint")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var effectiveStation = ResolveEffectiveStation(rawDict, station);
            var targetNode = MapContextToNodeType(effectiveStation);
            if (targetNode is null)
            {
                return ($"[ОШИБКА {toolLower}]: Укажите конкретную станцию для сохранения чекпоинта.", false);
            }

            var activeManifest = _getActiveManifest();
            var ctx = BuildEffectiveJobContext(settings);
            var checkpointDir = TryReadJsonString(rawDict, "checkpointDir")
                ?? TryReadJsonString(rawDict, "dir")
                ?? TryReadJsonString(rawDict, "path")
                ?? Path.Combine(ctx.JobDirectory, "checkpoints");
            var label = TryReadJsonString(rawDict, "label") ?? TryReadJsonString(rawDict, "name");
            var target = TryReadJsonString(rawDict, "target");
            var includeFbx = TryReadJsonBool(rawDict, "includeFbxSnapshot") ?? true;
            var includePose = TryReadJsonBool(rawDict, "includePoseHierarchy") ?? true;
            var includeMats = TryReadJsonBool(rawDict, "includeMaterialsSpec") ?? true;
            var allowOffline = TryReadJsonBool(rawDict, "allowOfflineSnapshotFallback") ?? true;

            var effectiveLabel = GetShortStationName(effectiveStation);
            _appendMainLog($"[{effectiveLabel} Agent {step}/{maxSteps}] Сохранение чекпоинта сцены в {checkpointDir}...");
            var cpRes = await _liveBridge.SaveSceneCheckpointAsync(
                targetNode.Value,
                settings,
                checkpointDir,
                label,
                activeManifest ?? ctx.Manifest,
                target,
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings),
                includeFbxSnapshot: includeFbx,
                includePoseHierarchy: includePose,
                includeMaterialsSpec: includeMats,
                allowOfflineSnapshotFallback: allowOffline);

            if (cpRes.Ok && cpRes.Checkpoint is not null)
            {
                if (activeManifest is not null)
                {
                    PersistManifestSafe(activeManifest);
                }
                RecordCreativeToolSuccess(effectiveStation, "save_checkpoint", cpRes.Output);
                AddSystemNote($"[{effectiveLabel} Agent {step}/{maxSteps}] {cpRes.Output}", effectiveStation);
                return ($"[РЕЗУЛЬТАТ save_checkpoint OK]: {cpRes.Output}\nCheckpointId: {cpRes.Checkpoint.CheckpointId}\nStrategy: {cpRes.Checkpoint.Strategy}", false);
            }

            LastCopilotError = $"[{effectiveLabel} Agent/{toolLower}] {cpRes.Error}";
            _reportCliError(LastCopilotError);
            return ($"[ОШИБКА {toolLower}]: {cpRes.Error}", false);
        }

        if (toolLower is "restore_checkpoint" or "restore_scene_checkpoint")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var checkpointPath = TryReadJsonString(rawDict, "checkpointPath")
                ?? TryReadJsonString(rawDict, "path")
                ?? TryReadJsonString(rawDict, "dir");
            var checkpointId = TryReadJsonString(rawDict, "checkpointId");
            if (string.IsNullOrWhiteSpace(checkpointPath))
            {
                var ctx = BuildEffectiveJobContext(settings);
                checkpointPath = TryReadJsonString(rawDict, "checkpointDir") ?? Path.Combine(ctx.JobDirectory, "checkpoints");
            }
            if (!string.IsNullOrWhiteSpace(checkpointId)
                && Directory.Exists(checkpointPath)
                && !File.Exists(Path.Combine(checkpointPath, "checkpoint.json")))
            {
                checkpointPath = Path.Combine(checkpointPath, checkpointId);
            }

            _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Восстановление чекпоинта сцены ({checkpointPath})...");
            var restoreRes = await _liveBridge.RestoreSceneCheckpointAsync(
                checkpointPath,
                settings,
                _getActiveManifest(),
                CancellationToken.None,
                headlessContext: BuildBlenderHeadlessContext(settings));

            if (restoreRes.Ok && restoreRes.Checkpoint is not null)
            {
                if (_getActiveManifest() is { } activeManifest)
                {
                    PersistManifestSafe(activeManifest);
                }
                RecordCreativeToolSuccess(station, "restore_checkpoint", restoreRes.Output);
                AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] {restoreRes.Output}", station);
                return ($"[РЕЗУЛЬТАТ restore_checkpoint OK]: {restoreRes.Output}", false);
            }

            LastCopilotError = $"[{stationLabel} Agent/{toolLower}] {restoreRes.Error}";
            _reportCliError(LastCopilotError);
            return ($"[ОШИБКА {toolLower}]: {restoreRes.Error}", false);
        }

        if (toolLower is "list_checkpoints" or "list_scene_checkpoints")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var ctx = BuildEffectiveJobContext(settings);
            var checkpointDir = TryReadJsonString(rawDict, "checkpointDir")
                ?? TryReadJsonString(rawDict, "dir")
                ?? TryReadJsonString(rawDict, "path")
                ?? Path.Combine(ctx.JobDirectory, "checkpoints");

            var items = LiveBridgeService.ListSceneCheckpoints(checkpointDir);
            if (items.Count == 0)
            {
                return ($"[РЕЗУЛЬТАТ list_checkpoints]: В папке {checkpointDir} чекпоинты не найдены (0 шт.).", false);
            }

            var lines = items.Take(20).Select(c => $"- {c.CheckpointId} [{c.Station}/{c.Strategy}] label='{c.Label}' ({c.CreatedAtUtc})");
            return ($"[РЕЗУЛЬТАТ list_checkpoints]: Найдено {items.Count} чекпоинт(ов) в {checkpointDir}:\n{string.Join('\n', lines)}", false);
        }

        if (toolLower is "record_provenance" or "validate_provenance")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var activeManifest = _getActiveManifest();
            var manifest = activeManifest ?? BuildEffectiveJobContext(settings).Manifest;
            var sourceNode = TryParseNodeTypeToken(TryReadJsonString(rawDict, "sourceStation") ?? TryReadJsonString(rawDict, "from"))
                ?? manifest.Provenance.SourceStation;
            var targetNode = MapContextToNodeType(ResolveEffectiveStation(rawDict, station, "targetStation", "to", "station"))
                ?? NodeType.Blender;

            if (toolLower == "record_provenance")
            {
                var sourcePath = TryReadJsonString(rawDict, "sourceAssetPath")
                    ?? TryReadJsonString(rawDict, "assetPath")
                    ?? TryReadJsonString(rawDict, "path")
                    ?? manifest.FbxFilePath;
                var skeletonGen = TryReadJsonString(rawDict, "skeletonGeneration") ?? TryReadJsonString(rawDict, "skeleton");
                var morphs = TryReadJsonStringList(rawDict, "bakedMorphs");

                var prov = LiveBridgeService.RecordAssetProvenance(
                    manifest,
                    sourceNode,
                    targetNode,
                    sourcePath,
                    morphs,
                    activeMorphValues: null,
                    skeletonGeneration: skeletonGen);

                if (activeManifest is not null)
                {
                    PersistManifestSafe(activeManifest);
                }

                var valRes = LiveBridgeService.ValidateAssetProvenance(prov, targetNode);
                var note = $"Provenance зафиксирован: {prov.SourceStation}->{prov.TargetStation}, Normal={prov.NormalFormat}, Axes={prov.TargetUpAxis}/{prov.TargetForwardAxis}, Morphs={prov.BakedMorphs.Count}. {valRes.Summary}";
                RecordCreativeToolSuccess(station, "record_provenance", note);
                return ($"[РЕЗУЛЬТАТ record_provenance OK]: {note}", false);
            }
            else
            {
                var valRes = LiveBridgeService.ValidateAssetProvenance(manifest.Provenance, targetNode);
                var status = valRes.IsCompatible ? "COMPATIBLE" : "WARNINGS";
                return ($"[РЕЗУЛЬТАТ validate_provenance ({status})]: {valRes.Summary}", false);
            }
        }

        // --- VRAM Budget Control Tools (Phase 2) ---
        if (toolLower is "prepare_vram" or "prepare_vram_for_heavy_step" or "unload_vram")
        {
            var rawDict = ParseJsonObjectSafe(req.RawJson);
            var effectiveStation = ResolveEffectiveStation(rawDict, station);
            var targetNode = MapContextToNodeType(effectiveStation) ?? NodeType.Blender;
            var actionHint = TryReadJsonString(rawDict, "action") ?? TryReadJsonString(rawDict, "workload");
            var force = TryReadJsonBool(rawDict, "force") ?? (toolLower == "unload_vram");

            var vramRes = toolLower == "unload_vram"
                ? await _localAiService.UnloadVramWithReportAsync(
                    settings,
                    VramWorkloadKind.Heavy3DStep,
                    _appendMainLog,
                    CancellationToken.None,
                    force: force,
                    stepDetail: actionHint ?? $"{targetNode}:manual")
                : await _localAiService.PrepareVramForHeavyStepAsync(
                    settings,
                    targetNode,
                    actionHint,
                    _appendMainLog,
                    CancellationToken.None,
                    force: force);

            AddSystemNote($"[VRAM Agent {step}/{maxSteps}] {vramRes.Message}", effectiveStation);
            var tag = vramRes.Ok ? "OK" : "WARN";
            return ($"[РЕЗУЛЬТАТ {toolLower} {tag}]: Backend={vramRes.BackendUsed}, Executed={vramRes.Executed}, VerifiedEmpty={vramRes.VerifiedEmpty}. {vramRes.Message}", false);
        }

        if (toolLower == "prepare_ue5_package")
        {
            _appendMainLog($"[UE5 Agent {step}/{maxSteps}] Подготовка пакета Unreal Engine 5...");
            var ctx = BuildEffectiveJobContext(settings);
            var ueRes = await _unrealAdapter.ImportFromWorkspaceAsync(ctx, StepExecutionMode.Auto, CancellationToken.None);
            AddSystemNote($"[UE5 Agent {step}/{maxSteps}] {ueRes.Message}", CopilotContext.Unreal);
            return (ueRes.Success
                ? $"[РЕЗУЛЬТАТ prepare_ue5_package OK]: {ueRes.Message}"
                : $"[ОШИБКА prepare_ue5_package]: {ueRes.Message}", false);
        }

        if (toolLower == "prepare_unity_package")
        {
            _appendMainLog($"[Unity Agent {step}/{maxSteps}] Подготовка пакета Unity URP/HDRP...");
            var ctx = BuildEffectiveJobContext(settings);
            var unRes = await _unityAdapter.ImportFromWorkspaceAsync(ctx, StepExecutionMode.Auto, CancellationToken.None);
            AddSystemNote($"[Unity Agent {step}/{maxSteps}] {unRes.Message}", CopilotContext.Unity);
            return (unRes.Success
                ? $"[РЕЗУЛЬТАТ prepare_unity_package OK]: {unRes.Message}"
                : $"[ОШИБКА prepare_unity_package]: {unRes.Message}", false);
        }

        // --- Arbitrary Script Execution (with Undo) ---
        if (toolLower is "exec_daz" or "exec_blender" or "exec_max" or "exec_ue5")
        {
            var targetNode = toolLower switch
            {
                "exec_blender" => NodeType.Blender,
                "exec_max" => NodeType.Max3ds,
                "exec_ue5" => NodeType.Unreal,
                _ => NodeType.DAZ
            };

            _appendMainLog($"[{targetNode} Agent {step}/{maxSteps}] Выполнение кода с Undo...");
            var codeBlock = assistantMsg.Segments.Select(s => s.CodeBlock).FirstOrDefault(b => b is not null);
            var res = await _liveBridge.ExecuteInLiveEditorAsync(
                targetNode,
                req.Code,
                settings,
                CancellationToken.None,
                targetNode == NodeType.Blender ? BuildBlenderHeadlessContext(settings) : null);

            if (codeBlock is not null)
            {
                codeBlock.ExecutionSucceeded = res.Ok;
                codeBlock.ExecutionOutput = res.Ok
                    ? (string.IsNullOrWhiteSpace(res.Output) ? "Выполнено успешно (Undo сохранен)." : res.Output)
                    : $"Ошибка: {res.Error}";
            }

            if (res.Ok)
            {
                RecordCreativeToolSuccess(station, toolLower, res.Output);
                YieldFocusIfEnabled();
                var dataNote = string.IsNullOrWhiteSpace(res.DataJson) ? string.Empty : $"\nData:\n{TruncateForContext(res.DataJson, 3000)}";
                return ($"[РЕЗУЛЬТАТ {toolLower} OK]: {res.Output}{dataNote}", false);
            }

            LastCopilotError = $"[{targetNode} Agent] {res.Error}";
            _reportCliError(LastCopilotError);
            return ($"[ОШИБКА {toolLower}]: {res.Error}\nЛог: {res.Output}", false);
        }

        return ($"[ОШИБКА]: Неизвестный инструмент '{req.Tool}'.", false);
    }

    private void UpdateCreativeContextFromObservation(CopilotContext station, string dataJson)
    {
        var manifest = _getActiveManifest();
        if (manifest is null || string.IsNullOrWhiteSpace(dataJson)) return;

        try
        {
            manifest.CreativeContext ??= new CreativeContextState();
            using var doc = JsonDocument.Parse(dataJson);
            var root = doc.RootElement;

            var pluginNames = new List<string>();
            foreach (var propName in new[] { "enabledAddons", "activePlugins", "plugins", "pluginPaths", "packages" })
            {
                if (root.TryGetProperty(propName, out var arr) && arr.ValueKind == JsonValueKind.Array)
                {
                    foreach (var item in arr.EnumerateArray().Take(25))
                    {
                        var val = item.ValueKind == JsonValueKind.String
                            ? item.GetString()
                            : (item.TryGetProperty("name", out var nProp) ? nProp.GetString() : null);
                        if (!string.IsNullOrWhiteSpace(val)) pluginNames.Add(val);
                    }
                }
            }

            if (pluginNames.Count > 0)
            {
                manifest.CreativeContext.DiscoveredPluginsByStation[station.ToString()] = pluginNames.Distinct().Take(25).ToList();
                PersistManifestSafe(manifest);
            }
        }
        catch
        {
            // Не прерываем пайплайн при нестандартной структуре снимка
        }
    }

    private void RecordCreativeToolSuccess(CopilotContext station, string toolName, string summary)
    {
        var manifest = _getActiveManifest();
        if (manifest is null) return;

        manifest.CreativeContext ??= new CreativeContextState();
        var cc = manifest.CreativeContext;
        var entry = $"[{GetShortStationName(station)}/{toolName}] {TruncateOneLine(summary, 160)}";

        var t = toolName.ToLowerInvariant();
        if (t.Contains("morph") || t.Contains("shape") || t.Contains("blend"))
        {
            cc.AppliedMorphsAndShapeKeys.Add(entry);
            if (cc.AppliedMorphsAndShapeKeys.Count > 15) cc.AppliedMorphsAndShapeKeys.RemoveAt(0);
        }
        else if (t.Contains("pose") || t.Contains("anim") || t.Contains("keyframe") || t.Contains("bio_transition"))
        {
            cc.AnimationAndPoseNotes.Add(entry);
            if (cc.AnimationAndPoseNotes.Count > 15) cc.AnimationAndPoseNotes.RemoveAt(0);
        }
        else if (t.Contains("material") || t.Contains("texture") || t.Contains("pbr"))
        {
            cc.MaterialAndLightingEdits.Add(entry);
            if (cc.MaterialAndLightingEdits.Count > 15) cc.MaterialAndLightingEdits.RemoveAt(0);
        }
        else
        {
            cc.StationWorkLog.Add(entry);
            if (cc.StationWorkLog.Count > 20) cc.StationWorkLog.RemoveAt(0);
        }

        PersistManifestSafe(manifest);
    }

    private static bool TryParseTargetContext(string raw, out CopilotContext target)
    {
        var token = raw.Trim().ToLowerInvariant();
        switch (token)
        {
            case "daz":
            case "daz 3d":
            case "daz3d":
                target = CopilotContext.DAZ;
                return true;
            case "blender":
                target = CopilotContext.Blender;
                return true;
            case "max":
            case "max3ds":
            case "3dsmax":
            case "3ds max":
            case "3dmax":
                target = CopilotContext.Max3ds;
                return true;
            case "modkit":
            case "inzoi":
            case "inzoi_mod":
            case "inzoi modkit":
                target = CopilotContext.ModKit;
                return true;
            case "unreal":
            case "ue5":
            case "unreal engine":
            case "unreal engine 5":
                target = CopilotContext.Unreal;
                return true;
            case "unity":
            case "unity3d":
            case "urp":
            case "hdrp":
                target = CopilotContext.Unity;
                return true;
            default:
                target = CopilotContext.General;
                return false;
        }
    }

    private static NodeType? MapContextToNodeType(CopilotContext station) => station switch
    {
        CopilotContext.DAZ => NodeType.DAZ,
        CopilotContext.Blender => NodeType.Blender,
        CopilotContext.Max3ds => NodeType.Max3ds,
        CopilotContext.ModKit => NodeType.ModKit,
        CopilotContext.Unreal => NodeType.Unreal,
        CopilotContext.Unity => NodeType.Unity,
        _ => null
    };

    private static void RunOnUiThread(Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.CheckAccess())
        {
            action();
            return;
        }

        dispatcher.InvokeAsync(action);
    }

    private void AddSystemNote(string text, CopilotContext context)
    {
        Messages.Add(new CopilotChatMessage
        {
            Role = "assistant",
            Context = context,
            RawText = text,
            Segments = [new CopilotSegment { Text = text }]
        });
        LatestAgentOutputText = text;
    }

    private static string TruncateForContext(string value, int maxChars)
    {
        return value.Length <= maxChars ? value : value[..maxChars] + "\n...[сокращено]";
    }

    private static string TruncateOneLine(string value, int maxChars)
    {
        var single = Regex.Replace(value.ReplaceLineEndings(" "), @"\s+", " ").Trim();
        return single.Length <= maxChars ? single : single[..maxChars] + "...";
    }

    public static string ResolveQaViewsOutputDir(AppSettings settings, PipelineManifest? manifest)
    {
        var assetSlug = string.IsNullOrWhiteSpace(manifest?.AssetName)
            ? "Live_QA"
            : Regex.Replace(manifest.AssetName.Trim(), @"[^A-Za-z0-9_\-]+", "_").Trim('_');
        if (string.IsNullOrWhiteSpace(assetSlug))
        {
            assetSlug = "Live_QA";
        }
        return Path.Combine(settings.StagingDir, assetSlug, "qa_views");
    }

    public static string ResolveHeadlessSceneBlendPath(AppSettings settings, PipelineManifest? manifest)
    {
        var stagingRoot = string.IsNullOrWhiteSpace(settings.StagingDir)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Universal3DHub", "Staging")
            : settings.StagingDir;

        var assetSlug = string.IsNullOrWhiteSpace(manifest?.AssetName)
            ? string.Empty
            : Regex.Replace(manifest.AssetName.Trim(), @"[^A-Za-z0-9_\-]+", "_").Trim('_');

        if (string.IsNullOrWhiteSpace(assetSlug))
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Universal3DHub",
                "Headless",
                "default_scene.blend");
        }

        return Path.Combine(stagingRoot, assetSlug, "headless_scene.blend");
    }

    private BlenderHeadlessContext BuildBlenderHeadlessContext(AppSettings settings)
    {
        var manifest = _getActiveManifest();
        var scenePath = ResolveHeadlessSceneBlendPath(settings, manifest);
        var seedFbx = !string.IsNullOrWhiteSpace(manifest?.FbxFilePath) && File.Exists(manifest.FbxFilePath)
            ? manifest.FbxFilePath
            : null;

        if (seedFbx is null)
        {
            var draft = _getDraftAssetInfo();
            if (!string.IsNullOrWhiteSpace(draft.SourceFbxPath) && File.Exists(draft.SourceFbxPath))
            {
                seedFbx = draft.SourceFbxPath;
            }
        }

        return new BlenderHeadlessContext(scenePath, seedFbx);
    }

    public static string BuildQaVlmObservationPrompt(
        CopilotContext station,
        string? target,
        string? focus,
        IReadOnlyList<QaCapturedView> capturedViews,
        bool hasCollageAttached)
    {
        var lines = new List<string>
        {
            $"[РЕЗУЛЬТАТ render_qa_check ({GetShortStationName(station)})]: снято ракурсов = {capturedViews.Count}."
        };

        if (!string.IsNullOrWhiteSpace(target))
        {
            lines.Add($"Цель: {target}");
        }
        if (!string.IsNullOrWhiteSpace(focus))
        {
            lines.Add($"Критерий проверки: {focus}");
        }

        foreach (var v in capturedViews)
        {
            lines.Add($"- {v.View}: {v.Path}");
        }

        lines.Add(hasCollageAttached
            ? "Коллаж 2x2 (FRONT / SIDE_R / BACK / TOP_3Q) прикреплён к этому сообщению для VLM-анализа. Проверь геометрию, отсутствие просвечивания/клиппинга, позу и контакт с полом: если есть дефекты — вызови исправляющий agent_tool, если всё чисто — дай финальный вердикт пользователю."
            : "VLM-коллаж не прикреплён (проверь VlmModelName в настройках или открой PNG по путям выше). Сформулируй вывод или следующий шаг.");

        return string.Join('\n', lines);
    }

    public async Task<(string Observation, bool HandoffTriggered)> ExecuteGeneratePbrTextureToolAsync(
        string rawJson,
        CopilotContext station,
        AppSettings settings,
        int step = 1,
        int maxSteps = 1)
    {
        var stationLabel = GetShortStationName(station);
        var effectiveCtx = BuildEffectiveJobContext(settings);
        var defaultTexDir = !string.IsNullOrWhiteSpace(effectiveCtx.Manifest.TexturesDir)
            ? effectiveCtx.Manifest.TexturesDir
            : Path.Combine(effectiveCtx.JobDirectory, "Textures");

        var (request, rawDict) = ParseGenerativeTextureRequest(
            rawJson,
            defaultTexDir,
            effectiveCtx.Manifest.AssetName,
            settings);

        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return ("[ОШИБКА generate_pbr_texture]: Не указан параметр 'prompt' с описанием материала/текстуры.", false);
        }

        if (settings.UnloadAiBeforeSdGeneration)
        {
            _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Освобождение VRAM от LLM/VLM перед запуском локального SD/Flux...");
            await _localAiService.UnloadVramModelAsync(settings, _appendMainLog, CancellationToken.None, force: true);
        }

        _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Локальная генерация PBR-текстур ({request.Width}x{request.Height}, hint={request.MaterialHint})...");
        var genResult = await _generativeTexture.GenerateAndValidateAsync(request, settings, _appendMainLog, CancellationToken.None);
        if (!genResult.Ok)
        {
            LastCopilotError = $"[{stationLabel} Agent/generate_pbr_texture] {genResult.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка generate_pbr_texture: {genResult.Error}", station);
            return ($"[ОШИБКА generate_pbr_texture]: {genResult.Error}", false);
        }

        var lines = new List<string>
        {
            $"[РЕЗУЛЬТАТ generate_pbr_texture OK ({genResult.BackendUsed})]: Ассет='{request.AssetName}', Diffuse={genResult.DiffusePath}"
        };
        if (!string.IsNullOrWhiteSpace(genResult.NormalPath)) lines.Add($"- Normal (OpenGL): {genResult.NormalPath}");
        if (!string.IsNullOrWhiteSpace(genResult.RoughnessPath)) lines.Add($"- Roughness: {genResult.RoughnessPath}");
        if (!string.IsNullOrWhiteSpace(genResult.MetallicPath)) lines.Add($"- Metallic: {genResult.MetallicPath}");
        if (!string.IsNullOrWhiteSpace(genResult.AoPath)) lines.Add($"- AO: {genResult.AoPath}");
        if (genResult.ValidationReport is not null)
        {
            lines.Add($"- Валидация: {genResult.ValidationReport.Summary}");
        }

        // Опциональная упаковка под целевой движок (UE5 / inZOI / Unity)
        var convertForTarget = TryReadJsonBool(rawDict, "convertForTarget");
        var explicitProfile = TryReadJsonString(rawDict, "targetProfile");
        if (convertForTarget == true || !string.IsNullOrWhiteSpace(explicitProfile))
        {
            var targetProfile = ParseTargetTextureProfile(explicitProfile, settings.TextureProfile);
            var texContext = new JobContext
            {
                JobDirectory = request.OutputDir,
                ManifestPath = effectiveCtx.ManifestPath,
                Manifest = new PipelineManifest
                {
                    JobId = effectiveCtx.Manifest.JobId,
                    AssetName = request.AssetName,
                    AssetType = effectiveCtx.Manifest.AssetType,
                    Direction = effectiveCtx.Manifest.Direction,
                    TexturesDir = request.OutputDir
                },
                Settings = settings,
                Log = _appendMainLog,
                ReportCliError = _reportCliError
            };

            var converted = _texturePipeline.ProcessForTarget(texContext, targetProfile);
            lines.Add($"- Конвертация {targetProfile}: Diffuse={converted.ConvertedDiffuseCount}, Normal={converted.ConvertedNormalCount}, Packed={converted.PackedOrmCount}, Mask={converted.ConvertedMaskCount}.");
        }

        // Опциональное авто-применение сгенерированных карт к сцене Blender или DAZ Studio
        var applyFlag = TryReadJsonBool(rawDict, "applyToTarget");
        var hasTargetFilter = !string.IsNullOrWhiteSpace(TryReadJsonString(rawDict, "target"))
            || !string.IsNullOrWhiteSpace(TryReadJsonString(rawDict, "targetCategory"))
            || !string.IsNullOrWhiteSpace(TryReadJsonString(rawDict, "slotPattern"))
            || !string.IsNullOrWhiteSpace(TryReadJsonString(rawDict, "material"))
            || !string.IsNullOrWhiteSpace(TryReadJsonString(rawDict, "slot"));

        var shouldApply = (applyFlag == true || (applyFlag is null && hasTargetFilter))
            && (station == CopilotContext.Blender || station == CopilotContext.DAZ);

        if (shouldApply && !string.IsNullOrWhiteSpace(genResult.DiffusePath))
        {
            var swapDict = new Dictionary<string, object?>(rawDict, StringComparer.OrdinalIgnoreCase)
            {
                ["diffusePath"] = genResult.DiffusePath
            };
            if (!string.IsNullOrWhiteSpace(genResult.NormalPath)) swapDict["normalPath"] = genResult.NormalPath;
            if (!string.IsNullOrWhiteSpace(genResult.RoughnessPath)) swapDict["roughnessPath"] = genResult.RoughnessPath;
            if (!string.IsNullOrWhiteSpace(genResult.MetallicPath)) swapDict["metallicPath"] = genResult.MetallicPath;
            if (!string.IsNullOrWhiteSpace(genResult.AoPath)) swapDict["aoPath"] = genResult.AoPath;

            if (station == CopilotContext.Blender)
            {
                var headlessCtx = BuildBlenderHeadlessContext(settings);
                var jobDir = !string.IsNullOrWhiteSpace(headlessCtx.SceneBlendPath)
                    ? Path.GetDirectoryName(headlessCtx.SceneBlendPath)
                    : null;
                var payload = LiveBridgeService.BuildBlenderMaterialSwapPayload(swapDict, jobDir);
                var applyRes = await _liveBridge.ExecuteBlenderStructuredActionAsync(
                    payload,
                    settings,
                    CancellationToken.None,
                    headlessContext: headlessCtx);

                lines.Add(applyRes.Ok
                    ? $"- Blender material_texture_swap OK: {applyRes.Output}"
                    : $"- Blender material_texture_swap ошибка: {applyRes.Error}");
            }
            else if (station == CopilotContext.DAZ)
            {
                var payload = LiveBridgeService.BuildDazMaterialSwapPayload(swapDict);
                var applyRes = await _liveBridge.ExecuteDazStructuredActionAsync(payload, settings, CancellationToken.None);

                lines.Add(applyRes.Ok
                    ? $"- DAZ set_surface_material OK: {applyRes.Output}"
                    : $"- DAZ set_surface_material ошибка: {applyRes.Error}");
            }
        }

        var fullMessage = string.Join('\n', lines);
        RecordCreativeToolSuccess(station, "generate_pbr_texture", fullMessage);
        AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] PBR-текстуры сгенерированы ({request.AssetName}, {genResult.OutputFiles.Count} файлов).", station);
        return (fullMessage, false);
    }

    private async Task<(string Observation, bool StopLoop)> ExecuteGenerateOrEditPbrMaterialToolAsync(
        string rawJson,
        CopilotContext station,
        AppSettings settings,
        int step,
        int maxSteps)
    {
        var stationLabel = GetShortStationName(station);
        var rawDict = ParseJsonObjectSafe(rawJson);
        var effectiveCtx = BuildEffectiveJobContext(settings);

        var preset = TryReadJsonString(rawDict, "preset")
            ?? TryReadJsonString(rawDict, "material")
            ?? "metal";
        var assetName = TryReadJsonString(rawDict, "assetName")
            ?? $"{effectiveCtx.Manifest.AssetName}_{preset}";
        var defaultOutDir = !string.IsNullOrWhiteSpace(effectiveCtx.Manifest.TexturesDir)
            ? effectiveCtx.Manifest.TexturesDir
            : Path.Combine(effectiveCtx.JobDirectory, "Textures");
        var outputDir = TryReadJsonString(rawDict, "outputDir") ?? defaultOutDir;
        var size = MaterialMakerService.NormalizeTextureSize(TryReadJsonInt(rawDict, "size") ?? 1024);
        var targetToken = TryReadJsonString(rawDict, "targetProfile") ?? TryReadJsonString(rawDict, "target");
        var targetProfile = ParseTargetTextureProfile(targetToken, settings.TextureProfile);
        var savePtexPath = TryReadJsonString(rawDict, "savePtexPath");
        var dryRun = TryReadJsonBool(rawDict, "dryRun") == true;

        var parameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("parameters", out var paramsEl)
                && paramsEl.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in paramsEl.EnumerateObject())
                {
                    parameters[prop.Name] = prop.Value.ValueKind switch
                    {
                        JsonValueKind.Number when prop.Value.TryGetDouble(out var d) => d,
                        JsonValueKind.True => true,
                        JsonValueKind.False => false,
                        JsonValueKind.String => prop.Value.GetString(),
                        _ => JsonSerializer.Deserialize<object>(prop.Value.GetRawText())
                    };
                }
            }
        }
        catch
        {
            // Оставляем пустые параметры при некорректном JSON-блоке parameters.
        }

        var request = new MaterialMakerRequest
        {
            Preset = preset,
            AssetName = assetName,
            OutputDir = outputDir,
            Size = size,
            TargetProfile = targetProfile,
            Parameters = parameters,
            SavePtexPath = savePtexPath,
            DryRun = dryRun,
            ConvertWithTexturePipeline = true
        };

        _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Material Maker ({preset}, {size.ToString(CultureInfo.InvariantCulture)}px, target={targetProfile}, dryRun={dryRun})...");
        var mmResult = await _materialMaker.GenerateOrEditPbrMaterialAsync(
            request,
            settings,
            _texturePipeline,
            _appendMainLog,
            CancellationToken.None);

        if (!mmResult.Ok)
        {
            LastCopilotError = $"[{stationLabel} Agent/generate_or_edit_pbr_material] {mmResult.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка generate_or_edit_pbr_material: {mmResult.Error}", station);
            return ($"[ОШИБКА generate_or_edit_pbr_material]: {mmResult.Error}", false);
        }

        var lines = new List<string>
        {
            $"[РЕЗУЛЬТАТ generate_or_edit_pbr_material OK]: Пресет='{mmResult.Preset}', Папка='{mmResult.OutputDir}', Применено параметров={mmResult.AppliedCount.ToString(CultureInfo.InvariantCulture)}"
        };
        if (!string.IsNullOrWhiteSpace(mmResult.SavedPtexPath))
        {
            lines.Add($"- Сохранён .ptex: {mmResult.SavedPtexPath}");
        }
        foreach (var kv in mmResult.Maps)
        {
            lines.Add($"- {kv.Key}: {kv.Value}");
        }
        if (mmResult.TextureSummary is not null)
        {
            lines.Add($"- TexturePipeline ({targetProfile}): _D={mmResult.TextureSummary.ConvertedDiffuseCount.ToString(CultureInfo.InvariantCulture)}, _N={mmResult.TextureSummary.ConvertedNormalCount.ToString(CultureInfo.InvariantCulture)}, _ORM={mmResult.TextureSummary.PackedOrmCount.ToString(CultureInfo.InvariantCulture)}, _M={mmResult.TextureSummary.ConvertedMaskCount.ToString(CultureInfo.InvariantCulture)}.");
        }
        if (mmResult.Warnings.Count > 0)
        {
            lines.Add($"- Предупреждения: {string.Join("; ", mmResult.Warnings)}");
        }

        var fullMessage = string.Join('\n', lines);
        RecordCreativeToolSuccess(station, "generate_or_edit_pbr_material", fullMessage);
        AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] {fullMessage}", station);
        return (fullMessage, false);
    }

    public void SetI23dReferenceFromDrop(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return;
        }

        var ext = Path.GetExtension(filePath).ToLowerInvariant();
        if (ext is not (".png" or ".jpg" or ".jpeg" or ".webp" or ".bmp"))
        {
            AddSystemNote($"Неподдерживаемый формат для Image-to-3D: {ext}. Выберите PNG/JPG/WEBP/BMP.", SelectedContext);
            return;
        }

        _i23dReferenceSourceKind = "file";
        I23dReferencePath = filePath;
        if (string.IsNullOrWhiteSpace(I23dAssetName))
        {
            I23dAssetName = Path.GetFileNameWithoutExtension(filePath);
        }
        _appendMainLog($"[Copilot I23D] Выбран референс: {filePath}");
    }

    private void SelectI23dImageFile()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Выберите фото или скриншот для Image-to-3D",
            Filter = "Изображения (*.png;*.jpg;*.jpeg;*.webp;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.bmp|Все файлы (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.FileName))
        {
            SetI23dReferenceFromDrop(dialog.FileName);
        }
    }

    private void UseScreenshotForI23d()
    {
        try
        {
            var settings = _getSettings();
            string base64Png;
            if (!string.IsNullOrWhiteSpace(_pendingScreenshotBase64))
            {
                base64Png = _pendingScreenshotBase64;
            }
            else
            {
                var cap = _windowCapture.CaptureActiveOrContextWindow(SelectedContext);
                base64Png = cap.Base64Png;
                _pendingScreenshotBase64 = cap.Base64Png;
                PendingScreenshotThumbnail = cap.Thumbnail;
                PendingScreenshotTitle = $"{cap.WindowTitle} ({cap.Width}x{cap.Height})";
                OnPropertyChanged(nameof(HasPendingScreenshot));
            }

            var refsDir = Path.Combine(settings.StagingDir, "I23D_Refs");
            Directory.CreateDirectory(refsDir);
            var savedPath = Path.Combine(refsDir, $"ref_{DateTime.UtcNow:yyyyMMdd_HHmmssfff}.png");
            File.WriteAllBytes(savedPath, Convert.FromBase64String(base64Png));

            _i23dReferenceSourceKind = "screenshot_f9";
            I23dReferencePath = savedPath;
            if (string.IsNullOrWhiteSpace(I23dAssetName))
            {
                I23dAssetName = $"ScreenObj_{DateTime.Now:HHmmss}";
            }
            _appendMainLog($"[Copilot I23D] Использован скриншот F9: {savedPath}");
        }
        catch (Exception ex)
        {
            LastCopilotError = $"[Copilot I23D] Ошибка сохранения скриншота F9: {ex.Message}";
            _reportCliError(LastCopilotError);
            AddSystemNote(LastCopilotError, SelectedContext);
        }
    }

    private ImageTo3dRequest BuildCurrentUiI23dRequest(AppSettings settings)
    {
        var exportTarget = I23dDirectImportTo3dsMax
            ? NodeType.Max3ds
            : (MapContextToNodeType(SelectedContext) ?? NodeType.Blender);

        var seeds = new List<long>();
        var count = Math.Clamp(I23dSeedCount, AppSettings.MinI23dSeedCount, AppSettings.MaxI23dSeedCountLimit);
        var baseSeed = 1001L;
        for (var i = 0; i < count; i++)
        {
            seeds.Add(baseSeed + i);
        }

        var assetName = string.IsNullOrWhiteSpace(I23dAssetName)
            ? (string.IsNullOrWhiteSpace(I23dReferencePath) ? "Generated_Object" : Path.GetFileNameWithoutExtension(I23dReferencePath))
            : I23dAssetName.Trim();

        return new ImageTo3dRequest
        {
            Task = string.IsNullOrWhiteSpace(InputText) ? $"Реконструкция 3D-объекта '{assetName}'" : InputText.Trim(),
            AssetName = assetName,
            ReferenceImagePath = I23dReferencePath.Trim(),
            ReferenceSourceKind = _i23dReferenceSourceKind,
            Mode = I23dMode,
            AssetKind = I23dAssetKind,
            Quality = I23dQuality,
            Seeds = seeds,
            ExportTarget = exportTarget,
            DirectImportTo3dsMax = I23dDirectImportTo3dsMax,
            IncludeUv = I23dMode is ImageTo3dMode.FullMeshAndPbr or ImageTo3dMode.TextureOnlyFromImage,
            IncludeTexture = I23dMode is ImageTo3dMode.FullMeshAndPbr or ImageTo3dMode.TextureOnlyFromImage,
            IncludeVertexColor = I23dMode == ImageTo3dMode.MeshWithVertexColor,
            LowVramMode = settings.I23dLowVramMode,
            CpuOffload = settings.I23dCpuOffload,
            TimeoutSeconds = settings.I23dTimeoutSeconds
        };
    }

    private async Task PrepareI23dPlanAsync()
    {
        if (string.IsNullOrWhiteSpace(I23dReferencePath))
        {
            AddSystemNote("Выберите изображение или нажмите «Из F9», прежде чем готовить план Image-to-3D.", SelectedContext);
            return;
        }

        IsSending = true;
        try
        {
            var settings = _getSettings();
            var request = BuildCurrentUiI23dRequest(settings);
            var effectiveCtx = BuildEffectiveJobContext(settings);
            var result = await _liveBridge.GenerateObjectFromImageAsync(
                request,
                settings,
                specPathToExecute: null,
                confirmApproved: false,
                manifest: effectiveCtx.Manifest,
                postImportStation: request.ExportTarget,
                jobDir: effectiveCtx.JobDirectory,
                log: _appendMainLog);

            if (!result.Ok)
            {
                LastCopilotError = $"[Copilot I23D] {result.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"Ошибка подготовки плана Image-to-3D: {result.Error}", SelectedContext);
                return;
            }

            PendingI23dSpecPath = result.SpecPath;
            PendingI23dSummary = $"{Path.GetFileName(result.SpecPath)} • {request.Mode} • {request.Quality} • seeds={request.Seeds.Count.ToString(CultureInfo.InvariantCulture)} • {ComfyUiWorkflowPreset}";
            AddSystemNote($"[План Image-to-3D — awaiting_confirmation]\n{result.Summary}\n\nСпека: {result.SpecPath}\nНажмите «Подтвердить и запустить» выше поля ввода или «Отмена».", SelectedContext);
        }
        catch (Exception ex)
        {
            LastCopilotError = $"[Copilot I23D] {ex.Message}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"Исключение при подготовке плана Image-to-3D: {ex.Message}", SelectedContext);
        }
        finally
        {
            IsSending = false;
        }
    }

    private async Task ConfirmI23dRunAsync()
    {
        if (!HasPendingI23dSpec)
        {
            return;
        }

        var specPath = PendingI23dSpecPath;
        IsSending = true;
        try
        {
            var settings = _getSettings();
            settings.ComfyUiWorkflowPreset = ComfyUiWorkflowPreset;
            settings.ComfyUiModelName = ComfyUiModelName;
            var request = BuildCurrentUiI23dRequest(settings);
            var effectiveCtx = BuildEffectiveJobContext(settings);
            var postStation = I23dDirectImportTo3dsMax ? NodeType.Max3ds : (MapContextToNodeType(SelectedContext) ?? NodeType.Blender);

            var result = await _liveBridge.GenerateObjectFromImageAsync(
                request,
                settings,
                specPathToExecute: specPath,
                confirmApproved: true,
                manifest: effectiveCtx.Manifest,
                postImportStation: postStation,
                jobDir: effectiveCtx.JobDirectory,
                log: _appendMainLog);

            if (!result.Ok)
            {
                LastCopilotError = $"[Copilot I23D] {result.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"Ошибка генерации Image-to-3D: {result.Error}", SelectedContext);
                return;
            }

            PendingI23dSpecPath = string.Empty;
            PendingI23dSummary = string.Empty;
            var warnBlock = result.Warnings.Count > 0
                ? "\nПредупреждения:\n- " + string.Join("\n- ", result.Warnings)
                : string.Empty;
            var note = $"[Image-to-3D готово ({result.BackendUsed})]\n{result.Summary}\nМеш: {result.SelectedMeshPath}{warnBlock}";
            RecordCreativeToolSuccess(SelectedContext, "generate_object_from_image", note);
            AddSystemNote(note, SelectedContext);
        }
        catch (Exception ex)
        {
            LastCopilotError = $"[Copilot I23D] {ex.Message}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"Исключение при выполнении Image-to-3D: {ex.Message}", SelectedContext);
        }
        finally
        {
            IsSending = false;
        }
    }

    private void CancelI23dPlan()
    {
        if (!HasPendingI23dSpec)
        {
            return;
        }
        var oldPath = PendingI23dSpecPath;
        PendingI23dSpecPath = string.Empty;
        PendingI23dSummary = string.Empty;
        AddSystemNote($"План Image-to-3D отменён пользователем ({Path.GetFileName(oldPath)}).", SelectedContext);
    }

    private async Task<(string Observation, bool StopLoop)> ExecuteGenerateObjectFromImageToolAsync(
        string rawJson,
        CopilotContext station,
        AppSettings settings,
        int step,
        int maxSteps)
    {
        var stationLabel = GetShortStationName(station);
        var rawDict = ParseJsonObjectSafe(rawJson);
        var effectiveCtx = BuildEffectiveJobContext(settings);

        var confirmFlag = TryReadJsonBool(rawDict, "confirm") == true || TryReadJsonBool(rawDict, "approved") == true;
        var explicitSpecPath = TryReadJsonString(rawDict, "specPath");
        var refPath = TryReadJsonString(rawDict, "imagePath")
            ?? TryReadJsonString(rawDict, "referenceImagePath")
            ?? TryReadJsonString(rawDict, "path")
            ?? I23dReferencePath;

        var modeToken = TryReadJsonString(rawDict, "mode");
        var mode = Enum.TryParse<ImageTo3dMode>(modeToken, ignoreCase: true, out var parsedMode)
            ? parsedMode
            : I23dMode;

        var kindToken = TryReadJsonString(rawDict, "assetKind");
        var assetKind = Enum.TryParse<ImageTo3dAssetKind>(kindToken, ignoreCase: true, out var parsedKind)
            ? parsedKind
            : I23dAssetKind;

        var qualityToken = TryReadJsonString(rawDict, "quality");
        var quality = Enum.TryParse<I23dQualityLevel>(qualityToken, ignoreCase: true, out var parsedQuality)
            ? parsedQuality
            : I23dQuality;

        var directMax = TryReadJsonBool(rawDict, "directImportTo3dsMax") ?? I23dDirectImportTo3dsMax;
        var exportTargetRaw = TryReadJsonString(rawDict, "exportTarget") ?? TryReadJsonString(rawDict, "targetStation");
        var exportTarget = directMax
            ? NodeType.Max3ds
            : (TryParseNodeTypeToken(exportTargetRaw) ?? MapContextToNodeType(station) ?? NodeType.Blender);

        var seedCount = Math.Clamp(TryReadJsonInt(rawDict, "seedCount") ?? I23dSeedCount, AppSettings.MinI23dSeedCount, AppSettings.MaxI23dSeedCountLimit);
        var seeds = new List<long>();
        var rawSeedList = TryReadJsonStringList(rawDict, "seeds");
        if (rawSeedList is { Count: > 0 })
        {
            foreach (var item in rawSeedList)
            {
                if (long.TryParse(item, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedSeed))
                {
                    seeds.Add(parsedSeed);
                }
            }
        }
        if (seeds.Count == 0)
        {
            for (var i = 0; i < seedCount; i++)
            {
                seeds.Add(1001L + i);
            }
        }

        var assetName = TryReadJsonString(rawDict, "assetName")
            ?? (string.IsNullOrWhiteSpace(refPath) ? "Generated_Object" : Path.GetFileNameWithoutExtension(refPath));

        var request = new ImageTo3dRequest
        {
            Task = TryReadJsonString(rawDict, "task") ?? $"Реконструкция 3D-объекта '{assetName}'",
            AssetName = assetName,
            ReferenceImagePath = refPath ?? string.Empty,
            ReferenceSourceKind = _i23dReferenceSourceKind,
            Mode = mode,
            AssetKind = assetKind,
            Quality = quality,
            Seeds = seeds,
            ExportTarget = exportTarget,
            DirectImportTo3dsMax = directMax,
            IncludeRig = TryReadJsonBool(rawDict, "includeRig") == true,
            IncludeUv = TryReadJsonBool(rawDict, "includeUv") ?? (mode is ImageTo3dMode.FullMeshAndPbr or ImageTo3dMode.TextureOnlyFromImage),
            IncludeTexture = TryReadJsonBool(rawDict, "includeTexture") ?? (mode is ImageTo3dMode.FullMeshAndPbr or ImageTo3dMode.TextureOnlyFromImage),
            IncludeVertexColor = TryReadJsonBool(rawDict, "includeVertexColor") ?? (mode == ImageTo3dMode.MeshWithVertexColor),
            LowVramMode = settings.I23dLowVramMode,
            CpuOffload = settings.I23dCpuOffload,
            TimeoutSeconds = settings.I23dTimeoutSeconds,
            UserNotes = TryReadJsonString(rawDict, "userNotes") ?? string.Empty
        };

        // Фаза 2 запускается ТОЛЬКО при явном confirm=true и существующей спеке
        if (confirmFlag && !string.IsNullOrWhiteSpace(explicitSpecPath) && File.Exists(explicitSpecPath))
        {
            var execRes = await _liveBridge.GenerateObjectFromImageAsync(
                request,
                settings,
                specPathToExecute: explicitSpecPath,
                confirmApproved: true,
                manifest: effectiveCtx.Manifest,
                postImportStation: exportTarget,
                jobDir: effectiveCtx.JobDirectory,
                log: _appendMainLog);

            if (!execRes.Ok)
            {
                LastCopilotError = $"[{stationLabel} Agent/generate_object_from_image] {execRes.Error}";
                _reportCliError(LastCopilotError);
                AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка generate_object_from_image: {execRes.Error}", station);
                return ($"[ОШИБКА generate_object_from_image]: {execRes.Error}", false);
            }

            PendingI23dSpecPath = string.Empty;
            PendingI23dSummary = string.Empty;
            var msg = $"[РЕЗУЛЬТАТ generate_object_from_image OK ({execRes.BackendUsed})]: {execRes.Summary} | Mesh={execRes.SelectedMeshPath}";
            RecordCreativeToolSuccess(station, "generate_object_from_image", msg);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] {msg}", station);
            return (msg, false);
        }

        // Фаза 1: только сборка плана i23d_spec.json (awaiting_confirmation) и остановка цикла до ответа пользователя
        var planRes = await _liveBridge.GenerateObjectFromImageAsync(
            request,
            settings,
            specPathToExecute: null,
            confirmApproved: false,
            manifest: effectiveCtx.Manifest,
            postImportStation: exportTarget,
            jobDir: effectiveCtx.JobDirectory,
            log: _appendMainLog);

        if (!planRes.Ok)
        {
            LastCopilotError = $"[{stationLabel} Agent/generate_object_from_image] {planRes.Error}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка плана generate_object_from_image: {planRes.Error}", station);
            return ($"[ОШИБКА generate_object_from_image]: {planRes.Error}", false);
        }

        PendingI23dSpecPath = planRes.SpecPath;
        PendingI23dSummary = $"{Path.GetFileName(planRes.SpecPath)} • {mode} • {quality} • seeds={seeds.Count}";
        var planMsg = $"[ПЛАН generate_object_from_image (awaiting_confirmation)]:\n{planRes.Summary}\nСпека: {planRes.SpecPath}\nОжидается подтверждение пользователя (кнопка «Подтвердить и запустить» выше поля ввода).";
        AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] {planMsg}", station);
        return (planMsg, true);
    }

    public async Task<(string Observation, bool StopLoop)> ExecuteAgentToolJsonAsync(
        CopilotContext station,
        string markdownOrJson,
        AppSettings? settingsOverride = null,
        int step = 1,
        int maxSteps = 1)
    {
        var req = TryParseAgentToolRequest(markdownOrJson)
            ?? ParseAgentToolJson(markdownOrJson.Trim());
        if (req is null)
        {
            return ("[ОШИБКА]: Не удалось распознать JSON-интент agent_tool.", false);
        }

        var settings = settingsOverride ?? _getSettings();
        var dummyAssistant = new CopilotChatMessage
        {
            Role = "assistant",
            Context = station,
            RawText = markdownOrJson,
            Segments = ParseMessageSegments(markdownOrJson, station)
        };

        return await ExecuteAgentToolAsync(station, req, step, maxSteps, settings, dummyAssistant);
    }

    public async Task<(string Observation, bool StopLoop)> ExecuteSolveBioTransitionToolAsync(
        string rawJson,
        CopilotContext station,
        AppSettings settings,
        int step = 1,
        int maxSteps = 1)
    {
        BioTransitionRequest? request;
        Dictionary<string, object?> rawDict;
        try
        {
            rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(rawJson) ?? [];
            request = JsonSerializer.Deserialize<BioTransitionRequest>(rawJson, BioSolverJsonOptions);
        }
        catch (Exception ex)
        {
            return ($"[ОШИБКА solve_bio_transition]: Некорректный JSON-контракт: {ex.Message}", false);
        }

        if (request is null)
        {
            return ("[ОШИБКА solve_bio_transition]: Пустой JSON-запрос solve_bio_transition.", false);
        }

        var effectiveStation = station;
        var stationOverrideRaw = TryReadJsonString(rawDict, "station");
        if (!string.IsNullOrWhiteSpace(stationOverrideRaw)
            && TryParseTargetContext(stationOverrideRaw, out var parsedStation))
        {
            effectiveStation = parsedStation;
        }

        NodeType? targetNode = effectiveStation switch
        {
            CopilotContext.DAZ => NodeType.DAZ,
            CopilotContext.Blender => NodeType.Blender,
            CopilotContext.Max3ds => NodeType.Max3ds,
            CopilotContext.Unreal => NodeType.Unreal,
            CopilotContext.Unity => NodeType.Unity,
            _ => null
        };

        var stationLabel = GetShortStationName(effectiveStation);
        if (targetNode is null)
        {
            return ($"[ОШИБКА solve_bio_transition]: Солвер поддерживается только на 5 активных станциях (DAZ, Blender, 3ds Max, Unreal UE5, Unity). Текущая станция: {stationLabel}. Выберите станцию или передайте эстафету через `request_hub_handoff`.", false);
        }

        var mappingPath = ResolveBoneMappingPath(settings, TryReadJsonString(rawDict, "bone_mapping_path") ?? TryReadJsonString(rawDict, "boneMappingPath"));
        if (string.IsNullOrWhiteSpace(mappingPath) || !File.Exists(mappingPath))
        {
            return ("[ОШИБКА solve_bio_transition]: Файл соответствия костей `bone_mapping.json` не найден.", false);
        }

        var targetArmature = TryReadJsonString(rawDict, "target")
            ?? TryReadJsonString(rawDict, "armature")
            ?? TryReadJsonString(rawDict, "armature_name")
            ?? TryReadJsonString(rawDict, "armatureName");
        var clearRange = TryReadJsonBool(rawDict, "clear_range")
            ?? TryReadJsonBool(rawDict, "clearRange")
            ?? true;
        var skeletonHint = ResolveSolveBioSkeletonHint(rawDict, effectiveStation, _getActiveManifest());

        if (settings.UnloadModelBeforeHeavy3DStep)
        {
            _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Проверка выгрузки VRAM перед solve_bio_transition...");
            await _localAiService.UnloadVramModelAsync(settings, _appendMainLog, CancellationToken.None);
        }

        var headlessCtx = targetNode.Value == NodeType.Blender
            ? BuildBlenderHeadlessContext(settings)
            : null;

        _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Захват иерархии позы (capture_scene_pose_hierarchy)...");
        var captureRes = await _liveBridge.CaptureScenePoseHierarchyAsync(
            targetNode.Value,
            settings,
            skeletonHint,
            targetArmature,
            CancellationToken.None,
            headlessCtx);

        if (!captureRes.Ok || captureRes.Hierarchy is null)
        {
            var errDetail = string.IsNullOrWhiteSpace(captureRes.Error) ? "Станция не вернула иерархию сцены." : captureRes.Error;
            LastCopilotError = $"[{stationLabel} Agent/solve_bio_transition/capture] {errDetail}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка захвата сцены для solve_bio_transition: {errDetail}", effectiveStation);
            return ($"[ОШИБКА solve_bio_transition / capture_scene_pose_hierarchy]: {errDetail}", false);
        }

        BakedAnimationTrack bakedTrack;
        try
        {
            var mappingDoc = _boneMappingService.LoadMapping(mappingPath);
            if (!string.IsNullOrWhiteSpace(request.Archetype)
                && (string.IsNullOrWhiteSpace(captureRes.Hierarchy.Archetype)
                    || string.Equals(captureRes.Hierarchy.Archetype, "humanoid", StringComparison.OrdinalIgnoreCase)))
            {
                captureRes.Hierarchy.Archetype = request.Archetype;
            }

            bakedTrack = _animationSolver.SolveTransition(request, captureRes.Hierarchy, targetHierarchy: null, mappingDoc);
            if (bakedTrack.Station != targetNode.Value)
            {
                bakedTrack = _animationSolver.ConvertTrackForStation(bakedTrack, targetNode.Value, mappingDoc, bakedTrack.SkeletonType);
            }
        }
        catch (Exception ex)
        {
            LastCopilotError = $"[{stationLabel} Agent/solve_bio_transition/solve] {ex.Message}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка расчёта solve_bio_transition: {ex.Message}", effectiveStation);
            return ($"[ОШИБКА solve_bio_transition / solver]: {ex.Message}", false);
        }

        var resolvedTargetName = !string.IsNullOrWhiteSpace(targetArmature)
            ? targetArmature
            : captureRes.Hierarchy.ArmatureName;

        _appendMainLog($"[{stationLabel} Agent {step}/{maxSteps}] Запекание {bakedTrack.Frames.Count} кадров ({bakedTrack.SolveTimeMs.ToString("F2", CultureInfo.InvariantCulture)} мс) в сцену...");
        var applyRes = await _liveBridge.ApplyBakedAnimationAsync(
            targetNode.Value,
            bakedTrack,
            settings,
            resolvedTargetName,
            clearRange,
            CancellationToken.None,
            headlessCtx);

        if (!applyRes.Ok)
        {
            var applyErr = string.IsNullOrWhiteSpace(applyRes.Error) ? "Станция отклонила apply_baked_animation." : applyRes.Error;
            LastCopilotError = $"[{stationLabel} Agent/solve_bio_transition/apply] {applyErr}";
            _reportCliError(LastCopilotError);
            AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] Ошибка запекания solve_bio_transition: {applyErr}", effectiveStation);
            return ($"[ОШИБКА solve_bio_transition / apply_baked_animation]: {applyErr}", false);
        }

        var frameCount = bakedTrack.Frames.Count;
        var boneCount = bakedTrack.Frames.SelectMany(f => f.Bones.Keys).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var socketCount = bakedTrack.Frames.SelectMany(f => f.Props.Keys).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var morphCount = bakedTrack.Frames.SelectMany(f => f.Morphs.Keys).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        var calibratedCount = bakedTrack.CalibratedBoneLengthsCm.Count;
        var solveMsText = bakedTrack.SolveTimeMs.ToString("F2", CultureInfo.InvariantCulture);

        var summaryLine =
            $"Станция={stationLabel} ({bakedTrack.SkeletonType}, scale={bakedTrack.UnitScaleFromCm.ToString("0.###", CultureInfo.InvariantCulture)}, {bakedTrack.RotationFormat}) | " +
            $"Кадров={frameCount} ({bakedTrack.StartFrame}..{bakedTrack.EndFrame} @ {bakedTrack.Fps} FPS) | " +
            $"Костей={boneCount} (откалибровано={calibratedCount}) | " +
            $"Сокетов={socketCount} | Морфов/JCM={morphCount} | Расчёт={solveMsText} мс";

        RecordCreativeToolSuccess(effectiveStation, "solve_bio_transition", summaryLine);
        AddSystemNote($"[{stationLabel} Agent {step}/{maxSteps}] solve_bio_transition OK: {summaryLine}", effectiveStation);
        YieldFocusIfEnabled();

        var warnLine = bakedTrack.Warnings.Count > 0
            ? $"\nПредупреждения солвера: {string.Join("; ", bakedTrack.Warnings)}"
            : string.Empty;
        var bridgeLine = string.IsNullOrWhiteSpace(applyRes.Output)
            ? string.Empty
            : $"\nОтвет моста: {applyRes.Output}";

        return ($"[РЕЗУЛЬТАТ solve_bio_transition OK]: {summaryLine}{warnLine}{bridgeLine}", false);
    }

    private static string? ResolveBoneMappingPath(AppSettings settings, string? explicitPath = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitPath) && File.Exists(explicitPath))
        {
            return explicitPath;
        }
        if (!string.IsNullOrWhiteSpace(settings.BoneMappingFilePath) && File.Exists(settings.BoneMappingFilePath))
        {
            return settings.BoneMappingFilePath;
        }

        var workspaceCandidate = Path.Combine(settings.WorkspaceRoot, "bone_mapping.json");
        if (File.Exists(workspaceCandidate))
        {
            return workspaceCandidate;
        }

        var baseCandidate = Path.Combine(AppContext.BaseDirectory, "bone_mapping.json");
        if (File.Exists(baseCandidate))
        {
            return baseCandidate;
        }

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "bone_mapping.json");
            if (File.Exists(candidate))
            {
                return candidate;
            }
            dir = dir.Parent;
        }

        return null;
    }

    private static SkeletonType ResolveSolveBioSkeletonHint(
        IReadOnlyDictionary<string, object?> rawDict,
        CopilotContext station,
        PipelineManifest? manifest)
    {
        var rawSkel = TryReadJsonString(rawDict, "skeleton")
            ?? TryReadJsonString(rawDict, "skeleton_type")
            ?? TryReadJsonString(rawDict, "skeletonType");
        if (!string.IsNullOrWhiteSpace(rawSkel))
        {
            if (Enum.TryParse<SkeletonType>(rawSkel.Trim(), ignoreCase: true, out var parsedEnum)
                && parsedEnum != SkeletonType.None)
            {
                return parsedEnum;
            }
            if (BoneMappingService.TryParseGenesisSkeleton(rawSkel, out var parsedGenesis))
            {
                return parsedGenesis;
            }
            var low = rawSkel.Trim().ToLowerInvariant();
            if (low.Contains("ue5") || low.Contains("unreal") || low.Contains("mannequin")) return SkeletonType.Ue5Mannequin;
            if (low.Contains("unity") || low.Contains("humanoid")) return SkeletonType.UnityHumanoid;
            if (low.Contains("inzoi")) return SkeletonType.InzoiBase;
        }

        if (station == CopilotContext.Unreal) return SkeletonType.Ue5Mannequin;
        if (station == CopilotContext.Unity) return SkeletonType.UnityHumanoid;

        if (manifest is not null)
        {
            if (manifest.CurrentSkeleton != SkeletonType.None) return manifest.CurrentSkeleton;
            if (manifest.TargetSkeleton != SkeletonType.None) return manifest.TargetSkeleton;
        }

        return SkeletonType.Genesis8Female;
    }

    public static (GenerativeTextureRequest Request, Dictionary<string, object?> RawFields) ParseGenerativeTextureRequest(
        string rawJson,
        string defaultOutputDir,
        string? defaultAssetName,
        AppSettings settings)
    {
        Dictionary<string, object?> rawDict;
        try
        {
            rawDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(rawJson) ?? [];
        }
        catch
        {
            rawDict = [];
        }

        var sizeOverride = TryReadJsonInt(rawDict, "size");
        var rawWidth = TryReadJsonInt(rawDict, "width") ?? sizeOverride ?? settings.LocalSdDefaultSize;
        var rawHeight = TryReadJsonInt(rawDict, "height") ?? sizeOverride ?? settings.LocalSdDefaultSize;

        var req = new GenerativeTextureRequest
        {
            Prompt = TryReadJsonString(rawDict, "prompt")
                ?? TryReadJsonString(rawDict, "query")
                ?? string.Empty,
            NegativePrompt = TryReadJsonString(rawDict, "negativePrompt")
                ?? TryReadJsonString(rawDict, "negative_prompt")
                ?? "blurry, watermark, text, logo, seams, border, vignette, shadow",
            AssetName = TryReadJsonString(rawDict, "assetName")
                ?? (string.IsNullOrWhiteSpace(defaultAssetName) ? "Generated_Material" : defaultAssetName),
            OutputDir = TryReadJsonString(rawDict, "outputDir")
                ?? defaultOutputDir,
            Width = AppSettings.NormalizeSdResolution(rawWidth),
            Height = AppSettings.NormalizeSdResolution(rawHeight),
            Steps = AppSettings.NormalizeSdSteps(TryReadJsonInt(rawDict, "steps") ?? settings.LocalSdSteps),
            CfgScale = TryReadJsonDouble(rawDict, "cfgScale") ?? 6.5,
            Seed = TryReadJsonLong(rawDict, "seed") ?? -1,
            SeamlessTiling = TryReadJsonBool(rawDict, "seamless") ?? TryReadJsonBool(rawDict, "seamlessTiling") ?? true,
            GeneratePbrMaps = TryReadJsonBool(rawDict, "generatePbrMaps") ?? true,
            MaterialHint = TryReadJsonString(rawDict, "materialHint")
                ?? TryReadJsonString(rawDict, "preset")
                ?? "fabric",
            BackendOverride = TryReadJsonString(rawDict, "backend"),
            SdBaseUrlOverride = TryReadJsonString(rawDict, "sdUrl") ?? TryReadJsonString(rawDict, "baseUrl"),
            CheckpointOrWorkflow = TryReadJsonString(rawDict, "checkpoint") ?? TryReadJsonString(rawDict, "checkpointOrWorkflow")
        };

        return (req, rawDict);
    }

    private static Dictionary<string, object?> ParseJsonObjectSafe(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson)) return [];
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, object?>>(rawJson) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static CopilotContext ResolveEffectiveStation(
        IReadOnlyDictionary<string, object?> dict,
        CopilotContext fallbackStation,
        params string[] keys)
    {
        var searchKeys = keys.Length > 0 ? keys : ["station", "targetStation"];
        foreach (var key in searchKeys)
        {
            var raw = TryReadJsonString(dict, key);
            if (!string.IsNullOrWhiteSpace(raw) && TryParseTargetContext(raw, out var parsed))
            {
                return parsed;
            }
        }
        return fallbackStation;
    }

    private static NodeType? TryParseNodeTypeToken(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        if (TryParseTargetContext(raw, out var ctx))
        {
            return MapContextToNodeType(ctx);
        }
        return Enum.TryParse<NodeType>(raw.Trim(), ignoreCase: true, out var parsed) && parsed != NodeType.LocalAI
            ? parsed
            : null;
    }

    private static PbrWorkflow? ParsePbrWorkflowToken(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        var norm = raw.Trim().ToLowerInvariant();
        if (norm.Contains("spec") || norm.Contains("gloss")) return PbrWorkflow.SpecGloss;
        if (norm.Contains("metal") || norm.Contains("rough")) return PbrWorkflow.MetalRough;
        return null;
    }

    private static List<string>? TryReadJsonStringList(IReadOnlyDictionary<string, object?> dict, string key)
    {
        if (!TryGetJsonValueCaseInsensitive(dict, key, out var raw) || raw is null) return null;
        if (raw is JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.Array)
            {
                return el.EnumerateArray()
                    .Select(item => item.ValueKind == JsonValueKind.String ? item.GetString() : item.ToString())
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Cast<string>()
                    .ToList();
            }
            if (el.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(el.GetString()))
            {
                return el.GetString()!
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToList();
            }
        }
        return null;
    }

    private static TargetTextureProfile ParseTargetTextureProfile(string? raw, TargetTextureProfile fallback)
    {
        if (string.IsNullOrWhiteSpace(raw)) return fallback;
        var norm = raw.Trim().ToLowerInvariant();
        if (norm is "ue5" or "inzoi" or "ue5_inzoi" or "ue5inzoi" or "modkit") return TargetTextureProfile.Ue5Inzoi;
        if (norm is "hdrp" or "unity_hdrp" or "unityhdrp") return TargetTextureProfile.UnityHdrp;
        if (norm is "urp" or "unity" or "unity_urp" or "unityurp") return TargetTextureProfile.UnityUrp;
        return fallback;
    }

    private static string? TryReadJsonString(IReadOnlyDictionary<string, object?> dict, string key)
    {
        if (!TryGetJsonValueCaseInsensitive(dict, key, out var raw) || raw is null) return null;
        if (raw is JsonElement el)
        {
            return el.ValueKind switch
            {
                JsonValueKind.String => el.GetString(),
                JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => el.ToString(),
                _ => null
            };
        }
        return raw.ToString();
    }

    private static bool? TryReadJsonBool(IReadOnlyDictionary<string, object?> dict, string key)
    {
        if (!TryGetJsonValueCaseInsensitive(dict, key, out var raw) || raw is null) return null;
        if (raw is bool b) return b;
        if (raw is JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.True) return true;
            if (el.ValueKind == JsonValueKind.False) return false;
            if (el.ValueKind == JsonValueKind.String && bool.TryParse(el.GetString(), out var parsed)) return parsed;
            return null;
        }
        return bool.TryParse(raw.ToString(), out var sParsed) ? sParsed : null;
    }

    private static int? TryReadJsonInt(IReadOnlyDictionary<string, object?> dict, string key)
    {
        if (!TryGetJsonValueCaseInsensitive(dict, key, out var raw) || raw is null) return null;
        if (raw is int i) return i;
        if (raw is long l) return (int)l;
        if (raw is JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.Number && el.TryGetInt32(out var parsed)) return parsed;
            if (el.ValueKind == JsonValueKind.String && int.TryParse(el.GetString(), out var strParsed)) return strParsed;
            return null;
        }
        return int.TryParse(raw.ToString(), out var p) ? p : null;
    }

    private static long? TryReadJsonLong(IReadOnlyDictionary<string, object?> dict, string key)
    {
        if (!TryGetJsonValueCaseInsensitive(dict, key, out var raw) || raw is null) return null;
        if (raw is long l) return l;
        if (raw is int i) return i;
        if (raw is JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.Number && el.TryGetInt64(out var parsed)) return parsed;
            if (el.ValueKind == JsonValueKind.String && long.TryParse(el.GetString(), out var strParsed)) return strParsed;
            return null;
        }
        return long.TryParse(raw.ToString(), out var p) ? p : null;
    }

    private static double? TryReadJsonDouble(IReadOnlyDictionary<string, object?> dict, string key)
    {
        if (!TryGetJsonValueCaseInsensitive(dict, key, out var raw) || raw is null) return null;
        if (raw is double d) return d;
        if (raw is JsonElement el)
        {
            if (el.ValueKind == JsonValueKind.Number && el.TryGetDouble(out var parsed)) return parsed;
            if (el.ValueKind == JsonValueKind.String && double.TryParse(el.GetString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var strParsed)) return strParsed;
            return null;
        }
        return double.TryParse(raw.ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var p) ? p : null;
    }

    private static bool TryGetJsonValueCaseInsensitive(IReadOnlyDictionary<string, object?> dict, string key, out object? value)
    {
        if (dict.TryGetValue(key, out value)) return true;
        foreach (var kv in dict)
        {
            if (string.Equals(kv.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                value = kv.Value;
                return true;
            }
        }
        value = null;
        return false;
    }

    public static string BuildAgentToolSignature(string tool, string rawJson)
    {
        var normalizedTool = (tool ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(rawJson))
        {
            return normalizedTool;
        }

        try
        {
            using var doc = JsonDocument.Parse(rawJson);
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                WriteCanonicalJsonElement(writer, doc.RootElement, isRootObject: true);
            }

            return $"{normalizedTool}|{System.Text.Encoding.UTF8.GetString(stream.ToArray())}";
        }
        catch
        {
            var normalizedRaw = Regex.Replace(rawJson.Trim(), @"\s+", " ");
            return $"{normalizedTool}|{normalizedRaw}";
        }
    }

    public static (string Signature, int RepeatCount, bool IsDuplicateLoop, bool ShouldBreakLoop) EvaluateConsecutiveToolCall(
        string tool,
        string rawJson,
        string? previousSignature,
        int previousRepeatCount)
    {
        var signature = BuildAgentToolSignature(tool, rawJson);
        if (!string.IsNullOrEmpty(signature) && string.Equals(signature, previousSignature, StringComparison.Ordinal))
        {
            var nextCount = previousRepeatCount + 1;
            return (signature, nextCount, IsDuplicateLoop: true, ShouldBreakLoop: nextCount >= 3);
        }

        return (signature, RepeatCount: 1, IsDuplicateLoop: false, ShouldBreakLoop: false);
    }

    private static void WriteCanonicalJsonElement(Utf8JsonWriter writer, JsonElement element, bool isRootObject = false)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                foreach (var prop in element.EnumerateObject().OrderBy(p => p.Name, StringComparer.Ordinal))
                {
                    if (isRootObject && string.Equals(prop.Name, "tool", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    writer.WritePropertyName(prop.Name);
                    WriteCanonicalJsonElement(writer, prop.Value);
                }
                writer.WriteEndObject();
                break;

            case JsonValueKind.Array:
                writer.WriteStartArray();
                foreach (var item in element.EnumerateArray())
                {
                    WriteCanonicalJsonElement(writer, item);
                }
                writer.WriteEndArray();
                break;

            case JsonValueKind.String:
                writer.WriteStringValue((element.GetString() ?? string.Empty).Trim());
                break;

            default:
                element.WriteTo(writer);
                break;
        }
    }

    private static AgentToolRequest? TryParseAgentToolRequest(string markdown)
    {
        var match = AgentToolFenceRegex().Match(markdown);
        if (match.Success)
        {
            return ParseAgentToolJson(match.Groups[1].Value.Trim());
        }

        foreach (Match codeMatch in CodeFenceRegex().Matches(markdown))
        {
            var lang = codeMatch.Groups[1].Value.Trim();
            if (!string.IsNullOrWhiteSpace(lang)
                && !lang.Equals("json", StringComparison.OrdinalIgnoreCase)
                && !lang.Equals("json5", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var candidate = ParseAgentToolJson(codeMatch.Groups[2].Value.Trim());
            if (candidate is not null
                && string.Equals(candidate.Tool, "solve_bio_transition", StringComparison.OrdinalIgnoreCase))
            {
                return candidate;
            }
        }

        return null;
    }

    private static AgentToolRequest? ParseAgentToolJson(string jsonText)
    {
        if (string.IsNullOrWhiteSpace(jsonText))
        {
            return null;
        }

        try
        {
            using var doc = JsonDocument.Parse(jsonText);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            var tool = root.TryGetProperty("tool", out var tProp) && tProp.ValueKind == JsonValueKind.String
                ? tProp.GetString() ?? string.Empty
                : string.Empty;

            if (string.IsNullOrWhiteSpace(tool) && root.TryGetProperty("action", out var aProp) && aProp.ValueKind == JsonValueKind.String)
            {
                var action = aProp.GetString()?.Trim() ?? string.Empty;
                if (string.Equals(action, "solve_bio_transition", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(action, "solve_bio", StringComparison.OrdinalIgnoreCase))
                {
                    tool = "solve_bio_transition";
                }
            }

            var query = root.TryGetProperty("query", out var qProp) && qProp.ValueKind == JsonValueKind.String
                ? qProp.GetString() ?? string.Empty
                : string.Empty;
            var code = root.TryGetProperty("code", out var cProp) && cProp.ValueKind == JsonValueKind.String
                ? cProp.GetString() ?? string.Empty
                : string.Empty;

            return string.IsNullOrWhiteSpace(tool) ? null : new AgentToolRequest(tool, query, code, jsonText);
        }
        catch
        {
            return null;
        }
    }

    private async Task ExecuteCodeBlockAsync(object? param)
    {
        if (param is not CopilotCodeBlock block || block.IsExecuting)
        {
            return;
        }

        block.IsExecuting = true;
        block.ExecutionOutput = "Отправка команды в Live Bridge (создание Undo)...";

        try
        {
            var settings = _getSettings();
            var res = await _liveBridge.ExecuteInLiveEditorAsync(
                block.TargetTool,
                block.Code,
                settings,
                CancellationToken.None,
                block.TargetTool == NodeType.Blender ? BuildBlenderHeadlessContext(settings) : null);

            block.ExecutionSucceeded = res.Ok;
            if (res.Ok)
            {
                block.ExecutionOutput = string.IsNullOrWhiteSpace(res.Output)
                    ? "Выполнено успешно (шаг Undo создан)."
                    : res.Output;
                _appendMainLog($"[LiveBridge/{block.TargetTool}] Скрипт выполнен успешно.");
                YieldFocusIfEnabled();
            }
            else
            {
                block.ExecutionOutput = $"Ошибка: {res.Error}";
                LastCopilotError = $"[LiveBridge/{block.TargetTool}] {res.Error}";
                _reportCliError(LastCopilotError);
                _appendMainLog($"[LiveBridge ERR] {res.Error}");
            }
        }
        catch (Exception ex)
        {
            block.ExecutionSucceeded = false;
            block.ExecutionOutput = $"Исключение: {ex.Message}";
            LastCopilotError = ex.ToString();
            _reportCliError(LastCopilotError);
        }
        finally
        {
            block.IsExecuting = false;
        }
    }

    private void YieldFocusIfEnabled()
    {
        if (_getSettings().AutoYieldTo3DEditor)
        {
            _yieldFocusTo3D?.Invoke();
        }
    }

    private void CopyCodeBlock(object? param)
    {
        if (param is not CopilotCodeBlock block || string.IsNullOrEmpty(block.Code))
        {
            return;
        }
        Clipboard.SetText(block.Code);
        _appendMainLog($"[Copilot] Код ({block.Language}) скопирован в буфер обмена.");
    }

    private async Task CheckLiveBridgesAsync()
    {
        var status = await _liveBridge.CheckStatusesAsync(_getSettings(), CancellationToken.None);
        BlenderOnline = status.BlenderOnline;
        MaxOnline = status.MaxOnline;
        DazWatchOnline = status.DazWatchOnline;
        UnrealOnline = status.UnrealOnline;
        UnityOnline = status.UnityOnline;

        var blenderBadge = !status.BlenderOnline
            ? "OFF"
            : status.BlenderDetail.Contains("Headless", StringComparison.OrdinalIgnoreCase)
                ? (status.BlenderDetail.Contains(":17346", StringComparison.OrdinalIgnoreCase) ? "Headless+Live" : "Headless")
                : "ON";

        BridgeStatusSummary =
            $"Blender: {blenderBadge} | " +
            $"Max: {(status.MaxOnline ? "ON" : "OFF")} | " +
            $"UE5: {(status.UnrealOnline ? "ON" : "OFF")} | " +
            $"Unity: {(status.UnityOnline ? "ON" : "OFF")} | " +
            $"DAZ: {(status.DazWatchOnline ? "Watch" : "Queue")}";
        _appendMainLog($"[LiveBridge] {BridgeStatusSummary}");
    }

    private async Task UnloadVramAsync()
    {
        await _localAiService.UnloadVramModelAsync(_getSettings(), _appendMainLog, CancellationToken.None);
    }

    public static List<CopilotSegment> ParseMessageSegments(string markdown, CopilotContext context)
    {
        var segments = new List<CopilotSegment>();
        if (string.IsNullOrEmpty(markdown))
        {
            return segments;
        }

        var matches = CodeFenceRegex().Matches(markdown);
        var cursor = 0;

        foreach (Match match in matches)
        {
            if (match.Index > cursor)
            {
                var plainBefore = markdown[cursor..match.Index].Trim();
                if (!string.IsNullOrWhiteSpace(plainBefore))
                {
                    segments.Add(new CopilotSegment { Text = plainBefore });
                }
            }

            var langRaw = match.Groups[1].Value.Trim();
            var codeBody = match.Groups[2].Value.Trim();
            if (!string.IsNullOrWhiteSpace(codeBody))
            {
                if (langRaw.Equals("agent_tool", StringComparison.OrdinalIgnoreCase))
                {
                    cursor = match.Index + match.Length;
                    continue;
                }

                var tool = InferTargetTool(langRaw, codeBody, context);
                segments.Add(new CopilotSegment
                {
                    CodeBlock = new CopilotCodeBlock
                    {
                        Language = string.IsNullOrWhiteSpace(langRaw) ? "code" : langRaw,
                        TargetTool = tool,
                        Code = codeBody
                    }
                });
            }

            cursor = match.Index + match.Length;
        }

        if (cursor < markdown.Length)
        {
            var tail = markdown[cursor..].Trim();
            if (!string.IsNullOrWhiteSpace(tail))
            {
                segments.Add(new CopilotSegment { Text = tail });
            }
        }

        if (segments.Count == 0)
        {
            segments.Add(new CopilotSegment { Text = markdown });
        }

        return segments;
    }

    private static NodeType InferTargetTool(string lang, string code, CopilotContext context)
    {
        var l = lang.ToLowerInvariant();
        if (l is "daz" or "dsa" or "js" or "javascript")
        {
            return NodeType.DAZ;
        }
        if (l is "pymxs" or "max" or "maxscript")
        {
            return NodeType.Max3ds;
        }
        if (l is "ue5" or "unreal")
        {
            return NodeType.Unreal;
        }
        if (l is "cs" or "csharp" or "unity")
        {
            return NodeType.Unity;
        }
        if (code.Contains("import unreal", StringComparison.OrdinalIgnoreCase) ||
            code.Contains("unreal.ScopedEditorTransaction", StringComparison.OrdinalIgnoreCase))
        {
            return NodeType.Unreal;
        }
        if (code.Contains("using UnityEditor", StringComparison.OrdinalIgnoreCase) ||
            code.Contains("using UnityEngine", StringComparison.OrdinalIgnoreCase))
        {
            return NodeType.Unity;
        }
        if (code.Contains("import pymxs", StringComparison.OrdinalIgnoreCase) ||
            code.Contains("pymxs.runtime", StringComparison.OrdinalIgnoreCase))
        {
            return NodeType.Max3ds;
        }
        if (code.Contains("import bpy", StringComparison.OrdinalIgnoreCase) ||
            code.Contains("bpy.", StringComparison.OrdinalIgnoreCase))
        {
            return NodeType.Blender;
        }
        if (code.Contains("DzFbx", StringComparison.OrdinalIgnoreCase) ||
            code.Contains("Scene.getPrimarySelection", StringComparison.OrdinalIgnoreCase) ||
            code.Contains("ContentMgr", StringComparison.OrdinalIgnoreCase))
        {
            return NodeType.DAZ;
        }

        return context switch
        {
            CopilotContext.Max3ds => NodeType.Max3ds,
            CopilotContext.DAZ => NodeType.DAZ,
            CopilotContext.Unreal => NodeType.Unreal,
            CopilotContext.Unity => NodeType.Unity,
            _ => NodeType.Blender
        };
    }

    [GeneratedRegex(@"```agent_tool\s*\r?\n([\s\S]*?)```", RegexOptions.Multiline)]
    private static partial Regex AgentToolFenceRegex();

    [GeneratedRegex(@"```([A-Za-z0-9_+-]*)\s*\r?\n([\s\S]*?)```", RegexOptions.Multiline)]
    private static partial Regex CodeFenceRegex();
}
```

### `Universal3DHub/Universal3DHub/Views/SettingsWindow.xaml` (406 строк)

```xml
<Window x:Class="Universal3DHub.Views.SettingsWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Настройки Universal 3D Hub"
        Width="780"
        Height="640"
        MinWidth="680"
        MinHeight="520"
        Background="{DynamicResource AppBgBrush}"
        TextElement.Foreground="{DynamicResource PrimaryTextBrush}"
        WindowStartupLocation="CenterOwner">
    <Grid Margin="16">
        <Grid.RowDefinitions>
            <RowDefinition Height="*" />
            <RowDefinition Height="Auto" />
        </Grid.RowDefinitions>

        <TabControl Grid.Row="0" Background="{DynamicResource CardBgBrush}" BorderBrush="{DynamicResource BorderBrushToken}">
            <!-- Вкладка 1: Программы, Тема и Workspace -->
            <TabItem Header="Программы и Workspace">
                <ScrollViewer VerticalScrollBarVisibility="Auto" Padding="14">
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="190" />
                            <ColumnDefinition Width="*" />
                            <ColumnDefinition Width="Auto" />
                        </Grid.ColumnDefinitions>
                        <Grid.RowDefinitions>
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                            <RowDefinition Height="Auto" />
                        </Grid.RowDefinitions>

                        <TextBlock Grid.Row="0" Grid.Column="0" Text="Тема интерфейса" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <ComboBox Grid.Row="0" Grid.Column="1"
                                  ItemsSource="{Binding AvailableThemes}"
                                  DisplayMemberPath="Label"
                                  SelectedValuePath="Mode"
                                  SelectedValue="{Binding EditableSettings.ThemeMode}"
                                  Margin="0,0,6,8" />

                        <CheckBox Grid.Row="1" Grid.Column="1" Grid.ColumnSpan="2"
                                  Content="Не перекрывать 3D-окно (уступать фокус после команд в Live Bridge)"
                                  IsChecked="{Binding EditableSettings.AutoYieldTo3DEditor}"
                                  Margin="0,0,0,10"
                                  ToolTip="После отправки команды в DAZ / Blender / 3ds Max / UE5 / Unity окно Хаба уступает передний план 3D-редактору и поднимается только при выборе Хаба." />

                        <TextBlock Grid.Row="2" Grid.Column="0" Text="Рабочая папка (Workspace)" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="2" Grid.Column="1" Text="{Binding EditableSettings.WorkspaceRoot}" Margin="0,0,6,8" />
                        <Button Grid.Row="2" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="WorkspaceRoot" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="3" Grid.Column="0" Text="Папка скриптов (Scripts)" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="3" Grid.Column="1" Text="{Binding EditableSettings.ScriptsDirectory}" Margin="0,0,6,8" />
                        <Button Grid.Row="3" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="ScriptsDirectory" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="4" Grid.Column="0" Text="Файл bone_mapping.json" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="4" Grid.Column="1" Text="{Binding EditableSettings.BoneMappingFilePath}" Margin="0,0,6,8" />
                        <Button Grid.Row="4" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="BoneMappingFilePath" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="5" Grid.Column="0" Text="DAZStudio.exe" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="5" Grid.Column="1" Text="{Binding EditableSettings.DazExePath}" Margin="0,0,6,8" />
                        <Button Grid.Row="5" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="DazExePath" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="6" Grid.Column="0" Text="Личная библиотека DAZ #1" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="6" Grid.Column="1" Text="{Binding EditableSettings.DazCustomLibrary1Dir}" Margin="0,0,6,8"
                                 ToolTip="Путь к вашей основной личной папке контента DAZ (например D:\DAZ_MyLibrary) — Агент ищет в ней мгновенно вместо обхода всех библиотек." />
                        <Button Grid.Row="6" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="DazCustomLibrary1Dir" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="7" Grid.Column="0" Text="Личная библиотека DAZ #2" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="7" Grid.Column="1" Text="{Binding EditableSettings.DazCustomLibrary2Dir}" Margin="0,0,6,8"
                                 ToolTip="Вторая личная папка контента DAZ (например D:\DAZ_CustomMorphs) для быстрого поиска .duf/.dsa." />
                        <Button Grid.Row="7" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="DazCustomLibrary2Dir" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="8" Grid.Column="0" Text="blender.exe" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="8" Grid.Column="1" Text="{Binding EditableSettings.BlenderExePath}" Margin="0,0,6,8" />
                        <Button Grid.Row="8" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="BlenderExePath" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="9" Grid.Column="0" Text="3dsmax.exe (GUI)" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="9" Grid.Column="1" Text="{Binding EditableSettings.MaxExePath}" Margin="0,0,6,8" />
                        <Button Grid.Row="9" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="MaxExePath" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="10" Grid.Column="0" Text="3dsmaxbatch.exe (CLI)" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="10" Grid.Column="1" Text="{Binding EditableSettings.MaxBatchExePath}" Margin="0,0,6,8" />
                        <Button Grid.Row="10" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="MaxBatchExePath" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="11" Grid.Column="0" Text="Проекты inZOI ModKit" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="11" Grid.Column="1" Text="{Binding EditableSettings.ModKitProjectsDir}" Margin="0,0,6,8" />
                        <Button Grid.Row="11" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="ModKitProjectsDir" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="12" Grid.Column="0" Text="Проекты Unreal Engine 5" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="12" Grid.Column="1" Text="{Binding EditableSettings.UnrealProjectsDir}" Margin="0,0,6,8" />
                        <Button Grid.Row="12" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="UnrealProjectsDir" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="13" Grid.Column="0" Text="Проекты Unity (Assets)" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="13" Grid.Column="1" Text="{Binding EditableSettings.UnityProjectsDir}" Margin="0,0,6,8" />
                        <Button Grid.Row="13" Grid.Column="2" Content="..." Command="{Binding BrowseFolderCommand}" CommandParameter="UnityProjectsDir" Margin="0,0,0,8" />

                        <TextBlock Grid.Row="14" Grid.Column="0" Text="material_maker.exe (опц.)" VerticalAlignment="Center" Margin="0,0,8,8" />
                        <TextBox Grid.Row="14" Grid.Column="1"
                                 Text="{Binding EditableSettings.MaterialMakerExePath}"
                                 Margin="0,0,6,8"
                                 ToolTip="Опционально: путь к material_maker.exe для процедурных PBR-материалов (.ptex). Отсутствие не блокирует работу хаба." />
                        <StackPanel Grid.Row="14" Grid.Column="2" Orientation="Horizontal" Margin="0,0,0,8">
                            <Button Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="MaterialMakerExePath" Margin="0,0,4,0" />
                            <Button Content="Автопоиск" Command="{Binding AutoDetectMaterialMakerCommand}" FontSize="11" Padding="8,3" ToolTip="Найти material_maker.exe в PATH и стандартных папках" />
                        </StackPanel>

                        <StackPanel Grid.Row="15" Grid.Column="0" Grid.ColumnSpan="3" Margin="0,8,0,0">
                            <TextBlock Text="Установка Live-мостов в 1 клик:" FontWeight="SemiBold" Margin="0,0,0,6" />
                            <WrapPanel Margin="0,0,0,6">
                                <Button Content="Установить аддон в Blender" Command="{Binding InstallBlenderAddonCommand}" FontSize="11" Padding="10,4" Margin="0,0,6,4" />
                                <Button Content="Установить UnityLiveBridge.cs" Command="{Binding InstallUnityBridgeCommand}" FontSize="11" Padding="10,4" Margin="0,0,6,4" />
                                <Button Content="Скопировать мост UE5 (.py)" Command="{Binding InstallUe5BridgeCommand}" FontSize="11" Padding="10,4" Margin="0,0,0,4" />
                            </WrapPanel>
                            <TextBlock Text="{Binding BridgeInstallResult}" FontSize="11" Foreground="{DynamicResource MutedTextBrush}" TextWrapping="Wrap" />
                        </StackPanel>
                    </Grid>
                </ScrollViewer>
            </TabItem>

            <!-- Вкладка 2: Эталонные меши Zoi и Риггинг -->
            <TabItem Header="Эталонные меши Zoi и Риггинг">
                <ScrollViewer VerticalScrollBarVisibility="Auto" Padding="14">
                    <StackPanel>
                        <TextBlock Text="Эталонные FBX Zoi для автоподгонки одежды и переноса весов (Этап 3)" FontWeight="SemiBold" Margin="0,0,0,10" />
                        <Grid Margin="0,0,0,16">
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="190" />
                                <ColumnDefinition Width="*" />
                                <ColumnDefinition Width="Auto" />
                            </Grid.ColumnDefinitions>
                            <Grid.RowDefinitions>
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                            </Grid.RowDefinitions>

                            <TextBlock Grid.Row="0" Grid.Column="0" Text="Женское тело Zoi (FBX)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="0" Grid.Column="1" Text="{Binding EditableSettings.ZoiFemaleBodyFbxPath}" Margin="0,0,6,8" />
                            <Button Grid.Row="0" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="ZoiFemaleBodyFbxPath" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="1" Grid.Column="0" Text="Мужское тело Zoi (FBX)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="1" Grid.Column="1" Text="{Binding EditableSettings.ZoiMaleBodyFbxPath}" Margin="0,0,6,8" />
                            <Button Grid.Row="1" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="ZoiMaleBodyFbxPath" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="2" Grid.Column="0" Text="Базовый скелет Zoi (FBX)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="2" Grid.Column="1" Text="{Binding EditableSettings.ZoiBaseSkeletonFbxPath}" Margin="0,0,6,8" />
                            <Button Grid.Row="2" Grid.Column="2" Content="..." Command="{Binding BrowseFileCommand}" CommandParameter="ZoiBaseSkeletonFbxPath" Margin="0,0,0,8" />
                        </Grid>

                        <TextBlock Text="Правила переноса костей и весов" FontWeight="SemiBold" Margin="0,0,0,10" />
                        <CheckBox Content="Принудительно сливать Twist в родителя (для простых моделей; иначе перенос 1:1)"
                                  IsChecked="{Binding EditableSettings.ForceMergeTwistToParent}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Сохранять грудные кости 1:1 (clavicle_pec_l/r; по умолчанию слияние в spine_05)"
                                  IsChecked="{Binding EditableSettings.PreservePectoralBones}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Сохранять анатомические меши при экспорте из DAZ (не скрывать genitalia/anatomical)"
                                  IsChecked="{Binding EditableSettings.ExportAnatomicalMeshes}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Экспортировать морфы из DAZ как Shape Keys (doMorphs = true)"
                                  IsChecked="{Binding EditableSettings.ExportMorphs}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Сохранять нестандартные пропорции и рост (без нормализации 0.944 для карликов/гигантов)"
                                  IsChecked="{Binding EditableSettings.PreserveCustomProportions}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Авто-конвертация текстур под выбранный движок (UE5 PBR / Unity URP / Unity HDRP)"
                                  IsChecked="{Binding EditableSettings.AutoConvertTexturesToUe5Pbr}"
                                  Margin="0,0,0,14" />

                        <Grid>
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="220" />
                                <ColumnDefinition Width="160" />
                            </Grid.ColumnDefinitions>
                            <Grid.RowDefinitions>
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                            </Grid.RowDefinitions>
                            <TextBlock Grid.Row="0" Grid.Column="0" Text="Целевой профиль текстур" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <ComboBox Grid.Row="0" Grid.Column="1"
                                      ItemsSource="{Binding AvailableTextureProfiles}"
                                      SelectedItem="{Binding EditableSettings.TextureProfile}"
                                      Margin="0,0,0,8"
                                      ToolTip="Ue5Inzoi: DirectX _N + _ORM | UnityHdrp: OpenGL _Normal + _MaskMap | UnityUrp: _Albedo + _Normal + _MetallicSmoothness" />

                            <TextBlock Grid.Row="1" Grid.Column="0" Text="Макс. влияний на вершину (UE5)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="1" Grid.Column="1" Text="{Binding EditableSettings.MaxBoneInfluencesPerVertex}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="2" Grid.Column="0" Text="Целевой FPS анимаций" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="2" Grid.Column="1" Text="{Binding EditableSettings.TargetAnimationFps}" Margin="0,0,0,8" />
                        </Grid>
                    </StackPanel>
                </ScrollViewer>
            </TabItem>

            <!-- Вкладка 3: Локальный ИИ и VRAM -->
            <TabItem Header="Локальный ИИ и VRAM">
                <ScrollViewer VerticalScrollBarVisibility="Auto" Padding="14">
                    <StackPanel>
                        <TextBlock Text="Быстрые пресеты AI-провайдеров (1 клик):" FontWeight="SemiBold" Margin="0,0,0,6" />
                        <WrapPanel Margin="0,0,0,12">
                            <Button Content="Agent Orchestrator (:5055)"
                                    Command="{Binding ApplyAiPresetCommand}"
                                    CommandParameter="agentorchestrator"
                                    Background="#0D9488"
                                    Foreground="#FFFFFF"
                                    BorderBrush="#0D9488"
                                    FontWeight="SemiBold"
                                    FontSize="11"
                                    Padding="10,5"
                                    Margin="0,0,6,6"
                                    ToolTip="Мульти-ролевой сервер Agent Orchestrator: http://127.0.0.1:5055/v1, agent-orchestrator-auto / vision, /v1/unload, таймаут 450 сек." />
                            <Button Content="LM Studio (:1234)"
                                    Command="{Binding ApplyAiPresetCommand}"
                                    CommandParameter="lmstudio"
                                    FontSize="11"
                                    Padding="10,5"
                                    Margin="0,0,6,6" />
                            <Button Content="Ollama (:11434)"
                                    Command="{Binding ApplyAiPresetCommand}"
                                    CommandParameter="ollama"
                                    FontSize="11"
                                    Padding="10,5"
                                    Margin="0,0,6,6" />
                            <Button Content="Strata (:8080)"
                                    Command="{Binding ApplyAiPresetCommand}"
                                    CommandParameter="strata"
                                    FontSize="11"
                                    Padding="10,5"
                                    Margin="0,0,6,6" />
                            <Button Content="OpenAI API"
                                    Command="{Binding ApplyAiPresetCommand}"
                                    CommandParameter="openai"
                                    FontSize="11"
                                    Padding="10,5"
                                    Margin="0,0,0,6" />
                        </WrapPanel>

                        <Grid Margin="0,0,0,12">
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="210" />
                                <ColumnDefinition Width="*" />
                            </Grid.ColumnDefinitions>
                            <Grid.RowDefinitions>
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                                <RowDefinition Height="Auto" />
                            </Grid.RowDefinitions>

                            <TextBlock Grid.Row="0" Grid.Column="0" Text="Base URL (OpenAI-compatible)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="0" Grid.Column="1"
                                     Text="{Binding EditableSettings.LocalAiBaseUrl}"
                                     Margin="0,0,0,8"
                                     ToolTip="Agent Orchestrator: http://127.0.0.1:5055/v1 | LM Studio: http://localhost:1234/v1 | Ollama: http://localhost:11434/v1 | Strata: http://127.0.0.1:8080/v1" />

                            <TextBlock Grid.Row="1" Grid.Column="0" Text="Текстовая модель (bpy/pymxs)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="1" Grid.Column="1"
                                     Text="{Binding EditableSettings.TextModelName}"
                                     Margin="0,0,0,8"
                                     ToolTip="Agent Orchestrator: agent-orchestrator-auto (3 роли) или agent-orchestrator-fast | Либо имя GGUF (qwen3.5-9B-super-coder, qwen4-35b-a3b)" />

                            <TextBlock Grid.Row="2" Grid.Column="0" Text="VLM модель (анализ рендеров)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="2" Grid.Column="1"
                                     Text="{Binding EditableSettings.VlmModelName}"
                                     Margin="0,0,0,8"
                                     ToolTip="Для Agent Orchestrator: agent-orchestrator-vision | Для LM Studio/Ollama: qwen2.5-vl-7b-instruct" />

                            <TextBlock Grid.Row="3" Grid.Column="0" Text="API Key (опционально)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="3" Grid.Column="1" Text="{Binding EditableSettings.LocalAiApiKey}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="4" Grid.Column="0" Text="Custom VRAM Unload URL" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="4" Grid.Column="1"
                                     Text="{Binding EditableSettings.CustomUnloadEndpointUrl}"
                                     Margin="0,0,0,8"
                                     ToolTip="Для Agent Orchestrator: http://127.0.0.1:5055/v1/unload (с автоматической передачей Bearer API Key, если указан)" />

                            <TextBlock Grid.Row="5" Grid.Column="0" Text="Таймаут запроса (сек.)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="5" Grid.Column="1"
                                     Text="{Binding EditableSettings.AiTimeoutSeconds}"
                                     Margin="0,0,0,8"
                                     ToolTip="Для Agent Orchestrator (agent-orchestrator-auto: 3 роли на 8 ГБ VRAM) рекомендуется 300–600 сек." />

                            <TextBlock Grid.Row="6" Grid.Column="0" Text="Повторов при сбое JSON" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="6" Grid.Column="1" Text="{Binding EditableSettings.MaxAiRetries}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="7" Grid.Column="0" Text="Blender Live Bridge Port" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="7" Grid.Column="1" Text="{Binding EditableSettings.BlenderLivePort}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="8" Grid.Column="0" Text="3ds Max Live Bridge Port" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="8" Grid.Column="1" Text="{Binding EditableSettings.MaxLivePort}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="9" Grid.Column="0" Text="Unreal UE5 Live Bridge Port" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="9" Grid.Column="1" Text="{Binding EditableSettings.UnrealLivePort}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="10" Grid.Column="0" Text="Unity Live Bridge Port" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="10" Grid.Column="1" Text="{Binding EditableSettings.UnityLivePort}" Margin="0,0,0,8" />

                            <TextBlock Grid.Row="11" Grid.Column="0" Text="Макс. шагов ИИ-агента (5–30)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="11" Grid.Column="1"
                                     Text="{Binding EditableSettings.MaxCopilotAgentSteps}"
                                     Margin="0,0,0,8"
                                     ToolTip="Количество автономных шагов agent_tool за один запрос в Копилоте (по умолчанию 14, диапазон 5–30)." />

                            <TextBlock Grid.Row="12" Grid.Column="0" Text="SD / Flux URL (A1111/ComfyUI)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="12" Grid.Column="1"
                                     Text="{Binding EditableSettings.LocalSdBaseUrl}"
                                     Margin="0,0,0,8"
                                     ToolTip="A1111/Forge: http://127.0.0.1:7860 | ComfyUI (SDXL/Flux): http://127.0.0.1:8188" />

                            <TextBlock Grid.Row="13" Grid.Column="0" Text="SD бэкенд (auto/a1111/comfyui)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="13" Grid.Column="1"
                                     Text="{Binding EditableSettings.LocalSdBackend}"
                                     Margin="0,0,0,8"
                                     ToolTip="auto (по порту :8188 -> ComfyUI, иначе A1111) | a1111 | comfyui" />

                            <TextBlock Grid.Row="14" Grid.Column="0" Text="Размер текстур SD (512–2048)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <TextBox Grid.Row="14" Grid.Column="1"
                                     Text="{Binding EditableSettings.LocalSdDefaultSize}"
                                     Margin="0,0,0,8"
                                     ToolTip="Размер стороны генерации в пикселях (512, 1024 или 2048 — степень двойки)." />

                            <TextBlock Grid.Row="15" Grid.Column="0" Text="ComfyUI пресет (Image→3D)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <Grid Grid.Row="15" Grid.Column="1" Margin="0,0,0,8">
                                <Grid.ColumnDefinitions>
                                    <ColumnDefinition Width="*" />
                                    <ColumnDefinition Width="Auto" />
                                </Grid.ColumnDefinitions>
                                <ComboBox Grid.Column="0"
                                          ItemsSource="{Binding AvailableComfyUiWorkflowPresets}"
                                          SelectedItem="{Binding EditableSettings.ComfyUiWorkflowPreset}"
                                          Margin="0,0,6,0"
                                          ToolTip="JSON-граф ComfyUI из папки Scripts/comfyui_*.json (подставляется в --workflow)." />
                                <Button Grid.Column="1"
                                        Content="Обновить"
                                        Command="{Binding RefreshComfyUiPresetsCommand}"
                                        Padding="10,3"
                                        ToolTip="Пересканировать файлы Scripts/comfyui_*.json" />
                            </Grid>

                            <TextBlock Grid.Row="16" Grid.Column="0" Text="ComfyUI 3D-модель (.safetensors)" VerticalAlignment="Center" Margin="0,0,8,8" />
                            <ComboBox Grid.Row="16" Grid.Column="1"
                                      ItemsSource="{Binding AvailableComfyUiModels}"
                                      Text="{Binding EditableSettings.ComfyUiModelName, UpdateSourceTrigger=PropertyChanged}"
                                      IsEditable="True"
                                      Margin="0,0,0,8"
                                      ToolTip="Имя файла весов 3D-модели для подстановки в __MODEL__ (передаётся в --model). Можно ввести своё значение." />
                        </Grid>

                        <CheckBox Content="Использовать agent-orchestrator-fast в интерактивном чате 3D-Копилота (быстрые шаги без 3-ролевого ожидания)"
                                  IsChecked="{Binding EditableSettings.UseAgentOrchestratorFastForCopilot}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Использовать Blender headless (--background) как основной исполнитель (DAZ — только ассеты и экспорт)"
                                  IsChecked="{Binding EditableSettings.PreferBlenderHeadless}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Выгружать ИИ-модель из VRAM перед запуском тяжелых 3D-шагов (Blender / Max / ModKit / UE5 / Unity)"
                                  IsChecked="{Binding EditableSettings.UnloadModelBeforeHeavy3DStep}"
                                  Margin="0,0,0,8" />
                        <CheckBox Content="Выгружать ИИ-модель из VRAM перед генерацией текстур SD / Flux (защита 8 ГБ VRAM)"
                                  IsChecked="{Binding EditableSettings.UnloadAiBeforeSdGeneration}"
                                  Margin="0,0,0,14" />

                        <StackPanel Orientation="Horizontal">
                            <Button Content="Проверить подключение ИИ" Command="{Binding TestAiConnectionCommand}" Margin="0,0,10,0" />
                            <TextBlock Text="{Binding AiTestResult}" VerticalAlignment="Center" Foreground="{DynamicResource BodyTextBrush}" TextWrapping="Wrap" />
                        </StackPanel>
                    </StackPanel>
                </ScrollViewer>
            </TabItem>
        </TabControl>

        <!-- Кнопки диалога -->
        <StackPanel Grid.Row="1" Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,12,0,0">
            <Button Content="Отмена" IsCancel="True" Margin="0,0,8,0" />
            <Button Content="Сохранить" IsDefault="True" Click="OnSaveClick" Background="#2563EB" Foreground="#FFFFFF" BorderBrush="#2563EB" FontWeight="SemiBold" />
        </StackPanel>
    </Grid>
</Window>
```

### `Scripts/material_maker_worker.py` (375 строк)

```python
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
import os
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
```

### `Scripts/material_maker_presets/leather.ptex` (187 строк)

```text
{
  "connections": [
    {
      "from": "pattern_base",
      "from_port": 0,
      "to": "colorize_albedo",
      "to_port": 0
    },
    {
      "from": "colorize_albedo",
      "from_port": 0,
      "to": "Material",
      "to_port": 0
    },
    {
      "from": "pattern_base",
      "from_port": 0,
      "to": "normal_from_height",
      "to_port": 0
    },
    {
      "from": "normal_from_height",
      "from_port": 0,
      "to": "Material",
      "to_port": 4
    },
    {
      "from": "roughness_uniform",
      "from_port": 0,
      "to": "Material",
      "to_port": 2
    },
    {
      "from": "metallic_uniform",
      "from_port": 0,
      "to": "Material",
      "to_port": 1
    },
    {
      "from": "pattern_base",
      "from_port": 0,
      "to": "Material",
      "to_port": 6
    }
  ],
  "label": "Leather",
  "longdesc": "Base PBR leather preset with cellular grain and subtle sheen.",
  "name": "leather",
  "node_position": {
    "x": 0,
    "y": 0
  },
  "nodes": [
    {
      "name": "Material",
      "node_position": {
        "x": 380,
        "y": 0
      },
      "parameters": {
        "albedo_color": {
          "type": "Color",
          "r": 0.16,
          "g": 0.09,
          "b": 0.05,
          "a": 1.0
        },
        "albedo_tex": null,
        "ao": 1.0,
        "depth_scale": 0.5,
        "emission_energy": 0.0,
        "flags_transparent": false,
        "metallic": 0.0,
        "normal": 0.65,
        "roughness": 0.58,
        "size": 11,
        "sss": 0.0
      },
      "seed": 101,
      "type": "material"
    },
    {
      "name": "pattern_base",
      "node_position": {
        "x": -220,
        "y": -40
      },
      "parameters": {
        "intensity": 0.9,
        "randomness": 0.85,
        "scale_x": 16,
        "scale_y": 16,
        "stretch_x": 1.0,
        "stretch_y": 1.0
      },
      "seed": 101,
      "type": "voronoi"
    },
    {
      "name": "colorize_albedo",
      "node_position": {
        "x": 80,
        "y": -140
      },
      "parameters": {
        "gradient": {
          "interpolation": 1,
          "points": [
            {
              "a": 1.0,
              "b": 0.05,
              "g": 0.09,
              "pos": 0.0,
              "r": 0.16
            },
            {
              "a": 1.0,
              "b": 0.11,
              "g": 0.19,
              "pos": 1.0,
              "r": 0.31
            }
          ],
          "type": "Gradient"
        }
      },
      "seed": 101,
      "type": "colorize"
    },
    {
      "name": "normal_from_height",
      "node_position": {
        "x": 80,
        "y": 40
      },
      "parameters": {
        "buffer": 1,
        "param2": 0,
        "size": 10,
        "strength": 0.65
      },
      "seed": 101,
      "type": "normal_map2"
    },
    {
      "name": "roughness_uniform",
      "node_position": {
        "x": 80,
        "y": 180
      },
      "parameters": {
        "value": 0.58
      },
      "seed": 101,
      "type": "uniform_greyscale"
    },
    {
      "name": "metallic_uniform",
      "node_position": {
        "x": 80,
        "y": 260
      },
      "parameters": {
        "value": 0.0
      },
      "seed": 101,
      "type": "uniform_greyscale"
    }
  ],
  "parameters": {
    "albedo_color": {
      "type": "Color",
      "r": 0.16,
      "g": 0.09,
      "b": 0.05,
      "a": 1.0
    },
    "roughness": 0.58,
    "metallic": 0.0,
    "normal_strength": 0.65,
    "scale": 16.0,
    "opacity": 1.0,
    "seed": 101
  },
  "shortdesc": "Procedural pebbled leather",
  "type": "graph"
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