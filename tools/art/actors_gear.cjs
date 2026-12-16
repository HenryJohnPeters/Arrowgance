// Bows (64x192) and arrows (128x32). Anchors: docs/ART_PIPELINE.md ("Gear").
//   Bow: vertical, belly bulging right, grip centre (36,96), limb tips (16,8) and (16,184), no string.
//   Arrow: shaft along y = 16, tip at x = 124, nock at x = 6.
const L = require('./lib.cjs');
const A = require('./actors_lib.cjs');
const { tube } = require('./actors_quadruped.cjs');
const { flame, spark } = require('./actors_items.cjs');
const { PAL, ERA, OUTLINE, shade } = L;
const { P, S, F, D, HL, dot, G, rot, tr, glow } = A;

// Limb centre lines; every one passes exactly through the tips and the grip centre.
const LONG = [[16, 8], [25, 34], [32, 64], [36, 96], [32, 128], [25, 158], [16, 184]];
const RECURVE = [[16, 8], [13, 22], [20, 44], [31, 70], [36, 96], [31, 122], [20, 148], [13, 170], [16, 184]];
const FLAT = [[16, 8], [28, 30], [34, 62], [36, 96], [34, 130], [28, 162], [16, 184]];
const mirror = pts => pts.map(q => [q[0], 192 - q[1]]);
const wrap = (y0, y1, c, x = 36, w = 12) => S(P.rr(x - w / 2, y0, w, y1 - y0, 4), c, { sw: 2.5, inner: (() => { let s = ''; for (let y = y0 + 4; y < y1; y += 5) s += D(`M${x - w},${y + 2}L${x + w},${y - 2}`, shade(c, -0.35), 1.5); return s; })() });
const band = (x, y, a, c, w = 12) => tr(rot(S(P.rr(-w / 2, -2.5, w, 5, 1.5), c, { sw: 2, op: 0 }), a), x, y);
const nock = (c, r = 3.4) => S(P.ell(16, 8, r, r), c, { sw: 2.5, op: 0 }) + S(P.ell(16, 184, r, r), c, { sw: 2.5, op: 0 });

const BOWS = {
  // The Old Yew: plain, honest, with a few barrow runes that faintly glow.
  yew: () => L.svg(64, 192, [
    S(tube(LONG, [5, 7, 9, 10, 9, 7, 5]), '#b8823f', { inner: D(P.curve(LONG.map(q => [q[0] - 2.5, q[1]])), '#e0c080', 2.5), dx: 3, dy: 0 }),
    D('M27,46l4,3M29,54l4,3M27,140l4,-3M29,132l4,-3', '#7ad8c8', 2), wrap(84, 108, PAL.leather), nock('#e8dfc4'),
  ]),
  // Blackthorne's Warbow: heavy, black, gold-banded, liberated.
  warbow: () => L.svg(64, 192, [
    S(tube(LONG, [6, 9, 12, 13, 12, 9, 6]), '#3a323c', { dx: 3, dy: 0, hi: HL(P.curve(LONG.slice(1, 6).map(q => [q[0] - 3, q[1]])), 2, 0.25) }),
    band(24.5, 34, 20, PAL.gold, 13), band(31.5, 62, 8, PAL.gold, 15), band(31.5, 130, -8, PAL.gold, 15), band(24.5, 158, -20, PAL.gold, 13),
    wrap(82, 110, '#8a1e24', 36, 15), dot(36, 96, 3, PAL.gold), nock('#e8dfc4', 4),
  ]),
  // Mammoth-Rib Recurve: bone, knuckled ends, sinew lashings.
  bonebow: () => L.svg(64, 192, [
    S(tube(RECURVE, [7, 8, 9, 11, 12, 11, 9, 8, 7]), PAL.bone, { dx: 3, dy: 0, inner: D('M22,50l5,3M27,62l5,2M22,142l5,-3M27,130l5,-2', '#b8a888', 2) }),
    S(P.ell(15, 9, 5.5, 5), PAL.bone, { sw: 2.5 }), S(P.ell(15, 183, 5.5, 5), PAL.bone, { sw: 2.5 }),
    band(17, 34, 35, '#8a4a34', 12), band(17, 158, -35, '#8a4a34', 12), wrap(84, 108, '#7a3a2a', 36, 14),
    S('M40,88L48,96L40,104Z', '#e86a30', { sw: 2, op: 0 }),
  ]),
  // Legion Composite: regulation red and brass.
  legion: () => L.svg(64, 192, [
    S(tube(RECURVE, [5, 7, 9, 10, 11, 10, 9, 7, 5]), '#b8322a', { dx: 3, dy: 0, inner: D(P.curve(RECURVE.map(q => [q[0] - 2.5, q[1]])), '#e8dcc0', 2) }),
    band(19, 42, 30, PAL.brass, 12), band(30, 68, 14, PAL.brass, 13), band(30, 124, -14, PAL.brass, 13), band(19, 150, -30, PAL.brass, 12),
    wrap(84, 108, '#5a3d28', 36, 13), S(P.rr(38, 90, 6, 12, 2), PAL.brass, { sw: 2, op: 0 }), nock(PAL.brass, 3.8),
  ]),
  // Calloway Repeater: a lever-action bow. Walnut, gunmetal, cams, and a lever loop.
  repeater: () => L.svg(64, 192, [
    D('M40,104Q56,108 54,122Q50,134 38,128', OUTLINE, 7.5), D('M40,104Q56,108 54,122Q50,134 38,128', '#8d99a8', 3),
    S(tube(FLAT, [5, 6, 7, 8, 7, 6, 5]), '#6e7884', { dx: 3, dy: 0, hi: HL(P.curve(FLAT.slice(1, 6).map(q => [q[0] - 2, q[1]])), 1.5, 0.45) }),
    S(P.rr(29, 70, 14, 52, 5), '#7a4e2c', { sw: 2.5, inner: D('M31,80h12M31,112h12', '#4a2e18', 2), hi: HL('M33,76v14', 2, 0.3) }),
    S(P.rr(41, 80, 10, 18, 3), '#4b4f57', { sw: 2.5, inner: D('M41,86h10M41,92h10', '#8d99a8', 1.5) }),
    S(P.ell(16, 9, 6, 6), '#8d99a8', { sw: 2.5 }), dot(16, 9, 2, OUTLINE), S(P.ell(16, 183, 6, 6), '#8d99a8', { sw: 2.5 }), dot(16, 183, 2, OUTLINE),
    dot(36, 74, 1.8, PAL.brass), dot(36, 118, 1.8, PAL.brass),
  ]),
  // The Carnaby: fibreglass, paisley, loud.
  carnaby: () => L.svg(64, 192, [
    S(tube(RECURVE, [6, 8, 11, 12, 12, 12, 11, 8, 6]), '#f03e8c', {
      dx: 3, dy: 0, inner: F(P.rr(0, 0, 64, 62), '#38c8c8') + F(P.rr(0, 130, 64, 62), '#f0a030') + [[20, 40, '#fff'], [28, 58, '#f03e8c'], [31, 78, '#ffe060'], [33, 116, '#38c8c8'], [28, 136, '#fff'], [20, 154, '#6a3a8a'], [15, 24, '#f03e8c'], [15, 168, '#fff']].map(q => dot(q[0], q[1], 3, q[2])).join('') + D('M0,62h64M0,130h64', OUTLINE, 2),
      hi: HL(P.curve(RECURVE.slice(1, 8).map(q => [q[0] - 3, q[1]])), 2, 0.55),
    }),
    wrap(84, 108, '#f4efe4', 36, 14), nock('#ffe060', 4),
  ]),
  // The Sovereign (Royal Warrant): gilded recurve, royal-blue lacquer, a ruby at the grip and crowned tips.
  sovereign: () => L.svg(64, 192, [
    glow(36, 96, 22, '#ffe08a', 0.35),
    S(tube(RECURVE, [6, 8, 10, 12, 13, 12, 10, 8, 6]), '#24357a', {
      dx: 3, dy: 0, inner: D(P.curve(RECURVE.map(q => [q[0] - 2.5, q[1]])), PAL.gold, 2.5),
      hi: HL(P.curve(RECURVE.slice(1, 8).map(q => [q[0] - 3.5, q[1]])), 1.5, 0.35),
    }),
    band(15, 24, 40, PAL.gold, 12), band(24, 50, 25, PAL.gold, 14), band(33, 74, 10, PAL.gold, 15),
    band(33, 118, -10, PAL.gold, 15), band(24, 142, -25, PAL.gold, 14), band(15, 168, -40, PAL.gold, 12),
    wrap(84, 108, '#7a1426', 36, 15),
    S(P.ell(44, 96, 5, 6.5), '#d0203c', { sw: 2.5, hi: HL('M42,93l2,-2', 1.5, 0.7) }),
    S('M10,10L13,2L16,7L19,2L22,10Z', PAL.gold, { sw: 2, op: 0 }), S('M10,182L13,190L16,185L19,190L22,182Z', PAL.gold, { sw: 2, op: 0 }),
    dot(16, 8, 2.2, '#d0203c'), dot(16, 184, 2.2, '#d0203c'),
  ]),
  // Mag-Rail Longbow: technically a particle accelerator.
  magrail: () => L.svg(64, 192, [
    glow(36, 96, 26, '#38e8d0', 0.4),
    S(P.poly([[16, 5], [22, 8], [34, 44], [42, 78], [42, 114], [34, 148], [22, 184], [16, 187], [12, 182], [22, 146], [29, 114], [29, 78], [22, 46], [12, 10]]), '#2a3a4e', {
      dx: 3, dy: 0, inner: D(P.open([[17, 12], [27, 46], [35, 78]]), '#38e8d0', 2.5) + D(P.open([[17, 180], [27, 146], [35, 114]]), '#38e8d0', 2.5) + D('M22,46L34,44M22,146L34,148', OUTLINE, 2),
    }),
    S(P.rr(28, 80, 16, 32, 4), '#1e2a3a', { sw: 2.5, inner: F(P.rr(31, 85, 4, 22, 2), '#f04a8a') }),
    S(P.rr(42, 88, 8, 16, 3), '#5d6b7c', { sw: 2.5, op: 0 }),
    glow(16, 8, 7, '#38e8d0', 0.7), S(P.ell(16, 8, 3.6, 3.6), '#bffff4', { sw: 2.5, op: 0 }), glow(16, 184, 7, '#38e8d0', 0.7), S(P.ell(16, 184, 3.6, 3.6), '#bffff4', { sw: 2.5, op: 0 }),
    dot(27, 60, 2, '#f04a8a'), dot(27, 132, 2, '#f04a8a'),
  ]),
  // The Overseer's Composite: horn and sinew, recurved, gold-leaf bands, lapis grip. Signed off in triplicate.
  overseer: () => L.svg(64, 192, [
    S(tube(RECURVE, [6, 7, 9, 10, 11, 10, 9, 7, 6]), '#4a3428', { dx: 3, dy: 0, inner: D(P.curve(RECURVE.map(q => [q[0] - 2.6, q[1]])), '#e8d8b0', 2.2) + D(P.curve(RECURVE.slice(2, 7).map(q => [q[0] + 1.5, q[1]])), '#2a1c14', 1.5) }),
    band(13.5, 24, 4, '#e2b648', 10), band(19, 42, 30, '#e2b648', 12), band(30, 68, 14, '#e2b648', 13), band(30, 124, -14, '#e2b648', 13), band(19, 150, -30, '#e2b648', 12), band(13.5, 168, -4, '#e2b648', 10),
    [[24.5, 55], [24.5, 137]].map(q => S(`M${q[0]},${q[1] - 4}L${q[0] + 3},${q[1]}L${q[0]},${q[1] + 4}L${q[0] - 3},${q[1]}Z`, '#f4dc84', { sw: 1.5, op: 0 })).join(''),
    wrap(84, 108, '#3b5bd6', 36, 14), S('M41,90L47,96L41,102Z', '#e2b648', { sw: 2, op: 0 }), nock('#e2b648', 3.8),
  ]),
};

// ---------------------------------------------------------------- arrows
/** Shaft from the nock (x = 6) to x1, plus fletching in colour c. */
function arrowBase(c, o = {}) {
  const x1 = o.x1 || 106, sc = o.shaft || '#c9a468', dk = shade(c, -0.3);
  return [
    S(P.rr(6, 14, x1 - 6, 4, 2), sc, { sw: 2.5, op: 0 }),
    S('M11,14L8,5L22,5L33,14Z', c, { sw: 2.5, op: 0, inner: D('M14,6l5,8M20,6l5,8', dk, 1.5) }),
    S('M11,18L8,27L22,27L33,18Z', shade(c, -0.12), { sw: 2.5, op: 0, inner: D('M14,26l5,-8M20,26l5,-8', dk, 1.5) }),
    S(P.rr(4.5, 13, 5, 6, 1.5), o.nock || dk, { sw: 2, op: 0 }),
    o.wrapCol ? F(P.rr(34, 13.5, 4, 5), o.wrapCol) + D('M34,13v6M38,13v6', OUTLINE, 1.5) : '',
  ].join('');
}
const COL = { standard: '#E8E2D0', fire: '#FF8A2A', split: '#B8E060', pierce: '#C8D4E8', explosive: '#FF4A3A', frost: '#7AD8FF', shock: '#FFE84A' };   // Balance.Arrows
const STEEL = '#c3cfdb';
const ARROWS = {
  // Bodkin: honest ash and iron.
  standard: () => L.svg(128, 32, [arrowBase(COL.standard, { x1: 108 }), S('M104,13.5L112,10L124,16L112,22L104,18.5Z', STEEL, { sw: 2.5, dx: 0, dy: 3, hi: HL('M108,14L118,15', 1.5, 0.7) })]),
  // Fire arrow: pitch-soaked rag, alight.
  fire: () => L.svg(128, 32, [arrowBase(COL.fire, { x1: 104, shaft: '#8a5a34' }), glow(106, 14, 20, PAL.fire, 0.5),
    S('M88,16Q92,0 104,6Q102,10 112,8Q110,13 124,16Q112,19 110,26Q102,22 98,27Q94,22 88,16Z', PAL.fire, { sw: 2.5, op: 0 }), F('M94,16Q98,8 104,11Q104,14 114,16Q106,18 104,22Q98,22 94,16Z', PAL.fireCore),
    S(P.rr(96, 12.5, 14, 7, 3), '#3a2a22', { sw: 2, op: 0 }), D('M100,12.5v7M105,12.5v7', '#6a4a34', 1.5)]),
  // Splitter: three heads waiting to go their own ways.
  split: () => L.svg(128, 32, [arrowBase(COL.split, { x1: 100 }), D('M96,16L112,7M96,16L112,25', OUTLINE, 6), D('M96,16L112,7M96,16L112,25', '#c9a468', 2.5),
    S('M108,4.5L122,5L113,11.5Z', STEEL, { sw: 2.5, op: 0 }), S('M108,27.5L122,27L113,20.5Z', STEEL, { sw: 2.5, op: 0 }), S('M104,12.5L124,16L104,19.5Z', STEEL, { sw: 2.5, op: 0.15, dx: 0, dy: 2 }),
    S(P.rr(92, 12.5, 7, 7, 2), COL.split, { sw: 2, op: 0 })]),
  // Pilum Tip: a long armour-piercing shank.
  pierce: () => L.svg(128, 32, [arrowBase(COL.pierce, { x1: 82, shaft: '#b89a68' }), S('M84,13L104,14L124,16L104,18L84,19Z', STEEL, { sw: 2.5, dx: 0, dy: 2, hi: HL('M88,15L112,15.5', 1.5, 0.8) }),
    S(P.rr(76, 11, 10, 10, 2), '#8d99a8', { sw: 2.5, hi: HL('M78,13.5h5', 1.5, 0.6) }), S(P.rr(66, 12.5, 5, 7, 1.5), PAL.brass, { sw: 2, op: 0 })]),
  // Persuader: a stick of dynamite with ambitions.
  explosive: () => L.svg(128, 32, [arrowBase(COL.explosive, { x1: 92 }), S(P.rr(88, 8.5, 30, 15, 4), '#d8402e', { sw: 2.5, dx: 0, dy: 4, inner: F(P.rr(94, 6, 4, 20), '#3a2a22') + F(P.rr(108, 6, 4, 20), '#3a2a22'), hi: HL('M92,11.5h22', 2, 0.35) }),
    S(P.rr(117, 12, 6, 8, 2), '#8a2a20', { sw: 2, op: 0 }), D('M104,8Q102,2 96,3', '#3a2a1a', 2.2), spark(94, 3.5, '#ffe070', 0.75)]),
  // Cold Snap: an ice shard.
  frost: () => L.svg(128, 32, [arrowBase(COL.frost, { x1: 100, shaft: '#b8d8e8' }), glow(108, 16, 18, '#7ad8ff', 0.45),
    S('M96,16L104,6L110,11L124,16L110,21L104,26Z', '#bfeeff', { sw: 2.5, op: 0, inner: F('M104,6L110,11L124,16L104,16Z', '#fff', 0.55) + D('M104,6L104,26M96,16L124,16', '#7ab8d8', 1.5) }),
    S('M92,9L96,13L91,14Z', '#bfeeff', { sw: 1.5, op: 0 }), S('M92,23L96,19L91,18Z', '#bfeeff', { sw: 1.5, op: 0 })]),
  // Livewire: copper coil and prongs.
  shock: () => L.svg(128, 32, [arrowBase(COL.shock, { x1: 100, shaft: '#6a7480' }), glow(112, 16, 16, '#ffe84a', 0.45),
    S(P.rr(92, 11, 14, 10, 3), '#c87a3a', { sw: 2.5, inner: D('M96,9v14M100,9v14M104,9v14', '#7a4420', 1.8) }),
    D('M106,13L116,8L124,11M106,19L116,24L124,21', OUTLINE, 5.5), D('M106,13L116,8L123.5,11M106,19L116,24L123.5,21', '#d8dee6', 2.2),
    F('M110,16L115,12.5L114,15.5L121,14L115,19L116,16.5Z', '#fff7a0'), D('M110,16L115,12.5L114,15.5L121,14L115,19L116,16.5Z', '#b88a10', 1)]),
};

module.exports = { BOWS, ARROWS };
