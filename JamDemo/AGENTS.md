# AGENTS.md: Jam Demo (Unity)

AI kod asistanları için proje kuralları. Kısa tut, burada yazanı uygula.

## Ortam
- Unity 6.3 (6000.3.28f1), URP 17.3, Forward+.
- Input System 1.x: Active Input Handling = **Input System**. Eski `Input.GetKey` / `Input.GetAxis` çalışmaz.
- UI: **UI Toolkit** (UXML + USS + `UIDocument`). uGUI Canvas yeni ekranda kullanma.
- Tween: **DOTween** 1.3.045, `Assets/Plugins/Demigiant/DOTween`. Modüller `DOTween.Modules` asmdef'inde; tween kodu `Assets/JamDemo/DOTweenDemos`.
- Test: Unity Test Framework, EditMode testleri `Assets/JamDemo/Tests/EditMode`.

## Klasörler
- `Assets/JamDemo/Runtime`: oyun kodu (asmdef: `JamDemo.Runtime`).
- `Assets/JamDemo/Editor`: editör araçları, sahne üretici, build script.
- `Assets/JamDemo/Shaders`: el yazımı URP HLSL.
- `Assets/JamDemo/Generated`, `Assets/JamDemo/Scenes`: üretici çıktısı. Elle düzenleme; `Jam Demo/Sahneleri Oluştur` Generated'ı siler ve yeniden kurar; Scenes'te yalnız kendi 00–08 sahnelerini yeniden yazar, başka dosyaya dokunmaz.
- `Library/`, `Temp/`, `Packages/` içindeki paket dosyaları: dokunma.

## Kod kuralları
- Küçük, tek sorumluluklu component. Bir script bir iş: `Health`, `DamageOnTouch`, `Door`.
- Component'ler arası bağlantı: `[SerializeField]` referans ya da `UnityEvent`. `Find*` ve string ile obje arama yok.
- Alanlar `[SerializeField] private`; dışarı yalnız gereken property/metot açılır.
- `Update` içinde `GetComponent`, `new`, LINQ yok. Referansı `Awake`'te al.
- Input: `InputActionReference` ya da `InputSystem.actions`. Doğrudan cihaz okuma yalnız debug tuşları için.
- Tween'lere `SetLink(gameObject)` ekle; obje yok olunca tween de ölsün.
- Shader: `Shader "JamDemo/..."`, `CBUFFER_START(UnityPerMaterial)` (SRP Batcher), `ShadowCaster` + `DepthOnly` + `DepthNormals` pass'leri olsun.

## Unity 6'da eskimiş / değişmiş API
| Eski | Yeni |
|---|---|
| `FindObjectOfType<T>()` | `FindFirstObjectByType<T>()` / `FindAnyObjectByType<T>()` |
| `FindObjectsOfType<T>()` | `FindObjectsByType<T>(FindObjectsSortMode.None)` |
| `Rigidbody.velocity` / `drag` / `angularDrag` | `linearVelocity` / `linearDamping` / `angularDamping` |
| `PhysicMaterial` | `PhysicsMaterial` |
| `Input.GetKey`, `Input.GetAxis` | Input System (`Keyboard.current`, `InputAction`) |
| `UnityCG.cginc`, `CGPROGRAM` | `Core.hlsl`, `HLSLPROGRAM` |
| Built-in `Standard` shader | `Universal Render Pipeline/Lit` |
| `ScriptableRenderPass.Execute` + `cmd.Blit` | `RecordRenderGraph` + `Blitter` |
| `RenderTargetHandle` | `RTHandle` |

## Doğrulama
- Derleme: `Logs/*.log` içinde `error CS` olmamalı.
- Test: `cli/run-tests.ps1`.
- Sahne değişikliği: `cli/generate-scenes.ps1`, sonra editörde gözle bak.
