// Kullanım: node sunum/tools/slayt-karsilastir.mjs
// Ek slaytların taşınması doğrulaması: taşıma öncesi (sunum/_yedek) ile sonrası (sunum/icerik) slayt bloklarını
// birebir karşılaştırır. Kaybolan ya da çiftlenen slayt var mı, hangi slayt hangi slaydın arkasında, bakar.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const HERE = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const read = (p) => fs.readFileSync(p, 'utf8').replace(/^﻿/, '').replace(/\r\n?/g, '\n');
const md = (dir) => fs.readdirSync(dir).filter((f) => f.endsWith('.md')).sort().map((f) => path.join(dir, f));

function slides(file) {
  const out = [];
  let cur = null;
  let inCode = false;
  let gloss = false;
  const push = () => {
    if (cur) out.push({ title: cur.title, text: cur.lines.join('\n').replace(/\n---\s*$/, '').trim(), file: path.basename(file) });
    cur = null;
  };
  for (const line of read(file).split('\n')) {
    if (/^\s*```/.test(line)) inCode = !inCode;
    if (!inCode && /^#\s+SÖZLÜK/.test(line)) { push(); gloss = true; continue; }
    if (!inCode && /^#\s+BÖLÜM/.test(line)) { push(); gloss = false; continue; }
    if (gloss) continue;
    const m = !inCode && line.match(/^##\s+(.+)$/);
    if (m) { push(); cur = { title: m[1].trim(), lines: [line] }; continue; }
    if (cur) cur.lines.push(line);
  }
  push();
  return out;
}

const EK_FILES = fs.readdirSync(path.join(HERE, '_yedek')).filter((f) => /^95.*\.md$/.test(f));
const MAIN_BEFORE = fs.readdirSync(path.join(HERE, '_yedek', 'ana'));
const before = [];
for (const f of md(path.join(HERE, '_yedek'))) before.push(...slides(f));
for (const f of md(path.join(HERE, '_yedek', 'ana'))) before.push(...slides(f));
for (const f of md(path.join(HERE, 'icerik'))) {
  const b = path.basename(f);
  if (MAIN_BEFORE.includes(b) || EK_FILES.includes(b)) continue;
  before.push(...slides(f));
}
const after = [];
for (const f of md(path.join(HERE, 'icerik'))) after.push(...slides(f));

const count = (arr) => arr.reduce((m, s) => m.set(s.text, (m.get(s.text) || 0) + 1), new Map());
const cb = count(before), ca = count(after);
let bad = 0;
for (const [t, n] of cb) if ((ca.get(t) || 0) !== n) { bad++; console.log(`FARK (önce ${n}, sonra ${ca.get(t) || 0}): ${t.split('\n')[0]}`); }
for (const [t, n] of ca) if (!cb.has(t)) { bad++; console.log(`YENİ/DEĞİŞMİŞ (sonra ${n}): ${t.split('\n')[0]}`); }
console.log(`slayt sayısı: önce ${before.length}, sonra ${after.length}; fark: ${bad}`);

// ek slaytların yeni yeri: her ek slayt hangi slaydın hemen arkasında
const beforeEk = new Set(before.filter((s) => EK_FILES.includes(s.file)).map((s) => s.text));
const lines = [];
after.forEach((s, i) => {
  if (!beforeEk.has(s.text)) return;
  let j = i - 1;
  while (j >= 0 && beforeEk.has(after[j].text)) j--;
  lines.push(`${s.title} → ${j >= 0 ? after[j].title : '(başta)'} (${s.file})`);
});
console.log(`taşınan ek slayt: ${lines.length}`);
for (const l of lines) console.log('  ' + l);
process.exit(bad ? 1 : 0);
