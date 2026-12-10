# BÖLÜM: Unity

---
## Unity
tür: bölüm
süre: 1

- Unity'de sahneyi kuran nesneleri, onlara davranış veren component'leri ve aralarındaki bağı tanıyacağız.
- Hedef: editörde gördüğümüz her parçanın oyunda ne iş yaptığını okuyabilmek.

**Konuşmacı notu:**
Bu bölümde araç ezberlemek yerine Unity'nin temel düşünme biçimini kuracağımızı söyle. Nesne, davranış ve sahne ilişkisi netleşince editördeki diğer kavramların daha kolay yerine oturacağını vurgula.

---
## Kurulum kontrolü
tür: kontrol-listesi
süre: 1

- Unity Hub'da Unity 6.3 sürümünün `6000.3.x` dalını kur.
- Windows Build Support ve Web Build Support modüllerini ekle.
- Repoyu indir ve `JamDemo` klasörünü Hub'dan aç.
- İlk açılış paketleri içe aktarırken uzun sürebilir.
- Takılırsan Teams duyurusundaki kurulum adımlarını kontrol et.

**Konuşmacı notu:**
Sürüm ve modülleri dersten önce doğrulat. İlk açılış sürerken projeyi kapatmamalarını söyle.

---
## Editörde nereye bakıyorum?
tür: terimler
süre: 2

- **Scene** — sahneyi kurduğun ve nesneleri taşıdığın çalışma alanı.
- **Game** — oyuncunun kameradan göreceği oyun görüntüsü.
- **Hierarchy** — açık sahnedeki GameObject'lerin üst-alt ilişkili listesi.
- **Inspector** — seçili nesnenin component ve ayarlarını gösteren panel.
- **Project** — diskteki asset'leri gösteren proje alanı.
- **Console** — log, uyarı ve hataları gösteren panel; kırmızı hatada önce buraya bak.

**Konuşmacı notu:**
Önce `00_Menu` sahnesini açıp bu altı pencereyi işaret et. Scene ile Game'i karıştırmamak başlangıçta büyük zaman kazandırır. Hierarchy sahnede ne olduğunu, Project ise diskte ne olduğunu gösterir. Inspector seçime göre değişir; Console ise editörün sana ne anlatmaya çalıştığı yerdir.

---
## GameObject + Component + Transform
tür: anlatım
süre: 2

- GameObject, sahnedeki boş kaptır; davranışı component'lerden gelir.
- Transform, her GameObject'te bulunan konum, dönüş ve ölçek bilgisidir.
- Rigidbody fizik gövdesi ekler; Collider çarpışma şeklini tanımlar.
- Script de bir component'tir; nesneye projeye özel davranış katar.
- Bir nesnenin ne yaptığına Inspector'daki component listesine bakarak cevap ver.

**Terimler**
- **GameObject** — component'leri taşıyan temel sahne nesnesi.
- **Transform** — nesnenin konum, dönüş ve ölçek bilgisini tutan zorunlu component.
- **Rigidbody** — nesneyi fizik simülasyonuna katan component.
- **Collider** — nesnenin çarpışma sınırını tanımlayan component.

**Konuşmacı notu:**
Boş bir GameObject kendi başına hareket etmez, çarpışmaz ve görünmez. Inspector'da component ekledikçe nesne yetenek kazanır. Bu yaklaşım “oyuncu sınıfı her şeyi yapsın” yerine küçük parçaları birleştirmeyi teşvik eder. Güzel sanatlar öğrencileri bunu bir nesneye farklı araçlar takmak gibi düşünebilir.

---
## Yaşam döngüsünü adım adım yak
tür: etkileşim
süre: 4

- `Awake`: nesne yüklenince kendi alanlarını bir kez hazırlar.
- `OnEnable`: component her etkinleştiğinde olaylara abone olur.
- `Start`: ilk `Update` öncesinde bir kez çalışır.
- `FixedUpdate`: sabit aralıklarla fizik işlerini yürütür.
- `Update`: her karede girdi ve genel oyun mantığını işler.
- `LateUpdate`: bütün `Update` çağrılarından sonra, örneğin kamerayı takip ettirir.

**Terimler**
- **MonoBehaviour** — bir C# script'inin GameObject'e component olarak takılmasını sağlayan taban sınıf.
- **Yaşam döngüsü** — Unity'nin belirli script fonksiyonlarını belirli anlarda çağırma düzeni.

**Etkileşim:** Solda “Nesneyi yükle”, “Etkinleştir”, “İlk kare”, “Fizik adımı”, “Yeni kare”, “Kapat” düğmeleri olsun. Sağda “Awake → OnEnable → Start → FixedUpdate → Update → LateUpdate → OnDisable” sırası bulunsun. Her düğmede çalışan adım sarı yansın; “Bir kez” ve “Tekrarlanır” etiketleri Türkçe görünsün. Sınıf önce sıradaki adımı tahmin etsin, sonra düğmeye basılsın.

**Konuşmacı notu:**
Bu sıra bir ezber sınavı değil; “bu işi ne zaman yapmalıyım?” sorusunun haritası. `GetComponent` ile kendi parçalarını `Awake` içinde bulmak iyi bir başlangıçtır. Olay aboneliğini `OnEnable` içinde kurup `OnDisable` içinde bırak. Farklı nesnelerin aynı yaşam döngüsü fonksiyonlarının kendi aralarındaki sırasına güvenme.

---
## Küçük component, açık sorumluluk
tür: vaka
süre: 3

- `Health` yalnız canı tutar ve değişimi duyurur.
- `DamageOnTouch` yalnız temas ettiği `Health` component'ine hasar verir.
- `Door` yalnız açılma davranışını bilir.
- UnityEvent, bağlantıyı Inspector'dan kurar; tasarımcı ve sanatçı değiştirebilir.
- C# event, koddan abone olunan ve derleyicinin kontrol ettiği bağlantıdır.
- `[SerializeField] private`, alanı Inspector'da gösterir ama başka script'lerin doğrudan değiştirmesini engeller.
- Bu slayt, SOLID (Single Responsibility, Open/Closed, Liskov Substitution, Interface Segregation, Dependency Inversion; nesne yönelimli beş tasarım ilkesi) içindeki tek sorumluluk ilkesini uygular.

**Terimler**
- **SOLID** — nesne yönelimli tasarımın beş ilkesinin baş harfleri: S tek sorumluluk, O genişlemeye açık ama değişikliğe kapalı, L alt sınıf üst sınıfın yerine geçebilir, I küçük ve amaca özel arayüzler, D somut sınıfa değil soyutlamaya bağlanmak. Bu slaytın özü S'dir.
- **Tek sorumluluk** — bir parçanın tek ve açık bir işi olması ilkesi.
- **UnityEvent** — hangi fonksiyonun çağrılacağını Inspector'dan bağlayan olay türü.
- **C# event** — dinleyicilerin kodla abone olduğu olay mekanizması.
- **SerializeField** — private alanı Inspector'da düzenlenebilir yapan etiket.

**Vaka:** Oyuncu hareketi, can, skor, kapı ve ses tek dev script'te; küçük değişiklik her yeri bozuyor. → **Çözüm:** Davranışları tek sorumluluklu component'lere ayır, sonucu event ile duyur.

**Konuşmacı notu:**
Her component diğer bütün component'leri tanırsa ayırmış görünürüz ama bağımlılık aynı kalır. `Health`, kapının varlığını bilmek yerine “öldüm” olayını yayınlar. Sanatçı Inspector'dan kapıyı bu olaya bağlayabilir; kod-kod bağlantısında C# event kullanılabilir. Böylece aynı `Health` daha sonra düşmanda veya kırılabilir bir sandıkta da işe yarar. SOLID'in ayrıntısına girmeyeceğiz. Bu küçük component fikrinin sektörde bu adla da geçtiğini bilmeleri yeterli.

---
## Demo: component ekle, davranış değişsin
tür: demo
süre: 4

- `00_Menu` üzerinden `01_ComponentMantigi` sahnesine geç.
- Input System ile hareket eden oyuncuyu ve `Health` component'ini göster.
- Basınç plakasıyla UnityEvent üzerinden `Door` aç.
- `DamageOnTouch` ile canı azalt; `Collectible` ile `ScoreCounter` değerini artır.
- Bir component'i devre dışı bırakıp nesnenin hangi yeteneği kaybettiğini sor.
- `GetComponent` çağrısını her karede değil, başlangıçta bulup sakla.

**Terimler**
- **Input System** — klavye, fare ve gamepad girdilerini eylemler üzerinden yöneten Unity paketi.
- **GetComponent** — bir GameObject üzerindeki belirli component'i bulmaya yarayan çağrı.
- **Trigger** — fiziksel engel olmak yerine içine giriş ve çıkışı olay olarak bildiren collider alanı.

**Demo:** `JamDemo/00_Menu` sahne seçme menüsü; ardından `JamDemo/01_ComponentMantigi` oyuncu hareketi, can, temas hasarı, kapı, basınç plakası, toplanabilir nesne ve skor akışı.

**Konuşmacı notu:**
Önce sahneyi çalışır halde göster, sonra parçaları Inspector'dan tek tek kapat. Sınıfa “hangi component çıkarsa hangi davranış kaybolur?” diye sor. Kapının basınç plakasını tanımadığını, yalnız `Open` çağrısını aldığını göster. `GetComponent` sonucunu `Awake` içinde saklamak, her `Update` çağrısında yeniden aramaktan kaçınır.

---
## Tıklamayı hazır sistemle kur
tür: anlatım
süre: 2

- Üç parça gerekir: sahnede Event System, kamerada Physics Raycaster, tıklanacak objede Collider.
- Event System için GameObject > UI > Event System yolunu izle.
- Kodsuz yol için objeye Event Trigger ekle.
- Add New Event Type > PointerClick > + yolunu izle, objeyi boş kutuya sürükle, fonksiyonu seç.
- Bu kurulum, UI Button'daki OnClick gibi çalışır.
- Fonksiyon listesinde yalnız public fonksiyonlar görünür.
- Kodla kurmak için script'e IPointerClickHandler ekle, OnPointerClick yaz; using UnityEngine.EventSystems ekle.
- Input System kullanan projede Event System'in modülü InputSystemUIInputModule olmalı.
- Inspector'da "Replace with InputSystemUIInputModule" düğmesi çıkarsa bas.
- Aynı sistem uGUI ve UI Toolkit tıklamalarını da yönetir.
- UI'ın üstüne tıklanınca tıklama arkadaki 3D objeye geçmez.
- Üstüne gelme, çıkma, basma, bırakma ve sürükleme olayları da hazır gelir.
- Event System, Physics Raycaster veya Collider eksikse uyarı çıkmaz; sistem sessizce çalışmaz.
- Ekranı kaplayan boş bir UI kabı tıklamaları yutabilir.

**Terimler**
- **Collider** — tıklanacak objede bulunması gereken bileşen.
- **InputSystemUIInputModule** — Input System kullanan projede Event System'in kullanması gereken modül.

**Konuşmacı notu:**
Önce üç parçanın yerini göster. Ardından Event Trigger ile kodsuz kurulumu ve IPointerClickHandler ile kodlu yolu anlat. Input System modülünü kontrol et. UI tıklamalarının arkaya geçmediğini ve diğer olayların hazır geldiğini belirt. Son olarak eksik bileşenlerin sessizce çalışmadığını ve boş UI kabının tıklamaları yutabileceğini hatırlat.

---
## Kendi raycaster'ın ne zaman?
tür: anlatım
süre: 2

- Bu projedeki ClickRaycaster, kamerada tek bileşendir.
- Basılınca Physics.Raycast atar, vurulan objedeki IClickable'ı çağırır.
- Tek bileşen olduğu için unutulacak parça yoktur.
- Sahne kodla kuruluyorsa kurulum sadedir.
- Katman, mesafe ve ışın tipi üzerinde tam kontrol sağlar.
- Kalın ışın için SphereCast seçilebilir.
- Basılı tutma, çoklu dokunma ve oyuna özel filtre üzerinde tam kontrol sağlar.
- Hazır sistem üstüne gelmeyi takip etmek için sürekli, özel script yalnız tıklama anında ışın atar.
- Jam ölçeğinde bu fark önem taşımaz.
- UI engellemesi yoktur; HUD butonuna basınca arkadaki obje de tetiklenebilir.
- UI engellemesini elle çözmek gerekir.
- Öğrenci ClickRaycaster'ı internette bulamaz; sınıf yalnız bu projeye özeldir.
- Jamde hazır yolla başla, ihtiyaç doğarsa kendi script'ine geç.
- Demo projesi artık hazır yolu kullanıyor.
- ClickRaycaster karşılaştırma için projede duruyor; sahnelerde kullanılmıyor.
- 03_DOTween sahnesinde Hierarchy'deki EventSystem objesini ve kameradaki Physics Raycaster'ı göster; ardından ClickRaycaster koduna kısaca bak.

**Terimler**
- **ClickRaycaster** — bu projede kameraya eklenen, basılınca Physics.Raycast atıp vurulan objedeki IClickable'ı çağıran bileşen.
- **IClickable** — ClickRaycaster'ın ışının vurduğu objede çağırdığı arayüz.

**Konuşmacı notu:**
ClickRaycaster'ın tek bileşenle kurulumunu ve sağladığı kontrolü anlat. Işın atma sıklığındaki farkın jam ölçeğinde önem taşımadığını belirt. UI engellemesinin elle çözülmesi gerektiğini ve sınıfın projeye özel olduğunu hatırlat. Hazır yolla başlama kuralını vurgula. Demonun hazır yolu kullandığını söyle. 03_DOTween sahnesindeki EventSystem objesini ve kameradaki Physics Raycaster'ı göster, ardından ClickRaycaster koduna kısaca bak.

---
## Prefab: yirmi kopyayı bir kez düzelt
tür: vaka
süre: 3

- Prefab, tekrar kullanılan GameObject şablonudur.
- Sahnedeki örnekler prefab'a bağlı instance'lardır.
- Prefab değişince bağlı instance'lar ortak güncellemeyi alır.
- Prefab override, tek bir instance üzerinde şablondan farklı bırakılan değerdir.
- Prefab Variant, ana prefab'dan türeyip kendi kalıcı farklarını tutar.
- Normal düşmandan kırmızı, hızlı bir variant üret; ortak davranışı ana prefab'da bırak.

**Terimler**
- **Instance** — bir şablondan sahneye yerleştirilmiş çalışan örnek.
- **Prefab override** — bir instance üzerinde ana prefab'dan farklı ayarlanan değer.
- **Prefab Variant** — başka bir prefab'dan türeyen ve yalnız farklarını saklayan prefab.

**Vaka:** Sahneye kopyalanan 20 düşmanın collider ayarı yanlış ve hepsi tek tek düzeltiliyor. → **Çözüm:** Ortak yapıyı prefab'da düzelt; hızlı kırmızı düşmanı Prefab Variant olarak tut.

**Konuşmacı notu:**
Prefab yalnız kopyalama kolaylığı değildir; ortak değişikliğin tek kaynağıdır. Variant kullanınca normal ve hızlı düşmanın ortak component yapısı aynı kalır. Yalnız hız ve görsel gibi farklar variant üzerinde override olur. Bir instance'taki rastgele override'ların neden güncelleme beklerken sürpriz çıkarabileceğini göster.

---
## Rigging: modele hareket edecek bir iskelet kur
tür: anlatım
süre: 3

- Rig, modeli hareket ettiren iskelet ve bağlantılar bütünüdür.
- Bone parçaları skeleton adlı üst-alt ilişkili iskeleti oluşturur.
- Skinning, mesh köşelerini bone'lara bağlar.
- Weight, her köşenin hangi bone'dan ne kadar etkileneceğini belirler.
- Mixamo demosunda hedef akış: modeli yükle, işaretçileri yerleştir, animasyonu seç, Unity için indir.

**Terimler**
- **rig** — bir modeli hareket ettiren iskelet ve bağlantılar bütünü.
- **bone** — iskeletin hareket ettirilen parçası.
- **skinning** — mesh köşelerini iskelete bağlama işlemi.
- **weight** — bir mesh köşesinin bone'lardan etkilenme oranı.

**Konuşmacı notu:**
Rig'i kuklanın içindeki iskelet gibi göster. Weight bozuksa dirsek ve diz çevresinin ezilebileceğini anlat. Dersten önce Mixamo'yu dene. Olmazsa demo projedeki hazır rigli karaktere geç.

---
## Humanoid mi, Generic mi?
tür: karşılaştırma
süre: 3

| Seçim | Nerede kullanılır? | Sonuç |
|---|---|---|
| Humanoid | İki kolu, iki bacağı ve başı olan karakter | Avatar üzerinden retargeting yapar |
| Generic | Hayvan, araç, nesne veya farklı iskelet | Kendi bone hiyerarşisini kullanır |

- Modeli seçip `Import Settings > Rig > Animation Type` alanından türü belirle.
- Avatar, Unity'nin animasyon ile model iskeleti arasında kurduğu eşlemedir.
- Retargeting, aynı animasyonu farklı insansı karakterlerde yeniden kullanır.

**Terimler**
- **Avatar** — Unity'nin animasyon sistemi için oluşturduğu iskelet eşlemesi.
- **retargeting** — bir animasyonu başka bir uyumlu karaktere aktarma işlemi.

**Konuşmacı notu:**
İnsansı karakterde animasyon paylaşılacaksa Humanoid ile başla. Hayvan, araç ve kapı gibi yapılar için Generic seç. İki farklı insansı karakterde aynı yürüyüşü göster. Avatar eşlemesi eksikse retargeting sonucunun bozulacağını vurgula.

---
## Keyframe ile küpü döndür
tür: uygulama
süre: 4

- Animation penceresi, bir özelliğin zaman içindeki değişimini kaydeder.
- Record'u aç, zaman çizgisinde bir ana git ve Rotation değerini değiştir.
- Unity o anda bir keyframe oluşturur.
- Dopesheet zamanlamayı, Curves ise değişimin hızını ve yumuşaklığını gösterir.
- İlk Animation Clip oluşturulduğunda oluşan Animator ile clip geçişlerini yöneten Animator Controller'ı kontrol et.
- Küpü bir tur döndür ve clip'i döngüde oynat.

**Terimler**
- **keyframe** — bir özelliğin belirli andaki değerini saklayan anahtar kare.
- **Dopesheet** — keyframe'leri zaman satırlarında gösteren görünüm.
- **Curves** — değer değişimini eğri olarak gösteren görünüm.

**Konuşmacı notu:**
Animation ile Animator pencerelerini ayır. Önce iki keyframe ile sonucu üret. Sonra Curves görünümünde hızın nasıl değiştiğini göster. Animator Controller'ın otomatik oluşmasını dersten önce Unity 6.3 editöründe doğrula.

---
## Animation Event: doğru karede tepki ver
tür: anlatım
süre: 3

- Animation Event, clip'in belirli karesinde bir script fonksiyonu çağırır.
- Yürüyüşte ayak yere değdiği kareye adım sesi ekle.
- Çekiç temas ettiği karede ses, parçacık ve kamera sarsıntısı başlat.
- Event işaretçisini zaman çizgisinde doğru kareye yerleştir.
- Fonksiyonu taşıyan script, Animator'ın bağlı olduğu GameObject'te olmalıdır.

**Terimler**
- **Animation Event** — Animation Clip içinden belirli anda fonksiyon çağıran işaretçi.

**Konuşmacı notu:**
Event'i görsel hareket ile oyun tepkisini eşleştirmek için kullan. Çekiç daha hedefe varmadan sesi çalarsa etkinin zayıfladığını göster. Fonksiyon adı ile parametre tipi eşleşmelidir. Uyarı metnini ve fonksiyon görünürlüğünü dersten önce editörde dene.

---
## Blend Tree: animasyonları yumuşak karıştır
tür: anlatım
süre: 3

- Animator Controller, karakterin state'lerini ve aralarındaki transition'ları yönetir.
- Parameter, oyun kodundan gelen `Speed` gibi bir değeri Animator'a taşır.
- Karışım süresi olmayan transition, animasyonu bir anda değiştirir.
- Blend Tree, animasyonları Parameter değerine göre farklı ağırlıklarla karıştırır.
- 1D tek ekseni, 2D iki ekseni kullanır.
- Jamde 1D yürüme ve koşmayı, 2D ise hareket yönlerini karıştırabilir.

**Terimler**
- **Animator Controller** — state, transition ve Parameter akışını yöneten asset.
- **Parameter** — Animator davranışını oyun verisiyle kontrol eden değer.
- **Blend Tree** — birden çok animasyonu Parameter değerine göre karıştıran yapı.
- **Threshold** — her animasyonun karışımdaki konumunu belirleyen eşik.

**Konuşmacı notu:**
Threshold değerlerinin Idle, Walk ve Run ağırlıklarını nasıl etkilediğini göster. Damping ile `Speed` değişimini yumuşat. 1D ve 2D yapıyı tek örnekle ayır. Compute Thresholds davranışını dersten önce editörde dene. Öğrenci sorarsa, script’in kurduğu Locomotion’un gizleme bayrağı kapalı olduğundan Project’te controller’ın oku altında göründüğünü söyle. Elle eklenen Blend Tree, state ve transition’lar gibi gizlidir; arayüzde görünürlük ayarı yoktur. Çalışma farkı yoktur; görünen blend tree’yi başka state’in Motion alanına sürükleyebilirsin.

---
## Demo: küpten karaktere animasyon
tür: demo
süre: 6

- `07_Animasyon` sahnesinde Animation penceresindeki keyframe'leri göster.
- Dönen küpte Dopesheet ile Curves görünümünü karşılaştır.
- Çekiç vuruşunda Event ile ses, parçacık ve kamera sarsıntısını tetikle.
- `08_Karakter` sahnesinde Idle ve Walk arasında geçiş yap.
- `08_Karakter` sahnesinde Blend Tree ile doğrudan geçişi karşılaştır.
- Aynı animasyonu ikinci Humanoid karakterde oynatarak retargeting'i göster.
- Generic modeli ve yürüyüşteki adım sesi Event'lerini karşılaştır.

**Demo:** `JamDemo/07_Animasyon` keyframe ve çekiç Event'i; ardından `JamDemo/08_Karakter` Humanoid, Generic, retargeting ve adım sesi akışı.

**Konuşmacı notu:**
Önce sonucu oynat, sonra Animation penceresini aç. Çekiç karesindeki Event'i kısa süre durdurup tepki zincirini göster. Karakter sahnesinde iki Humanoid modelin Avatar'larını karşılaştır. Generic modelde animasyon paylaşımının aynı biçimde çalışmadığını belirt.

---
## Scene: ortak dosya, ortak risk
tür: vaka
süre: 2

- Scene, menü ya da bölüm gibi GameObject düzenini tutan dosyadır.
- Aynı scene dosyasını iki kişi değiştirirse Git birleştirmesi zorlaşabilir.
- İşi prefab'lara böl; kişileri farklı prefab veya sahnelere ayır.
- Sık kaydet, küçük değişiklikleri düzenli paylaş.
- Menü, oynanış ve test alanlarını ayrı scene'lerde tutmak çatışmayı azaltır.

**Terimler**
- **Scene** — oyunun belirli bir bölümündeki GameObject düzenini saklayan dosya.
- **Git çatışması** — iki değişikliğin aynı dosyanın aynı bölümünde otomatik birleşememesi.

**Vaka:** İki kişi aynı sahneyi düzenliyor; akşam değişiklikler Git'te çakışıyor. → **Çözüm:** Sorumluluğu prefab ve ayrı scene dosyalarına böl, aynı dosyada eşzamanlı çalışmayı azalt.

**Konuşmacı notu:**
Unity scene dosyası ekipte ortak bir darboğaz olabilir. Çözüm, hiç kimsenin scene'e dokunmaması değil; işi daha küçük asset'lere bölmektir. Sanatçı bir prefab üzerinde, programcı başka bir prefab veya test scene'i üzerinde çalışabilir. Sabah kimin hangi dosyaya sahip olduğunu söylemek, akşam zor bir birleştirmeden daha ucuzdur.

---
## Asset, ScriptableObject ve .meta
tür: anlatım
süre: 3

- Asset, Project penceresindeki model, doku, ses, prefab, script ve benzeri her dosyadır.
- ScriptableObject, sahnede durmadan veri taşıyan özel bir asset türüdür.
- Silah değerleri, bölüm ayarları veya ortak oyun durumu için kullanılabilir.
- `.meta`, asset'in GUID (Globally Unique Identifier, küresel benzersiz kimlik) değerini ve import ayarlarını taşır.
- Asset'i Unity dışından taşıma ya da `.meta` dosyasını Git dışında bırakma.
- GUID koparsa scene ve prefab referansları kaybolabilir.

**Terimler**
- **GUID** — Unity'nin bir asset'i yolu değişse bile tanımak için kullandığı benzersiz kimlik.
- **Import ayarı** — dışarıdan gelen asset'in Unity projesine nasıl dönüştürüleceğini belirleyen ayar.
- **Referans** — bir asset ya da component'in başka bir nesneyi işaret eden bağlantısı.

**Konuşmacı notu:**
Project penceresindeki her şey aynı tür değildir ama hepsi asset olarak yönetilir. ScriptableObject, aynı veriyi birçok scene ve prefab arasında paylaşmak için kullanışlıdır. Rebound geliştiricisi oyun durumu ve event yönetiminde ScriptableObject kullandığını yazmıştır. `.meta` dosyası görünmez bir ek değil; bağlantıların kimlik kartıdır.

---
## Paket nereden geliyor?
tür: karşılaştırma
süre: 2

| Kaynak | Ne bulursun? | Nasıl gelir? |
|---|---|---|
| Unity Registry | Unity'nin resmi paketleri | Package Manager içinden |
| Asset Store | Unity ve üçüncü taraf asset'ler | My Assets üzerinden |
| OpenUPM / Git URL (Uniform Resource Locator, web adresi) | Kayıt dışı topluluk paketleri | `+` menüsünden adresle |

- Package Manager, projedeki paketleri eklediğin, kaldırdığın ve incelediğin penceredir.
- Kaynağı bilmediğin paketi jam ortasında projeye ekleme.
- Paket sürümünü ve render pipeline uyumunu başlamadan kontrol et.

**Terimler**
- **Package Manager** — Unity paketlerini yöneten editör penceresi.
- **Unity Registry** — Unity'nin resmi paket kayıt kaynağı.
- **Asset Store** — hazır asset ve araçların sunulduğu Unity mağazası.
- **OpenUPM** — topluluk Unity paketleri için kullanılan bağımsız kayıt kaynağı.

**Konuşmacı notu:**
“Paket” tek bir kaynaktan gelen tek bir ürün türü değildir. Input System gibi resmi paketler Unity Registry'de, DOTween gibi üçüncü taraf araçlar Asset Store'da bulunabilir. OpenUPM ve Git URL ile eklenen paketlerde bakım ve uyumluluk sorumluluğu daha çok ekibe kalır. Jam başlamadan temel paketleri kurup küçük bir build almak güvenli bir adımdır.

---
## Built-in, URP, HDRP
tür: karşılaştırma
süre: 2

| Render pipeline | Kısa tanım | Bu proje |
|---|---|---|
| Built-in | Unity'nin eski yerleşik çizim hattı | Kullanılmıyor |
| URP | Mobil, Web ve PC hedefli genel amaçlı hat | Unity 6.3 projesinin seçimi |
| HDRP (High Definition Render Pipeline, yüksek çözünürlüklü görüntü oluşturma hattı) | Yüksek görsel kaliteyi hedefleyen daha ağır hat | Jam kapsamı dışında |

- Render pipeline, sahnenin ekrana nasıl çizileceğini belirler.
- Farklı pipeline için hazırlanmış material ve shader'lar doğrudan uyumlu olmayabilir.

**Terimler**
- **Render pipeline** — sahnedeki veriyi ekrandaki kareye dönüştüren çizim sistemi.
- **URP** — Unity'nin genel amaçlı görüntü oluşturma hattı.
- **HDRP** — yüksek görsel kalite hedefleyen görüntü oluşturma hattı.
- **Built-in** — Unity'nin eski yerleşik render pipeline'ı.

**Konuşmacı notu:**
Pipeline seçimi yalnız görsel kalite düğmesi değildir; shader ve material uyumluluğunu etkiler. Bu demo Unity 6.3 ve URP kullanıyor. Jam ortasında pipeline değiştirmek geniş kapsamlı bir karar olur. Asset indirirken hangi pipeline için üretildiğine bakın.

---
## Vaka: Play Mode'da yaptım, kayboldu
tür: vaka
süre: 3

- Play Mode, oyunu editör içinde çalıştırdığın deneme durumudur.
- Play sırasında scene ve Inspector değerlerinde yaptığın değişiklikler durunca geri alınır.
- Deneme için değer değiştir; doğru değeri not al ve Play sonrasında uygula.
- Editörün Play Mode renk tonunu belirgin yaparak durumu görünür kıl.
- Kalıcı düzenleme yapmadan önce Play düğmesinin açık olup olmadığını kontrol et.

**Terimler**
- **Play Mode** — oyunun Unity Editörü içinde çalıştırıldığı test durumu.
- **Inspector değeri** — seçili component'in Inspector üzerinden düzenlenen alanı.

**Vaka:** Hareket hızını Play sırasında ayarladın; Stop'a basınca eski değer geri geldi. → **Çözüm:** Play Mode'u deney alanı say, seçtiğin değeri Play sonrasında kalıcı olarak uygula.

**Konuşmacı notu:**
Bu tuzağı yalnız anlatma; hızı değiştirip Stop'a basarak canlı göster. Kaybolan değişiklik bir hata değil, Play Mode'un beklenen davranışıdır. Renk tonunu belirginleştirmek özellikle yorgun jam saatlerinde işe yarar. Bu slaytta genel bilgi olarak geçen kopyala-yapıştır kısayollarına güvenmeden temel alışkanlığı öğret.

---
# SÖZLÜK

- **Animation Event** — Animation Clip içinden belirli anda fonksiyon çağıran işaretçi.
- **Animator Controller** — Animation Clip'ler arasındaki durumları ve geçişleri yöneten asset.
- **Avatar** — Unity'nin animasyon sistemi için oluşturduğu iskelet eşlemesi.
- **bone** — iskeletin hareket ettirilen parçası.
- **Curves** — animasyon değerlerinin zaman içindeki değişimini eğri olarak gösteren görünüm.
- **Dopesheet** — keyframe'leri zaman satırlarında gösteren görünüm.
- **Generic** — kendi bone hiyerarşisini kullanan Unity animasyon türü.
- **Humanoid** — insansı iskeleti Avatar üzerinden eşleyen Unity animasyon türü.
- **keyframe** — bir özelliğin belirli andaki değerini saklayan anahtar kare.
- **retargeting** — bir animasyonu başka bir uyumlu karaktere aktarma işlemi.
- **rig** — bir modeli hareket ettiren iskelet ve bağlantılar bütünü.
- **skeleton** — bone'ların üst-alt ilişkili iskelet yapısı.
- **skinning** — mesh köşelerini iskelete bağlama işlemi.
- **SOLID** — nesne yönelimli tasarımın beş ilkesinin baş harfleri; bu slaytta S, yani tek sorumluluk öne çıkar.
- **weight** — bir mesh köşesinin bone'lardan etkilenme oranı.
