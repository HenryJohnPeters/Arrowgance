// Scenery sprites: Resources/Art/Decor/<skin>.png for every Decor(...) entry in PropCatalog.cs.
// Canvas = size x 100 px; the object's base sits on the bottom edge; wall-mounted pieces fill
// their canvas. Drawing code lives in env_decor_<a|b|c|d>.cjs, helpers in env_decor_kit.cjs.
//
//   node tools/art/gen_decor.cjs                regenerate everything, contact sheets, then --check
//   node tools/art/gen_decor.cjs --only a,b     regenerate just those skins (+ a 2x zoom sheet)
//   node tools/art/gen_decor.cjs --sheets DIR   write contact / zoom sheets to DIR
//   node tools/art/gen_decor.cjs --check        no rendering: parse PropCatalog.cs and report
//                                               missing / mis-sized PNGs and table mismatches
//
// Sizes are copied into the drawing tables so generation never needs .NET; --check proves they
// still match the catalogue. A skin registered by two eras (gallows) is one shared PNG.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const K = require('./env_decor_kit.cjs');
const U = require('./env_util.cjs');

const CATALOG = path.resolve(__dirname, '../../Assets/ArrowDynamics/Core/Data/PropCatalog.cs');
const OUT_DIR = path.join(L.ROOT, 'Decor');
let SHEETS = '/tmp/claude-0/s/546216622752/scratchpad/art_decor';
const ERAS = ['shared', 'medieval', 'prehistoric', 'roman', 'west', 'sixties', 'future', 'egypt'];

function table() {
  const all = [...require('./env_decor_a.cjs'), ...require('./env_decor_b.cjs'), ...require('./env_decor_c.cjs'), ...require('./env_decor_d.cjs')]
    .map(e => ({ ...e, pw: Math.round(e.w * 100), ph: Math.round(e.h * 100) }));
  const seen = new Set();
  for (const e of all) { if (seen.has(e.skin)) throw new Error('duplicate skin in decor table: ' + e.skin); seen.add(e.skin); }
  return all;
}

/** Decor("era", "skin", w, h) lines from PropCatalog.cs, in source order. */
function parseCatalog() {
  const src = fs.readFileSync(CATALOG, 'utf8'), out = [], num = '(\\d+(?:\\.\\d+)?)f?';
  const re = new RegExp(`\\bDecor\\(\\s*"([^"]*)"\\s*,\\s*"([^"]+)"\\s*,\\s*${num}\\s*,\\s*${num}\\s*\\)`, 'g');
  let m; while ((m = re.exec(src))) out.push({ era: m[1] || 'shared', skin: m[2], w: parseFloat(m[3]), h: parseFloat(m[4]), pw: Math.round(parseFloat(m[3]) * 100), ph: Math.round(parseFloat(m[4]) * 100) });
  return out;
}

function check(tab) {
  const cat = parseCatalog(), problems = [], lines = [], bySkin = new Map();
  for (const c of cat) {
    const prev = bySkin.get(c.skin);
    if (prev && (prev.pw !== c.pw || prev.ph !== c.ph)) problems.push(`CONFLICT      ${c.skin}: catalogue registers ${prev.pw}x${prev.ph} (${prev.era}) and ${c.pw}x${c.ph} (${c.era})`);
    if (!prev) bySkin.set(c.skin, c); else prev.era += '+' + c.era;
  }
  const byTab = new Map(tab.map(e => [e.skin, e]));
  for (const c of bySkin.values()) {
    const file = path.join(OUT_DIR, c.skin + '.png');
    let st = 'ok';
    if (!fs.existsSync(file)) { st = 'MISSING'; problems.push(`MISSING PNG   ${c.skin} (${c.era}, want ${c.pw}x${c.ph})`); }
    else { const [w, h] = U.pngSize(file); if (w !== c.pw || h !== c.ph) { st = `WRONG ${w}x${h}`; problems.push(`WRONG SIZE    ${c.skin}: png ${w}x${h}, catalogue ${c.pw}x${c.ph}`); } }
    const e = byTab.get(c.skin);
    if (!e) problems.push(`NOT IN TABLE  ${c.skin}`);
    else if (e.pw !== c.pw || e.ph !== c.ph) problems.push(`TABLE SIZE    ${c.skin}: table ${e.pw}x${e.ph}, catalogue ${c.pw}x${c.ph}`);
    lines.push(`  ${st.padEnd(8)} ${(c.skin + '.png').padEnd(22)} ${String(c.pw + 'x' + c.ph).padEnd(8)} ${c.era}`);
  }
  for (const e of tab) if (!bySkin.has(e.skin)) problems.push(`NOT IN CATALOGUE ${e.skin} (table only)`);
  if (fs.existsSync(OUT_DIR)) for (const f of fs.readdirSync(OUT_DIR)) if (f.endsWith('.png') && !bySkin.has(f.slice(0, -4))) problems.push(`STRAY PNG     ${f}`);
  console.log(lines.join('\n'));
  console.log(`catalogue: ${cat.length} Decor() lines, ${bySkin.size} unique skins; table: ${tab.length}; PNGs present: ${[...bySkin.keys()].filter(s => fs.existsSync(path.join(OUT_DIR, s + '.png'))).length}`);
  if (problems.length) { for (const p of problems) console.log('  ' + p); console.log(`FAILED: ${problems.length} problem(s)`); return false; }
  console.log('OK: every catalogue decor skin has a PNG of exactly size x 100 px.');
  return true;
}

function buildSvg(e) {
  K.resetDefs();
  const body = e.draw(e.pw, e.ph, L.rng('decor:' + e.skin));
  return L.svg(e.pw, e.ph, body, K.takeDefs());
}

/** All sprites at one scale, bottoms on a ground line, on a backdrop (how they read in play). */
async function scaleSheet(entries, out, scale, bg, ground, width = 1600) {
  let x = 14, base = 0, rowH = 0; const rows = [[]];
  for (const e of entries) { const w = e.pw * scale; if (x + w + 14 > width) { rows.push([]); x = 14; } rows[rows.length - 1].push(e); x += w + 16; }
  let y = 10; const body = [];
  for (const row of rows) {
    rowH = Math.max(...row.map(e => e.ph * scale)); base = y + rowH; x = 14;
    body.push(L.rect(0, base, width, 8, { fill: ground }));
    for (const e of row) { const w = e.pw * scale, h = e.ph * scale; body.push(`<image href="${U.dataUri(path.join(OUT_DIR, e.skin + '.png'))}" x="${x}" y="${base - h}" width="${w}" height="${h}"/>`); x += w + 16; }
    y = base + 24;
  }
  const H = Math.ceil(y);
  await L.render(L.svg(width, H, [L.rect(0, 0, width, H, { fill: bg }), ...body]), out);
}

const BACKDROP = { shared: ['#8fa6b4', '#5c4a32'], medieval: ['#9ab8c8', '#5c4a32'], prehistoric: ['#c8a088', '#4a3428'], roman: ['#c4d4dc', '#8a6a48'], west: ['#e0b890', '#9a5a34'], sixties: ['#2a2a48', '#3a3a44'], future: ['#1c2638', '#1e2a3a'], egypt: ['#e8d8b0', '#a07a48'] };

async function main() {
  const args = process.argv.slice(2), opt = f => { const i = args.indexOf(f); return i >= 0 ? args[i + 1] : null; };
  const tab = table();
  if (opt('--sheets')) SHEETS = opt('--sheets');
  if (args.includes('--check')) process.exit(check(tab) ? 0 : 1);
  const only = opt('--only') ? new Set(opt('--only').split(',')) : null;
  const todo = only ? tab.filter(e => only.has(e.skin)) : tab;
  fs.mkdirSync(SHEETS, { recursive: true });
  for (const e of todo) {
    const f = await L.render(buildSvg(e), `Decor/${e.skin}.png`);
    U.optimisePng(f); U.assertSize(f, e.pw, e.ph);
  }
  console.log(`wrote ${todo.length} decor PNGs to ${OUT_DIR}`);
  if (only) {
    await scaleSheet(todo, path.join(SHEETS, 'zoom.png'), parseFloat(opt('--zoom') || '1'), '#6d7a86', '#3a3a3a');
    console.log('zoom sheet: ' + path.join(SHEETS, 'zoom.png'));
  } else {
    for (const era of ERAS) {
      const items = tab.filter(e => e.era === era);
      await L.contactSheet(items.map(e => ({ file: `Decor/${e.skin}.png`, label: `${e.skin} ${e.w}x${e.h}` })), path.join(SHEETS, `decor_${era}.png`), 300, 4);
      await scaleSheet(items, path.join(SHEETS, `decor_${era}_game.png`), 0.45, ...BACKDROP[era], 1200);
    }
    console.log(`contact sheets: ${SHEETS}/decor_<era>.png and decor_<era>_game.png`);
  }
  await L.close();
  if (!only && !check(tab)) process.exit(1);
}
main().catch(e => { console.error(e); process.exit(1); });
