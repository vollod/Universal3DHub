# Пакет задачи T-132

Репозиторий: https://github.com/vollod/Universal-3D-Hub

Коммит базы: unknown


## Состояние обмена

```json
{
  "schema": 1,
  "stage": "ComfyUI Presets, UE5 LevelSequence, Material Maker Agent & Audit Cleanup (T-132..T-138)",
  "task": "T-133",
  "turn": "agent",
  "base": "9ba19d2",
  "round": 33,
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
      "status": "pending",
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
      "status": "pending",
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
      "status": "pending",
      "files": [
        "Universal3DHub/Universal3DHub/Models/AppSettings.cs",
        "Universal3DHub/Universal3DHub/ViewModels/SettingsViewModel.cs",
        "Universal3DHub/Universal3DHub/Services/MaterialMakerService.cs",
        "Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs",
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
  "comment": "T-132 complete: added --model and Scripts/ preset resolution in Scripts/i23d_worker.py, replaced model in node 10 with __MODEL__ in comfyui_image_to_3d_workflow.json, added comfyui_hy3d_quality.json and lightweight comfyui_hy3d_fast.json. Verified py_compile, JSON/links, token substitution, and dry-run CLI. Ready for T-133."
}
```


## Задача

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



## Исходники


### `Scripts/i23d_worker.py` (628 строк)

```python
#!/usr/bin/env python3
"""CLI-воркер пакетной генерации 3D-ассетов по фото/скриншоту (Фаза 3, T-125).

Использование:
    python Scripts/i23d_worker.py --spec path/to/i23d_spec.json [--report path/to/i23d_report.json]
                                  [--comfy-url http://127.0.0.1:8188]
                                  [--gradio-url http://127.0.0.1:7861]
                                  [--workflow comfyui_image_to_3d_workflow.json]
                                  [--model hunyuan3d-dit-v2-0-fp16.safetensors]
                                  [--timeout 1800] [--dry-run]

Принципы:
- Только stdlib Python 3 (без жёстких зависимостей от тяжёлых ML-пакетов в оркестраторе).
- Строго двухфазная дисциплина: отказывается запускать генерацию, если spec.status != "approved"
  (кроме режима --dry-run).
- Облачный бэкенд запрещён, если spec.allowCloudBackend != true.
- Пакетный прогон ВСЕХ seeds за один запуск воркера (без пинг-понга с LLM в VRAM).
- Эмитит JSON-строки heartbeat/progress в stdout и всегда записывает i23d_report.json.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import mimetypes
import sys
import time
import urllib.error
import urllib.parse
import urllib.request
from datetime import datetime, timezone
from pathlib import Path
from typing import Any

DEFAULT_COMFYUI_WORKFLOW = "comfyui_image_to_3d_workflow.json"
DEFAULT_COMFYUI_MODEL = "hunyuan3d-dit-v2-0-fp16.safetensors"


def resolve_workflow_path(raw_workflow: str, scripts_dir: Path | None = None) -> Path:
    base_dir = scripts_dir or Path(__file__).resolve().parent
    candidate_str = (raw_workflow or "").strip() or DEFAULT_COMFYUI_WORKFLOW
    candidate = Path(candidate_str)
    if candidate.is_file():
        return candidate.resolve()
    in_scripts = base_dir / candidate_str
    if in_scripts.is_file():
        return in_scripts.resolve()
    if not candidate_str.lower().endswith(".json"):
        in_scripts_json = base_dir / f"{candidate_str}.json"
        if in_scripts_json.is_file():
            return in_scripts_json.resolve()
    if not candidate.is_absolute():
        return in_scripts.resolve()
    return candidate.resolve()


def resolve_effective_model(raw_model: str | None) -> str:
    cleaned = (raw_model or "").strip()
    return cleaned if cleaned else DEFAULT_COMFYUI_MODEL


def utc_now_iso() -> str:
    return datetime.now(timezone.utc).isoformat()


def emit_progress(phase: str, percent: float, message: str, seed: int | None = None) -> None:
    payload: dict[str, Any] = {
        "type": "progress",
        "phase": phase,
        "progress": round(max(0.0, min(100.0, percent)), 1),
        "message": message,
        "timestampUtc": utc_now_iso(),
    }
    if seed is not None:
        payload["seed"] = seed
    print(json.dumps(payload, ensure_ascii=False), flush=True)


def compute_sha256(path: Path) -> str:
    if not path.is_file():
        return ""
    h = hashlib.sha256()
    with path.open("rb") as fh:
        for chunk in iter(lambda: fh.read(65536), b""):
            h.update(chunk)
    return h.hexdigest()


def write_json(path: Path, data: dict[str, Any]) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding="utf-8")


def http_get_json(url: str, timeout: float = 5.0) -> tuple[bool, Any, str]:
    req = urllib.request.Request(url, headers={"Accept": "application/json", "User-Agent": "Universal3DHub-i23d"})
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            raw = resp.read().decode("utf-8", errors="replace")
            return True, json.loads(raw) if raw.strip() else {}, ""
    except urllib.error.HTTPError as exc:
        return False, None, f"HTTP {exc.code}: {exc.reason}"
    except Exception as exc:  # noqa: BLE001
        return False, None, str(exc)


def http_post_json(url: str, body: dict[str, Any], timeout: float = 30.0) -> tuple[bool, Any, str]:
    data = json.dumps(body).encode("utf-8")
    req = urllib.request.Request(
        url,
        data=data,
        method="POST",
        headers={"Content-Type": "application/json", "Accept": "application/json", "User-Agent": "Universal3DHub-i23d"},
    )
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            raw = resp.read().decode("utf-8", errors="replace")
            return True, json.loads(raw) if raw.strip() else {}, ""
    except urllib.error.HTTPError as exc:
        detail = ""
        try:
            detail = exc.read().decode("utf-8", errors="replace")[:400]
        except Exception:  # noqa: BLE001
            pass
        return False, None, f"HTTP {exc.code}: {exc.reason} {detail}".strip()
    except Exception as exc:  # noqa: BLE001
        return False, None, str(exc)


def upload_image_comfyui(base_url: str, image_path: Path, timeout: float = 30.0) -> tuple[bool, str, str]:
    boundary = f"----U3DHBoundary{int(time.time() * 1000)}"
    mime_type = mimetypes.guess_type(str(image_path))[0] or "image/png"
    file_bytes = image_path.read_bytes()

    parts = [
        f"--{boundary}\r\n".encode("utf-8"),
        f'Content-Disposition: form-data; name="image"; filename="{image_path.name}"\r\n'.encode("utf-8"),
        f"Content-Type: {mime_type}\r\n\r\n".encode("utf-8"),
        file_bytes,
        b"\r\n",
        f"--{boundary}\r\n".encode("utf-8"),
        b'Content-Disposition: form-data; name="overwrite"\r\n\r\ntrue\r\n',
        f"--{boundary}--\r\n".encode("utf-8"),
    ]
    payload = b"".join(parts)
    url = base_url.rstrip("/") + "/upload/image"
    req = urllib.request.Request(
        url,
        data=payload,
        method="POST",
        headers={"Content-Type": f"multipart/form-data; boundary={boundary}", "User-Agent": "Universal3DHub-i23d"},
    )
    try:
        with urllib.request.urlopen(req, timeout=timeout) as resp:
            data = json.loads(resp.read().decode("utf-8", errors="replace"))
            name = data.get("name") or image_path.name
            subfolder = data.get("subfolder") or ""
            return True, f"{subfolder}/{name}".lstrip("/"), ""
    except Exception as exc:  # noqa: BLE001
        return False, "", str(exc)


def substitute_workflow_tokens(obj: Any, tokens: dict[str, Any]) -> Any:
    if isinstance(obj, dict):
        return {k: substitute_workflow_tokens(v, tokens) for k, v in obj.items() if k != "_meta"}
    if isinstance(obj, list):
        return [substitute_workflow_tokens(v, tokens) for v in obj]
    if isinstance(obj, str) and obj in tokens:
        return tokens[obj]
    return obj


def download_comfy_file(base_url: str, filename: str, subfolder: str, file_type: str, target_path: Path, timeout: float = 60.0) -> bool:
    query = urllib.parse.urlencode({"filename": filename, "subfolder": subfolder, "type": file_type})
    url = f"{base_url.rstrip('/')}/view?{query}"
    try:
        with urllib.request.urlopen(url, timeout=timeout) as resp:
            target_path.parent.mkdir(parents=True, exist_ok=True)
            target_path.write_bytes(resp.read())
            return True
    except Exception:  # noqa: BLE001
        return False


def resolve_effective_seeds(spec: dict[str, Any]) -> list[int]:
    for comp in spec.get("components") or []:
        if str(comp.get("part", "")).lower() == "mesh" and comp.get("enabled", True):
            comp_seeds = comp.get("seeds") or []
            if comp_seeds:
                return [int(s) for s in comp_seeds]
    raw = spec.get("seeds") or []
    if raw:
        return [int(s) for s in raw]
    return [101, 202, 303] if str(spec.get("quality", "draft")).lower() == "best" else [101]


def resolve_rig_source(spec: dict[str, Any]) -> str:
    for comp in spec.get("components") or []:
        if str(comp.get("part", "")).lower() == "rig":
            if not comp.get("enabled", False):
                return "not_required"
            return str(comp.get("source") or "blender_rigging")
    return "not_required"


def build_provenance(
    spec: dict[str, Any],
    backend_kind: str,
    model_name: str,
    model_license: str,
    selected_seed: int,
    ref_sha256: str,
    notes: str = "",
) -> dict[str, Any]:
    ref = spec.get("reference") or {}
    return {
        "backendModel": model_name,
        "backendKind": backend_kind,
        "license": model_license,
        "seed": int(selected_seed),
        "referenceImagePath": str(ref.get("imagePath") or ""),
        "referenceSha256": ref_sha256,
        "generatedAtUtc": utc_now_iso(),
        "quality": str(spec.get("quality") or "draft").lower(),
        "mode": str(spec.get("mode") or "FullMeshAndPbr"),
        "assetKind": str(spec.get("assetKind") or "StaticProp"),
        "exportTarget": str(spec.get("exportTarget") or "Blender"),
        "isStaticPropOutput": True,
        "rigSource": resolve_rig_source(spec),
        "notes": notes,
    }


def make_base_report(spec: dict[str, Any]) -> dict[str, Any]:
    return {
        "schemaVersion": 1,
        "specId": str(spec.get("specId") or ""),
        "jobId": str(spec.get("jobId") or ""),
        "ok": False,
        "error": "",
        "backendUsed": "",
        "modelName": "",
        "modelLicense": "",
        "quality": str(spec.get("quality") or "draft").lower(),
        "selectedSeed": None,
        "selectedMeshPath": "",
        "candidates": [],
        "generatedTextures": {},
        "warnings": [],
        "totalElapsedSeconds": 0.0,
        "completedAtUtc": utc_now_iso(),
        "provenance": None,
    }


def validate_spec_for_execution(spec: dict[str, Any], dry_run: bool) -> list[str]:
    errs: list[str] = []
    status = str(spec.get("status") or "").lower()
    if not dry_run and status != "approved":
        errs.append(
            f"Спека имеет статус '{status}', ожидается 'approved'. Подтвердите план перед запуском воркера."
        )
    backend = str(spec.get("backend") or "auto").lower()
    if backend == "cloud_api" and not bool(spec.get("allowCloudBackend", False)):
        errs.append("Облачный бэкенд запрещён без явного разрешения (allowCloudBackend = true).")

    for comp in spec.get("components") or []:
        if str(comp.get("part", "")).lower() == "rig" and comp.get("enabled", False):
            src = str(comp.get("source") or "").strip().lower()
            if src == "i23d_worker":
                errs.append(
                    "Воркер image-to-3D не создаёт риг напрямую: укажите честный источник для rig (blender_rigging / fit_clothing_layers)."
                )
    return errs


def run_comfyui_batch(
    spec: dict[str, Any],
    base_url: str,
    workflow_path: Path,
    output_dir: Path,
    seeds: list[int],
    ref_path: Path,
    deadline: float,
    model_name: str = DEFAULT_COMFYUI_MODEL,
) -> tuple[bool, list[dict[str, Any]], dict[str, str], list[str], str]:
    warnings: list[str] = []
    if not workflow_path.is_file():
        return False, [], {}, warnings, f"Не найден workflow ComfyUI: {workflow_path}"

    raw_workflow = json.loads(workflow_path.read_text(encoding="utf-8"))
    ok_up, uploaded_name, err_up = upload_image_comfyui(base_url, ref_path)
    if not ok_up:
        return False, [], {}, warnings, f"Не удалось загрузить референс в ComfyUI: {err_up}"

    asset_slug = "".join(ch if ch.isalnum() or ch in ("_", "-") else "_" for ch in str(spec.get("assetName") or "Asset"))
    quality = str(spec.get("quality") or "draft").lower()
    low_vram = bool(spec.get("lowVramMode", True))
    cpu_offload = bool(spec.get("cpuOffload", True))
    effective_model = resolve_effective_model(model_name)

    candidates: list[dict[str, Any]] = []
    generated_textures: dict[str, str] = {}

    for idx, seed in enumerate(seeds):
        remaining = deadline - time.monotonic()
        if remaining <= 0:
            warnings.append(f"Таймаут достигнут перед seed={seed}.")
            break

        seed_start = time.monotonic()
        pct = 10.0 + (idx / max(1, len(seeds))) * 80.0
        emit_progress("comfyui_seed", pct, f"ComfyUI генерация seed={seed} ({idx + 1}/{len(seeds)})", seed=seed)

        prompt_graph = substitute_workflow_tokens(
            raw_workflow,
            {
                "__IMAGE__": uploaded_name,
                "__SEED__": int(seed),
                "__MODEL__": effective_model,
                "__QUALITY__": quality,
                "__LOW_VRAM__": low_vram,
                "__CPU_OFFLOAD__": cpu_offload,
                "__OUTPUT_PREFIX__": f"{asset_slug}_s{seed}",
            },
        )
        ok_p, p_resp, err_p = http_post_json(f"{base_url.rstrip('/')}/prompt", {"prompt": prompt_graph})
        if not ok_p or not isinstance(p_resp, dict) or "prompt_id" not in p_resp:
            warnings.append(f"ComfyUI /prompt ошибка для seed={seed}: {err_p or p_resp}")
            continue

        prompt_id = str(p_resp["prompt_id"])
        hist_outputs: dict[str, Any] | None = None
        while time.monotonic() < deadline:
            ok_h, h_resp, _ = http_get_json(f"{base_url.rstrip('/')}/history/{prompt_id}", timeout=10.0)
            if ok_h and isinstance(h_resp, dict) and prompt_id in h_resp:
                entry = h_resp[prompt_id] or {}
                hist_outputs = entry.get("outputs") or {}
                break
            emit_progress("comfyui_wait", pct + 2.0, f"Ожидание ComfyUI prompt_id={prompt_id}", seed=seed)
            time.sleep(2.0)

        if hist_outputs is None:
            warnings.append(f"Таймаут ожидания ComfyUI для seed={seed} (prompt_id={prompt_id}).")
            continue

        seed_dir = output_dir / f"seed_{seed}"
        seed_dir.mkdir(parents=True, exist_ok=True)
        mesh_path = ""
        previews: list[str] = []

        for _node_id, node_out in hist_outputs.items():
            if not isinstance(node_out, dict):
                continue
            for item in node_out.get("meshes") or node_out.get("files") or []:
                fname = str(item.get("filename") or "")
                if not fname:
                    continue
                target = seed_dir / fname
                if download_comfy_file(base_url, fname, str(item.get("subfolder") or ""), str(item.get("type") or "output"), target):
                    if not mesh_path and target.suffix.lower() in (".glb", ".obj", ".fbx", ".gltf"):
                        mesh_path = str(target)
            for item in node_out.get("images") or []:
                fname = str(item.get("filename") or "")
                if not fname:
                    continue
                target = seed_dir / fname
                if download_comfy_file(base_url, fname, str(item.get("subfolder") or ""), str(item.get("type") or "output"), target):
                    previews.append(str(target))
                    lower = fname.lower()
                    if ("_d." in lower or "albedo" in lower or "diffuse" in lower) and "D" not in generated_textures:
                        generated_textures["D"] = str(target)

        candidates.append(
            {
                "seed": int(seed),
                "meshPath": mesh_path,
                "previewImages": previews,
                "triangleCount": 0,
                "vertexCount": 0,
                "hasVertexColors": str(spec.get("mode", "")).lower() == "meshwithvertexcolor",
                "hasUv": bool(mesh_path),
                "qaScore": round(1.0 if mesh_path else 0.0, 3),
                "elapsedSeconds": round(time.monotonic() - seed_start, 2),
                "notes": f"prompt_id={prompt_id}" if mesh_path else "Меш не найден в ответах ComfyUI.",
            }
        )

    ok_any = any(c.get("meshPath") for c in candidates)
    err_msg = "" if ok_any else "ComfyUI не вернул ни одного готового 3D-файла (.glb/.obj/.fbx)."
    return ok_any, candidates, generated_textures, warnings, err_msg


def run_gradio_batch(
    spec: dict[str, Any],
    base_url: str,
    seeds: list[int],
    deadline: float,
) -> tuple[bool, list[dict[str, Any]], dict[str, str], list[str], str]:
    warnings: list[str] = []
    ok_cfg, cfg_data, err_cfg = http_get_json(f"{base_url.rstrip('/')}/config", timeout=5.0)
    if not ok_cfg:
        return False, [], {}, warnings, f"Gradio/Pinokio недоступен ({base_url}): {err_cfg}"

    api_hint = ""
    if isinstance(cfg_data, dict):
        api_hint = str(cfg_data.get("title") or cfg_data.get("version") or "gradio")

    # Проверяем наличие endpoints, не выдумывая несовместимую схему запроса.
    warnings.append(
        f"Обнаружен локальный Gradio/Pinokio ({api_hint}), но адаптер конкретного API-метода "
        f"требует настройки под выбранный workflow (seeds={seeds}, remaining={int(max(0, deadline - time.monotonic()))}s)."
    )
    return False, [], {}, warnings, "Gradio/Pinokio обнаружен, настройте ComfyUI workflow или конкретный endpoint Gradio."


def run_dry_run_batch(
    spec: dict[str, Any],
    output_dir: Path,
    seeds: list[int],
    workflow_path: Path | None = None,
    model_name: str = DEFAULT_COMFYUI_MODEL,
) -> tuple[list[dict[str, Any]], dict[str, str]]:
    output_dir.mkdir(parents=True, exist_ok=True)
    candidates: list[dict[str, Any]] = []
    effective_model = resolve_effective_model(model_name)
    for idx, seed in enumerate(seeds):
        emit_progress("dry_run_seed", 20.0 + (idx / max(1, len(seeds))) * 70.0, f"Dry-run симуляция seed={seed}", seed=seed)
        mesh_stub = output_dir / f"dry_run_seed_{seed}.json"
        write_json(
            mesh_stub,
            {
                "dryRun": True,
                "seed": int(seed),
                "assetName": spec.get("assetName"),
                "workflow": workflow_path.name if workflow_path else DEFAULT_COMFYUI_WORKFLOW,
                "model": effective_model,
                "lowVramMode": bool(spec.get("lowVramMode", True)),
                "cpuOffload": bool(spec.get("cpuOffload", True)),
                "note": "Тестовый маркер без вызова GPU.",
            },
        )
        candidates.append(
            {
                "seed": int(seed),
                "meshPath": str(mesh_stub),
                "previewImages": [],
                "triangleCount": 0,
                "vertexCount": 0,
                "hasVertexColors": str(spec.get("mode", "")).lower() == "meshwithvertexcolor",
                "hasUv": True,
                "qaScore": round(0.8 + (idx * 0.01), 3),
                "elapsedSeconds": 0.01,
                "notes": "dry-run (GPU не вызывался)",
            }
        )
    return candidates, {}


def main() -> int:
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    if hasattr(sys.stderr, "reconfigure"):
        sys.stderr.reconfigure(encoding="utf-8", errors="replace")

    parser = argparse.ArgumentParser(description="Universal 3D Hub — локальный воркер image-to-3D")
    parser.add_argument("--spec", required=True, help="Путь к i23d_spec.json")
    parser.add_argument("--report", default="", help="Путь к выходному i23d_report.json")
    parser.add_argument("--comfy-url", default="http://127.0.0.1:8188", help="URL локального ComfyUI")
    parser.add_argument("--gradio-url", default="http://127.0.0.1:7861", help="URL локального Gradio/Pinokio")
    parser.add_argument(
        "--workflow",
        default=DEFAULT_COMFYUI_WORKFLOW,
        help="Имя пресета из Scripts/ или полный путь к шаблону workflow ComfyUI",
    )
    parser.add_argument(
        "--model",
        default="",
        help=f"Имя файла весов 3D-модели для подстановки в __MODEL__ (по умолчанию {DEFAULT_COMFYUI_MODEL})",
    )
    parser.add_argument("--timeout", type=int, default=0, help="Таймаут в секундах (по умолчанию из спеки, макс 1800)")
    parser.add_argument("--dry-run", action="store_true", help="Тестовый прогон без обращения к GPU-серверу")
    args = parser.parse_args()

    started = time.monotonic()
    workflow_path = resolve_workflow_path(args.workflow, Path(__file__).resolve().parent)
    effective_model = resolve_effective_model(args.model)
    spec_path = Path(args.spec).resolve()
    if not spec_path.is_file():
        print(f"Спека не найдена: {spec_path}", file=sys.stderr)
        return 2

    spec = json.loads(spec_path.read_text(encoding="utf-8"))
    report_path = Path(args.report).resolve() if args.report else spec_path.parent / "i23d_report.json"
    output_dir = spec_path.parent / "candidates"
    report = make_base_report(spec)

    validation_errors = validate_spec_for_execution(spec, args.dry_run)
    if validation_errors:
        report["error"] = " | ".join(validation_errors)
        report["completedAtUtc"] = utc_now_iso()
        write_json(report_path, report)
        emit_progress("error", 0.0, report["error"])
        return 2

    ref_info = spec.get("reference") or {}
    ref_path = Path(str(ref_info.get("imagePath") or ""))
    ref_sha = str(ref_info.get("sha256") or "") or compute_sha256(ref_path)
    seeds = resolve_effective_seeds(spec)
    timeout_s = args.timeout if args.timeout > 0 else int(spec.get("timeoutSeconds") or 1800)
    timeout_s = max(60, min(1800, timeout_s))
    deadline = started + timeout_s

    emit_progress(
        "start",
        5.0,
        f"Старт пакетной генерации: seeds={seeds}, low_vram={spec.get('lowVramMode', True)}, cpu_offload={spec.get('cpuOffload', True)}",
    )

    if args.dry_run:
        candidates, textures = run_dry_run_batch(spec, output_dir, seeds, workflow_path, effective_model)
        best = max(candidates, key=lambda c: float(c.get("qaScore") or 0.0)) if candidates else None
        report["ok"] = bool(candidates)
        report["backendUsed"] = "dry_run"
        report["modelName"] = effective_model
        report["modelLicense"] = "MIT"
        report["candidates"] = candidates
        report["generatedTextures"] = textures
        report["selectedSeed"] = best["seed"] if best else None
        report["selectedMeshPath"] = best["meshPath"] if best else ""
        report["totalElapsedSeconds"] = round(time.monotonic() - started, 2)
        report["completedAtUtc"] = utc_now_iso()
        if best:
            report["provenance"] = build_provenance(
                spec,
                backend_kind="dry_run",
                model_name=effective_model,
                model_license="MIT",
                selected_seed=int(best["seed"]),
                ref_sha256=ref_sha,
                notes=f"Dry-run проверка схемы без GPU (workflow={workflow_path.name}).",
            )
        write_json(report_path, report)
        emit_progress("done", 100.0, f"Dry-run завершён: {len(candidates)} кандидатов.")
        return 0

    if not ref_path.is_file():
        report["error"] = f"Референсное изображение не найдено: {ref_path}"
        report["totalElapsedSeconds"] = round(time.monotonic() - started, 2)
        report["completedAtUtc"] = utc_now_iso()
        write_json(report_path, report)
        emit_progress("error", 0.0, report["error"])
        return 2

    requested_backend = str(spec.get("backend") or "auto").lower()
    errors: list[str] = []
    ok = False
    candidates: list[dict[str, Any]] = []
    textures: dict[str, str] = {}
    warnings: list[str] = []
    backend_used = ""

    if requested_backend in ("auto", "comfyui"):
        ok_sys, _sys_info, err_sys = http_get_json(f"{args.comfy_url.rstrip('/')}/system_stats", timeout=4.0)
        if ok_sys:
            ok, candidates, textures, warnings, err_msg = run_comfyui_batch(
                spec,
                args.comfy_url,
                workflow_path,
                output_dir,
                seeds,
                ref_path,
                deadline,
                model_name=effective_model,
            )
            backend_used = "comfyui"
            if err_msg:
                errors.append(err_msg)
        else:
            errors.append(f"ComfyUI ({args.comfy_url}) недоступен: {err_sys}")

    if not ok and requested_backend in ("auto", "gradio_pinokio"):
        ok_g, cand_g, tex_g, warn_g, err_g = run_gradio_batch(spec, args.gradio_url, seeds, deadline)
        warnings.extend(warn_g)
        if ok_g:
            ok = True
            candidates = cand_g
            textures = tex_g
            backend_used = "gradio_pinokio"
        elif err_g:
            errors.append(err_g)

    report["ok"] = ok
    report["backendUsed"] = backend_used or requested_backend
    report["modelName"] = effective_model if backend_used == "comfyui" else backend_used
    report["modelLicense"] = "verify-local-model-license"
    report["candidates"] = candidates
    report["generatedTextures"] = textures
    report["warnings"] = warnings
    report["totalElapsedSeconds"] = round(time.monotonic() - started, 2)
    report["completedAtUtc"] = utc_now_iso()

    if ok and candidates:
        valid_candidates = [c for c in candidates if c.get("meshPath")]
        best = max(valid_candidates or candidates, key=lambda c: float(c.get("qaScore") or 0.0))
        report["selectedSeed"] = best["seed"]
        report["selectedMeshPath"] = best["meshPath"]
        report["provenance"] = build_provenance(
            spec,
            backend_kind=backend_used,
            model_name=report["modelName"],
            model_license=report["modelLicense"],
            selected_seed=int(best["seed"]),
            ref_sha256=ref_sha,
            notes="Статический меш без рига; кости/одежда добавляются отдельным шагом.",
        )
        write_json(report_path, report)
        emit_progress("done", 100.0, f"Готово: выбран seed={best['seed']}, кандидатов={len(candidates)}", seed=int(best["seed"]))
        return 0

    report["error"] = " | ".join(errors) if errors else "Не удалось получить ответ от локального image-to-3D бэкенда."
    write_json(report_path, report)
    emit_progress("error", 0.0, report["error"])
    return 2


if __name__ == "__main__":
    raise SystemExit(main())
```

### `Scripts/comfyui_image_to_3d_workflow.json` (423 строк)

```json
{
  "10": {
    "inputs": {
      "model": "__MODEL__",
      "attention_mode": "sdpa",
      "cublas_ops": true
    },
    "class_type": "Hy3DModelLoader",
    "_meta": {
      "title": "Hy3DModelLoader"
    }
  },
  "13": {
    "inputs": {
      "image": "__IMAGE__"
    },
    "class_type": "LoadImage",
    "_meta": {
      "title": "Загрузить изображение"
    }
  },
  "17": {
    "inputs": {
      "filename_prefix": "__OUTPUT_PREFIX___raw",
      "file_format": "glb",
      "save_file": true,
      "trimesh": [
        "59",
        0
      ]
    },
    "class_type": "Hy3DExportMesh",
    "_meta": {
      "title": "Hy3DExportMesh (Raw)"
    }
  },
  "28": {
    "inputs": {
      "model": "hunyuan3d-delight-v2-0"
    },
    "class_type": "DownloadAndLoadHy3DDelightModel",
    "_meta": {
      "title": "(Down)Load Hy3D DelightModel"
    }
  },
  "35": {
    "inputs": {
      "steps": 50,
      "width": 512,
      "height": 512,
      "cfg_image": 1,
      "seed": "__SEED__",
      "delight_pipe": [
        "28",
        0
      ],
      "image": [
        "158",
        0
      ],
      "scheduler": [
        "148",
        0
      ]
    },
    "class_type": "Hy3DDelightImage",
    "_meta": {
      "title": "Hy3DDelightImage"
    }
  },
  "52": {
    "inputs": {
      "width": 518,
      "height": 518,
      "interpolation": "lanczos",
      "method": "pad",
      "condition": "always",
      "multiple_of": 2,
      "image": [
        "13",
        0
      ]
    },
    "class_type": "ImageResize+",
    "_meta": {
      "title": "Image Resize"
    }
  },
  "55": {
    "inputs": {
      "mode": "base",
      "use_jit": true
    },
    "class_type": "TransparentBGSession+",
    "_meta": {
      "title": "InSPyReNet TransparentBG"
    }
  },
  "56": {
    "inputs": {
      "rembg_session": [
        "55",
        0
      ],
      "image": [
        "52",
        0
      ]
    },
    "class_type": "ImageRemoveBackground+",
    "_meta": {
      "title": "Image Remove Background"
    }
  },
  "59": {
    "inputs": {
      "remove_floaters": true,
      "remove_degenerate_faces": true,
      "reduce_faces": true,
      "max_facenum": 50000,
      "smooth_normals": false,
      "trimesh": [
        "140",
        0
      ]
    },
    "class_type": "Hy3DPostprocessMesh",
    "_meta": {
      "title": "Hy3D Postprocess Mesh"
    }
  },
  "61": {
    "inputs": {
      "camera_azimuths": "0, 90, 180, 270, 0, 180",
      "camera_elevations": "0, 0, 0, 0, 90, -90",
      "view_weights": "1, 0.1, 0.5, 0.1, 0.05, 0.05",
      "camera_distance": 1.45,
      "ortho_scale": 1.2
    },
    "class_type": "Hy3DCameraConfig",
    "_meta": {
      "title": "Hy3D Camera Config"
    }
  },
  "79": {
    "inputs": {
      "render_size": 1024,
      "texture_size": 2048,
      "normal_space": "world",
      "trimesh": [
        "83",
        0
      ],
      "camera_config": [
        "61",
        0
      ]
    },
    "class_type": "Hy3DRenderMultiView",
    "_meta": {
      "title": "Hy3D Render MultiView"
    }
  },
  "83": {
    "inputs": {
      "trimesh": [
        "59",
        0
      ]
    },
    "class_type": "Hy3DMeshUVWrap",
    "_meta": {
      "title": "Hy3D Mesh UV Wrap"
    }
  },
  "85": {
    "inputs": {
      "model": "hunyuan3d-paint-v2-0"
    },
    "class_type": "DownloadAndLoadHy3DPaintModel",
    "_meta": {
      "title": "(Down)Load Hy3D PaintModel"
    }
  },
  "88": {
    "inputs": {
      "view_size": 512,
      "steps": 25,
      "seed": "__SEED__",
      "denoise_strength": 1,
      "pipeline": [
        "85",
        0
      ],
      "ref_image": [
        "35",
        0
      ],
      "normal_maps": [
        "79",
        0
      ],
      "position_maps": [
        "79",
        1
      ],
      "camera_config": [
        "61",
        0
      ],
      "scheduler": [
        "149",
        0
      ]
    },
    "class_type": "Hy3DSampleMultiView",
    "_meta": {
      "title": "Hy3D Sample MultiView"
    }
  },
  "92": {
    "inputs": {
      "images": [
        "117",
        0
      ],
      "renderer": [
        "79",
        2
      ],
      "camera_config": [
        "61",
        0
      ]
    },
    "class_type": "Hy3DBakeFromMultiview",
    "_meta": {
      "title": "Hy3D Bake From Multiview"
    }
  },
  "98": {
    "inputs": {
      "texture": [
        "104",
        0
      ],
      "renderer": [
        "129",
        2
      ]
    },
    "class_type": "Hy3DApplyTexture",
    "_meta": {
      "title": "Hy3D Apply Texture"
    }
  },
  "99": {
    "inputs": {
      "filename_prefix": "__OUTPUT_PREFIX__",
      "file_format": "glb",
      "save_file": true,
      "trimesh": [
        "98",
        0
      ]
    },
    "class_type": "Hy3DExportMesh",
    "_meta": {
      "title": "Hy3DExportMesh (Textured)"
    }
  },
  "104": {
    "inputs": {
      "inpaint_radius": 3,
      "inpaint_method": "ns",
      "texture": [
        "129",
        0
      ],
      "mask": [
        "129",
        1
      ]
    },
    "class_type": "CV2InpaintTexture",
    "_meta": {
      "title": "CV2 Inpaint Texture"
    }
  },
  "117": {
    "inputs": {
      "width": 2048,
      "height": 2048,
      "interpolation": "lanczos",
      "method": "stretch",
      "condition": "always",
      "multiple_of": 0,
      "image": [
        "88",
        0
      ]
    },
    "class_type": "ImageResize+",
    "_meta": {
      "title": "Image Resize"
    }
  },
  "129": {
    "inputs": {
      "texture": [
        "92",
        0
      ],
      "mask": [
        "92",
        1
      ],
      "renderer": [
        "92",
        2
      ]
    },
    "class_type": "Hy3DMeshVerticeInpaintTexture",
    "_meta": {
      "title": "Hy3D Mesh Vertice Inpaint Texture"
    }
  },
  "140": {
    "inputs": {
      "box_v": 1.01,
      "octree_resolution": 384,
      "num_chunks": 32000,
      "mc_level": 0,
      "mc_algo": "mc",
      "enable_flash_vdm": true,
      "force_offload": true,
      "vae": [
        "10",
        1
      ],
      "latents": [
        "141",
        0
      ]
    },
    "class_type": "Hy3DVAEDecode",
    "_meta": {
      "title": "Hy3D VAE Decode"
    }
  },
  "141": {
    "inputs": {
      "guidance_scale": 5.5,
      "steps": 50,
      "seed": "__SEED__",
      "scheduler": "FlowMatchEulerDiscreteScheduler",
      "force_offload": true,
      "pipeline": [
        "10",
        0
      ],
      "image": [
        "52",
        0
      ],
      "mask": [
        "56",
        1
      ]
    },
    "class_type": "Hy3DGenerateMesh",
    "_meta": {
      "title": "Hy3DGenerateMesh"
    }
  },
  "148": {
    "inputs": {
      "scheduler": "Euler A",
      "sigmas": "default",
      "pipeline": [
        "28",
        0
      ]
    },
    "class_type": "Hy3DDiffusersSchedulerConfig",
    "_meta": {
      "title": "Hy3D Diffusers Scheduler Config"
    }
  },
  "149": {
    "inputs": {
      "scheduler": "Euler A",
      "sigmas": "default",
      "pipeline": [
        "85",
        0
      ]
    },
    "class_type": "Hy3DDiffusersSchedulerConfig",
    "_meta": {
      "title": "Hy3D Diffusers Scheduler Config"
    }
  },
  "158": {
    "inputs": {
      "x": 0,
      "y": 0,
      "resize_source": false,
      "destination": [
        "52",
        0
      ],
      "source": [
        "52",
        0
      ]
    },
    "class_type": "ImageCompositeMasked",
    "_meta": {
      "title": "Составное изображение с маской"
    }
  }
}
```

### `Scripts/comfyui_hy3d_quality.json` (423 строк)

```json
{
  "10": {
    "inputs": {
      "model": "__MODEL__",
      "attention_mode": "sdpa",
      "cublas_ops": true
    },
    "class_type": "Hy3DModelLoader",
    "_meta": {
      "title": "Hy3DModelLoader"
    }
  },
  "13": {
    "inputs": {
      "image": "__IMAGE__"
    },
    "class_type": "LoadImage",
    "_meta": {
      "title": "Загрузить изображение"
    }
  },
  "17": {
    "inputs": {
      "filename_prefix": "__OUTPUT_PREFIX___raw",
      "file_format": "glb",
      "save_file": true,
      "trimesh": [
        "59",
        0
      ]
    },
    "class_type": "Hy3DExportMesh",
    "_meta": {
      "title": "Hy3DExportMesh (Raw)"
    }
  },
  "28": {
    "inputs": {
      "model": "hunyuan3d-delight-v2-0"
    },
    "class_type": "DownloadAndLoadHy3DDelightModel",
    "_meta": {
      "title": "(Down)Load Hy3D DelightModel"
    }
  },
  "35": {
    "inputs": {
      "steps": 50,
      "width": 512,
      "height": 512,
      "cfg_image": 1,
      "seed": "__SEED__",
      "delight_pipe": [
        "28",
        0
      ],
      "image": [
        "158",
        0
      ],
      "scheduler": [
        "148",
        0
      ]
    },
    "class_type": "Hy3DDelightImage",
    "_meta": {
      "title": "Hy3DDelightImage"
    }
  },
  "52": {
    "inputs": {
      "width": 518,
      "height": 518,
      "interpolation": "lanczos",
      "method": "pad",
      "condition": "always",
      "multiple_of": 2,
      "image": [
        "13",
        0
      ]
    },
    "class_type": "ImageResize+",
    "_meta": {
      "title": "Image Resize"
    }
  },
  "55": {
    "inputs": {
      "mode": "base",
      "use_jit": true
    },
    "class_type": "TransparentBGSession+",
    "_meta": {
      "title": "InSPyReNet TransparentBG"
    }
  },
  "56": {
    "inputs": {
      "rembg_session": [
        "55",
        0
      ],
      "image": [
        "52",
        0
      ]
    },
    "class_type": "ImageRemoveBackground+",
    "_meta": {
      "title": "Image Remove Background"
    }
  },
  "59": {
    "inputs": {
      "remove_floaters": true,
      "remove_degenerate_faces": true,
      "reduce_faces": true,
      "max_facenum": 50000,
      "smooth_normals": false,
      "trimesh": [
        "140",
        0
      ]
    },
    "class_type": "Hy3DPostprocessMesh",
    "_meta": {
      "title": "Hy3D Postprocess Mesh"
    }
  },
  "61": {
    "inputs": {
      "camera_azimuths": "0, 90, 180, 270, 0, 180",
      "camera_elevations": "0, 0, 0, 0, 90, -90",
      "view_weights": "1, 0.1, 0.5, 0.1, 0.05, 0.05",
      "camera_distance": 1.45,
      "ortho_scale": 1.2
    },
    "class_type": "Hy3DCameraConfig",
    "_meta": {
      "title": "Hy3D Camera Config"
    }
  },
  "79": {
    "inputs": {
      "render_size": 1024,
      "texture_size": 2048,
      "normal_space": "world",
      "trimesh": [
        "83",
        0
      ],
      "camera_config": [
        "61",
        0
      ]
    },
    "class_type": "Hy3DRenderMultiView",
    "_meta": {
      "title": "Hy3D Render MultiView"
    }
  },
  "83": {
    "inputs": {
      "trimesh": [
        "59",
        0
      ]
    },
    "class_type": "Hy3DMeshUVWrap",
    "_meta": {
      "title": "Hy3D Mesh UV Wrap"
    }
  },
  "85": {
    "inputs": {
      "model": "hunyuan3d-paint-v2-0"
    },
    "class_type": "DownloadAndLoadHy3DPaintModel",
    "_meta": {
      "title": "(Down)Load Hy3D PaintModel"
    }
  },
  "88": {
    "inputs": {
      "view_size": 512,
      "steps": 25,
      "seed": "__SEED__",
      "denoise_strength": 1,
      "pipeline": [
        "85",
        0
      ],
      "ref_image": [
        "35",
        0
      ],
      "normal_maps": [
        "79",
        0
      ],
      "position_maps": [
        "79",
        1
      ],
      "camera_config": [
        "61",
        0
      ],
      "scheduler": [
        "149",
        0
      ]
    },
    "class_type": "Hy3DSampleMultiView",
    "_meta": {
      "title": "Hy3D Sample MultiView"
    }
  },
  "92": {
    "inputs": {
      "images": [
        "117",
        0
      ],
      "renderer": [
        "79",
        2
      ],
      "camera_config": [
        "61",
        0
      ]
    },
    "class_type": "Hy3DBakeFromMultiview",
    "_meta": {
      "title": "Hy3D Bake From Multiview"
    }
  },
  "98": {
    "inputs": {
      "texture": [
        "104",
        0
      ],
      "renderer": [
        "129",
        2
      ]
    },
    "class_type": "Hy3DApplyTexture",
    "_meta": {
      "title": "Hy3D Apply Texture"
    }
  },
  "99": {
    "inputs": {
      "filename_prefix": "__OUTPUT_PREFIX__",
      "file_format": "glb",
      "save_file": true,
      "trimesh": [
        "98",
        0
      ]
    },
    "class_type": "Hy3DExportMesh",
    "_meta": {
      "title": "Hy3DExportMesh (Textured)"
    }
  },
  "104": {
    "inputs": {
      "inpaint_radius": 3,
      "inpaint_method": "ns",
      "texture": [
        "129",
        0
      ],
      "mask": [
        "129",
        1
      ]
    },
    "class_type": "CV2InpaintTexture",
    "_meta": {
      "title": "CV2 Inpaint Texture"
    }
  },
  "117": {
    "inputs": {
      "width": 2048,
      "height": 2048,
      "interpolation": "lanczos",
      "method": "stretch",
      "condition": "always",
      "multiple_of": 0,
      "image": [
        "88",
        0
      ]
    },
    "class_type": "ImageResize+",
    "_meta": {
      "title": "Image Resize"
    }
  },
  "129": {
    "inputs": {
      "texture": [
        "92",
        0
      ],
      "mask": [
        "92",
        1
      ],
      "renderer": [
        "92",
        2
      ]
    },
    "class_type": "Hy3DMeshVerticeInpaintTexture",
    "_meta": {
      "title": "Hy3D Mesh Vertice Inpaint Texture"
    }
  },
  "140": {
    "inputs": {
      "box_v": 1.01,
      "octree_resolution": 384,
      "num_chunks": 32000,
      "mc_level": 0,
      "mc_algo": "mc",
      "enable_flash_vdm": true,
      "force_offload": true,
      "vae": [
        "10",
        1
      ],
      "latents": [
        "141",
        0
      ]
    },
    "class_type": "Hy3DVAEDecode",
    "_meta": {
      "title": "Hy3D VAE Decode"
    }
  },
  "141": {
    "inputs": {
      "guidance_scale": 5.5,
      "steps": 50,
      "seed": "__SEED__",
      "scheduler": "FlowMatchEulerDiscreteScheduler",
      "force_offload": true,
      "pipeline": [
        "10",
        0
      ],
      "image": [
        "52",
        0
      ],
      "mask": [
        "56",
        1
      ]
    },
    "class_type": "Hy3DGenerateMesh",
    "_meta": {
      "title": "Hy3DGenerateMesh"
    }
  },
  "148": {
    "inputs": {
      "scheduler": "Euler A",
      "sigmas": "default",
      "pipeline": [
        "28",
        0
      ]
    },
    "class_type": "Hy3DDiffusersSchedulerConfig",
    "_meta": {
      "title": "Hy3D Diffusers Scheduler Config"
    }
  },
  "149": {
    "inputs": {
      "scheduler": "Euler A",
      "sigmas": "default",
      "pipeline": [
        "85",
        0
      ]
    },
    "class_type": "Hy3DDiffusersSchedulerConfig",
    "_meta": {
      "title": "Hy3D Diffusers Scheduler Config"
    }
  },
  "158": {
    "inputs": {
      "x": 0,
      "y": 0,
      "resize_source": false,
      "destination": [
        "52",
        0
      ],
      "source": [
        "52",
        0
      ]
    },
    "class_type": "ImageCompositeMasked",
    "_meta": {
      "title": "Составное изображение с маской"
    }
  }
}
```

### `Scripts/comfyui_hy3d_fast.json` (146 строк)

```json
{
  "10": {
    "inputs": {
      "model": "__MODEL__",
      "attention_mode": "sdpa",
      "cublas_ops": true
    },
    "class_type": "Hy3DModelLoader",
    "_meta": {
      "title": "Hy3DModelLoader"
    }
  },
  "13": {
    "inputs": {
      "image": "__IMAGE__"
    },
    "class_type": "LoadImage",
    "_meta": {
      "title": "Загрузить изображение"
    }
  },
  "17": {
    "inputs": {
      "filename_prefix": "__OUTPUT_PREFIX__",
      "file_format": "glb",
      "save_file": true,
      "trimesh": [
        "59",
        0
      ]
    },
    "class_type": "Hy3DExportMesh",
    "_meta": {
      "title": "Hy3DExportMesh (Fast Mesh)"
    }
  },
  "52": {
    "inputs": {
      "width": 518,
      "height": 518,
      "interpolation": "lanczos",
      "method": "pad",
      "condition": "always",
      "multiple_of": 2,
      "image": [
        "13",
        0
      ]
    },
    "class_type": "ImageResize+",
    "_meta": {
      "title": "Image Resize"
    }
  },
  "55": {
    "inputs": {
      "mode": "base",
      "use_jit": true
    },
    "class_type": "TransparentBGSession+",
    "_meta": {
      "title": "InSPyReNet TransparentBG"
    }
  },
  "56": {
    "inputs": {
      "rembg_session": [
        "55",
        0
      ],
      "image": [
        "52",
        0
      ]
    },
    "class_type": "ImageRemoveBackground+",
    "_meta": {
      "title": "Image Remove Background"
    }
  },
  "59": {
    "inputs": {
      "remove_floaters": true,
      "remove_degenerate_faces": true,
      "reduce_faces": true,
      "max_facenum": 50000,
      "smooth_normals": false,
      "trimesh": [
        "140",
        0
      ]
    },
    "class_type": "Hy3DPostprocessMesh",
    "_meta": {
      "title": "Hy3D Postprocess Mesh"
    }
  },
  "140": {
    "inputs": {
      "box_v": 1.01,
      "octree_resolution": 256,
      "num_chunks": 32000,
      "mc_level": 0,
      "mc_algo": "mc",
      "enable_flash_vdm": true,
      "force_offload": true,
      "vae": [
        "10",
        1
      ],
      "latents": [
        "141",
        0
      ]
    },
    "class_type": "Hy3DVAEDecode",
    "_meta": {
      "title": "Hy3D VAE Decode"
    }
  },
  "141": {
    "inputs": {
      "guidance_scale": 5.5,
      "steps": 30,
      "seed": "__SEED__",
      "scheduler": "FlowMatchEulerDiscreteScheduler",
      "force_offload": true,
      "pipeline": [
        "10",
        0
      ],
      "image": [
        "52",
        0
      ],
      "mask": [
        "56",
        1
      ]
    },
    "class_type": "Hy3DGenerateMesh",
    "_meta": {
      "title": "Hy3DGenerateMesh"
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