using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;

namespace JamDemo.EditorTools
{
    /// <summary>
    /// Shader Graph paketinin "Feature Examples" örneğini Assets/Samples altına içe aktarır.
    /// Sample.Import bağımlı "Common" klasörlerini getirmediği için onları da kopyalar.
    /// CLI: -executeMethod JamDemo.EditorTools.SampleImporter.ImportShaderGraphFeatureExamples
    /// </summary>
    public static class SampleImporter
    {
        const string PackageName = "com.unity.shadergraph";
        const string SampleName = "Feature Examples";

        // package.json'daki "dependencies" alanıyla aynı: (paket, Samples~ altındaki klasör, Assets/Samples altındaki ad)
        static readonly (string package, string folder, string displayName)[] Dependencies =
        {
            ("com.unity.shadergraph", "Common", "Shader Graph"),
            ("com.unity.render-pipelines.core", "Common", "Core RP Library"),
        };

        [MenuItem("Jam Demo/Shader Graph Örneklerini İçe Aktar", priority = 40)]
        public static void ImportShaderGraphFeatureExamples()
        {
            var sample = Sample.FindByPackage(PackageName, string.Empty)
                .FirstOrDefault(s => s.displayName == SampleName);

            if (string.IsNullOrEmpty(sample.displayName))
            {
                Fail($"{PackageName} içinde '{SampleName}' örneği bulunamadı.");
                return;
            }

            bool copied = CopyDependencies();

            if (sample.isImported)
            {
                Debug.Log($"[JamDemo] '{SampleName}' zaten içe aktarılmış: {sample.importPath}");
            }
            else if (sample.Import(Sample.ImportOptions.HideImportWindow | Sample.ImportOptions.OverridePreviousImports))
            {
                Debug.Log($"[JamDemo] '{SampleName}' içe aktarıldı: {sample.importPath}");
            }
            else
            {
                Fail($"'{SampleName}' içe aktarılamadı.");
                return;
            }

            if (copied) AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        }

        static bool CopyDependencies()
        {
            bool any = false;
            foreach (var dep in Dependencies)
            {
                var info = PackageInfo.FindForPackageName(dep.package);
                if (info == null)
                {
                    Debug.LogWarning($"[JamDemo] {dep.package} paketi yok; bağımlı örnek atlandı.");
                    continue;
                }

                string source = Path.Combine(info.resolvedPath, "Samples~", dep.folder);
                string target = $"Assets/Samples/{dep.displayName}/{info.version}/{dep.folder}";
                if (!Directory.Exists(source) || Directory.Exists(target)) continue;

                Directory.CreateDirectory(Path.GetDirectoryName(target) ?? "Assets/Samples");
                FileUtil.CopyFileOrDirectory(source, target);
                Debug.Log($"[JamDemo] Bağımlı örnek kopyalandı: {target}");
                any = true;
            }
            if (any) AssetDatabase.Refresh();
            return any;
        }

        static void Fail(string message)
        {
            Debug.LogError($"[JamDemo] {message}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }
}
