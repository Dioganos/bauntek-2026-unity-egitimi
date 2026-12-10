using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace JamDemo.EditorTools
{
    public static partial class SceneBuilder
    {
        const string AnimDir = GenDir + "/Animations";
        const string ThirdPartyDir = Root + "/ThirdParty";
        const string CharacterDir = ThirdPartyDir + "/KenneyAnimatedCharacters";
        const string PetDir = ThirdPartyDir + "/KenneyCubePets";
        const string SoundDir = ThirdPartyDir + "/KenneyImpactSounds";

        public const string HammerStrikeClipPath = AnimDir + "/Hammer_Strike.anim";
        public const string WalkFbxPath = CharacterDir + "/Animations/walk.fbx";
        const string LocomotionState = "Locomotion";
        const string LocomotionSpeedParameter = "Speed";
        const float HammerImpactTime = 0.5f;

        // ======================= 07_Animasyon =======================

        static string BuildAnimationScene(bool dotween)
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(0.3f, 2.6f, -7.5f), new Vector3(11f, 0f, 0f), true);
            CreateSun();
            CreateSystems();

            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(2f, 1f, 1.4f), LitMat("Ground_Dark", new Color(0.18f, 0.19f, 0.22f)));
            var pedestalMat = LitMat("Pedestal", new Color(0.3f, 0.31f, 0.35f));

            // --- (a) Keyframe: kodla üretilmiş klip, Animator Controller'a bağlı.
            var keyframeRoot = Group("Keyframe");
            keyframeRoot.position = new Vector3(-2.6f, 0f, 0f);
            Prim(PrimitiveType.Cylinder, "Pedestal", keyframeRoot, new Vector3(0f, 0.2f, 0f), new Vector3(1.4f, 0.2f, 1.4f), pedestalMat);
            var cube = Prim(PrimitiveType.Cube, "SpinCube", keyframeRoot, new Vector3(0f, 1.3f, 0f), Vector3.one * 1.1f,
                LitMat("Keyframe_Cube", new Color(0.3f, 0.65f, 1f), 0.6f));
            var spinClip = CreateSpinClip();
            var spinController = AnimatorController.CreateAnimatorControllerAtPathWithClip($"{AnimDir}/Cube_Spin.controller", spinClip);
            cube.AddComponent<Animator>().runtimeAnimatorController = spinController;
            Label3D("Keyframe", keyframeRoot, new Vector3(0f, 0.75f, -1.1f), 0.34f);

            // --- (b) Animation Event: çekiç vuruş karesinde HammerImpact.OnHammerHit çağrılır.
            var eventRoot = Group("AnimationEvent");
            eventRoot.position = new Vector3(1.2f, 0f, 0f);
            var anvilMat = LitMat("Anvil", new Color(0.22f, 0.23f, 0.27f), 0.7f);
            Prim(PrimitiveType.Cube, "Anvil_Base", eventRoot, new Vector3(0f, 0.3f, 0f), new Vector3(0.9f, 0.6f, 0.7f), anvilMat);
            Prim(PrimitiveType.Cube, "Anvil_Top", eventRoot, new Vector3(0f, 0.75f, 0f), new Vector3(1.5f, 0.3f, 0.8f), anvilMat);
            var particleMat = ShaderMat("Particle_Additive", "JamDemo/ParticleAdditive");
            var burst = CreateBurstParticles(eventRoot, particleMat);
            burst.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            var hammer = BuildHammer(eventRoot, new Vector3(2.0f, 1.25f, 0f));
            Label3D("Animation Event", eventRoot, new Vector3(0f, 0.3f, -0.8f), 0.34f);

            var hitClip = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundDir + "/impactMetal_heavy_000.ogg");
            if (hitClip == null) throw new InvalidOperationException("Çekiç sesi bulunamadı: " + SoundDir);
            var audio = hammer.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            var impact = hammer.AddComponent<HammerImpact>();
            Set(impact, "audioSource", audio);
            Set(impact, "hitClip", hitClip);
            Set(impact, "burst", burst);

            if (dotween)
            {
                var punch = AddTween(cam.gameObject, "CameraPunch");
                var shake = (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), punch, "Shake");
                UnityEventTools.AddPersistentListener(impact.onImpact, shake);
            }
            else
            {
                var shake = cam.gameObject.AddComponent<CameraShake>();
                UnityEventTools.AddFloatPersistentListener(impact.onImpact, shake.AddTrauma, 0.45f);
            }

            var ui = Group("UI");
            var overlay = CreateOverlay(ui, "07 · Animasyon", "Space: çekiç vur\nA: otomatik vuruş\nESC: menü");
            var trigger = hammer.AddComponent<AnimatorKeyTrigger>();
            Set(trigger, "animator", hammer.GetComponent<Animator>());
            Set(trigger, "overlay", overlay);

            return SaveScene(scene, "07_Animasyon");
        }

        static AnimationClip CreateSpinClip()
        {
            var clip = new AnimationClip { name = "Cube_Spin", frameRate = 30f };
            // Rotation Y: 0 → 180 → 360, doğrusal; Position Y: hafif zıplama. Animation penceresinde keyframe olarak görünür.
            SetCurve(clip, "", typeof(Transform), "localEulerAnglesRaw.x", Linear((0f, 0f), (2f, 0f)));
            SetCurve(clip, "", typeof(Transform), "localEulerAnglesRaw.y", Linear((0f, 0f), (1f, 180f), (2f, 360f)));
            SetCurve(clip, "", typeof(Transform), "localEulerAnglesRaw.z", Linear((0f, 0f), (2f, 0f)));
            SetCurve(clip, "", typeof(Transform), "m_LocalPosition.x", Linear((0f, 0f), (2f, 0f)));
            SetCurve(clip, "", typeof(Transform), "m_LocalPosition.y", Smooth((0f, 1.3f), (0.5f, 1.65f), (1f, 1.3f), (1.5f, 1.65f), (2f, 1.3f)));
            SetCurve(clip, "", typeof(Transform), "m_LocalPosition.z", Linear((0f, 0f), (2f, 0f)));
            SetLoop(clip, true);
            AssetDatabase.CreateAsset(clip, $"{AnimDir}/{clip.name}.anim");
            return clip;
        }

        static GameObject BuildHammer(Transform parent, Vector3 pivotLocal)
        {
            // Kök = menteşe noktası. Sap -X yönünde uzanır; Z ekseninde dönünce baş örse iner.
            var hammer = new GameObject("Hammer");
            hammer.transform.SetParent(parent, false);
            hammer.transform.localPosition = pivotLocal;
            var wood = LitMat("Hammer_Handle", new Color(0.55f, 0.35f, 0.18f));
            var steel = LitMat("Hammer_Head", new Color(0.6f, 0.62f, 0.68f), 0.8f);
            var handle = Prim(PrimitiveType.Cylinder, "Handle", hammer.transform, new Vector3(-1f, 0f, 0f), new Vector3(0.12f, 1f, 0.12f), wood, collider: false);
            handle.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Prim(PrimitiveType.Cube, "Head", hammer.transform, new Vector3(-2f, 0f, 0f), new Vector3(0.42f, 0.7f, 0.42f), steel, collider: false);

            var idleClip = new AnimationClip { name = "Hammer_Idle", frameRate = 30f };
            SetHammerRotation(idleClip, Smooth((0f, -20f), (1f, -20f)));
            SetLoop(idleClip, true);
            AssetDatabase.CreateAsset(idleClip, $"{AnimDir}/{idleClip.name}.anim");

            // Kaldır (yavaş) → vur (hızlı, doğrusal giriş) → sek → dinlen.
            var strikeClip = new AnimationClip { name = "Hammer_Strike", frameRate = 30f };
            var curve = Smooth((0f, -20f), (0.35f, -80f), (HammerImpactTime, 0f), (0.6f, -12f), (0.85f, -20f));
            int impactKey = 2;
            AnimationUtility.SetKeyBroken(curve, impactKey, true);
            AnimationUtility.SetKeyLeftTangentMode(curve, impactKey, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(curve, impactKey, AnimationUtility.TangentMode.Linear);
            SetHammerRotation(strikeClip, curve);
            AnimationUtility.SetAnimationEvents(strikeClip, new[]
            {
                new AnimationEvent { time = HammerImpactTime, functionName = HammerImpact.EventFunction }
            });
            AssetDatabase.CreateAsset(strikeClip, HammerStrikeClipPath);

            var controller = AnimatorController.CreateAnimatorControllerAtPath($"{AnimDir}/Hammer.controller");
            controller.AddParameter("Strike", AnimatorControllerParameterType.Trigger);
            var machine = controller.layers[0].stateMachine;
            var idle = machine.AddState("Idle", new Vector3(300f, 60f, 0f));
            idle.motion = idleClip;
            var strike = machine.AddState("Strike", new Vector3(300f, 160f, 0f));
            strike.motion = strikeClip;
            machine.defaultState = idle;

            var toStrike = idle.AddTransition(strike);
            toStrike.AddCondition(AnimatorConditionMode.If, 0f, "Strike");
            toStrike.hasExitTime = false;
            toStrike.duration = 0.05f;
            var toIdle = strike.AddTransition(idle);
            toIdle.hasExitTime = true;
            toIdle.exitTime = 1f;
            toIdle.duration = 0.1f;

            var animator = hammer.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            hammer.transform.localRotation = Quaternion.Euler(0f, 0f, -20f);
            return hammer;
        }

        static void SetHammerRotation(AnimationClip clip, AnimationCurve z)
        {
            float end = z.keys[z.length - 1].time;
            SetCurve(clip, "", typeof(Transform), "localEulerAnglesRaw.x", Linear((0f, 0f), (end, 0f)));
            SetCurve(clip, "", typeof(Transform), "localEulerAnglesRaw.y", Linear((0f, 0f), (end, 0f)));
            SetCurve(clip, "", typeof(Transform), "localEulerAnglesRaw.z", z);
        }

        // ---------- Klip yardımcıları ----------

        static void SetCurve(AnimationClip clip, string path, Type type, string property, AnimationCurve curve)
        {
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, type, property), curve);
        }

        static AnimationCurve Linear(params (float time, float value)[] keys) => Curve(AnimationUtility.TangentMode.Linear, keys);

        static AnimationCurve Smooth(params (float time, float value)[] keys) => Curve(AnimationUtility.TangentMode.ClampedAuto, keys);

        static AnimationCurve Curve(AnimationUtility.TangentMode mode, (float time, float value)[] keys)
        {
            var curve = new AnimationCurve(keys.Select(k => new Keyframe(k.time, k.value)).ToArray());
            for (int i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, mode);
                AnimationUtility.SetKeyRightTangentMode(curve, i, mode);
            }
            return curve;
        }

        static void SetLoop(AnimationClip clip, bool loop)
        {
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        // ======================= 08_Karakter =======================

        static string BuildCharacterScene()
        {
            var scene = NewScene();
            var assets = ConfigureCharacterImports();

            CreateCamera(new Vector3(0f, 1.7f, -6.2f), new Vector3(9f, 0f, 0f), true);
            CreateSun();
            var systems = CreateSystems();

            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(2f, 1f, 1.4f), LitMat("Character_Ground", new Color(0.26f, 0.3f, 0.28f)));

            float walkSpeed = WalkThreshold(assets.walk, assets.run);
            var humanoidController = CreateLocomotionController("Humanoid", walkSpeed, assets.idle, assets.walk, assets.run);
            var dogController = CreateStateController("Dog_Generic", assets.dogIdle, assets.dogWalk, assets.dogRun);

            var footsteps = new[] { 0, 1, 2, 3, 4 }
                .Select(i => AssetDatabase.LoadAssetAtPath<AudioClip>($"{SoundDir}/footstep_concrete_{i:000}.ogg"))
                .Where(c => c != null).Cast<Object>().ToArray();

            var actors = Group("Characters");
            var medium = SpawnCharacter(actors, assets.medium, "Character_Medium", new Vector3(-2.3f, 0f, 0f), 1.8f,
                TextureMat("Skin_Skater", assets.mediumSkin), humanoidController);
            AddFootsteps(medium, footsteps, 0.8f);
            var large = SpawnCharacter(actors, assets.large, "Character_Large", new Vector3(0f, 0f, 0f), 2.05f,
                TextureMat("Skin_Criminal", assets.largeSkin), humanoidController);
            AddFootsteps(large, footsteps, 0.35f);
            var dog = SpawnCharacter(actors, assets.dog, "Dog", new Vector3(2.4f, 0f, 0f), 1.0f,
                TextureMat("CubePets_Colormap", assets.dogTexture), dogController);

            var labels = Group("Labels");
            Label3D("Humanoid\nAvatar", labels, new Vector3(-2.3f, 2.3f, 0f), 0.3f);
            Label3D("Humanoid\nRetargeting", labels, new Vector3(0f, 2.55f, 0f), 0.3f);
            Label3D("Generic", labels, new Vector3(2.4f, 1.35f, 0f), 0.3f);

            var ui = Group("UI");
            var overlay = CreateOverlay(ui, "08 · Karakter (Rig)", "1 Idle   2 Walk   3 Run\nW/S, Yukarı/Aşağı: Speed\nB: Blend Tree / Direct\nESC: menü");
            // İnsansılar: Speed + Locomotion Blend Tree. Köpek (Generic): eskisi gibi 1/2/3 ile state geçişi.
            var blend = systems.AddComponent<LocomotionBlend>();
            Set(blend, "animators", new Object[] { medium.GetComponent<Animator>(), large.GetComponent<Animator>() });
            Set(blend, "walkSpeed", walkSpeed);
            Set(blend, "overlay", overlay);
            var keys = systems.AddComponent<AnimatorStateKeys>();
            Set(keys, "animators", new Object[] { dog.GetComponent<Animator>() });

            return SaveScene(scene, "08_Karakter");
        }

        static Material TextureMat(string name, Texture2D texture)
        {
            return ShaderMat(name, "Universal Render Pipeline/Lit", m =>
            {
                m.SetTexture("_BaseMap", texture);
                m.SetFloat("_Smoothness", 0.15f);
            });
        }

        static GameObject SpawnCharacter(Transform parent, GameObject model, string name, Vector3 position, float height, Material material, RuntimeAnimatorController controller)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model, parent);
            go.name = name;
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // kameraya dönük

            var renderers = go.GetComponentsInChildren<Renderer>();
            foreach (var r in renderers) r.sharedMaterials = Enumerable.Repeat(material, r.sharedMaterials.Length).ToArray();

            // Paket ölçeği değişken; boyu hedefe getir ve ayakları zemine oturt.
            var bounds = RendererBounds(renderers);
            if (bounds.size.y > 0.0001f) go.transform.localScale *= height / bounds.size.y;
            bounds = RendererBounds(renderers);
            go.transform.position += Vector3.up * (0f - bounds.min.y);

            var animator = go.GetComponent<Animator>();
            if (animator == null) animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            return go;
        }

        static Bounds RendererBounds(Renderer[] renderers)
        {
            var bounds = renderers[0].bounds;
            foreach (var r in renderers) bounds.Encapsulate(r.bounds);
            return bounds;
        }

        static void AddFootsteps(GameObject character, Object[] clips, float volume)
        {
            var audio = character.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            var steps = character.AddComponent<FootstepAudio>();
            Set(steps, "audioSource", audio);
            Set(steps, "clips", clips);
            Set(steps, "volume", volume);
        }

        static AnimatorController CreateStateController(string name, params AnimationClip[] clips)
        {
            var controller = AnimatorController.CreateAnimatorControllerAtPath($"{AnimDir}/{name}.controller");
            var machine = controller.layers[0].stateMachine;
            string[] states = { "Idle", "Walk", "Run" };
            for (int i = 0; i < clips.Length; i++)
            {
                var state = machine.AddState(states[i], new Vector3(300f, 60f + i * 80f, 0f));
                state.motion = clips[i];
                if (i == 0) machine.defaultState = state;
            }
            return controller;
        }

        /// <summary>
        /// Speed (float) parametresi + "Locomotion" 1D Blend Tree (Idle 0, Walk walkSpeed, Run 1) varsayılan state.
        /// Yanında Idle/Walk/Run tekil state'ler: B tuşundaki "Direct" mod Animator.Play ile bunlara atlar.
        /// </summary>
        static AnimatorController CreateLocomotionController(string name, float walkSpeed, AnimationClip idle, AnimationClip walk, AnimationClip run)
        {
            var controller = AnimatorController.CreateAnimatorControllerAtPath($"{AnimDir}/{name}.controller");
            controller.AddParameter(LocomotionSpeedParameter, AnimatorControllerParameterType.Float);

            var locomotion = controller.CreateBlendTreeInController(LocomotionState, out var tree, 0);
            tree.name = LocomotionState;
            tree.blendType = BlendTreeType.Simple1D;
            tree.blendParameter = LocomotionSpeedParameter;
            tree.useAutomaticThresholds = false;
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, walkSpeed);
            tree.AddChild(run, 1f);

            var machine = controller.layers[0].stateMachine;
            machine.defaultState = locomotion;
            SetStatePosition(machine, locomotion, new Vector3(300f, 60f, 0f));
            string[] states = { "Idle", "Walk", "Run" };
            var clips = new[] { idle, walk, run };
            for (int i = 0; i < clips.Length; i++)
            {
                var state = machine.AddState(states[i], new Vector3(560f, 60f + i * 80f, 0f));
                state.motion = clips[i];
            }
            return controller;
        }

        static void SetStatePosition(AnimatorStateMachine machine, AnimatorState state, Vector3 position)
        {
            var children = machine.states;
            for (int i = 0; i < children.Length; i++)
                if (children[i].state == state) children[i].position = position;
            machine.states = children;
        }

        /// <summary>
        /// Walk eşiği = Walk hızı / Run hızı (Compute Thresholds → Speed mantığı, 0..1'e normalize).
        /// Klipler yerinde (in-place) ise hız ölçülemez; 0.5'e düşer.
        /// </summary>
        static float WalkThreshold(AnimationClip walk, AnimationClip run)
        {
            float walkSpeed = new Vector2(walk.averageSpeed.x, walk.averageSpeed.z).magnitude;
            float runSpeed = new Vector2(run.averageSpeed.x, run.averageSpeed.z).magnitude;
            float threshold = 0.5f;
            if (runSpeed > 0.05f && walkSpeed > 0.01f)
            {
                float ratio = walkSpeed / runSpeed;
                if (ratio > 0.2f && ratio < 0.8f) threshold = (float)Math.Round(ratio, 2);
            }
            Debug.Log($"[JamDemo] Blend Tree: Walk {walkSpeed:0.00} m/s, Run {runSpeed:0.00} m/s → eşikler 0 / {threshold:0.00} / 1");
            return threshold;
        }

        // ---------- Model import ayarları (Humanoid / Generic) ----------

        struct CharacterAssets
        {
            public GameObject medium, large, dog;
            public Texture2D mediumSkin, largeSkin, dogTexture;
            public AnimationClip idle, walk, run, dogIdle, dogWalk, dogRun;
        }

        static CharacterAssets ConfigureCharacterImports()
        {
            string mediumPath = CharacterDir + "/Models/character-medium.fbx";
            string largePath = CharacterDir + "/Models/character-large.fbx";
            string idlePath = CharacterDir + "/Animations/idle.fbx";
            string runPath = CharacterDir + "/Animations/run.fbx";
            string dogPath = PetDir + "/Models/animal-dog.fbx";

            // Karakter modelleri: Humanoid, kendi Avatar'ı. Animasyon klipleri ayrı FBX'lerden gelir (retargeting).
            SetupRig(mediumPath, ModelImporterAnimationType.Human, false);
            SetupRig(largePath, ModelImporterAnimationType.Human, false);
            foreach (var path in new[] { idlePath, WalkFbxPath, runPath })
                SetupRig(path, ModelImporterAnimationType.Human, true);
            SetupClips(idlePath, new[] { ("Idle", "Idle") }, null);
            SetupClips(WalkFbxPath, new[] { ("Walk", "Walk") }, null);
            SetupClips(runPath, new[] { ("Run", "Run") }, null);

            // Hayvan: insansı iskelet değil, Generic. Klipler kendi modelinde.
            SetupRig(dogPath, ModelImporterAnimationType.Generic, true);
            SetupClips(dogPath, new[] { ("idle", "Idle"), ("walk", "Walk"), ("run", "Run") }, null);

            var medium = Load<GameObject>(mediumPath);

            // Adım event'leri: ayak kemiğinin en alçak olduğu an = yere basma. ModelImporter klip ayarına yazılır.
            var walkSteps = FindFootContacts(medium, Clip(WalkFbxPath, "Walk"));
            SetupClips(WalkFbxPath, new[] { ("Walk", "Walk") }, walkSteps);
            var runSteps = FindFootContacts(medium, Clip(runPath, "Run"));
            SetupClips(runPath, new[] { ("Run", "Run") }, runSteps);
            Debug.Log($"[JamDemo] Adım event'leri (normalize): Walk {string.Join(", ", walkSteps.Select(t => t.ToString("0.00")))}  Run {string.Join(", ", runSteps.Select(t => t.ToString("0.00")))}");

            return new CharacterAssets
            {
                medium = medium,
                large = Load<GameObject>(largePath),
                dog = Load<GameObject>(dogPath),
                mediumSkin = Load<Texture2D>(CharacterDir + "/Skins/skater-masculine.png"),
                largeSkin = Load<Texture2D>(CharacterDir + "/Skins/criminal-masculine.png"),
                dogTexture = Load<Texture2D>(PetDir + "/Models/Textures/colormap.png"),
                idle = Clip(idlePath, "Idle"),
                walk = Clip(WalkFbxPath, "Walk"),
                run = Clip(runPath, "Run"),
                dogIdle = Clip(dogPath, "Idle"),
                dogWalk = Clip(dogPath, "Walk"),
                dogRun = Clip(dogPath, "Run"),
            };
        }

        static T Load<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null) throw new InvalidOperationException($"Asset bulunamadı: {path}");
            return asset;
        }

        static AnimationClip Clip(string path, string name)
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .FirstOrDefault(c => c.name == name);
            if (clip == null) throw new InvalidOperationException($"{path}: '{name}' klibi yok");
            return clip;
        }

        static ModelImporter ModelImporterAt(string path)
        {
            if (AssetImporter.GetAtPath(path) is ModelImporter importer) return importer;
            throw new InvalidOperationException($"Model bulunamadı: {path}");
        }

        static void SetupRig(string path, ModelImporterAnimationType type, bool importAnimation)
        {
            var importer = ModelImporterAt(path);
            importer.animationType = type;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = importAnimation;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();

            if (importer.animationType == ModelImporterAnimationType.Human)
            {
                var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                if (avatar == null || !avatar.isValid || !avatar.isHuman)
                    throw new InvalidOperationException($"Humanoid Avatar oluşturulamadı: {path}");
            }
        }

        /// <summary>FBX take'lerinden yalnız istenenleri alır, yeniden adlandırır, loop açar ve event ekler.</summary>
        static void SetupClips(string path, (string take, string name)[] wanted, float[] footsteps)
        {
            var importer = ModelImporterAt(path);
            var result = new List<ModelImporterClipAnimation>();
            foreach (var clip in importer.defaultClipAnimations)
            {
                // Kenney take adları "Root|Walk" biçiminde; son parçaya bak.
                string take = clip.takeName.Substring(clip.takeName.LastIndexOf('|') + 1);
                var match = wanted.FirstOrDefault(w => string.Equals(w.take, take, StringComparison.OrdinalIgnoreCase));
                if (match.name == null) continue;
                clip.name = match.name;
                clip.loopTime = true;
                clip.events = footsteps == null
                    ? Array.Empty<AnimationEvent>()
                    : footsteps.Select(t => new AnimationEvent { time = t, functionName = FootstepAudio.EventFunction }).ToArray();
                result.Add(clip);
            }
            if (result.Count != wanted.Length)
                throw new InvalidOperationException($"{path}: beklenen klipler bulunamadı ({string.Join(", ", importer.defaultClipAnimations.Select(c => c.takeName))})");
            importer.clipAnimations = result.ToArray();
            importer.SaveAndReimport();
        }

        /// <summary>Klibi Humanoid modele örnekler; her ayağın en alçak olduğu normalize zamanı döner.</summary>
        static float[] FindFootContacts(GameObject model, AnimationClip clip)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
            try
            {
                var animator = go.GetComponent<Animator>();
                var left = animator != null ? animator.GetBoneTransform(HumanBodyBones.LeftFoot) : null;
                var right = animator != null ? animator.GetBoneTransform(HumanBodyBones.RightFoot) : null;
                if (left == null || right == null) return new[] { 0f, 0.5f };

                var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
                const int samples = 120;
                float leftBest = float.MinValue, rightBest = float.MinValue, leftWorst = float.MaxValue;
                float leftTime = 0f, rightTime = 0.5f;
                for (int i = 0; i < samples; i++)
                {
                    float t = i / (float)samples;
                    clip.SampleAnimation(go, t * clip.length);
                    // Topuk vuruşu: ayağın kalçaya göre en önde olduğu an (model ileri yönü +Z).
                    float hipZ = go.transform.InverseTransformPoint(hips.position).z;
                    float l = go.transform.InverseTransformPoint(left.position).z - hipZ;
                    float r = go.transform.InverseTransformPoint(right.position).z - hipZ;
                    leftWorst = Mathf.Min(leftWorst, l);
                    if (l > leftBest) { leftBest = l; leftTime = t; }
                    if (r > rightBest) { rightBest = r; rightTime = t; }
                }
                // Örnekleme işe yaramadıysa (ayak hiç oynamadı) klasik yarım döngü varsayımı.
                if (leftBest - leftWorst < 0.001f) return new[] { 0f, 0.5f };
                return new[] { leftTime, rightTime }.OrderBy(t => t).ToArray();
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
