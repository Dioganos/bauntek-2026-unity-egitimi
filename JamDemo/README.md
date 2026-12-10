# Jam Demo

Game jam dersi için Unity 6.3 demo projesi. Unity 6000.3.28f1, URP 17.3, Input System, UI Toolkit, DOTween.

Proje `00_Menu` ile açılır. Her demo sahnesinde **ESC** (gamepad: Select) menüye döner.

## Sahneler (`Assets/JamDemo/Scenes`)

| Sahne | Ne gösterir | Tuşlar |
|---|---|---|
| `00_Menu` | UI Toolkit menü (UXML + USS, hover/focus transition) | Mouse / klavye / gamepad |
| `01_ComponentMantigi` | `PlayerMover`, `Health`, `DamageOnTouch`, `Door`, `PressurePlate`, `Collectible`, `ScoreCounter`. Plaka → kapı ve coin → skor bağlantısı Inspector'da `UnityEvent`. `Enemy` prefab + `Enemy_Fast_Red` prefab variant | WASD / ok / sol çubuk: hareket |
| `02_UIToolkit` | `Hud.uxml` + `Hud.uss`: can barı, skor, toast, duraklatma menüsü. Flexbox, USS class, `:hover`, transition. Sağ altta runtime data binding paneli: Label'ların `text`'i UXML'de `HudData` asset'ine bağlı (`Health`, `Score`; To Target). Kod Label'a değil kaynağa yazar | H: hasar, K: puan (bağlı Score da güncellenir), P (Start): duraklat |
| `03_DOTween` | Ease karşılaştırması, punch/shake/renk flash, `Sequence` sandık, UI Toolkit + `DOTween.To`, `SetLink` | Space: ease yarışı, 1-3: juice, 4: sandık, 5: UI tween, 6: SetLink, tıkla: küp/sandık |
| `04_Shader` | El yazımı URP HLSL: Dissolve, Fresnel, Scrolling UV, Vertex Wave, Hit Flash, Water (vertex dalgası, kayan iki prosedürel normal, Scene Depth ile kıyı köpüğü, Fresnel). Yanında aynı Dissolve'un Shader Graph sürümü. Su için kamerada Depth Texture açık. Arka sırada: aynı Vertex Wave material'li ikinci bayrak (64×32 ızgara 2145 verts, 1×1 ızgara 4 verts) ve "Transparent sorting" vakası (dönen saydam cam kutu + içinde iki saydam küre; öne geçen küre camın üstüne çizilir). Üç saydam obje ayrı shader varyantı: Frame Debugger'da ayrı draw call | D: dissolve oynat, A: otomatik, tıkla: hit flash, S: iç kürelere Sorting Priority -1 ver / geri al |
| `05_PostProcess` | Global Volume (Bloom, Vignette, Color Adjustments, Tonemapping, Film Grain, Chromatic Aberration) + mavi Local Volume (Blend Distance 3) | WASD: hareket, 1-6: override aç/kapa, 0: Global Volume, H: kırmızı vignette darbesi (DOTween) |
| `06_JuiceAcKapa` | Aynı oyun juice'suz ve juice'lu: tween, kamera sarsıntısı, hit flash, Particle System, post-process | Tıkla: topla, J: hepsi aç/kapa, 1-5: katmanlar tek tek |
| `07_Animasyon` | Keyframe: kodla üretilmiş AnimationClip ile dönen küp (Animator Controller). Animation Event: çekiç klibinin vuruş karesi `HammerImpact.OnHammerHit`'i çağırır (ses, parçacık, DOTween kamera sarsıntısı) | Space: çekiç vur, A: otomatik vuruş |
| `08_Karakter` | Kenney karakterleri Humanoid (Avatar); Idle/Walk/Run ayrı FBX'lerden iki farklı gövdeye uygulanır (Retargeting). Köpek Generic, kendi klipleri. Walk/Run klibinde ModelImporter ile adım Animation Event'i (`FootstepAudio.Footstep`). İnsansıların controller'ında `Speed` (float) + `Locomotion` 1D Blend Tree (Idle 0, Walk, Run 1); `LocomotionBlend` değeri `SetFloat` damping'iyle yumuşak sürer. Direct modda aynı Speed'e en yakın klip `Animator.Play` ile anında oynar (kopuk geçiş). Karışımda adım sesi yalnız ağırlığı 0.5'in üstündeki klipten çalar. Köpek yalnız 1/2/3 ile state geçişi yapar | 1: Idle, 2: Walk, 3: Run (hedef Speed), W/S veya Yukarı/Aşağı ok: Speed'i kademeli değiştir, B: Blend Tree / Direct |

## DOTween

DOTween 1.3.045 (ücretsiz sürüm, dotween.demigiant.com) kurulu: `Assets/Plugins/Demigiant/DOTween`.
- Ayarlar: `Assets/Resources/DOTweenSettings.asset`. Modüller: UI, UI Toolkit, Physics, Physics2D, Sprite, Audio.
- Modüller `DOTween.Modules` asmdef'inde; demo kodu `Assets/JamDemo/DOTweenDemos` (`JamDemo.DOTweenDemos` asmdef).
- Kurulum batchmode'da `Jam Demo/DOTween Kurulumu (Setup)` ile yapıldı. Sürüm yükseltirsen önce Utility Panel'deki "Setup DOTween..." adımını, sonra `Jam Demo/Sahneleri Oluştur`'u çalıştır.

## Menü komutları
- `Jam Demo/Sahneleri Oluştur`: tüm sahneleri, materyalleri, prefab'ları, Volume Profile'ları sıfırdan üretir ve Build Settings'e ekler. `Scenes` ve `Generated` klasörlerini siler.
- `Jam Demo/Build/Windows`, `Jam Demo/Build/Web`
- `Jam Demo/Shader Graph Örneklerini İçe Aktar`: Shader Graph "Feature Examples" → `Assets/Samples`

## CLI (`cli/`)

PowerShell'den proje kökünde çalıştır. Unity yolu varsayılan olarak Hub kurulumu; başka yerdeyse `$env:UNITY_EXE` ayarla. Loglar `Logs/` altına yazılır.

```powershell
./cli/generate-scenes.ps1   # sahneleri üret        -> Logs/cli-generate-scenes.log
./cli/build-windows.ps1     # Builds/Windows/JamDemo.exe -> Logs/cli-build-windows.log
./cli/build-web.ps1         # Builds/Web            -> Logs/cli-build-web.log
./cli/run-tests.ps1         # EditMode testleri     -> Logs/cli-run-tests.log, Logs/test-results.xml
```

Altta çalışan komut:

```powershell
Unity.exe -batchmode -quit -projectPath . -executeMethod JamDemo.EditorTools.BuildScript.BuildWindows -logFile Logs/build.log
Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/test-results.xml -logFile Logs/tests.log
```

Script çalışmazsa: `Set-ExecutionPolicy -Scope Process Bypass`. Editör açıkken CLI aynı projeyi açamaz; önce editörü kapat.

## Klasörler
- `Assets/JamDemo/Runtime`: component'ler (`JamDemo.Runtime` asmdef)
- `Assets/JamDemo/Editor`: `SceneBuilder`, `BuildScript`, `SampleImporter`
- `Assets/JamDemo/Shaders`: HLSL shader'lar; `ShaderGraph/Dissolve_SG.shadergraph`
- `Assets/JamDemo/UI`: UXML, USS, tema, `HudData.asset` (data binding kaynağı; `Hud.uxml` GUID ile bağlı, silme)
- `Assets/JamDemo/Tests/EditMode`: `HealthTests`, `AnimationEventTests` (event'in hedef metodu var mı; önce Sahneleri Oluştur), `HudBindingTests` (UXML'de binding tanımı, `HudData` bildirimi), `BlendTreeTests` (`Humanoid.controller`'da `Speed` ve 3 motion'lı 1D Blend Tree; önce Sahneleri Oluştur)
- `Assets/JamDemo/ThirdParty`: Kenney Animated Characters (Protagonists), Cube Pets, Impact Sounds. Hepsi CC0, lisans dosyası klasörde. Import ayarlarını (Humanoid/Generic, klipler, adım event'leri) `Sahneleri Oluştur` yazar
- `Assets/JamDemo/Generated`: üretilen materyal, prefab, profil, doku (elle düzenleme)
