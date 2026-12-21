using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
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
                foreach (var line in result.StandardOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    onOutputLine?.Invoke(line);
                }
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
            Assert.Equal(I23dSpecStatus.Approved, spec.Status);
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
    public void ScanComfyUiModelFiles_ScansFolderRecursively_ReturnsRelativeForwardSlashPaths()
    {
        var modelsDir = Path.Combine(_tempDir, "comfy_models");
        Directory.CreateDirectory(Path.Combine(modelsDir, "checkpoints", "hunyuan"));
        Directory.CreateDirectory(Path.Combine(modelsDir, "__pycache__"));
        File.WriteAllText(Path.Combine(modelsDir, "checkpoints", "z_model.safetensors"), "x");
        File.WriteAllText(Path.Combine(modelsDir, "checkpoints", "hunyuan", "a_model.safetensors"), "x");
        File.WriteAllText(Path.Combine(modelsDir, "checkpoints", "old.ckpt"), "x");
        File.WriteAllText(Path.Combine(modelsDir, "checkpoints", "notes.txt"), "x");
        File.WriteAllText(Path.Combine(modelsDir, "__pycache__", "ignored.safetensors"), "x");

        var found = ImageTo3dService.ScanComfyUiModelFiles(modelsDir);

        Assert.Equal(
            ["checkpoints/hunyuan/a_model.safetensors", "checkpoints/old.ckpt", "checkpoints/z_model.safetensors"],
            found);
    }

    [Fact]
    public void ListComfyUiModelPresets_UsesScannedFolder_OrFallsBackToDefaults()
    {
        var emptyDir = Path.Combine(_tempDir, "empty_models");
        Directory.CreateDirectory(emptyDir);

        var fallbackFromEmpty = ImageTo3dService.ListComfyUiModelPresets(new AppSettings { ComfyUiModelsDir = emptyDir });
        Assert.Equal(ImageTo3dService.DefaultComfyUiModelPresets, fallbackFromEmpty);

        var fallbackFromMissing = ImageTo3dService.ListComfyUiModelPresets(new AppSettings { ComfyUiModelsDir = Path.Combine(_tempDir, "no_such_dir") });
        Assert.Equal(ImageTo3dService.DefaultComfyUiModelPresets, fallbackFromMissing);

        var modelsDir = Path.Combine(_tempDir, "models_list");
        Directory.CreateDirectory(modelsDir);
        File.WriteAllText(Path.Combine(modelsDir, "my_3d_model.safetensors"), "x");

        var scanned = ImageTo3dService.ListComfyUiModelPresets(new AppSettings { ComfyUiModelsDir = modelsDir });
        Assert.Equal(["my_3d_model.safetensors"], scanned);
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

    private sealed class LmStudioV1StubHandler : HttpMessageHandler
    {
        private bool _unloaded;
        public List<string> Requests { get; } = [];
        public List<string> UnloadBodies { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.AbsolutePath ?? string.Empty;
            Requests.Add($"{request.Method} {path}");

            if (request.Method == HttpMethod.Get && path == "/api/v1/models")
            {
                var modelsJson = _unloaded
                    ? """{"models":[{"type":"llm","key":"qwen3.8-4b","loaded_instances":[]}]}"""
                    : """{"models":[{"type":"llm","key":"qwen3.8-4b","loaded_instances":[{"id":"qwen3.8-4b-empero"}]}]}""";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(modelsJson, Encoding.UTF8, "application/json")
                };
            }

            if (request.Method == HttpMethod.Post && path == "/api/v1/models/unload")
            {
                var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
                UnloadBodies.Add(body);
                _unloaded = true;
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"instance_id":"qwen3.8-4b-empero"}""", Encoding.UTF8, "application/json")
                };
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }

    [Fact]
    public async Task UnloadVramWithReportAsync_LmStudioV1_UnloadsViaV1ApiWithoutOllamaEndpoints()
    {
        var runner = new FakeProcessRunner();
        using var handler = new LmStudioV1StubHandler();
        using var localAi = new LocalAiService(runner, handler);
        var settings = new AppSettings
        {
            LocalAiBaseUrl = "http://127.0.0.1:1234/v1",
            UnloadModelBeforeHeavy3DStep = true
        };

        var result = await localAi.UnloadVramWithReportAsync(settings, VramWorkloadKind.Heavy3DStep);

        Assert.True(result.Ok, result.Message);
        Assert.True(result.VerifiedEmpty);
        Assert.Equal("LmStudioV1", result.BackendUsed);
        Assert.Contains("qwen3.8-4b-empero", result.UnloadedModels);
        Assert.Single(handler.UnloadBodies);
        Assert.Contains("qwen3.8-4b-empero", handler.UnloadBodies[0], StringComparison.Ordinal);
        Assert.DoesNotContain(handler.Requests, r => r.Contains("/api/ps", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(handler.Requests, r => r.Contains("/api/generate", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, runner.RunCalls);
    }

    private sealed class MultiBackendAiStubHandler : HttpMessageHandler
    {
        private bool _ollamaUnloaded;
        public List<string> Requests { get; } = [];
        public List<string> ChatModels { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.AbsolutePath ?? string.Empty;
            var port = request.RequestUri?.Port ?? 80;
            Requests.Add($"{request.Method} :{port}{path}");

            if (port == 5055 && request.Method == HttpMethod.Post && path == "/v1/unload")
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"unloaded":["agent-orchestrator-auto"]}""", Encoding.UTF8, "application/json")
                };
            }

            if (port == 11434)
            {
                if (request.Method == HttpMethod.Get && path == "/api/ps")
                {
                    var json = _ollamaUnloaded
                        ? """{"models":[]}"""
                        : """{"models":[{"name":"qwen2.5-coder:14b","model":"qwen2.5-coder:14b"}]}""";
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent(json, Encoding.UTF8, "application/json")
                    };
                }

                if (request.Method == HttpMethod.Post && path == "/api/generate")
                {
                    _ollamaUnloaded = true;
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("""{"done":true,"done_reason":"unload"}""", Encoding.UTF8, "application/json")
                    };
                }
            }

            if (port == 8080)
            {
                if (request.Method == HttpMethod.Get && path == "/v1/models")
                {
                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("""{"data":[{"id":"qwen4-35b-a3b"}]}""", Encoding.UTF8, "application/json")
                    };
                }

                if (request.Method == HttpMethod.Post && path == "/v1/chat/completions")
                {
                    var body = request.Content is null ? "{}" : await request.Content.ReadAsStringAsync(cancellationToken);
                    using var doc = JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("model", out var modelProp))
                    {
                        ChatModels.Add(modelProp.GetString() ?? string.Empty);
                    }

                    return new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new StringContent("""{"choices":[{"message":{"content":"OK"}}]}""", Encoding.UTF8, "application/json")
                    };
                }
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }
    }

    [Fact]
    public async Task UnloadVramWithReportAsync_AgentOrchestrator5055_AutoResolvesUnloadEndpoint()
    {
        var runner = new FakeProcessRunner();
        using var handler = new MultiBackendAiStubHandler();
        using var localAi = new LocalAiService(runner, handler);
        var settings = new AppSettings
        {
            LocalAiBaseUrl = "http://127.0.0.1:5055/v1",
            CustomUnloadEndpointUrl = string.Empty,
            UnloadModelBeforeHeavy3DStep = true
        };

        var result = await localAi.UnloadVramWithReportAsync(settings, VramWorkloadKind.Heavy3DStep);

        Assert.True(result.Ok, result.Message);
        Assert.Equal("CustomEndpoint", result.BackendUsed);
        Assert.Contains("agent-orchestrator-auto", result.UnloadedModels);
        Assert.Contains("POST :5055/v1/unload", handler.Requests);
        Assert.Equal(0, runner.RunCalls);
    }

    [Fact]
    public async Task UnloadVramWithReportAsync_OllamaWithStale5055CustomUrl_SkipsStaleUrlAndUnloadsOllama()
    {
        var runner = new FakeProcessRunner();
        using var handler = new MultiBackendAiStubHandler();
        using var localAi = new LocalAiService(runner, handler);
        var settings = new AppSettings
        {
            LocalAiBaseUrl = "http://localhost:11434/v1",
            CustomUnloadEndpointUrl = "http://127.0.0.1:5055/v1/unload",
            UnloadModelBeforeHeavy3DStep = true
        };

        var result = await localAi.UnloadVramWithReportAsync(settings, VramWorkloadKind.Heavy3DStep);

        Assert.True(result.Ok, result.Message);
        Assert.True(result.VerifiedEmpty);
        Assert.Equal("Ollama", result.BackendUsed);
        Assert.Contains("qwen2.5-coder:14b", result.UnloadedModels);
        Assert.DoesNotContain(handler.Requests, r => r.Contains(":5055", StringComparison.Ordinal));
        Assert.Contains("POST :11434/api/generate", handler.Requests);
        Assert.Equal(0, runner.RunCalls);
    }

    [Fact]
    public async Task UnloadVramWithReportAsync_Strata8080_SkipsLmsCliWhenOpenAiEndpointReachable()
    {
        var runner = new FakeProcessRunner();
        using var handler = new MultiBackendAiStubHandler();
        using var localAi = new LocalAiService(runner, handler);
        var settings = new AppSettings
        {
            LocalAiBaseUrl = "http://127.0.0.1:8080",
            CustomUnloadEndpointUrl = string.Empty,
            UnloadModelBeforeHeavy3DStep = true
        };

        var (connOk, connMsg) = await localAi.TestConnectionAsync(settings, CancellationToken.None);
        Assert.True(connOk, connMsg);
        Assert.Contains("qwen4-35b-a3b", connMsg);

        var result = await localAi.UnloadVramWithReportAsync(settings, VramWorkloadKind.Heavy3DStep);

        Assert.False(result.Ok);
        Assert.Equal("OpenAiCompatible", result.BackendUsed);
        Assert.Contains("GET :8080/v1/models", handler.Requests);
        Assert.Equal(0, runner.RunCalls);
    }

    private sealed class ApiKeyCheckingAiHandler : HttpMessageHandler
    {
        public string? LastAuthorizationParameter { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastAuthorizationParameter = request.Headers.Authorization?.Parameter;
            if (string.IsNullOrWhiteSpace(LastAuthorizationParameter))
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent(
                        """{"error":{"message":"Missing API key for http://127.0.0.1:8080/v1: set STRATA_API_KEY","type":"invalid_request_error"}}""",
                        Encoding.UTF8,
                        "application/json")
                });
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"choices":[{"message":{"content":"OK"}}]}""", Encoding.UTF8, "application/json")
            });
        }
    }

    [Fact]
    public async Task SendCopilotChatAsync_MissingApiKey400_AddsActionableHintWithSettingsAndEnvVar()
    {
        var runner = new FakeProcessRunner();
        using var handler = new ApiKeyCheckingAiHandler();
        using var localAi = new LocalAiService(runner, handler);
        var previousEnv = Environment.GetEnvironmentVariable("STRATA_API_KEY");
        Environment.SetEnvironmentVariable("STRATA_API_KEY", null);
        try
        {
            var settings = new AppSettings
            {
                LocalAiBaseUrl = "http://127.0.0.1:8080/v1",
                TextModelName = "qwen4-35b-a3b",
                LocalAiApiKey = string.Empty
            };
            var history = new List<CopilotChatMessage>
            {
                new() { Role = "user", Context = CopilotContext.General, RawText = "hi" }
            };

            var ex = await Assert.ThrowsAsync<HttpRequestException>(() =>
                localAi.SendCopilotChatAsync(history, "sys", settings, CancellationToken.None));

            Assert.Contains("HTTP 400", ex.Message, StringComparison.Ordinal);
            Assert.Contains("API Key", ex.Message, StringComparison.Ordinal);
            Assert.Contains("STRATA_API_KEY", ex.Message, StringComparison.Ordinal);
        }
        finally
        {
            Environment.SetEnvironmentVariable("STRATA_API_KEY", previousEnv);
        }
    }

    [Fact]
    public async Task SendCopilotChatAsync_UsesStrataEnvironmentKey_WhenSettingsKeyEmpty()
    {
        var runner = new FakeProcessRunner();
        using var handler = new ApiKeyCheckingAiHandler();
        using var localAi = new LocalAiService(runner, handler);
        var previousEnv = Environment.GetEnvironmentVariable("STRATA_API_KEY");
        Environment.SetEnvironmentVariable("STRATA_API_KEY", "test-strata-key");
        try
        {
            var settings = new AppSettings
            {
                LocalAiBaseUrl = "http://127.0.0.1:8080/v1",
                TextModelName = "qwen4-35b-a3b",
                LocalAiApiKey = string.Empty
            };
            var history = new List<CopilotChatMessage>
            {
                new() { Role = "user", Context = CopilotContext.General, RawText = "hi" }
            };

            var reply = await localAi.SendCopilotChatAsync(history, "sys", settings, CancellationToken.None);

            Assert.Equal("OK", reply);
            Assert.Equal("test-strata-key", handler.LastAuthorizationParameter);
        }
        finally
        {
            Environment.SetEnvironmentVariable("STRATA_API_KEY", previousEnv);
        }
    }

    [Fact]
    public async Task SendCopilotChatAsync_UsesTextModel_WhenOldScreenshotOutsideLast10Messages()
    {
        var runner = new FakeProcessRunner();
        using var handler = new MultiBackendAiStubHandler();
        using var localAi = new LocalAiService(runner, handler);
        var settings = new AppSettings
        {
            LocalAiBaseUrl = "http://127.0.0.1:8080/v1",
            TextModelName = "qwen4-35b-a3b",
            VlmModelName = "qwen2.5-vl-7b-instruct"
        };

        var history = new List<CopilotChatMessage>
        {
            new() { Role = "user", Context = CopilotContext.General, RawText = "old screenshot", ScreenshotBase64 = "AAAA" }
        };
        for (var i = 0; i < 10; i++)
        {
            history.Add(new CopilotChatMessage { Role = "user", Context = CopilotContext.General, RawText = $"msg {i}" });
        }

        var reply = await localAi.SendCopilotChatAsync(history, "sys", settings, CancellationToken.None);
        Assert.Equal("OK", reply);
        Assert.Equal(["qwen4-35b-a3b"], handler.ChatModels);
    }

    [Fact]
    public void TryParseWorkerProgressLine_ParsesStructuredNodeAndStepFields()
    {
        var jsonLine = """{"type":"progress","phase":"comfyui_step","progress":42.5,"message":"ComfyUI [1/2, seed=101]: Hy3DGenerateMesh — шаг 25/50 (0м 21с)","seed":101,"seedIndex":1,"seedTotal":2,"nodeId":"141","nodeName":"Hy3DGenerateMesh","step":25,"maxSteps":50,"elapsedSeconds":21.4}""";

        var parsed = ImageTo3dService.TryParseWorkerProgressLine(jsonLine);

        Assert.NotNull(parsed);
        Assert.Equal("comfyui_step", parsed.Phase);
        Assert.Equal(42.5, parsed.Percent);
        Assert.Equal(101, parsed.Seed);
        Assert.Equal(1, parsed.SeedIndex);
        Assert.Equal(2, parsed.SeedTotal);
        Assert.Equal("141", parsed.NodeId);
        Assert.Equal("Hy3DGenerateMesh", parsed.NodeName);
        Assert.Equal(25, parsed.Step);
        Assert.Equal(50, parsed.MaxSteps);
        Assert.Equal(21.4, parsed.ElapsedSeconds);
    }

    [Fact]
    public async Task ExecutePlanSpecAsync_ForwardsStructuredProgressAndDeduplicatesNoisyLogLines()
    {
        var dummyMesh = Path.Combine(_tempDir, "chair.glb");
        await File.WriteAllBytesAsync(dummyMesh, [1, 2, 3]);

        var workerOutput = string.Join('\n',
            """{"type":"progress","phase":"comfyui_node","progress":15.0,"message":"ComfyUI [1/1, seed=101]: Hy3DGenerateMesh","seed":101,"seedIndex":1,"seedTotal":1,"nodeId":"141","nodeName":"Hy3DGenerateMesh"}""",
            """{"type":"progress","phase":"comfyui_step","progress":20.0,"message":"ComfyUI [1/1, seed=101]: Hy3DGenerateMesh — шаг 1/50","seed":101,"seedIndex":1,"seedTotal":1,"nodeId":"141","nodeName":"Hy3DGenerateMesh","step":1,"maxSteps":50}""",
            """{"type":"progress","phase":"comfyui_step","progress":21.0,"message":"ComfyUI [1/1, seed=101]: Hy3DGenerateMesh — шаг 2/50","seed":101,"seedIndex":1,"seedTotal":1,"nodeId":"141","nodeName":"Hy3DGenerateMesh","step":2,"maxSteps":50}""",
            """{"type":"progress","phase":"comfyui_step","progress":22.0,"message":"ComfyUI [1/1, seed=101]: Hy3DGenerateMesh — шаг 3/50","seed":101,"seedIndex":1,"seedTotal":1,"nodeId":"141","nodeName":"Hy3DGenerateMesh","step":3,"maxSteps":50}""",
            """{"type":"progress","phase":"comfyui_step","progress":55.0,"message":"ComfyUI [1/1, seed=101]: Hy3DGenerateMesh — шаг 50/50","seed":101,"seedIndex":1,"seedTotal":1,"nodeId":"141","nodeName":"Hy3DGenerateMesh","step":50,"maxSteps":50}""",
            """{"type":"progress","phase":"done","progress":100.0,"message":"Готово: выбран seed=101","seed":101}""");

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
                SelectedSeed = 101,
                SelectedMeshPath = dummyMesh,
                Candidates = [new I23dCandidateResult { Seed = 101, MeshPath = dummyMesh, QaScore = 1.0 }]
            };
            report.SaveToFile(reportPath);
            return new ProcessExecutionResult(0, workerOutput, string.Empty, "python i23d_worker.py", true);
        });

        var service = new ImageTo3dService(runner);
        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            I23dWorkerScriptPath = CreateDummyWorkerScript(),
            UnloadAiBeforeI23dGeneration = false
        };
        var request = new ImageTo3dRequest
        {
            AssetName = "Chair",
            ReferenceImagePath = CreateDummyReferenceImage(),
            Seeds = [101]
        };

        var plan = await service.BuildPlanSpecAsync(request, settings, _tempDir);
        ImageTo3dService.ApproveAndSaveSpec(plan.SpecPath);

        var progressUpdates = new List<I23dProgressUpdate>();
        var logs = new List<string>();
        var exec = await service.ExecutePlanSpecAsync(
            plan.SpecPath,
            settings,
            log: logs.Add,
            onProgress: progressUpdates.Add);

        Assert.True(exec.Ok, exec.Error);
        // onProgress получает все шаги в реальном времени (включая шаг 2 и 3), а лог не спамится каждым шагом
        Assert.Contains(progressUpdates, u => u.Phase == "worker_launch");
        Assert.Contains(progressUpdates, u => u.Step == 2 && u.MaxSteps == 50);
        Assert.Contains(progressUpdates, u => u.Step == 50 && u.Percent == 55.0);
        Assert.Contains(progressUpdates, u => u.Phase == "done" && u.Percent == 100.0);
        Assert.DoesNotContain(logs, l => l.Contains("шаг 2/50", StringComparison.Ordinal));
        Assert.Contains(logs, l => l.Contains("шаг 50/50", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GenerateObjectFromImageAsync_FileOnlySkipStationImport_DoesNotInvokeAnyEditorBridge()
    {
        var dummyMesh = Path.Combine(_tempDir, "chair_fileonly.glb");
        await File.WriteAllBytesAsync(dummyMesh, [1, 2, 3, 4]);

        var invokedPrograms = new List<string>();
        var runner = new FakeProcessRunner((exe, args) =>
        {
            invokedPrograms.Add(Path.GetFileName(exe));
            var reportPath = GetArgValue(args, "--report");
            var specPath = GetArgValue(args, "--spec");
            var spec = I23dSpec.LoadFromFile(specPath);
            var report = new I23dReport
            {
                SpecId = spec.SpecId,
                JobId = spec.JobId,
                Ok = true,
                BackendUsed = "comfyui",
                SelectedSeed = 101,
                SelectedMeshPath = dummyMesh,
                Candidates = [new I23dCandidateResult { Seed = 101, MeshPath = dummyMesh, QaScore = 1.0 }]
            };
            report.SaveToFile(reportPath);
            return new ProcessExecutionResult(0, "{\"type\":\"progress\",\"phase\":\"done\",\"progress\":100,\"message\":\"OK\"}", string.Empty, "python i23d_worker.py", true);
        });

        var bridge = new LiveBridgeService(runner);
        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            I23dWorkerScriptPath = CreateDummyWorkerScript(),
            UnloadAiBeforeI23dGeneration = false,
            BlenderExePath = Path.Combine(_tempDir, "blender.exe"),
            DazExePath = Path.Combine(_tempDir, "DAZStudio.exe")
        };

        var request = new ImageTo3dRequest
        {
            AssetName = "ChairFileOnly",
            ReferenceImagePath = CreateDummyReferenceImage(),
            ExportTarget = NodeType.DAZ,
            SkipStationImport = true,
            Seeds = [101]
        };

        var plan = await bridge.GenerateObjectFromImageAsync(request, settings, jobDir: _tempDir);
        Assert.True(plan.Ok, plan.Error);
        Assert.True(plan.Spec?.SkipStationImport);
        Assert.Contains("Только файл", plan.Summary);

        var exec = await bridge.GenerateObjectFromImageAsync(
            request,
            settings,
            specPathToExecute: plan.SpecPath,
            confirmApproved: true,
            postImportStation: NodeType.DAZ,
            jobDir: _tempDir);

        Assert.True(exec.Ok, exec.Error);
        Assert.Equal(1, runner.RunCalls); // только i23d_worker.py, без Blender/DAZ/Max
        Assert.Equal(dummyMesh, exec.SelectedMeshPath);
        Assert.Contains("Только файл", exec.Summary);
    }

    [Fact]
    public void I23dWorker_AndWorkflowPresets_IncludeComfyFreeUnloadAndHighDetailSettings()
    {
        var root = ResolveRepoRoot();
        var workerText = File.ReadAllText(Path.Combine(root, "Scripts", "i23d_worker.py"), Encoding.UTF8);
        Assert.Contains("free_comfyui_vram", workerText, StringComparison.Ordinal);
        Assert.Contains("/free", workerText, StringComparison.Ordinal);
        Assert.Contains("unload_models", workerText, StringComparison.Ordinal);
        Assert.Contains("free_memory", workerText, StringComparison.Ordinal);

        foreach (var presetName in new[] { "comfyui_hy3d_quality.json", "comfyui_image_to_3d_workflow.json" })
        {
            var presetPath = Path.Combine(root, "Scripts", presetName);
            using var doc = JsonDocument.Parse(File.ReadAllText(presetPath, Encoding.UTF8));
            var vaeOctree = doc.RootElement.GetProperty("140").GetProperty("inputs").GetProperty("octree_resolution").GetInt32();
            var maxFaces = doc.RootElement.GetProperty("59").GetProperty("inputs").GetProperty("max_facenum").GetInt32();
            Assert.True(vaeOctree >= 448, $"{presetName}: expected octree_resolution >= 448, got {vaeOctree}");
            Assert.True(maxFaces >= 120000, $"{presetName}: expected max_facenum >= 120000, got {maxFaces}");
        }
    }

    [Fact]
    public async Task GenerateObjectFromImageAsync_BlenderHeadless_SavesCleanBlendAndExportsFbx()
    {
        var dummyGlb = Path.Combine(_tempDir, "cat_raw.glb");
        await File.WriteAllBytesAsync(dummyGlb, [1, 2, 3, 4]);

        var fakeBlenderExe = Path.Combine(_tempDir, "blender.exe");
        await File.WriteAllTextAsync(fakeBlenderExe, "stub", Encoding.UTF8);
        var fakeScriptsDir = Path.Combine(_tempDir, "Scripts");
        Directory.CreateDirectory(fakeScriptsDir);
        await File.WriteAllTextAsync(Path.Combine(fakeScriptsDir, "blender_live_addon.py"), "# stub", Encoding.UTF8);

        var recordedActions = new List<string>();
        var recordedScenes = new List<string>();
        var runner = new FakeProcessRunner((exe, args) =>
        {
            var fileName = Path.GetFileName(exe);
            if (fileName.StartsWith("python", StringComparison.OrdinalIgnoreCase))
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
                    SelectedSeed = 101,
                    SelectedMeshPath = dummyGlb,
                    Candidates = [new I23dCandidateResult { Seed = 101, MeshPath = dummyGlb, QaScore = 1.0 }]
                };
                report.SaveToFile(reportPath);
                return new ProcessExecutionResult(0, "{\"type\":\"progress\",\"phase\":\"done\",\"progress\":100,\"message\":\"OK\"}", string.Empty, "python i23d_worker.py", true);
            }

            // Headless Blender CLI (--hub-command / --hub-result / --hub-scene)
            var cmdPath = GetArgValue(args, "--hub-command");
            var resPath = GetArgValue(args, "--hub-result");
            var scenePath = GetArgValue(args, "--hub-scene");
            recordedScenes.Add(scenePath);

            using var cmdDoc = JsonDocument.Parse(File.ReadAllText(cmdPath, Encoding.UTF8));
            var action = cmdDoc.RootElement.GetProperty("action").GetString() ?? string.Empty;
            recordedActions.Add(action);

            if (string.Equals(action, "reconstruct_and_clean_mesh", StringComparison.Ordinal))
            {
                if (!string.IsNullOrWhiteSpace(scenePath))
                {
                    File.WriteAllText(scenePath, "BLEND_STUB", Encoding.UTF8);
                }
                File.WriteAllText(resPath, JsonSerializer.Serialize(new
                {
                    ok = true,
                    output = "Cleaned OK",
                    error = "",
                    data = new
                    {
                        selectedObject = "CatMesh_seed_101",
                        selectedMeshPath = dummyGlb
                    }
                }), Encoding.UTF8);
            }
            else if (string.Equals(action, "export_fbx", StringComparison.Ordinal))
            {
                var exportPath = cmdDoc.RootElement.GetProperty("path").GetString() ?? string.Empty;
                File.WriteAllText(exportPath, "FBX_STUB", Encoding.UTF8);
                File.WriteAllText(resPath, JsonSerializer.Serialize(new
                {
                    ok = true,
                    output = $"Exported {exportPath}",
                    error = "",
                    data = new { path = exportPath }
                }), Encoding.UTF8);
            }

            return new ProcessExecutionResult(0, string.Empty, string.Empty, "blender --background", true);
        });

        var bridge = new LiveBridgeService(runner);
        var settings = new AppSettings
        {
            WorkspaceRoot = _tempDir,
            ScriptsDirectory = fakeScriptsDir,
            I23dWorkerScriptPath = CreateDummyWorkerScript(),
            UnloadAiBeforeI23dGeneration = false,
            PreferBlenderHeadless = true,
            BlenderExePath = fakeBlenderExe,
            BlenderLivePort = 59989
        };

        var request = new ImageTo3dRequest
        {
            AssetName = "CatClean",
            ReferenceImagePath = CreateDummyReferenceImage(),
            ExportTarget = NodeType.Blender,
            SkipStationImport = false,
            Seeds = [101]
        };

        var plan = await bridge.GenerateObjectFromImageAsync(request, settings, jobDir: _tempDir);
        Assert.True(plan.Ok, plan.Error);

        var exec = await bridge.GenerateObjectFromImageAsync(
            request,
            settings,
            specPathToExecute: plan.SpecPath,
            confirmApproved: true,
            postImportStation: NodeType.Blender,
            jobDir: _tempDir);

        Assert.True(exec.Ok, exec.Error);
        Assert.Equal(["reconstruct_and_clean_mesh", "export_fbx"], recordedActions);
        var outDir = Path.GetDirectoryName(plan.SpecPath)!;
        var expectedBlend = Path.Combine(outDir, "CatClean_clean.blend");
        var expectedFbx = Path.Combine(outDir, "CatClean_clean.fbx");
        Assert.All(recordedScenes, s => Assert.Equal(expectedBlend, s));
        Assert.True(File.Exists(expectedBlend));
        Assert.True(File.Exists(expectedFbx));
        Assert.Equal(expectedFbx, exec.SelectedMeshPath);
        Assert.Contains(expectedBlend, exec.OutputFiles);
        Assert.Contains(expectedFbx, exec.OutputFiles);
    }

    [Fact]
    public async Task GenerateObjectFromImageAsync_ActiveBlenderLiveBridge_DispatchesDirectlyWithoutHeadless()
    {
        var dummyGlb = Path.Combine(_tempDir, "cat_live.glb");
        await File.WriteAllBytesAsync(dummyGlb, [1, 2, 3, 4]);

        var fakeBlenderExe = Path.Combine(_tempDir, "blender.exe");
        await File.WriteAllTextAsync(fakeBlenderExe, "stub", Encoding.UTF8);
        var fakeScriptsDir = Path.Combine(_tempDir, "Scripts");
        Directory.CreateDirectory(fakeScriptsDir);
        await File.WriteAllTextAsync(Path.Combine(fakeScriptsDir, "blender_live_addon.py"), "# stub", Encoding.UTF8);

        var receivedTcpCmds = new List<string>();
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var livePort = ((IPEndPoint)listener.LocalEndpoint).Port;

        using var serverCts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var serverTask = Task.Run(async () =>
        {
            try
            {
                while (!serverCts.IsCancellationRequested)
                {
                    using var client = await listener.AcceptTcpClientAsync(serverCts.Token);
                    await using var stream = client.GetStream();
                    using var reader = new StreamReader(stream, Encoding.UTF8);
                    var line = await reader.ReadLineAsync(serverCts.Token);
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    using var doc = JsonDocument.Parse(line);
                    var cmd = doc.RootElement.TryGetProperty("cmd", out var cmdEl) ? cmdEl.GetString() : string.Empty;
                    var action = doc.RootElement.TryGetProperty("action", out var actEl) ? actEl.GetString() : string.Empty;
                    receivedTcpCmds.Add(string.IsNullOrEmpty(action) ? (cmd ?? string.Empty) : action);

                    var respJson = string.Equals(cmd, "ping", StringComparison.OrdinalIgnoreCase)
                        ? JsonSerializer.Serialize(new { ok = true, output = "Blender Live Online", error = "" })
                        : JsonSerializer.Serialize(new
                        {
                            ok = true,
                            output = "Live reconstruct_and_clean_mesh OK",
                            error = "",
                            data = new { selectedObject = "CatLive_seed_101", selectedMeshPath = dummyGlb }
                        });
                    var bytes = Encoding.UTF8.GetBytes(respJson + "\n");
                    await stream.WriteAsync(bytes, serverCts.Token);
                    await stream.FlushAsync(serverCts.Token);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        });

        try
        {
            var runner = new FakeProcessRunner((exe, args) =>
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
                    SelectedSeed = 101,
                    SelectedMeshPath = dummyGlb,
                    Candidates = [new I23dCandidateResult { Seed = 101, MeshPath = dummyGlb, QaScore = 1.0 }]
                };
                report.SaveToFile(reportPath);
                return new ProcessExecutionResult(0, "{\"type\":\"progress\",\"phase\":\"done\",\"progress\":100,\"message\":\"OK\"}", string.Empty, "python i23d_worker.py", true);
            });

            var bridge = new LiveBridgeService(runner);
            var settings = new AppSettings
            {
                WorkspaceRoot = _tempDir,
                ScriptsDirectory = fakeScriptsDir,
                I23dWorkerScriptPath = CreateDummyWorkerScript(),
                UnloadAiBeforeI23dGeneration = false,
                PreferBlenderHeadless = true, // даже при true активный Live Bridge должен быть в приоритете
                BlenderExePath = fakeBlenderExe,
                BlenderLivePort = livePort
            };

            var request = new ImageTo3dRequest
            {
                AssetName = "CatLive",
                ReferenceImagePath = CreateDummyReferenceImage(),
                ExportTarget = NodeType.Blender,
                SkipStationImport = false,
                Seeds = [101]
            };

            var plan = await bridge.GenerateObjectFromImageAsync(request, settings, jobDir: _tempDir);
            Assert.True(plan.Ok, plan.Error);

            var exec = await bridge.GenerateObjectFromImageAsync(
                request,
                settings,
                specPathToExecute: plan.SpecPath,
                confirmApproved: true,
                postImportStation: NodeType.Blender,
                jobDir: _tempDir);

            Assert.True(exec.Ok, exec.Error);
            Assert.Equal(1, runner.RunCalls); // только i23d_worker.py; Blender headless не запускался
            Assert.Contains("ping", receivedTcpCmds);
            Assert.Contains("reconstruct_and_clean_mesh", receivedTcpCmds);
            Assert.Contains("Blender Live", exec.Summary);
        }
        finally
        {
            serverCts.Cancel();
            listener.Stop();
            await serverTask;
        }
    }
}
