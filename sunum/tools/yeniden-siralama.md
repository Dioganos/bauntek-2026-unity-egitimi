# Yeniden sıralama haritası

Kaynak (yedek, dokunulmadı): `icerik-1a.md`, `icerik-1b.md`, `icerik-1c.md`, `icerik-2.md`.
Yeni konum: `sunum/icerik/*.md` (build ada göre sıralı okur). Toplam 96 slayt + 4 sözlük bölümü.
`02-sektor.md` ve `05-ai-ve-oyun.md` bilerek yok; Codex yazacak.

Bölüm başlıkları: bölünen bölümlerin her parçasına aynı `# BÖLÜM:` satırı konuldu (06 içinde ve 01/07 arasında). Adlarını Codex düzeltecek.

## 01-giris.md (2 slayt)
- Bugünün haritası — 1a
- Amaç: her şeyi bilmek değil — 1a

## 03-ai-bugun.md (4 slayt)
- Aynı amaç, beş farklı çalışma biçimi — 1b
- Sohbet botu cevaplar, ajan iş yapar — 1b
- Asset üretirken araç değil, kullanım hakkı da seçersin — 1b
- Bir araçtan çalışma sistemine — 1b

## 04-benim-duzenim.md (15 slayt, 1c'nin tamamı)
- Körü körüne kullanınca ne bozulur?
- Tek kahraman değil, küçük bir ekip
- Bir iş ekipte nasıl ilerler?
- Bu işi hangi seviyeye verirsin?
- Kota doldu: sorun modelde mi?
- Token ekonomisi: adım × bağlam
- Dört hafıza, dört ayrı iş
- Kaliteyi prompt değil, boru hattı artırır
- Skill, wrapper ve iki motorlu çalışma
- Orkestrasyon: dürüst bilanço
- Ne zaman ekip kurma?
- Bu sunum nasıl yapıldı? Araştırma turu
- Bu sunum nasıl yapıldı? İlk deneme düştü
- Jam için minimum düzen
- Jam boyunca duvarda dursun

## 06-unity-ai.md (13 slayt)
Önce 1a'daki Unity CLI bölümü (`# BÖLÜM: Unity CLI`), sonra 1b parçası (`# BÖLÜM: AI BAŞLANGIÇ — ARAÇLAR`).
- Unity CLI — Tekrarlanan İşi Komuta Çevirmek — 1a
- Komut satırı neden var? — 1a
- İki kopyalanabilir komut — 1a
- Yeni `unity` aracı ve klasik batchmode — 1a
- Kural dosyası: projeye bırakılan brifing — 1b
- Aynı istek, iki farklı sonuç — 1b
- MCP: AI'a araç takan ortak fiş — 1b
- Demo: Unity MCP'yi canlı bağla — 1b
- Unity AI: Editörün içindeki seçenek — 1b
- Vaka: AI doğru dili, yanlış Unity'yi konuşuyor — 1b
- Vaka: kod çalıştı, proje dağıldı — 1b
- Jam düzeni: küçük istek, hızlı geri bildirim — 1b
- Ajan çalışırken emniyet kemeri — 1b

## 07-yapim-surecleri.md (4 slayt, 1a)
- 48 saatlik gerçeklik
- Jam dili: fikirden oynanışa
- Jam dili: üretimden öğrenmeye
- Rebound: iki haftada tek güçlü döngü

## 08-unity.md (12 slayt, 1a Unity Girişi bölümü)
- Unity Girişi — Nesne, Davranış, Sahne
- Editörde nereye bakıyorum?
- GameObject + Component + Transform
- Yaşam döngüsünü adım adım yak
- Küçük component, açık sorumluluk
- Demo: component ekle, davranış değişsin
- Prefab: yirmi kopyayı bir kez düzelt
- Scene: ortak dosya, ortak risk
- Asset, ScriptableObject ve .meta
- Paket nereden geliyor?
- Built-in, URP, HDRP
- Vaka: Play Mode'da yaptım, kayboldu

## 09-teknik-konular.md (40 slayt, icerik-2)
UI Toolkit (10): Jamde neden UI Toolkit? · Bir arayüzün üç parçası · Flexbox: koordinat değil, ilişki · Flexbox oyun alanı · UI Toolkit mi, uGUI mi? · Vaka: can barı her ekranda kayıyor · Stil ve durum: hover tek yerde · Veriyi ekrana bağlamak · Demo: menüden HUD'a · UI Toolkit'te hızlı teşhis
DOTween (9): Çalışıyor ama hissedilmiyor · Aynı mesafe, beş farklı his · Ease laboratuvarı · Bir satırdan bir harekete · Sequence: küçük bir koreografi · Vaka: vuruş hissi yok · UI Toolkit öğesini tween etmek · Demo: eğriden sandığa, sandıktan oyuna · DOTween tuzakları
Shader (10): Shader neden var? · Mesh, material, shader, texture · GPU hattı: vertex'ten fragmente · Kod mu, Shader Graph mı? · Beş yaygın shader deseni · Dissolve laboratuvarı · Kod yalnız tetiklesin · Demo: aynı fikir, iki üretim yolu · Rebound: boyama shader'ından performans dersine · Shader tuzakları
Post Process (6): Post process neyi çözer? · Volume dili · Atmosfer mikseri · Vaka: efekt görünmüyor · Demo: Global, Local ve hasar darbesi · Post-process bütçesi
URP Çizim Sırası (5): “Neden bunun arkasında?” sorusu · URP'de bir karenin ana sırası · Kareyi katman katman kur · Vaka: saydam objeler birbirini yiyor · Demo: Frame Debugger ile kareyi durdur

## 10-kapanis.md (6 slayt, icerik-2 Kapanış bölümü)
- Kapanış — Jamde Güvenli Son Kilometre
- Jam teknik kontrol paneli
- Web build için güvenli çizgi
- En sık düşülen yedi hata
- Kaynaklar: doğru yere geri dön
- Bir sonraki adım: küçük bir dikey dilim

## 99-sozluk.md
Dört `# SÖZLÜK` bölümü art arda: 1a, 1b, 1c, icerik-2 (sırasıyla). Metin aynen.

## Belirsizdi, ben seçtim
- 48 saatlik gerçeklik → 07 (1a'daki "jam gerçekleri" olarak okudum; 01'e almadım).
- Jam dili (iki slayt) → 07 ("sektör ve jam dili" listesinde).
- Bir araçtan çalışma sistemine (1b) → 03: 1b'nin kapanış köprüsü, 04'e (1c) geçişi anlatıyor.
- Aynı istek, iki farklı sonuç (1b) → 06: Unity 6000.3 örneğiyle kural dosyası konusuna bağlı.
- Demo: Unity MCP'yi canlı bağla → 06 (MCP slaytıyla birlikte).
- Vaka: AI doğru dili, yanlış Unity'yi konuşuyor; Vaka: kod çalıştı, proje dağıldı → 06 ("AI'ın Unity'de sık yaptığı hatalar").
- Jam düzeni: küçük istek, hızlı geri bildirim; Ajan çalışırken emniyet kemeri → 06 ("jam ekibi AI düzeni").
- Asset üretirken araç değil, kullanım hakkı da seçersin → 03 ("asset üretiminde AI"; Unity AI Generators'a değiniyor ama genel asset/lisans konusu).
- URP çizim sırası bölümü → 09 (görev tanımındaki "+ URP çizim sırası").
- Rebound: boyama shader'ından performans dersine → 09 (shader konusu; 07'deki Rebound vakasıyla ayrı slayt).
- Bu sunum nasıl yapıldı? (2 slayt) → 04 (1c'nin tamamı kuralı).

## Araç notları
- `build.mjs` ve `verify.mjs`: `icerik/*.md` ada göre sıralı okunur.
- `check.mjs` md okumaz, yalnız `jam-dersi.html` açar; değişiklik gerekmedi.
- Slayt sırası eski HTML'den farklı; `jam-dersi.html` yeni sırayla üretildi.

## Ek slaytlar yerine taşındı (95a–95f silindi, yedek: `sunum/_yedek/`)
Biçim: ek → arkasına konduğu slayt. Doğrulama: `node sunum/tools/slayt-karsilastir.mjs` (124 → 124, fark 0).
- Ek: Büyüme ve istihdam aynı yönde ilerlemiyor → Tek sektör, farklı oyunlar ve ekipler (02)
- Ek: Türkiye'den üç farklı ölçek → Ek: Büyüme ve istihdam aynı yönde ilerlemiyor (02)
- Ek: Roller biraz daha yakından → Roller aynı oyunda buluşur (02)
- Ek: KPI, oyuncu davranışına sorulan soru → Fikirden yayına: her aşamada başka soru (02)
- Ek: Junior için görünür kanıt → Kod ile tasarım aynı build'de buluşur (02)
- Ek: Bilgisayarı kullanan ajan → Model konuşur, araç çevreye dokunur (03)
- Ek: AI asset'ini oyuna koymadan önce → Ses ve video: kısa üret, oyunda kontrol et (03)
- Ek: Orkestrasyonun dürüst bilançosu → Bir iş ekipte nasıl ilerler? (04)
- Ek: Ne zaman ekip kurma? → Ek: Orkestrasyonun dürüst bilançosu (04)
- Ek: Kota ve token ekonomisi → Bu işi hangi seviyeye verirsin? (04)
- Ek: Dört hafıza katmanı → Hafıza ve kalite aynı akışta (04)
- Ek: Araştırma kararını yeniden açmak → AI ile araştırma: kaynak, tarih, yeniden kontrol (04)
- GDC 2026 verisini nasıl okuyalım? → Kullanım artıyor; güven aynı hızda artmıyor (05)
- Yayın öncesi dört kısa kontrol → Jam'de AI için trafik ışığı (05)
- İki kopyalanabilir komut → CLI ve MCP: iki farklı yol (06)
- Yeni `unity` aracı ve klasik batchmode → İki kopyalanabilir komut (06)
- MCP bağlantısı için komut başvurusu → Demo: Unity MCP'yi canlı bağla (06)
- UXML yapısı ve hover seçicileri → Stil ve durum: hover tek yerde (09)
- HUD transition kuralları → UXML yapısı ve hover seçicileri (09)
- Runtime data binding → Veriyi ekrana bağlamak (09)
