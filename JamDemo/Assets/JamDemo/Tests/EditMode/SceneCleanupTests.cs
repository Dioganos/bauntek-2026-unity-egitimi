using System.IO;
using JamDemo.EditorTools;
using NUnit.Framework;
using UnityEditor;

namespace JamDemo.Tests
{
    /// <summary>Sahne üretici sahne klasöründe yalnız kendi sahnelerini siler; başka dosya ve klasörler kalır.</summary>
    public class SceneCleanupTests
    {
        // Test gerçek Assets/JamDemo/Scenes klasörüne hiç dokunmaz; yalnız bu geçici klasörde çalışır.
        const string ProbeDir = "Assets/JamDemo/Tests/__SceneCleanupProbe";
        const string ForeignFolder = ProbeDir + "/__foreign_keep";
        const string ForeignScene = ProbeDir + "/ZZ_Yabanci.unity";

        // Başlıktan ibaret geçerli sahne YAML'ı. Sahne import'u içeriği yüklemez; log üretmez.
        const string EmptySceneYaml = "%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n";

        static string OwnScene => $"{ProbeDir}/{SceneBuilder.SceneNames[0]}.unity";

        [Test]
        public void CleanOwnScenes_KeepsForeignFiles()
        {
            Assert.IsFalse(ProbeDir.StartsWith("Assets/JamDemo/Scenes"), "Test gerçek Scenes klasörünü kullanmamalı");
            try
            {
                if (AssetDatabase.IsValidFolder(ProbeDir)) AssetDatabase.DeleteAsset(ProbeDir);
                AssetDatabase.CreateFolder("Assets/JamDemo/Tests", "__SceneCleanupProbe");
                AssetDatabase.CreateFolder(ProbeDir, "__foreign_keep");
                WriteScene(OwnScene);
                WriteScene(ForeignScene);
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(OwnScene), "Probe sahnesi oluşmadı");
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(ForeignScene), "Yabancı sahne oluşmadı");

                SceneBuilder.CleanOwnScenes(ProbeDir);

                Assert.IsNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(OwnScene), "Üretici kendi sahnesini silmedi");
                Assert.IsTrue(AssetDatabase.IsValidFolder(ForeignFolder), "Üretici yabancı klasörü sildi");
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(ForeignScene), "Üretici yabancı sahneyi sildi");
            }
            finally
            {
                if (AssetDatabase.IsValidFolder(ProbeDir)) AssetDatabase.DeleteAsset(ProbeDir);
            }
        }

        [Test]
        public void SceneNames_ListsNineScenes()
        {
            Assert.AreEqual(9, SceneBuilder.SceneNames.Length);
            Assert.AreEqual("00_Menu", SceneBuilder.SceneNames[0]);
            Assert.AreEqual("08_Karakter", SceneBuilder.SceneNames[8]);
        }

        /// <summary>Sahneyi açmadan diske yazar ve import eder; açık sahne değişmez.</summary>
        static void WriteScene(string assetPath)
        {
            File.WriteAllText(assetPath, EmptySceneYaml);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        }
    }
}
