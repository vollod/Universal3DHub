using System.IO;
using Universal3DHub.Models;
using Xunit;

namespace Universal3DHub.Tests;

public sealed class AppSettingsScriptSyncTests : IDisposable
{
    private readonly string _tempRoot = Path.Combine(Path.GetTempPath(), $"Universal3DHub_SyncTests_{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_tempRoot))
        {
            Directory.Delete(_tempRoot, recursive: true);
        }
    }

    [Fact]
    public void SyncBundledDirectoryWithBackup_CopiesMissingAndUpdatesOutdatedScriptsWithBackup()
    {
        var sourceDir = Path.Combine(_tempRoot, "BundledScripts");
        var destDir = Path.Combine(_tempRoot, "UserScripts");
        var backupsDir = Path.Combine(_tempRoot, "Backups", "Scripts");
        Directory.CreateDirectory(sourceDir);
        Directory.CreateDirectory(destDir);

        var dazSrc = Path.Combine(sourceDir, "daz_live_exec.dsa");
        var blenderSrc = Path.Combine(sourceDir, "blender_worker.py");
        File.WriteAllText(dazSrc, "// daz bridge v2");
        File.WriteAllText(blenderSrc, "# blender worker v2");

        var blenderDest = Path.Combine(destDir, "blender_worker.py");
        File.WriteAllText(blenderDest, "# blender worker v1 (outdated)");

        var firstSyncCount = AppSettings.SyncBundledDirectoryWithBackup(sourceDir, destDir, backupsDir);

        Assert.Equal(2, firstSyncCount);
        Assert.Equal("// daz bridge v2", File.ReadAllText(Path.Combine(destDir, "daz_live_exec.dsa")));
        Assert.Equal("# blender worker v2", File.ReadAllText(blenderDest));

        var backupFiles = Directory.GetFiles(backupsDir, "blender_worker_*.py.bak");
        Assert.Single(backupFiles);
        Assert.Equal("# blender worker v1 (outdated)", File.ReadAllText(backupFiles[0]));

        var secondSyncCount = AppSettings.SyncBundledDirectoryWithBackup(sourceDir, destDir, backupsDir);

        Assert.Equal(0, secondSyncCount);
        Assert.Single(Directory.GetFiles(backupsDir, "*.bak"));
    }

    [Fact]
    public void SaveAndLoad_RoundTripsModelSelectionAndPaths()
    {
        Directory.CreateDirectory(_tempRoot);
        var settingsPath = Path.Combine(_tempRoot, "settings.json");
        var settings = new AppSettings
        {
            ComfyUiWorkflowPreset = "comfyui_hy3d_fast.json",
            ComfyUiModelName = "my-custom-hunyuan.safetensors",
            ComfyUiModelsDir = @"D:\ComfyUI\models\checkpoints",
            TextModelName = "agent-orchestrator-auto",
            VlmModelName = "agent-orchestrator-vision",
            WorkspaceRoot = Path.Combine(_tempRoot, "Workspace"),
            BlenderExePath = @"D:\Tools\Blender\blender.exe"
        };

        settings.Save(settingsPath);
        Assert.True(File.Exists(settingsPath));

        var loaded = AppSettings.Load(settingsPath);
        Assert.Equal("comfyui_hy3d_fast.json", loaded.ComfyUiWorkflowPreset);
        Assert.Equal("my-custom-hunyuan.safetensors", loaded.ComfyUiModelName);
        Assert.Equal(@"D:\ComfyUI\models\checkpoints", loaded.ComfyUiModelsDir);
        Assert.Equal("agent-orchestrator-auto", loaded.TextModelName);
        Assert.Equal("agent-orchestrator-vision", loaded.VlmModelName);
        Assert.Equal(Path.Combine(_tempRoot, "Workspace"), loaded.WorkspaceRoot);
        Assert.Equal(@"D:\Tools\Blender\blender.exe", loaded.BlenderExePath);
    }

    [Fact]
    public void Load_EmptyModelNames_FallsBackToDefaults()
    {
        Directory.CreateDirectory(_tempRoot);
        var settingsPath = Path.Combine(_tempRoot, "settings.json");
        File.WriteAllText(settingsPath, """
            {
              "TextModelName": "",
              "VlmModelName": "   ",
              "ComfyUiModelName": ""
            }
            """);

        var loaded = AppSettings.Load(settingsPath);

        Assert.Equal(AppSettings.DefaultTextModelName, loaded.TextModelName);
        Assert.Equal(AppSettings.DefaultVlmModelName, loaded.VlmModelName);
        Assert.Equal(AppSettings.DefaultComfyUiModelName, loaded.ComfyUiModelName);
    }

    [Fact]
    public void GetDefaultSettingsFilePath_PointsToLocalAppDataUniversal3DHub()
    {
        var path = AppSettings.GetDefaultSettingsFilePath();
        var expectedTail = Path.Combine("Universal3DHub", "settings.json");

        Assert.EndsWith(expectedTail, path, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), expectedTail),
            path);
    }

    [Theory]
    [InlineData("http://127.0.0.1:8080/v1", "STRATA_API_KEY")]
    [InlineData("http://127.0.0.1:5055/v1", "AO_LOCAL_API_KEY")]
    [InlineData("http://localhost:11434/v1", "OLLAMA_API_KEY")]
    [InlineData("http://localhost:1234/v1", "LMSTUDIO_API_KEY")]
    [InlineData("https://api.openai.com/v1", null)]
    public void GetLocalAiApiKeyEnvironmentVariable_MapsLocalServerPorts(string url, string? expected)
    {
        var settings = new AppSettings { LocalAiBaseUrl = url };

        Assert.Equal(expected, settings.GetLocalAiApiKeyEnvironmentVariable());
    }

    [Fact]
    public void ResolveLocalAiApiKey_PrefersConfiguredKey_ThenFallsBackToEnvironment()
    {
        var previous = Environment.GetEnvironmentVariable("STRATA_API_KEY");
        try
        {
            Environment.SetEnvironmentVariable("STRATA_API_KEY", "env-strata-secret");

            var configured = new AppSettings
            {
                LocalAiBaseUrl = "http://127.0.0.1:8080/v1",
                LocalAiApiKey = "manual-secret"
            };
            Assert.Equal("manual-secret", configured.ResolveLocalAiApiKey());

            var empty = new AppSettings
            {
                LocalAiBaseUrl = "http://127.0.0.1:8080/v1",
                LocalAiApiKey = string.Empty
            };
            Assert.Equal("env-strata-secret", empty.ResolveLocalAiApiKey());
        }
        finally
        {
            Environment.SetEnvironmentVariable("STRATA_API_KEY", previous);
        }
    }
}
