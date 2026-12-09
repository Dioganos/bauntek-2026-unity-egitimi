using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace JamDemo.EditorTools
{
    public static partial class SceneBuilder
    {
        // ======================= 00_Menu =======================

        static string BuildMenuScene()
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(0f, 1f, -10f), Vector3.zero, false);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.07f, 0.08f, 0.11f);

            var ui = Group("UI");
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UiDir + "/Menu.uxml");
            var doc = CreateDocument("Menu", ui, tree, 0);
            var menu = doc.gameObject.AddComponent<MenuController>();

            (string scene, string label)[] entries =
            {
                ("01_ComponentMantigi", "01  Component Mantığı"),
                ("02_UIToolkit", "02  UI Toolkit"),
                ("03_DOTween", "03  DOTween"),
                ("04_Shader", "04  Shader"),
                ("05_PostProcess", "05  Post-Process"),
                ("06_JuiceAcKapa", "06  Juice Aç / Kapa"),
                ("07_Animasyon", "07  Animasyon"),
                ("08_Karakter", "08  Karakter (Rig)"),
            };
            var so = new SerializedObject(menu);
            var array = so.FindProperty("entries");
            array.arraySize = entries.Length;
            for (int i = 0; i < entries.Length; i++)
            {
                var element = array.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("sceneName").stringValue = entries[i].scene;
                element.FindPropertyRelative("label").stringValue = entries[i].label;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveScene(scene, "00_Menu");
        }

        // ======================= 01_ComponentMantigi =======================

        static string BuildComponentScene()
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(0f, 13f, -19f), new Vector3(52f, 0f, 0f), true);
            CreateSun();
            var systems = CreateSystems();

            var groundMat = LitMat("Ground", new Color(0.32f, 0.36f, 0.33f));
            var wallMat = LitMat("Wall", new Color(0.55f, 0.55f, 0.6f));
            var playerMat = LitMat("Player", new Color(0.2f, 0.5f, 1f), 0.5f);
            var darkMat = LitMat("Dark", new Color(0.08f, 0.08f, 0.1f));
            var spikeMat = LitMat("Spike", new Color(0.85f, 0.15f, 0.15f), 0.6f);
            var doorMat = LitMat("Door", new Color(0.55f, 0.35f, 0.2f));
            var plateMat = LitMat("Plate", new Color(1f, 0.8f, 0.2f), 0.4f, new Color(0.4f, 0.3f, 0.05f));
            var coinMat = LitMat("Coin", new Color(1f, 0.82f, 0.25f), 0.8f, new Color(0.6f, 0.45f, 0.05f));
            var enemyMat = LitMat("Enemy", new Color(0.55f, 0.3f, 0.75f));
            var enemyRedMat = LitMat("Enemy_Red", new Color(0.95f, 0.15f, 0.2f), 0.5f);

            // --- Environment
            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(3f, 1f, 3f), groundMat);
            var walls = Group("Walls", env);
            Prim(PrimitiveType.Cube, "Wall_North", walls, new Vector3(0f, 1.25f, 15f), new Vector3(30f, 2.5f, 0.5f), wallMat);
            Prim(PrimitiveType.Cube, "Wall_South", walls, new Vector3(0f, 1.25f, -15f), new Vector3(30f, 2.5f, 0.5f), wallMat);
            Prim(PrimitiveType.Cube, "Wall_East", walls, new Vector3(15f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 30f), wallMat);
            Prim(PrimitiveType.Cube, "Wall_West", walls, new Vector3(-15f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 30f), wallMat);
            Prim(PrimitiveType.Cube, "Wall_Inner_Left", walls, new Vector3(-8.25f, 1.25f, 6f), new Vector3(13.5f, 2.5f, 0.5f), wallMat);
            Prim(PrimitiveType.Cube, "Wall_Inner_Right", walls, new Vector3(8.25f, 1.25f, 6f), new Vector3(13.5f, 2.5f, 0.5f), wallMat);

            // --- Gameplay sistemleri
            var scoreGo = new GameObject("ScoreCounter");
            scoreGo.transform.SetParent(systems.transform, false);
            var score = scoreGo.AddComponent<ScoreCounter>();

            // --- Player
            var spawn = new GameObject("PlayerSpawn").transform;
            spawn.position = new Vector3(0f, 1f, -10f);
            var player = CreatePlayer(null, spawn.position, playerMat, darkMat);
            var health = player.AddComponent<Health>();
            var respawn = player.AddComponent<Respawn>();
            Set(respawn, "spawnPoint", spawn);
            Set(respawn, "health", health);
            UnityEventTools.AddPersistentListener(health.onDied, respawn.DoRespawn);

            var follow = cam.gameObject.AddComponent<CameraFollow>();
            Set(follow, "target", player.transform);
            Set(follow, "offset", new Vector3(0f, 13f, -9f));
            cam.transform.position = spawn.position + new Vector3(0f, 13f, -9f);

            // --- Hazards: diken
            var hazards = Group("Hazards");
            CreateSpikes("Spikes_A", hazards, new Vector3(-6f, 0f, -4f), spikeMat, darkMat);
            CreateSpikes("Spikes_B", hazards, new Vector3(-6f, 0f, 0f), spikeMat, darkMat);
            Label3D("DamageOnTouch", hazards, new Vector3(-6f, 1.6f, -2f), 0.45f);

            // --- Enemies: prefab + prefab variant
            var enemies = Group("Enemies");
            var (enemyPrefab, fastPrefab) = BuildEnemyPrefabs(enemyMat, enemyRedMat, darkMat);
            var enemy = (GameObject)PrefabUtility.InstantiatePrefab(enemyPrefab, enemies);
            enemy.transform.position = new Vector3(-4f, 1f, -8f);
            Set(enemy.GetComponent<EnemyPatrol>(), "patrolOffset", new Vector3(8f, 0f, 0f));
            var fast = (GameObject)PrefabUtility.InstantiatePrefab(fastPrefab, enemies);
            fast.transform.position = new Vector3(-12f, 1f, 3f);
            Set(fast.GetComponent<EnemyPatrol>(), "patrolOffset", new Vector3(10f, 0f, 0f));
            Label3D("Prefab", enemies, new Vector3(-4f, 2.6f, -8f), 0.4f);
            Label3D("Prefab Variant", enemies, new Vector3(-7f, 2.6f, 3f), 0.4f);

            // --- Puzzle: basınç plakası UnityEvent ile kapıyı açar
            var puzzle = Group("Puzzle");
            var door = CreateDoor(puzzle, new Vector3(0f, 0f, 6f), doorMat);
            var plate = CreatePressurePlate(puzzle, new Vector3(6f, 0f, -2f), plateMat, darkMat);
            UnityEventTools.AddPersistentListener(plate.onPressed, door.Open);
            UnityEventTools.AddPersistentListener(plate.onReleased, door.Close);
            Label3D("PressurePlate\nonPressed → Door.Open()", puzzle, new Vector3(6f, 1.4f, -2f), 0.35f);

            // --- Collectibles: UnityEvent ile ScoreCounter.Add(1)
            var collectibles = Group("Collectibles");
            Vector3[] coinPositions =
            {
                new Vector3(3f, 1f, -6f), new Vector3(-1f, 1f, -4f), new Vector3(9f, 1f, -9f),
                new Vector3(-4f, 1f, 10f), new Vector3(0f, 1f, 11f), new Vector3(4f, 1f, 10f),
            };
            for (int i = 0; i < coinPositions.Length; i++)
            {
                var coin = Prim(PrimitiveType.Cylinder, $"Coin_{i + 1:00}", collectibles, coinPositions[i], new Vector3(0.8f, 0.06f, 0.8f), coinMat);
                coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                var col = coin.GetComponent<Collider>();
                Object.DestroyImmediate(col);
                var sphere = coin.AddComponent<SphereCollider>();
                sphere.isTrigger = true;
                AddKinematicBody(coin);
                var collectible = coin.AddComponent<Collectible>();
                UnityEventTools.AddIntPersistentListener(collectible.onCollected, score.Add, 1);
                var spinner = coin.AddComponent<Spinner>();
                Set(spinner, "degreesPerSecond", new Vector3(0f, 180f, 0f));
            }

            // --- UI
            var ui = Group("UI");
            CreateOverlay(ui, "01 · Component Mantığı", "WASD / Sol çubuk: hareket\nESC: menü");
            var hudDoc = CreateDocument("StatusHud", ui, null, 5);
            var hud = hudDoc.gameObject.AddComponent<StatusHud>();
            Set(hud, "health", health);
            Set(hud, "score", score);
            Set(hud, "styleSheet", overlayStyle);

            return SaveScene(scene, "01_ComponentMantigi");
        }

        static void AddKinematicBody(GameObject go)
        {
            var body = go.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        static void CreateSpikes(string name, Transform parent, Vector3 position, Material spikeMat, Material baseMat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(2.4f, 1f, 2.4f);
            trigger.center = new Vector3(0f, 0.5f, 0f);
            AddKinematicBody(root);
            var damage = root.AddComponent<DamageOnTouch>();
            Set(damage, "damage", 25);

            Prim(PrimitiveType.Cube, "Base", root.transform, new Vector3(0f, 0.05f, 0f), new Vector3(2.4f, 0.1f, 2.4f), baseMat, collider: false);
            int index = 0;
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    var spike = Prim(PrimitiveType.Cube, $"Spike_{++index:00}", root.transform, new Vector3(x * 0.75f, 0.3f, z * 0.75f), Vector3.one * 0.38f, spikeMat, collider: false);
                    spike.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                }
            }
        }

        static (GameObject enemy, GameObject fast) BuildEnemyPrefabs(Material enemyMat, Material redMat, Material visorMat)
        {
            var go = Prim(PrimitiveType.Capsule, "Enemy", null, Vector3.zero, Vector3.one, enemyMat);
            go.GetComponent<CapsuleCollider>().isTrigger = true;
            AddKinematicBody(go);
            go.AddComponent<EnemyPatrol>();
            var damage = go.AddComponent<DamageOnTouch>();
            Set(damage, "damage", 10);
            Prim(PrimitiveType.Cube, "Visor", go.transform, new Vector3(0f, 0.45f, 0.4f), new Vector3(0.7f, 0.18f, 0.25f), visorMat, collider: false);
            var basePrefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/Enemy.prefab");
            Object.DestroyImmediate(go);

            // Variant: temel prefab'ın örneği üzerinde değişiklik yapıp ayrı asset olarak kaydet.
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
            instance.name = "Enemy_Fast_Red";
            instance.transform.localScale = Vector3.one * 0.8f;
            instance.GetComponent<Renderer>().sharedMaterial = redMat;
            Set(instance.GetComponent<EnemyPatrol>(), "speed", 5f);
            Set(instance.GetComponent<DamageOnTouch>(), "damage", 20);
            var variant = PrefabUtility.SaveAsPrefabAsset(instance, $"{PrefabDir}/Enemy_Fast_Red.prefab");
            Object.DestroyImmediate(instance);
            return (basePrefab, variant);
        }

        static Door CreateDoor(Transform parent, Vector3 position, Material doorMat)
        {
            var root = new GameObject("Door");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            var panel = Prim(PrimitiveType.Cube, "DoorPanel", root.transform, new Vector3(0f, 1.25f, 0f), new Vector3(3f, 2.5f, 0.4f), doorMat);
            var door = root.AddComponent<Door>();
            Set(door, "panel", panel.transform);
            Set(door, "openOffset", new Vector3(0f, 2.6f, 0f));
            return door;
        }

        static PressurePlate CreatePressurePlate(Transform parent, Vector3 position, Material topMat, Material baseMat)
        {
            var root = new GameObject("PressurePlate");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            var trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(2f, 1f, 2f);
            trigger.center = new Vector3(0f, 0.5f, 0f);
            AddKinematicBody(root);
            Prim(PrimitiveType.Cube, "PlateBase", root.transform, new Vector3(0f, 0.05f, 0f), new Vector3(2.2f, 0.1f, 2.2f), baseMat, collider: false);
            var top = Prim(PrimitiveType.Cube, "PlateTop", root.transform, new Vector3(0f, 0.14f, 0f), new Vector3(1.8f, 0.1f, 1.8f), topMat, collider: false);
            var plate = root.AddComponent<PressurePlate>();
            Set(plate, "plateVisual", top.transform);
            return plate;
        }

        // ======================= 02_UIToolkit =======================

        static string BuildUIToolkitScene()
        {
            var scene = NewScene();
            CreateCamera(new Vector3(0f, 1.6f, -7f), new Vector3(8f, 0f, 0f), true);
            CreateSun();
            var systems = CreateSystems();

            var showcase = Group("Showcase");
            Color[] colors = { new Color(1f, 0.4f, 0.3f), new Color(0.3f, 0.8f, 0.5f), new Color(0.3f, 0.6f, 1f) };
            for (int i = 0; i < colors.Length; i++)
            {
                var cube = Prim(PrimitiveType.Cube, $"Cube_{i + 1:00}", showcase, new Vector3((i - 1) * 2.4f, 1f, 0f), Vector3.one * 1.2f,
                    LitMat($"Showcase_{i + 1:00}", colors[i], 0.6f));
                var spinner = cube.AddComponent<Spinner>();
                Set(spinner, "degreesPerSecond", new Vector3(20f + i * 15f, 45f, 0f));
                Set(spinner, "space", Space.Self);
            }
            Prim(PrimitiveType.Plane, "Ground", showcase, Vector3.zero, Vector3.one, LitMat("Ground_Dark", new Color(0.18f, 0.19f, 0.22f)));

            var stats = new GameObject("PlayerStats");
            var health = stats.AddComponent<Health>();
            Set(health, "invulnerableTime", 0f);
            var score = stats.AddComponent<ScoreCounter>();

            var ui = Group("UI");
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UiDir + "/Hud.uxml");
            var doc = CreateDocument("HUD", ui, tree, 0);
            var hud = doc.gameObject.AddComponent<HudController>();
            Set(hud, "health", health);
            Set(hud, "score", score);
            // Hud.uxml bu asset'e GUID ile bağlı; Generated dışında durur, üretimde silinmez.
            var hudData = AssetDatabase.LoadAssetAtPath<HudData>(UiDir + "/HudData.asset");
            if (hudData == null) throw new System.InvalidOperationException($"{UiDir}/HudData.asset bulunamadı");
            Set(hud, "data", hudData);

            var keys = systems.AddComponent<HudDebugKeys>();
            Set(keys, "health", health);
            Set(keys, "score", score);
            Set(keys, "hud", hud);

            return SaveScene(scene, "02_UIToolkit");
        }

        // ======================= 03_DOTween =======================

        static string BuildDOTweenScene(bool dotween)
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(1f, 10f, -12f), new Vector3(42f, 0f, 0f), true);
            cam.gameObject.AddComponent<ClickRaycaster>();
            CreateSun();
            CreateSystems();

            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, new Vector3(1f, 0f, 2f), new Vector3(2.6f, 1f, 1.8f), LitMat("Ground_Dark", new Color(0.18f, 0.19f, 0.22f)));

            var ui = Group("UI");
            string hints = "Space: ease yarışı\n1 DOPunchScale   2 DOShakePosition   3 DOColor\n4 Sequence (sandık)   5 DOTween.To (UI)   6 SetLink\nTıkla: küp / sandık   ESC: menü";
            var overlay = CreateOverlay(ui, "03 · DOTween", hints);
            if (!dotween) Set(overlay, "status", "DOTween yok: kur, DOTweenDemos~ → DOTweenDemos, Jam Demo > Sahneleri Oluştur");

            // --- (a) Ease karşılaştırması
            var race = Group("EaseRace");
            race.position = new Vector3(-4f, 0f, 9f);
            string[] eases = { "Linear", "InOutQuad", "OutBack", "OutElastic", "OutBounce" };
            Color[] laneColors =
            {
                new Color(0.9f, 0.9f, 0.9f), new Color(0.3f, 0.7f, 1f), new Color(0.3f, 0.9f, 0.5f),
                new Color(1f, 0.6f, 0.2f), new Color(0.95f, 0.35f, 0.5f)
            };
            var trackMat = LitMat("Track", new Color(0.1f, 0.1f, 0.12f));
            var finishMat = LitMat("Finish", new Color(1f, 1f, 1f), 0.2f, new Color(0.6f, 0.6f, 0.6f));
            var lanes = new Object[eases.Length];
            for (int i = 0; i < eases.Length; i++)
            {
                var lane = Group($"Lane_{eases[i]}", race);
                lane.localPosition = new Vector3(0f, 0f, -i * 1.5f);
                Prim(PrimitiveType.Cube, "Track", lane, new Vector3(4f, 0.02f, 0f), new Vector3(9.2f, 0.04f, 0.8f), trackMat, collider: false);
                Prim(PrimitiveType.Cube, "Finish", lane, new Vector3(8.6f, 0.05f, 0f), new Vector3(0.1f, 0.06f, 0.8f), finishMat, collider: false);
                var cube = Prim(PrimitiveType.Cube, "Cube", lane, new Vector3(0f, 0.35f, 0f), Vector3.one * 0.6f, LitMat($"Ease_{eases[i]}", laneColors[i], 0.5f));
                Label3D(eases[i], cube.transform, new Vector3(0f, 1.1f, 0f), 0.3f);
                if (dotween)
                {
                    var easeLane = AddTween(cube, "EaseLane");
                    SetEnumByName(easeLane, "ease", eases[i]);
                    Set(easeLane, "distance", 8f);
                    lanes[i] = easeLane;
                }
            }
            if (dotween)
            {
                var easeRace = AddTween(race.gameObject, "EaseRace");
                Set(easeRace, "lanes", lanes);
            }

            // --- (b) Juice örnekleri
            var juice = Group("JuiceExamples");
            juice.position = new Vector3(0f, 0f, -2f);
            var juiceMat = LitMat("Juice_Cube", new Color(0.35f, 0.65f, 1f), 0.5f);
            (string name, string label, string effect, Key key, float x)[] targets =
            {
                ("PunchScale", "1 DOPunchScale", "PunchScale", Key.Digit1, -7f),
                ("ShakePosition", "2 DOShakePosition", "ShakePosition", Key.Digit2, -3.5f),
                ("ColorFlash", "3 DOColor", "ColorFlash", Key.Digit3, 0f),
            };
            foreach (var t in targets)
            {
                var cube = Prim(PrimitiveType.Cube, t.name, juice, new Vector3(t.x, 0.6f, 0f), Vector3.one * 1.2f, juiceMat);
                Label3D(t.label, juice, new Vector3(t.x, 2f, 0f), 0.32f);
                if (dotween)
                {
                    var target = AddTween(cube, "JuicyTarget");
                    SetEnumByName(target, "effect", t.effect);
                    Set(target, "key", t.key);
                }
            }

            // Sandık: Sequence
            var chest = Group("Chest", juice);
            chest.localPosition = new Vector3(4f, 0f, 0f);
            var wood = LitMat("Chest_Wood", new Color(0.55f, 0.33f, 0.16f));
            var gold = LitMat("Chest_Gold", new Color(1f, 0.8f, 0.3f), 0.8f, new Color(1.2f, 0.9f, 0.2f));
            Prim(PrimitiveType.Cube, "Body", chest, new Vector3(0f, 0.4f, 0f), new Vector3(1.4f, 0.8f, 1f), wood);
            var lidPivot = Group("LidPivot", chest);
            lidPivot.localPosition = new Vector3(0f, 0.8f, 0.5f);
            Prim(PrimitiveType.Cube, "Lid", lidPivot, new Vector3(0f, 0.12f, -0.5f), new Vector3(1.45f, 0.25f, 1.05f), wood, collider: false);
            Prim(PrimitiveType.Cube, "Latch", lidPivot, new Vector3(0f, 0f, -1.04f), new Vector3(0.25f, 0.3f, 0.06f), gold, collider: false);
            var reward = Prim(PrimitiveType.Sphere, "Reward", chest, new Vector3(0f, 0.5f, 0f), Vector3.one * 0.5f, gold, collider: false);
            Label3D("4 Sequence", juice, new Vector3(4f, 2f, 0f), 0.32f);
            if (dotween)
            {
                var sequence = AddTween(chest.gameObject, "ChestSequence");
                Set(sequence, "lidPivot", lidPivot);
                Set(sequence, "reward", reward.transform);
            }

            // --- (d) SetLink
            var link = Group("SetLinkSpawner", juice);
            link.localPosition = new Vector3(8f, 0f, 0f);
            Prim(PrimitiveType.Cylinder, "Pad", link, new Vector3(0f, 0.05f, 0f), new Vector3(2f, 0.05f, 2f), trackMat, collider: false);
            Label3D("6 SetLink", juice, new Vector3(8f, 2f, 0f), 0.32f);
            if (dotween)
            {
                var setLink = AddTween(link.gameObject, "SetLinkDemo");
                Set(setLink, "sphereMaterial", LitMat("Linked_Sphere", new Color(0.4f, 1f, 0.7f), 0.6f, new Color(0.1f, 0.5f, 0.3f)));
                Set(setLink, "overlay", overlay);
            }

            // --- (c) UI Toolkit + DOTween.To
            if (dotween)
            {
                var doc = CreateDocument("TweenPanel", ui, null, 5);
                var uiTween = AddTween(doc.gameObject, "UiToolkitTween");
                Set(uiTween, "styleSheet", overlayStyle);
            }

            return SaveScene(scene, "03_DOTween");
        }

        // ======================= 04_Shader =======================

        static string BuildShaderScene()
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(0f, 2.6f, -10.5f), new Vector3(9f, 0f, 0f), true);
            cam.gameObject.AddComponent<ClickRaycaster>();
            // Su shader'ı Scene Depth okur; URP Asset ayarından bağımsız olarak bu kamerada açık olsun.
            cam.GetUniversalAdditionalCameraData().requiresDepthOption = CameraOverrideOption.On;
            CreateSun();
            CreateSystems();

            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(2.5f, 1f, 1.5f), LitMat("Ground_Dark", new Color(0.18f, 0.19f, 0.22f)));
            BuildWaterPool(env, new Vector3(0f, 0f, -4.4f));
            var pedestalMat = LitMat("Pedestal", new Color(0.3f, 0.31f, 0.35f));

            var chevrons = CreateTexture("Chevrons", 128, (x, y) =>
            {
                int band = ((x + Mathf.Abs(y - 64)) / 16) % 2;
                return band == 0 ? new Color(0.1f, 0.85f, 1f) : new Color(0.05f, 0.08f, 0.15f);
            });
            var flagTex = CreateTexture("FlagStripes", 128, (x, y) =>
            {
                bool stripe = y > 48 && y < 80;
                return stripe ? new Color(1f, 0.95f, 0.85f) : new Color(0.85f, 0.12f, 0.15f);
            });

            var dissolveMat = ShaderMat("Dissolve", "JamDemo/Dissolve");
            var fresnelMat = ShaderMat("Fresnel", "JamDemo/Fresnel");
            var scrollMat = ShaderMat("ScrollUV", "JamDemo/ScrollUV", m =>
            {
                m.SetTexture("_BaseMap", chevrons);
                m.SetTextureScale("_BaseMap", new Vector2(2f, 2f));
                m.SetVector("_ScrollSpeed", new Vector4(0.6f, 0f, 0f, 0f));
                m.SetColor("_EmissionColor", new Color(0.6f, 0.6f, 0.6f));
            });
            var flagMat = ShaderMat("FlagWave", "JamDemo/FlagWave", m => m.SetTexture("_BaseMap", flagTex));
            var flashMat = ShaderMat("HitFlash", "JamDemo/HitFlash");

            var shaderGraph = AssetDatabase.LoadAssetAtPath<Shader>(ShaderGraphPath);
            bool graphOk = shaderGraph != null && !ShaderUtil.ShaderHasError(shaderGraph);
            Debug.Log(graphOk ? "[JamDemo] Dissolve Shader Graph kullanılabilir." : "[JamDemo] Dissolve Shader Graph yok ya da hatalı; sahneye eklenmedi.");

            var demos = Group("ShaderDemos");
            int count = graphOk ? 6 : 5;
            float spacing = 2.8f;
            int slot = 0;
            float NextX() => (slot++ - (count - 1) * 0.5f) * spacing;

            Transform Pedestal(string name, float x, string label)
            {
                var root = Group(name, demos);
                root.localPosition = new Vector3(x, 0f, 0f);
                Prim(PrimitiveType.Cylinder, "Pedestal", root, new Vector3(0f, 0.2f, 0f), new Vector3(1.4f, 0.2f, 1.4f), pedestalMat);
                Label3D(label, root, new Vector3(0f, 0.75f, -1.1f), 0.3f);
                return root;
            }

            var dissolveRoot = Pedestal("Dissolve", NextX(), "Dissolve");
            var dissolve = Prim(PrimitiveType.Sphere, "Sphere", dissolveRoot, new Vector3(0f, 1.5f, 0f), Vector3.one * 1.6f, dissolveMat);
            dissolve.AddComponent<DissolveDriver>();

            if (graphOk)
            {
                var graphMat = new Material(shaderGraph) { name = "Dissolve_SG" };
                SaveMaterial(graphMat);
                var graphRoot = Pedestal("Dissolve_ShaderGraph", NextX(), "Dissolve\n(Shader Graph)");
                var graphSphere = Prim(PrimitiveType.Sphere, "Sphere", graphRoot, new Vector3(0f, 1.5f, 0f), Vector3.one * 1.6f, graphMat);
                graphSphere.AddComponent<DissolveDriver>();
            }

            var fresnelRoot = Pedestal("Fresnel", NextX(), "Fresnel / Rim");
            Prim(PrimitiveType.Sphere, "Sphere", fresnelRoot, new Vector3(0f, 1.5f, 0f), Vector3.one * 1.6f, fresnelMat);

            var scrollRoot = Pedestal("ScrollUV", NextX(), "Scrolling UV");
            var scrollCube = Prim(PrimitiveType.Cube, "Cube", scrollRoot, new Vector3(0f, 1.4f, 0f), Vector3.one * 1.3f, scrollMat);
            scrollCube.transform.localRotation = Quaternion.Euler(0f, 30f, 0f);

            // Aynı material, iki farklı yoğunlukta mesh: vertex wave yalnız var olan vertex'leri oynatır.
            var denseFlag = CreateGridMesh("FlagGrid_64x32", FlagWidth, FlagHeight, 64, 32);
            var sparseFlag = CreateGridMesh("FlagGrid_1x1", FlagWidth, FlagHeight, 1, 1);
            float flagX = NextX();
            var flagRoot = Pedestal("FlagWave", flagX, "Vertex Wave");
            BuildFlag(flagRoot, flagMat, pedestalMat, denseFlag, 2.3f, 2.85f);
            Label3D($"{denseFlag.vertexCount} verts", flagRoot, new Vector3(0f, 3.1f, 0f), 0.25f);

            var sparseRoot = Group("FlagWave_LowVertex", demos);
            sparseRoot.localPosition = new Vector3(flagX, 0f, 3f);
            BuildFlag(sparseRoot, flagMat, pedestalMat, sparseFlag, 4f, 4.6f);
            Label3D($"{sparseFlag.vertexCount} verts", sparseRoot, new Vector3(0f, 4.85f, 0f), 0.25f);

            BuildTransparentSorting(demos, new Vector3(0f, 0f, 3f));

            var flashRoot = Pedestal("HitFlash", NextX(), "Hit Flash\n(tıkla)");
            var flashCube = Prim(PrimitiveType.Cube, "Cube", flashRoot, new Vector3(0f, 1.4f, 0f), Vector3.one * 1.3f, flashMat);
            flashCube.AddComponent<HitFlash>();
            var spin = flashCube.AddComponent<Spinner>();
            Set(spin, "degreesPerSecond", new Vector3(0f, 30f, 0f));

            var ui = Group("UI");
            CreateOverlay(ui, "04 · Shader (URP HLSL)", "D: dissolve oynat   A: otomatik\nTıkla: hit flash\nS: saydam sıralamayı düzelt (Sorting Priority)\nESC: menü");

            return SaveScene(scene, "04_Shader");
        }

        static void BuildWaterPool(Transform parent, Vector3 position)
        {
            const float width = 9f, depth = 3.2f, wallHeight = 0.5f, wall = 0.25f, waterLevel = 0.34f;
            var pool = Group("WaterPool", parent);
            pool.localPosition = position;

            var rimMat = LitMat("Pool_Rim", new Color(0.42f, 0.4f, 0.37f));
            var bedMat = LitMat("Pool_Bed", new Color(0.55f, 0.5f, 0.38f));
            var rockMat = LitMat("Pool_Rock", new Color(0.36f, 0.36f, 0.38f), 0.35f);

            Prim(PrimitiveType.Cube, "Bed", pool, new Vector3(0f, 0.01f, 0f), new Vector3(width, 0.02f, depth), bedMat, collider: false);
            float halfW = width * 0.5f + wall * 0.5f, halfD = depth * 0.5f + wall * 0.5f;
            Prim(PrimitiveType.Cube, "Wall_North", pool, new Vector3(0f, wallHeight * 0.5f, halfD), new Vector3(width + wall * 2f, wallHeight, wall), rimMat);
            Prim(PrimitiveType.Cube, "Wall_South", pool, new Vector3(0f, wallHeight * 0.5f, -halfD), new Vector3(width + wall * 2f, wallHeight, wall), rimMat);
            Prim(PrimitiveType.Cube, "Wall_East", pool, new Vector3(halfW, wallHeight * 0.5f, 0f), new Vector3(wall, wallHeight, depth), rimMat);
            Prim(PrimitiveType.Cube, "Wall_West", pool, new Vector3(-halfW, wallHeight * 0.5f, 0f), new Vector3(wall, wallHeight, depth), rimMat);

            // Su yüzeyini delen kaya ve küpler: Scene Depth farkı küçük olan yerde köpük çıkar.
            (PrimitiveType type, Vector3 pos, Vector3 scale, Vector3 euler)[] rocks =
            {
                (PrimitiveType.Sphere, new Vector3(-2.6f, 0.25f, 0.3f), new Vector3(0.9f, 0.6f, 0.8f), new Vector3(0f, 20f, 0f)),
                (PrimitiveType.Sphere, new Vector3(1.7f, 0.2f, -0.6f), new Vector3(0.7f, 0.55f, 0.6f), new Vector3(10f, 60f, 0f)),
                (PrimitiveType.Sphere, new Vector3(-0.9f, 0.12f, -0.7f), new Vector3(0.6f, 0.42f, 0.5f), Vector3.zero),
                (PrimitiveType.Cube, new Vector3(0.1f, 0.3f, 0.6f), Vector3.one * 0.6f, new Vector3(15f, 35f, 10f)),
                (PrimitiveType.Cube, new Vector3(3.1f, 0.25f, 0.4f), Vector3.one * 0.5f, new Vector3(0f, 20f, 30f)),
            };
            for (int i = 0; i < rocks.Length; i++)
            {
                var rock = Prim(rocks[i].type, $"Rock_{i + 1:00}", pool, rocks[i].pos, rocks[i].scale, rockMat, collider: false);
                rock.transform.localRotation = Quaternion.Euler(rocks[i].euler);
            }

            var waterMat = ShaderMat("Water", "JamDemo/Water");
            var water = new GameObject("Water");
            water.transform.SetParent(pool, false);
            water.transform.localPosition = new Vector3(0f, waterLevel, 0f);
            water.AddComponent<MeshFilter>().sharedMesh = CreateGridMesh("WaterGrid", width, depth, 90, 32);
            var waterRenderer = water.AddComponent<MeshRenderer>();
            waterRenderer.sharedMaterial = waterMat;
            waterRenderer.shadowCastingMode = ShadowCastingMode.Off;

            // Ön duvarın üstünde: arkadaki pedestal etiketleriyle çakışmasın.
            Label3D("Water", pool, new Vector3(0f, 0.8f, -halfD), 0.3f);
        }

        /// <summary>XZ düzleminde ortalanmış ızgara. Vertex dalgası için Plane primitive'inden daha sık.</summary>
        static Mesh CreateGridMesh(string name, float width, float depth, int segX, int segZ)
        {
            var vertices = new Vector3[(segX + 1) * (segZ + 1)];
            var uvs = new Vector2[vertices.Length];
            var normals = new Vector3[vertices.Length];
            for (int z = 0, i = 0; z <= segZ; z++)
            {
                for (int x = 0; x <= segX; x++, i++)
                {
                    float u = x / (float)segX, v = z / (float)segZ;
                    vertices[i] = new Vector3((u - 0.5f) * width, 0f, (v - 0.5f) * depth);
                    uvs[i] = new Vector2(u, v);
                    normals[i] = Vector3.up;
                }
            }
            var triangles = new int[segX * segZ * 6];
            for (int z = 0, t = 0; z < segZ; z++)
            {
                for (int x = 0; x < segX; x++)
                {
                    int a = z * (segX + 1) + x, b = a + segX + 1;
                    triangles[t++] = a; triangles[t++] = b; triangles[t++] = a + 1;
                    triangles[t++] = a + 1; triangles[t++] = b; triangles[t++] = b + 1;
                }
            }
            var mesh = new Mesh { name = name, vertices = vertices, uv = uvs, normals = normals, triangles = triangles };
            mesh.RecalculateBounds();
            // Dalga vertex'leri yukarı aşağı oynatır; culling kesmesin.
            var bounds = mesh.bounds;
            bounds.Expand(new Vector3(0f, 1f, 0f));
            mesh.bounds = bounds;
            AssetDatabase.CreateAsset(mesh, $"{MeshDir}/{name}.asset");
            return mesh;
        }

        const float FlagWidth = 1.8f, FlagHeight = 1.1f;

        /// <summary>Izgara mesh'li bayrak. clothY: kumaş merkezi, poleTop: direğin üst ucu (yerel Y).</summary>
        static void BuildFlag(Transform root, Material flagMat, Material poleMat, Mesh mesh, float clothY, float poleTop)
        {
            var cloth = new GameObject("Cloth");
            cloth.transform.SetParent(root, false);
            cloth.transform.localPosition = new Vector3(0f, clothY, 0f);
            // Izgara XZ düzleminde, normal +Y; -90° X ile kameraya döner. Dalga yerel Y'de (kumaşın normali).
            cloth.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            cloth.AddComponent<MeshFilter>().sharedMesh = mesh;
            cloth.AddComponent<MeshRenderer>().sharedMaterial = flagMat;

            // Shader uv.x = 0 kenarını sabit tutar; CreateGridMesh'te o kenar -X'te. Direği oraya koy.
            float poleX = -FlagWidth * 0.5f;
            float poleBottom = 0.2f;
            float halfLength = (poleTop - poleBottom) * 0.5f;
            Prim(PrimitiveType.Cylinder, "Pole", root, new Vector3(poleX, poleBottom + halfLength, 0f), new Vector3(0.08f, halfLength, 0.08f), poleMat, collider: false);
        }

        // ---- Saydam sıralama vakası (Frame Debugger demosu) ----

        static void BuildTransparentSorting(Transform parent, Vector3 position)
        {
            var root = Group("TransparentSorting", parent);
            root.localPosition = position;

            // Üç ayrı shader varyantı (Premultiply / Emission / düz): SRP Batcher birleştirmez,
            // Frame Debugger'da her biri ayrı draw call olarak görünür.
            var glassMat = TransparentMat("Transparent_Glass", new Color(0.25f, 0.65f, 1f, 0.45f), premultiply: true);
            var coreMat = TransparentMat("Transparent_Core", new Color(1f, 0.3f, 0.2f, 0.85f), emission: new Color(0.6f, 0.12f, 0.05f));
            var orbMat = TransparentMat("Transparent_Orb", new Color(1f, 0.85f, 0.2f, 0.85f));

            // Kutu döner; içteki küreler kutu merkezinin önüne geçince sıralama hatası görünür.
            var spinRoot = Group("Spin", root);
            spinRoot.localPosition = new Vector3(0f, 3.8f, 0f);
            var spinner = spinRoot.gameObject.AddComponent<Spinner>();
            Set(spinner, "degreesPerSecond", new Vector3(0f, 35f, 0f));
            Set(spinner, "space", Space.Self);

            var glass = Prim(PrimitiveType.Cube, "Glass", spinRoot, Vector3.zero, Vector3.one * 1.6f, glassMat, collider: false);
            var core = Prim(PrimitiveType.Sphere, "Core", spinRoot, new Vector3(0.42f, 0f, 0f), Vector3.one * 0.6f, coreMat, collider: false);
            var orb = Prim(PrimitiveType.Sphere, "Orb", spinRoot, new Vector3(-0.42f, 0f, 0f), Vector3.one * 0.6f, orbMat, collider: false);
            foreach (var go in new[] { glass, core, orb })
                go.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

            Label3D("Transparent sorting", root, new Vector3(0f, 5.3f, 0f), 0.3f);
            var status = Label3D("Sorting Priority 0", root, new Vector3(0f, 4.95f, 0f), 0.22f, new Color(1f, 0.85f, 0.4f));

            var demo = root.gameObject.AddComponent<TransparentSortingDemo>();
            Set(demo, "innerRenderers", new Object[] { core.GetComponent<Renderer>(), orb.GetComponent<Renderer>() });
            Set(demo, "statusLabel", status);
        }

        /// <summary>URP Lit, Surface Type = Transparent. Material Inspector'daki ayarların koddaki karşılığı.</summary>
        static Material TransparentMat(string name, Color color, bool premultiply = false, Color? emission = null)
        {
            var mat = LitMat(name, color, 0.8f, emission);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", premultiply ? 1f : 0f);
            mat.SetFloat("_SrcBlend", (float)(premultiply ? BlendMode.One : BlendMode.SrcAlpha));
            mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            mat.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.SetFloat("_QueueOffset", 0f);
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            if (premultiply) mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.SetShaderPassEnabled("DepthOnly", false);
            mat.SetShaderPassEnabled("ShadowCaster", false);
            mat.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // ======================= 05_PostProcess =======================

        static string BuildPostProcessScene(bool dotween)
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(0f, 9f, -16f), new Vector3(35f, 0f, 0f), true);
            CreateSun();
            var systems = CreateSystems();

            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(4f, 1f, 4f), LitMat("Ground", new Color(0.32f, 0.36f, 0.33f)));
            var columnMat = LitMat("Column", new Color(0.75f, 0.72f, 0.68f));
            Color[] glow = { new Color(4f, 1.2f, 0.3f), new Color(0.3f, 2.5f, 4f), new Color(3f, 0.4f, 3f), new Color(0.6f, 4f, 1f) };
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                var pos = new Vector3(Mathf.Cos(angle) * 7f - 3f, 0f, Mathf.Sin(angle) * 7f);
                Prim(PrimitiveType.Cylinder, $"Column_{i + 1:00}", env, pos + Vector3.up * 1.5f, new Vector3(0.8f, 1.5f, 0.8f), columnMat);
                var orbMat = LitMat($"Glow_{i % glow.Length:00}", glow[i % glow.Length] * 0.25f, 0.5f, glow[i % glow.Length]);
                Prim(PrimitiveType.Sphere, $"GlowOrb_{i + 1:00}", env, pos + Vector3.up * 3.6f, Vector3.one * 0.7f, orbMat, collider: false);
            }

            var player = CreatePlayer(null, new Vector3(-3f, 1f, -4f), LitMat("Player", new Color(0.2f, 0.5f, 1f), 0.5f), LitMat("Dark", new Color(0.08f, 0.08f, 0.1f)));
            var follow = cam.gameObject.AddComponent<CameraFollow>();
            Set(follow, "target", player.transform);
            Set(follow, "offset", new Vector3(0f, 9f, -12f));
            cam.transform.position = player.transform.position + new Vector3(0f, 9f, -12f);
            // Local Volume'lar kameraya göre değil oyuncuya göre harmanlansın.
            cam.GetUniversalAdditionalCameraData().volumeTrigger = player.transform;

            // --- Volume Profile'lar
            var globalProfile = CreateProfile("PostFX_Global", p =>
            {
                var bloom = p.Add<Bloom>();
                bloom.threshold.Override(1f);
                bloom.intensity.Override(1.4f);
                bloom.scatter.Override(0.7f);
                var vignette = p.Add<Vignette>();
                vignette.intensity.Override(0.32f);
                vignette.smoothness.Override(0.45f);
                var color = p.Add<ColorAdjustments>();
                color.postExposure.Override(0.3f);
                color.contrast.Override(12f);
                color.saturation.Override(15f);
                var tone = p.Add<Tonemapping>();
                tone.mode.Override(TonemappingMode.ACES);
                var grain = p.Add<FilmGrain>();
                grain.type.Override(FilmGrainLookup.Medium1);
                grain.intensity.Override(0.4f);
                var chroma = p.Add<ChromaticAberration>();
                chroma.intensity.Override(0.3f);
            });
            var coldProfile = CreateProfile("PostFX_ColdZone", p =>
            {
                var color = p.Add<ColorAdjustments>();
                color.colorFilter.Override(new Color(0.6f, 0.8f, 1.15f));
                color.saturation.Override(-30f);
                var balance = p.Add<WhiteBalance>();
                balance.temperature.Override(-70f);
            });
            var damageProfile = CreateProfile("PostFX_Damage", p =>
            {
                var vignette = p.Add<Vignette>();
                vignette.color.Override(new Color(0.9f, 0f, 0f));
                vignette.intensity.Override(0.55f);
                vignette.smoothness.Override(0.9f);
            });

            var volumes = Group("Volumes");
            var globalVolume = CreateVolume("Global Volume", volumes, globalProfile, true, 0f);

            var cold = CreateVolume("ColdZone (Local Volume)", volumes, coldProfile, false, 1f);
            cold.transform.position = new Vector3(10f, 1.5f, 0f);
            cold.blendDistance = 3f;
            var zone = cold.gameObject.AddComponent<BoxCollider>();
            zone.isTrigger = true;
            zone.size = new Vector3(8f, 3f, 8f);
            Prim(PrimitiveType.Cube, "ZoneFloor", env, new Vector3(10f, 0.01f, 0f), new Vector3(8f, 0.02f, 8f),
                LitMat("ColdZone_Floor", new Color(0.35f, 0.6f, 0.95f), 0.6f), collider: false);
            Label3D("Local Volume\nBlend Distance 3", env, new Vector3(10f, 1.2f, -4.6f), 0.35f);

            var damageVolume = CreateVolume("Damage Volume", volumes, damageProfile, true, 10f, 0f);

            // --- UI ve kontroller
            var ui = Group("UI");
            string hints = "WASD: hareket (mavi alana gir)\n1 Bloom   2 Vignette   3 Color Adjustments\n4 Tonemapping   5 Film Grain   6 Chromatic Aberration\n0: Global Volume aç/kapa"
                           + (dotween ? "\nH: hasar (vignette darbesi)" : string.Empty) + "\nESC: menü";
            var overlay = CreateOverlay(ui, "05 · Post-Process (Volume)", hints);

            var toggles = systems.AddComponent<PostFxToggles>();
            Set(toggles, "volume", globalVolume);
            Set(toggles, "overlay", overlay);

            if (dotween)
            {
                var pulse = AddTween(systems, "DamagePulse");
                Set(pulse, "damageVolume", damageVolume);
            }

            return SaveScene(scene, "05_PostProcess");
        }

        // ======================= 06_JuiceAcKapa =======================

        static string BuildJuiceScene(bool dotween)
        {
            var scene = NewScene();
            var cam = CreateCamera(new Vector3(0f, 11f, -10f), new Vector3(52f, 0f, 0f), false);
            var shake = cam.gameObject.AddComponent<CameraShake>();
            cam.gameObject.AddComponent<ClickRaycaster>();
            CreateSun();
            var systems = CreateSystems();

            var env = Group("Environment");
            Prim(PrimitiveType.Plane, "Ground", env, Vector3.zero, new Vector3(2f, 1f, 1.4f), LitMat("Juice_Ground", new Color(0.24f, 0.22f, 0.34f)));
            var borderMat = LitMat("Juice_Border", new Color(0.4f, 0.38f, 0.55f));
            Prim(PrimitiveType.Cube, "Border_North", env, new Vector3(0f, 0.25f, 6f), new Vector3(16f, 0.5f, 0.4f), borderMat);
            Prim(PrimitiveType.Cube, "Border_South", env, new Vector3(0f, 0.25f, -6f), new Vector3(16f, 0.5f, 0.4f), borderMat);
            Prim(PrimitiveType.Cube, "Border_East", env, new Vector3(8f, 0.25f, 0f), new Vector3(0.4f, 0.5f, 12f), borderMat);
            Prim(PrimitiveType.Cube, "Border_West", env, new Vector3(-8f, 0.25f, 0f), new Vector3(0.4f, 0.5f, 12f), borderMat);

            var juiceProfile = CreateProfile("PostFX_Juice", p =>
            {
                var bloom = p.Add<Bloom>();
                bloom.threshold.Override(0.9f);
                bloom.intensity.Override(1.6f);
                bloom.scatter.Override(0.7f);
                var vignette = p.Add<Vignette>();
                vignette.intensity.Override(0.35f);
                vignette.smoothness.Override(0.5f);
                var color = p.Add<ColorAdjustments>();
                color.saturation.Override(30f);
                color.contrast.Override(15f);
                var chroma = p.Add<ChromaticAberration>();
                chroma.intensity.Override(0.2f);
            });
            var volume = CreateVolume("Juice Volume", Group("Volumes"), juiceProfile, true, 0f);
            volume.enabled = false;

            // --- Parçacıklar
            var particleMat = ShaderMat("Particle_Additive", "JamDemo/ParticleAdditive");
            var effects = Group("Effects");
            var burst = CreateBurstParticles(effects, particleMat);
            var sparkles = CreateAmbientParticles(effects, particleMat);

            // --- Orb prefab
            var orbMat = ShaderMat("Juice_Orb", "JamDemo/HitFlash", m =>
            {
                m.SetColor("_BaseColor", new Color(1f, 0.72f, 0.2f));
                m.SetColor("_EmissionColor", new Color(0.9f, 0.5f, 0.05f));
            });
            var orbGo = Prim(PrimitiveType.Sphere, "Orb", null, Vector3.zero, Vector3.one * 0.9f, orbMat);
            var orbFlash = orbGo.AddComponent<HitFlash>();
            Set(orbFlash, "flashOnClick", false);
            Set(orbFlash, "duration", 0.12f);
            orbGo.AddComponent<JuiceOrb>();
            var orbPrefab = PrefabUtility.SaveAsPrefabAsset(orbGo, $"{PrefabDir}/JuiceOrb.prefab");
            Object.DestroyImmediate(orbGo);

            // --- Sistemler
            var scoreGo = new GameObject("ScoreCounter");
            scoreGo.transform.SetParent(systems.transform, false);
            var score = scoreGo.AddComponent<ScoreCounter>();

            var ui = Group("UI");
            var overlay = CreateOverlay(ui, "06 · Juice Aç / Kapa", "Tıkla: topla\nJ: juice hepsi aç/kapa\n1-5: katmanlar tek tek\nESC: menü");
            var hudDoc = CreateDocument("JuiceHud", ui, null, 5);
            var hud = hudDoc.gameObject.AddComponent<JuiceHud>();
            Set(hud, "score", score);
            Set(hud, "styleSheet", overlayStyle);

            var juiceGo = new GameObject("JuiceSettings");
            juiceGo.transform.SetParent(systems.transform, false);
            var settings = juiceGo.AddComponent<JuiceSettings>();
            Set(settings, "postVolume", volume);
            Set(settings, "targetCamera", cam);
            Set(settings, "ambientParticles", sparkles);
            Set(settings, "overlay", overlay);

            var spawnerGo = new GameObject("OrbSpawner");
            spawnerGo.transform.position = new Vector3(0f, 0.8f, 0f);
            var spawner = spawnerGo.AddComponent<JuiceSpawner>();
            Set(spawner, "orbPrefab", orbPrefab.GetComponent<JuiceOrb>());
            Set(spawner, "areaSize", new Vector2(13f, 9f));
            Set(spawner, "settings", settings);
            Set(spawner, "score", score);
            Set(spawner, "burst", burst);
            Set(spawner, "cameraShake", shake);

            if (dotween)
            {
                var layerGo = new GameObject("TweenLayer");
                layerGo.transform.SetParent(systems.transform, false);
                var layer = AddTween(layerGo, "JuiceTweenLayer");
                Set(layer, "settings", settings);
                Set(layer, "spawner", spawner);
                Set(layer, "hud", hud);
                Set(layer, "score", score);
            }

            return SaveScene(scene, "06_JuiceAcKapa");
        }

        static ParticleSystem CreateBurstParticles(Transform parent, Material material)
        {
            var go = new GameObject("CollectBurst");
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.85f, 0.3f), new Color(1f, 0.4f, 0.1f));
            main.gravityModifier = 1.2f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 300;

            var emission = ps.emission;
            emission.rateOverTime = 0f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return ps;
        }

        static ParticleSystem CreateAmbientParticles(Transform parent, Material material)
        {
            var go = new GameObject("AmbientSparkles");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2f, 3.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.4f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.6f, 0.9f, 1f), new Color(1f, 0.8f, 1f));
            main.gravityModifier = -0.05f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 18f;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(15f, 0.1f, 11f);

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);

            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
            return ps;
        }
    }
}
