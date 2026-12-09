// Kullanım:
//   node sunum/tools/check.mjs                       -> 1280x720 ve 1920x1080 taşma/JS hata kontrolü
//   node sunum/tools/check.mjs shot <no> <çıktı.png> [WxH] [dark]   -> tek slaytın ekran görüntüsü
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import fs from 'node:fs';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const HTML = path.resolve(HERE, '..', 'jam-dersi.html');
const EDGES = [
  'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
  'C:/Program Files/Microsoft/Edge/Application/msedge.exe',
  'C:/Program Files/Google/Chrome/Application/chrome.exe',
];
const exe = EDGES.find((p) => fs.existsSync(p));
if (!exe) {
  console.error('Edge/Chrome bulunamadı');
  process.exit(1);
}
const prof = path.join(process.env.TEMP || '.', 'jam-edge-prof');
const url = (q, hash) => 'file:///' + HTML.replace(/\\/g, '/') + (q ? '?' + q : '') + (hash ? '#' + hash : '');
const base = ['--headless', '--disable-gpu', '--no-first-run', '--disable-popup-blocking', '--hide-scrollbars', `--user-data-dir=${prof}`, '--virtual-time-budget=60000'];

// ölçek faktörü ("@1.25") ve kaydırma çubuğu ("sb") senaryoları: Windows ekran ölçeği ve görünür kaydırma çubuğu durumları
const scaleArgs = (sc) => (sc && sc !== 1 ? [`--force-device-scale-factor=${sc}`] : []);

if (process.argv[2] === 'shot') {
  const [, , , no, out, size0 = '1920x1080', dark, click] = process.argv;
  const [size, sc, sb] = size0.split(/[@:]/);
  const out2 = path.resolve(out);
  const args = (sb === 'sb' ? base.filter((a) => a !== '--hide-scrollbars') : base);
  const r = spawnSync(exe, [...args, ...scaleArgs(+sc), `--window-size=${size.replace('x', ',')}`, `--screenshot=${out2}`, url([dark && dark !== '-' ? dark : '', click ? 'click=' + encodeURIComponent(click) : ''].filter(Boolean).join('&'), no)], { encoding: 'utf8', timeout: 90000 });
  console.log(fs.existsSync(out2) ? 'ok ' + out2 : 'başarısız ' + (r.stderr || '').slice(0, 300));
} else {
  // boyut[@ölçek][:sb]; sb = kaydırma çubukları gizlenmez
  for (const spec of ['1280x720', '1715x954', '1734x967', '1920x1080', '1713x955@1.25', '1713x955@1.5', '1713x955@1.25:sb', '1713x955@1.5:sb']) {
    const [size, sc, sb] = spec.split(/[@:]/);
    const args = sb === 'sb' ? base.filter((a) => a !== '--hide-scrollbars') : base;
    const r = spawnSync(exe, [...args, ...scaleArgs(+sc), `--window-size=${size.replace('x', ',')}`, '--dump-dom', url('check')], { encoding: 'utf8', timeout: 120000, maxBuffer: 64 * 1024 * 1024 });
    const m = (r.stdout || '').match(/<pre id="jam-check">([\s\S]*?)<\/pre>/);
    console.log(`--- ${spec}`);
    console.log(m ? m[1].replace(/&quot;/g, '"').replace(/&amp;/g, '&').replace(/&lt;/g, '<').replace(/&gt;/g, '>') : 'check çıktısı yok: ' + (r.stdout || '').slice(0, 300) + (r.stderr || '').slice(0, 300));
  }
}
