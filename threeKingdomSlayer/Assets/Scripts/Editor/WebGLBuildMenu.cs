#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// WebGL 打包入口（对外黑盒测试用）。
///
/// 用法：
///   • 菜单 Tools/打包/WebGL（黑盒测试包）
///   • 命令行（推荐，避免编辑器主线程阻塞）：
///     Tuanjie.exe -quit -batchmode -buildTarget WebGL -projectPath &lt;项目&gt; \
///         -executeMethod WebGLBuildMenu.BuildFromCLI -logFile &lt;日志&gt;
///
/// 产物：Build/WebGL/（index.html + Build/ + StreamingAssets/ + TemplateData/）
/// 状态：Build/WebGL/build-status.txt、Build/WebGL/package-info.json
///
/// 关键取舍：
///   • 显式 BuildOptions.None —— 与 Android 包同理，绕开 Tuanjie 自带的
///     PackClustersIntoPlayer 集群打包，避免 WebGL 数据被塞进单个集群包后读不出来。
///   • Brotli + DecompressionFallback —— 对方静态服务器哪怕没配 Content-Encoding 也能跑；
///     配了 Brotli 头则走原生解压（快）。宁慢勿挂。
///   • 只打 Battle/StageSelect/TalentTree 三张场景，剔掉 Experiments 下的 Y 分叉样例场景。
///   • Portrait 模板：9:16 居中留黑，避免 16:9 窗口把竖屏 HUD 拉变形。
/// </summary>
public static class WebGLBuildMenu
{
    const string OutputDir = "Build/WebGL";
    const string TemplateName = "PROJECT:Portrait";

    /// <summary>堆内存（MB）。内容体量大（一张 4096² 静态字体图集 + 战斗精灵），给足。</summary>
    const int MemorySizeMB = 1024;

    static readonly string[] DefaultScenes =
    {
        "Assets/Scenes/Battle.scene",
        "Assets/Scenes/StageSelect.scene",
        "Assets/Scenes/TalentTree.scene",
    };

    [MenuItem("Tools/打包/WebGL（黑盒测试包）")]
    public static void BuildWebGL()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            // 切平台会触发一次资产重导入（耗时数分钟），异步执行，这里只发起并提示。
            Debug.LogWarning("[WebGL打包] 当前激活平台是 " + EditorUserBuildSettings.activeBuildTarget
                + "，正在切换到 WebGL，导入完成后请再执行一次本菜单。");
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            return;
        }
        BuildInternal(DefaultScenes, "blackbox");
    }

    /// <summary>命令行入口：-executeMethod WebGLBuildMenu.BuildFromCLI</summary>
    public static void BuildFromCLI()
    {
        try
        {
            BuildInternal(DefaultScenes, "blackbox");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[WebGL打包] 异常：" + e);
            EditorApplication.Exit(1);
        }
    }

    static void ApplySettings()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.WebGL, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.WebGL, Il2CppCompilerConfiguration.Release);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL, ManagedStrippingLevel.Low);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });

        PlayerSettings.WebGL.template = TemplateName;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = false;        // 每轮都拿最新构建，不吃缓存
        PlayerSettings.WebGL.nameFilesAsHashes = false;  // 固定文件名，便于对方排错
        PlayerSettings.WebGL.memorySize = MemorySizeMB;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.debugSymbols = false;

        PlayerSettings.defaultWebScreenWidth = 1080;
        PlayerSettings.defaultWebScreenHeight = 1920;
        PlayerSettings.runInBackground = true;
    }

    static void BuildInternal(string[] scenes, string tag)
    {
        scenes = scenes.Where(File.Exists).ToArray();
        if (scenes.Length == 0) throw new Exception("没有可打包的场景");

        Directory.CreateDirectory(OutputDir);
        string statusPath = Path.Combine(OutputDir, "build-status.txt");

        var log = new StringBuilder();
        log.AppendLine("started " + DateTime.Now.ToString("o"));
        log.AppendLine("editor=" + Application.unityVersion + " target=" + EditorUserBuildSettings.activeBuildTarget);
        log.AppendLine("scenes=" + string.Join(",", scenes));
        log.AppendLine("output=" + Path.GetFullPath(OutputDir));

        ApplySettings();
        log.AppendLine("webgl: template=" + PlayerSettings.WebGL.template
            + " compression=" + PlayerSettings.WebGL.compressionFormat
            + " fallback=" + PlayerSettings.WebGL.decompressionFallback
            + " memory=" + PlayerSettings.WebGL.memorySize
            + " caching=" + PlayerSettings.WebGL.dataCaching);

        // 清掉上一轮的产物，避免旧文件混进包（Loader 名固定时尤其要清）
        foreach (var f in Directory.GetFileSystemEntries(OutputDir))
        {
            if (f.EndsWith("build-status.txt", StringComparison.OrdinalIgnoreCase)) continue;
            if (Directory.Exists(f)) Directory.Delete(f, true);
            else File.Delete(f);
        }

        var opts = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(opts);
        BuildSummary sum = report.summary;
        log.AppendLine("RESULT=" + sum.result + " errors=" + sum.totalErrors + " warnings=" + sum.totalWarnings
            + " bytes=" + sum.totalSize + " time=" + sum.totalTime);

        foreach (BuildStep step in report.steps)
            foreach (BuildStepMessage msg in step.messages)
                if (msg.type == LogType.Error || msg.type == LogType.Exception)
                    log.AppendLine("[" + step.name + "] " + msg.content);

        if (sum.result == BuildResult.Succeeded) log.Append(CheckLayout(OutputDir));
        File.WriteAllText(statusPath, log.ToString());

        if (sum.result == BuildResult.Succeeded)
        {
            WritePackageInfo(scenes);
            Debug.Log("[WebGL打包] 完成：" + Path.GetFullPath(OutputDir) + "\n" + log);
        }
        else
        {
            Debug.LogError("[WebGL打包] 失败，详见 " + statusPath + "\n" + log);
        }
    }

    /// <summary>产物自检：Loader/框架/数据/wasm 四条链是否齐全，并统计体积。</summary>
    static string CheckLayout(string root)
    {
        var sb = new StringBuilder();
        if (!File.Exists(Path.Combine(root, "index.html")))
        {
            sb.AppendLine("布局结论=❌ 缺 index.html");
            return sb.ToString();
        }
        string buildDir = Path.Combine(root, "Build");
        if (!Directory.Exists(buildDir))
        {
            sb.AppendLine("布局结论=❌ 缺 Build 目录");
            return sb.ToString();
        }
        var files = Directory.GetFiles(buildDir).Select(Path.GetFileName).ToArray();
        // 团结引擎 WebGL 压缩产物的后缀是 ".unityweb"，不是 Unity 原版的 ".br"，两种都要认。
        bool HasSuffix(string name) => files.Any(f => f.EndsWith(name, StringComparison.OrdinalIgnoreCase));
        bool hasLoader = HasSuffix(".loader.js");
        bool hasFramework = HasSuffix(".framework.js.unityweb") || HasSuffix(".framework.js.br") || HasSuffix(".framework.js");
        bool hasData = HasSuffix(".data.unityweb") || HasSuffix(".data.br") || HasSuffix(".data");
        bool hasWasm = HasSuffix(".wasm.unityweb") || HasSuffix(".wasm.br") || HasSuffix(".wasm");
        long total = 0;
        foreach (var f in Directory.GetFiles(root, "*", SearchOption.AllDirectories)) total += new FileInfo(f).Length;

        sb.AppendLine("文件=" + string.Join(",", files));
        sb.AppendLine("Loader=" + hasLoader + " Framework=" + hasFramework + " Data=" + hasData + " Wasm=" + hasWasm);
        sb.AppendLine("总体积=" + (total / 1024.0 / 1024.0).ToString("F1") + "MB (" + total + " bytes)");
        sb.AppendLine("布局结论=" + (hasLoader && hasFramework && hasData && hasWasm ? "✅ 四条链齐全" : "❌ 链路不全"));
        return sb.ToString();
    }

    /// <summary>给对接方（机器人/托管）看的机器可读信息。</summary>
    static void WritePackageInfo(string[] scenes)
    {
        long total = 0;
        foreach (var f in Directory.GetFiles(OutputDir, "*", SearchOption.AllDirectories)) total += new FileInfo(f).Length;
        var sb = new StringBuilder();
        sb.AppendLine("{");
        sb.AppendLine("  \"product\": " + Quote(PlayerSettings.productName) + ",");
        sb.AppendLine("  \"version\": " + Quote(PlayerSettings.bundleVersion) + ",");
        sb.AppendLine("  \"editor\": " + Quote(Application.unityVersion) + ",");
        sb.AppendLine("  \"builtAt\": " + Quote(DateTime.Now.ToString("o")) + ",");
        sb.AppendLine("  \"compression\": " + Quote(PlayerSettings.WebGL.compressionFormat.ToString()) + ",");
        sb.AppendLine("  \"decompressionFallback\": " + (PlayerSettings.WebGL.decompressionFallback ? "true" : "false") + ",");
        sb.AppendLine("  \"memorySizeMB\": " + PlayerSettings.WebGL.memorySize + ",");
        sb.AppendLine("  \"designAspect\": \"9:16\",");
        sb.AppendLine("  \"entry\": \"index.html\",");
        sb.AppendLine("  \"readyHint\": \"window.__gameReady === true（失败看 window.__gameError）\",");
        sb.AppendLine("  \"scenes\": [" + string.Join(", ", scenes.Select(Quote)) + "],");
        sb.AppendLine("  \"totalBytes\": " + total);
        sb.AppendLine("}");
        File.WriteAllText(Path.Combine(OutputDir, "package-info.json"), sb.ToString());
    }

    static string Quote(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
}
#endif
