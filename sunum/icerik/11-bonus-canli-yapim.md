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

1. **GameObject > 3D Object > Cube** ile bir küp ekle.
2. Küpü seçip **Window > Animation** penceresini aç.
3. `CubeSpin` clip'ini oluştur ve **Record**'u aç.
4. İlk karede **Rotation Y = 0**, son karede **Rotation Y = 360** kaydet.
5. Event satırına sağ tıkla, **Add Animation Event** seç ve **Function** alanına ses fonksiyonunu ata.
6. **Play** ile dönüşü ve event anındaki sesi izle.

**Demo:** Küp bir tur dönerken belirlenen karede kısa bir ses çalsın.

**Konuşmacı notu:**
Beklenen sonuç keyframe ile dönüş ve Animation Event ile tek ses tetiklenmesidir; clip oluşturmayı, tam tur dönüşü ve ses fonksiyonunu dersten önce dene, sorun çıkarsa hazır clip ile devam et.

---
## UI Builder'da kayan can barı
tür: demo
süre: 4

1. **Window > UI Toolkit > UI Builder** penceresini aç.
2. **File > New** ile bir UXML oluştur.
3. **Library** panelinden iç içe iki **VisualElement** ekle.
4. Öğelere `health-bar` ve `health-fill` sınıflarını ver.
5. `health-fill` seçicisinde **Size > Width** ve **Transition Animations > Duration** ayarla.
6. **Preview** açıkken **Width** değerini azalt ve geçişi izle.

**Demo:** Can doluluğu aniden sıçramak yerine yatay olarak kayarak azalsın.

**Konuşmacı notu:**
Beklenen sonuç USS transition ile yumuşakça kısalan bir can barıdır; alan adları farklı görünürse dersten önce denediğin hazır USS dosyasını aç.

---
## DOTween ile vuruş hissi
tür: demo
süre: 3

1. Küpe ve kameraya aynı anda kısa bir tepki ver.
2. Yeni vuruştan önce küpteki eski tween'i durdur.
3. Vuruş anında şu üç satırı çalıştır.

```csharp
transform.DOKill();
transform.DOPunchScale(Vector3.one * .2f, .15f, 8, .5f);
Camera.main.transform.DOShakePosition(.15f, .3f, 10);
```

**Demo:** Tuşa basınca küp kısa süre büyüyüp geri dönsün ve kamera hafifçe sarsılsın.

**Konuşmacı notu:**
Beklenen sonuç tek girdide okunur bir vuruş tepkisidir; tepki birikirse önce `DOKill()` çağrısının çalıştığını kontrol et.

---
## Global Volume ile atmosfer kur
tür: demo
süre: 3

1. **GameObject > Volume > Global Volume** seç.
2. **Volume > Profile > New** ile profil oluştur.
3. **Add Override** içinden **Bloom** ekle.
4. **Add Override** içinden **Vignette** ekle.
5. Değiştireceğin parametrelerin solundaki kutuları işaretle.
6. **Intensity** değerlerini açıp kapatarak farkı göster.

**Demo:** Aynı sahne Bloom ile daha parlak, Vignette ile daha odaklı görünsün.

**Konuşmacı notu:**
Beklenen sonuç iki ayarla belirgin bir atmosfer farkıdır; efekt görünmezse kameradaki post-process ayarını dersten önce dene ve canlıda önce override kutularını kontrol et.

---
## Hazır su shader'ını okuyup ayarla
tür: demo
süre: 4

1. **Package Manager > Shader Graph > Samples** yolunu aç.
2. **Production Ready Shaders** örneğini derste içe aktar.
3. Örnekteki URP su sahnesini aç ve su material'ini seç.
4. Shader Graph'ta **Scene Depth**, **Fresnel Effect** ve kayan normal akışını bul.
5. Material'deki açık renk ve dalga ayarlarını değiştir.
6. **Game** view'da önceki ve sonraki görünümü karşılaştır.

**Demo:** Hazır su efektinin birkaç material ayarıyla sahneye nasıl uyarlandığını göster.

**Konuşmacı notu:**
Production Ready Shaders projede hazır değildir. Derste canlı içe aktar. Sample yolunu ve URP sahnesini dersten önce dene. Açılmazsa demo projesindeki elle yazılmış HLSL su shader'ını göster.

---
## Mixamo karakterinde Idle'dan Walk'a geç
tür: demo
süre: 5

1. Karakteri Mixamo'ya yükle.
2. Otomatik rig için çene, bilekler, dirsekler, dizler ve kasık işaretçilerini yerleştir.
3. Animasyonu seç ve FBX (Filmbox, 3B model ve animasyon dosya biçimi) for Unity olarak indir.
4. FBX'i **Assets** içine al ve **Rig > Animation Type > Humanoid** seç.
5. `Idle` ve `Walk` clip'lerini **Animator Controller** içine koy.
6. `Idle` durumundan `Walk` durumuna geçiş kur ve **Play** ile izle.

**Demo:** Aynı Humanoid karakter önce beklesin, sonra yürüyüş animasyonuna geçsin.

**Konuşmacı notu:**
Kaynakta [T] veya [D] işaretli Mixamo, indirme ve Unity adımlarını dersten önce dene. Mixamo çalışmazsa demo projedeki hazır Kenney karakterine geç.

---
## Tek cümleyle sahneye nesne eklet
tür: demo
süre: 3

1. Unity Editor ile MCP bağlı ajanı yan yana aç.
2. Ajana şu tek isteği gönder.
3. “Boş sahneye bir Plane, üstüne kırmızı bir Cube ve sahneyi gören bir Camera ekle.”
4. Ajanın sahnede oluşturduğu nesneleri **Hierarchy** içinde kontrol et.
5. **Console** penceresinde hata olmadığını doğrula.
6. Sahneyi kaydet ve sonucu **Game** view'da göster.

**Demo:** Tek istek cümlesi sahnede görülebilir ve düzenlenebilir nesnelere dönüşsün.

**Konuşmacı notu:**
Beklenen sonuç ajanın Unity sahnesini MCP üzerinden değiştirmesidir; bağlantıyı dersten önce dene, koparsa aynı isteği elle uygulayıp ajanın yapacağı adımları anlat.
