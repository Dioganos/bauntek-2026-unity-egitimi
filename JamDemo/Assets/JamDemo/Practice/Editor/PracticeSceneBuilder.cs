using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;

namespace JamDemo.EditorTools
{
    /// <summary>
    /// Practice klasöründeki Empty.unity prova sahnesini yeniden kurar.
    /// Menü: Jam Demo/Practice/Empty Sahnesini Kur. Dosya varsa üzerine yazmaz.
    /// </summary>
    public static class PracticeSceneBuilder
    {
        const string ScenePath = "Assets/JamDemo/Practice/Empty.unity";
        const string ControllerPath = "Assets/JamDemo/Practice/EmptyAnims/Sphere.controller";
        const string AnimPath = "Assets/JamDemo/Practice/EmptyAnims/Sphere.anim";
        const string UxmlPath = "Assets/JamDemo/Practice/EmptyUI/emptyui.uxml";
        const string PanelSettingsPath = "Assets/JamDemo/Generated/UI/JamPanelSettings.asset";
        const string HitFlashMatPath = "Assets/JamDemo/Generated/Materials/HitFlash.mat";
        const string FootstepPath = "Assets/JamDemo/ThirdParty/KenneyImpactSounds/footstep_concrete_000.ogg";
        static readonly Vector3 FallbackSpherePosition = new Vector3(-3.5f, 0f, 14.18f);

        [MenuItem("Jam Demo/Practice/Empty Sahnesini Kur")]
        public static void BuildEmptyScene()
        {
            if (File.Exists(ScenePath))
            {
                Debug.LogWarning($"[JamDemo] {ScenePath} zaten var; üzerine yazılmadı. Kurmak için önce dosyayı sil.");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SetupCamera();
            BuildSphere();
            BuildUIDocument();
            BuildCube();
            BuildEventSystem();

            if (EditorSceneManager.SaveScene(scene, ScenePath)) Debug.Log($"[JamDemo] Empty sahnesi kuruldu: {ScenePath}");
            else Debug.LogError($"[JamDemo] Sahne kaydedilemedi: {ScenePath}");
        }

        static void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("[JamDemo] Varsayılan Main Camera bulunamadı.");
                return;
            }
            cam.transform.SetPositionAndRotation(new Vector3(-2.1f, 2.76f, 6.21f), Quaternion.Euler(21.715f, 0f, 0f));
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.white;
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 1000f;
            cam.depth = -1f;
            if (!cam.TryGetComponent<PhysicsRaycaster>(out _)) cam.gameObject.AddComponent<PhysicsRaycaster>();
        }

        static void BuildSphere()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Sphere";
            go.transform.position = ReadSphereStartPosition();

            var animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = Load<RuntimeAnimatorController>(ControllerPath);
            animator.avatar = null;
            animator.applyRootMotion = false;
            animator.updateMode = AnimatorUpdateMode.Normal;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            var source = go.AddComponent<AudioSource>();
            var footstep = go.AddComponent<FootstepAudio>();
            var so = new SerializedObject(footstep);
            so.FindProperty("audioSource").objectReferenceValue = source;
            var clips = so.FindProperty("clips");
            var clip = Load<AudioClip>(FootstepPath);
            clips.arraySize = clip != null ? 1 : 0;
            if (clip != null) clips.GetArrayElementAtIndex(0).objectReferenceValue = clip;
            so.FindProperty("volume").floatValue = 0.8f;
            so.FindProperty("minWeight").floatValue = 0.5f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Sphere.anim'deki position eğrisinin ilk karesi; okunamazsa sabit değer.
        static Vector3 ReadSphereStartPosition()
        {
            var clip = Load<AnimationClip>(AnimPath);
            if (clip != null)
            {
                float x = float.NaN, y = float.NaN, z = float.NaN;
                foreach (var binding in AnimationUtility.GetCurveBindings(clip))
                {
                    if (binding.path != "" || binding.type != typeof(Transform)) continue;
                    var curve = AnimationUtility.GetEditorCurve(clip, binding);
                    if (curve == null || curve.length == 0) continue;
                    float v = curve.keys[0].value;
                    if (binding.propertyName == "m_LocalPosition.x") x = v;
                    else if (binding.propertyName == "m_LocalPosition.y") y = v;
                    else if (binding.propertyName == "m_LocalPosition.z") z = v;
                }
                if (!float.IsNaN(x) && !float.IsNaN(y) && !float.IsNaN(z)) return new Vector3(x, y, z);
            }
            Debug.LogWarning($"[JamDemo] {AnimPath} içinde position eğrisi okunamadı; {FallbackSpherePosition} kullanıldı.");
            return FallbackSpherePosition;
        }

        static void BuildUIDocument()
        {
            var go = new GameObject("UIDocument");
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = Load<PanelSettings>(PanelSettingsPath);
            doc.visualTreeAsset = Load<VisualTreeAsset>(UxmlPath);
        }

        static void BuildCube()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Cube";
            go.transform.SetPositionAndRotation(new Vector3(-1.5251f, 0f, 14.18179f), Quaternion.identity);
            go.transform.localScale = Vector3.one;

            var mat = Load<Material>(HitFlashMatPath);
            if (mat != null) go.GetComponent<MeshRenderer>().sharedMaterial = mat;

            go.AddComponent<EmptyTarget>();
            var flash = go.AddComponent<HitFlash>();
            var so = new SerializedObject(flash);
            so.FindProperty("duration").floatValue = 0.15f;
            so.FindProperty("flashOnClick").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void BuildEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) Debug.LogWarning($"[JamDemo] Asset yüklenemedi, eksik yol: {path}");
            return asset;
        }
    }
}
