# BÖLÜM: Kapanış

---
## Kapanış
tür: bölüm
süre: 1

- Son saatlerde yeni risk açmak yerine oyunu hedef platformda sağlamlaştıracağız.
- Hedef: çalışan build, okunur arayüz ve baştan sona denenmiş bir ana döngü.

**Konuşmacı notu:**
Kapanışı yeni teknik ekleme zamanı değil, ürünü teslim edilebilir hâle getirme turu olarak çerçevele. Ekibin son enerjisini özellik çoğaltmaya değil, build ve oynanış kanıtına ayırmasını vurgula.

---
## Bir sonraki adım: küçük bir dikey dilim
tür: anlatım
süre: 2

- Tek bir oynanış döngüsü seç.
- Bir HUD bilgisi ekle.
- Bir hareketi tween ile okunur kıl.
- Bir shader ile önemli durumu vurgula.
- Bir Volume profiliyle atmosfer kur.
- Build al, başkasına oynat, sonra genişlet.

**Terimler**
- **vertical slice** — oyunun temel oynanış, görsel, ses ve UI kalitesini küçük bir bölümde birlikte gösteren çalışır örnek.

**Konuşmacı notu:**
Kapanışı araç listesiyle değil, üretim sırasıyla yap. Öğrencilerden jam başlamadan önce hangi tek döngüyü kanıtlayacaklarını bir cümleyle yazmalarını iste. Son mesaj şu olsun: önce çalışan küçük dilim, sonra cila, sonra kapsam.

---
## Jam teknik kontrol paneli
tür: etkileşim
süre: 2

- Oynanabilir sahneler build profiline eklendi.
- Temiz açılıştan ana döngü sonuna kadar oynandı.
- Hedef platformda build alındı.
- UI farklı ekran oranlarında kontrol edildi.
- Efektler ve shader'lar build içinde görüldü.
- Bir yedek build teslim klasöründe duruyor.

**Etkileşim:** Tıklanabilir kutular: “Sahneler eklendi”, “Temiz açılış testi”, “Windows build”, “Web build”, “UI oran testi”, “Shader testi”, “Ses testi”, “Yedek build”. Üstte “Hazırlık: 0/8” sayacı ve “Tümünü sıfırla” düğmesi olsun. Son üç madde kalınca sarı “Teslimden önce tamamla”, hepsi bitince yeşil “Build hazır” mesajı gösterilsin.

**Terimler**
- **build** — Unity projesinin oyuncunun çalıştırabileceği çıktıya dönüştürülmüş hali.
- **Build Profile** — sahne listesi ve platform ayarlarını bir build hedefi için saklayan profil.

**Konuşmacı notu:**
Jamde build alma işinin son saate bırakılmaması gerektiğini vurgula. Listeyi “kanıt” olarak kullan: editörde çalışması, teslim edilebilir build olduğu anlamına gelmez. Her ekipten ilk çalışan build'i ne zaman alacağını netleştirmesini iste.

---
## Web build için güvenli çizgi
tür: kontrol-listesi
süre: 2

- Unity 6.3'te güvenli hedef WebGL2 (Web Graphics Library 2, web grafik arayüzü); WebGPU deneysel.
- Managed C# thread yok; `Task.Run` tabanlı iş kurma.
- Gereksiz shader variant ve saydam overdraw'ı azalt.
- Pahalı post-process zincirini hedef cihazda ölç.
- Sıkıştırma ile sunucu header ayarını birlikte test et.
- Tarayıcıda klavye, ses, odak ve yeniden yükleme akışını dene.

**Terimler**
- **WebGL2** — Unity Web build'lerinin yaygın ve kararlı tarayıcı grafik hedefi.
- **WebGPU** — Unity 6.3'te deneysel olan yeni tarayıcı grafik arayüzü.
- **managed thread** — C# çalışma ortamının yönettiği paralel yürütme iş parçacığı.
- **compression** — build dosyalarını indirme boyutunu azaltmak için sıkıştırma işlemi.

**Konuşmacı notu:**
Web build'in masaüstü build'in küçük kopyası olmadığını söyle. Brotli kullanılıyorsa HTTPS (Hypertext Transfer Protocol Secure, güvenli web aktarım protokolü) ve doğru sunucu header'larının gerektiği, yoksa Gzip seçeneğinin değerlendirilmesi kaynaklarda belirtiliyor. Belirli tarayıcı davranışlarını dersten önce demo build ile doğrula.

---
## En sık düşülen yedi hata
tür: kontrol-listesi
süre: 2

- Tek çözünürlükte çalışan UI.
- Üst üste binip kavga eden tween'ler.
- Pipeline uyumsuzluğundan pembe material.
- Aşırı shader variant.
- İşaretlenmemiş Volume override veya yanlış mask.
- Saydam yüzeylerde sıralama ve overdraw.
- İlk build'i teslim saatinde almak.

**Konuşmacı notu:**
Her hatayı çözüm adıyla eşleştir: Flexbox, Kill/SetLink, URP shader, variant azaltma, Volume teşhis sırası, Sorting Priority/Alpha Clipping ve erken build. Ekiplerden kendilerine en yakın iki riski seçmelerini iste. Bu listeyi oyunun kapsamına göre küçültmeleri gerektiğini söyle.

---
## Kaynaklar: doğru yere geri dön
tür: anlatım
süre: 2

- UI Toolkit ve karşılaştırma: https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/ui-system-compare
- UI Toolkit rehberi: https://docs.unity.com/en-us/engine/current/manual/best-practice-guides/bpg-uiad-index/bpg-uiad-introduction
- DOTween dokümanı: https://dotween.demigiant.com/documentation.php
- Shader Graph örnekleri: https://docs.unity3d.com/Packages/com.unity.shadergraph@17.2/manual/ShaderGraph-Samples.html
- URP Volumes ve Frame Debugger: https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes — https://docs.unity3d.com/Manual/frame-debugger-window.html
- Rebound post-mortem: https://jaideng123.github.io/blog/ReboundRetro

**Konuşmacı notu:**
Öğrencilerin araç adını değil, resmi dokümanda arayacakları terimi yanında götürmesini iste. Unity sürümü değişince menü ve destek bilgisi değişebileceği için 6000.3 sayfalarını tercih ettiğini söyle. Rebound yazısını teknik kararların ve ödünlerin nasıl anlatıldığına örnek göster.

---
## Sorular ve teşekkürler
tür: kapanış
süre: 2

- Sorularınızı alalım.
- Katkıları için Elbruz Nart Şuruh ve Hüseyin Güneş'e teşekkürler.
- Repo: https://github.com/Dioganos/bauntek-2026-unity-egitimi
- Jam teslimi 22 Aralık 2026.
- Takılırsanız grupta sorun.

**Konuşmacı notu:**
Sorular için kısa süre bırak. Repo bağlantısını ve grup desteğini tekrar göster.
