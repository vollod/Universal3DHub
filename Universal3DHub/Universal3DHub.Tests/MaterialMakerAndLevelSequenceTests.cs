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
