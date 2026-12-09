# CLAUDE.md: Jam Demo (Unity)

Kurallar `AGENTS.md` içinde; önce onu oku. Burada yalnız Claude Code'a özel notlar var.

## Kısa özet
- Unity 6.3 + URP 17.3 + Input System + UI Toolkit + DOTween.
- Küçük component, `[SerializeField]` referans, `UnityEvent` ile bağlantı.
- Eskimiş API kullanma: `FindObjectOfType`, `Rigidbody.velocity`, `Input.GetKey`, `CGPROGRAM`.

## Çalışma şekli
- Unity editörünü yalnız batchmode'da çalıştır: `cli/*.ps1` scriptleri. Aynı anda tek Unity süreci.
- Sahneleri elle düzenleme; üretici kodu değiştir (`Assets/JamDemo/Editor/SceneBuilder*.cs`) ve `cli/generate-scenes.ps1` çalıştır.
- Değişiklikten sonra: derleme logunda `error CS` ara, `cli/run-tests.ps1` koş.
- Paket ekleme/güncelleme kullanıcı onayı ister. `Packages/manifest.json` dışında paket dosyasına dokunma.
- `.meta` dosyalarını silme; GUID kaybı referansları koparır.

## Unity MCP
- Proje Unity MCP paketi olmadan gelir; derste canlı kurulur. Kurulunca sahne/Inspector işleri için onu tercih et.
