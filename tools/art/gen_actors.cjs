// Characters, gear and wildlife. Regenerates everything deterministically:
//   node tools/art/gen_actors.cjs [contactSheetDir | anything.png] [--only=humanoids,quadrupeds,gear,wildlife] [--ids=a,b]
// --ids limits generation to those ids (actor ids, bow ids, arrow types, wildlife kinds), e.g. one era's
// new art, leaving every other PNG untouched; the contract check then runs over whatever exists.
// Writes  Resources/Art/Actors/<id>.png   (humanoid 512x256, quadruped 512x256, drone 256x128)
//         Resources/Art/Gear/bow_<id>.png (64x192), Gear/arrow_<type>.png (128x32)
//         Resources/Art/Wildlife/<kind>.png (128x64, two frames)
// plus contact sheets (raw sheets and rig-assembled previews) into the scratch directory.
// Layouts and anchors: docs/ART_PIPELINE.md. Config-driven: see actors_cast.cjs / actors_quadruped.cjs.
const path = require('node:path');
// Byte-stable output: lib.cjs reuses one Chromium page, and Chromium's partial raster (re-rastering only
// the dirty rect) occasionally shifts anti-aliasing on thick curved strokes by a few pixels between runs.
// Forcing full raster makes every run identical. This only adds a flag to lib.cjs's own launch.
{ const { chromium } = require('playwright'), launch = chromium.launch.bind(chromium);
  chromium.launch = (o = {}) => launch({ ...o, args: [...(o.args || []), '--disable-partial-raster'] }); }
const fs = require('node:fs');
const L = require('./lib.cjs');
const A = require('./actors_lib.cjs');
const H = require('./actors_humanoid.cjs');
const { CAST, HEROES } = require('./actors_cast.cjs');
const Q = require('./actors_quadruped.cjs');
const GEAR = require('./actors_gear.cjs');
const WILD = require('./actors_wildlife.cjs');
const PREVIEW = require('./preview_actors.cjs');

const DEFAULT_OUT = '/tmp/claude-0/s/546216622752/scratchpad/art_actors';

async function main() {
  const args = process.argv.slice(2);
  const onlyArg = args.find(a => a.startsWith('--only='));
  const only = onlyArg ? onlyArg.slice(7).split(',') : null;
  const want = k => !only || only.includes(k);
  const idsArg = args.find(a => a.startsWith('--ids='));
  const ids = idsArg ? new Set(idsArg.slice(6).split(',')) : null;
  const pick = obj => Object.entries(obj).filter(([id]) => !ids || ids.has(id));
  let outDir = args.find(a => !a.startsWith('--')) || DEFAULT_OUT;
  if (/\.png$/i.test(outDir)) outDir = path.dirname(outDir);
  fs.mkdirSync(outDir, { recursive: true });

  const written = [];   // { file, label, w, h, group }
  const emit = async (svg, rel, w, h, group) => {
    const file = await L.render(svg, rel);
    const [pw, ph] = A.pngSize(file);
    if (pw !== w || ph !== h) throw new Error(`${rel}: expected ${w}x${h}, got ${pw}x${ph}`);
    written.push({ file, rel, label: path.basename(rel, '.png'), w, h, group });
  };

  if (want('humanoids')) {
    for (const [id, cfg] of pick({ ...HEROES, ...CAST })) await emit(H.sheet(cfg()), `Actors/${id}.png`, 512, 256, 'humanoid');
  }
  if (want('quadrupeds')) {
    for (const [id, cfg] of pick(Q.BEASTS)) await emit(Q.sheet(cfg()), `Actors/${id}.png`, 512, 256, 'quadruped');
    if (!ids || ids.has('fut_drone')) await emit(Q.drone(), 'Actors/fut_drone.png', 256, 128, 'single');
  }
  if (want('gear')) {
    for (const [id, fn] of pick(GEAR.BOWS)) await emit(fn(), `Gear/bow_${id}.png`, 64, 192, 'bow');
    for (const [id, fn] of pick(GEAR.ARROWS)) await emit(fn(), `Gear/arrow_${id}.png`, 128, 32, 'arrow');
  }
  if (want('wildlife')) {
    for (const [id, fn] of pick(WILD.WILDLIFE)) await emit(fn(), `Wildlife/${id}.png`, 128, 64, 'wildlife');
  }

  // ---- contact sheets
  const by = g => written.filter(w => g.includes(w.group));
  const sheets = [];
  const cs = async (items, name, cell, cols) => { if (items.length) { await L.contactSheet(items, path.join(outDir, name), cell, cols); sheets.push(name); } };
  const hum = by(['humanoid']);
  for (let i = 0; i < hum.length; i += 12) await cs(hum.slice(i, i + 12), `sheets_humanoids_${1 + i / 12}.png`, 520, 3);
  await cs(by(['quadruped', 'single']), 'sheets_quadrupeds.png', 520, 3);
  await cs(by(['bow', 'arrow']), 'sheets_gear.png', 200, 7);
  await cs(by(['wildlife']), 'sheets_wildlife.png', 200, 6);
  if (hum.length || by(['quadruped']).length) sheets.push(...await PREVIEW.build(written, outDir));
  const heroFile = path.join(L.ROOT, 'Actors/hero_leathers.png');
  sheets.push(...await PREVIEW.wildlife(written, outDir, fs.existsSync(heroFile) ? heroFile : null));

  await L.close();
  if (!only) contractCheck();   // with --ids: checks the full contract against what is on disk
  const count = dir => written.filter(w => w.rel.startsWith(dir + '/')).length;
  console.log(`Actors: ${count('Actors')}  Gear: ${count('Gear')}  Wildlife: ${count('Wildlife')}  (total ${written.length} PNGs, all sizes verified)`);
  console.log(`Contact sheets in ${outDir}: ${sheets.join(', ')}`);
}

/**
 * Reads the required names straight from the game source (ActorCatalog.cs, Balance.cs, EraDefs.cs) and
 * checks every file exists at its contract size. Throws on anything missing or mis-sized.
 */
function contractCheck() {
  const src = f => fs.readFileSync(path.join(__dirname, '../../Assets/ArrowDynamics', f), 'utf8');
  const cat = src('Core/Data/ActorCatalog.cs'), bal = src('Core/Data/Balance.cs'), eras = src('Content/EraDefs.cs');
  const need = [];   // [rel, w, h]
  for (const m of cat.matchAll(/^\s+(H|Q)\("[a-z]*", "([a-z0-9_]+)"/gm)) need.push([m[2], m[1] === 'Q' ? 'quad' : 'hum']);
  for (const m of cat.matchAll(/Add\(new ActorInfo \{[^}]*?id = "([a-z0-9_]+)"([^}]*)\}/g)) need.push([m[1], /Rig\.Single/.test(m[2]) ? 'single' : /Rig\.Quadruped/.test(m[2]) ? 'quad' : 'hum']);
  const files = need.filter(([id]) => id !== 'hero').map(([id, k]) => [`Actors/${id}.png`, ...(k === 'single' ? [256, 128] : [512, 256])]);
  const ids = (re, text) => [...text.matchAll(re)].map(m => m[1]);
  for (const o of ids(/new OutfitInfo \{ id = "([a-z_]+)"/g, bal)) files.push([`Actors/hero_${o}.png`, 512, 256]);
  for (const b of ids(/new BowInfo \{ id = "([a-z_]+)"/g, bal)) files.push([`Gear/bow_${b}.png`, 64, 192]);
  for (const a of ids(/new ArrowTypeInfo \{[^}]*?id = "([a-z_]+)"/g, bal)) files.push([`Gear/arrow_${a}.png`, 128, 32]);
  for (const m of eras.matchAll(/wildlife = new\[\] \{([^}]*)\}/g)) for (const k of ids(/"([a-z_]+)"/g, m[1])) files.push([`Wildlife/${k}.png`, 128, 64]);
  const bad = [];
  for (const [rel, w, h] of files) {
    const f = path.join(L.ROOT, rel);
    if (!fs.existsSync(f)) { bad.push(`${rel} missing`); continue; }
    const [pw, ph] = A.pngSize(f);
    if (pw !== w || ph !== h) bad.push(`${rel} is ${pw}x${ph}, want ${w}x${h}`);
  }
  if (bad.length) throw new Error('Contract check failed:\n  ' + bad.join('\n  '));
  const n = d => files.filter(f => f[0].startsWith(d)).length;
  console.log(`Contract check: all ${files.length} required files present at spec size (Actors ${n('Actors/')}, Gear ${n('Gear/')}, Wildlife ${n('Wildlife/')}), names read from ActorCatalog.cs, Balance.cs, EraDefs.cs`);
}

if (require.main === module) main().catch(e => { console.error(e); process.exit(1); });
