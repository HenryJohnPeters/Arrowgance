// Generates every physics-prop sprite: Resources/Art/Props/<skin>.png for each PropCatalog entry
// plus the six switch sprites. Canvas = collider size x 100 px (see docs/ART_PIPELINE.md).
//
//   node tools/art/gen_props.cjs                 regenerate everything + contact sheets, then verify
//   node tools/art/gen_props.cjs --only a,b,c    regenerate just those skins (+ a 2x zoom sheet)
//   node tools/art/gen_props.cjs --check         no rendering: compare PropCatalog.cs, the table and the PNGs on disk
//   node tools/art/gen_props.cjs --sheets <dir>  where contact sheets go
//
// The drawing code lives in props_<group>.cjs; helpers in props_kit.cjs. Sizes are copied into those
// tables (so generation never needs .NET) and --check proves they still match PropCatalog.cs.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const K = require('./props_kit.cjs');

const GROUPS = ['shared', 'medieval', 'prehistoric', 'roman', 'west', 'sixties', 'future', 'egypt', 'switches'];
const CATALOG = path.resolve(__dirname, '../../Assets/ArrowDynamics/Core/Data/PropCatalog.cs');
const OUT_DIR = path.join(L.ROOT, 'Props');
const DEFAULT_SHEETS = '/tmp/claude-0/s/546216622752/scratchpad/art_props';

function table() {
  const all = [];
  for (const group of GROUPS) for (const e of require(`./props_${group}.cjs`)) all.push({ ...e, group, pw: Math.round(e.w * 100), ph: Math.round(e.h * 100) });
  const seen = new Set();
  for (const e of all) { if (seen.has(e.skin)) throw new Error('duplicate skin in table: ' + e.skin); seen.add(e.skin); }
  return all;
}
const sizeLabel = e => e.radius ? `r=${e.radius}` : e.extra ? `${e.pw}x${e.ph}px` : `${e.w}x${e.h}`;

function buildSvg(e) {
  const c = K.ctx(e.skin, e.pw, e.ph);
  const body = e.draw(c, e.pw, e.ph);
  return L.svg(e.pw, e.ph, body, c.defs.join(''));
}

/** Width/height from a PNG's IHDR chunk. */
function pngSize(file) {
  const b = fs.readFileSync(file);
  if (b.length < 24 || b.toString('ascii', 1, 4) !== 'PNG') return null;
  return [b.readUInt32BE(16), b.readUInt32BE(20)];
}

/** Parses Box("era","skin",w,h,...) / Ball("era","skin",r,...) registrations out of PropCatalog.cs. */
function parseCatalog() {
  const src = fs.readFileSync(CATALOG, 'utf8'), out = [];
  const num = '(\\d+(?:\\.\\d+)?)f?';
  const boxRe = new RegExp(`\\bBox\\(\\s*"([^"]*)"\\s*,\\s*"([^"]+)"\\s*,\\s*${num}\\s*,\\s*${num}`, 'g');
  const ballRe = new RegExp(`\\bBall\\(\\s*"([^"]*)"\\s*,\\s*"([^"]+)"\\s*,\\s*${num}`, 'g');
  let m;
  while ((m = boxRe.exec(src))) out.push({ era: m[1], skin: m[2], w: parseFloat(m[3]), h: parseFloat(m[4]), at: m.index });
  while ((m = ballRe.exec(src))) out.push({ era: m[1], skin: m[2], w: parseFloat(m[3]) * 2, h: parseFloat(m[3]) * 2, radius: parseFloat(m[3]), at: m.index });
  return out.sort((a, b) => a.at - b.at);
}

/** Verifies table + PNGs (+ catalogue when given). Returns the list of problems. */
function verify(tab, cat) {
  const problems = [], byTable = new Map(tab.map(e => [e.skin, e]));
  for (const e of tab) {
    const file = path.join(OUT_DIR, e.skin + '.png');
    if (!fs.existsSync(file)) { problems.push(`MISSING PNG   ${e.skin}`); continue; }
    const s = pngSize(file);
    if (!s || s[0] !== e.pw || s[1] !== e.ph) problems.push(`WRONG SIZE    ${e.skin}: png ${s ? s.join('x') : '?'} but table says ${e.pw}x${e.ph}`);
  }
  if (cat) {
    const inCat = new Set();
    for (const p of cat) {
      inCat.add(p.skin);
      const e = byTable.get(p.skin), pw = Math.round(p.w * 100), ph = Math.round(p.h * 100);
      if (!e) { problems.push(`NOT IN TABLE  ${p.skin} (${p.era || 'any'}, ${p.w}x${p.h})`); continue; }
      if (e.pw !== pw || e.ph !== ph) problems.push(`TABLE SIZE    ${p.skin}: catalogue ${pw}x${ph} px but table ${e.pw}x${e.ph} px`);
      if (!!e.radius !== !!p.radius) problems.push(`SHAPE         ${p.skin}: catalogue says ${p.radius ? 'circle' : 'box'}`);
      const want = p.era || 'shared';
      if (e.group !== want) problems.push(`ERA           ${p.skin}: catalogue era "${want}" but drawn in props_${e.group}.cjs`);
    }
    for (const e of tab) if (!e.extra && !inCat.has(e.skin)) problems.push(`NOT IN CATALOGUE ${e.skin} (table only)`);
    if (fs.existsSync(OUT_DIR)) for (const f of fs.readdirSync(OUT_DIR)) if (f.endsWith('.png') && !byTable.has(f.slice(0, -4))) problems.push(`STRAY PNG     ${f} (no table entry)`);
  }
  return problems;
}

function report(tab, cat) {
  const problems = verify(tab, cat), extras = tab.filter(e => e.extra).length;
  console.log(`catalogue props: ${cat ? cat.length : 'n/a'}   table: ${tab.length - extras} props + ${extras} switch sprites   PNGs expected: ${tab.length}`);
  if (problems.length) { for (const p of problems) console.log('  ' + p); console.log(`FAILED: ${problems.length} problem(s)`); return false; }
  console.log(`OK: every catalogue skin has a PNG of exactly size x 100 px, and all ${extras} switch sprites are present and sized to spec.`);
  return true;
}

/** Sheet of sprites at a uniform scale on a flat ground colour (true relative sizes, as in play). */
async function scaleSheet(entries, out, scale, width = 1500, bg = '#8fa6b4') {
  let x = 10, y = 10, rowH = 0; const body = [];
  for (const e of entries) {
    const w = e.pw * scale, h = e.ph * scale;
    if (x + w + 10 > width) { x = 10; y += rowH + 12; rowH = 0; }
    const data = fs.readFileSync(path.join(OUT_DIR, e.skin + '.png')).toString('base64');
    body.push(`<image href="data:image/png;base64,${data}" x="${x}" y="${y}" width="${w}" height="${h}"/>`);
    x += w + 12; rowH = Math.max(rowH, h);
  }
  const H = Math.ceil(y + rowH + 10);
  await L.render(L.svg(width, H, [L.rect(0, 0, width, H, { fill: bg }), ...body]), out);
  return out;
}

async function main() {
  const args = process.argv.slice(2), flag = f => args.includes(f), opt = f => { const i = args.indexOf(f); return i >= 0 ? args[i + 1] : null; };
  const tab = table();
  const cat = fs.existsSync(CATALOG) ? parseCatalog() : null;

  if (flag('--check')) { process.exit(report(tab, cat) ? 0 : 1); }

  const sheets = opt('--sheets') || DEFAULT_SHEETS;
  const only = opt('--only') ? new Set(opt('--only').split(',')) : null;
  const todo = only ? tab.filter(e => only.has(e.skin)) : tab;
  for (const e of todo) await L.render(buildSvg(e), `Props/${e.skin}.png`);
  console.log(`wrote ${todo.length} PNGs to ${OUT_DIR}`);

  if (only) {
    await scaleSheet(todo, path.join(sheets, 'zoom.png'), parseFloat(opt('--zoom') || '2'), 1500, '#6d7a86');
    console.log('zoom sheet: ' + path.join(sheets, 'zoom.png'));
  } else {
    for (const group of GROUPS) {
      const items = tab.filter(e => e.group === group).map(e => ({ file: `Props/${e.skin}.png`, label: `${e.skin} ${sizeLabel(e)}` }));
      if (!items.length) continue;
      await L.contactSheet(items, path.join(sheets, `props_${group}.png`), 300, 4);
    }
    await scaleSheet(tab, path.join(sheets, 'props_gamesize.png'), 0.45);
    console.log(`contact sheets: ${sheets}/props_<group>.png and props_gamesize.png`);
  }
  await L.close();
  if (!only && !report(tab, cat)) process.exit(1);
}
main().catch(e => { console.error(e); process.exit(1); });
