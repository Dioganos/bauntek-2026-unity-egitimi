# BAUNTEK Oyun Geliştirme Kampı 2026

Bu repo, 12-13 Aralık 2026'da Balıkesir Teknokent'te düzenlenen BAUNTEK Oyun Geliştirme Kampı'nın Unity ve yapay zekâ eğitim materyallerini içerir. Eğitmen Emircan'dır; Elbruz Nart Şuruh ve Hüseyin Güneş katkı vermiştir. Kampın game jam teslim tarihi 22 Aralık'tır.

## İçerik

- **JamDemo:** Unity 6000.3.28f1 ve URP ile hazırlanmış demo projesi. Sahneler: `00_Menu` — ana menü; `01_ComponentMantigi` — component ve UnityEvent; `02_UIToolkit` — HUD ve menüler; `03_DOTween` — tween ve juice; `04_Shader` — URP shader'ları ve su; `05_PostProcess` — Volume efektleri; `06_JuiceAcKapa` — juice karşılaştırması; `07_Animasyon` — keyframe ve Animation Event; `08_Karakter` — Humanoid retargeting ve karakter animasyonu. Tüm tuşlar için [JamDemo/README.md](JamDemo/README.md) dosyasına bakın.
- **sunum:** Ders sunumu [`sunum/jam-dersi.html`](sunum/jam-dersi.html) dosyasındadır. Slayt metinleri `sunum/icerik/` altında tutulur; sunum `node sunum/build.mjs` ile yeniden üretilebilir.

## Nasıl kullanılır?

Repoyu Git ile indirin:

```bash
git clone https://github.com/Dioganos/bauntek-2026-unity-egitimi.git
```

Git kullanmıyorsanız GitHub'da **Code > Download ZIP** yolunu izleyip ZIP dosyasını çıkarın.

Unity Hub'da **Add > Add project from disk** ile `JamDemo` klasörünü seçin ve Unity `6000.3.28f1` ya da başka bir `6000.3.x` sürümüyle açın. Paketler içe aktarılırken ilk açılış birkaç dakika sürebilir. Proje `00_Menu` sahnesiyle başlar.

Sunumu kullanmak için `sunum/jam-dersi.html` dosyasını tarayıcıda açın. Kısayollar: **←/→** slayt değiştirir, **P** konuşmacı penceresini açar, **E** ek slaytları gösterir, **H** yardımı açar.

## Lisans

Bu repodaki kod eğitim amacıyla serbestçe kullanılabilir. Kenney karakter ve ses varlıkları CC0'dır. DOTween, Demigiant'ın kendi lisansı ile sunulur. Sunumdaki üçüncü taraf görseller kaynak gösterilerek eğitim amacıyla kullanılmıştır ve kendi sahiplerine aittir.
