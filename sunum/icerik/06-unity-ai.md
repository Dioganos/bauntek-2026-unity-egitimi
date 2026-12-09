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
ek: evet

| Araç | Ana iş |
|---|---|
| `unity` | Editör kurma, proje açma ve Pipeline paketiyle açık Editör'ü kontrol etme |
| `Unity.exe -batchmode` | Unity'yi etkileşimsiz açıp build metodu veya test çalıştırma |

- `unity --help`, `unity doctor`, `unity editors -i` ve `unity open` doğrulanmış komutlardır.
- Açık Editör'ü kontrol eden işlemler `com.unity.pipeline` paketine dayanır.
- Build hedefleri için doğrulanmamış bayrak kullanma.

**Konuşmacı notu:**
Araçların adları benzerdir, işleri farklıdır. `unity` kurulum ve açık Editör işlemlerine odaklanır. Batchmode, mevcut otomasyon scriptlerini çalıştırır. Kullanacağın yolu ders makinesinde önceden kontrol et.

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
## Demo: Unity MCP'yi canlı bağla
tür: demo
süre: 2

1. Projeye uygun MCP paketini ya da aracını ekle.
2. Bağlantıyı kullandığın AI istemcisine tanıt.
3. “Console'daki hataları oku” gibi küçük bir istekle dene.

- İlk denemede yalnız okuma yaptır.
- Sahneyi değiştirmeden önce çalışan sürümü kaydet.

**Konuşmacı notu:**
Canlı demoda önceden hazırlanmış bağlantıyı kullan. Console'daki hataları okut ve sonucu sınıfa göster. Kurulum ekranlarında ayrıntıya girme. Bağlantı çalışmazsa hazır ekran görüntüsüyle devam et.

---
## MCP bağlantısı için komut başvurusu
tür: kod
süre: 2
ek: evet

```powershell
unity pipeline install
unity mcp configure --list
unity mcp configure claude
```

- İlk satır, Pipeline paketini açık projeye ekler.
- İkinci satır, desteklenen AI istemcilerini listeler.
- Son satır, örnek olarak Claude bağlantısını yapılandırır.
- Başka bir istemci için listede görünen adı kullan.

**Konuşmacı notu:**
Bu komutları yalnız bağlantı ayrıntısı sorulursa göster. Proje Unity Editörü'nde açık olmalıdır. Önce desteklenen istemci adını listele. Bağlantıyı küçük bir okuma isteğiyle dene.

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
