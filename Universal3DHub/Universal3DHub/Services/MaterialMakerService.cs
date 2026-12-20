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
