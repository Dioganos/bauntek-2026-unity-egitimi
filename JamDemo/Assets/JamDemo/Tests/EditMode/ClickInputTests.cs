using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace JamDemo.Tests
{
    /// <summary>
    /// Üretilmiş sahnelerde 3D tıklama Unity'nin EventSystem yoluyla çalışır:
    /// EventSystem + InputSystemUIInputModule, kamerada PhysicsRaycaster, tıklanabilir objede Collider.
    /// </summary>
    public class ClickInputTests
    {
        const string OrbPrefabPath = "Assets/JamDemo/Generated/Prefabs/JuiceOrb.prefab";

        static IEnumerable<string> BuildScenePaths() =>
            EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path);

        [Test]
        public void GeneratedScenes_UseEventSystemForClicks()
        {
            var paths = BuildScenePaths().ToList();
            Assert.IsNotEmpty(paths, "Build Settings boş; önce Jam Demo > Sahneleri Oluştur");

            var errors = new List<string>();
            int clickableScenes = 0;
            foreach (var path in paths)
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try
                {
                    if (CheckScene(scene, errors)) clickableScenes++;
                }
                finally
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }

            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.GreaterOrEqual(clickableScenes, 2, "En az iki sahnede tıklanabilir obje bekleniyordu (04_Shader, 06_JuiceAcKapa)");
        }

        [Test]
        public void JuiceOrbPrefab_HasCollider()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(OrbPrefabPath);
            Assert.IsNotNull(prefab, OrbPrefabPath);
            Assert.IsNotNull(prefab.GetComponent<JuiceOrb>(), "JuiceOrb yok");
            Assert.IsNotNull(prefab.GetComponentInChildren<Collider>(), "Orb prefab'ında Collider yok");
        }

        /// <summary>Sahne tıklanabilir içerik taşıyorsa true döner; hataları listeye yazar.</summary>
        static bool CheckScene(Scene scene, List<string> errors)
        {
            var roots = scene.GetRootGameObjects();
            var handlers = roots.SelectMany(r => r.GetComponentsInChildren<IPointerClickHandler>(true))
                .OfType<Component>().ToList();
            // 06'daki orb'lar çalışma anında prefab'dan doğar; sahnede yalnız spawner görünür.
            bool clickable = handlers.Count > 0 || roots.Any(r => r.GetComponentInChildren<JuiceSpawner>(true) != null);

            if (roots.Any(r => r.GetComponentInChildren<ClickRaycaster>(true) != null))
                errors.Add($"{scene.name}: ClickRaycaster kullanılmamalı");

            if (!clickable) return false;

            var eventSystems = roots.SelectMany(r => r.GetComponentsInChildren<EventSystem>(true)).ToList();
            if (eventSystems.Count != 1)
                errors.Add($"{scene.name}: tam bir EventSystem bekleniyordu, {eventSystems.Count} var");
            else if (eventSystems[0].GetComponent<InputSystemUIInputModule>() == null)
                errors.Add($"{scene.name}: EventSystem üzerinde InputSystemUIInputModule yok");
            else if (eventSystems[0].GetComponent<StandaloneInputModule>() != null)
                errors.Add($"{scene.name}: eski StandaloneInputModule kalmış");

            var cam = roots.SelectMany(r => r.GetComponentsInChildren<Camera>(true)).FirstOrDefault(c => c.CompareTag("MainCamera"));
            if (cam == null || cam.GetComponent<PhysicsRaycaster>() == null)
                errors.Add($"{scene.name}: ana kamerada PhysicsRaycaster yok");

            foreach (var handler in handlers)
            {
                // Collider obede ya da altındaki bir çocukta olabilir (ör. sandık: Body çocuğu).
                if (handler.GetComponentInChildren<Collider>() == null)
                    errors.Add($"{scene.name}: {handler.name} ({handler.GetType().Name}) altında Collider yok");
            }
            return true;
        }
    }
}
