using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JamDemo.EditorTools
{
    /// <summary>
    /// CLI build girişleri. Örnek:
    /// Unity.exe -batchmode -quit -projectPath . -executeMethod JamDemo.EditorTools.BuildScript.BuildWindows -logFile Logs/build-windows.log
    /// </summary>
    public static class BuildScript
    {
        [MenuItem("Jam Demo/Build/Windows", priority = 20)]
        public static void BuildWindows()
        {
            Build(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Builds/Windows/JamDemo.exe");
        }

        [MenuItem("Jam Demo/Build/Web", priority = 21)]
        public static void BuildWeb()
        {
            Build(BuildTarget.WebGL, BuildTargetGroup.WebGL, "Builds/Web");
        }

        static void Build(BuildTarget target, BuildTargetGroup group, string location)
        {
            if (!BuildPipeline.IsBuildTargetSupported(group, target))
            {
                Debug.LogError($"[BuildScript] {target} modülü kurulu değil.");
                ExitIfBatch(2);
                return;
            }

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0)
            {
                Debug.LogError("[BuildScript] Build Settings'te sahne yok. Önce Jam Demo/Sahneleri Oluştur.");
                ExitIfBatch(3);
                return;
            }

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = location,
                target = target,
                targetGroup = group,
                options = BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Debug.Log($"[BuildScript] {target}: {summary.result}, {summary.totalSize / (1024f * 1024f):0.0} MB, {summary.totalTime.TotalSeconds:0}s, hata {summary.totalErrors}");
            ExitIfBatch(summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        static void ExitIfBatch(int code)
        {
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }
    }
}
