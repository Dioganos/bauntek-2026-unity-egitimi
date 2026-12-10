using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace JamDemo.EditorTools
{
    /// <summary>
    /// Tüm demo sahnelerini, materyalleri, prefab'ları, Volume Profile'ları ve UI varlıklarını üretir.
    /// Menü: Jam Demo/Sahneleri Oluştur. CLI: -executeMethod JamDemo.EditorTools.SceneBuilder.BuildAllScenes
    /// Her çalıştırmada Generated klasörü sıfırdan kurulur; Scenes'te yalnız üreticinin kendi sahneleri yeniden yazılır.
    /// </summary>
    public static partial class SceneBuilder
    {
        const string Root = "Assets/JamDemo";
        const string ScenesDir = Root + "/Scenes";
        const string GenDir = Root + "/Generated";
        const string MatDir = GenDir + "/Materials";
        const string PrefabDir = GenDir + "/Prefabs";
        const string ProfileDir = GenDir + "/VolumeProfiles";
        const string TexDir = GenDir + "/Textures";
        const string UiGenDir = GenDir + "/UI";
        const string MeshDir = GenDir + "/Meshes";
        const string UiDir = Root + "/UI";
        const string ShaderGraphPath = Root + "/ShaderGraph/Dissolve_SG.shadergraph";
        const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";
        const string TweenNs = "JamDemo.Tweening.";

        static PanelSettings panelSettings;
        static StyleSheet overlayStyle;
        static Font labelFont;
        static readonly Dictionary<string, Material> materialCache = new Dictionary<string, Material>();

        [MenuItem("Jam Demo/Sahneleri Oluştur", priority = 0)]
        public static void BuildAllScenes()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RemoveTemplateContent();
            CleanOwnScenes(ScenesDir);
            ResetFolder(GenDir);
            foreach (var dir in new[] { MatDir, PrefabDir, ProfileDir, TexDir, UiGenDir, AnimDir, MeshDir }) EnsureFolder(dir);

            materialCache.Clear();
            ValidateShaders();
            LoadSharedAssets();

            bool dotween = HasDOTween();
            Debug.Log(dotween
                ? "[JamDemo] DOTween demo script'leri bulundu; tween component'leri eklenecek."
                : "[JamDemo] DOTween demo script'leri yok (DOTweenDemos~). Tween component'leri atlanıyor.");

            var paths = new List<string>
            {
                BuildMenuScene(),
                BuildComponentScene(),
                BuildUIToolkitScene(),
                BuildDOTweenScene(dotween),
                BuildShaderScene(),
                BuildPostProcessScene(dotween),
                BuildJuiceScene(dotween),
                BuildAnimationScene(dotween),
                BuildCharacterScene(),
            };

            EditorBuildSettings.scenes = paths.Select(p => new EditorBuildSettingsScene(p, true)).ToArray();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Menü sahnesi açık kalsın; editör bir sonraki açılışta da onunla başlar.
            EditorSceneManager.OpenScene(paths[0]);
            Debug.Log($"[JamDemo] {paths.Count} sahne üretildi ve Build Settings'e eklendi.");
        }

        // ---------- Klasör ve proje temizliği ----------

        static void RemoveTemplateContent()
        {
            // URP şablonunun örnek içeriği; demo projesinde kafa karıştırmasın.
            // Readme.asset önce silinir; script'i TutorialInfo içinde olduğu için sonra yüklenemez.
            foreach (var path in new[] { "Assets/Readme.asset", "Assets/Scenes", "Assets/TutorialInfo" })
            {
                if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets)))
                    AssetDatabase.DeleteAsset(path);
            }
        }

        /// <summary>Üreticinin ürettiği sahne adları. Silme ve kaydetme bu listeye bağlı; başka dosyaya dokunulmaz.</summary>
        public static readonly string[] SceneNames =
        {
            "00_Menu", "01_ComponentMantigi", "02_UIToolkit", "03_DOTween", "04_Shader",
            "05_PostProcess", "06_JuiceAcKapa", "07_Animasyon", "08_Karakter"
        };

        /// <summary>Sahne klasörünü kurar; içinde yalnız üreticinin kendi sahne dosyalarını siler. Üretim ScenesDir geçer.</summary>
        public static void CleanOwnScenes(string scenesDir)
        {
            EnsureFolder(scenesDir);
            foreach (var name in SceneNames)
            {
                string path = $"{scenesDir}/{name}.unity";
                if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets)))
                    AssetDatabase.DeleteAsset(path);
            }
        }

        static void ResetFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) AssetDatabase.DeleteAsset(path);
            EnsureFolder(path);
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        static readonly string[] HandWrittenShaders =
        {
            "JamDemo/Dissolve", "JamDemo/Fresnel", "JamDemo/ScrollUV",
            "JamDemo/FlagWave", "JamDemo/HitFlash", "JamDemo/ParticleAdditive", "JamDemo/Water"
        };

        static void ValidateShaders()
        {
            foreach (var name in HandWrittenShaders)
            {
                var shader = Shader.Find(name);
                if (shader == null) throw new InvalidOperationException($"Shader bulunamadı: {name}");
                if (!ShaderUtil.ShaderHasError(shader)) continue;
                foreach (var message in ShaderUtil.GetShaderMessages(shader))
                    Debug.LogError($"[JamDemo] {name}: {message.message} ({message.file}:{message.line})");
                throw new InvalidOperationException($"Shader derleme hatası: {name}");
            }
        }

        static void LoadSharedAssets()
        {
            var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(UiDir + "/JamRuntimeTheme.tss");
            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.themeStyleSheet = theme;
            panelSettings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panelSettings.referenceResolution = new Vector2Int(1920, 1080);
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;
            AssetDatabase.CreateAsset(panelSettings, UiGenDir + "/JamPanelSettings.asset");

            overlayStyle = AssetDatabase.LoadAssetAtPath<StyleSheet>(UiDir + "/Overlay.uss");
            labelFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // ---------- Sahne iskeleti ----------

        static Scene NewScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.skybox = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Skybox.mat");
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.6f, 0.72f);
            RenderSettings.ambientEquatorColor = new Color(0.4f, 0.4f, 0.43f);
            RenderSettings.ambientGroundColor = new Color(0.2f, 0.18f, 0.17f);
            return scene;
        }

        static string SaveScene(Scene scene, string name)
        {
            if (Array.IndexOf(SceneNames, name) < 0) throw new InvalidOperationException($"Sahne SceneNames listesinde yok: {name}");
            string path = $"{ScenesDir}/{name}.unity";
            if (!EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException($"Sahne kaydedilemedi: {path}");
            return path;
        }

        static Camera CreateCamera(Vector3 position, Vector3 euler, bool postProcessing)
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.SetPositionAndRotation(position, Quaternion.Euler(euler));
            var cam = go.AddComponent<Camera>();
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 200f;
            go.AddComponent<AudioListener>();
            var data = cam.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = postProcessing;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            return cam;
        }

        static Light CreateSun()
        {
            var go = new GameObject("Directional Light");
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            light.color = new Color(1f, 0.96f, 0.9f);
            light.shadows = LightShadows.Soft;
            go.AddComponent<UniversalAdditionalLightData>();
            return light;
        }

        static Transform Group(string name, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            return go.transform;
        }

        static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = scale;
            if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        static TextMesh Label3D(string text, Transform parent, Vector3 localPosition, float height = 0.35f, Color? color = null)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            var cam = Camera.main;
            if (cam != null) go.transform.rotation = cam.transform.rotation;

            // Ebeveyn ölçeği yazıyı bozmasın.
            Vector3 lossy = parent != null ? parent.lossyScale : Vector3.one;
            go.transform.localScale = new Vector3(1f / Mathf.Max(lossy.x, 0.0001f), 1f / Mathf.Max(lossy.y, 0.0001f), 1f / Mathf.Max(lossy.z, 0.0001f));

            var mesh = go.AddComponent<TextMesh>();
            mesh.text = text;
            mesh.font = labelFont;
            mesh.fontSize = 64;
            mesh.characterSize = height * 10f / 64f;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color ?? Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = labelFont.material;
            go.AddComponent<WorldLabel>();
            return mesh;
        }

        static UIDocument CreateDocument(string name, Transform parent, VisualTreeAsset tree, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = panelSettings;
            doc.visualTreeAsset = tree;
            doc.sortingOrder = sortingOrder;
            return doc;
        }

        static HintOverlay CreateOverlay(Transform uiRoot, string title, string hints)
        {
            var doc = CreateDocument("HintOverlay", uiRoot, null, 10);
            var overlay = doc.gameObject.AddComponent<HintOverlay>();
            Set(overlay, "title", title);
            Set(overlay, "hints", hints);
            Set(overlay, "styleSheet", overlayStyle);
            return overlay;
        }

        /// <summary>
        /// 3D objelere tıklama: kameraya PhysicsRaycaster, sahneye tek EventSystem.
        /// Tıklanacak objede Collider ve IPointerClickHandler olmalı.
        /// </summary>
        static void AddClickInput(Camera cam)
        {
            cam.gameObject.AddComponent<PhysicsRaycaster>();
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        static GameObject CreateSystems()
        {
            var go = new GameObject("_Systems");
            go.AddComponent<BackToMenu>();
            return go;
        }

        // ---------- Materyal, doku, profil ----------

        static Material LitMat(string name, Color color, float smoothness = 0.25f, Color? emission = null)
        {
            if (materialCache.TryGetValue(name, out var cached)) return cached;
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            return SaveMaterial(mat);
        }

        static Material ShaderMat(string name, string shaderName, Action<Material> setup = null)
        {
            if (materialCache.TryGetValue(name, out var cached)) return cached;
            var shader = Shader.Find(shaderName);
            if (shader == null) throw new InvalidOperationException($"Shader bulunamadı: {shaderName}");
            var mat = new Material(shader) { name = name };
            setup?.Invoke(mat);
            return SaveMaterial(mat);
        }

        static Material SaveMaterial(Material mat)
        {
            AssetDatabase.CreateAsset(mat, $"{MatDir}/{mat.name}.mat");
            materialCache[mat.name] = mat;
            return mat;
        }

        static Texture2D CreateTexture(string name, int size, Func<int, int, Color> pixel)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    tex.SetPixel(x, y, pixel(x, y));
            tex.Apply();

            string path = $"{TexDir}/{name}.png";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static VolumeProfile CreateProfile(string name, Action<VolumeProfile> fill)
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, $"{ProfileDir}/{name}.asset");
            fill(profile);
            foreach (var component in profile.components)
            {
                component.name = component.GetType().Name;
                component.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(component, profile);
            }
            EditorUtility.SetDirty(profile);
            return profile;
        }

        static Volume CreateVolume(string name, Transform parent, VolumeProfile profile, bool global, float priority, float weight = 1f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = global;
            volume.sharedProfile = profile;
            volume.priority = priority;
            volume.weight = weight;
            return volume;
        }

        // ---------- Ortak oyun parçaları ----------

        static InputActionReference FindMoveAction()
        {
            var reference = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && r.action.name == "Move"
                                     && r.action.actionMap != null && r.action.actionMap.name == "Player");
            if (reference == null) Debug.LogWarning("[JamDemo] Player/Move InputActionReference bulunamadı; PlayerMover InputSystem.actions'a düşecek.");
            return reference;
        }

        static GameObject CreatePlayer(Transform parent, Vector3 position, Material bodyMat, Material noseMat)
        {
            var player = Prim(PrimitiveType.Capsule, "Player", parent, position, Vector3.one, bodyMat);
            player.tag = "Player";
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.5f;
            controller.center = Vector3.zero;
            Prim(PrimitiveType.Cube, "Nose", player.transform, new Vector3(0f, 0.4f, 0.45f), new Vector3(0.3f, 0.2f, 0.3f), noseMat, collider: false);

            var mover = player.AddComponent<PlayerMover>();
            Set(mover, "moveAction", FindMoveAction());
            return player;
        }

        // ---------- SerializedObject yardımcıları ----------

        static void Set(Object target, string property, object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(property);
            if (prop == null) throw new ArgumentException($"{target.GetType().Name}.{property} alanı yok");

            switch (value)
            {
                case null: prop.objectReferenceValue = null; break;
                case Object obj: prop.objectReferenceValue = obj; break;
                case bool b: prop.boolValue = b; break;
                case int i: prop.intValue = i; break;
                case long l: prop.longValue = l; break;
                case float f: prop.floatValue = f; break;
                case string s: prop.stringValue = s; break;
                case Color c: prop.colorValue = c; break;
                case Vector2 v2: prop.vector2Value = v2; break;
                case Vector3 v3: prop.vector3Value = v3; break;
                case Enum e: prop.intValue = Convert.ToInt32(e); break;
                case Object[] array:
                    prop.arraySize = array.Length;
                    for (int i = 0; i < array.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = array[i];
                    break;
                default: throw new ArgumentException($"Desteklenmeyen tip: {value.GetType().Name}");
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void SetEnumByName(Object target, string property, string enumName)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(property);
            if (prop == null) throw new ArgumentException($"{target.GetType().Name}.{property} alanı yok");
            int index = Array.IndexOf(prop.enumNames, enumName);
            if (index < 0) throw new ArgumentException($"{property}: '{enumName}' enum değeri yok");
            prop.enumValueIndex = index;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---------- DOTween demo script'leri (opsiyonel derleme) ----------

        static Type FindType(string fullName)
        {
            return AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType(fullName, false))
                .FirstOrDefault(t => t != null);
        }

        static bool HasDOTween() => FindType(TweenNs + "EaseLane") != null;

        static Component AddTween(GameObject go, string typeName)
        {
            var type = FindType(TweenNs + typeName);
            if (type == null) throw new InvalidOperationException($"{TweenNs}{typeName} bulunamadı");
            return go.AddComponent(type);
        }
    }
}
