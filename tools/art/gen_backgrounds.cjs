// Parallax backgrounds: <era>_far / _mid / _near, 2048x768, seamless in x, transparent sky.
//   node tools/art/gen_backgrounds.cjs [era ...]
// Writes Resources/Art/Backgrounds/*.png plus per-era composite previews (sky gradient from
// EraDefs + the three layers stacked as the game would show them, tiled twice so the seam is
// visible) into the scratch folder. The runtime draws sky, sun/moon and clouds; none are baked.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const U = require('./env_util.cjs');
const K = require('./env_bg_kit.cjs');
const A = require('./env_bg_a.cjs');
const B = require('./env_bg_b.cjs');
const C = require('./env_bg_c.cjs');

const BUILD = { medieval: A.medieval, prehistoric: A.prehistoric, roman: A.roman, west: B.west, sixties: B.sixties, future: B.future, egypt: C.egypt };
const LAYERS = ['far', 'mid', 'near'];
const MAX_KB = 400;

/** Pulls each era's colours out of EraDefs.cs so previews track the real sky. */
function eraColours() {
  const src = fs.readFileSync(path.resolve(__dirname, '../../Assets/ArrowDynamics/Content/EraDefs.cs'), 'utf8');
  const out = {};
  for (const block of src.split(/new EraDef\s*\{/).slice(1)) {
    const get = k => { const m = block.match(new RegExp(`\\b${k}\\s*=\\s*"([^"]+)"`)); return m ? m[1] : null; };
    const id = get('id'); if (!id) continue;
    out[id] = {};
    for (const k of ['skyTop', 'skyMid', 'skyLow', 'haze', 'ground', 'groundTop', 'rock', 'accent']) out[id][k] = '#' + get(k);
  }
  return out;
}

/** 1600x900 mock of the game view: sky, far/mid/near at different parallax offsets, ground strip. */
function compositeSvg(era, col, files) {
  const VW = 1600, VH = 900, sc = 0.625, lw = K.W * sc, lh = K.H * sc;
  const place = { far: [700, -90], mid: [806, -420], near: [900, -760] };   // [bottom y, x offset]
  let s = `<rect width="${VW}" height="${VH}" fill="url(#sky)"/>`;
  for (const ly of LAYERS) {
    const [by, ox] = place[ly], uri = U.dataUri(files[ly]);
    for (let k = 0; k < 3; k++) s += `<image href="${uri}" x="${ox + k * lw}" y="${by - lh}" width="${lw}" height="${lh}"/>`;
    // A layer's bottom row continues downwards, as the runtime would cover or extend it.
    s += `<svg x="0" y="${by - 1}" width="${VW}" height="${VH - by + 1}" viewBox="0 ${K.H - 2} ${K.W} 1" preserveAspectRatio="none"><image href="${uri}" width="${K.W}" height="${K.H}"/></svg>`;
    s += `<rect x="${ox + lw - 1}" y="${by + (ly === 'near' ? -lh * 0.45 : -lh * 0.5) - 14}" width="2" height="10" fill="#ff00ff"/>`;   // seam tick
  }
  s += `<rect y="${VH - 34}" width="${VW}" height="34" fill="${col.ground}"/><rect y="${VH - 34}" width="${VW}" height="9" fill="${col.groundTop}"/>`;
  s += `<text x="12" y="24" font-family="sans-serif" font-size="16" fill="#fff" opacity="0.8">${era} (magenta ticks mark each layer's seam)</text>`;
  return L.svg(VW, VH, s, L.linearGradient('sky', [[0, col.skyTop], [0.48, col.skyMid], [0.8, col.skyLow], [1, col.skyLow]]));
}

async function main() {
  const cols = eraColours();
  const want = process.argv.slice(2).filter(a => BUILD[a]);
  const eras = want.length ? want : Object.keys(BUILD);
  fs.mkdirSync(U.SCRATCH, { recursive: true });
  let count = 0, bad = 0;
  for (const era of eras) {
    const svgs = BUILD[era](cols[era]), files = {};
    for (const ly of LAYERS) {
      const f = await L.render(svgs[ly], `Backgrounds/${era}_${ly}.png`);
      U.optimisePng(f); U.assertSize(f, K.W, K.H);
      const sz = U.kb(f), seam = await U.seamScore(f);
      const ok = sz <= MAX_KB && seam.seam <= seam.worst * 1.25 + 0.5;
      if (!ok) bad++;
      console.log(`${ok ? 'ok  ' : 'WARN'} ${era}_${ly}.png  ${sz} KB  seam ${seam.seam.toFixed(2)} (interior worst ${seam.worst.toFixed(2)})`);
      files[ly] = f; count++;
    }
    await L.render(compositeSvg(era, cols[era], files), path.join(U.SCRATCH, `bg_${era}.png`));
  }
  await U.seamClose(); await L.close();
  console.log(`${count} background layers written, ${bad} warnings. Previews: ${U.SCRATCH}/bg_<era>.png`);
  if (bad) process.exitCode = 1;
}
main().catch(e => { console.error(e); process.exit(1); });
