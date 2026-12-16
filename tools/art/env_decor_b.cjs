// Decor drawings, part B: roman and wild-west scenery. See gen_decor.cjs.
const K = require('./env_decor_kit.cjs');
const { L, PAL, ERA, OUTLINE, shade, mix, n, O, PO, RO, CO, EO, F, FR, FC, FE, D, HI, BAR, BARS, G, glow, glowE, grad, clipped, wheel, leaf, frondO, pts2d, clump, slab, label, bloom, MD } = K;
const { rect, circle, ellipse, pathD, wobble, blob } = L;
const A = require('./env_decor_a.cjs');

const MARBLE = '#e6dfd0', MSHADE = '#b9ae9a', TERRA = '#c8703c', IMP = ERA.roman.accent, GOLD = '#d9a441', BRONZE = '#b8843a';
const BLEACH = '#b8935e', RUST = '#9a5a38', DENIM = ERA.west.b;

/** Outlined flame (layers: orange body, yellow core), base centred at (x,y), height h. */
function flame(x, y, w, h, sw = 2.5) {
  const body = `M${x - w / 2},${y} Q${x - w / 2 - 2},${y - h * 0.45} ${x - w * 0.12},${y - h * 0.7} Q${x - w * 0.2},${y - h * 0.88} ${x},${y - h} Q${x + w * 0.18},${y - h * 0.75} ${x + w * 0.28},${y - h * 0.62} Q${x + w / 2 + 3},${y - h * 0.4} ${x + w / 2},${y}Z`;
  const core = `M${x - w * 0.26},${y} Q${x - w * 0.3},${y - h * 0.3} ${x},${y - h * 0.58} Q${x + w * 0.32},${y - h * 0.3} ${x + w * 0.26},${y}Z`;
  return PO(body, PAL.fire, sw) + F(core, PAL.fireCore) + F(`M${x - w * 0.1},${y - 2} Q${x - w * 0.12},${y - h * 0.15} ${x},${y - h * 0.28} Q${x + w * 0.12},${y - h * 0.15} ${x + w * 0.1},${y - 2}Z`, '#fff8d0');
}
/** Laurel sprig along a quadratic; leaves alternate sides. */
function laurel(ax, ay, cx, cy, bx, by, k, size, fill, sw = 2) {
  let s = D(`M${ax},${ay} Q${cx},${cy} ${bx},${by}`, shade(fill, -0.35), 2);
  for (let i = 1; i <= k; i++) {
    const t = i / (k + 0.5), u = 1 - t, px = u * u * ax + 2 * u * t * cx + t * t * bx, py = u * u * ay + 2 * u * t * cy + t * t * by;
    const tx = 2 * u * (cx - ax) + 2 * t * (bx - cx), ty = 2 * u * (cy - ay) + 2 * t * (by - cy), l = Math.hypot(tx, ty) || 1, nx = -ty / l, ny = tx / l;
    for (const sd of [-1, 1]) s += leaf(px, py, px + (tx / l * 0.6 + nx * sd) * size, py + (ty / l * 0.6 + ny * sd) * size, size * 0.32, fill, sw);
  }
  return s;
}
/** Amphora standing at (x, base) height h. */
function amphora(x, base, h, fill = TERRA) {
  const w = h * 0.42, t = base - h;
  const d = `M${x - w * 0.18},${t + h * 0.08} L${x - w * 0.16},${t + h * 0.2} Q${x - w * 0.62},${t + h * 0.3} ${x - w * 0.5},${t + h * 0.6} Q${x - w * 0.3},${base - h * 0.08} ${x},${base} Q${x + w * 0.3},${base - h * 0.08} ${x + w * 0.5},${t + h * 0.6} Q${x + w * 0.62},${t + h * 0.3} ${x + w * 0.16},${t + h * 0.2} L${x + w * 0.18},${t + h * 0.08}Z`;
  let s = BAR(`M${x - w * 0.16},${t + h * 0.12} Q${x - w * 0.5},${t + h * 0.12} ${x - w * 0.36},${t + h * 0.3}`, 3.5, fill, 2.5) + BAR(`M${x + w * 0.16},${t + h * 0.12} Q${x + w * 0.5},${t + h * 0.12} ${x + w * 0.36},${t + h * 0.3}`, 3.5, fill, 2.5);
  s += PO(d, fill, 2.5) + clipped(d, FR(x + w * 0.1, t, w, h, shade(fill, -0.3), 0.45) + FR(x - w, t + h * 0.38, w * 2, 3, '#2a1b12', 0.55));
  s += RO(x - w * 0.24, t, w * 0.48, h * 0.08, shade(fill, 0.08), 1.5, 2.5) + HI(`M${x - w * 0.36},${t + h * 0.36} Q${x - w * 0.36},${t + h * 0.56} ${x - w * 0.2},${t + h * 0.74}`, 2.5, 0.4);
  return s;
}

// ================================================================== roman
function cypress(W, H, r) {
  const sw = 4, B = H - 3, g1 = '#40683c', dk = shade(g1, -0.3);
  let s = BAR(`M90,540 L90,${B - 4}`, 16, '#6a4a2e', sw, 'butt') + RO(70, B - 8, 40, 8, '#6a4a2e', 2, 3);
  const pts = [];
  for (let i = 0; i <= 16; i++) { const t = i / 16, y = 8 + t * 540, wd = Math.pow(Math.sin(Math.min(1, t * 1.25) * Math.PI * 0.5), 0.8) * 76 * (t > 0.85 ? 1 - (t - 0.85) * 2.2 : 1); pts.push([90 + wd + (i % 2 ? r.range(2, 8) : 0), y]); }
  const left = []; for (let i = 16; i >= 0; i--) { const t = i / 16, y = 8 + t * 540 + 10, wd = Math.pow(Math.sin(Math.min(1, t * 1.25) * Math.PI * 0.5), 0.8) * 76 * (t > 0.85 ? 1 - (t - 0.85) * 2.2 : 1); left.push([90 - wd - (i % 2 ? 0 : r.range(2, 8)), y]); }
  const d = blob([[90, 4], ...pts.slice(1), ...left.slice(0, -1)]);
  let tx = FR(110, 0, 80, 600, dk, 0.45);
  for (let i = 0; i < 34; i++) { const y = r.range(40, 530), x = 90 + r.range(-50, 50); tx += D(`M${n(x - 9)},${n(y)} Q${n(x)},${n(y - 12)} ${n(x + 9)},${n(y)}`, dk, 2.5, 0.75); }
  for (let i = 0; i < 10; i++) { const y = r.range(80, 480), x = 90 + r.range(-50, -10); tx += D(`M${n(x - 7)},${n(y)} Q${n(x)},${n(y - 10)} ${n(x + 7)},${n(y)}`, shade(g1, 0.25), 2.5, 0.7); }
  s += pathD(d, O(g1, sw)) + clipped(d, tx) + HI('M70,120 Q48,260 52,420', 4, 0.2);
  return s;
}
function laurel_banner(W, H, r) {
  const B = H - 3;
  let s = BAR(`M50,30 L50,${B - 4}`, 7, '#7a5434', 3) + PO(`M46,${B - 8} L54,${B - 8} L50,${B}Z`, BRONZE, 2.5);
  const cloth = 'M16,58 L84,58 L84,196 L16,196Z';
  s += PO(cloth, IMP) + clipped(cloth, FR(62, 58, 30, 140, '#000', 0.22) + D('M30,62 L32,192 M70,62 L68,192', shade(IMP, -0.35), 2, 0.6) + FR(16, 58, 68, 8, GOLD) + FR(16, 66, 68, 2.5, '#2a1b12', 0.4)) + PO(cloth, 'none');
  for (let x = 18; x < 84; x += 8) s += PO(`M${x},196 L${x + 6},196 L${x + 4},212 L${x + 2},212Z`, GOLD, 2);
  s += laurel(50, 168, 24, 146, 34, 100, 4, 13, '#8ab04a') + laurel(50, 168, 76, 146, 66, 100, 4, 13, '#8ab04a');
  s += CO(50, 138, 9, GOLD, 2.5) + FC(47, 135, 2.5, '#fff');
  s += BAR('M8,54 L92,54', 6, GOLD, 3) + CO(8, 54, 5, GOLD, 2.5) + CO(92, 54, 5, GOLD, 2.5);
  s += BAR('M8,58 L8,96', 2.5, GOLD, 1.5) + BAR('M92,58 L92,96', 2.5, GOLD, 1.5) + EO(8, 100, 4, 6, IMP, 2) + EO(92, 100, 4, 6, IMP, 2);
  s += laurel(50, 44, 34, 34, 38, 8, 2, 11, '#8ab04a', 1.8) + laurel(50, 44, 66, 34, 62, 8, 2, 11, '#8ab04a', 1.8) + PO('M44,30 L50,6 L56,30Z', GOLD, 2.5);
  return s;
}
function fountain(W, H, r) {
  const B = H - 3, wt = '#8ac8ea';
  let s = '';
  for (const sd of [-1, 1]) {
    const d = `M${150 + sd * 66},98 Q${150 + sd * 112},104 ${150 + sd * 116},176`;
    s += pathD(d, { fill: 'none', stroke: '#5a9ac8', strokeWidth: 9, opacity: 0.9, strokeLinecap: 'round' }) + pathD(d, { fill: 'none', stroke: wt, strokeWidth: 6, strokeLinecap: 'round' }) + pathD(d, { fill: 'none', stroke: '#fff', strokeWidth: 1.6, opacity: 0.8, strokeDasharray: '8 10' });
  }
  s += RO(134, 96, 32, 80, MARBLE, 3, 3) + FR(152, 100, 12, 74, MSHADE, 0.7) + D('M142,104 L142,170', MSHADE, 2);
  s += PO('M84,84 L216,84 Q210,104 176,108 L124,108 Q90,104 84,84Z', MARBLE) + FR(84, 84, 132, 5, wt) + F('M170,86 L216,86 Q210,104 176,108 L160,108Z', MSHADE, 0.6);
  s += RO(144, 54, 12, 32, MARBLE, 3, 3) + CO(150, 50, 9, MARBLE, 3) + FC(147, 47, 3, '#fff');
  s += pathD('M150,40 Q150,20 150,14', { stroke: wt, strokeWidth: 6, strokeLinecap: 'round', fill: 'none' }) + CO(150, 12, 4, '#d8f0fa', 2) + CO(140, 22, 2.5, '#d8f0fa', 1.5) + CO(160, 24, 2.5, '#d8f0fa', 1.5);
  const basin = `M16,166 L284,166 L276,${B} L24,${B}Z`;
  s += PO(basin, MARBLE) + clipped(basin, FR(200, 166, 90, 80, MSHADE, 0.55) + D(`M40,196 L260,196 M70,166 L70,${B} M230,166 L230,${B}`, MSHADE, 2) + FR(16, 166, 270, 8, shade(MARBLE, 0.1)));
  s += RO(10, 158, 280, 12, shade(MARBLE, 0.06), 3, 3) + FR(20, 160, 260, 4, wt) + HI('M30,180 L30,224', 3, 0.5);
  for (const x of [70, 230]) s += CO(x, 212, 10, MSHADE, 2.5) + FE(x, 212, 5, 3, '#2a1b12', 0.6);
  return s;
}
function arch(W, H, r) {
  const sw = 4, B = H - 3, dk = MSHADE;
  const shape = `M12,${B} L12,96 L488,96 L488,${B} L336,${B} L336,300 A86,86 0 0 0 164,300 L164,${B}Z`;
  let s = PO(shape, MARBLE, sw, { fillRule: 'evenodd' });
  let inner = FR(330, 90, 170, 470, dk, 0.4) + FR(12, 96, 476, 14, '#000', 0.12);
  for (const x of [52, 112, 388, 448]) inner += FR(x - 14, 110, 28, 440, '#fff', 0.18) + D(`M${x - 6},120 L${x - 6},540 M${x + 6},120 L${x + 6},540`, dk, 2, 0.8);
  inner += D(`M12,${B - 40} L164,${B - 40} M336,${B - 40} L488,${B - 40} M12,250 L140,250 M360,250 L488,250 M164,214 L180,180 M336,214 L320,180 M250,214 L250,190`, dk, 2.5, 0.8);
  inner += FR(24, 270, 110, 120, '#000', 0.08);
  s += clipped(shape, inner);
  for (const x of [52, 112, 388, 448]) s += RO(x - 20, 112, 40, 14, shade(MARBLE, 0.05), 2, 3) + RO(x - 18, B - 40, 36, 16, shade(MARBLE, 0.05), 2, 3);
  s += PO('M236,206 L264,206 L258,236 L242,236Z', shade(MARBLE, 0.08), 3);
  s += PO(`M164,${B} L164,300 A86,86 0 0 1 336,300 L336,${B}`, 'none', sw);
  s += laurel(250, 170, 210, 168, 206, 132, 3, 16, GOLD, 2.5) + laurel(250, 170, 290, 168, 294, 132, 3, 16, GOLD, 2.5);
  s += PO('M40,288 L130,288 L130,380 L40,380Z', shade(MARBLE, -0.06), 3) + PO('M370,288 L460,288 L460,380 L370,380Z', shade(MARBLE, -0.06), 3);
  for (const x0 of [40, 370]) s += PO(`M${x0 + 20},360 L${x0 + 30},320 L${x0 + 46},330 L${x0 + 60},306 L${x0 + 72},360Z`, MSHADE, 2.5) + CO(x0 + 46, 318, 7, MSHADE, 2.5);
  s += slab(6, 84, 488, 18, shade(MARBLE, 0.05), sw, 2, { hi: false });
  s += slab(30, 14, 440, 72, MARBLE, sw, 2, { sx: 0.7, op: 0.3 }) + slab(14, 4, 472, 14, shade(MARBLE, 0.05), sw, 2, { hi: false });
  s += RO(90, 26, 320, 48, '#7a6a58', 2, 3);
  const rr = L.rng('arch-letters');
  for (const [y, k] of [[38, 15], [56, 12]]) { let x = 104 + (15 - k) * 10; for (let i = 0; i < k; i++) { const w = rr.range(10, 16); s += FR(x, y, w, 9, GOLD); x += w + 5; } }
  s += D('M28,130 L28,240', '#fff', 4, 0.35);
  s += D(`M470,${B - 6} L462,${B - 40} L470,${B - 60} M200,${B - 3} L206,${B - 30}`, dk, 2.5);
  return s;
}
function bust(W, H, r) {
  const B = H - 3, mb = MARBLE;
  let s = RO(22, 86, 46, 10, mb, 2, 3) + RO(28, 94, 34, 36, mb, 1, 3) + RO(18, B - 10, 54, 10, mb, 2, 3) + FR(48, 96, 12, 32, MSHADE, 0.8) + D('M36,98 L36,126', MSHADE, 2);
  const torso = 'M14,86 Q14,62 30,58 L60,58 Q76,62 76,86Z';
  s += PO(torso, mb) + clipped(torso, F('M54,56 L80,56 L80,90 L58,90Z', MSHADE, 0.6) + D('M30,62 Q40,76 52,60 M24,70 Q36,84 60,70', MSHADE, 2));
  s += RO(38, 46, 14, 14, mb, 3, 3);
  s += CO(44, 34, 17, mb, 3) + PO('M58,32 L68,40 L58,42Z', mb, 2.5) + F('M50,22 Q62,30 58,46 Q50,52 46,50Z', MSHADE, 0.5);
  s += FC(54, 31, 2.2, '#7a7064') + D('M50,26 L58,27', '#7a7064', 2.2) + D('M50,46 L56,45', MSHADE, 2);
  s += laurel(30, 32, 34, 14, 56, 18, 3, 9, '#8ab04a', 1.6);
  s += D('M30,24 Q32,16 42,14', '#fff', 2.5, 0.6);
  return s;
}
function market_cart(W, H, r) {
  const B = H - 3, wd = '#9a6a3c';
  let s = BAR(`M54,100 L6,${B - 6}`, 8, shade(wd, -0.1));
  s += amphora(84, 82, 64) + amphora(126, 80, 72, shade(TERRA, -0.08)) + amphora(232, 82, 58, shade(TERRA, 0.06));
  s += PO('M156,82 L210,82 L204,56 L162,56Z', '#c9a46a', 2.5) + D('M160,64 L206,64 M158,74 L208,74', shade('#c9a46a', -0.3), 2);
  for (const [x, y] of [[170, 50], [182, 46], [194, 50], [176, 40], [188, 40], [182, 32]]) s += CO(x, y, 6, '#7a3a7a', 2) + FC(x - 2, y - 2, 1.6, '#fff');
  s += CO(206, 50, 9, '#6a9a3a', 2.5) + D('M200,46 Q206,42 212,46', '#3a6a2a', 2);
  s += slab(30, 80, 230, 38, wd, 3, 3) + FR(30, 80, 230, 7, IMP) + PO('M30,80 L260,80 L260,87 L30,87Z', 'none', 2.5) + D('M34,100 L256,100', shade(wd, -0.3), 2);
  for (const x of [50, 145, 240]) s += CO(x, 104, 4, GOLD, 2);
  s += wheel(140, 128, 48, 10, '#7a5030', 8);
  return s;
}
function eagle_standard(W, H, r) {
  const B = H - 3, gold = GOLD, gd = shade(GOLD, -0.3);
  let s = BAR(`M45,64 L45,${B - 6}`, 7, '#7a5434', 3) + PO(`M41,${B - 10} L49,${B - 10} L45,${B}Z`, BRONZE, 2.5);
  s += BAR('M22,140 L68,140', 4, gold, 2.5) + BAR('M24,142 L24,166', 2, IMP, 1.5) + BAR('M66,142 L66,166', 2, IMP, 1.5);
  s += RO(22, 88, 46, 40, IMP, 2, 3) + PO('M22,88 L68,88 L68,128 L22,128Z', 'none', 3.5, { stroke: gold }) + label(45, 113, 'SPQR', 12, gold, { ls: 0.5 });
  for (const y of [172, 202, 232]) s += CO(45, y, 11, gold, 3) + CO(45, y, 5, gd, 2) + FC(41, y - 4, 2.5, '#fff');
  s += PO('M33,264 L57,264 L54,276 L36,276Z', gold, 2.5);
  s += laurel(45, 80, 26, 76, 28, 58, 2, 9, '#8ab04a', 1.6) + laurel(45, 80, 64, 76, 62, 58, 2, 9, '#8ab04a', 1.6);
  s += RO(34, 56, 22, 8, gold, 2, 2.5);
  s += PO('M40,28 L8,4 L14,16 L6,18 L16,28 L8,34 L22,38 L36,44Z', gold, 2.5) + PO('M50,28 L82,4 L76,16 L84,18 L74,28 L82,34 L68,38 L54,44Z', gold, 2.5);
  s += D('M34,34 L16,22 M56,34 L74,22', gd, 2);
  s += PO('M36,56 Q32,40 40,30 Q46,22 52,28 Q58,40 54,56Z', gold, 2.5) + PO('M48,28 Q50,18 58,20 L64,24 L58,27 Q54,26 52,30Z', gold, 2.5) + FC(55, 23, 1.6, OUTLINE);
  s += HI('M40,36 Q38,44 40,52', 2, 0.6) + F('M47,34 Q54,40 52,54 L46,54Z', gd, 0.4);
  return s;
}
function vine_trellis(W, H, r) {
  const B = H - 3, wd = '#9a6a3c', vg = '#6a8a48';
  let s = BARS([[`M24,52 L24,${B}`, 13], [`M276,52 L276,${B}`, 13], [`M150,52 L150,${B}`, 11]], wd, 3, 'butt');
  s += BAR('M6,50 L294,50', 12, shade(wd, 0.08), 3, 'butt') + BAR('M40,70 L84,52 M260,70 L216,52', 6, wd, 2.5);
  for (const x of [60, 100, 200, 240]) s += BAR(`M${x},40 L${x},62`, 7, shade(wd, -0.05), 2.5, 'butt');
  s += BAR(`M28,${B} Q10,190 30,150 Q44,110 26,70`, 5, '#6a4a2e', 2.5) + BAR(`M272,${B} Q290,180 268,140 Q256,100 276,70`, 5, '#6a4a2e', 2.5) + BAR(`M152,${B} Q136,200 156,150 Q166,110 146,70`, 4, '#6a4a2e', 2.5);
  const cs = []; for (let x = 18; x <= 284; x += 26) cs.push([x + r.range(-4, 4), 46 + r.range(-8, 8), r.range(18, 24)]);
  for (const [x, y, rr] of [[28, 120, 16], [272, 110, 16], [150, 124, 14], [36, 84, 18], [262, 84, 18]]) cs.push([x, y, rr]);
  let vein = ''; for (let i = 0; i < 18; i++) { const x = r.range(20, 280), y = r.range(30, 70); vein += D(`M${n(x - 6)},${n(y - 4)} L${n(x)},${n(y + 2)} L${n(x + 6)},${n(y - 4)}`, shade(vg, -0.3), 2, 0.7); }
  s += clump(cs, vg, 3, { extra: vein });
  const grapes = (x, y) => { let g = D(`M${x},${y - 10} L${x},${y - 2}`, '#6a4a2e', 2.5); for (const [dx, dy] of [[-8, 0], [0, 0], [8, 0], [-4, 8], [4, 8], [0, 16], [-8, 0]]) g += CO(x + dx, y + dy + 4, 6, '#6a2a6a', 2); return g + FC(x - 9, y + 2, 1.8, '#fff', 0.8) + FC(x - 1, y + 2, 1.8, '#fff', 0.8); };
  s += grapes(64, 74) + grapes(118, 70) + grapes(196, 76) + grapes(240, 70) + grapes(34, 140);
  return s;
}
function mosaic(W, H, r) {
  const fr = '#c8bca8', bg = '#e8dcc0', blue = '#2e5c9e', sea = '#4a8ab8';
  let s = RO(3, 3, 234, 174, fr, 2, 3);
  const inner = 'M20,20 L220,20 L220,160 L20,160Z';
  let p = FR(0, 0, 240, 180, bg);
  p += FR(20, 20, 200, 12, '#2a2a30') + FR(20, 148, 200, 12, '#2a2a30') + FR(20, 20, 12, 140, '#2a2a30') + FR(208, 20, 12, 140, '#2a2a30');
  let mz = ''; for (let x = 20; x < 220; x += 24) mz += `M${x + 3},29 L${x + 3},23 L${x + 15},23 L${x + 15},29 L${x + 9},29 `;
  for (let x = 20; x < 220; x += 24) mz += `M${x + 3},151 L${x + 3},157 L${x + 15},157 L${x + 15},151 L${x + 9},151 `;
  p += pathD(mz, { fill: 'none', stroke: '#c8a040', strokeWidth: 3 });
  p += F('M32,124 Q60,110 88,124 Q116,138 144,124 Q172,110 208,124 L208,148 L32,148Z', sea);
  p += D('M32,132 Q60,118 88,132 Q116,146 144,132 Q172,118 208,132', '#fff', 3, 0.8);
  p += F('M60,104 Q80,56 132,52 Q164,52 178,72 L192,64 L186,82 Q176,100 150,100 L130,98 Q100,110 84,120 Q74,118 60,104Z', blue);
  p += F('M120,58 L132,38 L140,56Z', blue) + F('M70,108 L50,96 L54,118Z', blue) + F('M110,98 L118,116 L126,98Z', '#1e3c70');
  p += F('M90,96 Q120,90 150,98 Q130,104 100,104Z', '#a8c8e8') + FC(160, 70, 3.5, '#1a1a20') + D('M168,84 Q176,86 184,80', '#1a1a20', 2);
  p += FC(50, 60, 10, '#d9a441') + FC(50, 60, 5, IMP);
  let gr = ''; for (let x = 20; x < 220; x += 7) gr += `M${x},20 L${x},160 `; for (let y = 20; y < 160; y += 7) gr += `M20,${y} L220,${y} `;
  p += pathD(gr, { stroke: '#fff8e8', strokeWidth: 1.2, opacity: 0.45 });
  p += F('M190,160 L220,160 L220,132 L206,140 L200,152Z', fr);
  p += F('M160,20 L220,20 L220,160 L190,160Z', '#000', 0.1);
  s += clipped(inner, p) + PO(inner, 'none', 2.5) + HI('M10,12 L10,120', 3, 0.4) + D('M200,152 L214,138', shade(fr, -0.3), 2);
  return s;
}
function torch_stand(W, H, r) {
  const B = H - 3;
  let s = glow(30, 26, 30, '#ffb040', 0.6);
  s += BARS([[`M30,120 L8,${B - 2}`, 4], [`M30,120 L52,${B - 2}`, 4], [`M30,120 L30,${B - 2}`, 4]], shade(BRONZE, -0.1), 2.5);
  s += BAR('M30,56 L30,124', 6, BRONZE, 3) + RO(22, 116, 16, 10, BRONZE, 3, 2.5) + RO(24, 84, 12, 8, shade(BRONZE, 0.1), 2, 2.5);
  s += flame(30, 46, 30, 44);
  s += PO('M8,42 L52,42 Q50,60 30,62 Q10,60 8,42Z', BRONZE) + F('M34,44 L52,42 Q50,60 30,62Z', shade(BRONZE, -0.3), 0.5) + HI('M14,46 Q18,54 26,58', 2, 0.5);
  s += RO(5, 38, 50, 7, shade(BRONZE, 0.12), 3, 2.5);
  return s;
}

// ================================================================== west
function tumbleweed(W, H, r) {
  const B = H - 3, cx = 60, cy = 62, R = 52, tw = '#c8a868', paths = [];
  const pt = (a, rr) => [cx + Math.cos(a) * rr, Math.min(B - 3, cy + Math.sin(a) * rr)];
  for (let i = 0; i < 7; i++) {            // rim arcs give the ball its round silhouette
    const a1 = i / 7 * Math.PI * 2 + r.range(-0.2, 0.2), a2 = a1 + r.range(1.1, 1.6), rr = R * r.range(0.86, 0.98);
    const [x1, y1] = pt(a1, rr), [x2, y2] = pt(a2, rr), [xm, ym] = pt((a1 + a2) / 2, rr * 1.12);
    paths.push([`M${n(x1)},${n(y1)} Q${n(xm)},${n(ym)} ${n(x2)},${n(y2)}`, 4, shade(tw, -0.12)]);
  }
  for (let i = 0; i < 20; i++) {
    const a1 = r.range(0, Math.PI * 2), a2 = a1 + r.range(1.4, 3.2), r1 = R * r.range(0.55, 0.95), r2 = R * r.range(0.55, 0.95), am = (a1 + a2) / 2 + r.range(-0.6, 0.6), rm = R * r.range(0, 0.6);
    const [x1, y1] = pt(a1, r1), [x2, y2] = pt(a2, r2), [xm, ym] = pt(am, rm);
    paths.push([`M${n(x1)},${n(y1)} Q${n(xm)},${n(ym)} ${n(x2)},${n(y2)}`, i % 3 ? 2.5 : 3.5, i % 4 ? tw : shade(tw, 0.15)]);
  }
  for (let i = 0; i < 10; i++) { const a = r.range(0, Math.PI * 2), [x, y] = pt(a, R * 0.95); paths.push([`M${n(x)},${n(y)} L${n(x + Math.cos(a + 0.5) * 10)},${n(Math.min(B - 2, y + Math.sin(a + 0.5) * 10))}`, 2.5, tw]); }
  return BARS(paths, tw, 2) + HI('M24,40 Q36,18 60,14', 2.5, 0.45);
}
function wanted_poster(W, H, r) {
  const pp = '#e8d6a8', ink = '#3a2a1e';
  const d = 'M4,6 L74,3 L77,40 L74,106 L42,104 L34,108 L6,106 L3,60Z';
  let s = PO(d, pp, 2.5);
  let c = FE(60, 86, 14, 10, '#c8a870', 0.5) + F('M56,3 L78,3 L78,30Z', shade(pp, -0.2), 0.6);
  c += label(40, 22, 'WANTED', 15, ink, { ls: 0.5 });
  c += RO(20, 28, 40, 40, '#d8c08c', 1, 2) + PO('M24,66 Q24,46 32,38 Q40,30 50,36 Q58,46 56,66Z', ink, 0) + F('M32,52 Q40,44 50,50 Q50,60 40,62 Q32,60 32,52Z', '#d8c08c') + FC(37, 54, 2, ink) + FC(46, 54, 2, ink) + D('M34,50 L40,51 M43,51 L49,50', ink, 1.6);
  c += label(40, 82, 'REWARD', 10, ink, { ls: 0.5 }) + label(40, 98, '$500', 14, '#8a2a1e');
  s += clipped(d, c) + PO(d, 'none', 2.5) + CO(40, 9, 2.6, '#8a8a90', 1.5);
  return s;
}
function hitching_post(W, H, r) {
  const B = H - 3, wd = BLEACH;
  let s = BARS([[`M28,28 L28,${B}`, 15], [`M212,28 L212,${B}`, 15]], wd, 3, 'butt');
  s += BAR('M10,38 L230,38', 11, shade(wd, 0.08), 3, 'butt') + D('M14,36 L226,36', '#fff', 2.5, 0.3) + D('M70,40 L110,40 M150,38 L190,40', shade(wd, -0.3), 2);
  s += D('M24,50 L24,100 M210,60 L210,110', shade(wd, -0.3), 2);
  s += BAR('M100,38 Q96,52 104,56 Q112,52 108,38', 4, PAL.rope, 2.5) + BAR('M104,56 Q110,80 98,96', 4, PAL.rope, 2.5);
  s += PO(`M160,${B} L156,${B - 34} L192,${B - 34} L188,${B}Z`, '#8a96a4', 2.5) + D(`M157,${B - 24} L191,${B - 24} M158,${B - 10} L190,${B - 10}`, '#5a6270', 2) + EO(174, B - 34, 18, 4, '#5a6270', 2) + BAR(`M158,${B - 32} Q174,${B - 56} 190,${B - 32}`, 2, '#5a6270', 1.5);
  s += PO('M204,54 Q212,44 220,54 L218,70 L214,70 L214,58 Q212,54 210,58 L210,70 L206,70Z', '#6a6f78', 2);
  return s;
}
function windmill(W, H, r) {
  const sw = 4, B = H - 3, wd = BLEACH, mt = '#a8b0b8';
  let s = BARS([[`M34,${B} L108,180`, 10], [`M226,${B} L152,180`, 10]], wd, 3, 'butt');
  let br = []; const lv = [180, 280, 380, 480, B];
  const xl = y => 34 + (108 - 34) * (B - y) / (B - 180), xr = y => 226 - (226 - 152) * (B - y) / (B - 180);
  for (let i = 0; i < lv.length - 1; i++) { const a = lv[i], b = lv[i + 1]; br.push([`M${n(xl(a))},${a} L${n(xr(b))},${b}`, 4], [`M${n(xr(a))},${a} L${n(xl(b))},${b}`, 4], [`M${n(xl(b))},${b} L${n(xr(b))},${b}`, 5]); }
  s += BARS(br, shade(wd, -0.1), 2.5, 'butt');
  s += BAR(`M130,200 L130,${B - 8}`, 4, '#6a6f78', 2.5);
  s += RO(98, 172, 64, 12, wd, 2, 3);
  s += BAR('M130,120 L238,130', 6, '#6a6f78', 3) + PO('M206,104 L254,96 L254,160 L206,152Z', mt, 3) + D('M214,112 L246,108 M214,144 L246,148', shade(mt, -0.3), 2);
  let bl = '';
  const N = 18, R0 = 26, R1 = 96;
  for (let i = 0; i < N; i++) { const a = i / N * Math.PI * 2, b = a + 0.22; bl += PO(`M${n(130 + Math.cos(a) * R0)},${n(120 + Math.sin(a) * R0)} L${n(130 + Math.cos(a) * R1)},${n(120 + Math.sin(a) * R1)} L${n(130 + Math.cos(b) * R1)},${n(120 + Math.sin(b) * R1)} L${n(130 + Math.cos(b - 0.06) * R0)},${n(120 + Math.sin(b - 0.06) * R0)}Z`, i % 2 ? mt : shade(mt, 0.15), 2.5); }
  s += bl;
  s += circle(130, 120, 90, { fill: 'none', stroke: OUTLINE, strokeWidth: 9 }) + circle(130, 120, 90, { fill: 'none', stroke: RUST, strokeWidth: 4 });
  s += circle(130, 120, 50, { fill: 'none', stroke: OUTLINE, strokeWidth: 8 }) + circle(130, 120, 50, { fill: 'none', stroke: RUST, strokeWidth: 3.5 });
  s += CO(130, 120, 14, '#6a6f78', 3) + FC(126, 116, 3, '#fff', 0.6);
  s += pathD('M70,60 A84,84 0 0 1 120,34', { fill: 'none', stroke: '#fff', strokeWidth: 3, opacity: 0.4, strokeLinecap: 'round' });
  return s;
}
function saloon_doors(W, H, r) {
  const B = H - 3, wd = '#8a4e2c', lt = BLEACH;
  let s = BARS([[`M12,4 L12,${B}`, 14], [`M168,4 L168,${B}`, 14]], lt, 3, 'butt');
  const door = (x0, x1, flip) => {
    const top = flip ? `M${x0},40 Q${(x0 + x1) / 2},20 ${x1},28` : `M${x0},28 Q${(x0 + x1) / 2},20 ${x1},40`;
    const d = `${top} L${x1},122 L${x0},122Z`;
    let p = PO(d, wd);
    let c = ''; for (let y = 52; y < 112; y += 10) c += FR(x0 + 8, y, x1 - x0 - 16, 5, shade(wd, 0.25)) + FR(x0 + 8, y + 5, x1 - x0 - 16, 2, '#2a1b12', 0.4);
    c += FR(flip ? x0 : x1 - 18, 20, 18, 110, '#000', 0.2);
    p += clipped(d, c) + PO(d, 'none') + PO(`M${x0 + 6},${flip ? 44 : 34} Q${(x0 + x1) / 2},28 ${x1 - 6},${flip ? 34 : 44}`, 'none', 2, { stroke: shade(wd, -0.35) });
    return p;
  };
  s += door(22, 88, false) + door(92, 158, true);
  for (const [x, y] of [[20, 48], [20, 106], [160, 48], [160, 106]]) s += RO(x - 5, y - 4, 10, 8, '#4b4f57', 1, 2);
  s += HI('M8,10 L8,140', 2.5, 0.35);
  return s;
}
function cow_skull(W, H, r) {
  const B = H - 3, bn = '#ece2c6';
  let s = BARS([['M38,24 Q20,24 10,14 Q4,8 6,2', 9], ['M62,24 Q80,24 90,14 Q96,8 94,2', 9]], shade(bn, -0.05), 2.5);
  s += D('M30,22 L24,20 M70,22 L76,20', shade(bn, -0.35), 2);
  const sk = `M30,22 Q50,12 70,22 Q72,40 62,52 Q60,66 56,${B} L44,${B} Q40,66 38,52 Q28,40 30,22Z`;
  s += PO(sk, bn) + clipped(sk, F('M52,16 L72,22 Q72,40 62,52 L56,80 L52,80Z', shade(bn, -0.25), 0.55));
  s += PO('M34,32 Q42,30 44,40 Q38,44 34,38Z', '#3a2a22', 2) + PO('M66,32 Q58,30 56,40 Q62,44 66,38Z', '#3a2a22', 2);
  s += EO(46, B - 8, 2.2, 3.5, '#3a2a22', 1.5) + EO(54, B - 8, 2.2, 3.5, '#3a2a22', 1.5) + D('M50,24 L48,32 L52,38', shade(bn, -0.35), 1.8) + HI('M36,24 Q44,18 52,18', 2.5, 0.6);
  return s;
}
function rail_signal(W, H, r) {
  const B = H - 3, pt = '#4b4f57';
  let s = RO(22, B - 22, 36, 22, '#a8a59c', 2, 3) + BAR(`M40,24 L40,${B - 20}`, 10, '#e8e0d0', 3, 'butt') + FR(43, 30, 4, B - 54, '#9a958a', 0.8);
  s += BARS([[`M22,60 L22,${B - 22}`, 3], [`M32,60 L32,${B - 22}`, 3]], pt, 1.5);
  for (let y = 70; y < B - 24; y += 16) s += BAR(`M22,${y} L32,${y}`, 2.5, pt, 1.5);
  s += RO(32, 60, 20, 10, pt, 1, 2.5);
  s += G(PO('M0,-8 L38,-8 L38,8 L0,8Z', IMP, 3) + FR(24, -8, 6, 16, '#f4efe4') + PO('M-14,-10 L0,-10 L0,10 L-14,10Z', pt, 2.5) + CO(-7, -4, 4, '#e84030', 2) + CO(-7, 5, 3.5, '#40b070', 2), 'translate(44,46) rotate(-35)');
  s += RO(26, 34, 14, 18, '#2a2a30', 2, 2.5) + FC(33, 43, 5, '#ffe070') + glow(33, 43, 12, '#ffd060', 0.6);
  s += PO('M34,14 L46,14 L44,26 L36,26Z', pt, 2.5) + CO(40, 10, 5, pt, 2.5);
  return s;
}
function barrel_cactus(W, H, r) {
  const B = H - 3, gc = '#6a9a52';
  const d = `M12,${B} Q4,50 20,28 Q34,14 45,14 Q56,14 70,28 Q86,50 78,${B}Z`;
  let s = PO(d, gc) + clipped(d, F(`M54,12 Q86,40 80,${B} L58,${B} Q64,50 54,12Z`, shade(gc, -0.3), 0.5) + D(`M30,22 Q20,50 26,${B} M45,16 L45,${B} M60,22 Q70,50 64,${B}`, shade(gc, -0.3), 2.5));
  for (const [x, y] of [[22, 40], [20, 64], [34, 30], [34, 54], [34, 76], [56, 30], [56, 54], [56, 76], [68, 42], [70, 66], [45, 40], [45, 64]]) s += D(`M${x - 4},${y - 3} L${x},${y} L${x + 4},${y - 3} M${x},${y} L${x},${y - 5}`, '#f4efe4', 1.4);
  s += HI('M20,40 Q24,28 34,22', 3, 0.35);
  for (const a of [-50, -20, 10, 40]) s += G(EO(0, -7, 4, 8, '#f06a9a', 2), `translate(45,16) rotate(${a})`);
  s += CO(45, 14, 4, '#f0d040', 2);
  return s;
}
function trough(W, H, r) {
  const B = H - 3, wd = BLEACH;
  let s = BARS([[`M34,50 L20,${B}`, 9], [`M34,50 L48,${B}`, 9], [`M186,50 L172,${B}`, 9], [`M186,50 L200,${B}`, 9]], shade(wd, -0.12), 3, 'butt');
  const box = 'M6,16 L214,16 L204,62 L16,62Z';
  s += PO(box, wd) + clipped(box, FR(150, 16, 70, 50, '#000', 0.2) + D('M10,32 L210,32 M14,47 L206,47', shade(wd, -0.3), 2) + FR(60, 14, 10, 50, '#6a6f78') + FR(150, 14, 10, 50, '#6a6f78') + D('M60,16 L60,62 M70,16 L70,62 M150,16 L150,62 M160,16 L160,62', OUTLINE, 1.5, 0.6));
  s += PO(box, 'none') + RO(3, 12, 214, 9, shade(wd, 0.1), 2, 3) + FR(8, 14, 204, 5, '#5a9ac8') + D('M30,16 L60,16 M120,16 L140,16', '#d8f0fa', 2);
  s += HI('M12,26 L18,56', 2.5, 0.35);
  return s;
}

module.exports = [
  { skin: 'cypress', era: 'roman', w: 1.8, h: 6.0, draw: cypress },
  { skin: 'laurel_banner', era: 'roman', w: 1.0, h: 3.0, draw: laurel_banner },
  { skin: 'fountain', era: 'roman', w: 3.0, h: 2.4, draw: fountain },
  { skin: 'arch', era: 'roman', w: 5.0, h: 5.5, draw: arch },
  { skin: 'bust', era: 'roman', w: 0.9, h: 1.4, draw: bust },
  { skin: 'market_cart', era: 'roman', w: 3.0, h: 1.8, draw: market_cart },
  { skin: 'eagle_standard', era: 'roman', w: 0.9, h: 3.6, draw: eagle_standard },
  { skin: 'vine_trellis', era: 'roman', w: 3.0, h: 2.6, draw: vine_trellis },
  { skin: 'mosaic', era: 'roman', w: 2.4, h: 1.8, draw: mosaic },
  { skin: 'torch_stand', era: 'roman', w: 0.6, h: 2.2, draw: torch_stand },
  { skin: 'tumbleweed', era: 'west', w: 1.2, h: 1.2, draw: tumbleweed },
  { skin: 'wanted_poster', era: 'west', w: 0.8, h: 1.1, draw: wanted_poster },
  { skin: 'hitching_post', era: 'west', w: 2.4, h: 1.2, draw: hitching_post },
  { skin: 'windmill', era: 'west', w: 2.6, h: 6.0, draw: windmill },
  { skin: 'saloon_doors', era: 'west', w: 1.8, h: 1.6, draw: saloon_doors },
  { skin: 'cow_skull', era: 'west', w: 1.0, h: 0.8, draw: cow_skull },
  { skin: 'rail_signal', era: 'west', w: 0.8, h: 3.4, draw: rail_signal },
  { skin: 'barrel_cactus', era: 'west', w: 0.9, h: 0.9, draw: barrel_cactus },
  { skin: 'trough', era: 'west', w: 2.2, h: 0.9, draw: trough },
];
Object.assign(module.exports, { flame, laurel, amphora });
