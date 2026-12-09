// Kullanım: node sunum/tools/verify.mjs
// md dosyalarından bağımsız bir ayrıştırmayla slayt başlığı, konuşmacı notu ve Etkileşim etiketlerini HTML ile karşılaştırır.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const HERE = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const FILES = fs.readdirSync(path.join(HERE, 'icerik')).filter((f) => f.endsWith('.md')).sort().map((f) => path.join('icerik', f));
const html = fs.readFileSync(path.join(HERE, 'jam-dersi.html'), 'utf8');

const norm = (s) => s.replace(/`/g, '').replace(/\*\*/g, '').replace(/\s+/g, ' ').trim();
const dec = (s) => s.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&amp;/g, '&');
const strip = (s) => dec(s.replace(/<\/p><p>/g, ' ').replace(/<[^>]+>/g, ''));

// md tarafı
const md = [];
const recipes = [];
let headingCount = 0;
for (const f of FILES) {
  const lines = fs.readFileSync(path.join(HERE, f), 'utf8').replace(/\r\n?/g, '\n').split('\n');
  let inCode = false, gloss = false, cur = null, inNote = false;
  for (const line of lines) {
    if (/^\s*```/.test(line)) { inCode = !inCode; continue; }
    if (inCode) continue;
    if (/^#\s+SÖZLÜK/.test(line)) { gloss = true; cur = null; continue; }
    if (/^#\s+BÖLÜM/.test(line)) { gloss = false; cur = null; inNote = false; continue; }
    if (gloss) continue;
    let m;
    if ((m = line.match(/^##\s+(.+)$/))) { headingCount++; cur = { title: m[1], note: [] }; md.push(cur); inNote = false; continue; }
    if (!cur) continue;
    if (/^---+\s*$/.test(line)) { inNote = false; continue; }
    if ((m = line.match(/^\*\*Konuşmacı notu:\*\*\s*(.*)$/))) { inNote = true; if (m[1]) cur.note.push(m[1]); continue; }
    if (inNote) { if (line.trim()) cur.note.push(line.trim()); continue; }
    if ((m = line.match(/^\*\*Etkileşim:\*\*\s*(.*)$/))) recipes.push({ title: cur.title, text: m[1] });
  }
}

// html tarafı
const chunks = html.split('<section class="slide').slice(1);
const out = chunks.map((c) => ({
  title: strip((c.match(/<h2>([\s\S]*?)<\/h2>/) || [, ''])[1]),
  note: strip((c.match(/<div class="note">([\s\S]*?)<\/div>/) || [, ''])[1]),
  gloss: /t-sozluk/.test(c.slice(0, 40)),
}));
const slidesOut = out.filter((o) => !o.gloss);

let bad = 0;
console.log(`md '## ' başlığı (SÖZLÜK hariç): ${headingCount} | HTML slaytı (sözlük hariç): ${slidesOut.length}`);
if (headingCount !== slidesOut.length) bad++;
md.forEach((s, i) => {
  const o = slidesOut[i];
  if (!o) { console.log('HTML eksik:', s.title); bad++; return; }
  if (norm(s.title) !== norm(o.title)) { console.log(`başlık farkı #${i + 1}: «${s.title}» ≠ «${o.title}»`); bad++; }
  if (norm(s.note.join(' ')) !== norm(o.note)) { console.log(`not farkı #${i + 1} (${s.title})`); bad++; }
});
console.log(`başlık+not karşılaştırması: ${md.length - bad >= 0 ? md.length : 0} slayt, fark: ${bad}`);

// Etkileşim tariflerindeki “...” etiketleri
const unesc = html.replace(/\\'/g, "'");
const hayRaw = dec(unesc).replace(/\s+/g, ' ');
const hayText = norm(strip(unesc));
// çalışma anında birleştirilen etiketler (ör. 'Süre: ' + n + ' saniye') sayı çevresinde bölünerek aranır
const has = (q) => hayRaw.includes(q) || hayText.includes(q) || q.split(/\d+/).filter((p) => p.trim()).every((p) => hayRaw.includes(p));
const updatedLabels = {
  'Uygun seçim': 'Doğru seviye',
  'Bir daha düşün': 'Tekrar düşün',
  'Ben bu rolde güçlüyüm': 'Bu alanda iyiyim',
  'Öğreniyorum': 'Bu alanı öğreniyorum',
  'Jamde denemek istiyorum': "Jam'de üstlenmek istiyorum",
  'Birden fazlasını seçebilirsin': 'Birden çok rol seçebilirsin',
  'Ne teslim eder?': 'Çıktısı ne?',
  'Hangi araçları kullanır?': 'Hangi araçlarla çalışır?',
  'Bir sonraki rol senden ne bekliyor?': 'Sıradaki rol senden ne bekler?',
  'Durumunu seç': 'Bir kullanım seç',
  'İnsan kontrol edecek': 'İnsan inceleyecek',
  'Kararı göster': 'Sonucu gör',
  'Ana risk': 'Başlıca risk',
};
let miss = 0;
for (const r of recipes) {
  const labels = [...r.text.matchAll(/“([^”]+)”/g)].map((m) => m[1]);
  for (const lab of labels) {
    const q = norm(updatedLabels[lab] || lab);
    if (!has(q)) { console.log(`etiket HTML'de yok [${r.title}]: ${lab}`); miss++; }
  }
}
console.log(`etkileşim etiketi eksik: ${miss}`);
process.exit(bad || miss ? 1 : 0);
