# Контекст задачи

### `src/utils/projectFiles.ts` (269 строк)

```text
import JSZip from 'jszip';
import stateJson from '../../handoff/STATE.json';

export type ProjectFileGroup =
  | 'stage1'
  | 'wpf'
  | 'scripts'
  | 'docs'
  | 'handoff'
  | 'config'
  | 'src'
  | 'assets';

export interface ProjectFileEntry {
  path: string;
  name: string;
  group: ProjectFileGroup;
  content?: string;
  fetchUrl?: string;
  isBinary?: boolean;
  loader?: () => Promise<string>;
}

const rawTextGlobs = import.meta.glob<string>(
  [
    '/AGENTS.md',
    '/CHANGELOG.md',
    '/LICENSE',
    '/PROMT.md',
    '/README.md',
    '/USER_GUIDE.md',
    '/bone_mapping.json',
    '/bone_mapping_spec.md',
    '/index.html',
    '/package.json',
    '/tsconfig.json',
    '/vite.config.ts',
    '/Docs/**/*.{md,txt,json}',
    '/Scripts/**/*.{py,dsa,cs,json,ptex}',
    '/Universal3DHub/**/*.{cs,xaml,csproj,sln,md}',
    '/handoff/**/*.{md,json,txt,patch}',
    '/tools/**/*.{py,ps1,cmd}',
    '/logs/**/*.txt',
    '/src/**/*.{ts,tsx,css,d.ts}',
  ],
  {
    query: '?raw',
    import: 'default',
  }
);

const manualTextLoaders: Record<string, () => Promise<string>> = {
  '/.gitattributes': () => import('/.gitattributes?raw').then((m) => m.default),
  '/.gitignore': () => import('/.gitignore?raw').then((m) => m.default),
  '/.env.example': () => import('virtual:env-example').then((m) => m.default),
  '/.github/workflows/ci.yml': () => import('/.github/workflows/ci.yml?raw').then((m) => m.default),
  '/.github/workflows/verify.yml': () => import('/.github/workflows/verify.yml?raw').then((m) => m.default),
  '/src/utils/projectFiles.ts': () => import('/src/utils/projectFiles.ts?raw').then((m) => m.default),
};

const binaryAssetUrls = import.meta.glob<string>(
  ['/Docs/**/*.{jpg,jpeg,png,webp,gif}'],
  {
    query: '?url',
    import: 'default',
    eager: true,
  }
);

const PUBLIC_AISTUDIO_ASSETS: string[] = [
  'api_examples_ref_f455f258.txt',
  'daz_Female_spec_f37ec455.json',
  'daz_Male_spec_c63005de.json',
  'daz_g2_Female_spec_1d232222.json',
  'daz_g2_Male_spec_6682af0a.json',
  'daz_g3_Female_spec_c40da837.json',
  'daz_g3_Male_spec_5248f06e.json',
  'daz_g8_Female_spec_e527de57.json',
  'daz_g8_Male_spec_54330296.json',
  'daz_g8_spec_45a899cf.json',
  'daz_g9_spec_7a56a778.json',
  'env_and_contract_989df239.md',
  'inzoi_Female_spec_c0db6248.json',
  'inzoi_Male_spec_42897496.json',
  'inzoi_skeleton_spec_b9439821.json',
  'modkit_rules_21d5cccd.md',
];

function normalizeRepoPath(rawKey: string): string {
  return rawKey.replace(/^\/+/, '');
}

function classifyGroup(repoPath: string): ProjectFileGroup {
  if (repoPath === 'bone_mapping.json' || repoPath === 'bone_mapping_spec.md') {
    return 'stage1';
  }
  if (repoPath.startsWith('Universal3DHub/')) {
    return 'wpf';
  }
  if (repoPath.startsWith('Scripts/')) {
    return 'scripts';
  }
  if (repoPath.startsWith('Docs/')) {
    return 'docs';
  }
  if (
    repoPath.startsWith('handoff/') ||
    repoPath.startsWith('tools/') ||
    repoPath.startsWith('.github/') ||
    repoPath.startsWith('logs/') ||
    repoPath === 'AGENTS.md' ||
    repoPath === 'PROMT.md'
  ) {
    return 'handoff';
  }
  if (repoPath.startsWith('src/')) {
    return 'src';
  }
  if (repoPath.startsWith('public/')) {
    return 'assets';
  }
  return 'config';
}

function fileNameFromPath(path: string): string {
  const idx = path.lastIndexOf('/');
  return idx >= 0 ? path.slice(idx + 1) : path;
}

export const CURRENT_PROJECT_TASK: string =
  typeof (stateJson as { task?: unknown }).task === 'string'
    ? (stateJson as { task: string }).task
    : 'snapshot';

export const DEFAULT_GITHUB_ARCHIVE_NAME = `Universal3DHub-GitHub-${CURRENT_PROJECT_TASK}.zip`;

export function getProjectFiles(): ProjectFileEntry[] {
  const entries: ProjectFileEntry[] = [];

  for (const [rawKey, loader] of Object.entries({ ...rawTextGlobs, ...manualTextLoaders })) {
    const repoPath = normalizeRepoPath(rawKey);
    entries.push({
      path: repoPath,
      name: fileNameFromPath(repoPath),
      group: classifyGroup(repoPath),
      loader,
    });
  }

  for (const [rawKey, url] of Object.entries(binaryAssetUrls)) {
    const repoPath = normalizeRepoPath(rawKey);
    entries.push({
      path: repoPath,
      name: fileNameFromPath(repoPath),
      group: classifyGroup(repoPath),
      fetchUrl: url,
      isBinary: true,
    });
  }

  for (const filename of PUBLIC_AISTUDIO_ASSETS) {
    const repoPath = `public/assets/aistudio/${filename}`;
    entries.push({
      path: repoPath,
      name: filename,
      group: 'assets',
      fetchUrl: `/assets/aistudio/${filename}`,
    });
  }

  entries.sort((a, b) => a.path.localeCompare(b.path));
  return entries;
}

export async function resolveFileContent(file: ProjectFileEntry): Promise<string> {
  if (typeof file.content === 'string') {
    return file.content;
  }
  if (file.isBinary) {
    return '';
  }
  if (file.loader) {
    const text = await file.loader();
    file.content = text;
    return text;
  }
  if (file.fetchUrl) {
    const res = await fetch(file.fetchUrl);
    if (!res.ok) {
      throw new Error(`Не удалось загрузить ${file.path} (${res.status})`);
    }
    const text = await res.text();
    file.content = text;
    return text;
  }
  return '';
}

function triggerBlobDownload(blob: Blob, filename: string): void {
  const url = URL.createObjectURL(blob);
  const anchor = document.createElement('a');
  anchor.href = url;
  anchor.download = filename;
  document.body.appendChild(anchor);
  anchor.click();
  anchor.remove();
  URL.revokeObjectURL(url);
}

export async function downloadSingleProjectFile(file: ProjectFileEntry): Promise<void> {
  if (file.isBinary && file.fetchUrl) {
    const res = await fetch(file.fetchUrl);
    if (!res.ok) {
      throw new Error(`Не удалось скачать ${file.path}`);
    }
    const blob = await res.blob();
    triggerBlobDownload(blob, file.name);
    return;
  }
  const text = await resolveFileContent(file);
  const blob = new Blob([text], { type: 'text/plain;charset=utf-8' });
  triggerBlobDownload(blob, file.name);
}

function getZipLocalNow(): Date {
  const now = new Date();
  // JSZip encodes DOS header using getUTCHours/getUTCDate; shift by timezone offset
  // so Windows Explorer / WinRAR / 7-Zip extract the user's real local timestamp.
  return new Date(now.getTime() - now.getTimezoneOffset() * 60_000);
}

async function addEntryToZip(zip: JSZip, file: ProjectFileEntry, date: Date): Promise<void> {
  if (file.isBinary && file.fetchUrl) {
    const res = await fetch(file.fetchUrl);
    if (!res.ok) {
      throw new Error(`Ошибка чтения бинарного файла ${file.path}`);
    }
    const buffer = await res.arrayBuffer();
    zip.file(file.path, buffer, { date });
    return;
  }

  const text = await resolveFileContent(file);
  zip.file(file.path, text, { date });
}

export async function downloadProjectZip(
  files: ProjectFileEntry[],
  archiveName: string
): Promise<void> {
  const zip = new JSZip();
  const stamp = getZipLocalNow();
  for (const file of files) {
    await addEntryToZip(zip, file, stamp);
  }
  const blob = await zip.generateAsync({
    type: 'blob',
    compression: 'DEFLATE',
    compressionOptions: { level: 6 },
  });
  triggerBlobDownload(blob, archiveName);
}

export async function downloadGitHubRepoZip(
  files: ProjectFileEntry[],
  archiveName = DEFAULT_GITHUB_ARCHIVE_NAME
): Promise<void> {
  await downloadProjectZip(files, archiveName);
}
```

### `README.md` (185 строк)

```markdown
# Universal 3D Hub — Мульти-движковая 3D-платформа и Единый 3D-Копилот (DAZ ↔ Blender 4.2–5.2 ↔ 3ds Max ↔ inZOI ModKit / UE5 / Unity)

![Universal 3D Hub — главное окно и 3D-Копилот](Docs/screenshot.jpg)

**Universal 3D Hub** — это настольный оркестратор для Windows (C# `.NET 9.0 WPF`, Win64), набор 3D-скриптов (`bpy`, `pymxs`, DAZ Script, UE5 Python, Unity C# Editor) и единый сквозной **3D-Копилот (VLM + LLM)** для автоматизированной и творческой работы с персонажами, одеждой, волосами, пропсами, позами, мимикой и анимациями между **DAZ Studio (Genesis 1 / 2 / 3 / 8 / 9)**, **Blender 4.2–5.2**, **Autodesk 3ds Max 2024+**, **inZOI ModKit**, **Unreal Engine 5** и **Unity (URP / HDRP)**.

> **Статус проекта: Открытое тестирование (Этап 5)**  
> Репозиторий и пакет предназначены для моддеров inZOI, 3D-художников и инди-разработчиков на UE5 / Unity. При любых сбоях используйте кнопку **«Скопировать полный отчет об ошибке»** и приложите текст в GitHub Issues или комментарии на Nexus Mods.

**Архитектура и разработка с помощью ИИ**
> Концепция Hub-and-Spoke маршрутизатора, контракт данных (`Docs/modkit_rules.md`), методика снятия эталонных дампов скелетов (`inzoi_skeleton_spec`, `daz_g8_spec`) и поэтапная спецификация разработки подготовлены при участии **Google Gemini**.  
> Архитектура пайплайна, математика пересчета скелетов, WPF-приложение и скрипты-бриджи разработаны в **[Google AI Studio](https://aistudio.google.com/)** с использованием модели **Gemini**.

---

## Основные возможности (Этап 5)

### 1. Визуальный конструктор маршрутов (`Auto` и `Manual`)
- Свободная сборка цепочки из **7 узлов**: **`DAZ`**, **`Blender`**, **`Max3ds`**, **`LocalAI`**, **`ModKit`**, **`Unreal`** и **`Unity`** с сохранением состояния и творческой памяти в `manifest.json`.
- **5 готовых пресетов в один клик:**
  - **`DAZ → Blender → AI → Max → ModKit`** — полный цикл с VLM-инспекцией и ручной симуляцией ткани/проверкой в 3ds Max;
  - **`DAZ → Blender → ModKit`** — ускоренный автоматический перенос в inZOI ModKit;
  - **`DAZ → Blender → UE5`** — подготовка `SK_`/`SM_`/`A_` FBX, DirectX PBR текстур и авто-импорт в Unreal Engine 5;
  - **`DAZ → Blender → Unity`** — пересчёт в `Y-Up` метры (`0.01`), `UnityHumanoid` и URP/HDRP текстур + настройка `ModelImporter`;
  - **`ModKit → Blender → AI → DAZ`** — обратный перенос ассетов игры на любое поколение DAZ Genesis 1–9.
- Режим **`Auto` / `Manual`** на каждом узле с автоматическими резервными копиями FBX в `Backups/` перед ручными и ИИ-шагами.

### 2. Мульти-движковый маппинг скелетов (`bone_mapping.json` v3.0.0)
- **9 исходных профилей DAZ:** `Genesis 1` (`F/M`, T-Pose, 72 кости), `Genesis 2` (`F/M`, T-Pose, 80 костей), `Genesis 3` (`F/M`, T-Pose, 172 кости), `Genesis 8` (`F/M`, A-Pose, 170 костей), `Genesis 9` (`Unisex`, A-Pose, 143 кости). Автоопределение по костям сцены и склейка `.001+` дубликатов.
- **3 целевых профиля движков (`targetProfiles`):**
  - **`InzoiBase` (`inZOI ModKit`):** `Z-Up`, `-Y` вперёд, `1 unit = 1 cm`, корень `root`, A-Pose, лимит **4 кости** на вершину + `Normalize All`, поправка роста по эталону `Zoi_*_Body.fbx` (отключается опцией **`PreserveCustomProportions`** для карликов, детей и гигантов).
  - **`Ue5Mannequin` (`Unreal Engine 5`):** `Z-Up`, `-Y` вперёд, `1 unit = 1 cm`, корень `root`, лимит 4–8 костей, поддержка IK-helper костей (`ik_foot_*`, `ik_hand_*`) и `Ue5Mannequin` маппинга.
  - **`UnityHumanoid` (`Unity URP / HDRP`):** левосторонняя **`Y-Up`**, `+Z` вперёд, **`1 unit = 1 m`** (автоматический `global_scale = 0.01` при экспорте из Blender и `ModelImporter.globalScale = 0.01f` в Unity), имена костей стандарта **Mecanim Humanoid** (`Hips`, `Spine`, `Chest`, `UpperChest`, `Neck`, `Head`, `LeftUpperArm` и т.д.).
- **Гибкие правила слияния весов:**
  - **Twist-кости:** 1:1 по умолчанию или слияние в родителя;
  - **Грудные кости (`lPectoral/rPectoral`):** слияние в `spine_05` по умолчанию (для одежды) или сохранение 1:1 (`clavicle_pec_l/r`);
  - **Лицо и анатомия:** 77 лицевых костей DAZ G8 при риге без мимики сливаются в `head` (при этом флаг `ExportMorphs = true` сохраняет все морфы как BlendShapes/Shape Keys); флаг `ExportAnatomicalMeshes` пробрасывает анатомические дополнения со слиянием лишних костей в `pelvis`.

### 3. Одежда, статика (`UCX_`, `UV1`), Автоперенос материалов (`materials_spec.json`) и PBR
- **Авто-подгонка одежды (`Clothing`/`Hair`):** перенос весов и подгонка посадки по `Zoi_Female_Body.fbx` / `Zoi_Male_Body.fbx` (с уважением `PreserveCustomProportions`).
- **Статические пропсы (`StaticProp`):** авто-генерация коллизий **`UCX_<MeshName>`** и второго UV-канала лайтмапы **`UV1`**.
- **Автоперенос параметров материалов (`materials_spec.json`):** `blender_worker.py` извлекает значения `Principled BSDF` (`baseColor`, `metallic`, `roughness`, `specular`, `emissionColor`, `emissionStrength`, `alphaMode`), сохраняет `materials_spec.json` в папку задачи и автоматически создаёт/настраивает `MaterialInstanceConstant` в UE5 или URP/HDRP `.mat` в Unity при активном Live Bridge.
- **Конвейер текстур (`TexturePipelineService`) для 3 стандартов (`TargetTextureProfile`):**
  - **`Ue5Inzoi` (UE5 & inZOI ModKit):** `_D` (Albedo), `_N` (**авто-инверсия канала Y** OpenGL → DirectX), `_ORM` (`R=AO, G=Roughness, B=Metallic`), `_M` (Opacity/Mask).
  - **`UnityHdrp` (Unity HDRP):** `_Albedo`, OpenGL `_Normal` (**без инверсии Y**), `_MaskMap` (`R=Metallic, G=AO, B=255, A=Smoothness = 255 - Roughness`).
  - **`UnityUrp` (Unity URP):** `_Albedo`, OpenGL `_Normal` (**без инверсии Y**), `_MetallicSmoothness` (`RGB=Metallic, A=Smoothness`).
- **Вкладка «Превью и текстуры» и «Пакетная очередь»:** встроенный галерейный просмотр `preview_*.png` и PBR-текстур с размерами и QA-статусом, а также пакетная обработка очереди FBX-файлов/папок.

### 4. Единый сквозной 3D-Копилот (`Stateful Copilot`), Творческая память и Эстафета на 6 станций
- **Единый напарник (1 активная станция за раз под 8 ГБ VRAM):** переключение между **`DAZ 3D`**, **`Blender`**, **`3ds Max`**, **`inZOI ModKit`**, **`Unreal UE5`**, **`Unity`** и диспетчером **`Hub`**. При переходе Hub отключает предыдущую станцию, выгружает VRAM (если включено), экспортирует/проверяет/импортирует ассет и передаёт эстафету следующему агенту.
- **Общая творческая память проекта (`CreativeContext` в `manifest.json`):** сквозной контекст хранит текущую цель, целевой движок, применённые морфы/Shape Keys, правки анимации и поз, изменения материалов/света, список обнаруженных плагинов/аддонов на каждой станции и историю переходов (`HandoffHistory`). При смене станции чужие блоки кода автоматически скрываются из промпта, чтобы модель не путала синтаксис (`bpy` / `pymxs` / `.dsa` / `unreal` / `UnityEditor`).
- **Интерактивное творчество в сцене (не только экспорт):**
  - инспекция **установленных плагинов/аддонов**, морфов/Shape Keys, материалов и ключевых кадров/Actions;
  - создание и правка **анимаций на таймлайне (30 FPS)**, **поз и зеркалирования**, **Shape Keys / Morpher / BlendShapes**, **материалов (Principled BSDF / `Specular IOR Level` в Blender 4.2–5.2 / URP-HDRP / UE5 MaterialInstance)**, **света/HDRI**, **WAV-звука**, а также работа с **нестандартными пропорциями (карлик/гигант, уши, клыки)**;
  - поддержка **Blender 4.2–5.2** (без устаревшего `use_auto_smooth`, корректные **Slotted Actions** для Blender 4.4–5.x).
- **Модульная база знаний (`Docs/`: 21 документ, 17 скиллов):** компактные скиллы подгружаются точечно по активной станции и ключевым словам в запросе пользователя (анимация, позы, морфы, моделирование, материалы + локальная генерация SD/Flux, свет, звук, пропорции и гибриды, UE5, Unity).
- **Расширенные инструменты Копилота (завершенный этап `T-001`–`T-019b` + `T-009`):** быстрый индекс библиотек DAZ (`DazLibraryIndexService`), 4-ракурсный QA-рендер для VLM (`render_qa_check`), геометрический аудит (`validate_scene_qa`), Blender `--background` headless режим, JSON-рецепты (`run_recipe`), 2-костный IK стоп, послойная подгонка одежды/гардероба, смена материалов в Blender/DAZ, смысловое позирование по `world_bbox`, кросс-конвертация Genesis `G1–G9`, сборка гибридных существ (`centaur`, `fairy_winged`, `harpy`, `naga_lamia`) и локальная генерация/валидация PBR-текстур SD/Flux (`generate_pbr_texture`).
- **Живой стриминг SSE, кнопка «Стоп» и автосохранение чата:** ответы Копилота выводятся в реальном времени по мере генерации токенов, прерываются кнопкой **«Стоп»**, а история диалога автоматически сохраняется в `%LOCALAPPDATA%\Universal3DHub\copilot_history.json` и папке активной задачи.
- **Быстрый интерактивный режим для Agent Orchestrator:** при подключении к `:5055/v1` включённая опция **`UseAgentOrchestratorFastForCopilot`** автоматически использует `agent-orchestrator-fast` в живом чате (ускоренные ответы без ожидания 3 ролей), оставляя `agent-orchestrator-auto` для автономного узла `LocalAI` в маршруте.

### 5. Шесть Живых мостов (`Live Command Bridge`) с 1-клик установкой и безопасным Undo
- **Быстрая установка прямо из «Настроек» (вкладка 1):** кнопки **`Установить аддон в Blender`** (во все найденные версии `%APPDATA%\Blender Foundation\Blender\*`), **`Установить UnityLiveBridge.cs`** (в `<UnityProject>\Assets\Editor\`) и **`Скопировать мост UE5 (.py)`** (в папку проектов UE5 + путь в буфер обмена для *Startup Scripts*).

| Станция | Адрес / Механизм | Скрипт-мост | Ключевые возможности |
| --- | --- | --- | --- |
| **Blender 4.2–5.x** | TCP `127.0.0.1:17346` | `Scripts/blender_live_addon.py` (v1.5.0) | `bpy.app.timers` + `undo_push`; инспекция аддонов/Shape Keys/материалов/Slotted Actions; экспорт под ModKit, UE5 и Unity (`0.01`). |
| **Autodesk 3ds Max 2024+** | TCP `127.0.0.1:17347` | `Scripts/max_live_listener.py` | `PySide` + `pymxs.undo`; инспекция `Skin`, `Morpher`, плагинов, рендера и материалов; `set_morpher_channels`. |
| **Unreal Engine 5** | TCP `127.0.0.1:17348` | `Scripts/ue5_live_bridge.py` | Slate post-tick + `ScopedEditorTransaction`; импорт FBX/текстур, автонастройка `MaterialInstanceConstant` по `materials_spec.json` (`apply_materials_spec`), покадровая анимация пропсов через `LevelSequence` (`MovieScene3DTransformSection`, fallback на последний кадр). |
| **Unity Editor** | TCP `127.0.0.1:17349` | `Scripts/UnityLiveBridge.cs` | `InitializeOnLoad` + `EditorApplication.update` + `Undo`; `Humanoid ModelImporter (0.01)`, авто-создание URP/HDRP `.mat` по `materials_spec.json`, BlendShapes. |
| **DAZ Studio 4.x** | Watch / Queue (`%LOCALAPPDATA%`) | `Scripts/daz_live_exec.dsa` | `beginUndo()/acceptUndo()`; мгновенный поиск морфов сцены (`search_morphs`), поиск по 2 личным библиотекам DAZ, плагины `App.getPluginMgr()`, позы и ключи. |
| **inZOI ModKit** | Workspace QA | `LiveBridgeService.InspectModKitWorkspaceAsync` | Аудит FBX, `UnmappedBones`, слотов материалов `MI_*` и карт UE5 (`_D`, `_N`, `_ORM`, `_M`). |

### 6. Удобство работы рядом с 3D-редактором, Диагностика, Автотесты (`xUnit`) и Веб-инспектор
- **Работа без перекрытия 3D-редактора (`Не перекрывать 3D` + `Мини-чат` + `Окошко команд`):** переключатель в верхней панели (включён по умолчанию) уводит Hub на задний план (`HWND_BOTTOM`) после живых команд и запускает команды DAZ отвязанно, чтобы Hub не всплывал поверх DAZ/Blender; **`Мини-чат`** оставляет компактный чат, а кнопка **`Окошко команд`** открывает отдельное перетаскиваемое плавающее окно поверх любой 3D-программы (только ввод команд, `Ctrl+Enter`, `Стоп` и `Скриншот F9`). В Копилоте увеличено поле ввода команд, а панель ошибок уменьшена и оснащена `GridSplitter`.
- **2 личные библиотеки DAZ и мгновенный поиск морфов:** в Настройках задаются 2 приоритетных каталога контента DAZ (без долгого сканирования всех стандартных папок и внутренних `.dsf`), а инструмент **`search_morphs`** за секунды находит нужный модификатор прямо в памяти сцены.
- **Скриншот активного окна (`F9` / глобально `Ctrl+Shift+F9`)** отправляется в VLM-модель для анализа сетки, рига или ошибок.
- **Темы оформления:** `Система` / `Светлая` / `Темная` с поддержкой тёмной рамки окна Windows (DWM API).
- **Диагностика (`Doctor`)** проверяет пути, все 16 файлов в `Scripts/` + 12 шаблонов `.ptex` в `Scripts/material_maker_presets/`, опциональный `material_maker.exe` (статус `[INFO]`), `bone_mapping.json` v3.1.0 (9 исходных + 3 целевых профиля), базу `Docs/` (21 документ / 17 скиллов + `hybrid_creature_profiles.json` и скриншот), подключение ИИ и все 6 живых мостов (единый JSON-контракт ответов `ok`/`output`/`error`/`warnings`/`appliedCount`).
- **Двухфазная генерация 3D по фото/скриншоту (`Image→3D`, `T-124`–`T-133`) и Material Maker (`T-135`):** прямо в Копилоте над полем ввода есть компактная панель (`Фото...` / перетаскивание файла, `Из F9`, режим, качество, пресет ComfyUI `comfyui_*.json`, 3D-модель `--model`/`__MODEL__`, `Seed`, `В 3ds Max`, кнопка **`План`**). Сначала создаётся понятный план `i23d_spec.json` (`awaiting_confirmation`) **без запуска нейросети**, и только после нажатия **«Подтвердить и запустить»** локальный воркер (ComfyUI `:8188` / GradioPinokio `:7861`, облако выключено по умолчанию) генерирует серию вариантов за один прогон с однократной выгрузкой LLM из VRAM. Результат — статический пропс с автоочисткой в Blender (`reconstruct_and_clean_mesh`), прямым импортом в 3ds Max (`import_reconstructed_asset`) или импортом пропса в DAZ Studio (`import_static_prop`). Дополнительно инструмент Копилота `generate_or_edit_pbr_material` позволяет опционально генерировать процедурные PBR-карты через **Material Maker** (12 `.ptex`-пресетов со стыковкой в `TexturePipelineService`).
- **Автотесты и CI (`.github/workflows/ci.yml`):** проект **`Universal3DHub.Tests`** (xUnit) проверяет маппинг костей `G1–G9` × `InzoiBase`/`Ue5Mannequin`/`UnityHumanoid`, парсер JSON и `<think>`-блоков, загрузку всех 21 документа `Docs/` (17 скиллов), PBR-конвейер и SD/Flux, рецепты, одежду, материалы, гибридов, QA-валидацию, весь конвейер **`Image→3D`** с пресетами ComfyUI (`ImageTo3dPipelineTests`), 12 `.ptex` и UE5 `LevelSequence` (`MaterialMakerAndLevelSequenceTests`), а также `QuoteArgument`, `AsyncRelayCommand` и культура-независимый `floorZ` (`CrossStationExtendedTests`).
- **Веб-инспектор (`WebVisualizer`):** интерактивная 2D-проекция скелетов и таблица маппинга с переключателем исходного профиля (`G1–G9`) и **целевого движка (`InzoiBase` / `Ue5Mannequin` / `UnityHumanoid`)**, а также экспортом чистого репозитория для GitHub в `.zip`.

---

## Структура репозитория

```text
Universal3DHub/
├── README.md                        # Описание проекта для GitHub и Nexus Mods
├── USER_GUIDE.md                    # Подробное пошаговое руководство по всем действиям
├── bone_mapping.json                # Мульти-движковый контракт v3.1.0 (G1–G9 <-> InzoiBase / UE5 / Unity)
├── bone_mapping_spec.md             # Математическая спецификация осей (Y-Up <-> Z-Up) и A-позы
├── Docs/                            # База знаний (21 документ + 17 скиллов + JSON-профили + скриншот)
│   ├── modkit_rules.md
│   ├── api_examples_ref.txt
│   ├── bone_mapping_spec.md
│   ├── daz_agent_api_ref.txt
│   ├── hybrid_creature_profiles.json
│   ├── screenshot.jpg
│   └── skills/
│       ├── daz_cross_gen_clothing.md
│       ├── daz_morphs_and_faces.md
│       ├── daz_animation_and_mocap.md
│       ├── blender_modkit_rigging.md
│       ├── max_cloth_and_skin.md
│       ├── modkit_qa_and_textures.md
│       ├── ue5_rigging_and_materials.md
│       ├── unity_humanoid_and_urp.md
│       ├── creative_animation_timeline.md
│       ├── creative_morphs_shapekeys.md
│       ├── creative_materials_nodes.md
│       ├── creative_lighting_hdri.md
│       ├── creative_audio_lipsync.md
│       ├── creative_posing_mirror.md
│       ├── creative_proportions_fantasy.md
│       ├── creative_modeling_blender.md
│       └── creative_i23d_generation.md
├── Scripts/                         # 16 скриптов-воркеров, мостов и workflow + 12 пресетов .ptex
│   ├── blender_worker.py            # Фоновый воркер Blender (--background)
│   ├── blender_live_addon.py        # Живой мост Blender 4.2–5.2 (:17346)
│   ├── blender_ops_modeling.py      # Моделирование, очистка и reconstruct_and_clean_mesh
│   ├── blender_ops_hybrid.py        # Операции сборки гибридных существ
│   ├── i23d_worker.py               # Пакетный CLI-воркер Image-to-3D (ComfyUI / Gradio, --workflow / --model)
│   ├── comfyui_image_to_3d_workflow.json # Базовый пресет workflow для ComfyUI (:8188, __MODEL__)
│   ├── comfyui_hy3d_quality.json    # Пресет качества Hunyuan3D для ComfyUI (__MODEL__)
│   ├── comfyui_hy3d_fast.json       # Быстрый пресет Hunyuan3D для ComfyUI (__MODEL__)
│   ├── material_maker_worker.py     # Опциональный CLI-воркер Material Maker (.ptex -> PBR-карты)
│   ├── material_maker_presets/      # 12 базовых процедурных шаблонов (.ptex)
│   ├── max_worker.py                # Фоновый воркер 3ds Max (3dsmaxbatch.exe)
│   ├── max_manual_open.py           # Интерактивная сцена 3ds Max + X-Ray манекен
│   ├── max_live_listener.py         # Живой мост 3ds Max (:17347, import_reconstructed_asset)
│   ├── ue5_live_bridge.py           # Живой мост Unreal Engine 5 (:17348, LevelSequence для пропсов)
│   ├── UnityLiveBridge.cs           # Живой мост Unity Editor (:17349, без exec)
│   ├── daz_bridge.dsa               # Экспорт/импорт DAZ Studio
│   └── daz_live_exec.dsa            # Живой исполнитель DAZ (ES5, import_static_prop)
├── .github/workflows/ci.yml         # CI (Windows .NET build/test + Python/Web проверки)
├── .github/workflows/verify.yml     # CI-запуск tools/verify.ps1 (сборка, тесты, скрипты)
├── Universal3DHub/                  # Решение Visual Studio (.NET 9.0 WPF Win64)
│   ├── Universal3DHub/
│   │   ├── Models/                  # AppSettings, ImageTo3dModels, PipelineManifest (+CreativeContext), BoneMappingModels, CopilotModels
│   │   ├── Services/                # PipelineRouter, TexturePipelineService, ImageTo3dService, MaterialMakerService, LiveBridgeService, ContextLoaderService, LocalAiService
│   │   ├── Services/Nodes/          # DazAdapter, BlenderAdapter, MaxAdapter, ModKitAdapter, UnrealAdapter, UnityAdapter, LocalAiAdapter
│   │   ├── ViewModels/              # MainViewModel, AiCopilotViewModel, SettingsViewModel
│   │   └── Views/                   # MainWindow.xaml, AiCopilotView.xaml, SettingsWindow.xaml
│   └── Universal3DHub.Tests/        # Юнит-тесты xUnit (маппинг G1–G9, Image→3D, Material Maker, LevelSequence, аудит)
├── src/                             # Веб-инспектор маппинга (React + TypeScript + Vite)
├── public/                          # Статические ассеты веб-инспектора
├── index.html, package.json, package-lock.json, vite.config.ts, tsconfig.json  # Конфигурация веб-инспектора в корне
├── handoff/                         # Состояние проекта и задачи агентов (STATE.json, tasks/)
├── tools/                           # Локальные/CI-проверки (verify.ps1, verify.cmd, make_bundle.py, apply_answer.py)
└── logs/                            # Локальные логи сборки (logs/build.txt не коммитится)
```

---

## Системные требования и сборка (Windows x64)

- **ОС:** Windows 10 / Windows 11 (64-bit)
- **Сборка и запуск:** [.NET 9.0 Desktop Runtime / SDK (x64)](https://dotnet.microsoft.com/download/dotnet/9.0) и Visual Studio 2022/2026 (`.NET Desktop Development`)
- **3D-пакеты и движки (нужны только те, с которыми вы работаете):**
  - **Blender 4.2 – 5.2** (основной конвейер риггинга/весов/коллизий)
  - **DAZ Studio 4.x** (опционально: источник/приёмник Genesis 1–9)
  - **Autodesk 3ds Max 2024+** (опционально: симуляция ткани / доводка)
  - **inZOI ModKit** / **Unreal Engine 5** (с включённым *Python Editor Script Plugin* для Живого моста) / **Unity 2022+ / Unity 6** (URP или HDRP)
- **Локальный или облачный ИИ (опционально):** встроенные пресеты в 1 клик для **Agent Orchestrator** (`http://127.0.0.1:5055/v1` + `AO_LOCAL_API_KEY` при включённой авторизации), **LM Studio** (`:1234`), **Ollama** (`:11434`), **Strata** (`:8080`) и **OpenAI API**.

```bat
cd Universal3DHub
dotnet build Universal3DHub.sln -c Release -r win-x64
dotnet test Universal3DHub.sln -c Release
```

При сборке рядом с `Universal3DHub.exe` автоматически копируются `bone_mapping.json`, `Scripts\` (16 файлов + `material_maker_presets\` с 12 `.ptex`) и `Docs\` (21 документ / 17 скиллов + `hybrid_creature_profiles.json` и скриншот). Для комплексной проверки (сборка/тесты .NET, `compileall`, опциональный `pyflakes`, валидация JSON/`.ptex`, ES5/Unity no-`exec`, `npm run lint && npm run build`) доступны `tools\verify.cmd` (`cmd.exe`) и `tools\verify.ps1` (PowerShell), а также `.github/workflows/ci.yml`.

> **Подробная пошаговая инструкция** по настройке каждого редактора, 1-клик установке мостов, работе с «Превью и текстурами», «Пакетной очередью», `materials_spec.json`, тестами `Universal3DHub.Tests`, инструментами Копилота и двухфазным созданием 3D-объектов по фото/скриншоту (**Image→3D**) приведена в **[`USER_GUIDE.md`](USER_GUIDE.md)**.

---

## Лицензии стороннего ПО и ответственность

- Код **Universal 3D Hub** распространяется под лицензией MIT, однако лицензия репозитория **не распространяется** на стороннее ПО, драйверы, модели, плагины и контент.
- **Ассеты DAZ Studio** (`.duf`, морфы, симуляции dForce, купленная одежда и персонажи) в репозиторий не включаются и подчиняются лицензиям DAZ 3D / авторов контента.
- **Студенческие / некоммерческие лицензии** (например, образовательные лицензии Autodesk 3ds Max) **не допускаются** для создания коммерческих ассетов.
- **Сгенерированные 3D-объекты по фото/скриншотам** являются статическими пропсами (без рига, морфов и весов Genesis); брендированные или защищённые авторским правом объекты, восстановленные по чужим фотографиям, **не предназначены для распространения**.
- Перед использованием локальных или облачных image-to-3D бэкендов (ComfyUI, Gradio/Pinokio и др.) проверяйте лицензию выбранной модели. **Пользователь самостоятельно несёт полную ответственность** за соблюдение EULA стороннего ПО и авторских прав на исходные изображения.
```

### `AGENTS.md` (97 строк)

```markdown
# AGENTS.md — как в этом репозитории работают ИИ-агенты

Проект **Universal 3D Hub** дописывают два ИИ по очереди через GitHub. Если вы — агент,
пришедший в этот репозиторий, сначала прочитайте это.

## Что это за проект

Десктопный оркестратор (C# `.NET 9 WPF`, Win64) и набор мостов для DAZ Studio, Blender, 3ds Max,
inZOI ModKit, UE5, Unity. Внутри — единый 3D-копилот: цикл «модель → `agent_tool` → результат → шаг».

| Путь | Что там |
|---|---|
| `Universal3DHub/Universal3DHub/` | приложение: `Services/` (`ImageTo3dService.cs`, `MaterialMakerService.cs`), `ViewModels/`, `Views/`, `Models/` |
| `Universal3DHub/Universal3DHub.Tests/` | xUnit-тесты (единственный автоматический контроль качества) |
| `Scripts/` | мосты и воркеры: `daz_live_exec.dsa`, `blender_live_addon.py`, `blender_worker.py`, `i23d_worker.py`, `comfyui_*.json` (3 пресета), `material_maker_worker.py`, `material_maker_presets/*.ptex` (12), `max_*`, `ue5_*`, `UnityLiveBridge.cs` |
| `Docs/skills/` | 17 скиллов по морфам, одежде, моделированию, анимации, материалам и image-to-3D (сверено по `ContextLoaderAndCopilotTests`) |
| `bone_mapping.json` | карта костей G1–G9 ↔ inZOI/UE5/Unity (1 МБ, 9 профилей) |
| `handoff/` | почтовый ящик между агентами, читать `handoff/PROTOCOL.md` |
| `tools/` | `make_bundle.py`, `apply_answer.py`, `verify.ps1`, `verify.cmd` |

## Матрица возможностей 6 станций (`StationCapabilities`)

| Станция | Транспорт | Оси / Единицы / Нормали | `exec` | `export_fbx` / `export_station_fbx` | `capture_qa_views` | `scene_qa` (`validate_*`) | Blender `--background` fallback |
|---|---|---|---|---|---|---|---|
| **DAZ Studio** | FileQueue (`daz_live_exec.dsa`) | `+Y` up, `+Z` fwd, `1 cm`, OpenGL | ДА (строго ES5) | ДА (`DzFbxExporter`) | ДА (4 PNG) | ДА | ДА |
| **Blender** | Headless + TCP `:17346` | `+Z` up, `-Y` fwd, `100 cm`, OpenGL | ДА (`bpy`) | ДА (пресеты 6 станций) | ДА (Workbench) | ДА (`BVHTree`) | Основной |
| **3ds Max** | TCP `:17347` (`max_live_listener.py`) | `+Z` up, `-Y` fwd, `1 cm`, DirectX | ДА (`pymxs`) | ДА | ДА (4 PNG) | Fallback Blender | ДА |
| **inZOI ModKit** | Staging + Disk Audit | `+Z` up, `+X` fwd, `1 cm`, DirectX | **НЕТ** | Fallback Blender (`export_modkit_fbx`) | Fallback Blender | `prepare_modkit_package` + Blender | ДА |
| **Unreal Engine 5** | TCP `:17348` (`ue5_live_bridge.py`) | `+Z` up, `+X` fwd, `1 cm`, DirectX | ДА (`unreal`) | ДА (`ExporterFBX`) | ДА (Slate 4 PNG) | Fallback Blender | ДА |
| **Unity Editor** | TCP `:17349` (`UnityLiveBridge.cs`) | `+Y` up, `+Z` fwd, `100 cm`, OpenGL | **НЕТ** (запрещён) | ДА (FBX Exporter / fallback) | ДА (`Camera` -> PNG) | ДА (`validate_unity_asset`) | ДА |

Сквозные `agent_tool` Копилота: `inspect_scene`, `export_station_fbx`, `capture_qa_views` (`render_qa_check`), `validate_scene_qa`, `validate_unity_asset` (только Unity), `prepare_modkit_package` (`modkit_qa_report.json`), `solve_bio_transition`, `generate_object_from_image` (двухфазный Image→3D), `generate_or_edit_pbr_material` (Material Maker, опционально). Подробный профиль активной станции подмешивается в промпт автоматически через `StationCapabilities.ForContext`. Все мосты возвращают единый JSON-контракт (`ok`, `output`, `error`, `warnings`, `appliedCount`).

## Правила

1. **Один источник правды — `main`.** Никаких «у меня локально новее».
2. **Перед работой** посмотрите `handoff/STATE.json`: если `turn` не ваш — не пишите код.
3. **Пакет контекста** собирается скриптом: `python tools/make_bundle.py <ID>`.
4. **Проверка обязательна:** `pwsh tools/verify.ps1` (или `tools\verify.cmd` в `cmd.exe`). Красное — не коммитим.
5. **Один патч — одна задача.** Попутные «улучшения» запрещены.
6. **Не трогать** `bone_mapping.json` без отдельной задачи и теста на обратимость.
7. **Ассеты DAZ** (`.duf`, морфы, dForce, купленная одежда) в репозиторий не попадают: лицензия MIT их не покрывает.
8. **Ограничения движков:** в `Scripts/*.dsa` — строго ES5 (без `let`, `const`, `=>`, шаблонных строк); в `Scripts/UnityLiveBridge.cs` команда `exec` запрещена; во всех 3D-редакторах обязателен явный `undo`.

## Команды

```powershell
dotnet build "Universal3DHub/Universal3DHub.sln" -c Release -r win-x64
dotnet test  "Universal3DHub/Universal3DHub.sln" -c Release
powershell -ExecutionPolicy Bypass -File tools\verify.ps1   # всё сразу (PowerShell)
tools\verify.cmd                                            # всё сразу (cmd.exe, лог logs\build.txt)
python tools/make_bundle.py T-108           # пакет контекста для второй стороны
python tools/apply_answer.py T-108          # применить ответ второй стороны
```

## Текущее состояние

- `handoff/ROADMAP.md` — очередь задач и оценки.
- `handoff/KNOWN-ISSUES.md` — что сейчас не проходит проверку.
- `handoff/tasks/<ID>/` — конкретная задача: `brief.md`, `files.txt`, `bundle.md`, `answer.md`.

## Чего здесь нет и правила генерации

ИИ **не** управляет DAZ Studio и Blender в этом репозитории: приложение делает это на
машине пользователя. Не обещайте в коде больше, чем умеют `bpy`, `pymxs` и DAZ Script.

Правила геометрии и генерации (для всех агентов):

1. **Сырые вершины запрещены.** Модель не выдаёт списки координат: геометрия создаётся
   либо детерминированными операциями (`blender_ops_*`, рецепты `PipelineRecipeService`),
   либо процедурным `bpy`-скриптом со всеми размерами как константами вверху файла,
   либо через локальный image-to-3D бэкенд (Фаза 3–4, `T-124`–`T-133`: пресеты `comfyui_*.json`
   и `--model`/`__MODEL__`; локальные бэкенды — основной путь, облачные включаются только пользователем).
2. **Выбор инструмента:** параметрическая форма (мебель, посуда, техника) — процедурный
   `bpy` или операции; форма с фото/скрина — image-to-3D генерация (батч 3–4 `seed`,
   выбор лучшего по QA-рендеру). Для органики генератор даёт черновую базу, детальная
   проработка — скульптурные операции Blender и существующие скиллы морфов/одежды.
3. **Спека перед генерацией:** перед запуском image-to-3D собирается `i23d_spec.json`,
   пользователю показывается план простым языком (что генерируется, чем, в каком порядке)
   и ожидается подтверждение (`status = awaiting_confirmation`). Кости/риг спека не обещает
   от воркера — их источник указывается честно (скиллы риггинга, `fit_clothing_layers` или «не требуется»).
4. **Направление потока:** Blender / 3ds Max / DAZ — источники и цех доводки;
   Unity / UE5 / ModKit — только конечные точки после обработки. Не редактируйте
   контент «на месте» в движках: правка — в Blender/Max, затем реэкспорт.
5. **Результат генератора — статический пропс** (GLB/FBX): без рига, морфов и
   Genesis-веса; кости, одежда и ткань навешиваются отдельным шагом в Blender/Max/DAZ при выборе
   в спеке. В DAZ это пропс, не фигура. Provenance обязателен: модель, `seed`,
   путь к референсу, качество (`draft`/`final`/`best`).
6. **VRAM-дисциплина:** генерация всегда пакетом (все `seed` за один запуск воркера),
   без пинг-понга «генерация → вопрос к LLM → генерация». Перед запуском воркера
   LLM-станция выгружается через диспетчер VRAM.
7. **Лицензии и ответственность:** проверяйте лицензию выбранного бэкенда в реестре;
   студенческие лицензии 3ds Max не годятся для коммерческих ассетов; сгенерированные
   по чужим фото брендированные объекты — не для распространения; пользователь самостоятельно
   несёт полную ответственность за соблюдение EULA стороннего ПО.
8. **Ассеты DAZ** (`.duf`, морфы, dForce, купленная одежда) в репозиторий не попадают:
   лицензия MIT их не покрывает (правило №7 из общего списка сохраняется).
```
