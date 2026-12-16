// Effects sprites: Resources/Art/Fx/<name>.png for every entry of the Fx/ list in
// docs/ART_PIPELINE.md. Drawing code: fx_particles.cjs, fx_world.cjs, fx_tokens.cjs (kit: fx_kit.cjs).
//
//   node tools/art/gen_fx.cjs            render everything, run checks, write contact sheets
//   node tools/art/gen_fx.cjs --check    no rendering: verify names/sizes against the doc + PNGs on disk
//
// Checks: every doc name has a PNG of the stated size; tiling strips are seamless (wrap step no
// worse than interior steps); soft sprites have fully transparent borders; vignette centre is
// transparent; white is opaque. Contact sheets (dark + light backdrops, plus tiled previews) go to
// the scratch folder.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const U = require('./env_util.cjs');
const K = require('./fx_kit.cjs');

const DOC = path.resolve(__dirname, '../../docs/ART_PIPELINE.md');
const OUT_DIR = path.join(L.ROOT, 'Fx');
const SHEETS = '/tmp/claude-0/s/546216622752/scratchpad/art_fx';

function table() {
  const all = [...require('./fx_particles.cjs'), ...require('./fx_world.cjs'), ...require('./fx_tokens.cjs')];
  const seen = new Set(); for (const e of all) { if (seen.has(e.name)) throw new Error('duplicate fx ' + e.name); seen.add(e.name); }
  return all;
}
/** Names and sizes from the `Fx/` paragraph of ART_PIPELINE.md: "`a`, `b` (W[×H] ...)". */
function parseDoc() {
  const md = fs.readFileSync(DOC, 'utf8'), sec = md.slice(md.indexOf('### `Fx/`'), md.indexOf('### `UI/`')), out = [];
  const re = /((?:`[a-z0-9_]+`(?:,\s*)?)+)\s*\((\d+)(?:×(\d+))?/g; let m;
  while ((m = re.exec(sec))) { const w = +m[2], h = m[3] ? +m[3] : w; for (const nm of m[1].match(/`([a-z0-9_]+)`/g)) out.push({ name: nm.slice(1, -1), w, h }); }
  return out;
}

function check(tab) {
  const doc = parseDoc(), problems = [], lines = [], byTab = new Map(tab.map(e => [e.name, e]));
  for (const d of doc) {
    const file = path.join(OUT_DIR, d.name + '.png'); let st = 'ok';
    if (!fs.existsSync(file)) { st = 'MISSING'; problems.push(`MISSING PNG  ${d.name} (${d.w}x${d.h})`); }
    else { const [w, h] = U.pngSize(file); if (w !== d.w || h !== d.h) { st = `WRONG ${w}x${h}`; problems.push(`WRONG SIZE   ${d.name}: png ${w}x${h}, doc ${d.w}x${d.h}`); } }
    const e = byTab.get(d.name);
    if (!e) problems.push(`NOT IN TABLE ${d.name}`); else if (e.w !== d.w || e.h !== d.h) problems.push(`TABLE SIZE   ${d.name}: table ${e.w}x${e.h}, doc ${d.w}x${d.h}`);
    lines.push(`  ${st.padEnd(8)} Fx/${(d.name + '.png').padEnd(20)} ${d.w}x${d.h}`);
  }
  const inDoc = new Set(doc.map(d => d.name));
  for (const e of tab) if (!inDoc.has(e.name)) problems.push(`NOT IN DOC   ${e.name}`);
  if (fs.existsSync(OUT_DIR)) for (const f of fs.readdirSync(OUT_DIR)) if (f.endsWith('.png') && !inDoc.has(f.slice(0, -4))) problems.push(`STRAY PNG    ${f}`);
  console.log(lines.join('\n'));
  console.log(`doc Fx names: ${doc.length}; table: ${tab.length}`);
  if (problems.length) { for (const p of problems) console.log('  ' + p); console.log(`FAILED: ${problems.length} problem(s)`); return false; }
  console.log('OK: every Fx name in ART_PIPELINE.md has a PNG of exactly the stated size.');
  return true;
}

// ---------------------------------------------------------------- pixel probes
let _b = null, _pg = null;
async function page() { if (!_b) { _b = await require('playwright').chromium.launch(); _pg = await _b.newPage(); } return _pg; }
/** {borderMax, centre, minA} alpha stats (0..255) for a PNG. */
async function alphaStats(file) {
  const pg = await page();
  return pg.evaluate(async uri => {
    const img = new Image(); img.src = uri; await img.decode();
    const c = document.createElement('canvas'); c.width = img.width; c.height = img.height; const x = c.getContext('2d'); x.drawImage(img, 0, 0);
    const d = x.getImageData(0, 0, c.width, c.height).data, w = c.width, h = c.height, a = (i, j) => d[(j * w + i) * 4 + 3];
    let borderMax = 0, minA = 255; for (let i = 0; i < w; i++) borderMax = Math.max(borderMax, a(i, 0), a(i, h - 1)); for (let j = 0; j < h; j++) borderMax = Math.max(borderMax, a(0, j), a(w - 1, j));
    for (let i = 0; i < w * h; i++) minA = Math.min(minA, d[i * 4 + 3]);
    return { borderMax, centre: a(w >> 1, h >> 1), minA };
  }, U.dataUri(file));
}

// ---------------------------------------------------------------- sheets
/** Grid of sprites scaled up to fit cells, on a flat backdrop, plus a 1x row (true size). */
function sheetSvg(items, bg, fg, cell = 150, cols = 7) {
  const rows = Math.ceil(items.length / cols), Wd = cols * cell;
  let s = L.rect(0, 0, Wd, rows * (cell + 18) + 150, { fill: bg });
  items.forEach((e, i) => {
    const x0 = (i % cols) * cell, y0 = Math.floor(i / cols) * (cell + 18), k = Math.min((cell - 16) / e.w, (cell - 16) / e.h, 4), w = e.w * k, h = e.h * k;
    s += `<image href="${U.dataUri(e.file)}" x="${x0 + (cell - w) / 2}" y="${y0 + (cell - h) / 2}" width="${w}" height="${h}" style="image-rendering:auto"/>`;
    s += L.rect(x0 + (cell - w) / 2, y0 + (cell - h) / 2, w, h, { fill: 'none', stroke: fg, strokeWidth: 0.5, opacity: 0.25 });
    s += L.text(x0 + cell / 2, y0 + cell + 12, `${e.name} ${e.w}x${e.h}`, { fontFamily: 'sans-serif', fontSize: 11, fill: fg, textAnchor: 'middle' });
  });
  let x = 8; const y = rows * (cell + 18) + 10;
  s += L.text(8, y + 4, 'true size (1x):', { fontFamily: 'sans-serif', fontSize: 11, fill: fg });
  for (const e of items) { if (e.w > 140) continue; s += `<image href="${U.dataUri(e.file)}" x="${x}" y="${y + 14}" width="${e.w}" height="${e.h}"/>`; x += e.w + 10; }
  return L.svg(Wd, rows * (cell + 18) + 150, s);
}
/** Tiled previews: y-strips stacked 4x (3x zoom) on dark and light; x-strips 3 tiles wide (2x zoom), raw and with the runtime tint over the zone body colour. */
function tileSvg(files) {
  const Wd = 1600, Hd = 1420, lab = (x, y, t, f = '#fff') => L.text(x, y, t, { fontFamily: 'sans-serif', fontSize: 13, fill: f });
  let s = L.rect(0, 0, Wd, Hd, { fill: '#2a2e36' }) + L.rect(800, 0, 800, 800, { fill: '#e8e4dc' });
  for (const [x0, col] of [[40, '#fff'], [840, '#2a1b12']]) {
    let x = x0;
    for (const nm of ['laser', 'rope', 'chain']) {
      const [w, h] = U.pngSize(files[nm]), k = nm === 'laser' ? 4 : 3;
      for (let j = 0; j < Math.ceil(740 / (h * k)); j++) s += `<image href="${U.dataUri(files[nm])}" x="${x}" y="${40 + j * h * k}" width="${w * k}" height="${h * k}"/>`;
      s += lab(x, 28, nm + ' x' + Math.ceil(740 / (h * k)), col); x += w * k + 120;
    }
  }
  const tint = (id, r, g, b, a) => `<filter id="${id}" x="0" y="0" width="1" height="1"><feColorMatrix type="matrix" values="${r} 0 0 0 0  0 ${g} 0 0 0  0 0 ${b} 0 0  0 0 0 ${a} 0"/></filter>`;
  const defs = tint('tw', 0.8, 0.95, 1, 0.9) + tint('tl', 1, 0.85, 0.4, 1);
  let y = 840;
  for (const [nm, body, f] of [['water_top', 'rgba(46,128,217,0.5)', 'tw'], ['lava_top', 'rgba(255,97,20,0.95)', 'tl']]) {
    s += lab(32, y - 10, nm + ': raw (top), runtime tint over zone body (below); 3 tiles at 2x');
    for (let i = 0; i < 3; i++) s += `<image href="${U.dataUri(files[nm])}" x="${32 + 512 * i}" y="${y}" width="512" height="64"/>`;
    s += L.rect(32, y + 100 + 20, 1536, 120, { fill: body });   // zone surface = texture y 10 -> 20 px at 2x
    for (let i = 0; i < 3; i++) s += `<image href="${U.dataUri(files[nm])}" x="${32 + 512 * i}" y="${y + 100}" width="512" height="64" filter="url(#${f})"/>`;
    y += 290;
  }
  return L.svg(Wd, Hd, s, defs);
}

async function main() {
  const tab = table();
  if (process.argv.includes('--check')) process.exit(check(tab) ? 0 : 1);
  fs.mkdirSync(SHEETS, { recursive: true });
  const files = {}, problems = [];
  for (const e of tab) {
    const c = K.ctx(), body = e.draw(c, e.w, e.h);
    const f = await L.render(c.svg(e.w, e.h, body), `Fx/${e.name}.png`);
    U.optimisePng(f); U.assertSize(f, e.w, e.h); files[e.name] = f; e.file = f;
    const a = await alphaStats(f);
    let note = `border alpha max ${a.borderMax}`;
    if (e.tile) { const sc = await U.seamScore(f, e.tile === 'y'); note += `, seam ${sc.seam.toFixed(2)} vs interior worst ${sc.worst.toFixed(2)}`; if (sc.seam > sc.worst * 1.05 + 0.5) problems.push(`${e.name}: seam step ${sc.seam.toFixed(2)} > interior worst ${sc.worst.toFixed(2)}`); }
    else if (e.kind === 'solid') { if (a.minA !== 255) problems.push(`${e.name}: not opaque (min alpha ${a.minA})`); }
    else if (!['frames', 'overlay', 'segment'].includes(e.kind) && a.borderMax > 8) problems.push(`${e.name}: border not transparent (alpha ${a.borderMax})`);
    if (e.name === 'vignette') { note += `, centre alpha ${a.centre}`; if (a.centre !== 0) problems.push('vignette: centre not transparent'); }
    console.log(`  ${e.name.padEnd(14)} ${e.w}x${e.h}  ${note}`);
  }
  const it = tab.map(e => ({ ...e }));
  await L.render(sheetSvg(it, '#16181e', '#e8e8e8'), path.join(SHEETS, 'fx_dark.png'));
  await L.render(sheetSvg(it, '#e8e4dc', '#2a1b12'), path.join(SHEETS, 'fx_light.png'));
  await L.render(tileSvg(files), path.join(SHEETS, 'fx_tiles.png'));
  console.log(`contact sheets: ${SHEETS}/fx_dark.png, fx_light.png, fx_tiles.png`);
  if (_b) await _b.close(); await U.seamClose(); await L.close();
  const ok = check(tab);
  if (problems.length) { for (const p of problems) console.log('  PROBLEM ' + p); }
  if (!ok || problems.length) process.exit(1);
}
main().catch(e => { console.error(e); process.exit(1); });
