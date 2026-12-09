# BÖLÜM: Oyun Yapım Süreçleri ve Terimler

---
## Oyun Yapım Süreçleri ve Terimler
tür: bölüm
süre: 1

- Fikri küçük bir oynanabilir döngüye çevir.
- Üretim boyunca ortak terimleri kullan.

**Konuşmacı notu:**
Bu bölümde fikirden çalışan build'e giden yolu sadeleştireceğiz. Amaç, kısa sürede çok özellik eklemek değil, tek bir güçlü döngüyü oynanabilir hâle getirmek. Ortak terimler ekipteki teslimleri ve bağımlılıkları görünür kılar. Her aşamada kapsamı, test süresini ve sıradaki rolün ihtiyacını birlikte düşünün.

---
## 22 Aralık'a kadar: küçük ve oynanabilir
tür: kontrol-listesi
süre: 3

- İlk günlerde tek cümlelik oyun fikri ve core loop üzerinde anlaş.
- MVP'yi yaz: oyun sayılmak için kesin gereken en küçük parça.
- Scope'u ders programı, ekip zamanı ve becerisiyle sınırla.
- Programcı, sanatçı ve ses sorumluluklarını görünür kıl.
- İlk oynanabilir sürümü erken çıkar; son günleri build ve teste ayır.
- Yeni fikir gelince “çekirdeği güçlendiriyor mu?” diye sor.

**Terimler**
- **Core loop** — oyuncunun oyun boyunca tekrar ettiği ana eylem döngüsü.
- **MVP** — fikrin çalıştığını gösteren en küçük oynanabilir ürün.
- **Scope** — proje için seçilen işlerin ve özelliklerin sınırı.
- **Scope creep** — yeni fikirlerle kapsamın kontrolsüz büyümesi.
- **Playtest** — oyunu oynatıp davranışı ve deneyimi gözlemleme.

**Konuşmacı notu:**
Ders 12-13 Aralık'ta, son teslim 22 Aralık 2026'da. Yaklaşık 10 gün var ama öğrencilerin dersleri de sürüyor. Tahtaya oyununuzu tek cümleyle yazamadığınızda kapsam genelde bulanıktır. Ekipte herkesin işi olabilir ama herkes aynı hedefe çalışmalı. İlk oynanabilir sürüm ne kadar erken çıkarsa teknik sürprizler o kadar ucuz çözülür. Son günlerde yeni özellik yerine build, playtest ve düzeltme için pay bırakın. Scope küçültmek fikri değersizleştirmez; fikrin özünü görünür yapar.

---
## Jam dili: fikirden oynanışa
tür: terimler
süre: 2

**Terimler**
- **Greybox** — sanat üretmeden önce basit şekillerle kurulan oynanabilir bölüm taslağı.
- **Placeholder** — son içerik hazır olana kadar kullanılan geçici görsel, ses ya da model.
- **Asset** — projedeki model, doku, ses, script veya prefab gibi dosya.
- **Game feel** — girdilerin hareket, görüntü ve ses yoluyla oyuncuda oluşturduğu his.
- **Juice** — temel mekaniği daha okunur ve tatmin edici yapan geri bildirim katmanları.
- **Polish** — çalışan oyunun sunumunu ve ayrıntılarını iyileştiren son düzenlemeler.

**Konuşmacı notu:**
Greybox çirkin olduğu için başarısız değildir; soruyu hızlı cevapladığı için değerlidir. Placeholder kullanmak ekibin diğer üyelerini beklemeden ilerletir. Game feel ve juice, bozuk bir core loop'u kurtarmaz; çalışan döngüyü daha iyi hissettirir. Polish aşamasına ancak temel oynanış güvenilir olduğunda geçin.

---
## Jam dili: üretimden öğrenmeye
tür: terimler
süre: 2

**Terimler**
- **Prefab** — tekrar kullanılmak üzere kaydedilmiş GameObject şablonu.
- **Build** — projenin Windows ya da Web gibi çalıştırılabilir çıktısı.
- **Pipeline** — asset üretimi, projeye alma, kullanma ve çıktı alma adımlarının bütünü.
- **Postmortem** — proje bittikten sonra neyin iyi ve kötü gittiğini inceleyen değerlendirme.
- **Iteration** — dene, gözle, değiştir ve yeniden dene döngüsü.
- **Prototype** — bir fikrin işe yarayıp yaramadığını hızlıca sınayan erken sürüm.

**Konuşmacı notu:**
Bu kelimeler farklı disiplinlerin kısa yoldan anlaşmasını sağlar. “Model hazır” demek ile “asset Unity'ye alındı ve prefab oldu” demek aynı değildir. Build alınmadan oyun ekip dışındaki birine güvenle ulaştırılamaz. Postmortem suçlu aramak için değil, sonraki projede daha iyi karar vermek için yapılır.

---
## Rebound: iki haftada tek güçlü döngü
tür: vaka
süre: 3

- Rebound, Unity ile yaklaşık iki haftada yapılmış cozy bir kitap temizleme ve onarma oyunudur.
- Beş kişilik ekipte tek programcı vardır; fontlar dışındaki asset'ler jam sırasında üretilmiştir.
- Core loop: temizle, onar ve ortaya çıkan kitabı teslim et.
- Kağıt prototype, yapışkan notları buton; basit nesneleri araç yerine kullanmıştır.
- DOTween, Cinemachine, ScriptableObject, özel shader ve özel post-process geçiş sistemi kesin olarak kullanılmıştır.
- UI Toolkit, Shader Graph, URP ve Input System kullanımı doğrulanmamıştır.

**Terimler**
- **Cozy** — baskıdan çok rahatlık ve sakinlik hissini öne çıkaran oyun yaklaşımı.
- **ScriptableObject** — sahneden bağımsız veri tutan Unity asset türü.
- **Post-process** — sahne çizildikten sonra görüntünün tamamına uygulanan görsel işlem.

**Konuşmacı notu:**
Rebound'u “çok sistem eklediler” diye değil, tek deneyimi destekleyen doğru sistemleri seçtiler diye okuyun. Görev kartı oyuncunun bilişsel yükünü azaltmış, prosedürel kitap şablonları az asset ile çeşitlilik üretmiş. Boyama tamamlanma kontrolü pahalı olduğu için her kare yerine fırça kalkınca yapılmış ve iş iki kareye bölünmüş. Buradaki ders, teknik gösteriş değil; kapsam, geri bildirim ve performans kararlarının aynı core loop'a hizmet etmesi.

---
## Oyunun tek bir görünümü yok
tür: stil-galerisi
süre: 4

- **Neo-retro (PSX):** İlk PlayStation döneminin titrek köşelerini ve düşük çözünürlüklü dokularını taklit eder.
- **Voxel art:** Dünyayı küçük küplerden oluşan üç boyutlu piksellerle kurar.
- **Cel shaded:** Üç boyutlu modelleri sert renk bantları ve konturlarla çizgi film gibi gösterir.
- **Pixel art:** Görüntüyü tek tek yerleştirilen piksellerle oluşturur.
- **Low poly:** Az sayıda üçgen ve köşeli yüzeylerle sade bir üç boyutlu görünüm kurar.
- **Hand drawn:** Çizimleri ve animasyonları elle üretilmiş bir dille sunar.
- **1-bit:** Görüntüyü iki renk ve noktalı gölgeleme desenleriyle sınırlar.

**Konuşmacı notu:**
Crow Country, Neo-retro (PSX) için güçlü bir örnektir. Microlandia, Voxel art; Lollihop, Cel shaded yaklaşımını gösterir. Hyper Light Drifter, Pixel art için iyi bir referanstır. Lonely Mountains: Downhill, Low poly; Cuphead, Hand drawn yaklaşımını kullanır. Return of the Obra Dinn, 1-bit görünümüyle ayrışır. Daha fazla örnek için itch.io'daki PSX, voxel, cel-shaded, pixel-art, low-poly, hand-drawn ve 1-bit etiket sayfalarına bakın.

---
## Ek: Bu stil Unity'de nasıl elde edilir?
tür: kontrol-listesi
süre: 3
ek: evet

- **Neo-retro (PSX):** Düşük çözünürlüklü Render Texture kullan; vertex jitter ve Point filtre ekle.
- **Voxel art:** Modeli MagicaVoxel'de üret; mesh ya da `.vox` olarak Unity'ye al.
- **Cel shaded:** Toon ramp ile sert ışık bantları kur; outline ekle.
- **Pixel art:** Pixel Perfect Camera kullan; dokuları Point filtre ile içe aktar.
- **Low poly:** Modelde flat shading kullan; poligon sayısını düşük tut.
- **Hand drawn:** Kare kare çizimleri sprite atlasına al; Animator ile oynat.
- **1-bit:** Tam ekran shader ile görüntüyü iki renge eşle; dithering ekle.

**Konuşmacı notu:**
Stil, tek bir hazır efekt değildir. Model, doku, ışık ve kamera aynı hedefe hizmet eder. Önce küçük bir sahnede görünümü sınayın. Sonra aynı kuralları bütün asset'lere uygulayın.
