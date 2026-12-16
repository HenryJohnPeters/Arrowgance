// Decor drawings, part A: shared, medieval and prehistoric scenery. Each entry draws into a
// w x h canvas (px) whose bottom edge is the ground; see gen_decor.cjs.
const K = require('./env_decor_kit.cjs');
const { L, PAL, ERA, OUTLINE, shade, mix, n, O, PO, RO, CO, EO, F, FR, FC, FE, D, HI, BAR, BARS, G, glow, glowE, grad, clipped, wheel, leaf, frondO, pts2d, clump, slab, label, bloom, MD } = K;
const { rect, circle, ellipse, pathD, wobble, blob } = L;

const BARK = '#7a5434', OAK = '#a8733c', LEAF = '#5f8f3c', BONE = PAL.bone;

/** Clips markup to y <= B and closes it with a flat outlined base from x0 to x1. */
function flatBase(inner, W, B, x0, x1, sw = 3, fill = null) {
  const id = 'fb' + Math.round(B) + '_' + Math.round(x0);
  return `<defs><clipPath id="${id}"><rect x="-10" y="-10" width="${W + 20}" height="${B + 10}"/></clipPath></defs><g clip-path="url(#${id})">${inner}</g>` +
    pathD(`M${n(x0)},${n(B)} L${n(x1)},${n(B)}`, { stroke: OUTLINE, strokeWidth: sw, strokeLinecap: 'round' });
}
/** A bone: shaft plus a double knob at each end. */
function bone(x1, y1, x2, y2, t, fill = BONE, sw = 2.5) {
  const a = Math.atan2(y2 - y1, x2 - x1), px = -Math.sin(a) * t * 0.55, py = Math.cos(a) * t * 0.55;
  const knobs = [[x1 + px, y1 + py], [x1 - px, y1 - py], [x2 + px, y2 + py], [x2 - px, y2 - py]];
  let s = knobs.map(([x, y]) => circle(x, y, t * 0.62 + sw / 2, { fill: OUTLINE })).join('');
  s += pathD(`M${n(x1)},${n(y1)} L${n(x2)},${n(y2)}`, { stroke: OUTLINE, strokeWidth: t + sw * 2, strokeLinecap: 'butt' });
  s += knobs.map(([x, y]) => circle(x, y, t * 0.62 - sw / 2, { fill })).join('');
  s += pathD(`M${n(x1)},${n(y1)} L${n(x2)},${n(y2)}`, { stroke: fill, strokeWidth: t, strokeLinecap: 'butt' });
  s += pathD(`M${n(x1 + (x2 - x1) * 0.2 - px * 0.5)},${n(y1 + (y2 - y1) * 0.2 - py * 0.5)} L${n(x1 + (x2 - x1) * 0.8 - px * 0.5)},${n(y1 + (y2 - y1) * 0.8 - py * 0.5)}`, { stroke: '#fff', strokeWidth: 2, opacity: 0.45, strokeLinecap: 'round' });
  s += pathD(`M${n(x1 + (x2 - x1) * 0.25 + px * 0.55)},${n(y1 + (y2 - y1) * 0.25 + py * 0.55)} L${n(x1 + (x2 - x1) * 0.75 + px * 0.55)},${n(y1 + (y2 - y1) * 0.75 + py * 0.55)}`, { stroke: shade(fill, -0.3), strokeWidth: 2, opacity: 0.7, strokeLinecap: 'round' });
  return s;
}
/** Curved grass/leaf blade from base (bx,by) to tip (tx,ty), width w, bent sideways by `bend`. */
function blade(bx, by, tx, ty, w, bend, fill, sw = 2.5) {
  const mx = (bx + tx) / 2 + bend, my = (by + ty) / 2;
  return PO(`M${n(bx - w / 2)},${n(by)} Q${n(mx - w * 0.3)},${n(my)} ${n(tx)},${n(ty)} Q${n(mx + w * 0.3)},${n(my)} ${n(bx + w / 2)},${n(by)} Z`, fill, sw) +
    D(`M${n(bx + w * 0.1)},${n(by - 3)} Q${n(mx + w * 0.05)},${n(my)} ${n(tx + (bx - tx) * 0.15)},${n(ty + (by - ty) * 0.15)}`, shade(fill, -0.28), 1.5, 0.7);
}
/** Animal skull (cartoon): cranium + snout, sockets, optional horns. Faces left when flip. */
function beastSkull(cx, cy, s, horns = true, flip = false, fill = BONE) {
  let h = '';
  if (horns) h += BARS([[`M${-14},${-10} Q${-34},${-20} ${-30},${-40}`, 7 ], [`M${12},${-12} Q${30},${-26} ${22},${-44}`, 7]], shade(fill, -0.08), 2.5);
  h += PO(`M-22,-6 Q-24,-22 -4,-24 Q18,-24 22,-8 L34,2 Q38,12 28,16 L8,16 Q0,24 -10,18 Q-24,12 -22,-6Z`, fill, 2.5);
  h += F(`M6,8 L28,10 Q34,13 28,15 L8,15 Q2,20 -8,17 Q-2,14 6,8Z`, shade(fill, -0.25), 0.5);
  h += EO(-6, -8, 6, 5.5, '#3a2a22', 2) + FE(0, -4, 2, 2, '#3a2a22') + EO(25, 6, 2.2, 1.8, '#3a2a22', 1.5);
  h += D('M-16,-18 Q-6,-22 6,-20', '#fff', 2, 0.5) + D('M10,12 L10,16 M16,12 L16,16 M22,12 L22,15', shade(fill, -0.35), 1.5, 0.9);
  return G(h, `translate(${n(cx)},${n(cy)}) scale(${flip ? -s : s},${s})`);
}

// ================================================================== shared
function bush(W, H, r) {
  const B = H - 3, cs = [[32, 100, 27], [64, 72, 38], [104, 58, 44], [146, 70, 38], [170, 98, 24], [64, 108, 26], [104, 106, 28], [140, 106, 26]];
  let ticks = '';
  for (let i = 0; i < 14; i++) { const x = r.range(28, 168), y = r.range(36, 100); ticks += D(`M${n(x - 5)},${n(y - 4)} L${n(x)},${n(y)} L${n(x + 5)},${n(y - 4)}`, shade(LEAF, -0.3), 2, 0.7); }
  for (const [x, y] of [[70, 52], [118, 40], [150, 66], [44, 86]]) ticks += FC(x, y, 3.2, '#b23a30') + FC(x - 1, y - 1, 1, '#fff');
  return flatBase(clump(cs, LEAF, 3, { extra: ticks }), W, B, 8, 192);
}
function rock_small(W, H, r) {
  const B = H - 3, st = PAL.stone, pts = wobble([[6, B], [10, 56], [28, 28], [56, 12], [84, 18], [104, 40], [112, B]], r, 1.5);
  let s = PO(pts2d(pts), st);
  s += F(pts2d([[62, 16], [84, 20], [102, 42], [108, B - 2], [58, B - 2], [70, 50]]), shade(st, -0.25), 0.45);
  s += D('M22,40 Q32,24 54,17', '#fff', 3, 0.35) + D('M70,50 L62,16 M70,50 L58,74', shade(st, -0.3), 2) + D('M30,58 L40,66 L38,74', shade(st, -0.3), 2, 0.8);
  s += FE(40, 34, 8, 4, '#7a9a4a', 0.7) + FE(46, 31, 4, 2.5, '#9aba5a', 0.7);
  s += PO(`M100,${B} Q100,${B - 14} 110,${B - 15} Q118,${B - 13} 117,${B}Z`, shade(st, 0.08), 2.5);
  return s;
}
function grass_tuft(W, H, r) {
  const B = H - 2, g1 = '#7aa046', g2 = '#5f8f3c', g3 = '#8ab452';
  let s = '';
  const blades = [[40, 10, 6, -8, g2], [60, 92, 6, 6, g2], [46, 26, 3, -6, g1], [56, 74, 2, 4, g1], [50, 50, 3, 0, g3], [42, 40, 14, -4, g3], [58, 62, 12, 4, g1], [34, 18, 26, -2, g2], [66, 84, 22, 2, g3]];
  for (const [bx, tx, ty, bend, col] of blades) s += blade(bx, B, tx, ty, 11, bend, col);
  s += circle(28, 30, 4.5, O('#f0e070', 2)) + circle(78, 22, 4, O('#f4efe4', 2)) + FC(78, 22, 1.5, '#e8c040');
  return s;
}
function rope_coil(W, H, r) {
  const rope = PAL.rope, dk = shade(rope, -0.3);
  const coil = (cy, rx, ry) => {
    const d = `M${n(40 - rx)},${n(cy)} A${rx},${ry} 0 1 0 ${n(40 + rx)},${n(cy)} A${rx},${ry} 0 1 0 ${n(40 - rx)},${n(cy)}`;
    return pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: 13 }) + pathD(d, { fill: 'none', stroke: rope, strokeWidth: 7 }) +
      pathD(d, { fill: 'none', stroke: dk, strokeWidth: 6, strokeDasharray: '2.2 4.5', opacity: 0.6 });
  };
  let s = BAR('M58,40 Q66,46 72,44', 6, rope, 3);
  s += coil(36, 30, 9) + coil(29, 27, 8) + coil(22, 24, 7.5);
  s += FE(40, 22, 14, 3.2, '#3a2a1a', 0.85);
  s += D('M18,33 Q24,38 34,40', '#fff', 2, 0.4);
  return s;
}
function bones(W, H, r) {
  return bone(12, 36, 80, 38, 8) + bone(92, 38, 112, 34, 5) + bone(40, 38, 100, 16, 7);
}

// ================================================================== medieval
function banner(W, H, r) {
  const blue = ERA.medieval.a, red = ERA.medieval.b, gold = ERA.medieval.accent;
  const cloth = 'M14,20 L86,20 L86,292 Q78,286 70,276 L50,252 L30,276 Q22,286 14,292Z';
  let s = BAR('M50,4 L22,16 M50,4 L78,16', 2, '#5a3a22', 1.5);
  s += PO(cloth, blue);
  s += clipped(cloth, FR(62, 20, 30, 280, shade(blue, -0.3), 0.5) + D('M34,30 Q31,150 36,262 M66,30 Q70,150 64,250', shade(blue, -0.35), 2, 0.7) +
    PO('M14,20 L86,20 L86,34 L14,34Z', gold, 2.5) + FR(14, 268, 72, 4, gold, 0.9));
  s += PO('M22,40 L78,40 L78,250 L50,222 L22,250Z', 'none', 2.5, { stroke: gold, strokeWidth: 3 });
  s += PO('M24,150 L50,108 L76,150 L76,166 L50,126 L24,166Z', gold, 2.5);
  for (const [x, y] of [[36, 82], [64, 82], [50, 196]]) s += CO(x, y, 9, red, 2.5) + FC(x - 3, y - 3, 2.5, '#fff');
  s += HI('M20,44 L20,200', 3, 0.25);
  s += RO(3, 11, 94, 10, OAK, 4, 2.5) + CO(6, 16, 5.5, gold, 2.5) + CO(94, 16, 5.5, gold, 2.5) + CO(50, 5, 3.5, '#5a5a62', 2);
  return s;
}
function oak_tree(W, H, r) {
  const sw = 4, B = H - 3, dk = shade(LEAF, -0.3);
  let s = clump([[96, 360, 62], [404, 356, 64], [250, 410, 70], [170, 400, 50], [330, 398, 50]], shade(LEAF, -0.22), sw);
  const trunk = `M168,${B} Q200,${B - 20} 208,${B - 70} Q214,560 214,470 Q200,430 150,392 L170,380 Q214,410 232,420 L240,360 L262,360 L268,420 Q300,400 340,376 L356,392 Q300,430 286,470 Q286,560 292,${B - 70} Q300,${B - 20} 334,${B}Z`;
  s += PO(trunk, BARK, sw);
  s += clipped(trunk, F(`M262,330 L300,330 L310,${B} L262,${B}Z`, shade(BARK, -0.3), 0.45));
  s += D('M228,640 Q224,580 230,520 M252,670 Q248,600 254,540 M270,620 Q276,560 270,500 M238,480 Q242,450 236,430', shade(BARK, -0.35), 2.5);
  s += EO(262, 560, 9, 13, '#3a2616', 2.5) + D('M216,520 Q214,470 222,440', '#fff', 3, 0.25);
  const cs = [[250, 150, 118], [142, 196, 98], [360, 190, 104], [82, 296, 74], [420, 296, 72], [178, 312, 92], [322, 312, 92], [250, 262, 100], [128, 382, 52], [372, 380, 56], [200, 88, 78], [306, 84, 78]];
  let ticks = '';
  for (let i = 0; i < 40; i++) { const x = r.range(40, 460), y = r.range(40, 400), k = r.range(6, 9); ticks += D(`M${n(x - k)},${n(y - k * 0.7)} Q${n(x)},${n(y + 2)} ${n(x + k)},${n(y - k * 0.7)}`, dk, 2.5, 0.6); }
  for (let i = 0; i < 6; i++) { const x = r.range(90, 410), y = r.range(130, 380); ticks += EO(x, y, 5, 6.5, '#b8843a', 2) + FR(x - 5.5, y - 8, 11, 4, '#6a4a2a', 1, 2); }
  s += clump(cs, LEAF, sw, { extra: ticks });
  return s;
}
function tent(W, H, r) {
  const B = H - 3, red = ERA.medieval.b, wht = '#efe6d2', gold = ERA.medieval.accent;
  let s = BAR('M180,44 L180,12', 5, '#6a4a2a', 2.5) + PO('M182,10 L222,18 L210,24 L222,30 L182,34Z', ERA.medieval.a, 2.5) + CO(180, 9, 4, gold, 2);
  s += D(`M32,150 L6,${B} M328,150 L354,${B}`, '#6a5a42', 2.5) + RO(3, B - 10, 7, 10, '#6a4a2a', 1, 2) + RO(350, B - 10, 7, 10, '#6a4a2a', 1, 2);
  const wall = `M34,124 L326,124 L338,${B} L22,${B}Z`;
  s += PO(wall, wht);
  let st = ''; for (let i = 0; i < 9; i++) if (i % 2) st += F(`M${n(34 + i * 32.4)},124 L${n(34 + (i + 1) * 32.4)},124 L${n(22 + (i + 1) * 35.1)},${B} L${n(22 + i * 35.1)},${B}Z`, red);
  s += clipped(wall, st + FR(230, 124, 120, 180, '#3a1a12', 0.22));
  s += PO(`M180,150 L150,${B} L210,${B}Z`, '#2e1e18', 3) + PO(`M180,150 Q160,210 150,${B} L132,${B} Q150,220 180,150Z`, shade(wht, -0.08), 2.5) + PO(`M180,150 Q200,210 210,${B} L228,${B} Q210,220 180,150Z`, red, 2.5);
  s += PO(wall, 'none');
  const roof = 'M180,40 Q120,80 18,122 L342,122 Q240,80 180,40Z';
  s += PO(roof, wht);
  let rs = ''; for (let i = 0; i < 10; i++) if (i % 2 === 0) rs += F(`M180,40 L${n(18 + i * 32.4)},126 L${n(18 + (i + 1) * 32.4)},126Z`, red);
  s += clipped(roof, rs + F('M180,40 L342,122 L240,122Z', '#3a1a12', 0.2)) + PO(roof, 'none') + HI('M160,58 Q110,90 50,112', 3, 0.35);
  let sc = ''; for (let i = 0; i < 10; i++) { const x = 18 + i * 32.4; sc += `Q${n(x + 16.2)},150 ${n(x + 32.4)},122 `; }
  s += PO(`M18,122 ${sc}Z`, gold, 2.5) + D('M22,128 L338,128', shade(gold, -0.25), 2, 0.6);
  return s;
}
function well(W, H, r) {
  const B = H - 3, st = '#9a958a', wd = '#8a6038';
  let s = BARS([['M34,160 L34,58', 12], ['M166,160 L166,58', 12]], wd);
  s += BAR('M30,92 L178,92', 10, shade(wd, 0.1)) + BAR('M180,92 L192,92 L192,108', 4, '#5a5a62', 2.5);
  s += D('M100,96 L100,124', '#c8a868', 2.5) + D('M100,96 L100,124', OUTLINE, 1, 0.5);
  s += PO('M86,122 L114,122 L111,144 L89,144Z', OAK, 2.5) + D('M86,128 L114,128 M88,138 L112,138', '#5a5a62', 2.5);
  const body = `M16,150 L184,150 L180,${B} L20,${B}Z`;
  s += PO(body, st);
  let bk = ''; const rr = L.rng('wellbricks');
  for (let row = 0; row < 4; row++) { const y = 150 + 10 + row * 21; bk += D(`M18,${y + 11} L182,${y + 11}`, shade(st, -0.3), 2, 0.8); for (let x = 16 + (row % 2) * 20 + 10; x < 180; x += 40) bk += D(`M${n(x + rr.range(-3, 3))},${y - 10} L${n(x + rr.range(-3, 3))},${y + 11}`, shade(st, -0.3), 2, 0.8); }
  s += clipped(body, bk + FR(122, 150, 70, 100, shade(st, -0.35), 0.45));
  s += EO(100, 150, 88, 12, shade(st, 0.1)) + FE(100, 151, 74, 6, '#1e1a1a');
  s += PO('M100,8 L4,70 L22,76 L100,26 L178,76 L196,70Z', '#9a4a32', 3);
  s += PO('M100,26 L22,76 L178,76Z', shade('#9a4a32', -0.3), 3) + D('M100,30 L40,72 M100,30 L70,74 M100,30 L130,74 M100,30 L160,72', shade('#9a4a32', -0.5), 2, 0.7);
  s += HI('M90,18 L20,64', 3, 0.35);
  return s;
}
function cart(W, H, r) {
  const B = H - 3, wd = OAK;
  let s = BAR(`M60,98 L8,${B - 4}`, 9, shade(wd, -0.1)) + BAR(`M70,104 L22,${B - 2}`, 9, wd);
  s += clump([[110, 62, 26], [150, 50, 32], [196, 56, 30], [232, 66, 20]], '#dcb64c', 3, { extra: D('M120,50 L134,40 M160,34 L172,44 M196,38 L206,48 M140,62 L150,56', '#a88a2c', 2) });
  s += PO('M222,60 Q218,36 236,30 Q256,34 258,60Z', '#c9b78a', 2.5) + D('M232,34 L240,40', '#8a7a5a', 2);
  s += slab(40, 66, 236, 44, wd, 3, 3) + D('M44,80 L272,80 M44,94 L272,94', shade(wd, -0.3), 2) + D('M100,68 L100,108 M210,68 L210,108', shade(wd, -0.3), 2.5);
  for (const x of [52, 150, 262]) s += FC(x, 74, 2.2, OUTLINE) + FC(x, 102, 2.2, OUTLINE);
  s += wheel(160, 126, 50, 9, '#8a6038', 10);
  return s;
}
function gallows(W, H, r) {
  const sw = 4, B = H - 3, wd = '#9a7448', dk = shade(wd, -0.3);
  let s = BARS([[`M40,280 L40,${B}`, 16], [`M260,280 L260,${B}`, 16], [`M150,280 L150,${B}`, 14]], shade(wd, -0.12), sw, 'butt');
  s += BAR(`M44,290 L146,${B - 30} M256,290 L154,${B - 30}`, 8, shade(wd, -0.2), 3);
  for (let i = 0; i < 6; i++) { const x = 8 + i * 6, y = B - 12 - i * 28; s += RO(x - 4, y - 4, 34, 10, wd, 2, 3); }
  s += BAR('M24,262 L8,438', 7, shade(wd, -0.05), 3);
  s += BARS([['M200,268 L200,30', 22], ['M58,34 L236,34', 20], ['M200,100 L148,40', 10]], wd, sw, 'butt');
  s += D('M206,262 L206,44 M70,38 L230,38', '#fff', 3, 0.25) + D('M196,120 L196,180 M204,200 L203,250', dk, 2.5);
  s += slab(14, 258, 272, 24, wd, sw, 2) + D('M100,262 L100,278 M200,262 L200,278', dk, 2.5) + D('M120,270 L180,270', dk, 2, 0.6);
  s += FC(110, 270, 2.5, OUTLINE) + FC(190, 270, 2.5, OUTLINE);
  s += BAR('M96,44 L96,150', 4, PAL.rope, 2.5) + BAR('M96,150 Q78,172 96,190 Q114,172 96,150', 4, PAL.rope, 2.5) + RO(90, 140, 12, 14, PAL.rope, 3, 2.5) + D('M91,145 L101,145 M91,149 L101,149', shade(PAL.rope, -0.3), 1.5);
  s += RO(214, 160, 56, 34, '#e8dcc0', 2, 2.5) + D('M222,172 L262,172 M222,182 L252,182', '#6a5a42', 2.5);
  return s;
}
function castle_window(W, H, r) {
  const st = '#9a958a', dk = shade(st, -0.3);
  const outer = 'M3,197 L3,62 Q3,4 60,4 Q117,4 117,62 L117,197Z', inner = 'M30,168 L30,70 Q30,34 60,34 Q90,34 90,70 L90,168Z';
  let s = PO(outer, st);
  let bk = D('M3,104 L30,104 M3,140 L30,140 M90,104 L117,104 M90,140 L117,140 M12,46 L34,56 M108,46 L86,56 M42,8 L48,36 M78,8 L72,36 M3,174 L30,174 M90,174 L117,174', dk, 2, 0.8);
  s += clipped(outer, bk + F('M84,8 Q117,10 117,62 L117,197 L96,197 L96,60 Q96,30 70,26Z', dk, 0.4));
  s += PO(inner, '#1a1626') + clipped(inner, FR(30, 34, 60, 70, '#3a3a5a', 0.6) + FC(48, 62, 7, '#d8d8b0', 0.7));
  s += BARS([['M60,36 L60,168', 4], ['M30,100 L90,100', 4]], '#4b4f57', 2.5);
  s += RO(18, 166, 84, 14, shade(st, 0.08), 2, 3) + HI('M10,60 Q12,16 52,10', 3, 0.35);
  return s;
}
function shield_wall(W, H, r) {
  const blue = ERA.medieval.a, red = ERA.medieval.b, gold = ERA.medieval.accent;
  let s = BARS([['M10,10 L90,110', 5], ['M90,10 L10,110', 5]], '#8a6038', 2.5);
  s += PO('M4,4 L16,8 L12,18Z', PAL.metalLight, 2.5) + PO('M96,4 L84,8 L88,18Z', PAL.metalLight, 2.5);
  const sh = 'M16,16 L84,16 L84,56 Q84,94 50,116 Q16,94 16,56Z';
  s += PO(sh, blue, 3);
  s += clipped(sh, FR(50, 10, 40, 110, red) + FR(10, 52, 80, 14, gold) + F('M62,16 L84,16 L84,56 Q84,94 50,116 L50,100 Q72,88 72,56Z', '#000', 0.2));
  s += PO(sh, 'none', 5, { stroke: '#5a5a62' }) + PO(sh, 'none', 2, { stroke: '#9aa0aa' });
  s += CO(50, 59, 7, gold, 2.5) + FC(48, 57, 2, '#fff') + HI('M22,24 L22,60', 3, 0.4);
  for (const [x, y] of [[22, 22], [78, 22], [22, 80], [78, 80]]) s += FC(x, y, 1.8, '#d8dde6');
  return s;
}
function throne(W, H, r) {
  const B = H - 3, gold = ERA.medieval.accent, wal = '#6a3e24', red = ERA.medieval.b;
  let s = BARS([[`M30,40 L30,${B}`, 16], [`M130,40 L130,${B}`, 16]], wal, 3, 'butt');
  for (const x of [30, 130]) s += CO(x, 30, 9, gold, 3) + PO(`M${x - 4},22 L${x},6 L${x + 4},22Z`, gold, 2.5);
  const back = 'M40,170 L40,60 Q60,40 80,16 Q100,40 120,60 L120,170Z';
  s += PO(back, red) + clipped(back, FR(90, 10, 40, 170, '#000', 0.22) + D('M56,70 L56,160 M80,50 L80,160 M104,70 L104,160', shade(red, -0.35), 2, 0.6));
  s += PO(back, 'none', 5, { stroke: gold }) + PO(back, 'none', 2, { stroke: OUTLINE, strokeWidth: 1.5 });
  s += PO('M64,96 L64,80 L72,88 L80,74 L88,88 L96,80 L96,96Z', gold, 2.5) + FC(80, 74, 2.5, '#e8e0f0');
  s += BAR('M18,138 L54,138', 10, gold, 3) + BAR('M106,138 L142,138', 10, gold, 3);
  s += slab(14, 176, 132, 22, wal, 3, 3) + PO('M20,176 Q80,160 140,176 L140,182 L20,182Z', red, 3) + HI('M30,172 Q80,162 120,170', 2.5, 0.4);
  s += RO(24, 198, 112, 12, gold, 2, 3);
  return s;
}
function stained_glass(W, H, r) {
  const st = '#9a958a', outer = 'M4,357 L4,112 Q8,30 100,4 Q192,30 196,112 L196,357Z', inner = 'M22,336 L22,118 Q28,52 100,24 Q172,52 178,118 L178,336Z';
  let s = PO(outer, st) + clipped(outer, D('M4,170 L22,170 M4,240 L22,240 M4,300 L22,300 M178,170 L196,170 M178,240 L196,240 M178,300 L196,300 M30,52 L42,66 M170,52 L158,66 M100,4 L100,24', shade(st, -0.3), 2, 0.8) + F('M150,20 Q192,40 196,112 L196,357 L178,357 L178,112 Q170,60 140,36Z', shade(st, -0.3), 0.4));
  const cols = ['#2e5c9e', '#c8352c', '#d9a441', '#3a7a4a', '#4a7ac0', '#8a3a7a', '#e0c060'], rr = L.rng('glass');
  let gl = FR(0, 0, 200, 360, '#2e5c9e');
  for (let y = 0; y < 360; y += 30) for (let x = (y / 30 % 2) * 20 - 20; x < 200; x += 40) gl += F(`M${x + 20},${y - 15} L${x + 40},${y + 15} L${x + 20},${y + 45} L${x},${y + 15}Z`, rr.pick(cols), 0.95);
  gl += FC(100, 104, 44, '#d9a441') + FC(100, 104, 20, '#c8352c');
  for (let i = 0; i < 8; i++) { const a = i * Math.PI / 4; gl += F(`M${n(100 + Math.cos(a) * 22)},${n(104 + Math.sin(a) * 22)} L${n(100 + Math.cos(a + 0.3) * 42)},${n(104 + Math.sin(a + 0.3) * 42)} L${n(100 + Math.cos(a - 0.3) * 42)},${n(104 + Math.sin(a - 0.3) * 42)}Z`, i % 2 ? '#4a7ac0' : '#3a7a4a'); }
  gl += F('M100,170 L122,206 L108,206 L108,320 L92,320 L92,206 L78,206Z', '#f0e0a0') + F('M92,300 L80,320 L92,316 L100,330 L108,316 L120,320 L108,300Z', '#c8352c');
  let lead = '';
  for (let y = 0; y < 360; y += 30) for (let x = (y / 30 % 2) * 20 - 20; x < 200; x += 40) lead += `M${x + 20},${y - 15} L${x + 40},${y + 15} L${x + 20},${y + 45} L${x},${y + 15}Z `;
  gl += pathD(lead, { fill: 'none', stroke: '#2a2a30', strokeWidth: 2.5, opacity: 0.85 });
  gl += circle(100, 104, 44, { fill: 'none', stroke: '#2a2a30', strokeWidth: 4 }) + circle(100, 104, 20, { fill: 'none', stroke: '#2a2a30', strokeWidth: 3 });
  gl += pathD('M100,170 L122,206 L108,206 L108,300 L120,320 L108,316 L100,330 L92,316 L80,320 L92,300 L92,206 L78,206Z', { fill: 'none', stroke: '#2a2a30', strokeWidth: 3.5, strokeLinejoin: 'round' });
  gl += rect(0, 0, 200, 360, { fill: grad([[0, '#ffffff', 0.35], [0.5, '#ffffff', 0.05], [1, '#000000', 0.25]], 0, 0, 1, 1) });
  s += PO(inner, '#2e5c9e') + clipped(inner, gl) + PO(inner, 'none', 3.5);
  s += BAR('M22,226 L178,226', 4, '#4b4f57', 2) + RO(10, 336, 180, 18, shade(st, 0.08), 2, 3) + HI('M12,110 Q16,48 70,22', 3, 0.35);
  return s;
}

// ================================================================== prehistoric
const PLEAF = ERA.prehistoric.leaf, ROCK = '#8a7a70';
function fern(W, H, r) {
  const B = H - 3, c1 = '#7a8a34', c2 = '#5f7a2c', c3 = '#8f9e44';
  let s = '';
  const fr = [[110, 100, 14, 70, c2, 16], [110, 140, 180, 60, c2, 16], [110, 40, 60, 30, c1, 18], [110, 180, 70, 120, c1, 18], [110, 100, 10, 40, c3, 17], [110, 80, 210, 110, c3, 16], [110, 140, 120, 24, c1, 18], [110, 70, 150, 10, c3, 16]];
  for (const [ax, cx, bx, by, col, wd] of fr) s += frondO(ax, B, (ax + bx) / 2 + (cx - 110) * 0.3, Math.min(B, by) - 10, bx, by, wd + 6, col, shade(col, -0.35));
  s += BAR('M100,176 Q98,150 108,140 Q116,136 114,146 Q110,150 106,146', 4, c3, 2.5) + BAR('M124,176 Q128,154 120,146 Q114,142 116,150', 4, c1, 2.5);
  return s;
}
function giant_ribcage(W, H, r) {
  const sw = 4, B = H - 3, bn = BONE, far = shade(bn, -0.22);
  const sp = t => { const u = 1 - t; return [u * u * 70 + 2 * u * t * 250 + t * t * 470, u * u * 250 + 2 * u * t * 10 + t * t * 230]; };
  let s = '';
  const ribs = [0.18, 0.3, 0.42, 0.54, 0.66, 0.78];
  for (const t of ribs) { const [x, y] = sp(t); s += BAR(`M${n(x)},${n(y)} Q${n(x - 60)},${n(y + 60)} ${n(x - 40)},${B - 6}`, 12, far, 3); }
  s += BAR('M70,250 Q250,10 470,230', 20, bn, sw);
  for (let i = 1; i < 14; i++) { const [x, y] = sp(i / 14); s += CO(x, y - 4, 8, shade(bn, 0.05), 3); }
  for (const t of ribs) { const [x, y] = sp(t); s += BAR(`M${n(x)},${n(y)} Q${n(x + 70)},${n(y + 50)} ${n(x + 50)},${B - 4}`, 16, bn, sw); s += D(`M${n(x + 6)},${n(y + 10)} Q${n(x + 56)},${n(y + 50)} ${n(x + 40)},${B - 30}`, '#fff', 3, 0.35); }
  s += D('M110,190 Q250,50 420,180', shade(bn, -0.3), 2.5, 0.7);
  s += beastSkull(56, 262, 2.0, true, true);
  s += bone(420, B - 10, 488, B - 16, 10);
  return s;
}
function cave_painting(W, H, r) {
  const rk = '#8a7468', ochre = '#c8622c', red = '#a83a2a', ch = '#3a2a24';
  const slab = blob([[6, 40], [40, 6], [130, 4], [220, 8], [254, 50], [254, 130], [230, 176], [120, 176], [20, 172], [4, 110]]);
  let s = pathD(slab, O(rk, 3));
  let p = F('M150,8 L254,8 L254,176 L170,176Z', shade(rk, -0.3), 0.35);
  p += D('M60,20 Q70,40 64,56 M200,150 L214,164 L226,160 M20,130 L34,140', shade(rk, -0.3), 2, 0.8);
  p += pathD('M70,104 Q66,66 104,62 Q140,58 150,80 Q164,84 162,104 Q166,118 160,132 M150,80 Q172,96 170,120 Q168,132 176,138', { fill: 'none', stroke: ochre, strokeWidth: 5, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: 0.9 });
  p += pathD('M162,104 Q150,108 140,104', { fill: 'none', stroke: '#e8dcc0', strokeWidth: 3.5, strokeLinecap: 'round', opacity: 0.9 });
  p += pathD('M80,100 L78,132 M96,104 L96,134 M126,104 L128,134 M142,102 L146,130 M70,104 L80,104 Q110,108 142,102', { fill: 'none', stroke: ochre, strokeWidth: 5, strokeLinecap: 'round', opacity: 0.9 });
  p += FE(108, 82, 28, 14, ochre, 0.35);
  const man = (x, y, sx) => pathD(`M${x},${y} L${x},${y + 20} M${x},${y + 20} L${x - 6},${y + 34} M${x},${y + 20} L${x + 6},${y + 34} M${x},${y + 8} L${x + 10 * sx},${y + 14} M${x - 18 * sx},${y + 2} L${x + 26 * sx},${y - 8}`, { fill: 'none', stroke: ch, strokeWidth: 4, strokeLinecap: 'round', opacity: 0.9 }) + FC(x, y - 5, 5, ch, 0.9);
  p += man(30, 94, 1) + man(206, 96, -1) + man(228, 110, -1);
  const hx = 214, hy = 44;
  p += FE(hx, hy + 10, 11, 12, red, 0.8);
  for (const [dx, dy, a] of [[-14, -2, -40], [-7, -14, -10], [1, -17, 0], [9, -14, 12], [15, -4, 40]]) p += FE(hx + dx, hy + dy, 3.6, 8, red, 0.8, { transform: `rotate(${a} ${hx + dx} ${hy + dy})` });
  p += pathD('M36,40 m-12,0 a12,12 0 1,0 24,0 a8,8 0 1,0 -16,0 a4,4 0 1,0 8,0', { fill: 'none', stroke: red, strokeWidth: 3.5, opacity: 0.85 });
  for (let i = 0; i < 6; i++) p += FC(64 + i * 14, 156, 3, ochre, 0.85);
  s += clipped(slab, p) + HI('M14,44 Q40,12 110,8', 3, 0.3);
  return s;
}
function cycad(W, H, r) {
  const sw = 4, B = H - 3, c1 = '#6e7a2c', c2 = '#5a6a24', c3 = '#86943a';
  let s = '';
  const tips = [[12, 220, c2], [348, 216, c2], [40, 120, c1], [320, 118, c1], [100, 40, c3], [260, 42, c3], [180, 10, c1], [60, 300, c2], [300, 300, c2]];
  for (const [bx, by, col] of tips) s += frondO(180, 250, (180 + bx) / 2, Math.min(250, by) - 40 + (by > 250 ? 40 : 0), bx, by, 20, col, shade(col, -0.35), 3);
  const trunk = `M146,${B} Q140,380 150,256 L210,256 Q220,380 214,${B}Z`;
  let sc = ''; for (let y = 250; y < B + 20; y += 18) for (let x = 140 + ((y / 18) % 2) * 11; x < 222; x += 22) sc += D(`M${x - 11},${y} L${x},${y + 9} L${x + 11},${y}`, shade('#8a6a42', -0.35), 2.5);
  s += PO(trunk, '#8a6a42', sw) + clipped(trunk, sc + FR(188, 250, 40, 260, '#000', 0.25)) + HI('M156,280 L154,460', 3, 0.3);
  s += EO(180, 252, 26, 16, '#d0683a', 3) + D('M164,248 L196,248 M168,256 L192,256', shade('#d0683a', -0.3), 2);
  return s;
}
function skull_pile(W, H, r) {
  const B = H - 3;
  let s = bone(10, B - 6, 70, B - 10, 7) + bone(96, B - 8, 150, B - 4, 7);
  s += beastSkull(44, 54, 1.05, true, true, shade(BONE, -0.1)) + beastSkull(120, 52, 1.0, true, false, shade(BONE, -0.1));
  s += beastSkull(80, 68, 1.35, true, false);
  s += PO(`M4,${B} Q30,${B - 8} 60,${B - 4} Q100,${B - 10} 156,${B}Z`, '#6a5444', 2.5);
  return s;
}
function geyser(W, H, r) {
  const B = H - 3, wt = '#e6f4fa';
  let s = glowE(70, 120, 66, 120, '#ffffff', 0.35);
  const col = 'M56,238 Q50,170 40,120 Q26,80 36,50 L104,50 Q114,80 100,120 Q90,170 84,238Z';
  s += PO(col, wt) + clipped(col, rect(0, 0, 140, 240, { fill: grad([[0, '#ffffff', 0.9], [1, '#9ad0ea', 0.9]]) }) + D('M66,230 Q60,160 56,100 M78,220 Q84,150 82,90', '#9ac8e0', 2.5, 0.9) + FR(86, 40, 30, 200, '#6aa8cc', 0.25));
  s += clump([[36, 46, 26], [70, 30, 30], [104, 46, 26], [54, 62, 18], [90, 64, 18]], wt, 3, { dark: '#b8dcee', light: '#ffffff' });
  for (const [x, y, rr] of [[16, 96, 5], [124, 104, 5], [22, 140, 4], [118, 150, 4], [10, 64, 3.5], [130, 70, 3.5]]) s += CO(x, y, rr, wt, 2);
  const mound = `M4,${B} Q20,256 52,236 L88,236 Q120,256 136,${B}Z`;
  s += PO(mound, ROCK) + clipped(mound, FR(84, 230, 60, 80, '#000', 0.22) + D(`M16,${B - 12} Q70,${B - 26} 128,${B - 10}`, '#d8a040', 4, 0.8) + D(`M30,${B - 34} Q70,${B - 46} 112,${B - 32}`, '#e8c860', 3.5, 0.8) + D('M44,262 L52,272 M96,268 L102,278', shade(ROCK, -0.3), 2));
  s += EO(70, 238, 20, 5, '#3a3030', 2.5);
  return s;
}
function nest(W, H, r) {
  const B = H - 3, tw = '#9a7448', dk = shade(tw, -0.32), lt = shade(tw, 0.2);
  let s = PO('M12,50 Q110,24 208,50 L200,62 Q110,40 20,62Z', dk, 3);
  const egg = (x, y, a) => G(EO(0, 0, 21, 28, '#efe4c8', 3) + FE(6, 8, 13, 17, '#c8b890', 0.5) + FC(-6, -8, 3, '#9a7a5a') + FC(6, -14, 2.2, '#9a7a5a') + FC(-2, 6, 2.6, '#9a7a5a') + FC(8, 2, 1.8, '#9a7a5a') + HI('M-12,-12 Q-8,-22 0,-24', 3, 0.6), `translate(${x},${y}) rotate(${a})`);
  s += egg(70, 40, -12) + egg(150, 40, 14) + egg(110, 34, 2);
  const bowl = `M6,52 Q110,70 214,52 Q206,${B} 110,${B} Q14,${B} 6,52Z`;
  let tws = '';
  for (let i = 0; i < 30; i++) { const y = r.range(56, 94), x = r.range(10, 200), l = r.range(28, 60), a = r.range(-0.35, 0.35); tws += D(`M${n(x)},${n(y)} Q${n(x + l / 2)},${n(y + a * l - 4)} ${n(x + l)},${n(y + a * l)}`, i % 3 ? dk : lt, 2.5, 0.9); }
  s += PO(bowl, tw) + clipped(bowl, tws + FR(150, 50, 70, 60, '#000', 0.2));
  s += BARS([['M2,48 L28,58', 3.5], ['M192,60 L218,44', 3.5], ['M60,90 L30,98', 3]], lt, 2) + HI('M24,60 Q60,72 100,72', 3, 0.3);
  return s;
}
function standing_stone(W, H, r) {
  const B = H - 3, st = '#8e847a';
  const pts = 'M10,' + B + ' Q14,250 20,170 Q26,60 50,18 Q70,4 92,14 Q118,60 122,170 Q128,260 132,' + B + 'Z';
  let s = PO(pts, st);
  s += clipped(pts, F(`M86,14 Q118,60 122,170 Q128,260 132,${B} L96,${B} Q100,200 92,120 Q88,50 76,12Z`, shade(st, -0.3), 0.4) +
    pathD('M68,130 m-4,0 a4,4 0 1,1 8,0 a10,10 0 1,1 -18,0 a16,16 0 1,1 30,2 a22,22 0 1,1 -40,-2', { fill: 'none', stroke: shade(st, -0.35), strokeWidth: 3.5, strokeLinecap: 'round' }) +
    FC(50, 220, 5, shade(st, -0.35)) + FC(80, 236, 4, shade(st, -0.35)) + FC(62, 258, 4.5, shade(st, -0.35)) +
    FE(40, 70, 12, 8, '#b8b84a', 0.7) + FE(104, 300, 14, 9, '#a8b04a', 0.7) + FE(30, 290, 8, 6, '#c8c060', 0.7) +
    D('M100,60 L92,96 L98,120 M30,180 L40,200', shade(st, -0.35), 2));
  s += HI('M30,160 Q34,70 54,28', 3, 0.3);
  s += blade(20, B, 6, B - 36, 8, -4, '#7a8a34') + blade(26, B, 30, B - 44, 8, 2, '#8f9e44') + blade(120, B, 134, B - 30, 8, 2, '#7a8a34');
  return s;
}
function crystals(W, H, r) {
  const B = H - 3, pu = '#a86ad0', te = '#48c8c0';
  let s = glow(80, 80, 80, '#c890ff', 0.45);
  const prism = (bx, by, len, wd, ang, col) => {
    const a = ang * Math.PI / 180, ux = Math.sin(a), uy = -Math.cos(a), px = -uy * wd / 2, py = ux * wd / 2;
    const t = [bx + ux * len, by + uy * len], m = [bx + ux * len * 0.78, by + uy * len * 0.78];
    const P1 = [bx + px, by + py], P2 = [bx - px, by - py], P3 = [m[0] - px, m[1] - py], P4 = [m[0] + px, m[1] + py];
    return PO(pts2d([P1, P2, P3, t, P4]), col, 3) + F(pts2d([[bx, by], P1, P4, t, [m[0], m[1]]]), shade(col, -0.28), 0.55) +
      D(`M${n(bx - px * 0.5 + ux * 8)},${n(by - py * 0.5 + uy * 8)} L${n(m[0] - px * 0.5)},${n(m[1] - py * 0.5)}`, '#fff', 2.5, 0.55);
  };
  s += prism(50, B - 16, 70, 22, -28, te) + prism(118, B - 14, 64, 20, 30, te) + prism(80, B - 14, 128, 34, 4, pu) + prism(102, B - 12, 80, 22, 18, pu) + prism(56, B - 10, 58, 18, -12, pu);
  s += clump([[30, B + 4, 22], [80, B + 8, 26], [130, B + 4, 22]], '#6a5a58', 3);
  s += FR(0, B, 160, 6, 'none');
  for (const [x, y] of [[70, 30], [128, 70], [36, 82]]) s += F(`M${x},${y - 7} L${x + 2},${y - 2} L${x + 7},${y} L${x + 2},${y + 2} L${x},${y + 7} L${x - 2},${y + 2} L${x - 7},${y} L${x - 2},${y - 2}Z`, '#ffffff', 0.9);
  return flatBase(s, W, B, 10, 150);
}
function mushrooms(W, H, r) {
  const B = H - 3, cap = '#d0683a', stem = '#efe4c8';
  const shroom = (x, top, cw, sh, sw2) => {
    let m = PO(`M${x - sw2 / 2},${B} Q${x - sw2 / 2 - 3},${top + cw * 0.4} ${x - sw2 * 0.35},${top + cw * 0.3} L${x + sw2 * 0.35},${top + cw * 0.3} Q${x + sw2 / 2 + 3},${top + cw * 0.4} ${x + sw2 / 2},${B}Z`, stem, 3);
    m += FR(x + sw2 * 0.05, top + cw * 0.34, sw2 * 0.35, B - top - cw * 0.36, shade(stem, -0.22), 0.6);
    const capD = `M${x - cw},${top + sh} Q${x - cw},${top} ${x},${top} Q${x + cw},${top} ${x + cw},${top + sh} Q${x},${top + sh - 8} ${x - cw},${top + sh}Z`;
    m += PO(capD, cap) + clipped(capD, F(`M${x + cw * 0.2},${top - 2} Q${x + cw},${top} ${x + cw},${top + sh} L${x + cw * 0.3},${top + sh}Z`, shade(cap, -0.3), 0.5) +
      FE(x - cw * 0.45, top + sh * 0.45, cw * 0.15, sh * 0.16, stem) + FE(x + cw * 0.1, top + sh * 0.25, cw * 0.18, sh * 0.16, stem) + FE(x + cw * 0.6, top + sh * 0.6, cw * 0.12, sh * 0.13, stem) + FE(x - cw * 0.1, top + sh * 0.7, cw * 0.1, sh * 0.1, stem));
    m += HI(`M${x - cw * 0.7},${top + sh * 0.5} Q${x - cw * 0.6},${top + sh * 0.1} ${x - cw * 0.2},${top + 4}`, 2.5, 0.45);
    return m;
  };
  return shroom(46, 8, 42, 44, 22) + shroom(104, 46, 30, 32, 16) + shroom(126, 84, 14, 16, 8) + blade(80, B, 74, B - 26, 7, -3, '#7a8a34') + blade(10, B, 6, B - 22, 7, -2, '#8f9e44');
}

module.exports = [
  { skin: 'bush', era: 'shared', w: 2.0, h: 1.2, draw: bush },
  { skin: 'rock_small', era: 'shared', w: 1.2, h: 0.8, draw: rock_small },
  { skin: 'grass_tuft', era: 'shared', w: 1.0, h: 0.6, draw: grass_tuft },
  { skin: 'rope_coil', era: 'shared', w: 0.8, h: 0.5, draw: rope_coil },
  { skin: 'bones', era: 'shared', w: 1.2, h: 0.5, draw: bones },
  { skin: 'banner', era: 'medieval', w: 1.0, h: 3.0, draw: banner },
  { skin: 'oak_tree', era: 'medieval', w: 5.0, h: 7.0, draw: oak_tree },
  { skin: 'tent', era: 'medieval', w: 3.6, h: 3.0, draw: tent },
  { skin: 'well', era: 'medieval', w: 2.0, h: 2.4, draw: well },
  { skin: 'cart', era: 'medieval', w: 3.0, h: 1.8, draw: cart },
  { skin: 'gallows', era: 'medieval', also: 'west', w: 3.0, h: 4.5, draw: gallows },
  { skin: 'castle_window', era: 'medieval', w: 1.2, h: 2.0, draw: castle_window },
  { skin: 'shield_wall', era: 'medieval', w: 1.0, h: 1.2, draw: shield_wall },
  { skin: 'throne', era: 'medieval', w: 1.6, h: 2.8, draw: throne },
  { skin: 'stained_glass', era: 'medieval', w: 2.0, h: 3.6, draw: stained_glass },
  { skin: 'fern', era: 'prehistoric', w: 2.2, h: 1.8, draw: fern },
  { skin: 'giant_ribcage', era: 'prehistoric', w: 5.0, h: 3.2, draw: giant_ribcage },
  { skin: 'cave_painting', era: 'prehistoric', w: 2.6, h: 1.8, draw: cave_painting },
  { skin: 'cycad', era: 'prehistoric', w: 3.6, h: 5.0, draw: cycad },
  { skin: 'skull_pile', era: 'prehistoric', w: 1.6, h: 1.0, draw: skull_pile },
  { skin: 'geyser', era: 'prehistoric', w: 1.4, h: 3.0, draw: geyser },
  { skin: 'nest', era: 'prehistoric', w: 2.2, h: 1.0, draw: nest },
  { skin: 'standing_stone', era: 'prehistoric', w: 1.4, h: 3.4, draw: standing_stone },
  { skin: 'crystals', era: 'prehistoric', w: 1.6, h: 1.6, draw: crystals },
  { skin: 'mushrooms', era: 'prehistoric', w: 1.4, h: 1.2, draw: mushrooms },
];
Object.assign(module.exports, { flatBase, bone, blade, beastSkull });
