# Пакет задачи T-133

Репозиторий: https://github.com/vollod/Universal-3D-Hub

Коммит базы: unknown


## Состояние обмена

```json
{
  "schema": 1,
  "stage": "ComfyUI Presets, UE5 LevelSequence, Material Maker Agent & Audit Cleanup (T-132..T-138)",
  "task": "T-134",
  "turn": "agent",
  "base": "9ba19d2",
  "round": 34,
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
  "comment": "T-133 complete: added ComfyUiWorkflowPreset and ComfyUiModelName in AppSettings.cs, dynamic Scripts/comfyui_*.json scanning, model preset list, QuoteArgument/InvariantCulture command builder and --workflow/--model CLI wiring in ImageTo3dService.cs, plus preset/model selectors and refresh buttons in SettingsWindow and AiCopilotView. Static checks (XML, C# braces, __pycache__, Unity no-exec) and git apply --check PASS. dotnet build/test must be run on Windows. Ready for T-134."
}
```


## Задача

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



## Исходники


### `Universal3DHub/Universal3DHub/Models/AppSettings.cs` (361 строк)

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

### `Universal3DHub/Universal3DHub/Services/ImageTo3dService.cs` (985 строк)

```csharp
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Universal3DHub.Models;

namespace Universal3DHub.Services;

/// <summary>
/// Двухфазный оркестратор генерации 3D-ассетов по фото/скриншоту (Фаза 3, T-125):
/// 1) <see cref="BuildPlanSpecAsync"/> — сборка и сохранение <c>i23d_spec.json</c> (status = awaiting_confirmation)
///    с честным указанием исполнителя каждой части (i23d_worker / blender_rigging / fit_clothing_layers / generative_texture_service).
/// 2) <see cref="ExecutePlanSpecAsync"/> — однократная выгрузка LLM из VRAM, пакетный запуск
///    <c>Scripts/i23d_worker.py</c> по всем seeds, достройка PBR-карт и запись provenance.
/// </summary>
public sealed class ImageTo3dService
{
    public static IReadOnlyList<string> DefaultComfyUiModelPresets { get; } =
    [
        AppSettings.DefaultComfyUiModelName,
        "hunyuan3d-dit-v2-mini-turbo.safetensors"
    ];

    private readonly IProcessRunner _processRunner;
    private readonly LocalAiService? _localAiService;

    public ImageTo3dService(IProcessRunner processRunner, LocalAiService? localAiService = null)
    {
        ArgumentNullException.ThrowIfNull(processRunner);
        _processRunner = processRunner;
        _localAiService = localAiService;
    }

    public Task<ImageTo3dResult> BuildPlanSpecAsync(
        ImageTo3dRequest request,
        AppSettings settings,
        string? jobDir = null,
        Action<string>? log = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(settings);
        ct.ThrowIfCancellationRequested();

        var sink = log ?? (_ => { });
        var effectiveAssetName = SanitizeAssetName(request.AssetName);
        var jobId = $"Job_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{effectiveAssetName}";
        var specId = $"i23d_{DateTime.UtcNow:yyyyMMdd_HHmmssfff}";

        var targetDir = !string.IsNullOrWhiteSpace(request.OutputDir)
            ? request.OutputDir.Trim()
            : !string.IsNullOrWhiteSpace(jobDir)
                ? Path.Combine(jobDir.Trim(), "ImageTo3D")
                : Path.Combine(settings.StagingDir, jobId, "ImageTo3D");

        Directory.CreateDirectory(targetDir);

        var refPath = request.ReferenceImagePath?.Trim() ?? string.Empty;
        var (refWidth, refHeight) = TryReadImageDimensions(refPath);
        var refSha = ComputeSha256(refPath);

        var seedList = ResolveSeedBatch(request, settings);
        var effectiveQuality = request.Quality;
        var effectiveBackend = request.BackendOverride ?? ParseBackendKind(settings.I23dBackend);
        var effectiveTimeout = AppSettings.NormalizeI23dTimeoutSeconds(
            request.TimeoutSeconds > 0 ? request.TimeoutSeconds : settings.I23dTimeoutSeconds);

        var analysisWarnings = new List<string>();
        if (string.IsNullOrWhiteSpace(refPath) || !File.Exists(refPath))
        {
            analysisWarnings.Add($"Файл референса не найден на диске: {refPath}");
        }
        if (request.AssetKind is ImageTo3dAssetKind.HumanoidCharacter or ImageTo3dAssetKind.QuadrupedAnimal)
        {
            analysisWarnings.Add("Генератор выдаёт статический меш без рига; кости и веса навешиваются отдельным шагом в Blender.");
        }
        if (request.ExportTarget == NodeType.DAZ)
        {
            analysisWarnings.Add("В DAZ Studio результат импортируется как статический пропс (+Y up, см, пивот в (0,0,0)), не как Genesis-фигура.");
        }
        if (request.ExportTarget is NodeType.Unity or NodeType.Unreal or NodeType.ModKit)
        {
            analysisWarnings.Add($"Станция {request.ExportTarget} — конечная точка: правки меша/UV выполняются в Blender/Max перед экспортом.");
        }

        var spec = new I23dSpec
        {
            SchemaVersion = I23dSpec.CurrentSchemaVersion,
            SpecId = specId,
            JobId = jobId,
            AssetName = effectiveAssetName,
            Task = string.IsNullOrWhiteSpace(request.Task)
                ? $"Реконструкция 3D-ассета '{effectiveAssetName}' по изображению."
                : request.Task.Trim(),
            Mode = request.Mode,
            AssetKind = request.AssetKind,
            Reference = new I23dReferenceInfo
            {
                ImagePath = refPath,
                SourceKind = string.IsNullOrWhiteSpace(request.ReferenceSourceKind) ? "file" : request.ReferenceSourceKind.Trim(),
                Width = refWidth,
                Height = refHeight,
                Sha256 = refSha,
                CapturedAtUtc = DateTime.UtcNow.ToString("O")
            },
            Analysis = new I23dAnalysisInfo
            {
                Summary = $"Подготовлен план генерации ({request.Mode}) для типа {request.AssetKind} с пакетом из {seedList.Count} seed.",
                DetectedAssetKind = request.AssetKind,
                HasMultipleViews = false,
                HasCleanBackground = false,
                EstimatedPolyBudget = request.AssetKind == ImageTo3dAssetKind.StaticProp ? 12000 : 25000,
                RecommendedMode = request.Mode,
                Warnings = analysisWarnings
            },
            Components = BuildComponentList(request, seedList, effectiveQuality),
            Seeds = seedList,
            Quality = effectiveQuality,
            Qa = new I23dQaSettings
            {
                CaptureViews = true,
                ViewCount = 4,
                MinUvNonOverlapPercent = 95.0,
                MaxRefinementIterations = 3,
                RequireWatertightCheck = request.AssetKind == ImageTo3dAssetKind.StaticProp,
                CompareSeedPreviews = seedList.Count > 1 || effectiveQuality == I23dQualityLevel.Best
            },
            ExportTarget = request.DirectImportTo3dsMax ? NodeType.Max3ds : request.ExportTarget,
            DirectImportTo3dsMax = request.DirectImportTo3dsMax,
            Backend = effectiveBackend,
            LowVramMode = request.LowVramMode && settings.I23dLowVramMode,
            CpuOffload = request.CpuOffload && settings.I23dCpuOffload,
            AllowCloudBackend = settings.EnableCloudI23d,
            TimeoutSeconds = effectiveTimeout,
            Status = I23dSpecStatus.AwaitingConfirmation,
            CreatedAtUtc = DateTime.UtcNow.ToString("O"),
            UpdatedAtUtc = DateTime.UtcNow.ToString("O"),
            UserNotes = request.UserNotes?.Trim() ?? string.Empty
        };

        if (!spec.Validate(out var validationErrors))
        {
            var errMsg = string.Join(" ", validationErrors);
            sink($"[i23d] Ошибка валидации спеки: {errMsg}");
            return Task.FromResult(new ImageTo3dResult
            {
                Ok = false,
                Error = errMsg,
                Status = I23dSpecStatus.Failed,
                Spec = spec,
                Warnings = validationErrors
            });
        }

        var specPath = Path.Combine(targetDir, I23dSpec.DefaultFileName);
        spec.SaveToFile(specPath);

        var summary = spec.BuildHumanReadableSummary();
        sink($"[i23d] Спека сохранена (ожидает подтверждения): {specPath}");

        return Task.FromResult(new ImageTo3dResult
        {
            Ok = true,
            SpecPath = specPath,
            Status = spec.Status,
            Spec = spec,
            OutputFiles = [specPath],
            Summary = summary,
            Warnings = analysisWarnings
        });
    }

    public static I23dSpec ApproveAndSaveSpec(
        string specPath,
        string? userNotes = null,
        IReadOnlyDictionary<I23dComponentPart, bool>? componentOverrides = null,
        IReadOnlyList<long>? seedsOverride = null)
    {
        var spec = I23dSpec.LoadFromFile(specPath);
        if (componentOverrides is not null)
        {
            foreach (var kv in componentOverrides)
            {
                spec.SetComponentEnabled(kv.Key, kv.Value);
            }
        }
        if (seedsOverride is { Count: > 0 })
        {
            spec.Seeds = [.. seedsOverride];
            var meshComp = spec.GetComponent(I23dComponentPart.Mesh);
            if (meshComp is not null)
            {
                meshComp.Seeds = [.. seedsOverride];
            }
        }
        spec.MarkApproved(userNotes);
        spec.SaveToFile(specPath);
        return spec;
    }

    public async Task<ImageTo3dResult> ExecutePlanSpecAsync(
        string specPath,
        AppSettings settings,
        PipelineManifest? manifest = null,
        Action<string>? log = null,
        bool dryRun = false,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(specPath);
        ArgumentNullException.ThrowIfNull(settings);

        var sink = log ?? (_ => { });
        if (!File.Exists(specPath))
        {
            return new ImageTo3dResult
            {
                Ok = false,
                Error = $"Файл спеки i23d_spec.json не найден: {specPath}",
                SpecPath = specPath,
                Status = I23dSpecStatus.Failed
            };
        }

        I23dSpec spec;
        try
        {
            spec = I23dSpec.LoadFromFile(specPath);
        }
        catch (Exception ex)
        {
            return new ImageTo3dResult
            {
                Ok = false,
                Error = $"Ошибка чтения i23d_spec.json: {ex.Message}",
                SpecPath = specPath,
                Status = I23dSpecStatus.Failed
            };
        }

        if (!dryRun && spec.Status != I23dSpecStatus.Approved)
        {
            return new ImageTo3dResult
            {
                Ok = false,
                Error = $"Генерация заблокирована: статус спеки '{spec.Status}'. Сначала подтвердите план (status = approved).",
                SpecPath = specPath,
                Status = spec.Status,
                Spec = spec,
                Summary = spec.BuildHumanReadableSummary()
            };
        }

        if (spec.Backend == I23dBackendKind.CloudApi && (!spec.AllowCloudBackend || !settings.EnableCloudI23d))
        {
            return new ImageTo3dResult
            {
                Ok = false,
                Error = "Облачный бэкенд image-to-3D отключён в настройках (EnableCloudI23d = false).",
                SpecPath = specPath,
                Status = I23dSpecStatus.Failed,
                Spec = spec
            };
        }

        if (!spec.Validate(out var validationErrors))
        {
            return new ImageTo3dResult
            {
                Ok = false,
                Error = string.Join(" ", validationErrors),
                SpecPath = specPath,
                Status = I23dSpecStatus.Failed,
                Spec = spec,
                Warnings = validationErrors
            };
        }

        var outputDir = Path.GetDirectoryName(Path.GetFullPath(specPath)) ?? settings.StagingDir;
        var reportPath = Path.Combine(outputDir, I23dReport.DefaultFileName);
        var workerScript = ResolveWorkerScriptPath(settings);
        if (string.IsNullOrWhiteSpace(workerScript) || !File.Exists(workerScript))
        {
            return new ImageTo3dResult
            {
                Ok = false,
                Error = $"Скрипт воркера i23d_worker.py не найден (проверьте ScriptsDirectory / I23dWorkerScriptPath).",
                SpecPath = specPath,
                ReportPath = reportPath,
                Status = I23dSpecStatus.Failed,
                Spec = spec
            };
        }

        var pythonExe = ResolvePythonExecutable(settings.I23dPythonExePath);
        var effectiveTimeout = AppSettings.NormalizeI23dTimeoutSeconds(
            Math.Min(spec.TimeoutSeconds > 0 ? spec.TimeoutSeconds : AppSettings.DefaultI23dTimeoutSeconds,
                settings.I23dTimeoutSeconds > 0 ? settings.I23dTimeoutSeconds : AppSettings.DefaultI23dTimeoutSeconds));

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(effectiveTimeout));

        // Однократная выгрузка LLM/VLM из VRAM перед пакетным запуском воркера (правило VRAM-дисциплины).
        if (!dryRun && settings.UnloadAiBeforeI23dGeneration && _localAiService is not null)
        {
            sink("[i23d] Однократная выгрузка LLM/VLM из VRAM перед пакетным запуском i23d_worker.py...");
            await _localAiService.UnloadVramWithReportAsync(
                settings,
                VramWorkloadKind.Heavy3DStep,
                sink,
                timeoutCts.Token,
                force: false,
                stepDetail: "i23d_worker_batch").ConfigureAwait(false);
        }

        spec.Status = I23dSpecStatus.Running;
        spec.SaveToFile(specPath);

        var args = BuildWorkerArguments(
            workerScript,
            specPath,
            reportPath,
            settings,
            effectiveTimeout,
            dryRun);
        var commandPreview = FormatWorkerCommandLine(pythonExe, args);
        var resolvedWorkflow = ResolveWorkflowPath(settings, workerScript);
        var effectiveModel = ResolveEffectiveModelName(settings);

        sink($"[i23d] Запуск пакетного воркера ({spec.Seeds.Count.ToString(CultureInfo.InvariantCulture)} seeds, low_vram={spec.LowVramMode}, cpu_offload={spec.CpuOffload}, timeout={effectiveTimeout.ToString(CultureInfo.InvariantCulture)}s, workflow={Path.GetFileName(resolvedWorkflow)}, model={effectiveModel}): {commandPreview}");

        var procRes = await _processRunner.RunAsync(
            pythonExe,
            args,
            outputDir,
            environmentVariables: null,
            onOutputLine: line => ForwardWorkerProgress(line, sink),
            onErrorLine: line => { if (!string.IsNullOrWhiteSpace(line)) sink($"[i23d:stderr] {line}"); },
            timeoutCts.Token).ConfigureAwait(false);

        I23dReport? report = null;
        if (File.Exists(reportPath))
        {
            try
            {
                report = I23dReport.LoadFromFile(reportPath);
            }
            catch (Exception ex)
            {
                sink($"[i23d] Не удалось прочитать i23d_report.json: {ex.Message}");
            }
        }

        var warnings = new List<string>();
        if (report is not null)
        {
            warnings.AddRange(report.Warnings);
        }

        var outputFiles = new List<string> { specPath };
        if (File.Exists(reportPath))
        {
            outputFiles.Add(reportPath);
        }

        var ok = procRes.IsSuccess && report is { Ok: true };
        if (!ok)
        {
            spec.Status = I23dSpecStatus.Failed;
            spec.SaveToFile(specPath);

            var errorMessage = !string.IsNullOrWhiteSpace(report?.Error)
                ? report.Error
                : !string.IsNullOrWhiteSpace(procRes.StandardError)
                    ? procRes.StandardError.Trim()
                    : $"i23d_worker.py завершился с кодом {procRes.ExitCode}.";

            return new ImageTo3dResult
            {
                Ok = false,
                Error = errorMessage,
                SpecPath = specPath,
                ReportPath = reportPath,
                Status = I23dSpecStatus.Failed,
                Spec = spec,
                Report = report,
                OutputFiles = outputFiles,
                Warnings = warnings
            };
        }

        // Если включён компонент текстур и есть Diffuse без карт-компаньонов, достраиваем PBR-набор.
        var texComp = spec.GetComponent(I23dComponentPart.Texture);
        if (!dryRun
            && texComp is { Enabled: true }
            && report is not null
            && report.GeneratedTextures.TryGetValue("D", out var diffusePath)
            && File.Exists(diffusePath)
            && !report.GeneratedTextures.ContainsKey("N"))
        {
            try
            {
                var pbrDir = Path.Combine(outputDir, "textures");
                Directory.CreateDirectory(pbrDir);
                var (nPath, rPath, mPath, aoPath) = GenerativeTextureService.SynthesizeCompanionPbrMaps(
                    diffusePath,
                    pbrDir,
                    $"T_{spec.AssetName}");
                report.GeneratedTextures["N"] = nPath;
                report.GeneratedTextures["R"] = rPath;
                report.GeneratedTextures["M"] = mPath;
                report.GeneratedTextures["AO"] = aoPath;

                var validation = GenerativeTextureService.ValidatePbrTextureSet(
                [
                    (PbrMapKind.Diffuse, diffusePath),
                    (PbrMapKind.Normal, nPath),
                    (PbrMapKind.Roughness, rPath),
                    (PbrMapKind.Metallic, mPath),
                    (PbrMapKind.Ao, aoPath)
                ]);
                if (!validation.Passed)
                {
                    warnings.Add($"PBR-валидация: {validation.Summary}");
                }
                outputFiles.AddRange([diffusePath, nPath, rPath, mPath, aoPath]);
            }
            catch (Exception ex)
            {
                warnings.Add($"Не удалось синтезировать companion PBR-карты: {ex.Message}");
            }
        }

        if (report is not null)
        {
            report.Provenance ??= new ImageTo3dProvenance
            {
                BackendModel = report.ModelName,
                BackendKind = report.BackendUsed,
                License = report.ModelLicense,
                Seed = report.SelectedSeed ?? spec.Seeds.FirstOrDefault(),
                ReferenceImagePath = spec.Reference.ImagePath,
                ReferenceSha256 = spec.Reference.Sha256,
                GeneratedAtUtc = DateTime.UtcNow.ToString("O"),
                Quality = spec.Quality,
                Mode = spec.Mode,
                AssetKind = spec.AssetKind,
                ExportTarget = spec.ExportTarget,
                IsStaticPropOutput = true,
                RigSource = ResolveHonestRigSource(spec.AssetKind, spec.GetComponent(I23dComponentPart.Rig)?.Enabled == true)
            };
            report.Warnings = warnings;
            report.SaveToFile(reportPath);

            if (!string.IsNullOrWhiteSpace(report.SelectedMeshPath))
            {
                outputFiles.Add(report.SelectedMeshPath);
            }
        }

        if (manifest is not null && report is not null)
        {
            manifest.FbxFilePath = report.SelectedMeshPath;
            manifest.CreativeContext.StationWorkLog.Add(
                $"[i23d] Сгенерирован '{spec.AssetName}' (backend={report.BackendUsed}, seed={report.SelectedSeed}, quality={spec.Quality}).");
            manifest.RecordProvenance(
                sourceStation: NodeType.Blender,
                targetStation: spec.ExportTarget,
                sourceAssetPath: spec.Reference.ImagePath,
                skeletonGeneration: "StaticProp");
        }

        spec.Status = I23dSpecStatus.Completed;
        spec.SaveToFile(specPath);

        return new ImageTo3dResult
        {
            Ok = true,
            SpecPath = specPath,
            ReportPath = reportPath,
            Status = I23dSpecStatus.Completed,
            Spec = spec,
            Report = report,
            SelectedMeshPath = report?.SelectedMeshPath ?? string.Empty,
            SelectedSeed = report?.SelectedSeed,
            BackendUsed = report?.BackendUsed ?? string.Empty,
            OutputFiles = outputFiles.Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            Provenance = report?.Provenance,
            Summary = $"Готово: {spec.AssetName}, backend={report?.BackendUsed}, seed={report?.SelectedSeed}.",
            Warnings = warnings
        };
    }

    public static string ResolveHonestRigSource(ImageTo3dAssetKind assetKind, bool includeRig)
    {
        if (assetKind == ImageTo3dAssetKind.Clothing)
        {
            return "fit_clothing_layers";
        }
        if (assetKind == ImageTo3dAssetKind.ClothSimMesh)
        {
            return "blender_cloth_sim";
        }
        if (assetKind is ImageTo3dAssetKind.HumanoidCharacter or ImageTo3dAssetKind.QuadrupedAnimal)
        {
            return includeRig ? "blender_rigging" : "not_required";
        }
        return includeRig ? "blender_rigging" : "not_required";
    }

    private static List<I23dComponentSpec> BuildComponentList(
        ImageTo3dRequest request,
        List<long> seeds,
        I23dQualityLevel quality)
    {
        var wantsMesh = request.Mode != ImageTo3dMode.TextureOnlyFromImage;
        var wantsPbr = request.Mode == ImageTo3dMode.FullMeshAndPbr
            || request.Mode == ImageTo3dMode.TextureOnlyFromImage
            || request.IncludeTexture;
        var wantsVertexColors = request.Mode == ImageTo3dMode.MeshWithVertexColor || request.IncludeVertexColor;
        var wantsRig = request.IncludeRig
            || request.AssetKind is ImageTo3dAssetKind.HumanoidCharacter or ImageTo3dAssetKind.QuadrupedAnimal or ImageTo3dAssetKind.Clothing;

        var rigSource = ResolveHonestRigSource(request.AssetKind, wantsRig);

        return
        [
            new I23dComponentSpec
            {
                Part = I23dComponentPart.Mesh,
                Source = "i23d_worker",
                Seeds = [.. seeds],
                Quality = quality,
                Check = "watertight_or_qa_views",
                Enabled = wantsMesh,
                Description = "Базовая 3D-геометрия (статический пропс без рига и морфов)."
            },
            new I23dComponentSpec
            {
                Part = I23dComponentPart.Uv,
                Source = "i23d_worker",
                Seeds = [],
                Quality = quality,
                Check = "non_overlap >= 95%",
                Enabled = wantsMesh && request.IncludeUv,
                Description = "Автоматическая UV0/UV1-развёртка (доводка в Blender)."
            },
            new I23dComponentSpec
            {
                Part = I23dComponentPart.Colors,
                Source = wantsVertexColors ? "i23d_worker" : "generative_texture_service",
                Seeds = [],
                Quality = quality,
                Maps = wantsVertexColors ? ["VertexColor"] : ["D"],
                Check = "color_coverage",
                Enabled = wantsVertexColors || wantsPbr,
                Description = wantsVertexColors ? "Цвет вершин (Vertex Color)." : "Базовый цвет для запекания в текстуру _D."
            },
            new I23dComponentSpec
            {
                Part = I23dComponentPart.Texture,
                Source = "generative_texture_service",
                Seeds = [],
                Quality = quality,
                Maps = ["D", "N", "ORM"],
                Check = "pbr_validation",
                Enabled = wantsPbr,
                Description = "PBR-набор текстур (_D, _N, _ORM) через GenerativeTextureService."
            },
            new I23dComponentSpec
            {
                Part = I23dComponentPart.Rig,
                Source = rigSource,
                Seeds = [],
                Quality = quality,
                Check = "max_weights <= 4",
                Enabled = wantsRig && !string.Equals(rigSource, "not_required", StringComparison.OrdinalIgnoreCase),
                Description = rigSource switch
                {
                    "fit_clothing_layers" => "Подгонка одежды и перенос весов через fit_clothing_layers в Blender.",
                    "blender_cloth_sim" => "Настройка ткани/CLOTH в Blender.",
                    "blender_rigging" => "Отдельный шаг авто-риггинга по bone_mapping.json в Blender (не воркер).",
                    _ => "Риг не требуется (статический пропс)."
                }
            }
        ];
    }

    private static List<long> ResolveSeedBatch(ImageTo3dRequest request, AppSettings settings)
    {
        if (request.Seeds.Count > 0)
        {
            return [.. request.Seeds.Distinct()];
        }

        var count = AppSettings.NormalizeI23dSeedCount(settings.I23dDefaultSeedCount);
        if (request.Quality == I23dQualityLevel.Best && count < 3)
        {
            count = 3;
        }

        var seeds = new List<long>(count);
        for (var i = 0; i < count; i++)
        {
            seeds.Add(101 + (i * 101));
        }
        return seeds;
    }

    private static I23dBackendKind ParseBackendKind(string? value)
    {
        return (value ?? "auto").Trim().ToLowerInvariant() switch
        {
            "comfyui" or "comfy" => I23dBackendKind.ComfyUi,
            "gradio" or "gradio_pinokio" or "pinokio" => I23dBackendKind.GradioPinokio,
            "cloud" or "cloud_api" => I23dBackendKind.CloudApi,
            _ => I23dBackendKind.Auto
        };
    }

    private static string ResolveWorkerScriptPath(AppSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.I23dWorkerScriptPath) && File.Exists(settings.I23dWorkerScriptPath))
        {
            return settings.I23dWorkerScriptPath;
        }

        var inWorkspaceScripts = Path.Combine(settings.ScriptsDirectory, "i23d_worker.py");
        if (File.Exists(inWorkspaceScripts))
        {
            return inWorkspaceScripts;
        }

        var bundled = Path.Combine(AppContext.BaseDirectory, "Scripts", "i23d_worker.py");
        return File.Exists(bundled) ? bundled : inWorkspaceScripts;
    }

    public static IReadOnlyList<string> ListComfyUiWorkflowPresets(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return ListComfyUiWorkflowPresets(settings.ScriptsDirectory);
    }

    public static IReadOnlyList<string> ListComfyUiWorkflowPresets(string? scriptsDirectory)
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var candidateDirs = new List<string>();
        if (!string.IsNullOrWhiteSpace(scriptsDirectory))
        {
            candidateDirs.Add(scriptsDirectory.Trim());
        }

        var bundledScripts = Path.Combine(AppContext.BaseDirectory, "Scripts");
        candidateDirs.Add(bundledScripts);

        foreach (var dir in candidateDirs.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Directory.Exists(dir))
            {
                continue;
            }

            try
            {
                foreach (var file in Directory.GetFiles(dir, "comfyui_*.json", SearchOption.TopDirectoryOnly))
                {
                    var name = Path.GetFileName(file);
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        found.Add(name);
                    }
                }
            }
            catch
            {
                // Пропускаем недоступную директорию при сканировании пресетов.
            }
        }

        if (found.Count == 0)
        {
            return [AppSettings.DefaultComfyUiWorkflowPreset];
        }

        return found
            .OrderBy(static name => name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string ResolveEffectiveModelName(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return string.IsNullOrWhiteSpace(settings.ComfyUiModelName)
            ? AppSettings.DefaultComfyUiModelName
            : settings.ComfyUiModelName.Trim();
    }

    public static List<string> BuildWorkerArguments(
        string workerScript,
        string specPath,
        string reportPath,
        AppSettings settings,
        int effectiveTimeoutSeconds,
        bool dryRun = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workerScript);
        ArgumentException.ThrowIfNullOrWhiteSpace(specPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(reportPath);
        ArgumentNullException.ThrowIfNull(settings);

        var timeoutText = AppSettings.NormalizeI23dTimeoutSeconds(effectiveTimeoutSeconds)
            .ToString(CultureInfo.InvariantCulture);

        var args = new List<string>
        {
            workerScript,
            "--spec", specPath,
            "--report", reportPath,
            "--comfy-url", settings.I23dComfyUiBaseUrl,
            "--gradio-url", settings.I23dGradioPinokioBaseUrl,
            "--timeout", timeoutText
        };

        var workflowPath = ResolveWorkflowPath(settings, workerScript);
        if (!string.IsNullOrWhiteSpace(workflowPath) && File.Exists(workflowPath))
        {
            args.Add("--workflow");
            args.Add(workflowPath);
        }
        else if (!string.IsNullOrWhiteSpace(settings.ComfyUiWorkflowPreset))
        {
            args.Add("--workflow");
            args.Add(settings.ComfyUiWorkflowPreset.Trim());
        }

        var effectiveModel = ResolveEffectiveModelName(settings);
        if (!string.IsNullOrWhiteSpace(effectiveModel))
        {
            args.Add("--model");
            args.Add(effectiveModel);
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

    public static string ResolveWorkflowPath(AppSettings settings, string workerScriptPath)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var preset = settings.ComfyUiWorkflowPreset?.Trim() ?? string.Empty;
        var legacyPath = settings.I23dComfyUiWorkflowPath?.Trim() ?? string.Empty;
        var hasCustomPreset = !string.IsNullOrWhiteSpace(preset)
            && !string.Equals(preset, AppSettings.DefaultComfyUiWorkflowPreset, StringComparison.OrdinalIgnoreCase);

        if (hasCustomPreset)
        {
            var customResolved = ResolvePresetCandidatePath(preset, settings, workerScriptPath);
            if (!string.IsNullOrWhiteSpace(customResolved))
            {
                return customResolved;
            }
        }

        if (!string.IsNullOrWhiteSpace(legacyPath) && File.Exists(legacyPath))
        {
            return legacyPath;
        }

        if (!string.IsNullOrWhiteSpace(preset))
        {
            var presetResolved = ResolvePresetCandidatePath(preset, settings, workerScriptPath);
            if (!string.IsNullOrWhiteSpace(presetResolved))
            {
                return presetResolved;
            }
        }

        var sibling = Path.Combine(
            Path.GetDirectoryName(workerScriptPath) ?? settings.ScriptsDirectory,
            AppSettings.DefaultComfyUiWorkflowPreset);
        if (File.Exists(sibling))
        {
            return sibling;
        }

        return Path.Combine(AppContext.BaseDirectory, "Scripts", AppSettings.DefaultComfyUiWorkflowPreset);
    }

    private static string? ResolvePresetCandidatePath(string rawPreset, AppSettings settings, string workerScriptPath)
    {
        if (string.IsNullOrWhiteSpace(rawPreset))
        {
            return null;
        }

        var trimmed = rawPreset.Trim();
        if (Path.IsPathRooted(trimmed) && File.Exists(trimmed))
        {
            return trimmed;
        }

        var fileName = trimmed.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : trimmed + ".json";

        var workerDir = Path.GetDirectoryName(workerScriptPath);
        string[] baseDirs =
        [
            workerDir ?? string.Empty,
            settings.ScriptsDirectory ?? string.Empty,
            Path.Combine(AppContext.BaseDirectory, "Scripts")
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

        return null;
    }

    private static string ResolvePythonExecutable(string? configured)
    {
        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
        {
            return configured;
        }

        var candidateName = string.IsNullOrWhiteSpace(configured) ? "python" : configured.Trim();
        var pathEnv = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var sep = OperatingSystem.IsWindows() ? ';' : ':';
        var exts = OperatingSystem.IsWindows() && !candidateName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
            ? new[] { ".exe", string.Empty }
            : new[] { string.Empty };

        foreach (var dir in pathEnv.Split(sep, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            foreach (var ext in exts)
            {
                try
                {
                    var full = Path.Combine(dir, candidateName + ext);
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

        return candidateName;
    }

    private static void ForwardWorkerProgress(string line, Action<string> sink)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(line);
            if (doc.RootElement.ValueKind == JsonValueKind.Object
                && doc.RootElement.TryGetProperty("message", out var msgProp))
            {
                var pct = doc.RootElement.TryGetProperty("progress", out var pctProp) && pctProp.TryGetDouble(out var p)
                    ? $"{p.ToString("0", CultureInfo.InvariantCulture)}%"
                    : string.Empty;
                sink($"[i23d {pct}] {msgProp.GetString()}");
                return;
            }
        }
        catch
        {
            // Обычная текстовая строка лога.
        }

        sink($"[i23d] {line}");
    }

    private static string SanitizeAssetName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return "Generated_Object";
        }

        var sb = new StringBuilder(name.Length);
        foreach (var ch in name.Trim())
        {
            sb.Append(char.IsLetterOrDigit(ch) || ch is '_' or '-' ? ch : '_');
        }
        var cleaned = sb.ToString().Trim('_');
        return string.IsNullOrWhiteSpace(cleaned) ? "Generated_Object" : cleaned;
    }

    private static string ComputeSha256(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return string.Empty;
        }

        try
        {
            using var stream = File.OpenRead(filePath);
            var hash = SHA256.HashData(stream);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
        catch
        {
            return string.Empty;
        }
    }

    private static (int Width, int Height) TryReadImageDimensions(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            return (0, 0);
        }

        try
        {
            using var fs = File.OpenRead(filePath);
            if (fs.Length < 24)
            {
                return (0, 0);
            }

            Span<byte> header = stackalloc byte[24];
            if (fs.Read(header) < 24)
            {
                return (0, 0);
            }

            // PNG signature + IHDR chunk
            if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                && header[12] == (byte)'I' && header[13] == (byte)'H' && header[14] == (byte)'D' && header[15] == (byte)'R')
            {
                var w = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
                var h = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
                return (w, h);
            }
        }
        catch
        {
            // Игнорируем неподдерживаемый формат заголовка.
        }

        return (0, 0);
    }
}
```

### `Universal3DHub/Universal3DHub/ViewModels/SettingsViewModel.cs` (365 строк)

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

### `Universal3DHub/Universal3DHub/ViewModels/AiCopilotViewModel.cs` (4832 строк)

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

### `Universal3DHub/Universal3DHub/Views/SettingsWindow.xaml` (395 строк)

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

                        <StackPanel Grid.Row="14" Grid.Column="0" Grid.ColumnSpan="3" Margin="0,8,0,0">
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

### `Universal3DHub/Universal3DHub/Views/AiCopilotView.xaml` (509 строк)

```xml
<UserControl x:Class="Universal3DHub.Views.AiCopilotView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:models="clr-namespace:Universal3DHub.Models"
             Background="{DynamicResource CardBgBrush}"
             TextElement.Foreground="{DynamicResource PrimaryTextBrush}">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto" />
            <RowDefinition Height="Auto" />
            <RowDefinition Height="*" />
            <RowDefinition Height="Auto" />
            <RowDefinition Height="Auto" />
            <RowDefinition Height="Auto" />
            <RowDefinition Height="Auto" />
        </Grid.RowDefinitions>

        <!-- Панель выбора единственного активного Агента-Помощника (1 из 4) и базы Docs -->
        <Border Grid.Row="0" Background="{DynamicResource SubtleBgBrush}" BorderBrush="{DynamicResource BorderBrushToken}" BorderThickness="0,0,0,1" Padding="10,8">
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="*" />
                    <ColumnDefinition Width="Auto" />
                </Grid.ColumnDefinitions>

                <WrapPanel Grid.Column="0" VerticalAlignment="Center">
                    <TextBlock Text="Агент:" VerticalAlignment="Center" FontWeight="SemiBold" Foreground="{DynamicResource BodyTextBrush}" Margin="0,2,8,2" />

                    <Button Content="DAZ 3D"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.DAZ}"
                            FontSize="11"
                            Padding="9,4"
                            Margin="0,2,4,2"
                            ToolTip="Активировать Агента-Помощника DAZ Studio (остальные отключаются)">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsDazActive}" Value="True">
                                        <Setter Property="Background" Value="#2563EB" />
                                        <Setter Property="BorderBrush" Value="#2563EB" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <Button Content="Blender"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.Blender}"
                            FontSize="11"
                            Padding="9,4"
                            Margin="0,2,4,2"
                            ToolTip="Активировать Агента-Помощника Blender (остальные отключаются)">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsBlenderActive}" Value="True">
                                        <Setter Property="Background" Value="#2563EB" />
                                        <Setter Property="BorderBrush" Value="#2563EB" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <Button Content="3ds Max"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.Max3ds}"
                            FontSize="11"
                            Padding="9,4"
                            Margin="0,2,4,2"
                            ToolTip="Активировать Агента-Помощника 3ds Max (остальные отключаются)">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsMaxActive}" Value="True">
                                        <Setter Property="Background" Value="#2563EB" />
                                        <Setter Property="BorderBrush" Value="#2563EB" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <Button Content="inZOI ModKit"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.ModKit}"
                            FontSize="11"
                            Padding="9,4"
                            Margin="0,2,4,2"
                            ToolTip="Активировать QA-Агента inZOI ModKit (остальные отключаются)">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsModKitActive}" Value="True">
                                        <Setter Property="Background" Value="#2563EB" />
                                        <Setter Property="BorderBrush" Value="#2563EB" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <Button Content="Unreal UE5"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.Unreal}"
                            FontSize="11"
                            Padding="9,4"
                            Margin="0,2,4,2"
                            ToolTip="Активировать Агента Unreal Engine 5 (Python Live Bridge :17348)">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsUnrealActive}" Value="True">
                                        <Setter Property="Background" Value="#2563EB" />
                                        <Setter Property="BorderBrush" Value="#2563EB" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <Button Content="Unity"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.Unity}"
                            FontSize="11"
                            Padding="9,4"
                            Margin="0,2,4,2"
                            ToolTip="Активировать Агента Unity URP/HDRP (UnityLiveBridge.cs :17349)">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsUnityActive}" Value="True">
                                        <Setter Property="Background" Value="#2563EB" />
                                        <Setter Property="BorderBrush" Value="#2563EB" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <Button Content="Hub"
                            Command="{Binding SelectStationCommand}"
                            CommandParameter="{x:Static models:CopilotContext.General}"
                            FontSize="11"
                            Padding="8,4"
                            Margin="0,2,8,2"
                            ToolTip="Общий режим диспетчера Universal 3D Hub">
                        <Button.Style>
                            <Style TargetType="Button" BasedOn="{StaticResource {x:Type Button}}">
                                <Style.Triggers>
                                    <DataTrigger Binding="{Binding IsGeneralActive}" Value="True">
                                        <Setter Property="Background" Value="#475569" />
                                        <Setter Property="BorderBrush" Value="#475569" />
                                        <Setter Property="Foreground" Value="#FFFFFF" />
                                        <Setter Property="FontWeight" Value="SemiBold" />
                                    </DataTrigger>
                                </Style.Triggers>
                            </Style>
                        </Button.Style>
                    </Button>

                    <TextBlock Text="{Binding DocsStatusText}" VerticalAlignment="Center" FontSize="11" Foreground="{DynamicResource MutedTextBrush}" Margin="4,2,8,2" />
                </WrapPanel>

                <StackPanel Grid.Column="1" Orientation="Horizontal" VerticalAlignment="Center">
                    <Button Content="Обновить Docs" Command="{Binding ReloadDocsCommand}" FontSize="11" Padding="8,4" Margin="0,0,5,0" />
                    <Button Content="Выгрузить VRAM" Command="{Binding UnloadVramCommand}" FontSize="11" Padding="8,4" Margin="0,0,5,0" />
                    <Button Content="Очистить" Command="{Binding ClearChatCommand}" FontSize="11" Padding="8,4" />
                </StackPanel>
            </Grid>
        </Border>

        <!-- Статус активного агента, живые мосты, авто-цикл и эстафета Universal 3D Hub -->
        <Border Grid.Row="1" Background="{DynamicResource CardBgBrush}" BorderBrush="{DynamicResource BorderBrushToken}" BorderThickness="0,0,0,1" Padding="10,6">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto" />
                    <RowDefinition Height="Auto" />
                </Grid.RowDefinitions>

                <Grid Grid.Row="0" Margin="0,0,0,5">
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="*" />
                        <ColumnDefinition Width="Auto" />
                    </Grid.ColumnDefinitions>
                    <TextBlock Grid.Column="0" Text="{Binding ActiveAgentStatusText}" FontSize="11" FontWeight="SemiBold" Foreground="{DynamicResource PrimaryTextBrush}" VerticalAlignment="Center" TextTrimming="CharacterEllipsis" />
                    <TextBlock Grid.Column="1" Text="{Binding BridgeStatusSummary}" FontSize="11" FontFamily="Consolas" Foreground="{DynamicResource MutedTextBrush}" VerticalAlignment="Center" Margin="10,0,0,0" />
                </Grid>

                <WrapPanel Grid.Row="1" VerticalAlignment="Center">
                    <CheckBox Content="Авто-цикл Агента"
                              IsChecked="{Binding IsAgentLoopEnabled}"
                              FontSize="11"
                              Margin="0,2,10,2"
                              ToolTip="Автономный цикл активного Агента (DAZ / Blender / 3ds Max / ModKit / UE5 / Unity): сам инспектирует сцену, применяет инструменты с Undo и чинит ошибки" />
                    <Button Content="Снимок сцены"
                            Command="{Binding InspectActiveSceneCommand}"
                            FontSize="11"
                            Padding="8,3"
                            Margin="0,2,6,2"
                            ToolTip="Считать состояние сцены, плагинов, морфов и материалов активной станции в контекст Агента" />
                    <Button Content="Проверить мосты"
                            Command="{Binding CheckBridgesCommand}"
                            FontSize="11"
                            Padding="8,3"
                            Margin="0,2,12,2" />

                    <TextBlock Text="Эстафета Hub →" VerticalAlignment="Center" FontSize="11" FontWeight="SemiBold" Foreground="{DynamicResource BodyTextBrush}" Margin="0,2,6,2" />
                    <ComboBox Width="118"
                              ItemsSource="{Binding AvailableTransitionTargets}"
                              SelectedItem="{Binding TransitionTargetContext}"
                              FontSize="11"
                              Margin="0,2,6,2"
                              ToolTip="Выберите следующую программу или движок, в который Universal 3D Hub перенесет ассет" />
                    <Button Content="Передать →"
                            Command="{Binding TransitionToAgentCommand}"
                            Background="#0D9488"
                            Foreground="#FFFFFF"
                            BorderBrush="#0D9488"
                            FontWeight="SemiBold"
                            FontSize="11"
                            Padding="10,3"
                            Margin="0,2,0,2"
                            ToolTip="Отключить текущего Агента, выполнить экспорт/проверку/импорт через Universal 3D Hub и включить следующего Агента с передачей эстафеты" />
                </WrapPanel>
            </Grid>
        </Border>

        <!-- История сообщений и исполняемые блоки кода -->
        <ScrollViewer Grid.Row="2" VerticalScrollBarVisibility="Auto" Padding="10" Background="{DynamicResource SubtleBgBrush}">
            <ItemsControl ItemsSource="{Binding Messages}">
                <ItemsControl.ItemTemplate>
                    <DataTemplate>
                        <Border Margin="0,0,0,10" Padding="10" CornerRadius="6" BorderThickness="1">
                            <Border.Style>
                                <Style TargetType="Border">
                                    <Setter Property="Background" Value="{DynamicResource CardBgBrush}" />
                                    <Setter Property="BorderBrush" Value="{DynamicResource BorderBrushToken}" />
                                    <Style.Triggers>
                                        <DataTrigger Binding="{Binding IsUser}" Value="True">
                                            <Setter Property="Background" Value="{DynamicResource UserBubbleBgBrush}" />
                                            <Setter Property="BorderBrush" Value="{DynamicResource UserBubbleBorderBrush}" />
                                        </DataTrigger>
                                    </Style.Triggers>
                                </Style>
                            </Border.Style>

                            <StackPanel>
                                <!-- Заголовок сообщения -->
                                <Grid Margin="0,0,0,6">
                                    <Grid.ColumnDefinitions>
                                        <ColumnDefinition Width="Auto" />
                                        <ColumnDefinition Width="*" />
                                        <ColumnDefinition Width="Auto" />
                                    </Grid.ColumnDefinitions>
                                    <TextBlock Grid.Column="0" FontWeight="SemiBold" FontSize="11" Foreground="{DynamicResource PrimaryTextBrush}" Margin="0,0,8,0">
                                        <TextBlock.Style>
                                            <Style TargetType="TextBlock">
                                                <Setter Property="Text" Value="Агент-Помощник" />
                                                <Style.Triggers>
                                                    <DataTrigger Binding="{Binding IsUser}" Value="True">
                                                        <Setter Property="Text" Value="Вы" />
                                                    </DataTrigger>
                                                </Style.Triggers>
                                            </Style>
                                        </TextBlock.Style>
                                    </TextBlock>
                                    <TextBlock Grid.Column="1" Text="{Binding Context}" FontSize="11" Foreground="{DynamicResource SubtleTextBrush}" />
                                    <TextBlock Grid.Column="2" Text="{Binding TimeLabel}" FontSize="11" FontFamily="Consolas" Foreground="{DynamicResource SubtleTextBrush}" />
                                </Grid>

                                <!-- Прикрепленный скриншот активного окна (если есть) -->
                                <StackPanel Visibility="{Binding HasScreenshot, Converter={StaticResource BoolToVis}}" Margin="0,0,0,8">
                                    <TextBlock Text="{Binding CapturedWindowTitle, StringFormat='Скриншот окна: {0}'}" FontSize="11" Foreground="{DynamicResource MutedTextBrush}" Margin="0,0,0,4" />
                                    <Image Source="{Binding ScreenshotThumbnail}" MaxHeight="160" HorizontalAlignment="Left" Stretch="Uniform" />
                                </StackPanel>

                                <!-- Сегменты текста и блоков кода -->
                                <ItemsControl ItemsSource="{Binding Segments}">
                                    <ItemsControl.ItemTemplate>
                                        <DataTemplate>
                                            <StackPanel Margin="0,0,0,6">
                                                <!-- Текстовый сегмент -->
                                                <TextBox Text="{Binding Text, Mode=OneWay}"
                                                         IsReadOnly="True"
                                                         BorderThickness="0"
                                                         Background="Transparent"
                                                         TextWrapping="Wrap"
                                                         FontSize="12"
                                                         Foreground="{DynamicResource BodyTextBrush}"
                                                         Padding="0">
                                                    <TextBox.Style>
                                                        <Style TargetType="TextBox">
                                                            <Setter Property="Visibility" Value="Visible" />
                                                            <Style.Triggers>
                                                                <DataTrigger Binding="{Binding IsCode}" Value="True">
                                                                    <Setter Property="Visibility" Value="Collapsed" />
                                                                </DataTrigger>
                                                            </Style.Triggers>
                                                        </Style>
                                                    </TextBox.Style>
                                                </TextBox>

                                                <!-- Сегмент кода с кнопками «Выполнить в 3D-редакторе» и «Копировать» -->
                                                <Border Visibility="{Binding IsCode, Converter={StaticResource BoolToVis}}"
                                                        Background="{DynamicResource CodeBlockBgBrush}"
                                                        BorderBrush="#334155"
                                                        BorderThickness="1"
                                                        CornerRadius="6"
                                                        Padding="10"
                                                        Margin="0,2,0,2">
                                                    <StackPanel DataContext="{Binding CodeBlock}">
                                                        <Grid Margin="0,0,0,6">
                                                            <Grid.ColumnDefinitions>
                                                                <ColumnDefinition Width="*" />
                                                                <ColumnDefinition Width="Auto" />
                                                            </Grid.ColumnDefinitions>
                                                            <TextBlock Grid.Column="0" Text="{Binding TargetLabel}" FontSize="11" FontWeight="SemiBold" Foreground="#93C5FD" VerticalAlignment="Center" />
                                                            <StackPanel Grid.Column="1" Orientation="Horizontal">
                                                                <Button Content="Копировать"
                                                                        Command="{Binding DataContext.CopyCodeBlockCommand, RelativeSource={RelativeSource AncestorType=UserControl}}"
                                                                        CommandParameter="{Binding}"
                                                                        FontSize="11"
                                                                        Padding="8,3"
                                                                        Margin="0,0,6,0" />
                                                                <Button Content="Выполнить в 3D-редакторе"
                                                                        Command="{Binding DataContext.ExecuteCodeBlockCommand, RelativeSource={RelativeSource AncestorType=UserControl}}"
                                                                        CommandParameter="{Binding}"
                                                                        Background="#16A34A"
                                                                        Foreground="#FFFFFF"
                                                                        BorderBrush="#16A34A"
                                                                        FontWeight="SemiBold"
                                                                        FontSize="11"
                                                                        Padding="10,3" />
                                                            </StackPanel>
                                                        </Grid>

                                                        <TextBox Text="{Binding Code, Mode=OneWay}"
                                                                 IsReadOnly="True"
                                                                 FontFamily="Consolas"
                                                                 FontSize="11.5"
                                                                 Foreground="#E2E8F0"
                                                                 Background="{DynamicResource CodeInnerBgBrush}"
                                                                 BorderBrush="#1E293B"
                                                                 TextWrapping="Wrap"
                                                                 VerticalContentAlignment="Top"
                                                                 MaxHeight="220"
                                                                 VerticalScrollBarVisibility="Auto"
                                                                 Padding="8" />

                                                        <Border Visibility="{Binding HasExecutionOutput, Converter={StaticResource BoolToVis}}"
                                                                Background="{DynamicResource CodeOutputBgBrush}"
                                                                CornerRadius="4"
                                                                Padding="8,5"
                                                                Margin="0,6,0,0">
                                                            <TextBlock Text="{Binding ExecutionOutput}"
                                                                       FontFamily="Consolas"
                                                                       FontSize="11"
                                                                       Foreground="#F8FAFC"
                                                                       TextWrapping="Wrap" />
                                                        </Border>
                                                    </StackPanel>
                                                </Border>
                                            </StackPanel>
                                        </DataTemplate>
                                    </ItemsControl.ItemTemplate>
                                </ItemsControl>
                            </StackPanel>
                        </Border>
                    </DataTemplate>
                </ItemsControl.ItemTemplate>
            </ItemsControl>
        </ScrollViewer>

        <!-- Превью прикрепленного скриншота перед отправкой -->
        <Border Grid.Row="3"
                Visibility="{Binding HasPendingScreenshot, Converter={StaticResource BoolToVis}}"
                Background="{DynamicResource UserBubbleBgBrush}"
                BorderBrush="{DynamicResource UserBubbleBorderBrush}"
                BorderThickness="0,1,0,0"
                Padding="10,6">
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="Auto" />
                    <ColumnDefinition Width="*" />
                    <ColumnDefinition Width="Auto" />
                </Grid.ColumnDefinitions>
                <Image Grid.Column="0" Source="{Binding PendingScreenshotThumbnail}" Height="38" Margin="0,0,8,0" />
                <TextBlock Grid.Column="1" Text="{Binding PendingScreenshotTitle, StringFormat='Прикреплен скриншот: {0}'}" FontSize="11" Foreground="{DynamicResource UserBubbleTextBrush}" VerticalAlignment="Center" TextTrimming="CharacterEllipsis" />
                <Button Grid.Column="2" Content="Убрать" Command="{Binding ClearScreenshotCommand}" FontSize="11" Padding="8,3" />
            </Grid>
        </Border>

        <!-- Компактная панель Image-to-3D (файл/F9, режим, качество, seed, прямой импорт в 3ds Max) -->
        <Border Grid.Row="4"
                AllowDrop="True"
                DragOver="I23dPanel_DragOver"
                Drop="I23dPanel_Drop"
                Background="{DynamicResource SubtleBgBrush}"
                BorderBrush="{DynamicResource BorderBrushToken}"
                BorderThickness="0,1,0,0"
                Padding="10,5">
            <WrapPanel VerticalAlignment="Center">
                <TextBlock Text="Image→3D:" FontSize="11" FontWeight="SemiBold" Foreground="{DynamicResource BodyTextBrush}" VerticalAlignment="Center" Margin="0,2,6,2" />
                <Button Content="Фото..." Command="{Binding SelectI23dImageCommand}" FontSize="11" Padding="7,2" Margin="0,2,4,2" ToolTip="Выбрать файл изображения (PNG/JPG/WEBP/BMP) или перетащить сюда" />
                <Button Content="Из F9" Command="{Binding UseScreenshotForI23dCommand}" FontSize="11" Padding="7,2" Margin="0,2,6,2" ToolTip="Взять текущий скриншот F9 или снять активное окно" />
                <TextBlock Text="{Binding I23dReferenceLabel}" FontSize="10.5" Foreground="{DynamicResource MutedTextBrush}" VerticalAlignment="Center" MaxWidth="140" TextTrimming="CharacterEllipsis" Margin="0,2,8,2" ToolTip="{Binding I23dReferencePath}" />
                <ComboBox ItemsSource="{Binding I23dModeOptions}" SelectedItem="{Binding I23dMode}" FontSize="10.5" MinWidth="128" Margin="0,2,4,2" ToolTip="Режим генерации (FullMeshAndPbr / VertexColor / Gray / TextureOnly)" />
                <ComboBox ItemsSource="{Binding I23dQualityOptions}" SelectedItem="{Binding I23dQuality}" FontSize="10.5" MinWidth="68" Margin="0,2,4,2" ToolTip="Качество (draft / final / best)" />
                <TextBlock Text="Seed:" FontSize="10.5" Foreground="{DynamicResource MutedTextBrush}" VerticalAlignment="Center" Margin="2,2,3,2" />
                <TextBox Text="{Binding I23dSeedCount, UpdateSourceTrigger=PropertyChanged}" Width="30" FontSize="10.5" HorizontalContentAlignment="Center" Padding="2,1" Margin="0,2,6,2" ToolTip="Количество seed в пакете (1–8)" />
                <CheckBox Content="В 3ds Max" IsChecked="{Binding I23dDirectImportTo3dsMax}" FontSize="10.5" Foreground="{DynamicResource BodyTextBrush}" VerticalAlignment="Center" Margin="0,2,8,2" ToolTip="Прямой импорт готового ассета в 3ds Max (import_reconstructed_asset)" />
                <ComboBox ItemsSource="{Binding AvailableComfyUiWorkflowPresets}" SelectedItem="{Binding ComfyUiWorkflowPreset}" FontSize="10.5" MinWidth="150" MaxWidth="220" Margin="0,2,2,2" ToolTip="Пресет графа ComfyUI (Scripts/comfyui_*.json)" />
                <Button Content="↻" Command="{Binding RefreshComfyUiPresetsCommand}" FontSize="10.5" Padding="5,2" Margin="0,2,4,2" ToolTip="Пересканировать пресеты Scripts/comfyui_*.json" />
                <ComboBox ItemsSource="{Binding AvailableComfyUiModels}" Text="{Binding ComfyUiModelName, UpdateSourceTrigger=PropertyChanged}" IsEditable="True" FontSize="10.5" MinWidth="150" MaxWidth="220" Margin="0,2,6,2" ToolTip="Имя 3D-модели ComfyUI для подстановки в __MODEL__" />
                <Button Content="План" Command="{Binding PrepareI23dPlanCommand}" FontSize="11" FontWeight="SemiBold" Padding="8,2" Margin="0,2,0,2" ToolTip="Фаза 1: собрать i23d_spec.json (awaiting_confirmation) без запуска воркера" />
            </WrapPanel>
        </Border>

        <!-- Полоса подтверждения спеки i23d_spec.json (Фаза 2) -->
        <Border Grid.Row="5"
                Visibility="{Binding HasPendingI23dSpec, Converter={StaticResource BoolToVis}}"
                Background="{DynamicResource UserBubbleBgBrush}"
                BorderBrush="{DynamicResource UserBubbleBorderBrush}"
                BorderThickness="0,1,0,0"
                Padding="10,5">
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="*" />
                    <ColumnDefinition Width="Auto" />
                    <ColumnDefinition Width="Auto" />
                </Grid.ColumnDefinitions>
                <TextBlock Grid.Column="0" Text="{Binding PendingI23dSummary, StringFormat='Ожидает подтверждения: {0}'}" FontSize="11" Foreground="{DynamicResource UserBubbleTextBrush}" VerticalAlignment="Center" TextTrimming="CharacterEllipsis" />
                <Button Grid.Column="1" Content="Подтвердить и запустить" Command="{Binding ConfirmI23dRunCommand}" Background="#16A34A" Foreground="#FFFFFF" BorderBrush="#16A34A" FontWeight="SemiBold" FontSize="11" Padding="9,3" Margin="8,0,5,0" />
                <Button Grid.Column="2" Content="Отмена" Command="{Binding CancelI23dPlanCommand}" FontSize="11" Padding="8,3" />
            </Grid>
        </Border>

        <!-- Поле ввода и кнопки отправки / скриншота -->
        <Border Grid.Row="6" Background="{DynamicResource CardBgBrush}" BorderBrush="{DynamicResource BorderBrushToken}" BorderThickness="0,1,0,0" Padding="10">
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition Width="*" />
                    <ColumnDefinition Width="8" />
                    <ColumnDefinition Width="Auto" />
                </Grid.ColumnDefinitions>
                <TextBox Grid.Column="0"
                         Text="{Binding InputText, UpdateSourceTrigger=PropertyChanged}"
                         AcceptsReturn="True"
                         TextWrapping="Wrap"
                         Height="120"
                         MinHeight="96"
                         FontSize="13"
                         Padding="8,6"
                         VerticalContentAlignment="Top"
                         VerticalScrollBarVisibility="Auto"
                         ToolTip="Задайте задачу активному Агенту-Помощнику (Enter — новая строка, Ctrl+Enter — отправить)">
                    <TextBox.InputBindings>
                        <KeyBinding Modifiers="Control" Key="Return" Command="{Binding SendMessageCommand}" />
                    </TextBox.InputBindings>
                </TextBox>
                <StackPanel Grid.Column="2" Orientation="Vertical" VerticalAlignment="Center">
                    <Button Content="Скриншот окна (F9)"
                            Command="{Binding CaptureScreenshotCommand}"
                            FontSize="11"
                            Padding="10,4"
                            Margin="0,0,0,5"
                            ToolTip="Захватить активное окно 3D-редактора или ModKit (также работает глобально по Ctrl+Shift+F9)" />
                    <StackPanel Orientation="Horizontal">
                        <Button Content="Отправить ИИ"
                                Command="{Binding SendMessageCommand}"
                                Background="#2563EB"
                                Foreground="#FFFFFF"
                                BorderBrush="#2563EB"
                                FontWeight="SemiBold"
                                FontSize="12"
                                Padding="10,5"
                                ToolTip="Отправить команду (также Ctrl+Enter в поле ввода)" />
                        <Button Content="Стоп"
                                Command="{Binding StopGenerationCommand}"
                                Visibility="{Binding IsSending, Converter={StaticResource BoolToVis}}"
                                Background="#DC2626"
                                Foreground="#FFFFFF"
                                BorderBrush="#DC2626"
                                FontWeight="SemiBold"
                                FontSize="12"
                                Padding="10,5"
                                Margin="6,0,0,0"
                                ToolTip="Прервать текущую потоковую генерацию ИИ" />
                    </StackPanel>
                </StackPanel>
            </Grid>
        </Border>
    </Grid>
</UserControl>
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