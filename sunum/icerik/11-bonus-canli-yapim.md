# BÖLÜM: Bonus — Süre Kalırsa Birlikte Yapalım

---
## Bonus: boş sahneden çalışan örneğe
tür: bölüm
süre: 1

- Her mini yapım tek başına uygulanabilir.
- En kısa ve en görsel örneklerden başlayacağız.
- Hedef, aynı adımları jamde tekrar edebilmek.

**Konuşmacı notu:**
Beklenen sonuç öğrencilerin hazır demoların arkasındaki küçük yapım adımlarını görmesidir; süre azsa sıradaki slayda geçmeden bölümü bitir.

---
## Küpü döndür, doğru anda sesi çal
tür: demo
süre: 5
video: video/14-ses.mp4
video: video/14-ses-sonuc.mp4 | Sonuç | ses

1. GameObject > 3D Object > Cube ile küp ekle. Window > Animation penceresini aç. CubeSpin clip'ini oluştur ve Record'u aç.
2. İlk karede Rotation Y = 0, son karede Rotation Y = 360 kaydet.
3. Ses için hazır Footstep Audio bileşenini küpe ekle.
4. Footstep Audio üzerindeki Audio Source alanına aynı objedeki Audio Source'u sürükle.
5. Clips listesini aç ve boyutu 1 yap. Assets/JamDemo/ThirdParty/KenneyImpactSounds içinden bir footstep sesi sürükle.
6. Animation Event satırına sağ tıkla ve Add Animation Event seç. Function olarak Footstep seç.
7. Event Data alanlarına dokunma. Footstep fonksiyonu Animation Event'i parametre olarak alır; Unity bunu kendisi verir.
8. Play'e bas. Dönüşü ve event anındaki sesi izle.

- Sık hata: Ses gelmiyorsa Clips listesi veya Audio Source alanı boş olabilir; script uyarı vermeden çıkar.

**Demo:** Küp dönerken Animation Event anında footstep sesi çalar.

**Konuşmacı notu:**
Footstep için Animation Event parametresini Unity verir; Event Data alanlarını değiştirme. Ses gelmezse Clips listesini ve Audio Source alanını kontrol et. Bu alanlar boşsa script uyarı vermeden çıkar.
Yapım videosunda Animation penceresinde küpün Y dönüşü kaydediliyor, Footstep Audio ve klip bağlanıp Animation Event üzerinden Footstep seçiliyor. Tıklayınca sesli sonuç klibi açılıyor; Play'de küp dönüyor, event anında adım sesi çalıyor.
Yapım videosu **Play**’e basılmadan biter; **Play** sonucu ve ses alttaki sonuç klibindedir.

---
## UI Builder'da kayan can barı
tür: demo
süre: 7
video: video/15-can-bari.mp4
video: video/15-can-bari-sonuc.mp4

1. Window > UI Toolkit > UI Builder aç. Viewport'un sol üstünde File > New seç. File > Save As ile UXML'i kaydet.
2. StyleSheets panelinin sol üstündeki + işaretinin yanındaki oka bas. Create New USS seç ve kaydet. Stil dosyası olmadan Add new selector kutusu çalışmaz.
3. Library > Standard > Containers bölümünden Visual Element'i Viewport'a sürükle. İkinci Visual Element'i Hierarchy'de birincinin üstüne bırak. İç içe göründüklerini kontrol et.
4. Library'den sürüklenen her Visual Element'in kendi üstüne yazılan Flex Grow = 1 değerini kaldır. Grow'a sağ tıkla ve Unset seç. İç öğe için de aynısını yap. Bu değeri kaldırmazsan dış öğe dikeyde bütün alanı doldurur.
5. Dış öğeyi seç. Inspector'daki StyleSheet bölümünde Style Class List kutusuna health-bar yaz. Nokta kullanma. Add Style Class to List düğmesine bas. İç öğeye aynı yolla health-fill ekle.
6. StyleSheets panelindeki Add new selector kutusuna .health-bar yaz ve Enter'a bas. Seçicide nokta kullan. Noktasız yazarsan öğe türü seçicisi olur ve hiçbir şeyi etkilemez. Sınıf listesine noktasız, seçiciye noktalı yaz.
7. .health-bar seçicisinde Size > Width değerini 300 px, Height değerini 24 px yap. Background > Color için koyu gri seç.
8. .health-fill seçicisinde Size > Width değerini 100 %, Height değerini 100 % yap. Background > Color için kırmızı seç. Transition Animations bölümünde Property değerini "all" bırak. Duration değerini 0.3 s yap ve Easing için Ease seç.
9. Add new selector kutusuna .health-bar:hover .health-fill yaz ve Enter'a bas. Bu seçicide yalnız Size > Width değerini 30 % yap. Transition Animations'a dokunma.
10. Viewport'un sağ üstündeki Preview'a bas. Fareyi barın üstüne getir. Kırmızı dolgunun 0.3 saniyede %30'a kısaldığını izle. Fareyi çek ve dolgunun aynı sürede geri uzadığını izle. Preview'dan çıkmak için tekrar bas.

- Sık hata: Bar bütün alanı kaplıyorsa öğeye yazılmış Flex Grow değerini kaldır. Grow'a sağ tıkla ve Unset seç.
- Sık hata: Bar hiç görünmüyorsa sınıfın öğeye eklendiğini ve seçicide nokta bulunduğunu kontrol et.
- Sık hata: Add new selector bir şey eklemiyorsa stil dosyası oluştur.
- Sık hata: Fare üstüne gelince hiçbir şey olmuyorsa Preview'ı aç.
- Sık hata: Geçiş yalnız bir yönde oynuyorsa Duration hover seçicisine konmuş. Duration'ı .health-fill seçicisine taşı. Geçiş süresi öğenin her zaman geçerli kuralından okunur; hover seçicisindeki süre fare çekilince ortadan kalkar.
- Sık hata: Height 24px tutmaz; genişlik tutar.

**Demo:** Fare barın üstündeyken kırmızı dolgu yumuşakça kısalır, fare çekilince yumuşakça uzar ve arkada koyu gri boşluk görünür.

**Konuşmacı notu:**
Yedek olarak 02_UIToolkit sahnesindeki HUD'un hazır stil dosyasında .health__fill can barı kuralını açıp göster.
Videoda UI Builder'da UXML, USS açılıyor; iç içe iki Visual Element'e health-bar, health-fill sınıfları atanıp hover seçicisi yazılıyor. Sonuç klibinde fare barın üstüne gelince kırmızı dolgu yumuşakça kısalıyor.

---
## DOTween ile vuruş hissi
tür: demo
süre: 5
video: video/16-vurus.mp4
video: video/16-vurus-sonuc.mp4

1. Temiz sahneye Cube ekle. Collider kendiliğinden gelir.
2. GameObject > UI > Event System ekle. Gerekirse Replace with InputSystemUIInputModule düğmesine bas.
3. Main Camera'ya Physics Raycaster ekle.
4. Project > Create > Scripting > MonoBehaviour Script ile HitFeel adında script oluştur. Verilen kodu yapıştır ve script'i küpe ekle.
5. Küpte Event Trigger > Add New Event Type > PointerClick > + yolunu izle. Küpü boş kutuya sürükle. HitFeel > Hit seç.
6. Play'e bas ve küpe tıkla. Küpün kısa süre büyüdüğünü ve kameranın hafif sarsıldığını izle.
7. Hızlı tıkla. Ölçeğin ve kameranın yerine döndüğünü kontrol et.

- Sık hata: Hit public olmalı; yoksa Event Trigger listesinde görünmez.

```csharp
using DG.Tweening;
using UnityEngine;

public class HitFeel : MonoBehaviour
{
    public void Hit()
    {
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * .2f, .15f, 8, .5f);

        var cam = Camera.main.transform;
        cam.DOKill(true);
        cam.DOShakePosition(.15f, .3f, 10);
    }
}
```

**Demo:** Küp tıklanınca kısa süre büyür, kamera hafif sarsılır ve hızlı tıklamada ikisi de yerine döner.

**Konuşmacı notu:**
DOKill(true) yarım kalan tween'i önce bitirir. Bu olmazsa hızlı tıklamada küp yanlış ölçekte kalır, kamera kayar. Hit fonksiyonu küpün ölçeğini DOPunchScale ile, kamerayı DOShakePosition ile sarsar.
Yapım videosunda küpe Event Trigger ve Hit script'i bağlanıyor; DOKill, DOPunchScale ve DOShakePosition satırları yazılıyor. Sonuç klibinde küpe tıklayınca küp büyüyüp geri dönüyor ve kamera sarsılıyor.
Videodaki `DOTween` script adı, kütüphanenin kendi sınıfıyla çakışır. Öğrencilere `HitFeel` gibi başka bir ad verdir.

---
## Global Volume ile atmosfer kur
tür: demo
süre: 3
video: video/17-volume.mp4
video: video/17-volume-sonuc.mp4

1. **GameObject > Volume > Global Volume** ile Global Volume ekle.
2. **Volume > Profile > New** ile profil oluştur.
3. **Add Override** ile **Chromatic Aberration**, **Lens Distortion** ve **Shadows Midtones Highlights** ekle. **Chromatic Aberration > Intensity** değerini `0.589` yap.
4. **Film Grain** ekle. **Type** listesini aç. **Intensity** ve **Response** değerlerini ayarla.
5. **Vignette** ekle. **Color** siyah, **Intensity** `0.218` olsun. Değiştirdiğin tüm parametrelerin sol kutularını işaretle.
6. **Lighting > Environment** içinde ortam ve gölge rengini mavi tonuna çek. **Other Settings** içinde **Fog** aç. Modu **Exponential Squared** yap. **Density** değerini yaklaşık `0.01` değerinden `0.089` değerine çıkar.
7. **Main Camera** arka plan rengini siyah yap. **Post Processing** kutusu açık olsun. **Game view** karanlık görünür.
8. **GameObject > Light > Spot Light** ekle. Işığı bir küpün üstüne taşı. **Inner / Outer Spot Angle** yaklaşık `36.3 / 57.6` olsun. **Intensity** `5.44`, **Range** `7.37` olsun. **Spot Light** nesnesinin **Light** bileşeninde **Shadow Type** değerini `Soft Shadows` yap.

**Demo:** Aynı sahnenin karanlık, sisli, kenarları hafif bozuk ve spot ışıklı görünümünü sonuç klibinde göster.

**Konuşmacı notu:**
Unity 6.3 URP sahnesinde birkaç küp ve ışık var.
Global Volume efektleri, sis ve Spot Light birlikte ayarlanıyor.
Sonuç klibinde sahne karanlık, sisli, kenarları hafif bozuk ve spot ışıklı görünüyor.
Efekt görünmezse kameradaki **Post Processing** kutusunu ve değiştirilen parametrelerin override kutularını kontrol et.
Videoda gölge açılmıyor; öğrencilere Shadow Type değerini Soft Shadows yapmalarını ayrıca söyle.

---
## Hazır su shader'ını okuyup ayarla
tür: demo
süre: 4
video: video/18-su.mp4

1. Unity 6.3 URP’de boş sahneyle başla. **Window > Package Manager** aç. Soldan **Shader Graph** seç. **Samples** sekmesinde **Production Ready Shaders** için **Import** seç. İçe aktarma tamamlanana kadar bekle.
2. **Project** penceresinde `Assets > Samples > Shader Graph > 17.3.0 > Production Ready Shaders > Scenes` klasörüne git. `URPProductionReadyShaders` sahnesini aç. Kök obje `LevelContent` adındadır.
3. **Scene view**’da zemin, kaya, hava durumu ve su bölümlerini gez. `LevelContent` altındaki su yüzeyi olan bir `Plane` objesini seç.
4. **Mesh Renderer** bölümündeki `WaterLake` materyalini incele. Shader, **Shader Graphs** altındaki bir su shader’ıdır. **Surface Inputs** bölümünü aç.
5. **Color** rengini açık krem `E5E9CE` değerinden açık mavi-gri `D7E2EC` değerine değiştir.
6. **DepthColor** rengini koyu zeytin `292A20` değerinden koyu lacivert `151625` değerine değiştir.
7. **OpaqueDepth** değerini `4` değerinden `12.7` değerine çıkar.

**Demo:** Suyun koyu, derin ve mavi görünümünü **Scene view**’da aynı açıdan önceki haliyle karşılaştır.

**Konuşmacı notu:**
Örneği dersten önce içe aktar ya da içe aktarma süresini önceden ölç.
`URPProductionReadyShaders` sahnesini aç.
Videoda değişen üç ayarı söyle: **Color**, **DepthColor**, **OpaqueDepth**.
**RippleScale** ve **RippleSpeed** videoda değişmedi. İstenirse **RippleSpeed** ayarını canlı dene.
**Scene Depth** ve **Fresnel Effect** videoda gösterilmiyor. İstenirse `WaterStream` graph’ında göster.
**Game view**’da su görünmüyor; kamera başka yere bakıyor. Karşılaştırmayı **Scene view**’da yap.
Yedek olarak `04_Shader` sahnesindeki elle yazılmış HLSL suyu göster.
Bu slaytta ayrı sonuç klibi yok.

---
## Mixamo karakterinde Idle'dan Walk'a geç
tür: demo
süre: 5
ek: evet

1. Karakteri Mixamo'ya yükle.
2. Otomatik rig için çene, bilekler, dirsekler, dizler ve kasık işaretçilerini yerleştir.
3. Animasyonu seç ve FBX (Filmbox, 3B model ve animasyon dosya biçimi) for Unity olarak indir.
4. FBX'i **Assets** içine al ve **Rig > Animation Type > Humanoid** seç.
5. `Idle` ve `Walk` clip'lerini **Animator Controller** içine koy.
6. `Idle` durumundan `Walk` durumuna geçiş kur ve **Play** ile izle.

**Demo:** Aynı Humanoid karakter önce beklesin, sonra yürüyüş animasyonuna geçsin.

**Konuşmacı notu:**
Kaynakta [T] veya [D] işaretli Mixamo, indirme ve Unity adımlarını dersten önce dene. Mixamo çalışmazsa demo projedeki hazır Kenney karakterine geç.
Bu slaydı bu derste atlıyoruz. Süre kalırsa veya isterseniz sonda bakarız.

---
## Tek cümleyle sahneye nesne eklet
tür: demo
süre: 3
ek: evet

1. Unity Editor ile MCP bağlı ajanı yan yana aç.
2. Ajana şu tek isteği gönder.
3. “Boş sahneye bir Plane, üstüne kırmızı bir Cube ve sahneyi gören bir Camera ekle.”
4. Ajanın sahnede oluşturduğu nesneleri **Hierarchy** içinde kontrol et.
5. **Console** penceresinde hata olmadığını doğrula.
6. Sahneyi kaydet ve sonucu **Game** view'da göster.

**Demo:** Tek istek cümlesi sahnede görülebilir ve düzenlenebilir nesnelere dönüşsün.

**Konuşmacı notu:**
Beklenen sonuç ajanın Unity sahnesini MCP üzerinden değiştirmesidir; bağlantıyı dersten önce dene, koparsa aynı isteği elle uygulayıp ajanın yapacağı adımları anlat. Bu demonun yedek videosu AI bölümündeki "Demo: Unity MCP'yi canlı bağla" slaytında; yedek video orada.
