# Пакет задачи T-134

Репозиторий: https://github.com/vollod/Universal-3D-Hub

Коммит базы: unknown


## Состояние обмена

```json
{
  "schema": 1,
  "stage": "ComfyUI Presets, UE5 LevelSequence, Material Maker Agent & Audit Cleanup (T-132..T-138)",
  "task": "T-135",
  "turn": "agent",
  "base": "9ba19d2",
  "round": 35,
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
  "comment": "T-134 complete: added LevelSequence per-frame prop animation (MovieScene3DTransformSection, 9 channels Location/Rotation/Scale in DISPLAY_RATE, idempotent re-bake, ScopedEditorTransaction, keyword unreal.Rotator) with last-frame fallback and warnings in Scripts/ue5_live_bridge.py, and updated Docs/skills/ue5_rigging_and_materials.md. Verified py_compile, mock-unreal cases A/B/C, and git apply --check. Ready for T-135."
}
```


## Задача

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



## Исходники


### `Scripts/ue5_live_bridge.py` (2721 строк)

```python
"""
Universal 3D Hub — Live Command Bridge for Unreal Engine 5 (Этап 5)

Установка и запуск в открытом редакторе UE5 (требуется включенный Python Editor Script Plugin):
  1. Tools -> Execute Python Script... -> выбрать Scripts/ue5_live_bridge.py
  2. Либо добавить путь к скрипту в Project Settings -> Plugins -> Python -> Startup Scripts.

Возможности:
  - Поднимает локальный TCP JSON-сервер на 127.0.0.1:17348.
  - Безопасно выполняет команды в главном Slate-потоке через unreal.register_slate_post_tick_callback.
  - Автоматически оборачивает изменения в unreal.ScopedEditorTransaction (Undo).
  - Поддерживает: ping, inspect_scene (акторы уровня, Content Browser, SkeletalMesh, плагины), action (импорт/экспорт FBX и анимаций, авто-флаги текстур sRGB/TC_Masks/TC_Normalmap, MaterialInstance с BLEND_Masked, validate_ue5_asset, extract_materials_spec, capture_qa_views), exec.
"""

from __future__ import annotations

import contextlib
import fnmatch
import io
import json
import math
import os
import queue
import re
import socket
import tempfile
import threading
import time
import traceback

try:
    import unreal  # type: ignore
except ImportError:
    unreal = None

HOST = "127.0.0.1"
DEFAULT_PORT = 17348

_server_socket = None
_server_thread = None
_running = False
_tick_handle = None
_qa_capture_job: dict | None = None
_cmd_queue: "queue.Queue[tuple[dict, threading.Event, dict]]" = queue.Queue()
_state = {
    "port": DEFAULT_PORT,
    "commands_count": 0,
    "last_command": "idle",
    "last_time": "-",
}


def _mark_command(label: str) -> None:
    _state["commands_count"] += 1
    _state["last_command"] = label
    _state["last_time"] = time.strftime("%H:%M:%S")


def _discover_enabled_plugins() -> list[str]:
    plugins: list[str] = []
    if unreal is None:
        return plugins
    with contextlib.suppress(Exception):
        proj_file = unreal.Paths.get_project_file_path()
        if proj_file and os.path.exists(proj_file):
            with open(proj_file, "r", encoding="utf-8", errors="ignore") as fh:
                pdata = json.load(fh)
            for p in pdata.get("Plugins", []):
                if p.get("Enabled", False):
                    plugins.append(str(p.get("Name", "")))
    return [p for p in plugins if p][:40]


def _inspect_scene(payload: dict) -> dict:
    if unreal is None:
        return {"ok": False, "output": "", "error": "Модуль unreal недоступен (скрипт должен быть запущен внутри Unreal Engine 5 Editor)."}

    max_objects = int(payload.get("maxObjects", 60))

    editor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
    actors = list(editor_subsys.get_all_level_actors()) if editor_subsys else []
    selected_actors = list(editor_subsys.get_selected_level_actors()) if editor_subsys else []

    actor_entries = []
    for actor in actors[:max_objects]:
        loc = actor.get_actor_location()
        actor_entries.append({
            "name": actor.get_actor_label(),
            "class": actor.get_class().get_name(),
            "location": [round(float(loc.x), 2), round(float(loc.y), 2), round(float(loc.z), 2)],
        })

    selected_assets = []
    with contextlib.suppress(Exception):
        for asset in unreal.EditorUtilityLibrary.get_selected_assets()[:20]:
            selected_assets.append({
                "name": asset.get_name(),
                "class": asset.get_class().get_name(),
                "path": asset.get_path_name(),
            })

    imported_assets = []
    skeletal_meshes = []
    with contextlib.suppress(Exception):
        asset_lib = unreal.EditorAssetLibrary
        for asset_path in asset_lib.list_assets("/Game/Imported", recursive=True)[:60]:
            loaded = asset_lib.load_asset(asset_path)
            if not loaded:
                continue
            cls_name = loaded.get_class().get_name()
            imported_assets.append({"path": asset_path, "class": cls_name})
            if cls_name == "SkeletalMesh":
                morph_names = []
                with contextlib.suppress(Exception):
                    morph_names = [str(m.get_name()) for m in loaded.get_all_morph_target_names()[:25]]
                skeletal_meshes.append({
                    "name": loaded.get_name(),
                    "path": asset_path,
                    "skeleton": loaded.skeleton.get_name() if getattr(loaded, "skeleton", None) else None,
                    "morphTargets": morph_names,
                })

    enabled_plugins = _discover_enabled_plugins()
    engine_version = "UE5"
    with contextlib.suppress(Exception):
        engine_version = str(unreal.SystemLibrary.get_engine_version())

    data = {
        "engineVersion": engine_version,
        "projectName": unreal.SystemLibrary.get_game_name(),
        "totalActorsInLevel": len(actors),
        "selectedActors": [a.get_actor_label() for a in selected_actors[:20]],
        "actors": actor_entries,
        "selectedAssets": selected_assets,
        "importedAssets": imported_assets,
        "skeletalMeshes": skeletal_meshes,
        "enabledProjectPlugins": enabled_plugins,
    }

    summary = (
        f"Unreal Engine ({engine_version}): акторов={len(actors)}, "
        f"выделено акторов={len(selected_actors)}, ассетов в /Game/Imported={len(imported_assets)}"
    )
    _mark_command("inspect_scene")
    return {"ok": True, "output": summary, "error": "", "data": data}


def _ue_safe_float(val, default: float = 0.0) -> float:
    try:
        f = float(val)
        return f if math.isfinite(f) else default
    except Exception:
        return default


def _ue_vec_to_solver(v) -> dict:
    return {
        "x": round(_ue_safe_float(getattr(v, "x", 0.0)), 4),
        "y": round(_ue_safe_float(getattr(v, "y", 0.0)), 4),
        "z": round(_ue_safe_float(getattr(v, "z", 0.0)), 4),
    }


def _ue_quat_to_solver(q) -> dict:
    qx = _ue_safe_float(getattr(q, "x", 0.0), 0.0)
    qy = _ue_safe_float(getattr(q, "y", 0.0), 0.0)
    qz = _ue_safe_float(getattr(q, "z", 0.0), 0.0)
    qw = _ue_safe_float(getattr(q, "w", 1.0), 1.0)
    norm = math.sqrt(qx * qx + qy * qy + qz * qz + qw * qw)
    if norm < 1e-8:
        return {"x": 0.0, "y": 0.0, "z": 0.0, "w": 1.0}
    return {
        "x": round(qx / norm, 6),
        "y": round(qy / norm, 6),
        "z": round(qz / norm, 6),
        "w": round(qw / norm, 6),
    }


def _detect_ue5_skeleton_type(bone_names: list[str], hint: str | None) -> str:
    if hint:
        return hint
    lowered = {b.lower() for b in bone_names}
    if "thigh_l" in lowered or "upperarm_l" in lowered or "pelvis" in lowered:
        return "Ue5Mannequin"
    if "l_thigh" in lowered or "l_forearm" in lowered:
        return "Genesis9"
    if "lthighbend" in lowered or "lforearmbend" in lowered:
        return "Genesis8Female"
    return "Ue5Mannequin"


def _find_target_skeletal_actor(target_hint: str | None):
    editor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
    actors = list(editor_subsys.get_all_level_actors()) if editor_subsys else []
    selected = list(editor_subsys.get_selected_level_actors()) if editor_subsys else []

    def _get_skel_comp(actor):
        with contextlib.suppress(Exception):
            comp = actor.get_component_by_class(unreal.SkeletalMeshComponent)
            if comp and getattr(comp, "skeletal_mesh", None) is not None:
                return comp
            if comp and getattr(comp, "skinned_asset", None) is not None:
                return comp
        return None

    if target_hint:
        low = target_hint.lower()
        for a in actors:
            if a.get_actor_label().lower() == low or a.get_name().lower() == low:
                comp = _get_skel_comp(a)
                if comp is not None:
                    return a, comp, actors

    for a in selected:
        comp = _get_skel_comp(a)
        if comp is not None:
            return a, comp, actors

    for a in actors:
        comp = _get_skel_comp(a)
        if comp is not None:
            return a, comp, actors

    return None, None, actors


def _capture_scene_pose_hierarchy(payload: dict) -> dict:
    if unreal is None:
        return {"ok": False, "output": "", "error": "Модуль unreal недоступен."}

    target_hint = str(payload.get("target") or payload.get("armatureName") or "").strip() or None
    skeleton_hint = str(payload.get("skeletonHint") or "").strip() or None

    actor, sk_comp, all_actors = _find_target_skeletal_actor(target_hint)
    if actor is None or sk_comp is None:
        return {"ok": False, "output": "", "error": "SkeletalMeshActor с активным SkeletalMesh не найден на уровне UE5."}

    sk_mesh = getattr(sk_comp, "skinned_asset", None) or getattr(sk_comp, "skeletal_mesh", None)
    num_bones = int(sk_comp.get_num_bones())
    bone_names = [str(sk_comp.get_bone_name(i)) for i in range(num_bones)]
    skeleton_type = _detect_ue5_skeleton_type(bone_names, skeleton_hint)

    world_pos_by_name: dict[str, dict] = {}
    world_xf_by_name: dict[str, object] = {}
    bones_out = []

    ref_skeleton = sk_mesh.get_editor_property("skeleton") if sk_mesh else None
    for idx in range(num_bones):
        b_name = bone_names[idx]
        w_xf = sk_comp.get_socket_transform(b_name, unreal.RelativeTransformSpace.RTS_WORLD)
        world_xf_by_name[b_name] = w_xf
        w_loc = w_xf.translation
        w_rot = w_xf.rotation
        w_scale = w_xf.scale3d
        w_pos_obj = _ue_vec_to_solver(w_loc)
        world_pos_by_name[b_name] = w_pos_obj

        parent_name = None
        with contextlib.suppress(Exception):
            p_name_raw = str(sk_comp.get_parent_bone(b_name))
            if p_name_raw and p_name_raw != "None":
                parent_name = p_name_raw

        if parent_name and parent_name in world_xf_by_name:
            p_xf = world_xf_by_name[parent_name]
            l_xf = w_xf.make_relative(p_xf)
            l_loc = l_xf.translation
            l_rot = l_xf.rotation
            p_pos = world_pos_by_name[parent_name]
            dx = w_pos_obj["x"] - p_pos["x"]
            dy = w_pos_obj["y"] - p_pos["y"]
            dz = w_pos_obj["z"] - p_pos["z"]
            cal_len_cm = math.sqrt(dx * dx + dy * dy + dz * dz)
        else:
            l_loc = w_loc
            l_rot = w_rot
            cal_len_cm = 0.0

        bones_out.append({
            "name": b_name,
            "parent_name": parent_name,
            "world_position": w_pos_obj,
            "world_rotation": _ue_quat_to_solver(w_rot),
            "local_position": _ue_vec_to_solver(l_loc),
            "local_rotation": _ue_quat_to_solver(l_rot),
            "scale": _ue_vec_to_solver(w_scale),
            "calibrated_length_cm": round(cal_len_cm, 3),
        })

    morph_targets = []
    mesh_comps = []
    with contextlib.suppress(Exception):
        mesh_comps = list(actor.get_components_by_class(unreal.SkeletalMeshComponent))
    if not mesh_comps:
        mesh_comps = [sk_comp]

    for m_comp in mesh_comps:
        m_asset = getattr(m_comp, "skinned_asset", None) or getattr(m_comp, "skeletal_mesh", None)
        if m_asset is None:
            continue
        m_name = str(m_asset.get_name())
        low_m = (m_comp.get_name() + "_" + m_name).lower()
        is_cloth = (m_comp != sk_comp) or any(t in low_m for t in ("cloth", "dress", "shirt", "jacket", "skirt", "pants", "hair"))
        with contextlib.suppress(Exception):
            for mt_name in m_asset.get_all_morph_target_names():
                mt_str = str(mt_name)
                cur_val = _ue_safe_float(m_comp.get_morph_target(mt_name), 0.0)
                morph_targets.append({
                    "mesh_name": m_name,
                    "morph_name": mt_str,
                    "value": round(cur_val, 4),
                    "is_clothing_mesh": is_cloth,
                })

    prop_nodes = []
    for a in all_actors:
        if a == actor:
            continue
        cls_name = a.get_class().get_name()
        if cls_name in ("CameraActor", "CineCameraActor", "DirectionalLight", "PointLight", "SpotLight", "SkyLight"):
            continue
        a_xf = a.get_actor_transform()
        p_actor = None
        with contextlib.suppress(Exception):
            p_actor = a.get_attach_parent_actor()
        prop_nodes.append({
            "name": a.get_actor_label(),
            "parent_name": p_actor.get_actor_label() if p_actor is not None else None,
            "world_position": _ue_vec_to_solver(a_xf.translation),
            "world_rotation": _ue_quat_to_solver(a_xf.rotation),
            "scale": _ue_vec_to_solver(a_xf.scale3d),
        })

    armature_name = actor.get_actor_label()
    data = {
        "active_station": "Unreal",
        "skeleton_type": skeleton_type,
        "archetype": "humanoid",
        "armature_name": armature_name,
        "bones": bones_out,
        "keyframe_poses": [],
        "prop_nodes": prop_nodes,
        "morph_targets": morph_targets,
    }
    _mark_command("capture_scene_pose_hierarchy")
    return {
        "ok": True,
        "output": f"Захвачена иерархия позы UE5 ({armature_name}): костей={len(bones_out)}, пропсов={len(prop_nodes)}, морфов={len(morph_targets)}.",
        "error": "",
        "data": data,
    }


def _extract_prop_transform_tuple(
    p_val: dict,
    p_actor: object,
) -> tuple[tuple[float, float, float], tuple[float, float, float], tuple[float, float, float]]:
    cur_loc = p_actor.get_actor_location()
    cur_rot = p_actor.get_actor_rotation()
    cur_scale = p_actor.get_actor_scale3d() if hasattr(p_actor, "get_actor_scale3d") else None

    p_pos = p_val.get("world_position")
    if not isinstance(p_pos, dict):
        p_pos = p_val.get("local_position")
    if isinstance(p_pos, dict):
        loc_xyz = (
            _ue_safe_float(p_pos.get("x", cur_loc.x), cur_loc.x),
            _ue_safe_float(p_pos.get("y", cur_loc.y), cur_loc.y),
            _ue_safe_float(p_pos.get("z", cur_loc.z), cur_loc.z),
        )
    elif isinstance(p_pos, (list, tuple)) and len(p_pos) >= 3:
        loc_xyz = (
            _ue_safe_float(p_pos[0], cur_loc.x),
            _ue_safe_float(p_pos[1], cur_loc.y),
            _ue_safe_float(p_pos[2], cur_loc.z),
        )
    else:
        loc_xyz = (float(cur_loc.x), float(cur_loc.y), float(cur_loc.z))

    p_wr = p_val.get("world_rotation")
    if not isinstance(p_wr, dict):
        p_wr = p_val.get("local_rotation")
    p_euler = p_val.get("rotation_euler_deg")
    if isinstance(p_wr, dict):
        rot = unreal.Quat(
            _ue_safe_float(p_wr.get("x", 0.0)),
            _ue_safe_float(p_wr.get("y", 0.0)),
            _ue_safe_float(p_wr.get("z", 0.0)),
            _ue_safe_float(p_wr.get("w", 1.0), 1.0),
        ).rotator()
        rot_rpy = (float(rot.roll), float(rot.pitch), float(rot.yaw))
    elif isinstance(p_euler, dict):
        rot_rpy = (
            _ue_safe_float(p_euler.get("x", cur_rot.roll), cur_rot.roll),
            _ue_safe_float(p_euler.get("y", cur_rot.pitch), cur_rot.pitch),
            _ue_safe_float(p_euler.get("z", cur_rot.yaw), cur_rot.yaw),
        )
    else:
        rot_rpy = (float(cur_rot.roll), float(cur_rot.pitch), float(cur_rot.yaw))

    default_scale = (
        (float(cur_scale.x), float(cur_scale.y), float(cur_scale.z))
        if cur_scale is not None
        else (1.0, 1.0, 1.0)
    )
    p_scale = p_val.get("world_scale")
    if not isinstance(p_scale, (dict, list, tuple)):
        p_scale = p_val.get("scale")
    if not isinstance(p_scale, (dict, list, tuple)):
        p_scale = p_val.get("local_scale")
    if isinstance(p_scale, dict):
        scale_xyz = (
            _ue_safe_float(p_scale.get("x", default_scale[0]), default_scale[0]),
            _ue_safe_float(p_scale.get("y", default_scale[1]), default_scale[1]),
            _ue_safe_float(p_scale.get("z", default_scale[2]), default_scale[2]),
        )
    elif isinstance(p_scale, (list, tuple)) and len(p_scale) >= 3:
        scale_xyz = (
            _ue_safe_float(p_scale[0], default_scale[0]),
            _ue_safe_float(p_scale[1], default_scale[1]),
            _ue_safe_float(p_scale[2], default_scale[2]),
        )
    else:
        scale_xyz = default_scale

    return loc_xyz, rot_rpy, scale_xyz


def _add_sequencer_channel_key(channel: object, frame_number: int, value: float) -> None:
    frame_obj = unreal.FrameNumber(int(frame_number))
    seq_time_unit = getattr(unreal, "SequenceTimeUnit", None)
    if seq_time_unit is not None and hasattr(seq_time_unit, "DISPLAY_RATE"):
        try:
            channel.add_key(frame_obj, float(value), time_unit=seq_time_unit.DISPLAY_RATE)
            return
        except TypeError:
            pass
    channel.add_key(frame_obj, float(value))


def _resolve_transform_channels(section: object) -> dict[str, object]:
    channels = list(section.get_all_channels()) if hasattr(section, "get_all_channels") else []
    mapped: dict[str, object] = {}
    canonical_order = [
        "location.x", "location.y", "location.z",
        "rotation.x", "rotation.y", "rotation.z",
        "scale.x", "scale.y", "scale.z",
    ]
    for ch in channels:
        ch_name = ""
        with contextlib.suppress(Exception):
            ch_name = str(ch.get_name()).strip().lower()
        for key in canonical_order:
            if ch_name == key or ch_name.endswith(key):
                mapped[key] = ch
                break
    if len(mapped) < 9 and len(channels) >= 9:
        for idx, key in enumerate(canonical_order):
            mapped.setdefault(key, channels[idx])
    return mapped


def _clear_sequencer_channel_keys(channel: object) -> None:
    if not hasattr(channel, "get_keys") or not hasattr(channel, "remove_key"):
        return
    with contextlib.suppress(Exception):
        for existing_key in list(channel.get_keys()):
            channel.remove_key(existing_key)


def _write_props_level_sequence(
    actor_label: str,
    prop_tracks: dict[str, list[tuple[int, tuple[float, float, float], tuple[float, float, float], tuple[float, float, float]]]],
    prop_actors_by_label: dict[str, object],
    fps_val: int,
    frame_min: int,
    frame_max: int,
    requested_seq_path: str = "",
) -> tuple[str, int, str, list[str]]:
    """
    Создаёт/обновляет LevelSequence с MovieScene3DTransformSection для покадровой
    анимации пропсов. Вызывается внутри ScopedEditorTransaction.
    Возвращает (level_sequence_path, applied_keys_count, mode, warnings).
    """
    warnings: list[str] = []
    if not prop_tracks:
        return "", 0, "none", warnings

    required_symbols = (
        "LevelSequence",
        "LevelSequenceFactoryNew",
        "MovieScene3DTransformTrack",
    )
    missing_symbols = [sym for sym in required_symbols if not hasattr(unreal, sym)]
    if missing_symbols:
        warnings.append(
            "LevelSequence API недоступен в текущей сборке UE5 "
            f"(отсутствуют: {', '.join(missing_symbols)}). Применён fallback на последний кадр."
        )
        return "", 0, "last_frame_fallback", warnings

    seq_path = str(requested_seq_path or "").strip()
    if seq_path and seq_path.startswith("/Game/"):
        dest_pkg, seq_name = seq_path.rsplit("/", 1)
    else:
        safe_label = re.sub(r"[^A-Za-z0-9_]+", "_", actor_label).strip("_") or "Actor"
        dest_pkg = "/Game/Imported/Animations"
        seq_name = f"LS_{safe_label}_BioTransition"
        seq_path = f"{dest_pkg}/{seq_name}"

    try:
        if unreal.EditorAssetLibrary.does_asset_exist(seq_path):
            level_seq = unreal.EditorAssetLibrary.load_asset(seq_path)
        else:
            factory = unreal.LevelSequenceFactoryNew()
            level_seq = unreal.AssetToolsHelpers.get_asset_tools().create_asset(
                seq_name, dest_pkg, unreal.LevelSequence, factory
            )

        if level_seq is None:
            warnings.append(
                f"Не удалось создать или загрузить LevelSequence ({seq_path}). Применён fallback на последний кадр."
            )
            return "", 0, "last_frame_fallback", warnings

        with contextlib.suppress(Exception):
            level_seq.modify()
        with contextlib.suppress(Exception):
            level_seq.set_display_rate(unreal.FrameRate(fps_val, 1))
        with contextlib.suppress(Exception):
            level_seq.set_playback_start(int(frame_min))
            level_seq.set_playback_end(int(frame_max) + 1)

        existing_bindings: dict[str, object] = {}
        with contextlib.suppress(Exception):
            for b in level_seq.get_bindings():
                with contextlib.suppress(Exception):
                    existing_bindings[str(b.get_name()).lower()] = b

        applied_seq_keys = 0
        for prop_label, keyframes in prop_tracks.items():
            p_actor = prop_actors_by_label.get(prop_label)
            if p_actor is None or not keyframes:
                continue

            binding = existing_bindings.get(prop_label.lower())
            if binding is None:
                binding = level_seq.add_possessable(p_actor)
                existing_bindings[prop_label.lower()] = binding

            tracks = []
            with contextlib.suppress(Exception):
                tracks = list(binding.find_tracks_by_type(unreal.MovieScene3DTransformTrack))
            transform_track = tracks[0] if tracks else binding.add_track(unreal.MovieScene3DTransformTrack)

            sections = []
            with contextlib.suppress(Exception):
                sections = list(transform_track.get_sections())
            section = sections[0] if sections else transform_track.add_section()

            if hasattr(unreal, "MovieScene3DTransformSection") and not isinstance(section, unreal.MovieScene3DTransformSection):
                with contextlib.suppress(Exception):
                    section = transform_track.add_section()

            with contextlib.suppress(Exception):
                section.modify()
            with contextlib.suppress(Exception):
                section.set_range(int(frame_min), int(frame_max) + 1)

            channels = _resolve_transform_channels(section)
            required_channels = (
                "location.x", "location.y", "location.z",
                "rotation.x", "rotation.y", "rotation.z",
                "scale.x", "scale.y", "scale.z",
            )
            if any(k not in channels for k in required_channels):
                warnings.append(
                    f"Не удалось получить все 9 каналов MovieScene3DTransformSection для пропа '{prop_label}'. "
                    "Применён fallback на последний кадр."
                )
                continue

            for ch_key in required_channels:
                _clear_sequencer_channel_keys(channels[ch_key])

            for f_int, loc_xyz, rot_rpy, scale_xyz in keyframes:
                _add_sequencer_channel_key(channels["location.x"], f_int, loc_xyz[0])
                _add_sequencer_channel_key(channels["location.y"], f_int, loc_xyz[1])
                _add_sequencer_channel_key(channels["location.z"], f_int, loc_xyz[2])
                _add_sequencer_channel_key(channels["rotation.x"], f_int, rot_rpy[0])
                _add_sequencer_channel_key(channels["rotation.y"], f_int, rot_rpy[1])
                _add_sequencer_channel_key(channels["rotation.z"], f_int, rot_rpy[2])
                _add_sequencer_channel_key(channels["scale.x"], f_int, scale_xyz[0])
                _add_sequencer_channel_key(channels["scale.y"], f_int, scale_xyz[1])
                _add_sequencer_channel_key(channels["scale.z"], f_int, scale_xyz[2])
                applied_seq_keys += 1

        with contextlib.suppress(Exception):
            unreal.EditorAssetLibrary.save_loaded_asset(level_seq)

        mode = "level_sequence" if applied_seq_keys > 0 else "last_frame_fallback"
        return seq_path, applied_seq_keys, mode, warnings
    except Exception as ex:
        warnings.append(
            f"Ошибка записи LevelSequence ({seq_path}): {ex}. Применён fallback на последний кадр."
        )
        return "", 0, "last_frame_fallback", warnings


def _apply_baked_animation(payload: dict) -> dict:
    if unreal is None:
        return {"ok": False, "output": "", "error": "Модуль unreal недоступен."}

    frames = payload.get("frames")
    if not isinstance(frames, list) or len(frames) == 0:
        return {"ok": False, "output": "", "error": "apply_baked_animation требует непустой массив frames."}

    target_hint = str(payload.get("target") or "").strip() or None
    actor, sk_comp, all_actors = _find_target_skeletal_actor(target_hint)
    if actor is None or sk_comp is None:
        return {"ok": False, "output": "", "error": "SkeletalMeshActor для apply_baked_animation в UE5 не найден."}

    sk_mesh = getattr(sk_comp, "skinned_asset", None) or getattr(sk_comp, "skeletal_mesh", None)
    skeleton = sk_mesh.skeleton if (sk_mesh and getattr(sk_mesh, "skeleton", None)) else None

    fps_val = max(1, min(240, int(payload.get("fps", 30))))
    sorted_frames = sorted((f for f in frames if isinstance(f, dict)), key=lambda f: int(f.get("frame", 0)))
    frame_nums = [int(f.get("frame", 0)) for f in sorted_frames]
    frame_min = min(frame_nums)
    frame_max = max(frame_nums)

    # Кэш костей, пропсов и SkeletalMeshComponent до цикла по кадрам
    bone_names = [str(sk_comp.get_bone_name(i)) for i in range(int(sk_comp.get_num_bones()))]
    bone_lookup = {b.lower(): b for b in bone_names}
    prop_lookup: dict[str, object] = {}
    for a in all_actors:
        prop_lookup[a.get_actor_label()] = a
        prop_lookup[a.get_actor_label().lower()] = a
        prop_lookup[a.get_name().lower()] = a

    mesh_comps = []
    with contextlib.suppress(Exception):
        mesh_comps = list(actor.get_components_by_class(unreal.SkeletalMeshComponent))
    if not mesh_comps:
        mesh_comps = [sk_comp]

    # Создаем или обновляем AnimSequence с ключевыми дорожками костей и MorphTarget-кривыми
    anim_asset_path = ""
    anim_seq = None
    if skeleton is not None:
        with contextlib.suppress(Exception):
            dest_pkg = "/Game/Imported/Animations"
            seq_name = f"AS_{actor.get_actor_label()}_BioTransition"
            anim_asset_path = f"{dest_pkg}/{seq_name}"
            if unreal.EditorAssetLibrary.does_asset_exist(anim_asset_path):
                anim_seq = unreal.EditorAssetLibrary.load_asset(anim_asset_path)
            else:
                factory = unreal.AnimSequenceFactory()
                factory.target_skeleton = skeleton
                anim_seq = unreal.AssetToolsHelpers.get_asset_tools().create_asset(
                    seq_name, dest_pkg, unreal.AnimSequence, factory
                )

    controller = getattr(anim_seq, "controller", None) if anim_seq is not None else None
    applied_bone_keys = 0
    applied_prop_keys = 0
    applied_morph_keys = 0
    missing_bones: list[str] = []
    missing_props: list[str] = []
    warnings: list[str] = []

    bone_positions_per_track: dict[str, list] = {}
    bone_rotations_per_track: dict[str, list] = {}
    bone_scales_per_track: dict[str, list] = {}
    morph_curves_per_name: dict[str, list[tuple[float, float]]] = {}
    prop_tracks: dict[str, list[tuple[int, tuple[float, float, float], tuple[float, float, float], tuple[float, float, float]]]] = {}
    prop_actors_by_label: dict[str, object] = {}

    for fr in sorted_frames:
        f_int = int(fr.get("frame", 0))
        t_sec = float(f_int - frame_min) / float(fps_val)

        bones_map = fr.get("bones") if isinstance(fr.get("bones"), dict) else {}
        for b_key, b_val in bones_map.items():
            if not isinstance(b_val, dict):
                continue
            resolved_bone = bone_lookup.get(str(b_key).lower())
            if resolved_bone is None:
                if str(b_key) not in missing_bones:
                    missing_bones.append(str(b_key))
                continue

            lp = b_val.get("local_position") or {}
            lr = b_val.get("local_rotation") or {}
            bone_positions_per_track.setdefault(resolved_bone, []).append(
                unreal.Vector(
                    _ue_safe_float(lp.get("x", 0.0)),
                    _ue_safe_float(lp.get("y", 0.0)),
                    _ue_safe_float(lp.get("z", 0.0)),
                )
            )
            bone_rotations_per_track.setdefault(resolved_bone, []).append(
                unreal.Quat(
                    _ue_safe_float(lr.get("x", 0.0)),
                    _ue_safe_float(lr.get("y", 0.0)),
                    _ue_safe_float(lr.get("z", 0.0)),
                    _ue_safe_float(lr.get("w", 1.0), 1.0),
                )
            )
            bone_scales_per_track.setdefault(resolved_bone, []).append(unreal.Vector(1.0, 1.0, 1.0))
            applied_bone_keys += 1

        morphs_map = fr.get("morphs") if isinstance(fr.get("morphs"), dict) else {}
        for m_key, m_val in morphs_map.items():
            f_val = _ue_safe_float(m_val, 0.0)
            morph_curves_per_name.setdefault(str(m_key), []).append((t_sec, f_val))
            applied_morph_keys += 1

        props_map = fr.get("props") if isinstance(fr.get("props"), dict) else {}
        for p_key, p_val in props_map.items():
            p_actor = prop_lookup.get(str(p_key)) or prop_lookup.get(str(p_key).lower())
            if p_actor is None:
                if str(p_key) not in missing_props:
                    missing_props.append(str(p_key))
            else:
                applied_prop_keys += 1
                if isinstance(p_val, dict):
                    prop_label = str(p_actor.get_actor_label())
                    prop_actors_by_label[prop_label] = p_actor
                    loc_xyz, rot_rpy, scale_xyz = _extract_prop_transform_tuple(p_val, p_actor)
                    prop_tracks.setdefault(prop_label, []).append((f_int, loc_xyz, rot_rpy, scale_xyz))

    if controller is not None:
        with contextlib.suppress(Exception):
            controller.open_bracket("Apply Baked Animation", False)
            controller.remove_all_bone_tracks(False)
            controller.set_frame_rate(unreal.FrameRate(fps_val, 1), False)
            controller.set_number_of_frames(max(1, len(sorted_frames) - 1), False)
            for b_name, pos_keys in bone_positions_per_track.items():
                controller.add_bone_curve(b_name, False)
                controller.set_bone_track_keys(
                    b_name,
                    pos_keys,
                    bone_rotations_per_track[b_name],
                    bone_scales_per_track[b_name],
                    False,
                )
            for mt_name, pts in morph_curves_per_name.items():
                curve_id = unreal.AnimationCurveIdentifier(mt_name, unreal.RawCurveTrackTypes.RCT_FLOAT)
                controller.add_curve(curve_id, 4, False)
                for t_val, y_val in pts:
                    controller.set_curve_key(curve_id, unreal.RichCurveKey(t_val, y_val), False)
            controller.notify_populated()
            controller.close_bracket(False)
            unreal.EditorAssetLibrary.save_loaded_asset(anim_seq)

    # При наличии props создаём/обновляем LevelSequence с MovieScene3DTransformSection (внутри текущей ScopedEditorTransaction)
    level_seq_path = ""
    level_seq_prop_keys = 0
    prop_anim_mode = "none"
    if prop_tracks:
        requested_seq_path = str(payload.get("levelSequencePath") or "").strip()
        level_seq_path, level_seq_prop_keys, prop_anim_mode, seq_warnings = _write_props_level_sequence(
            actor_label=str(actor.get_actor_label()),
            prop_tracks=prop_tracks,
            prop_actors_by_label=prop_actors_by_label,
            fps_val=fps_val,
            frame_min=frame_min,
            frame_max=frame_max,
            requested_seq_path=requested_seq_path,
        )
        warnings.extend(seq_warnings)

    # Применяем финальный кадр на уровень (актор, пропсы и MorphTarget для мгновенного превью во вьюпорте и fallback)
    last_frame = sorted_frames[-1]
    last_morphs = last_frame.get("morphs") if isinstance(last_frame.get("morphs"), dict) else {}
    for m_key, m_val in last_morphs.items():
        f_val = _ue_safe_float(m_val, 0.0)
        for m_comp in mesh_comps:
            with contextlib.suppress(Exception):
                m_comp.set_morph_target(str(m_key), f_val)

    last_props = last_frame.get("props") if isinstance(last_frame.get("props"), dict) else {}
    for p_key, p_val in last_props.items():
        if not isinstance(p_val, dict):
            continue
        p_actor = prop_lookup.get(str(p_key)) or prop_lookup.get(str(p_key).lower())
        if p_actor is None:
            continue
        loc_xyz, rot_rpy, scale_xyz = _extract_prop_transform_tuple(p_val, p_actor)
        new_loc = unreal.Vector(loc_xyz[0], loc_xyz[1], loc_xyz[2])
        new_rot = unreal.Rotator(roll=rot_rpy[0], pitch=rot_rpy[1], yaw=rot_rpy[2])
        with contextlib.suppress(Exception):
            p_actor.set_actor_location_and_rotation(new_loc, new_rot, False, True)
        if hasattr(p_actor, "set_actor_scale3d") and any(
            k in p_val for k in ("world_scale", "scale", "local_scale")
        ):
            with contextlib.suppress(Exception):
                p_actor.set_actor_scale3d(unreal.Vector(scale_xyz[0], scale_xyz[1], scale_xyz[2]))

    if anim_seq is not None:
        with contextlib.suppress(Exception):
            sk_comp.set_animation_mode(unreal.AnimationMode.ANIMATION_SINGLE_NODE)
            sk_comp.set_animation(anim_seq)

    _mark_command("apply_baked_animation")
    seq_summary = (
        f", LevelSequence={level_seq_path} (ключей={level_seq_prop_keys})"
        if level_seq_path and level_seq_prop_keys > 0
        else (
            ", пропсы применены fallback на последний кадр"
            if prop_anim_mode == "last_frame_fallback"
            else ""
        )
    )
    return {
        "ok": True,
        "output": (
            f"Запечена анимация apply_baked_animation в UE5 ({fps_val} FPS, кадры {frame_min}..{frame_max}): "
            f"костей={applied_bone_keys}, пропсов={applied_prop_keys}, MorphTarget={applied_morph_keys}{seq_summary}."
        ),
        "error": "",
        "warnings": warnings,
        "data": {
            "armature": actor.get_actor_label(),
            "animSequencePath": anim_asset_path,
            "levelSequencePath": level_seq_path,
            "levelSequencePropKeys": level_seq_prop_keys,
            "propAnimationMode": prop_anim_mode,
            "fps": fps_val,
            "start_frame": frame_min,
            "end_frame": frame_max,
            "frames_count": len(sorted_frames),
            "applied_bone_keys": applied_bone_keys,
            "applied_prop_keys": applied_prop_keys,
            "applied_morph_keys": applied_morph_keys,
            "missing_bones": missing_bones,
            "missing_props": missing_props,
            "warnings": warnings,
        },
    }


def _run_structured_action(payload: dict) -> dict:
    if unreal is None:
        return {"ok": False, "output": "", "error": "Модуль unreal недоступен."}

    action = str(payload.get("action", "")).strip().lower()
    if not action:
        return {"ok": False, "output": "", "error": "Не указано поле action."}

    if action == "capture_scene_pose_hierarchy":
        return _capture_scene_pose_hierarchy(payload)

    if action in ("validate_ue5_asset", "validate_asset"):
        return _validate_ue5_asset_ue5(payload)

    if action in ("extract_materials_spec", "extract_materials"):
        return _extract_materials_spec_ue5(payload)

    with unreal.ScopedEditorTransaction(f"Universal3DHub: {action}"):
        if action == "apply_baked_animation":
            return _apply_baked_animation(payload)
        if action == "list_plugins":
            plugins = _discover_enabled_plugins()
            _mark_command(action)
            return {
                "ok": True,
                "output": f"Активных плагинов проекта UE5: {len(plugins)}",
                "error": "",
                "data": {"plugins": plugins},
            }

        if action == "import_fbx":
            fbx_path = str(payload.get("path", "")).strip()
            if not fbx_path or not os.path.exists(fbx_path):
                return {"ok": False, "output": "", "error": f"FBX-файл не найден: {fbx_path}"}

            dest_path = str(payload.get("destinationPath", "/Game/Imported/Characters")).strip() or "/Game/Imported/Characters"
            dest_name = str(payload.get("destinationName", "")).strip()
            if not dest_name:
                dest_name = os.path.splitext(os.path.basename(fbx_path))[0]

            as_skeletal = bool(payload.get("skeletal", True))
            import_morphs = bool(payload.get("importMorphs", True))
            skeleton_path = str(payload.get("skeletonPath", "")).strip()

            task = unreal.AssetImportTask()
            task.filename = fbx_path
            task.destination_path = dest_path
            task.destination_name = dest_name
            task.replace_existing = True
            task.automated = True
            task.save = True

            options = unreal.FbxImportUI()
            options.import_mesh = True
            options.import_as_skeletal = as_skeletal
            options.import_animations = bool(payload.get("importAnim", False))
            options.import_materials = False
            options.import_textures = False
            if as_skeletal:
                options.skeletal_mesh_import_data.import_morph_targets = import_morphs
                options.skeletal_mesh_import_data.normal_import_method = (
                    unreal.FBXNormalImportMethod.FBXNIM_IMPORT_NORMALS_AND_TANGENTS
                )
                if skeleton_path:
                    skel = unreal.EditorAssetLibrary.load_asset(skeleton_path)
                    if skel:
                        options.skeleton = skel
            else:
                options.static_mesh_import_data.combine_meshes = True
                options.static_mesh_import_data.generate_lightmap_u_vs = False

            task.options = options
            unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])

            imported_paths = list(task.imported_object_paths) if getattr(task, "imported_object_paths", None) else []
            _mark_command(action)
            return {
                "ok": True,
                "output": f"FBX импортирован в UE5 ({dest_path}/{dest_name}): {', '.join(imported_paths) or 'готово'}",
                "error": "",
                "data": {"importedPaths": imported_paths, "destination": f"{dest_path}/{dest_name}"},
            }

        if action in ("import_animation_fbx", "import_anim_fbx"):
            return _import_animation_fbx_ue5(payload)

        if action == "import_textures_ue5":
            tex_dir = str(payload.get("texturesDir", "")).strip()
            explicit_files = payload.get("textures") or payload.get("files") or []
            dest_path = str(payload.get("destinationPath", "/Game/Imported/Textures")).strip() or "/Game/Imported/Textures"
            auto_flags = bool(payload.get("autoFlags", True))
            flip_normal_green = bool(payload.get("flipNormalGreen", False))

            source_paths: list[str] = []
            if isinstance(explicit_files, list) and explicit_files:
                for fp in explicit_files:
                    s_fp = str(fp or "").strip()
                    if s_fp and os.path.isfile(s_fp):
                        source_paths.append(s_fp)
            elif tex_dir and os.path.isdir(tex_dir):
                for fname in sorted(os.listdir(tex_dir)):
                    if fname.lower().endswith((".png", ".tga", ".jpg", ".jpeg", ".exr")):
                        source_paths.append(os.path.join(tex_dir, fname))
            else:
                return {"ok": False, "output": "", "error": f"Папка текстур не найдена: {tex_dir}"}

            if not source_paths:
                return {"ok": False, "output": "", "error": "Подходящие текстуры не найдены."}

            tasks = []
            for src_fp in source_paths:
                t = unreal.AssetImportTask()
                t.filename = os.path.abspath(src_fp).replace("\\", "/")
                t.destination_path = dest_path
                t.replace_existing = True
                t.automated = True
                t.save = True
                tasks.append(t)

            unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks(tasks)
            imported = []
            configured_textures = []
            for t in tasks:
                for p in getattr(t, "imported_object_paths", []) or []:
                    tex = unreal.EditorAssetLibrary.load_asset(p)
                    if tex and isinstance(tex, unreal.Texture2D) and auto_flags:
                        flag_info = _apply_ue5_texture_flags(tex, flip_normal_green=flip_normal_green)
                        unreal.EditorAssetLibrary.save_loaded_asset(tex)
                        configured_textures.append({"path": p, **flag_info})
                    imported.append(p)

            _mark_command(action)
            return {
                "ok": True,
                "output": f"Импортировано текстур UE5: {len(imported)} в {dest_path} (авто-флаги={len(configured_textures)}).",
                "error": "",
                "data": {
                    "importedTextures": imported,
                    "configuredTextures": configured_textures,
                },
            }

        if action == "create_material_instance":
            mi_name = str(payload.get("name", "MI_Hub_Asset")).strip()
            dest_path = str(payload.get("destinationPath", "/Game/Imported/Materials")).strip()
            parent_path = str(payload.get("parentMaterial", "")).strip()
            tex_params = payload.get("textures") or {}
            auto_flags = bool(payload.get("autoFlags", True))
            flip_normal_green = bool(payload.get("flipNormalGreen", False))

            asset_path = f"{dest_path.rstrip('/')}/{mi_name}"
            mi = None
            if unreal.EditorAssetLibrary.does_asset_exist(asset_path):
                mi = unreal.EditorAssetLibrary.load_asset(asset_path)
            else:
                factory = unreal.MaterialInstanceConstantFactoryNew()
                mi = unreal.AssetToolsHelpers.get_asset_tools().create_asset(
                    mi_name, dest_path, unreal.MaterialInstanceConstant, factory
                )

            if mi is None:
                return {"ok": False, "output": "", "error": f"Не удалось создать MaterialInstance {asset_path}"}

            if parent_path:
                parent_mat = unreal.EditorAssetLibrary.load_asset(parent_path)
                if parent_mat:
                    unreal.MaterialEditingLibrary.set_material_instance_parent(mi, parent_mat)

            has_opacity_tex = False
            if isinstance(tex_params, dict):
                for param_name, tex_asset_path in tex_params.items():
                    tex = unreal.EditorAssetLibrary.load_asset(str(tex_asset_path))
                    if tex:
                        p_low = str(param_name).lower()
                        if any(tok in p_low for tok in ("opacity", "mask", "alpha")):
                            has_opacity_tex = True
                        if auto_flags and isinstance(tex, unreal.Texture2D):
                            role_hint = (
                                "normal" if "norm" in p_low
                                else ("orm" if any(tok in p_low for tok in ("orm", "mask", "opacity", "alpha", "rough", "metal", "ao")) else "")
                            )
                            _apply_ue5_texture_flags(tex, role_hint=role_hint, flip_normal_green=flip_normal_green)
                            unreal.EditorAssetLibrary.save_loaded_asset(tex)
                        unreal.MaterialEditingLibrary.set_material_instance_texture_parameter_value(
                            mi, str(param_name), tex
                        )

            blend_applied = None
            if _should_use_masked_blend(payload, mi_name, tex_params if isinstance(tex_params, dict) else {}, has_opacity_tex):
                two_sided = bool(payload.get("twoSided", payload.get("doubleSided", True)))
                clip_val = _ue_safe_float(payload.get("opacityMaskClipValue", payload.get("alphaCutoff", 0.333)), 0.333)
                if _apply_ue5_blend_masked(mi, two_sided=two_sided, clip_value=clip_val):
                    blend_applied = "BLEND_Masked"

            with contextlib.suppress(Exception):
                unreal.MaterialEditingLibrary.update_material_instance(mi)
            unreal.EditorAssetLibrary.save_loaded_asset(mi)
            _mark_command(action)
            return {
                "ok": True,
                "output": f"MaterialInstance настроен и сохранен: {asset_path}" + (f" ({blend_applied})" if blend_applied else ""),
                "error": "",
                "data": {"materialInstancePath": asset_path, "blendMode": blend_applied},
            }

        if action == "apply_materials_spec":
            spec_path = str(payload.get("specPath", "")).strip()
            dest_path = str(payload.get("destinationPath", "/Game/Imported/Materials")).strip()
            textures_dest = str(payload.get("texturesDestination", "/Game/Imported/Textures")).strip()
            parent_path = str(payload.get("parentMaterial", "")).strip()
            auto_flags = bool(payload.get("autoFlags", True))
            flip_normal_green = bool(payload.get("flipNormalGreen", False))

            if not spec_path or not os.path.exists(spec_path):
                return {"ok": False, "output": "", "error": f"Файл materials_spec.json не найден: {spec_path}"}

            with open(spec_path, "r", encoding="utf-8") as fh:
                spec_data = json.load(fh)
            materials = spec_data.get("materials", [])
            if not materials:
                return {"ok": True, "output": "Список материалов в materials_spec.json пуст.", "error": ""}

            tex_assets: list[str] = []
            with contextlib.suppress(Exception):
                tex_assets = list(unreal.EditorAssetLibrary.list_assets(textures_dest, recursive=True))

            created_mats: list[str] = []
            masked_mats: list[str] = []
            configured_textures: list[dict] = []
            configured_paths_seen: set[str] = set()

            for m in materials:
                mi_name = str(m.get("name", "MI_Hub_Mat")).strip() or "MI_Hub_Mat"
                asset_path = f"{dest_path.rstrip('/')}/{mi_name}"
                mi = (
                    unreal.EditorAssetLibrary.load_asset(asset_path)
                    if unreal.EditorAssetLibrary.does_asset_exist(asset_path)
                    else unreal.AssetToolsHelpers.get_asset_tools().create_asset(
                        mi_name, dest_path, unreal.MaterialInstanceConstant, unreal.MaterialInstanceConstantFactoryNew()
                    )
                )
                if mi is None:
                    continue

                mat_parent = str(m.get("parentMaterial") or parent_path).strip()
                if mat_parent:
                    parent_mat = unreal.EditorAssetLibrary.load_asset(mat_parent)
                    if parent_mat:
                        unreal.MaterialEditingLibrary.set_material_instance_parent(mi, parent_mat)

                with contextlib.suppress(Exception):
                    unreal.MaterialEditingLibrary.set_material_instance_scalar_parameter_value(mi, "Roughness", float(m.get("roughness", 0.5)))
                    unreal.MaterialEditingLibrary.set_material_instance_scalar_parameter_value(mi, "Metallic", float(m.get("metallic", 0.0)))
                    unreal.MaterialEditingLibrary.set_material_instance_scalar_parameter_value(mi, "Specular", float(m.get("specular", 0.5)))
                    em_strength = float(m.get("emissionStrength", 0.0))
                    if em_strength > 0.0:
                        unreal.MaterialEditingLibrary.set_material_instance_scalar_parameter_value(mi, "EmissiveStrength", em_strength)
                        ec = m.get("emissionColor", [0.0, 0.0, 0.0, 1.0])
                        unreal.MaterialEditingLibrary.set_material_instance_vector_parameter_value(
                            mi, "EmissiveColor", unreal.LinearColor(ec[0], ec[1], ec[2], ec[3] if len(ec) > 3 else 1.0)
                        )
                    bc = m.get("baseColor", [0.8, 0.8, 0.8, 1.0])
                    unreal.MaterialEditingLibrary.set_material_instance_vector_parameter_value(
                        mi, "BaseColor", unreal.LinearColor(bc[0], bc[1], bc[2], bc[3] if len(bc) > 3 else 1.0)
                    )

                m_tex_map = m.get("textures") if isinstance(m.get("textures"), dict) else {}
                mat_stem = mi_name.replace("MI_", "").replace("M_", "").lower()
                has_opacity_tex = False

                slot_defs = (
                    (("baseColor", "albedo", "diffuse"), ("_D", "_ALBEDO", "_BASECOLOR"), "BaseColor", "albedo"),
                    (("normal", "normalMap"), ("_N", "_NORM", "_NORMAL"), "Normal", "normal"),
                    (("orm", "arm", "roughness", "metallic", "ao"), ("_ORM", "_ARM", "_MRA"), "ORM", "orm"),
                    (("opacityMask", "opacity", "mask", "alpha", "cutout"), ("_M", "_MASK", "_OPACITY", "_ALPHA"), "OpacityMask", "orm"),
                )

                for spec_keys, suffixes, param_name, role_hint in slot_defs:
                    matched = None
                    for sk in spec_keys:
                        val = m_tex_map.get(sk)
                        if val and str(val).startswith("/Game"):
                            matched = str(val)
                            break
                    if matched is None:
                        matched = _match_ue5_texture_asset(tex_assets, mat_stem, suffixes)
                    if matched:
                        tex_obj = unreal.EditorAssetLibrary.load_asset(matched)
                        if tex_obj:
                            if param_name == "OpacityMask":
                                has_opacity_tex = True
                            if auto_flags and isinstance(tex_obj, unreal.Texture2D):
                                flag_info = _apply_ue5_texture_flags(tex_obj, role_hint=role_hint, flip_normal_green=flip_normal_green)
                                unreal.EditorAssetLibrary.save_loaded_asset(tex_obj)
                                if matched not in configured_paths_seen:
                                    configured_paths_seen.add(matched)
                                    configured_textures.append({"path": matched, **flag_info})
                            with contextlib.suppress(Exception):
                                unreal.MaterialEditingLibrary.set_material_instance_texture_parameter_value(mi, param_name, tex_obj)

                if _should_use_masked_blend(m, mi_name, m_tex_map, has_opacity_tex):
                    two_sided = bool(m.get("twoSided", m.get("doubleSided", True)))
                    clip_val = _ue_safe_float(m.get("opacityMaskClipValue", m.get("alphaCutoff", m.get("cutoutOpacity", 0.333))), 0.333)
                    clip_val = max(0.01, min(0.99, clip_val))
                    if _apply_ue5_blend_masked(mi, two_sided=two_sided, clip_value=clip_val):
                        masked_mats.append(asset_path)
                    with contextlib.suppress(Exception):
                        unreal.MaterialEditingLibrary.set_material_instance_scalar_parameter_value(mi, "OpacityMaskClipValue", clip_val)
                        if has_opacity_tex:
                            unreal.MaterialEditingLibrary.set_material_instance_scalar_parameter_value(mi, "UseOpacityMask", 1.0)

                with contextlib.suppress(Exception):
                    unreal.MaterialEditingLibrary.update_material_instance(mi)
                unreal.EditorAssetLibrary.save_loaded_asset(mi)
                created_mats.append(asset_path)

            _mark_command(action)
            return {
                "ok": True,
                "output": f"Собрано UE5 MaterialInstance по materials_spec.json: {len(created_mats)} шт. (BLEND_Masked={len(masked_mats)}, авто-флагов текстур={len(configured_textures)}).",
                "error": "",
                "data": {
                    "materials": created_mats,
                    "maskedMaterials": masked_mats,
                    "configuredTextures": configured_textures,
                },
            }

        if action == "export_fbx":
            return _export_fbx_ue5(payload)

        if action == "capture_qa_views":
            return {
                "ok": False,
                "output": "",
                "error": "capture_qa_views требует асинхронного выполнения через Slate post-tick callback (_slate_tick).",
            }

    return {"ok": False, "output": "", "error": f"Неизвестное действие UE5: {action}"}


def _classify_ue5_texture_role(name_or_path: str) -> str:
    stem = os.path.splitext(str(name_or_path or "").replace("\\", "/").split("/")[-1])[0].upper()
    if any(stem.endswith(s) for s in ("_N", "_NORM", "_NRM", "_NORMAL", "_NORMALMAP", "_DX", "_DDN")):
        return "normal"
    if any(stem.endswith(s) for s in ("_ORM", "_ARM", "_MRA", "_MASK", "_MASKS", "_M", "_OPACITY", "_ALPHA", "_ROUGHNESS", "_ROUGH", "_R", "_METALLIC", "_METAL", "_AO", "_OCCLUSION", "_SPECULAR")):
        return "orm"
    if any(stem.endswith(s) for s in ("_D", "_DIFFUSE", "_ALBEDO", "_BASECOLOR", "_BC", "_COLOR", "_C", "_E", "_EMISSIVE", "_EMISSION")):
        return "albedo"
    return "default"


def _apply_ue5_texture_flags(tex, role_hint: str = "", flip_normal_green: bool = False) -> dict:
    role = role_hint or _classify_ue5_texture_role(tex.get_name() if hasattr(tex, "get_name") else "")
    srgb = True
    compression_label = "TC_Default"
    compression_enum = None

    with contextlib.suppress(Exception):
        tex.modify()

    if role == "normal":
        srgb = False
        compression_label = "TC_Normalmap"
        compression_enum = getattr(unreal.TextureCompressionSettings, "TC_NORMALMAP", None)
        if flip_normal_green:
            with contextlib.suppress(Exception):
                tex.set_editor_property("flip_green_channel", True)
    elif role == "orm":
        srgb = False
        compression_label = "TC_Masks"
        compression_enum = getattr(unreal.TextureCompressionSettings, "TC_MASKS", None)

    if role in ("normal", "orm"):
        with contextlib.suppress(Exception):
            tex.set_editor_property("srgb", False)
        with contextlib.suppress(Exception):
            tex.srgb = False
        if compression_enum is not None:
            with contextlib.suppress(Exception):
                tex.set_editor_property("compression_settings", compression_enum)
            with contextlib.suppress(Exception):
                tex.compression_settings = compression_enum

    return {
        "role": role,
        "srgb": srgb,
        "compressionSettings": compression_label,
    }


def _match_ue5_texture_asset(tex_assets: list[str], mat_stem: str, suffixes: tuple[str, ...]) -> str | None:
    if not tex_assets:
        return None
    if mat_stem:
        for tp in tex_assets:
            base = tp.split("/")[-1].split(".")[0]
            upper = base.upper()
            if mat_stem in base.lower() and any(upper.endswith(suf) for suf in suffixes):
                return tp
    for tp in tex_assets:
        upper = tp.split("/")[-1].split(".")[0].upper()
        if any(upper.endswith(suf) for suf in suffixes):
            return tp
    return None


def _should_use_masked_blend(mat_spec: dict, mi_name: str, tex_map: dict, has_opacity_tex: bool) -> bool:
    blend_str = str(mat_spec.get("blendMode") or mat_spec.get("alphaMode") or "").strip().lower()
    if blend_str in ("opaque", "blend_opaque"):
        return False
    if blend_str in ("masked", "blend_masked", "mask", "alpha_clip", "alphaclip", "cutout"):
        return True
    if bool(mat_spec.get("isMasked", False)) or bool(mat_spec.get("hasOpacityMask", False)) or bool(mat_spec.get("alphaClip", False)):
        return True
    if has_opacity_tex:
        return True
    if isinstance(tex_map, dict) and any(k.lower() in ("opacity", "opacitymask", "mask", "alpha", "cutout") and tex_map.get(k) for k in tex_map):
        return True
    cutout_val = mat_spec.get("cutoutOpacity")
    if cutout_val is not None and _ue_safe_float(cutout_val, 1.0) < 0.99:
        return True
    low_name = mi_name.lower()
    return any(tok in low_name for tok in ("hair", "lash", "eyelash", "brow", "eyebrow", "beard", "fur", "feather", "lace", "foliage", "leaf", "leaves", "veil", "cutout", "alpha"))


def _apply_ue5_blend_masked(mi, two_sided: bool = True, clip_value: float = 0.333) -> bool:
    applied = False
    blend_masked = getattr(unreal.BlendMode, "BLEND_MASKED", None)
    if blend_masked is None:
        return False

    with contextlib.suppress(Exception):
        mi.modify()

    if isinstance(mi, getattr(unreal, "MaterialInstance", object)):
        with contextlib.suppress(Exception):
            overrides = mi.get_editor_property("base_property_overrides")
            overrides.set_editor_property("override_blend_mode", True)
            overrides.set_editor_property("blend_mode", blend_masked)
            if two_sided:
                overrides.set_editor_property("override_two_sided", True)
                overrides.set_editor_property("two_sided", True)
            overrides.set_editor_property("override_opacity_mask_clip_value", True)
            overrides.set_editor_property("opacity_mask_clip_value", float(clip_value))
            mi.set_editor_property("base_property_overrides", overrides)
            applied = True

    if not applied:
        with contextlib.suppress(Exception):
            mi.set_editor_property("blend_mode", blend_masked)
            if two_sided:
                mi.set_editor_property("two_sided", True)
            mi.set_editor_property("opacity_mask_clip_value", float(clip_value))
            applied = True

    return applied


def _resolve_ue5_skeleton(payload: dict):
    skel_path = str(payload.get("skeletonPath") or payload.get("skeleton") or "").strip()
    if skel_path:
        loaded = unreal.EditorAssetLibrary.load_asset(skel_path)
        if loaded is None:
            raise ValueError(f"Skeleton UE5 не найден по пути: {skel_path}")
        if isinstance(loaded, unreal.Skeleton):
            return loaded, str(loaded.get_path_name())
        sk = getattr(loaded, "skeleton", None)
        if sk is not None:
            return sk, str(sk.get_path_name())
        raise ValueError(f"Ассет '{skel_path}' не является Skeleton или SkeletalMesh.")

    target_hint = str(payload.get("target") or payload.get("armatureName") or "").strip() or None
    if target_hint:
        actor, sk_comp, _ = _find_target_skeletal_actor(target_hint)
        if sk_comp is not None:
            sk_mesh = getattr(sk_comp, "skinned_asset", None) or getattr(sk_comp, "skeletal_mesh", None)
            sk = getattr(sk_mesh, "skeleton", None) if sk_mesh is not None else None
            if sk is not None:
                return sk, str(sk.get_path_name())

    with contextlib.suppress(Exception):
        for asset in unreal.EditorUtilityLibrary.get_selected_assets() or []:
            if isinstance(asset, unreal.Skeleton):
                return asset, str(asset.get_path_name())
            sk = getattr(asset, "skeleton", None)
            if sk is not None:
                return sk, str(sk.get_path_name())

    actor, sk_comp, _ = _find_target_skeletal_actor(None)
    if sk_comp is not None:
        sk_mesh = getattr(sk_comp, "skinned_asset", None) or getattr(sk_comp, "skeletal_mesh", None)
        sk = getattr(sk_mesh, "skeleton", None) if sk_mesh is not None else None
        if sk is not None:
            return sk, str(sk.get_path_name())

    raise ValueError("Для import_animation_fbx требуется указать skeletonPath (или выделить Skeleton/SkeletalMesh).")


def _import_animation_fbx_ue5(payload: dict) -> dict:
    fbx_path = str(payload.get("path") or payload.get("fbxPath") or "").strip()
    if not fbx_path or not os.path.exists(fbx_path):
        return {"ok": False, "output": "", "error": f"FBX-файл анимации не найден: {fbx_path}"}

    try:
        skeleton, skeleton_path = _resolve_ue5_skeleton(payload)
    except Exception as exc:
        return {"ok": False, "output": "", "error": str(exc)}

    dest_path = str(payload.get("destinationPath", "/Game/Imported/Animations")).strip() or "/Game/Imported/Animations"
    dest_name = str(payload.get("destinationName", "")).strip()
    if not dest_name:
        dest_name = os.path.splitext(os.path.basename(fbx_path))[0]

    task = unreal.AssetImportTask()
    task.filename = os.path.abspath(fbx_path).replace("\\", "/")
    task.destination_path = dest_path
    task.destination_name = dest_name
    task.replace_existing = bool(payload.get("replaceExisting", True))
    task.automated = True
    task.save = True

    options = unreal.FbxImportUI()
    options.import_mesh = False
    options.import_as_skeletal = False
    options.import_animations = True
    options.import_materials = False
    options.import_textures = False
    options.skeleton = skeleton
    with contextlib.suppress(Exception):
        options.mesh_type_to_import = unreal.FBXImportType.FBXIT_ANIMATION

    anim_data = getattr(options, "anim_sequence_import_data", None)
    if anim_data is not None:
        with contextlib.suppress(Exception):
            anim_data.import_bone_tracks = True
        with contextlib.suppress(Exception):
            anim_data.import_custom_attribute = bool(payload.get("importMorphs", payload.get("importCustomAttribute", True)))
        with contextlib.suppress(Exception):
            anim_data.import_meshes_in_bone_hierarchy = False
        with contextlib.suppress(Exception):
            anim_data.snap_to_closest_frame_boundary = bool(payload.get("snapToClosestFrameBoundary", True))
        with contextlib.suppress(Exception):
            anim_data.convert_scene = bool(payload.get("convertScene", True))
        with contextlib.suppress(Exception):
            anim_data.convert_scene_unit = bool(payload.get("convertSceneUnit", False))
        with contextlib.suppress(Exception):
            anim_data.do_not_import_curve_with_zero = False
        with contextlib.suppress(Exception):
            anim_data.remove_redundant_keys = bool(payload.get("removeRedundantKeys", False))

        len_mode = str(payload.get("animationLength", "exported_time")).strip().lower()
        with contextlib.suppress(Exception):
            if len_mode in ("animated", "animated_time"):
                anim_data.animation_length = unreal.FBXAnimationLengthImportType.FBXALIT_ANIMATED_TIME
            elif len_mode in ("range", "set_range"):
                anim_data.animation_length = unreal.FBXAnimationLengthImportType.FBXALIT_SET_RANGE
                if "startFrame" in payload and "endFrame" in payload:
                    anim_data.frame_import_range = unreal.Int32Interval(
                        min=int(payload["startFrame"]),
                        max=int(payload["endFrame"]),
                    )
            else:
                anim_data.animation_length = unreal.FBXAnimationLengthImportType.FBXALIT_EXPORTED_TIME

        fps_val = payload.get("fps", payload.get("sampleRate"))
        if fps_val is not None:
            with contextlib.suppress(Exception):
                anim_data.use_default_sample_rate = False
                anim_data.custom_sample_rate = max(1, min(240, int(fps_val)))

    task.options = options
    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])

    imported_paths = list(task.imported_object_paths) if getattr(task, "imported_object_paths", None) else []
    fallback_asset_path = f"{dest_path.rstrip('/')}/{dest_name}"
    if not imported_paths and unreal.EditorAssetLibrary.does_asset_exist(fallback_asset_path):
        imported_paths = [fallback_asset_path]

    if not imported_paths:
        return {"ok": False, "output": "", "error": f"Не удалось импортировать AnimSequence из '{fbx_path}' на Skeleton '{skeleton_path}'."}

    anim_seq_path = imported_paths[0]
    anim_seq = None
    num_frames = None
    play_length = None
    with contextlib.suppress(Exception):
        anim_seq = unreal.EditorAssetLibrary.load_asset(anim_seq_path)
        if anim_seq is not None:
            unreal.EditorAssetLibrary.save_loaded_asset(anim_seq)
            with contextlib.suppress(Exception):
                num_frames = int(anim_seq.get_number_of_sampled_keys())
            with contextlib.suppress(Exception):
                play_length = round(float(anim_seq.get_play_length()), 4)

    applied_to_actor = None
    if bool(payload.get("applyToTarget", False)) and anim_seq is not None:
        target_hint = str(payload.get("target") or payload.get("armatureName") or "").strip() or None
        actor, sk_comp, _ = _find_target_skeletal_actor(target_hint)
        if actor is not None and sk_comp is not None:
            with contextlib.suppress(Exception):
                sk_comp.set_animation_mode(unreal.AnimationMode.ANIMATION_SINGLE_NODE)
                sk_comp.set_animation(anim_seq)
                applied_to_actor = actor.get_actor_label()

    _mark_command("import_animation_fbx")
    return {
        "ok": True,
        "output": f"AnimSequence импортирована в UE5 ({anim_seq_path}) на Skeleton {skeleton_path}.",
        "error": "",
        "data": {
            "importedPaths": imported_paths,
            "animSequencePath": anim_seq_path,
            "skeletonPath": skeleton_path,
            "numFrames": num_frames,
            "playLengthSeconds": play_length,
            "appliedToActor": applied_to_actor,
            "coordinateSystem": {
                "upAxis": "+Z",
                "forwardAxis": "+X",
                "unitScaleCm": 1.0,
            },
        },
    }


def _get_static_mesh_uv_count(static_mesh) -> int | None:
    with contextlib.suppress(Exception):
        if hasattr(static_mesh, "get_num_uv_channels"):
            return int(static_mesh.get_num_uv_channels(0))
    with contextlib.suppress(Exception):
        subsys = unreal.get_editor_subsystem(unreal.StaticMeshEditorSubsystem)
        if subsys is not None and hasattr(subsys, "get_num_uv_channels"):
            return int(subsys.get_num_uv_channels(static_mesh, 0))
    with contextlib.suppress(Exception):
        if hasattr(unreal, "EditorStaticMeshLibrary"):
            return int(unreal.EditorStaticMeshLibrary.get_num_uv_channels(static_mesh, 0))
    return None


def _get_skeletal_mesh_uv_count(sk_mesh) -> int | None:
    with contextlib.suppress(Exception):
        if hasattr(unreal, "EditorSkeletalMeshLibrary") and hasattr(unreal.EditorSkeletalMeshLibrary, "get_num_uv_channels"):
            return int(unreal.EditorSkeletalMeshLibrary.get_num_uv_channels(sk_mesh, 0))
    with contextlib.suppress(Exception):
        if hasattr(sk_mesh, "get_num_uv_channels"):
            return int(sk_mesh.get_num_uv_channels(0))
    return None


def _check_ue5_material_texture_flags(mat_iface, asset_label: str) -> list[dict]:
    findings: list[dict] = []
    if mat_iface is None or not isinstance(mat_iface, getattr(unreal, "MaterialInstance", object)):
        return findings
    with contextlib.suppress(Exception):
        param_names = list(unreal.MaterialEditingLibrary.get_texture_parameter_names(mat_iface) or [])
        for pname in param_names:
            tex = unreal.MaterialEditingLibrary.get_material_instance_texture_parameter_value(mat_iface, pname)
            if tex is None or not isinstance(tex, unreal.Texture2D):
                continue
            tex_name = str(tex.get_name())
            role = _classify_ue5_texture_role(tex_name)
            p_low = str(pname).lower()
            if role == "default":
                if "norm" in p_low:
                    role = "normal"
                elif any(tok in p_low for tok in ("orm", "mask", "opacity", "alpha", "rough", "metal", "ao")):
                    role = "orm"

            srgb = bool(tex.get_editor_property("srgb")) if hasattr(tex, "get_editor_property") else bool(getattr(tex, "srgb", True))
            comp = str(tex.get_editor_property("compression_settings") if hasattr(tex, "get_editor_property") else getattr(tex, "compression_settings", ""))
            if role == "normal":
                if srgb or "NORMALMAP" not in comp.upper():
                    findings.append({
                        "code": "texture_normal_flag_mismatch",
                        "severity": "warning",
                        "object": asset_label,
                        "zone": f"{mat_iface.get_name()}.{pname}",
                        "detail": f"Текстура нормалей '{tex_name}' имеет sRGB={srgb}, compression={comp} (ожидалось sRGB=False, TC_Normalmap).",
                    })
            elif role == "orm":
                if srgb or ("MASKS" not in comp.upper() and "GRAYSCALE" not in comp.upper()):
                    findings.append({
                        "code": "texture_mask_flag_mismatch",
                        "severity": "warning",
                        "object": asset_label,
                        "zone": f"{mat_iface.get_name()}.{pname}",
                        "detail": f"Маска/ORM '{tex_name}' имеет sRGB={srgb}, compression={comp} (ожидалось sRGB=False, TC_Masks).",
                    })
    return findings


def _collect_ue5_qa_targets(payload: dict) -> tuple[list[tuple[str, object]], list[object]]:
    mesh_assets: list[tuple[str, object]] = []
    seen_paths: set[str] = set()
    level_actors: list[object] = []

    def _add_asset(obj) -> None:
        if obj is None:
            return
        if not isinstance(obj, (unreal.SkeletalMesh, unreal.StaticMesh)):
            return
        p = str(obj.get_path_name())
        if p not in seen_paths:
            seen_paths.add(p)
            mesh_assets.append((p, obj))

    explicit_paths: list[str] = []
    for k in ("assetPath", "objectPath"):
        v = str(payload.get(k) or "").strip()
        if v:
            explicit_paths.append(v)
    if isinstance(payload.get("assets"), list):
        for v in payload["assets"]:
            s = str(v or "").strip()
            if s:
                explicit_paths.append(s)

    for ap in explicit_paths:
        obj = unreal.EditorAssetLibrary.load_asset(ap)
        if obj is not None:
            _add_asset(obj)

    target_name = str(payload.get("target") or "").strip()
    actor_subsys = None
    with contextlib.suppress(Exception):
        actor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)

    if not mesh_assets and target_name and actor_subsys is not None:
        t_low = target_name.lower()
        for a in list(actor_subsys.get_all_level_actors() or []):
            if a.get_actor_label().lower() == t_low or a.get_name().lower() == t_low:
                level_actors.append(a)
                for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
                    for comp in list(a.get_components_by_class(comp_cls) or []):
                        m_obj = getattr(comp, "skinned_asset", None) or getattr(comp, "skeletal_mesh", None) or getattr(comp, "static_mesh", None)
                        _add_asset(m_obj)

    if not mesh_assets and not explicit_paths and not target_name:
        with contextlib.suppress(Exception):
            for asset in unreal.EditorUtilityLibrary.get_selected_assets() or []:
                _add_asset(asset)

    if not mesh_assets and not explicit_paths and actor_subsys is not None:
        sel_actors = list(actor_subsys.get_selected_level_actors() or [])
        target_actors = sel_actors if sel_actors else list(actor_subsys.get_all_level_actors() or [])[:60]
        for a in target_actors:
            has_mesh_comp = False
            for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
                for comp in list(a.get_components_by_class(comp_cls) or []):
                    m_obj = getattr(comp, "skinned_asset", None) or getattr(comp, "skeletal_mesh", None) or getattr(comp, "static_mesh", None)
                    if m_obj is not None:
                        has_mesh_comp = True
                        _add_asset(m_obj)
            if has_mesh_comp:
                level_actors.append(a)

    if not mesh_assets and not explicit_paths and not target_name:
        with contextlib.suppress(Exception):
            for ap in unreal.EditorAssetLibrary.list_assets("/Game/Imported", recursive=True)[:60]:
                loaded = unreal.EditorAssetLibrary.load_asset(ap)
                _add_asset(loaded)

    return mesh_assets, level_actors


def _validate_ue5_asset_ue5(payload: dict) -> dict:
    max_slots = max(1, int(payload.get("maxMaterialSlots", 8)))
    strict_slot_limit = bool(payload.get("strictMaterialLimit", False))
    require_physics = bool(payload.get("requirePhysicsAsset", True))
    require_uv1 = bool(payload.get("requireUv1", False))
    require_skeleton = bool(payload.get("requireSkeleton", True))
    check_textures = bool(payload.get("checkTextures", True))
    check_collision = bool(payload.get("checkCollision", True))

    mesh_assets, level_actors = _collect_ue5_qa_targets(payload)
    if not mesh_assets and not level_actors:
        return {"ok": False, "output": "", "error": "Нет SkeletalMesh/StaticMesh ассетов или акторов для validate_ue5_asset."}

    issues: list[dict] = []
    missing_physics_assets: list[str] = []
    missing_uv1_assets: list[str] = []
    empty_slot_items: list[str] = []
    slot_overflow_assets: list[str] = []
    texture_flag_issues = 0
    skeletal_checked = 0
    static_checked = 0

    def _add_issue(code: str, severity: str, obj_name: str, zone: str, detail: str) -> None:
        issues.append({
            "code": code,
            "severity": severity,
            "object": obj_name,
            "zone": zone,
            "detail": detail,
        })

    for asset_path, asset_obj in mesh_assets:
        asset_name = str(asset_obj.get_name())
        if isinstance(asset_obj, unreal.SkeletalMesh):
            skeletal_checked += 1
            if require_skeleton:
                skel = None
                with contextlib.suppress(Exception):
                    skel = asset_obj.get_editor_property("skeleton") or getattr(asset_obj, "skeleton", None)
                if skel is None:
                    _add_issue("missing_skeleton", "error", asset_path, "skeleton", f"У SkeletalMesh '{asset_name}' не назначен Skeleton.")

            phys = None
            with contextlib.suppress(Exception):
                phys = asset_obj.get_editor_property("physics_asset") or getattr(asset_obj, "physics_asset", None)
            if phys is None:
                missing_physics_assets.append(asset_path)
                _add_issue(
                    "missing_physics_asset",
                    "error" if require_physics else "warning",
                    asset_path,
                    "physics_asset",
                    f"У SkeletalMesh '{asset_name}' отсутствует PhysicsAsset (физические коллизии/рэгдолл).",
                )
            else:
                with contextlib.suppress(Exception):
                    bodies = list(phys.get_editor_property("skeletal_body_setups") or [])
                    if len(bodies) == 0:
                        _add_issue(
                            "empty_physics_asset_bodies",
                            "warning",
                            asset_path,
                            "physics_asset",
                            f"PhysicsAsset '{phys.get_name()}' у '{asset_name}' не содержит ни одного тела коллизии.",
                        )

            uv_cnt = _get_skeletal_mesh_uv_count(asset_obj)
            if uv_cnt is not None and uv_cnt < 1:
                _add_issue("missing_uv0", "error", asset_path, "uv0", f"У SkeletalMesh '{asset_name}' отсутствуют UV-каналы.")

            slots = []
            with contextlib.suppress(Exception):
                slots = list(asset_obj.get_editor_property("materials") or getattr(asset_obj, "materials", []) or [])
            if len(slots) == 0:
                empty_slot_items.append(f"{asset_name}:no_slots")
                _add_issue("no_materials", "error", asset_path, "materials", f"У SkeletalMesh '{asset_name}' отсутствуют слоты материалов.")
            else:
                if len(slots) > max_slots:
                    slot_overflow_assets.append(f"{asset_path} ({len(slots)})")
                    _add_issue(
                        "material_slot_overflow",
                        "error" if strict_slot_limit else "warning",
                        asset_path,
                        "materials",
                        f"Перебор слотов материалов у '{asset_name}': {len(slots)} > {max_slots} (рекомендуется слияние Draw Call).",
                    )
                for s_idx, slot in enumerate(slots):
                    slot_name = str(getattr(slot, "material_slot_name", f"slot_{s_idx}"))
                    mat_iface = getattr(slot, "material_interface", None)
                    if mat_iface is None and hasattr(slot, "get_editor_property"):
                        with contextlib.suppress(Exception):
                            mat_iface = slot.get_editor_property("material_interface")
                    if mat_iface is None:
                        empty_slot_items.append(f"{asset_name}[{s_idx}:{slot_name}]")
                        _add_issue(
                            "empty_material_slot",
                            "error",
                            asset_path,
                            slot_name,
                            f"Пустой слот материала [{s_idx}] '{slot_name}' у SkeletalMesh '{asset_name}'.",
                        )
                    elif check_textures:
                        tex_findings = _check_ue5_material_texture_flags(mat_iface, asset_path)
                        texture_flag_issues += len(tex_findings)
                        issues.extend(tex_findings)

        elif isinstance(asset_obj, unreal.StaticMesh):
            static_checked += 1
            uv_cnt = _get_static_mesh_uv_count(asset_obj)
            if uv_cnt is not None:
                if uv_cnt < 1:
                    _add_issue("missing_uv0", "error", asset_path, "uv0", f"У StaticMesh '{asset_name}' отсутствует базовый UV0 (канал 0).")
                if uv_cnt < 2:
                    missing_uv1_assets.append(asset_path)
                    _add_issue(
                        "missing_lightmap_uv1",
                        "error" if require_uv1 else "warning",
                        asset_path,
                        "uv1",
                        f"У StaticMesh '{asset_name}' отсутствует Lightmap UV1 (каналов UV={uv_cnt}, ожидалось >= 2).",
                    )
                else:
                    with contextlib.suppress(Exception):
                        lm_idx = int(asset_obj.get_editor_property("light_map_coordinate_index"))
                        if lm_idx == 0:
                            _add_issue(
                                "lightmap_uv_index_zero",
                                "warning",
                                asset_path,
                                "uv1",
                                f"У StaticMesh '{asset_name}' есть UV1, но LightmapCoordinateIndex=0 (рекомендуется 1).",
                            )

            if check_collision:
                with contextlib.suppress(Exception):
                    bs = asset_obj.get_editor_property("body_setup")
                    agg = bs.get_editor_property("agg_geom") if bs is not None else None
                    prim_cnt = 0
                    if agg is not None:
                        for attr in ("box_elems", "sphere_elems", "sphyl_elems", "convex_elems", "tapered_capsule_elems"):
                            prim_cnt += len(list(getattr(agg, attr, []) or []))
                    if prim_cnt == 0:
                        _add_issue(
                            "missing_collision_primitives",
                            "warning",
                            asset_path,
                            "collision",
                            f"У StaticMesh '{asset_name}' не найдены примитивы коллизии (UCX_/UBX_/BodySetup).",
                        )

            slots = []
            with contextlib.suppress(Exception):
                slots = list(asset_obj.get_editor_property("static_materials") or getattr(asset_obj, "static_materials", []) or [])
            if len(slots) == 0:
                empty_slot_items.append(f"{asset_name}:no_slots")
                _add_issue("no_materials", "error", asset_path, "materials", f"У StaticMesh '{asset_name}' отсутствуют слоты материалов.")
            else:
                if len(slots) > max_slots:
                    slot_overflow_assets.append(f"{asset_path} ({len(slots)})")
                    _add_issue(
                        "material_slot_overflow",
                        "error" if strict_slot_limit else "warning",
                        asset_path,
                        "materials",
                        f"Перебор слотов материалов у StaticMesh '{asset_name}': {len(slots)} > {max_slots}.",
                    )
                for s_idx, slot in enumerate(slots):
                    slot_name = str(getattr(slot, "material_slot_name", f"slot_{s_idx}"))
                    mat_iface = getattr(slot, "material_interface", None)
                    if mat_iface is None and hasattr(slot, "get_editor_property"):
                        with contextlib.suppress(Exception):
                            mat_iface = slot.get_editor_property("material_interface")
                    if mat_iface is None:
                        empty_slot_items.append(f"{asset_name}[{s_idx}:{slot_name}]")
                        _add_issue(
                            "empty_material_slot",
                            "error",
                            asset_path,
                            slot_name,
                            f"Пустой слот материала [{s_idx}] '{slot_name}' у StaticMesh '{asset_name}'.",
                        )
                    elif check_textures:
                        tex_findings = _check_ue5_material_texture_flags(mat_iface, asset_path)
                        texture_flag_issues += len(tex_findings)
                        issues.extend(tex_findings)

    for actor in level_actors:
        a_label = str(actor.get_actor_label())
        for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
            for comp in list(actor.get_components_by_class(comp_cls) or []):
                n_mats = int(comp.get_num_materials()) if hasattr(comp, "get_num_materials") else 0
                if n_mats > max_slots:
                    _add_issue(
                        "component_material_slot_overflow",
                        "warning",
                        a_label,
                        comp.get_name(),
                        f"Компонент '{comp.get_name()}' актора '{a_label}' имеет {n_mats} слотов (> {max_slots}).",
                    )
                for m_idx in range(n_mats):
                    if comp.get_material(m_idx) is None:
                        empty_slot_items.append(f"{a_label}.{comp.get_name()}[{m_idx}]")
                        _add_issue(
                            "empty_component_material_slot",
                            "error",
                            a_label,
                            f"{comp.get_name()}[{m_idx}]",
                            f"Пустой override-слот материала [{m_idx}] на компоненте '{comp.get_name()}'.",
                        )

    error_count = sum(1 for it in issues if it.get("severity") == "error")
    warning_count = sum(1 for it in issues if it.get("severity") == "warning")
    passed = error_count == 0
    summary = (
        f"QA-проверка UE5 пройдена (ассетов={len(mesh_assets)}, ошибок=0, предупреждений={warning_count})."
        if passed
        else (
            f"QA-проверка UE5 выявила {error_count} ошибок и {warning_count} предупреждений "
            f"(PhysicsAsset={len(missing_physics_assets)}, UV1={len(missing_uv1_assets)}, "
            f"Пустые слоты={len(empty_slot_items)}, Перебор слотов={len(slot_overflow_assets)})."
        )
    )

    _mark_command("validate_ue5_asset")
    return {
        "ok": True,
        "output": summary,
        "error": "",
        "data": {
            "passed": passed,
            "strictPassed": len(issues) == 0,
            "issueCount": len(issues),
            "errorCount": error_count,
            "warningCount": warning_count,
            "checkedAssets": len(mesh_assets),
            "skeletalMeshesChecked": skeletal_checked,
            "staticMeshesChecked": static_checked,
            "levelActorsChecked": len(level_actors),
            "maxMaterialSlots": max_slots,
            "missingPhysicsAssets": missing_physics_assets,
            "missingLightmapUv1": missing_uv1_assets,
            "emptyMaterialSlotsCount": len(empty_slot_items),
            "emptyMaterialSlots": empty_slot_items,
            "slotOverflowAssets": slot_overflow_assets,
            "textureFlagIssuesCount": texture_flag_issues,
            "coordinateSystem": {
                "upAxis": "+Z",
                "forwardAxis": "+X",
                "unitScaleCm": 1.0,
            },
            "issues": issues[:80],
        },
    }


def _ue_linear_color_to_rgba(col, fallback: list[float]) -> list[float]:
    if col is None:
        return list(fallback)
    with contextlib.suppress(Exception):
        return [
            round(_ue_safe_float(getattr(col, "r", fallback[0]), fallback[0]), 4),
            round(_ue_safe_float(getattr(col, "g", fallback[1]), fallback[1]), 4),
            round(_ue_safe_float(getattr(col, "b", fallback[2]), fallback[2]), 4),
            round(_ue_safe_float(getattr(col, "a", fallback[3] if len(fallback) > 3 else 1.0), 1.0), 4),
        ]
    return list(fallback)


def _collect_ue5_material_records(payload: dict) -> list[dict]:
    records: list[dict] = []
    seen_paths: set[str] = set()

    def _add_mat(mat_obj, node_name: str = "", slot_idx: int = 0, slot_name: str = "") -> None:
        if mat_obj is None or not isinstance(mat_obj, unreal.MaterialInterface):
            return
        ap = str(mat_obj.get_path_name())
        if ap in seen_paths:
            return
        seen_paths.add(ap)
        records.append({
            "material": mat_obj,
            "assetPath": ap,
            "name": str(mat_obj.get_name()),
            "nodeName": node_name,
            "slotIndex": slot_idx,
            "slotName": slot_name or str(mat_obj.get_name()),
        })

    def _collect_from_mesh(mesh_obj, node_hint: str = "") -> None:
        if mesh_obj is None:
            return
        m_name = node_hint or str(mesh_obj.get_name())
        if isinstance(mesh_obj, unreal.SkeletalMesh):
            slots = list(mesh_obj.get_editor_property("materials") or getattr(mesh_obj, "materials", []) or [])
            for idx, slot in enumerate(slots):
                mi = getattr(slot, "material_interface", None)
                if mi is None and hasattr(slot, "get_editor_property"):
                    with contextlib.suppress(Exception):
                        mi = slot.get_editor_property("material_interface")
                _add_mat(mi, m_name, idx, str(getattr(slot, "material_slot_name", "")))
        elif isinstance(mesh_obj, unreal.StaticMesh):
            slots = list(mesh_obj.get_editor_property("static_materials") or getattr(mesh_obj, "static_materials", []) or [])
            for idx, slot in enumerate(slots):
                mi = getattr(slot, "material_interface", None)
                if mi is None and hasattr(slot, "get_editor_property"):
                    with contextlib.suppress(Exception):
                        mi = slot.get_editor_property("material_interface")
                _add_mat(mi, m_name, idx, str(getattr(slot, "material_slot_name", "")))

    explicit = str(payload.get("materialPath") or payload.get("assetPath") or payload.get("objectPath") or "").strip()
    if explicit:
        obj = unreal.EditorAssetLibrary.load_asset(explicit)
        if isinstance(obj, unreal.MaterialInterface):
            _add_mat(obj)
        elif isinstance(obj, (unreal.SkeletalMesh, unreal.StaticMesh)):
            _collect_from_mesh(obj)

    folder_path = str(payload.get("materialsPath") or payload.get("folder") or "").strip()
    if folder_path:
        with contextlib.suppress(Exception):
            for ap in unreal.EditorAssetLibrary.list_assets(folder_path, recursive=True)[:120]:
                loaded = unreal.EditorAssetLibrary.load_asset(ap)
                if isinstance(loaded, unreal.MaterialInterface):
                    _add_mat(loaded)

    target_name = str(payload.get("target") or "").strip()
    if target_name:
        with contextlib.suppress(Exception):
            actor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
            t_low = target_name.lower()
            for a in list(actor_subsys.get_all_level_actors() or []):
                if a.get_actor_label().lower() == t_low or a.get_name().lower() == t_low:
                    for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
                        for comp in list(a.get_components_by_class(comp_cls) or []):
                            for idx in range(int(comp.get_num_materials())):
                                _add_mat(comp.get_material(idx), a.get_actor_label(), idx)
                    break

    if not records and not explicit and not folder_path and not target_name:
        with contextlib.suppress(Exception):
            for asset in unreal.EditorUtilityLibrary.get_selected_assets() or []:
                if isinstance(asset, unreal.MaterialInterface):
                    _add_mat(asset)
                elif isinstance(asset, (unreal.SkeletalMesh, unreal.StaticMesh)):
                    _collect_from_mesh(asset)

    if not records and not explicit and not folder_path and not target_name:
        with contextlib.suppress(Exception):
            actor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
            for a in list(actor_subsys.get_selected_level_actors() or []):
                for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
                    for comp in list(a.get_components_by_class(comp_cls) or []):
                        for idx in range(int(comp.get_num_materials())):
                            _add_mat(comp.get_material(idx), a.get_actor_label(), idx)

    if not records and not explicit and not folder_path and not target_name:
        with contextlib.suppress(Exception):
            for ap in unreal.EditorAssetLibrary.list_assets("/Game/Imported/Materials", recursive=True)[:100]:
                loaded = unreal.EditorAssetLibrary.load_asset(ap)
                if isinstance(loaded, unreal.MaterialInterface):
                    _add_mat(loaded)

    return records


def _map_ue5_texture_param_slot(param_name: str, tex_name: str) -> str:
    p = param_name.lower()
    if any(tok in p for tok in ("normal", "norm", "nrm", "bump")):
        return "normal"
    if any(tok in p for tok in ("orm", "arm", "mra", "packed")):
        return "orm"
    if any(tok in p for tok in ("opacity", "mask", "alpha", "cutout")):
        return "opacity"
    if any(tok in p for tok in ("roughness", "rough")):
        return "roughness"
    if any(tok in p for tok in ("metallic", "metal")):
        return "metallic"
    if any(tok in p for tok in ("ao", "occlusion", "ambient")):
        return "ao"
    if any(tok in p for tok in ("emissive", "emission", "glow")):
        return "emission"
    if any(tok in p for tok in ("basecolor", "albedo", "diffuse", "color", "tint")):
        return "diffuse"

    role = _classify_ue5_texture_role(tex_name)
    if role == "normal":
        return "normal"
    if role == "orm":
        return "orm"
    if role == "albedo":
        return "diffuse"
    return param_name


def _extract_materials_spec_ue5(payload: dict) -> dict:
    slot_pattern = str(payload.get("slotPattern") or payload.get("filter") or "").strip()
    records = _collect_ue5_material_records(payload)
    if not records:
        return {"ok": False, "output": "", "error": "Не найдено MaterialInstance/Material в UE5 для extract_materials_spec."}

    specs: list[dict] = []
    unique_textures: list[str] = []

    def _reg_tex(path: str) -> str:
        clean = str(path or "").strip().replace("\\", "/")
        if clean and clean not in unique_textures:
            unique_textures.append(clean)
        return clean

    for rec in records:
        mat = rec["material"]
        mat_name = rec["name"]
        if slot_pattern and not fnmatch.fnmatch(mat_name.lower(), slot_pattern.lower()):
            continue

        is_instance = isinstance(mat, unreal.MaterialInstance)
        parent_path = ""
        if is_instance:
            with contextlib.suppress(Exception):
                par = mat.get_editor_property("parent")
                if par is not None:
                    parent_path = str(par.get_path_name())

        scalars: dict[str, float] = {}
        vectors: dict[str, list[float]] = {}
        tex_slots: dict[str, str] = {
            "diffuse": "",
            "roughness": "",
            "metallic": "",
            "normal": "",
            "orm": "",
            "opacity": "",
            "emission": "",
        }
        tex_asset_paths: dict[str, str] = {}
        tex_source_paths: dict[str, str] = {}

        if is_instance:
            s_names: list[str] = []
            with contextlib.suppress(Exception):
                s_names = [str(n) for n in (unreal.MaterialEditingLibrary.get_scalar_parameter_names(mat) or [])]
            for sname in s_names:
                with contextlib.suppress(Exception):
                    scalars[sname] = round(float(unreal.MaterialEditingLibrary.get_material_instance_scalar_parameter_value(mat, sname)), 4)

            v_names: list[str] = []
            with contextlib.suppress(Exception):
                v_names = [str(n) for n in (unreal.MaterialEditingLibrary.get_vector_parameter_names(mat) or [])]
            for vname in v_names:
                with contextlib.suppress(Exception):
                    vec = unreal.MaterialEditingLibrary.get_material_instance_vector_parameter_value(mat, vname)
                    vectors[vname] = _ue_linear_color_to_rgba(vec, [0.8, 0.8, 0.8, 1.0])

            t_names: list[str] = []
            with contextlib.suppress(Exception):
                t_names = [str(n) for n in (unreal.MaterialEditingLibrary.get_texture_parameter_names(mat) or [])]
            for tname in t_names:
                with contextlib.suppress(Exception):
                    tex_obj = unreal.MaterialEditingLibrary.get_material_instance_texture_parameter_value(mat, tname)
                    if tex_obj is None:
                        continue
                    asset_p = str(tex_obj.get_path_name())
                    tex_asset_paths[tname] = asset_p
                    src_p = ""
                    with contextlib.suppress(Exception):
                        imp_data = tex_obj.get_editor_property("asset_import_data")
                        if imp_data is not None and hasattr(imp_data, "get_first_filename"):
                            src_p = str(imp_data.get_first_filename() or "").strip().replace("\\", "/")
                    if src_p:
                        tex_source_paths[tname] = _reg_tex(src_p)
                    slot_key = _map_ue5_texture_param_slot(tname, str(tex_obj.get_name()))
                    tex_slots[slot_key] = asset_p
                    _reg_tex(asset_p)

        scalar_low = {k.lower(): v for k, v in scalars.items()}
        vector_low = {k.lower(): v for k, v in vectors.items()}

        roughness = scalar_low.get("roughness", 0.5)
        metallic = scalar_low.get("metallic", 0.0)
        specular = scalar_low.get("specular", 0.5)
        ior_val = scalar_low.get("ior", 1.5)
        em_strength = scalar_low.get("emissivestrength", scalar_low.get("emissionstrength", 0.0))
        sss_val = scalar_low.get("subsurfaceweight", scalar_low.get("subsurface", 0.0))
        coat_val = scalar_low.get("coatweight", scalar_low.get("clearcoat", 0.0))
        clip_val = scalar_low.get("opacitymaskclipvalue", scalar_low.get("alphacutoff", 0.333))

        base_color = (
            vector_low.get("basecolor")
            or vector_low.get("albedo")
            or vector_low.get("color")
            or vector_low.get("tint")
            or [0.8, 0.8, 0.8, 1.0]
        )
        em_color = vector_low.get("emissivecolor") or vector_low.get("emissioncolor") or [0.0, 0.0, 0.0, 1.0]

        blend_mode_str = "BLEND_Opaque"
        two_sided = False
        with contextlib.suppress(Exception):
            if is_instance:
                overrides = mat.get_editor_property("base_property_overrides")
                if overrides is not None and bool(overrides.get_editor_property("override_blend_mode")):
                    blend_mode_str = str(overrides.get_editor_property("blend_mode"))
                elif hasattr(mat, "get_blend_mode"):
                    blend_mode_str = str(mat.get_blend_mode())
                if overrides is not None and bool(overrides.get_editor_property("override_two_sided")):
                    two_sided = bool(overrides.get_editor_property("two_sided"))
                if overrides is not None and bool(overrides.get_editor_property("override_opacity_mask_clip_value")):
                    clip_val = round(float(overrides.get_editor_property("opacity_mask_clip_value")), 4)
            elif hasattr(mat, "get_blend_mode"):
                blend_mode_str = str(mat.get_blend_mode())

        bm_upper = blend_mode_str.upper()
        if "MASKED" in bm_upper:
            alpha_mode = "mask"
            blend_label = "BLEND_Masked"
        elif "TRANSLUCENT" in bm_upper or "ALPHA" in bm_upper:
            alpha_mode = "blend"
            blend_label = "BLEND_Translucent"
        else:
            alpha_mode = "opaque"
            blend_label = "BLEND_Opaque"

        specs.append({
            "name": mat_name,
            "assetPath": rec["assetPath"],
            "className": mat.get_class().get_name(),
            "parentMaterial": parent_path,
            "nodeName": rec["nodeName"],
            "slotIndex": rec["slotIndex"],
            "slotName": rec["slotName"],
            "baseColor": base_color,
            "metallic": metallic,
            "roughness": roughness,
            "specular": specular,
            "ior": ior_val,
            "emissionColor": em_color,
            "emissionStrength": em_strength,
            "subsurfaceWeight": sss_val,
            "coatWeight": coat_val,
            "alpha": base_color[3] if len(base_color) > 3 else 1.0,
            "blendMode": blend_label,
            "alphaMode": alpha_mode,
            "twoSided": two_sided,
            "opacityMaskClipValue": clip_val,
            "scalarParameters": scalars,
            "vectorParameters": vectors,
            "textures": tex_slots,
            "textureParameters": tex_asset_paths,
            "sourceTextures": tex_source_paths,
        })

    result_data = {
        "schema": 1,
        "sourceStation": "unreal",
        "normalFormat": "DirectX",
        "coordinateSystem": {
            "upAxis": "+Z",
            "forwardAxis": "+X",
            "unitScaleCm": 1.0,
        },
        "materialsCount": len(specs),
        "textureFilesCount": len(unique_textures),
        "textureFiles": unique_textures,
        "specPath": "",
        "materials": specs,
    }

    raw_out = str(payload.get("path") or payload.get("outputPath") or payload.get("specPath") or "").strip()
    if not raw_out and payload.get("outputDir"):
        out_dir = str(payload.get("outputDir")).strip().rstrip("\\/")
        if out_dir:
            raw_out = os.path.join(out_dir, "materials_spec.json")

    if raw_out:
        norm_out = os.path.abspath(raw_out).replace("\\", "/")
        os.makedirs(os.path.dirname(norm_out), exist_ok=True)
        with open(norm_out, "w", encoding="utf-8") as fh:
            json.dump(result_data, fh, ensure_ascii=False, indent=2)
        result_data["specPath"] = norm_out

    _mark_command("extract_materials_spec")
    return {
        "ok": True,
        "output": (
            f"Извлечена спецификация материалов UE5: материалов={len(specs)}, текстур={len(unique_textures)}"
            + (f" ({result_data['specPath']})" if result_data["specPath"] else "")
            + "."
        ),
        "error": "",
        "data": result_data,
    }


def _resolve_ue5_export_object(payload: dict):
    asset_path = str(payload.get("assetPath") or payload.get("objectPath") or "").strip()
    if asset_path:
        obj = unreal.EditorAssetLibrary.load_asset(asset_path)
        if obj is not None:
            return obj, asset_path
        raise ValueError(f"Ассет UE5 для export_fbx не найден: {asset_path}")

    with contextlib.suppress(Exception):
        selected_assets = list(unreal.EditorUtilityLibrary.get_selected_assets() or [])
        if selected_assets:
            return selected_assets[0], str(selected_assets[0].get_path_name())

    target_name = str(payload.get("target") or "").strip()
    with contextlib.suppress(Exception):
        actor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
        actors = list(actor_subsys.get_all_level_actors() or []) if actor_subsys else []
        if target_name:
            t_low = target_name.lower()
            for actor in actors:
                if actor.get_actor_label().lower() == t_low or actor.get_name().lower() == t_low:
                    for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
                        comp = actor.get_component_by_class(comp_cls)
                        if comp is not None:
                            mesh = getattr(comp, "skeletal_mesh", None) or getattr(comp, "static_mesh", None)
                            if mesh is not None:
                                return mesh, str(mesh.get_path_name())
                    return actor.get_world(), str(actor.get_world().get_path_name())
        sel_actors = list(actor_subsys.get_selected_level_actors() or []) if actor_subsys else []
        if sel_actors:
            actor = sel_actors[0]
            for comp_cls in (unreal.SkeletalMeshComponent, unreal.StaticMeshComponent):
                comp = actor.get_component_by_class(comp_cls)
                if comp is not None:
                    mesh = getattr(comp, "skeletal_mesh", None) or getattr(comp, "static_mesh", None)
                    if mesh is not None:
                        return mesh, str(mesh.get_path_name())

    with contextlib.suppress(Exception):
        ue_subsys = unreal.get_editor_subsystem(unreal.UnrealEditorSubsystem)
        world = ue_subsys.get_editor_world() if ue_subsys else None
        if world is not None:
            return world, str(world.get_path_name())
    with contextlib.suppress(Exception):
        world = unreal.EditorLevelLibrary.get_editor_world()
        if world is not None:
            return world, str(world.get_path_name())

    raise ValueError("Не найден ассет или уровень UE5 для export_fbx (укажите assetPath или выделите ассет в Content Browser).")


def _export_fbx_ue5(payload: dict) -> dict:
    raw_path = str(payload.get("path") or payload.get("exportPath") or "").strip()
    if not raw_path:
        return {"ok": False, "output": "", "error": "Для export_fbx требуется параметр path."}

    out_path = os.path.abspath(raw_path).replace("\\", "/")
    os.makedirs(os.path.dirname(out_path), exist_ok=True)

    try:
        export_obj, resolved_path = _resolve_ue5_export_object(payload)
    except Exception as exc:
        return {"ok": False, "output": "", "error": str(exc)}

    opts = unreal.FbxExportOption()
    with contextlib.suppress(Exception):
        opts.ascii = bool(payload.get("ascii", False))
    with contextlib.suppress(Exception):
        opts.fbx_export_compatibility = unreal.FbxExportCompatibility.FBX_2014
    with contextlib.suppress(Exception):
        opts.export_morph_targets = bool(payload.get("exportMorphs", True))
    with contextlib.suppress(Exception):
        opts.vertex_color = True
    with contextlib.suppress(Exception):
        opts.collision = False
    with contextlib.suppress(Exception):
        opts.level_of_detail = bool(payload.get("exportLod", False))
    with contextlib.suppress(Exception):
        opts.export_preview_mesh = False
    with contextlib.suppress(Exception):
        opts.map_skeletal_motion_to_root = bool(payload.get("mapMotionToRoot", False))

    task = unreal.AssetExportTask()
    task.object = export_obj
    with contextlib.suppress(Exception):
        task.exporter = unreal.ExporterFBX()
    task.filename = out_path
    task.selected = bool(payload.get("selectedOnly", False))
    task.replace_identical = True
    task.prompt = False
    task.automated = True
    task.options = opts

    exported_ok = bool(unreal.Exporter.run_asset_export_task(task))
    if not exported_ok or not os.path.exists(out_path):
        return {"ok": False, "output": "", "error": f"Unreal ExporterFBX не смог экспортировать '{resolved_path}' в '{out_path}'."}

    _mark_command("export_fbx")
    return {
        "ok": True,
        "output": f"FBX экспортирован из UE5 ({resolved_path}) -> {out_path}",
        "error": "",
        "data": {
            "exportedPath": out_path,
            "assetPath": resolved_path,
            "fbxFormat": "FBX 2014 ASCII" if getattr(opts, "ascii", False) else "FBX 2014 Binary",
            "coordinateSystem": {
                "upAxis": "+Z",
                "forwardAxis": "+X",
                "unitScaleCm": 1.0,
            },
        },
    }


def _get_level_viewport_camera_state() -> tuple:
    with contextlib.suppress(Exception):
        ue_subsys = unreal.get_editor_subsystem(unreal.UnrealEditorSubsystem)
        if ue_subsys is not None:
            return ue_subsys.get_level_viewport_camera_info()
    with contextlib.suppress(Exception):
        return unreal.EditorLevelLibrary.get_level_viewport_camera_info()
    return (unreal.Vector(0.0, 0.0, 90.0), unreal.Rotator(0.0, 0.0, 0.0))


def _set_level_viewport_camera_state(loc, rot) -> None:
    with contextlib.suppress(Exception):
        ue_subsys = unreal.get_editor_subsystem(unreal.UnrealEditorSubsystem)
        if ue_subsys is not None:
            ue_subsys.set_level_viewport_camera_info(loc, rot)
            return
    with contextlib.suppress(Exception):
        unreal.EditorLevelLibrary.set_level_viewport_camera_info(loc, rot)


def _compute_ue5_qa_bounds(target_name: str | None) -> tuple[tuple[float, float, float], float]:
    actors = []
    with contextlib.suppress(Exception):
        actor_subsys = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)
        if actor_subsys is not None:
            all_actors = list(actor_subsys.get_all_level_actors() or [])
            if target_name:
                t_low = str(target_name).strip().lower()
                actors = [a for a in all_actors if a.get_actor_label().lower() == t_low or a.get_name().lower() == t_low]
            if not actors:
                actors = list(actor_subsys.get_selected_level_actors() or [])
            if not actors:
                actors = all_actors

    xs: list[float] = []
    ys: list[float] = []
    zs: list[float] = []
    for actor in actors[:80]:
        with contextlib.suppress(Exception):
            cls_name = actor.get_class().get_name()
            if cls_name in ("SkyAtmosphere", "DirectionalLight", "SkyLight", "ExponentialHeightFog", "PostProcessVolume", "LightmassImportanceVolume"):
                continue
            origin, extent = actor.get_actor_bounds(False)
            ex, ey, ez = float(extent.x), float(extent.y), float(extent.z)
            if ex <= 0.1 and ey <= 0.1 and ez <= 0.1:
                continue
            if ex > 10000.0 or ey > 10000.0 or ez > 10000.0:
                continue
            ox, oy, oz = float(origin.x), float(origin.y), float(origin.z)
            xs.extend((ox - ex, ox + ex))
            ys.extend((oy - ey, oy + ey))
            zs.extend((oz - ez, oz + ez))

    if xs and ys and zs:
        min_x, max_x = min(xs), max(xs)
        min_y, max_y = min(ys), max(ys)
        min_z, max_z = min(zs), max(zs)
        center = (
            (min_x + max_x) * 0.5,
            (min_y + max_y) * 0.5,
            (min_z + max_z) * 0.5,
        )
        dx = max_x - min_x
        dy = max_y - min_y
        dz = max_z - min_z
        radius = max(25.0, 0.5 * math.sqrt(dx * dx + dy * dy + dz * dz))
        return center, radius

    return (0.0, 0.0, 90.0), 95.0


def _finish_qa_capture_job(ok: bool, result: dict) -> None:
    global _qa_capture_job
    job = _qa_capture_job
    if job is None:
        return
    try:
        saved_loc = job.get("saved_loc")
        saved_rot = job.get("saved_rot")
        if unreal is not None and saved_loc is not None and saved_rot is not None:
            _set_level_viewport_camera_state(saved_loc, saved_rot)
    finally:
        if ok:
            _mark_command("capture_qa_views")
        job["result_holder"]["data"] = result
        job["done_event"].set()
        _qa_capture_job = None


def _begin_qa_capture_job(payload: dict, done_event: threading.Event, result_holder: dict) -> None:
    global _qa_capture_job
    if unreal is None:
        result_holder["data"] = {"ok": False, "output": "", "error": "Модуль unreal недоступен."}
        done_event.set()
        return

    output_dir = str(payload.get("outputDir") or os.path.join(tempfile.gettempdir(), "Universal3DHub_QA")).strip()
    os.makedirs(output_dir, exist_ok=True)
    prefix = re.sub(r"[^A-Za-z0-9_\-]+", "_", str(payload.get("prefix") or "qa")).strip("_") or "qa"

    req_views = payload.get("views")
    if not isinstance(req_views, list) or not req_views:
        req_views = ["front", "side_r", "back", "top_3q"]

    res_raw = payload.get("resolution")
    width, height = 512, 512
    if isinstance(res_raw, (list, tuple)) and len(res_raw) >= 2:
        width = max(256, min(1024, int(res_raw[0])))
        height = max(256, min(1024, int(res_raw[1])))

    center, radius = _compute_ue5_qa_bounds(payload.get("target"))
    dist = max(radius * 2.45, 110.0)
    # UE5: +Z up, +X forward, +Y right (см)
    view_offsets = {
        "front": (dist, 0.0, 0.0),
        "side_r": (0.0, dist, 0.0),
        "back": (-dist, 0.0, 0.0),
        "top_3q": (dist * 0.65, dist * 0.65, dist * 0.55),
    }

    plan = []
    for raw_v in req_views:
        v_key = str(raw_v).strip().lower()
        off = view_offsets.get(v_key)
        if off is not None:
            out_path = os.path.join(output_dir, f"{prefix}_{v_key}.png").replace("\\", "/")
            plan.append((v_key, off, out_path))

    if not plan:
        result_holder["data"] = {"ok": False, "output": "", "error": "Не задано ни одного допустимого QA-ракурса для UE5."}
        done_event.set()
        return

    saved_loc, saved_rot = _get_level_viewport_camera_state()
    _qa_capture_job = {
        "done_event": done_event,
        "result_holder": result_holder,
        "output_dir": output_dir.replace("\\", "/"),
        "width": width,
        "height": height,
        "center": center,
        "plan": plan,
        "index": 0,
        "phase": "move",
        "wait_ticks": 0,
        "saved_loc": saved_loc,
        "saved_rot": saved_rot,
        "rendered_views": [],
        "image_paths": [],
    }


def _step_qa_capture_job() -> None:
    job = _qa_capture_job
    if job is None:
        return
    try:
        idx = int(job["index"])
        plan = job["plan"]
        if idx >= len(plan):
            _finish_qa_capture_job(
                True,
                {
                    "ok": True,
                    "output": f"Снято {len(job['rendered_views'])} QA-ракурсов UE5 в {job['output_dir']}.",
                    "error": "",
                    "data": {
                        "outputDir": job["output_dir"],
                        "views": job["rendered_views"],
                        "imagePaths": job["image_paths"],
                        "resolution": [job["width"], job["height"]],
                        "coordinateSystem": {
                            "upAxis": "+Z",
                            "forwardAxis": "+X",
                            "unitScaleCm": 1.0,
                        },
                    },
                },
            )
            return

        v_key, off, out_path = plan[idx]
        phase = job["phase"]

        if phase == "move":
            cx, cy, cz = job["center"]
            cam_loc = unreal.Vector(cx + off[0], cy + off[1], cz + off[2])
            target_loc = unreal.Vector(cx, cy, cz)
            cam_rot = unreal.MathLibrary.find_look_at_rotation(cam_loc, target_loc)
            _set_level_viewport_camera_state(cam_loc, cam_rot)
            with contextlib.suppress(Exception):
                unreal.LevelEditorSubsystem().editor_invalidate_viewports()
            job["phase"] = "settle"
            job["wait_ticks"] = 2
            return

        if phase == "settle":
            job["wait_ticks"] -= 1
            if job["wait_ticks"] > 0:
                return
            with contextlib.suppress(Exception):
                if os.path.exists(out_path):
                    os.remove(out_path)
            took_shot = False
            with contextlib.suppress(Exception):
                unreal.AutomationLibrary.take_high_res_screenshot(job["width"], job["height"], out_path)
                took_shot = True
            if not took_shot:
                with contextlib.suppress(Exception):
                    unreal.EditorLevelLibrary.editor_screenshot(out_path)
                    took_shot = True
            if not took_shot:
                raise RuntimeError("В UE5 недоступны AutomationLibrary.take_high_res_screenshot и EditorLevelLibrary.editor_screenshot.")
            job["phase"] = "flush"
            job["wait_ticks"] = 0
            return

        if phase == "flush":
            job["wait_ticks"] += 1
            if not os.path.exists(out_path) and job["wait_ticks"] < 20:
                return
            job["rendered_views"].append({"view": v_key, "path": out_path})
            job["image_paths"].append(out_path)
            job["index"] = idx + 1
            job["phase"] = "move"
    except Exception as exc:
        _finish_qa_capture_job(False, {"ok": False, "output": "", "error": f"Ошибка capture_qa_views UE5: {exc}"})


def _execute_in_main_thread(payload: dict) -> dict:
    cmd = str(payload.get("cmd", "ping")).strip().lower()
    if cmd == "ping":
        ver = "UE5"
        if unreal is not None:
            with contextlib.suppress(Exception):
                ver = str(unreal.SystemLibrary.get_engine_version())
        return {
            "ok": True,
            "app": "UnrealEngine5",
            "version": ver,
            "output": f"Unreal Engine ({ver}) Live Bridge активен на :{DEFAULT_PORT}",
            "error": "",
        }

    if cmd == "inspect_scene":
        return _inspect_scene(payload)

    if cmd == "action":
        return _run_structured_action(payload)

    if cmd != "exec":
        return {"ok": False, "output": "", "error": f"Неизвестная команда UE5: {cmd}"}

    code = str(payload.get("code", ""))
    if not code.strip():
        return {"ok": False, "output": "", "error": "Пустой Python-код для UE5."}
    if unreal is None:
        return {"ok": False, "output": "", "error": "Модуль unreal недоступен."}

    stdout_buf = io.StringIO()
    stderr_buf = io.StringIO()
    exec_globals = {
        "__builtins__": __builtins__,
        "unreal": unreal,
    }

    ok = True
    error_text = ""
    try:
        with unreal.ScopedEditorTransaction("Universal3DHub UE5 AI Command"):
            with contextlib.redirect_stdout(stdout_buf), contextlib.redirect_stderr(stderr_buf):
                exec(compile(code, "<universal3d_hub_ue5_ai>", "exec"), exec_globals)
    except Exception:
        ok = False
        error_text = traceback.format_exc()

    _mark_command("exec OK" if ok else "Ошибка exec")
    err_combined = stderr_buf.getvalue()
    if error_text:
        err_combined = f"{err_combined}\n{error_text}".strip()

    return {
        "ok": ok,
        "output": stdout_buf.getvalue().strip() or ("Скрипт UE5 выполнен успешно." if ok else ""),
        "error": err_combined,
    }


def _slate_tick(_delta_seconds: float) -> None:
    if not _running:
        return
    if _qa_capture_job is not None:
        _step_qa_capture_job()
        return
    while not _cmd_queue.empty():
        payload, done_event, result_holder = _cmd_queue.get_nowait()
        cmd = str(payload.get("cmd", "ping")).strip().lower()
        action = str(payload.get("action", "")).strip().lower()
        if cmd == "action" and action == "capture_qa_views":
            _begin_qa_capture_job(payload, done_event, result_holder)
            return
        try:
            result_holder["data"] = _execute_in_main_thread(payload)
        except Exception as exc:
            result_holder["data"] = {"ok": False, "output": "", "error": str(exc)}
        finally:
            done_event.set()


def _handle_client(conn: socket.socket) -> None:
    try:
        chunks = []
        while True:
            data = conn.recv(65536)
            if not data:
                break
            chunks.append(data)
            if b"\n" in data:
                break

        raw = b"".join(chunks).decode("utf-8", errors="replace").strip()
        if not raw:
            return

        payload = json.loads(raw)
        done_event = threading.Event()
        result_holder: dict = {}
        _cmd_queue.put((payload, done_event, result_holder))

        if not done_event.wait(timeout=120.0):
            resp = {"ok": False, "output": "", "error": "Таймаут выполнения команды в главном потоке UE5."}
        else:
            resp = result_holder.get("data", {"ok": False, "output": "", "error": "Нет ответа от UE5."})

        conn.sendall((json.dumps(resp, ensure_ascii=False) + "\n").encode("utf-8"))
    except Exception as exc:
        with contextlib.suppress(Exception):
            conn.sendall((json.dumps({"ok": False, "output": "", "error": str(exc)}, ensure_ascii=False) + "\n").encode("utf-8"))
    finally:
        with contextlib.suppress(Exception):
            conn.close()


def _server_loop(port: int) -> None:
    global _server_socket
    try:
        srv = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        srv.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        srv.bind((HOST, port))
        srv.listen(8)
        srv.settimeout(0.5)
        _server_socket = srv

        while _running:
            try:
                conn, _ = srv.accept()
                threading.Thread(target=_handle_client, args=(conn,), daemon=True).start()
            except socket.timeout:
                continue
            except OSError:
                break
    except Exception as exc:
        print(f"[ue5_live_bridge] Ошибка сокета: {exc}", flush=True)
    finally:
        if _server_socket is not None:
            with contextlib.suppress(Exception):
                _server_socket.close()
            _server_socket = None


def stop_ue5_bridge() -> None:
    global _running, _tick_handle, _server_socket
    _running = False
    if _qa_capture_job is not None:
        with contextlib.suppress(Exception):
            _finish_qa_capture_job(False, {"ok": False, "output": "", "error": "Мост UE5 остановлен во время capture_qa_views."})
    if _server_socket is not None:
        with contextlib.suppress(Exception):
            _server_socket.close()
        _server_socket = None
    if unreal is not None and _tick_handle is not None:
        with contextlib.suppress(Exception):
            unreal.unregister_slate_post_tick_callback(_tick_handle)
        _tick_handle = None
    print("[ue5_live_bridge] Live Bridge остановлен.", flush=True)


def start_ue5_bridge(port: int = DEFAULT_PORT) -> None:
    global _running, _server_thread, _tick_handle
    stop_ue5_bridge()
    _state["port"] = port
    _running = True

    if unreal is not None:
        _tick_handle = unreal.register_slate_post_tick_callback(_slate_tick)

    _server_thread = threading.Thread(target=_server_loop, args=(port,), daemon=True)
    _server_thread.start()
    print(f"[ue5_live_bridge] Live Bridge активен на {HOST}:{port} (с поддержкой Undo).", flush=True)


if __name__ == "__main__":
    start_ue5_bridge()
```

### `Docs/skills/ue5_rigging_and_materials.md` (93 строк)

```markdown
# Скилл: Целевой движок Unreal Engine 5 (Риггинг, Материалы и Python Bridge)

## 1. Стандарты скелета и геометрии UE5
* **Оси и масштаб:** правая система координат, **`Z-Up`**, вперед **`+X` / `-Y`**, масштаб **`1 unit = 1 cm`**.
* **Иерархия скелета (`Ue5Mannequin` / `MetaHuman` / `InzoiBase`):**
  * Корневая кость строго **`root`** в `(0, 0, 0)`. Без родительского узла `Armature` (`armature_nodetype='NULL'`) и без концевых костей (`add_leaf_bones=False`).
  * Лимит весов на вершину: максимум **4 кости** (или до **8** для высокодетализированных персонажей UE5, если не включена совместимость с inZOI), обязательно `Normalize All`.
* **Коллизии и UV для Static Mesh:**
  * Префиксы коллизий: `UCX_<Name>` (выпуклая оболочка), `UBX_<Name>` (бокс), `USP_<Name>` (сфера), `UCP_<Name>` (капсула).
  * Второй UV-канал **`UV1`** без перекрытий для запекания света (Lightmap).

## 2. Стандарты PBR-текстур UE5
* `T_<Asset>_D.png` — Base Color / Albedo (`sRGB = True`).
* `T_<Asset>_N.png` — Normal Map в формате **DirectX** (`sRGB = False`, **обязательна инверсия зеленого канала Y** при переносе из DAZ/Blender).
* `T_<Asset>_ORM.png` — упакованная карта (`sRGB = False`): **R = AO**, **G = Roughness**, **B = Metallic**.
* `T_<Asset>_M.png` — Opacity / Mask (`sRGB = False`).

## 3. Автоматизация внутри открытого редактора UE5 (Python Editor Script Plugin, порт 17348)
* **Импорт FBX через `unreal.AssetImportTask`:**
  ```python
  import unreal

  task = unreal.AssetImportTask()
  task.filename = "D:/Workspace/Outbox/Hero_Character.fbx"
  task.destination_path = "/Game/Imported/Characters"
  task.destination_name = "SK_Hero_Character"
  task.replace_existing = True
  task.automated = True
  task.save = True

  options = unreal.FbxImportUI()
  options.import_mesh = True
  options.import_as_skeletal = True
  options.import_materials = False # Материалы собираем чисто через Material Instance
  options.import_textures = False
  options.skeletal_mesh_import_data.import_morph_targets = True
  options.skeletal_mesh_import_data.normal_import_method = unreal.FBXNormalImportMethod.FBXNIM_IMPORT_NORMALS_AND_TANGENTS
  task.options = options

  unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
  ```
* **Создание `MaterialInstanceConstant` и назначение текстур:**
  ```python
  asset_tools = unreal.AssetToolsHelpers.get_asset_tools()
  mi_factory = unreal.MaterialInstanceConstantFactoryNew()
  mi = asset_tools.create_asset("MI_Hero_Cloth", "/Game/Imported/Materials", unreal.MaterialInstanceConstant, mi_factory)
  base_mat = unreal.EditorAssetLibrary.load_asset("/Game/MasterMaterials/M_Standard_PBR")
  unreal.MaterialEditingLibrary.set_material_instance_parent(mi, base_mat)
  tex_d = unreal.EditorAssetLibrary.load_asset("/Game/Imported/Textures/T_Hero_D")
  unreal.MaterialEditingLibrary.set_material_instance_texture_parameter_value(mi, "BaseColor", tex_d)
  ```

## 4. Процедурная анимация и MorphTarget-кривые в UE5 (`solve_bio_transition`)
Для запекания плавной анимации (`AnimSequence` 30 FPS, `Z-Up` см), удержания конечностей на полу, авто-JCM `MorphTarget` кривых, физики одежды/волос и жёстких сокетов пропсов в открытом UE5 внутри `ScopedEditorTransaction` используй декларативный JSON-контракт `solve_bio_transition`:
```agent_tool
{
  "action": "solve_bio_transition",
  "archetype": "humanoid",
  "fps": 30,
  "start_frame": 0,
  "end_frame": 60,
  "easing": "ease_in_out_back",
  "calibrate_morphed_bone_lengths": true,
  "spine_follow_through": { "enabled": true, "delay_frames_per_joint": 2.5 },
  "ik_limbs": { "floor_level": 0.0, "locked_effectors": ["left_leg", "right_leg"] },
  "procedural_anatomy": {
    "tail_wave": { "enabled": false, "frequency_hz": 1.2, "amplitude_deg": 15.0, "keep_above_floor": true },
    "wing_flap": { "enabled": false, "frequency_hz": 1.5, "amplitude_deg": 35.0, "feather_phase_delay": 0.12 }
  },
  "auto_jcm_morphs": { "enabled": true, "include_clothing_meshes": true, "strength_multiplier": 1.0 },
  "procedural_physics": {
    "breathing": { "enabled": true, "rate_hz": 0.25, "amplitude": 0.8 },
    "pectorals": { "enabled": true, "stiffness": 140.0, "damping": 9.0 },
    "hair": { "enabled": true, "stiffness": 95.0, "damping": 6.5, "chain_delay": 0.08 },
    "clothing": { "enabled": true, "stiffness": 110.0, "damping": 7.5, "chain_delay": 0.1, "min_inward_angle_deg": -5.0 },
    "jewelry_pendulums": { "enabled": true, "gravity": 9.81, "damping": 0.92 }
  },
  "rigid_sockets": [
    { "prop_node": "Weapon_Right", "attach_bone": "hand_r", "maintain_initial_offset": true }
  ]
}
```
* **Покадровая анимация пропсов (`LevelSequence`):**
  * Если в `frames` переданы ключи `props` (из `baked_animation.json` / `rigid_sockets`), `_apply_baked_animation` внутри той же `unreal.ScopedEditorTransaction` создаёт или обновляет `unreal.LevelSequence` (`/Game/Imported/Animations/LS_<Actor>_BioTransition`, либо путь из `levelSequencePath`), добавляет `possessable`-привязку пропса и записывает покадровые `Location`/`Rotation`/`Scale` в 9 каналов `MovieScene3DTransformSection` (`DISPLAY_RATE`).
  * Если `props` отсутствуют, создаётся только `AnimSequence` (прежнее поведение).
  * Если `LevelSequence` / `MovieScene3DTransformTrack` недоступны в текущей сборке UE5 или возникает ошибка создания, мост возвращает понятный `warnings` и выполняет fallback с применением последнего кадра напрямую к акторам уровня.

## 5. Сквозной экспорт FBX и QA-рендер в UE5 (`export_station_fbx`, `capture_qa_views`)
* `Scripts/ue5_live_bridge.py` (`:17348`, все изменения в `unreal.ScopedEditorTransaction`) поддерживает прямые действия:
  * **`export_fbx`** (в Копилоте — `{"tool":"export_station_fbx","path":"D:/Out/UE5_Asset.fbx","target":"/Game/..."}`): бездиалоговый экспорт через `unreal.AssetExportTask` + `unreal.ExporterFBX` в координатах `+Z up` (см).
  * **`capture_qa_views`** (в Копилоте — `{"tool":"capture_qa_views","focus":"проверь материалы и позу"}`): съёмка 4 ракурсов уровня (`front`, `side_r`, `back`, `top_3q`) в PNG через Slate post-tick callback с восстановлением положения камеры.
* Если редактор UE5 офлайн (и доступен `.blend`/FBX контекст) или вызван `validate_scene_qa`, `LiveBridgeService` прозрачно выполняет fallback через Blender headless (`--background`).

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