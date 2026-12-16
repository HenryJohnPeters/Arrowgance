// Rig-assembled previews of the actor sheets: cuts every part out of the finished PNG using exactly
// the cells/anchors in docs/ART_PIPELINE.md and poses it the way the runtime will (far-side limbs
// darkened and behind). If a figure here has a floating head or detached legs, the sheet is wrong.
//   node tools/art/preview_actors.cjs [outDir]      (uses the PNGs already in Resources/Art/Actors)
// gen_actors.cjs calls build() automatically after generating.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');

// ---- the contract (docs/ART_PIPELINE.md)
const HUM = {
  head: { c: [0, 0, 192, 192], a: [96, 150] }, torso: { c: [192, 0, 128, 128], a: [64, 30] },
  armU: { c: [320, 0, 64, 64], a: [32, 14] }, armL: { c: [384, 0, 64, 64], a: [32, 12] },
  legU: { c: [320, 64, 64, 64], a: [32, 12] }, legL: { c: [384, 64, 64, 64], a: [22, 10] },
  shield: { c: [448, 0, 64, 128], a: [32, 64] }, held: { c: [192, 128, 256, 64], a: [40, 32] },
  // joints in torso space (origin = torso neck) and limb lengths
  shoulder: [0, 8], hip: [0, 52], armLen: 30, legLen: 38, shinLen: 30, sole: 40,
  // ActorRig.BuildHumanoid: far limbs sit 3-4 px forward, near limbs 3-4 px back; the held item hangs off the
  // near hand rotated 80 degrees counter-clockwise (U.Rot(80)), so a weapon at rest points almost straight up.
  armFar: [3, 8], armNear: [-3, 8], legFar: [4, 52], legNear: [-4, 52], itemRot: -80,
};
const QUAD = {
  body: { c: [0, 0, 288, 160], a: [0, 0] }, head: { c: [288, 0, 160, 128], a: [36, 70] },
  legF: { c: [448, 0, 64, 128], a: [32, 14] }, legR: { c: [448, 128, 64, 128], a: [32, 14] }, tail: { c: [288, 128, 128, 64], a: [112, 32] },
  neck: [236, 60], hipF: [214, 112], hipR: [66, 112], tailRoot: [30, 58], legLen: 104,
};
// ActorInfo.scale, for the game-size strip (ActorCatalog.cs).
const SCALE = { med_peasant: 0.95, med_knight: 1.08, med_baron: 1.3, med_boar: 1.4, pre_caveman: 1.02, pre_brute: 1.25, pre_gatherer: 0.95, pre_chief: 1.35, pre_mammoth: 2.6, pre_sabretooth: 1.3, rom_gladiator: 1.08, rom_citizen: 0.97, rom_champion: 1.32, rom_lion: 1.35, west_gunslinger: 1.02, west_heavy: 1.2, west_miner: 0.95, west_baron: 1.25, west_bear: 1.7, six_enforcer: 1.2, six_hardhat: 1.02, six_civilian: 0.98, six_boss: 1.25, six_dog: 0.9, fut_mech: 1.35, fut_clerk: 0.97, fut_overseer: 1.5, fut_hound: 0.95, egy_labourer: 0.97, egy_overseer: 1.03, egy_scribe: 0.95, egy_bodyguard: 1.1, egy_vizier: 1.3, egy_croc: 1.4 };

let _n = 0;
const part = (img, p) => `<svg x="${-p.a[0]}" y="${-p.a[1]}" width="${p.c[2]}" height="${p.c[3]}" viewBox="${p.c[0]} ${p.c[1]} ${p.c[2]} ${p.c[3]}"><use href="#${img}"/></svg>`;
const at = (x, y, deg, inner, dark) => `<g transform="translate(${x} ${y}) rotate(${deg})"${dark ? ' filter="url(#far)"' : ''}>${inner}</g>`;
const defImg = (file, w, h) => { const id = 'im' + (_n++); return [id, `<image id="${id}" width="${w}" height="${h}" href="data:image/png;base64,${fs.readFileSync(file).toString('base64')}"/>`]; };

/** Humanoid assembled with its feet at (0,0). pose: {head, aU, aL, faU, faL, lU, lL, flU, flL, shield, held} (degrees, clockwise). */
function humanoid(file, pose = {}, marks = false) {
  const [id, def] = defImg(file, 512, 256), p = { head: 0, aU: 0, aL: 0, faU: 0, faL: 0, lU: 0, lL: 0, flU: 0, flL: 0, held: true, shield: false, ...pose };
  const limb = (j, up, lo, a1, a2, len, dark, extra = '') => at(j[0], j[1], a1, part(id, up) + at(0, len, a2, extra + part(id, lo)), dark);
  const o = [];
  o.push(limb(HUM.armFar, HUM.armU, HUM.armL, p.faU, p.faL, HUM.armLen, true));
  o.push(limb(HUM.legFar, HUM.legU, HUM.legL, p.flU, p.flL, HUM.legLen, true));
  // runtime sorting: far arm -5/-4, far leg -3, torso 0, near leg 1, head 2, item 3, near arm 4/5, shield 6
  o.push(part(id, HUM.torso));
  o.push(limb(HUM.legNear, HUM.legU, HUM.legL, p.lU, p.lL, HUM.legLen, false));
  o.push(at(0, 0, p.head, part(id, HUM.head)));
  o.push(limb(HUM.armNear, HUM.armU, HUM.armL, p.aU, p.aL, HUM.armLen, false, p.held ? at(0, 30, HUM.itemRot, part(id, HUM.held)) : ''));
  // the shield is sorted in front of everything (sortingOrder 6)
  if (p.shield) {
    const r = d => d * Math.PI / 180, a1 = r(p.faU), a2 = r(p.faU + p.faL);
    // ActorRig: shield on the far forearm at (0.1, -0.2) m from the elbow, i.e. 10 px forward, 20 px down
    const ex = HUM.armFar[0] - Math.sin(a1) * 30, ey = HUM.armFar[1] + Math.cos(a1) * 30;
    o.push(at(ex + Math.cos(a2) * 10 - Math.sin(a2) * 20, ey + Math.sin(a2) * 10 + Math.cos(a2) * 20, p.faU + p.faL, part(id, HUM.shield)));
  }
  if (marks) for (const j of [[0, 0], HUM.armNear, HUM.legNear]) o.push(`<circle cx="${j[0]}" cy="${j[1]}" r="2" fill="#f0f"/>`);
  // feet: hip + thigh + shin + sole below the torso neck
  const feet = HUM.hip[1] + HUM.legLen + HUM.sole;
  return { def, body: `<g transform="translate(0 ${-feet})">${o.join('')}</g>` };
}
/** Quadruped assembled with its soles at y = 0 and the body cell's left edge at x = 0. */
function quadruped(file, pose = {}) {
  const [id, def] = defImg(file, 512, 256), p = { head: 0, f: 0, r: 0, ff: 0, fr: 0, tail: 0, ...pose };
  const o = [];
  // ActorRig.BuildQuadruped: far legs 0.06 m forward, near legs 0.05 m back, at 169 px/m
  o.push(at(QUAD.hipF[0] + 10, QUAD.hipF[1], p.ff, part(id, QUAD.legF), true), at(QUAD.hipR[0] + 10, QUAD.hipR[1], p.fr, part(id, QUAD.legR), true));
  o.push(at(QUAD.tailRoot[0], QUAD.tailRoot[1], p.tail, part(id, QUAD.tail)));   // sorting: far legs -3, tail -1, body 0
  o.push(part(id, QUAD.body));
  o.push(at(QUAD.hipF[0] - 8, QUAD.hipF[1], p.f, part(id, QUAD.legF)), at(QUAD.hipR[0] - 8, QUAD.hipR[1], p.r, part(id, QUAD.legR)));
  o.push(at(QUAD.neck[0], QUAD.neck[1], p.head, part(id, QUAD.head)));
  return { def, body: `<g transform="translate(0 ${-(QUAD.hipF[1] + QUAD.legLen)})">${o.join('')}</g>` };
}

// Poses copied from ActorRig.AnimateHumanoid (Unity degrees, counter-clockwise) and converted to SVG (clockwise).
const unity = u => ({ head: -(u.head || 0), aU: -u.aU, aL: -u.aL, faU: -u.bU, faL: -u.bL, lU: -(u.lU || 0), lL: -(u.lL || 0), flU: -(u.mU || 0), flL: -(u.mL || 0), shield: !!u.shield });
const STAND = unity({ aU: 5, aL: 8, bU: -3, bL: 8 });                                   // Pose.Idle
const STRIDE = unity({ aU: -18, aL: 20, bU: 18, bL: 20, lU: 22.6, lL: -21.4, mU: -22.6, mL: 0 }); // Pose.Walk, mid-stride
const SENTRY = unity({ aU: 70, aL: 30, bU: 60, bL: 70, shield: true });                // Pose.Sentry with .Shield()
const FAR = '<filter id="far"><feColorMatrix type="matrix" values="0.62 0 0 0 0  0 0.6 0 0 0  0 0 0.64 0 0  0 0 0 1 0"/></filter>';
const BG = '#74828e';

async function page(figs, cellW, cellH, cols, out, footY) {
  // figs: [{def, body, label, s}]
  const rows = Math.ceil(figs.length / cols), W = cols * cellW, Hh = rows * cellH, o = [`<rect width="${W}" height="${Hh}" fill="${BG}"/>`];
  let defs = FAR;
  figs.forEach((f, i) => {
    const x = (i % cols) * cellW, y = Math.floor(i / cols) * cellH;
    defs += f.def;
    o.push(`<rect x="${x}" y="${y + footY}" width="${cellW}" height="${cellH - footY}" fill="#5c6872"/>`);
    o.push(`<g transform="translate(${x + (f.x ?? cellW / 2)} ${y + footY}) scale(${f.s || 1})">${f.body}</g>`);
    if (f.label) o.push(`<text x="${x + 6}" y="${y + cellH - 6}" font-family="sans-serif" font-size="12" fill="#fff">${f.label}</text>`);
  });
  await L.render(L.svg(W, Hh, o, defs), out);
}

/** written: [{file, label, group}] from gen_actors, or null to scan Resources/Art/Actors. */
async function build(written, outDir) {
  const names = [];
  const hum = written.filter(w => w.group === 'humanoid'), quad = written.filter(w => w.group === 'quadruped'), single = written.filter(w => w.group === 'single');
  // 1) full-size: idle, walk and sentry-with-shield, exactly as the runtime poses them; three characters per row
  for (let i = 0; i < hum.length; i += 12) {
    const figs = [];
    for (const h of hum.slice(i, i + 12)) {
      figs.push({ ...humanoid(h.file, STAND), label: h.label, x: 105 });
      figs.push({ ...humanoid(h.file, STRIDE), label: 'walk', x: 105 });
      figs.push({ ...humanoid(h.file, SENTRY), label: 'sentry+shield', x: 95 });
    }
    const name = `rig_humanoids_${1 + i / 12}.png`;
    await page(figs, 210, 400, 9, path.join(outDir, name), 370); names.push(name);
  }
  if (quad.length) {
    const figs = [];
    for (const q of quad) {
      figs.push({ ...quadruped(q.file, {}), label: q.label, x: 30, s: 0.9 });
      figs.push({ ...quadruped(q.file, { head: -10, f: -22, r: 20, ff: 18, fr: -18, tail: 14 }), label: '', x: 30, s: 0.9 });
    }
    await page(figs, 400, 290, 4, path.join(outDir, 'rig_quadrupeds.png'), 262); names.push('rig_quadrupeds.png');
  }
  // 2) game size: everybody at roughly the on-screen size (1.8 m = 80 px), scaled by ActorInfo.scale
  const figs = [];
  for (const h of hum) figs.push({ ...humanoid(h.file, STAND), label: h.label.replace(/^hero_/, 'h_'), s: 80 / 182 * (SCALE[h.label] || 1), x: 44 });
  // quadruped sheets are cut at 169 px/m and the drone at 160 px/m (ActorRig.QuadPPU / SinglePPU)
  for (const q of quad) figs.push({ ...quadruped(q.file, {}), label: q.label, s: 80 / 182 * 100 / 169 * (SCALE[q.label] || 1), x: 4 });
  for (const d of single) { const [id, def] = defImg(d.file, 256, 128); figs.push({ def, body: `<g transform="translate(-128 -190)"><use href="#${id}"/></g>`, label: d.label, s: 80 / 182 * 100 / 160, x: 60 }); }
  if (figs.length) { await page(figs, 130, 190, 13, path.join(outDir, 'rig_gamesize.png'), 168); names.push('rig_gamesize.png'); }
  return names;
}

// Wildlife (Scenery.cs Critter): frames cut at (i*64, 0, 64, 64); pivot (32,32) for flyers, (32,60) for ground kinds.
const FLYERS = new Set(['crow', 'pterosaur', 'dragonfly', 'dove', 'seagull', 'vulture', 'pigeon', 'mini_drone', 'robo_pigeon']);
/** Both frames of every critter at 3x with the runtime pivot marked, plus a game-size strip beside a hero. */
async function wildlife(written, outDir, heroFile) {
  const wl = written.filter(w => w.group === 'wildlife');
  if (!wl.length) return [];
  const Z = 3, cw = 64 * Z * 2 + 30, ch = 64 * Z + 30, cols = 3, rows = Math.ceil(wl.length / cols), o = [`<rect width="${cols * cw}" height="${rows * ch}" fill="${BG}"/>`];
  let defs = '';
  wl.forEach((w, i) => {
    const x = (i % cols) * cw + 10, y = Math.floor(i / cols) * ch + 6, [id, def] = defImg(w.file, 128, 64), fly = FLYERS.has(w.label);
    defs += def;
    for (let f = 0; f < 2; f++) {
      const fx = x + f * (64 * Z + 10);
      o.push(`<rect x="${fx}" y="${y}" width="${64 * Z}" height="${64 * Z}" fill="none" stroke="#5c6872"/>`);
      if (!fly) o.push(`<rect x="${fx}" y="${y + 60 * Z}" width="${64 * Z}" height="${4 * Z}" fill="#5c6872"/>`);
      o.push(`<svg x="${fx}" y="${y}" width="${64 * Z}" height="${64 * Z}" viewBox="${f * 64} 0 64 64"><use href="#${id}"/></svg>`);
      const py = fly ? 32 : 60;
      o.push(`<path d="M${fx + 32 * Z - 6},${y + py * Z}h12M${fx + 32 * Z},${y + py * Z - 6}v12" stroke="#f0f" stroke-width="2"/>`);
    }
    o.push(`<text x="${x}" y="${y + ch - 12}" font-family="sans-serif" font-size="13" fill="#fff">${w.label} (${fly ? 'flyer, pivot centre' : 'ground, pivot 32,60'})</text>`);
  });
  await L.render(L.svg(cols * cw, rows * ch, o, defs), path.join(outDir, 'rig_wildlife.png'));
  // game size: 1 m = 44 px (a 1.8 m hero is 80 px), critters at PPU 100 like everything else
  const s = 80 / 182, W2 = 1100, H2 = 120, g = [`<rect width="${W2}" height="${H2}" fill="${BG}"/><rect y="96" width="${W2}" height="24" fill="#5c6872"/>`];
  let d2 = FAR;
  if (heroFile) { const h = humanoid(heroFile, STAND); d2 += h.def; g.push(`<g transform="translate(30 96) scale(${s})">${h.body}</g>`); }
  wl.forEach((w, i) => {
    const [id, def] = defImg(w.file, 128, 64), fly = FLYERS.has(w.label), x = 70 + i * 57;
    d2 += def;
    g.push(`<g transform="translate(${x} ${fly ? 50 : 96}) scale(${s})"><svg x="-32" y="${fly ? -32 : -60}" width="64" height="64" viewBox="0 0 64 64"><use href="#${id}"/></svg></g>`);
  });
  await L.render(L.svg(W2, H2, g, d2), path.join(outDir, 'rig_wildlife_gamesize.png'));
  return ['rig_wildlife.png', 'rig_wildlife_gamesize.png'];
}

module.exports = { build, wildlife, humanoid, quadruped, HUM, QUAD };

if (require.main === module) (async () => {
  const outDir = process.argv[2] || '/tmp/claude-0/s/546216622752/scratchpad/art_actors';
  const dir = path.join(L.ROOT, 'Actors'), Q = require('./actors_quadruped.cjs');
  const written = fs.readdirSync(dir).filter(f => f.endsWith('.png')).sort().map(f => { const label = f.replace('.png', ''); return { file: path.join(dir, f), label, group: label === 'fut_drone' ? 'single' : Q.BEASTS[label] ? 'quadruped' : 'humanoid' }; });
  fs.mkdirSync(outDir, { recursive: true });
  console.log('Wrote', (await build(written, outDir)).join(', '));
  await L.close();
})().catch(e => { console.error(e); process.exit(1); });
