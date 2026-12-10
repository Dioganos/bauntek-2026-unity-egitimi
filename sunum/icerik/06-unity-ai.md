# BÖLÜM: Unity MCP / Unity CLI ile AI Destekli Geliştirme

---
## Unity MCP / Unity CLI ile AI Destekli Geliştirme
tür: bölüm
süre: 1

- Unity'deki işleri AI'a tarif etmeyi öğreneceğiz.
- CLI ve MCP, aynı hedefe giden iki farklı çalışma yoludur.

**Konuşmacı notu:**
Bu bölümün amacı komut ezberletmek değildir. Öğrenci, AI'a hangi aracı ne zaman kullandıracağını bilsin. Oyun fikri ve son kontrol yine insanda kalır.

---
## CLI ve MCP: iki farklı yol
tür: terimler
süre: 2

- **CLI:** Unity'yi Editör'ü açmadan komutla çalıştırır. Proje oluşturur, testleri ve build'i çalıştırır.
- **MCP:** AI'ı açık Unity Editörü'ne bağlar. Console'u okur, obje ve script üzerinde çalışır.
- Fark: CLI işleri Editör dışından yürütür; MCP açık Editör'deki araçları AI'a verir.

**Terimler**
- **CLI** — Unity'yi yazılı komutlarla çalıştırdığın arayüz.
- **MCP** — AI'ın Unity araçlarını ortak bir bağlantıyla çağırmasını sağlayan protokol.
- **Console** — Unity'nin hata, uyarı ve bilgi mesajlarını gösteren pencere.

**Konuşmacı notu:**
CLI'ı otomatik çalışan bir kontrol masası gibi düşün. MCP ise AI ile açık Editör arasında bağlantı kurar. İkisi de AI'ın Unity üzerinde iş yapmasını sağlar. Seçim, işin açık Editör gerektirip gerektirmediğine bağlıdır.

---
## Unity CLI'ı kur
tür: kod
süre: 2

```powershell
winget install Unity.CLI
unity --version
unity doctor
```

- Windows 10 21H1 ve üstünü kullan.
- Pipeline paketi için Unity 6.0 LTS ve üstünü kullan.
- CLI ücretsizdir.

**Terimler**
- **winget** — CLI kurulum komutunda kullandığın Windows paket yöneticisi.

**Konuşmacı notu:**
Kurulumdan sonra sürümü kontrol et. Bu makinede `unity --version` çıktısı `1.3.0`. Ardından `unity doctor` çalıştır.

---
## İki kopyalanabilir komut
tür: kod
süre: 2
ek: evet

```powershell
$u = "<Unity.exe yolu>"
& $u -batchmode -nographics -quit -projectPath ".\JamDemo" -buildTarget win64 -executeMethod JamDemo.EditorTools.BuildScript.BuildWindows -logFile ".\build-windows.log"
& $u -batchmode -projectPath ".\JamDemo" -runTests -testPlatform EditMode -testResults ".\test-results.xml" -logFile ".\test.log"
```

- İlk komut, projedeki `JamDemo.EditorTools.BuildScript.BuildWindows` metodunu çalıştırır.
- İkinci komut, EditMode testlerini çalıştırır ve sonucu XML (Extensible Markup Language, genişletilebilir işaretleme dili) dosyasına yazar.
- `Unity.exe` yolunu ve proje metodunu kendi ortamına göre değiştir.

**Konuşmacı notu:**
Bu slayt ders akışının parçası değildir. Gerektiğinde başvuru için aç. Test komutuna `-quit` ekleme. Render gerektiren işlerde `-nographics` kullanma.

---
## Yeni `unity` aracı ve klasik batchmode
tür: karşılaştırma
süre: 2

| Araç | Ana iş |
|---|---|
| `unity` | Editör kurma, proje açma ve Pipeline paketiyle açık Editör'ü kontrol etme |
| `Unity.exe -batchmode` | Unity'yi etkileşimsiz açıp build metodu veya test çalıştırma |

- `unity projects create`, yeni projeye `com.unity.pipeline` paketini kendisi ekler.
- Açık Editör kontrolü Pipeline paketine dayanır.
- Ajan shell çalıştırabiliyorsa Unity dokümanı doğrudan `unity` komutlarını önerir. Daha hızlıdır, daha az token harcar.

**Konuşmacı notu:**
Editör kurmak, proje açmak ve açık Editör'ü kontrol etmek için `unity` aracını kullan. Etkileşimsiz build veya test için `Unity.exe -batchmode` kullan.

---
## AI'a nasıl kullandırırsın?
tür: anlatım
süre: 2

- Komutu ezberlemek yerine işi, sınırı ve beklenen sonucu tarif et.
- Bu sunumun demo projesini bir AI ajanı URP (Universal Render Pipeline, evrensel görüntü oluşturma hattı) şablonundan oluşturdu.
- Ajan sahneleri kodla üretti. DOTween'i kurdu. Testleri ve Windows/Web build'lerini kontrol etti.
- Demo ekran görüntülerini projenin bir kopyasında komut satırından çekti.
- İnsan yalnız istedi ve sonucu kontrol etti.
- **Not:** CLI'ı AI olmadan, elle de kullanabilirsin.

**Konuşmacı notu:**
Bu örnekte Editör elle açılmadı. Ajan, Unity'yi komut satırından çalıştırdı. İnsan teknik adımları tek tek yazmadı. İstenen sonucu tarif etti ve çıktıyı kontrol etti.

---
## MCP seçenekleri: resmi ve topluluk
tür: karşılaştırma
süre: 2

| Ölçüt | Resmi CLI yolu | CoplayDev MCP for Unity |
|---|---|---|
| Kurulum | `winget install Unity.CLI` | Package Manager > Add package from git URL |
| Araç sayısı/kapsam | Editör kurma, proje açma, açık Editör kontrolü | Yaklaşık 50 araç: sahne/GameObject, C# düzenleme, asset, test, build |
| Gereksinim | Windows 10 21H1 ve üstü | Python 3.10+ ve uv |
| Lisans/maliyet | CLI ücretsiz | MIT lisans |
| Unity sürümü | Pipeline paketi için Unity 6.0 LTS ve üstü | Unity 2021.3 ile 6.x arası |

- Resmi CLI yoluyla başla; daha çok araç gerekirse CoplayDev MCP for Unity'ye geç.

**Konuşmacı notu:**
CoplayDev MCP for Unity, GitHub'da yaklaşık 16.5 bin yıldıza sahip. Araç kapsamını sahne, C#, asset, test ve build ihtiyaçlarına göre değerlendir.

---
## MCP bağlantısı için komut başvurusu
tür: kod
süre: 2

```powershell
unity pipeline install
unity mcp configure --list
unity mcp configure claude
claude mcp add unity -- unity mcp --tool-groups --project-path C:\Users\emirc\Desktop\jamlesson\JamEmpty
```

- `unity pipeline install` Pipeline paketini ekler. `unity projects create` paketi zaten ekler. Bu durumda “already installed” der.
- `unity mcp configure --list` istemcileri listeler. Claude Code’u “manual” gösterir.
- `unity mcp configure claude` Claude Desktop içindir. Claude Code için bağlantıyı son satırdaki komutla elle ekle.
- Son satır bağlantıyı Claude Code’a yalnız JamEmpty klasörü için kaydeder. `claude mcp get unity` çıktısı local kapsamı doğrular. Tür `stdio`, komut `unity`, argümanlar `mcp --tool-groups --project-path <proje yolu>` olarak görünür. Ajan 2’yi bundan sonra aç.
- Kayıtta ajan, Claude Desktop'ın gerçek ayarlarında Unity girdisi bulamadı. Claude Desktop ayarını ayrıca kontrol et.

**Konuşmacı notu:**
Ajanlar MCP bağlantılarını açılışta yükler. Ajanları MCP eklendikten sonra aç. Yeni açılan ajan Editör'ü görür.

---
## Demo: Unity MCP'yi canlı bağla
tür: demo
süre: 3
video: video/20-ai.mp4 | Kayıt

1. Ajan 1'e boş klasörde proje oluşturma ve MCP kurma isteğini yaz.
2. CLI projeyi oluşturur ve Editör'de açar.
3. MCP bağlantısını Claude Code'a elle ekle.
4. MCP eklendikten sonra ajan 2'yi aç.
5. Ajan 2'ye sahne isteğini yaz.
6. Hierarchy, Console ve Game view'ı kontrol et.

- Ajan 1: "Unity CLI (unity komutu) ile bu klasörde Unity 6000.3.28f1 kullanan boş bir proje oluştur ve editörde aç. Proje açılınca unity pipeline install ile pipeline paketini kur, sonra unity mcp configure claude ile Claude için MCP bağlantısını ayarla. Her adımda ne yaptığını kısaca söyle."
- Ajan 2: "Unity MCP ile açık Unity sahnesine bir Plane, üstüne kırmızı bir Cube ve sahneyi gören bir Camera ekle. Sonra Console'da hata var mı kontrol et ve sahneyi kaydet."

- Pipeline paketi proje oluşurken eklendi. Kurulum komutu "already installed" dedi.
- `unity mcp configure claude`, Claude Desktop'a yazdığını bildirdi. Claude Code'a yazmadı.
- Ajan 2, MCP araçlarını göremedi. Unity'nin MCP sunucusunu doğrudan çalıştırıp sahneyi kurdu.
- Console'da bir malzeme hatası kaldı.

**Konuşmacı notu:**
Yaklaşık 75 saniyelik hızlandırılmış kayıttaki akışı canlı dene. Bağlantı koparsa videoya geç. Ajan 2'yi MCP eklendikten sonra aç; kayıtta oturum MCP eklenmeden önce açılmıştı. Kayıtta JamEmpty adlı boş URP projesi oluştu; Editör hazır duruma geldi. Unity 6000.3.28f1 makinede zaten kuruluydu. Bağlantı yalnız bu klasöre eklendi; bağlantı testi başarılı oldu. Ekleme komutu kayıtta görünmüyor. Hierarchy'de Plane, Cube ve Camera var. Game view'da kırmızı Cube görünüyor. Sahne kaydedildi. Şablondan gelen kamera silindi; sahnede tek kamera kaldı. Cube'a malzeme atama ilk denemede hata verdi; ikinci deneme başarılı oldu. Eski hata satırı Console'da durdu. Claude Desktop'ın gerçek ayarında Unity girdisi bulunamadı.

---
## Kural dosyası: projeye bırakılan brifing
tür: terimler
süre: 2

- Ortamı yaz: “Unity 6000.3, URP, Input System, UI Toolkit.”
- Sınırı yaz: “`.meta` silme; `.unity` ve `.prefab` dosyalarını elle düzenleme.”
- Çıktıyı yaz: “Küçük component üret, Console hatasını gider, yaptığını açıkla.”
- Bu kuralları projenin kullandığı ajan dosyasında sakla.

**Terimler**
- **kural dosyası** — ajana ortamı, sınırları ve çalışma biçimini anlatan proje dosyası.
- **component** — bir GameObject'e tek bir davranış veya özellik ekleyen Unity parçası.

**Konuşmacı notu:**
Kural dosyası, aynı bilgiyi her istekte tekrarlamayı azaltır. Dosyaya yalnız proje için kalıcı bilgileri yaz. Kısa ve denetlenebilir kurallar kullan. Bunun tek başına güvenlik sağlamadığını hatırlat.

---
## Aynı istek, iki farklı sonuç
tür: etkileşim
süre: 2

- Kötü prompt: “Bana oyuncu hareketi yap.”
- İyi prompt; sürümü, sistemi, sınırı ve beklenen çıktıyı söyler.
- Ayrıntı arttıkça değil, belirsizlik azaldıkça sonuç iyileşir.

**Etkileşim:** Solda “Kötü prompt” kartı ve “İyileştir” düğmesi olsun. Tıklanınca kart “Unity 6000.3 ve Input System ile, Player için tek bir hareket component'i yaz. `Rigidbody.linearVelocity` kullan. Inspector'dan hız al. Değişen dosyaları ve kodun ne yaptığını açıkla.” metnine dönüşsün. Altında dört etiket sırayla yansın: “Sürüm”, “Teknoloji”, “Kapsam”, “Kontrol”. Sağda “Neyi düzelttik?” alanında her etiket için bir cümle görünsün.

**Terimler**
- **prompt** — AI'a verdiğin görev, bağlam ve sınırların bütünü.
- **Inspector** — Unity'de seçili nesnenin component ve değerlerini gösteren panel.

**Konuşmacı notu:**
Önce kötü prompt'u sınıfa göster ve eksik bilgileri sordur. Sonra düğmeye basıp iyi sürümü parça parça aç. İyi prompt'un uzun olmak zorunda olmadığını vurgula. Kural dosyası varsa sürüm ve teknoloji gibi sabit bilgiler her prompt'ta tekrarlanmaz.

---
## Vaka: kod çalıştı, proje dağıldı
tür: vaka
süre: 2

- Asset taşırken `.meta` dosyasını koru ve Git'e ekle.
- Aynı sahnede tek kişi çalışsın. İşi script ve prefab'lara böl.
- AI, sahne ve prefab değişikliklerini Unity araçları üzerinden yapsın.
- Kurulu Unity ve paket sürümlerini işe başlamadan kontrol ettir.

**Vaka:** Ajan dosyayı yeniden oluşturuyor; sahne referansı kopuyor. → **Çözüm:** `.meta` dosyalarını koru, sahne sahipliğini paylaş ve değişiklikten önce commit al.

**Terimler**
- **`.meta` dosyası** — Unity asset'inin kimliğini ve içe aktarma ayarlarını tutan eş dosya.
- **prefab** — tekrar kullanılabilen GameObject düzenini asset olarak saklayan Unity yapısı.
- **commit** — projenin çalışan bir anını Git geçmişine kaydeden kontrol noktası.

**Konuşmacı notu:**
Çalışan kod, sağlam proje demek değildir. `.meta` kaybı sahne referanslarını koparabilir. Aynı sahneyi iki kişinin değiştirmesi birleştirmeyi zorlaştırır. En ucuz önlem, küçük işler ve açık sahipliktir.

---
## Jam düzeni: küçük istek, hızlı geri bildirim
tür: kontrol-listesi
süre: 2

- AI'dan önce ve her çalışan küçük adımda commit al.
- Bir istekte tek component ya da tek düzeltme ver.
- Console hatasını tam metin olarak paylaş.
- Ajan çalışırken aynı sahneyi Editör'de değiştirme.
- Silme ve toplu yeniden adlandırma iznini otomatik onaylama.
- Her değişiklikten sonra Console'u, oyunu ve build'i kontrol et.

**Terimler**
- **build** — Unity projesinden oynanabilir uygulama üretme işlemi.
- **sürüm kontrolü** — değişiklikleri kaydedip karşılaştırmayı ve geri dönmeyi sağlayan çalışma yöntemi.

**Konuşmacı notu:**
Küçük istek, hatanın kaynağını görünür tutar. Commit geri dönüş noktası sağlar. Console kontrolü derleme sorununu gösterir. Oyun testi davranışı gösterir. Erken build, son saat sürprizini azaltır.

# SÖZLÜK

- **build** — Unity projesinden oynanabilir uygulama üretme işlemi.
- **CLI** — Unity'yi yazılı komutlarla çalıştırdığın arayüz.
- **commit** — projenin çalışan bir anını Git geçmişine kaydeden kontrol noktası.
- **component** — bir GameObject'e tek bir davranış veya özellik ekleyen Unity parçası.
- **Console** — Unity'nin hata, uyarı ve bilgi mesajlarını gösteren pencere.
- **Inspector** — Unity'de seçili nesnenin component ve değerlerini gösteren panel.
- **kural dosyası** — ajana ortamı, sınırları ve çalışma biçimini anlatan proje dosyası.
- **MCP** — AI'ın Unity araçlarını ortak bir bağlantıyla çağırmasını sağlayan protokol.
- **prefab** — tekrar kullanılabilen GameObject düzenini asset olarak saklayan Unity yapısı.
- **prompt** — AI'a verdiğin görev, bağlam ve sınırların bütünü.
- **sürüm kontrolü** — değişiklikleri kaydedip karşılaştırmayı ve geri dönmeyi sağlayan çalışma yöntemi.
- **`.meta` dosyası** — Unity asset'inin kimliğini ve içe aktarma ayarlarını tutan eş dosya.
