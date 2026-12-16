// 1960s London props: steel, concrete, chrome, with neon pink and teal.
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, bolt, hazard, warnDiamond, flameGlyph, glowBar, halo, neon, starPts, sparkle, tyre } = K;
const E = ERA.sixties;
const PINK = C.pink, TEAL = C.teal, CHROME = C.chrome, STEEL = PAL.metal, RED = '#c8352c';

/** A bottle standing on y = base. kind picks the silhouette. */
function bottle(x, base, w, h, col, kind = 0, label = C.cream) {
  const nw = Math.max(5, w * 0.36), sh = h * (kind === 1 ? 0.5 : 0.62), out = [];
  const d = kind === 2
    ? `M${x - w / 2},${base} L${x - w / 2},${base - sh * 0.55} Q${x - w / 2},${base - sh} ${x - nw / 2},${base - sh - 6} L${x - nw / 2},${base - h} L${x + nw / 2},${base - h} L${x + nw / 2},${base - sh - 6} Q${x + w / 2},${base - sh} ${x + w / 2},${base - sh * 0.55} L${x + w / 2},${base} Z`
    : `M${x - w / 2},${base} L${x - w / 2},${base - sh} L${x - nw / 2},${base - sh - h * 0.14} L${x - nw / 2},${base - h} L${x + nw / 2},${base - h} L${x + nw / 2},${base - sh - h * 0.14} L${x + w / 2},${base - sh} L${x + w / 2},${base} Z`;
  out.push(pathD(d, P(col, 2.5)));
  out.push(rect(x + w * 0.12, base - sh + 2, w * 0.3, sh - 4, F(shade(col, -0.4), 0.4)));
  if (label) out.push(rect(x - w / 2 + 1.5, base - sh * 0.7, w - 3, sh * 0.38, F(label)), line(x - w / 2 + 4, base - sh * 0.52, x + w / 2 - 4, base - sh * 0.52, { stroke: shade(col, -0.3), strokeWidth: 1.5 }));
  out.push(line(x - w / 2 + 3.5, base - sh + 4, x - w / 2 + 3.5, base - 5, { stroke: '#fff', strokeWidth: 1.6, opacity: 0.6 }));
  out.push(rect(x - nw / 2 - 1, base - h - 1, nw + 2, 5, P(kind === 1 ? PAL.gold : '#3a2a22', 2), 1.5));
  return out.join('');
}

/** Loudspeaker cone. */
function cone(cx, cy, r) {
  return circle(cx, cy, r, P('#1e1a22')) + circle(cx, cy, r * 0.8, { fill: '#4a4650', stroke: O, strokeWidth: 2 }) + circle(cx, cy, r * 0.56, S('#2e2a34', 2)) +
    circle(cx, cy, r * 0.3, P('#8a8690', 2)) + pathD(`M${n(cx - r * 0.6)},${n(cy - r * 0.34)} A${n(r * 0.7)},${n(r * 0.7)} 0 0 1 ${n(cx - r * 0.1)},${n(cy - r * 0.69)}`, S('#fff', 2.5, 0.3));
}

module.exports = [
  ball('wrecking_ball', 1.2, (c, W) => {
    const cx = W / 2, cy = W / 2, R = W / 2 - 2.5, col = '#4e525b', dark = '#2c2e34', r = c.r, inner = [];
    // Casting seam, a couple of shallow dents, scuffs and a rust bloom: it has hit a lot of things.
    inner.push(pathD(`M${cx - R},${cy + 14} Q${cx},${cy + 60} ${cx + R},${cy + 14}`, S(dark, 3.5, 0.55)), pathD(`M${cx - R},${cy + 19} Q${cx},${cy + 65} ${cx + R},${cy + 19}`, S('#7a7e88', 1.5, 0.5)));
    for (const [x, y, a, b, rot] of [[152, 96, 17, 8, 30], [78, 140, 20, 9, -25]]) inner.push(ellipse(x, y, a, b, { fill: dark, opacity: 0.4, transform: `rotate(${rot} ${x} ${y})` }), pathD(`M${x - a * 0.8},${y + b * 0.6} q${a * 0.8},${b * 0.9} ${a * 1.6},0`, { ...S('#8a8e96', 2, 0.6), transform: `rotate(${rot} ${x} ${y})` }));
    inner.push(ellipse(132, 204, 30, 11, F(C.rust, 0.4)));
    for (let i = 0; i < 8; i++) { const x = r.range(50, 180), y = r.range(60, 150), l = r.range(10, 22); inner.push(line(x, y, x + l, y - l * r.range(0.3, 0.8), { stroke: '#9a9ea8', strokeWidth: 1.8, opacity: 0.5 })); }
    inner.push(pathD(`M${cx - R * 0.8},${cy - R * 0.25} A${R * 0.84},${R * 0.84} 0 0 1 ${cx - R * 0.2},${cy - R * 0.81}`, S('#fff', 6, 0.25)));
    return [sphere(c, cx, cy, R, col, { sw: 4, dark, shadeOp: 0.75, inner: inner.join(''), hi: 0.35 }),
      // Shackle lug welded on at the top (inside the disc, which fills the canvas).
      pathD('M94,34 Q120,14 146,34 L146,42 Q120,52 94,42 Z', P('#6e737d')), pathD('M100,41 Q120,49 140,41', S(dark, 2, 0.6)),
      ringTube(cx, 19, 9, 5.5, '#8a8f99'), pathD(`M${cx - 7},13 A9,9 0 0 1 ${cx + 2},10`, S('#fff', 2, 0.5))];
  }),

  box('girder', 5.0, 0.4, (c, W, H) => {
    const out = [], col = STEEL, dark = PAL.metalDark;
    out.push(rect(3, 9, W - 6, H - 18, P(dark), 1), rect(5, 20, W - 10, 8, F(PAL.black, 0.22)));
    out.push(pathD('M120,13 q3,8 0,14 M312,12 q4,9 1,15 M410,13 q-3,7 0,13', S(C.rust, 3, 0.7)));
    for (const x of [28, 250, W - 28]) out.push(rect(x - 15, 9, 30, H - 18, P(col), 1), studs([[x - 8, 16], [x + 8, 16], [x - 8, 24], [x + 8, 24]], 2.1));
    for (const x of [139, 361]) out.push(studs([[x, 20]], 2.4));
    out.push(rect(3, 3, W - 6, 9, P(col), 1.5), rect(3, H - 12, W - 6, 9, P(shade(col, -0.12)), 1.5));
    out.push(hlLine(8, 6, 180, 6, 2, 0.5), rect(5, H - 7, W - 10, 3, F(PAL.black, 0.25)));
    return out;
  }),

  box('car', 3.8, 1.4, (c, W, H) => {
    const out = [], col = '#3fa8a4', dark = shade(col, -0.35), roof = C.cream;
    out.push(rect(3, 92, 26, 11, P(CHROME), 5), rect(W - 29, 92, 26, 11, P(CHROME), 5));
    const body = `M8,98 L8,72 Q8,60 22,58 L96,54 L124,16 Q130,4 146,4 L238,4 Q252,4 260,16 L286,54 L350,60 Q${W - 6},64 ${W - 6},82 L${W - 6},98 Q${W - 6},108 ${W - 16},108 L18,108 Q8,108 8,98 Z`, clip = c.clip(pathD(body));
    out.push(pathD(body, F(col)));
    out.push(g([
      pathD('M96,56 L124,16 Q130,4 146,4 L238,4 Q252,4 260,16 L286,56 Z', F(roof)),
      rect(0, 86, W, 30, F(dark, 0.45)), pathD(`M300,50 L${W},50 L${W},120 L330,120 Z`, F(dark, 0.2)),
    ], { clipPath: clip }));
    // Glass.
    const gl = c.lin([[0, '#dff4f8'], [1, '#7ab8cc']], 0, 0, 1, 1);
    out.push(poly([[108, 54], [130, 20], [136, 14], [186, 14], [186, 54]], P(gl, 2.5)), poly([[196, 14], [238, 14], [248, 20], [272, 54], [196, 54]], P(gl, 2.5)));
    out.push(line(122, 46, 142, 20, { stroke: '#fff', strokeWidth: 3, opacity: 0.65 }), line(206, 46, 222, 24, { stroke: '#fff', strokeWidth: 3, opacity: 0.65 }), line(218, 48, 230, 32, { stroke: '#fff', strokeWidth: 2, opacity: 0.5 }));
    out.push(pathD(body, P('none')));
    // Chrome waistline, door seams, handles.
    out.push(pathD(`M12,72 L${W - 12},74`, S(O, 5)), pathD(`M12,72 L${W - 12},74`, S(CHROME, 2)));
    out.push(pathD('M191,56 L191,104 M108,58 Q104,84 118,104 M272,58 L276,104', S(dark, 2)));
    out.push(rect(170, 64, 14, 4.5, P(CHROME, 1.5), 2), rect(252, 65, 14, 4.5, P(CHROME, 1.5), 2));
    // Lamps, grille and the fuel filler: the bit that matters when it burns.
    out.push(circle(W - 16, 76, 8, P('#fff2b0', 2.5)), circle(W - 18, 74, 2.5, F('#fff')), rect(6, 64, 9, 15, P(RED, 2.5), 3));
    out.push(pathD(`M${W - 8},88 h-18 M${W - 8},93 h-18`, S(O, 2)));
    out.push(circle(50, 66, 6, P(RED, 2)), K.flameGlyph(50, 66, 8, PAL.yellow));
    out.push(hl('M24,62 L92,58', 3, 0.4), hl('M150,8 L230,8', 2.5, 0.6));
    for (const x of [86, 292]) out.push(pathD(`M${x - 34},109 A34,34 0 0 1 ${x + 34},109 Z`, P('#2a2420')), tyre(x, 110, 28.5));
    return out;
  }),

  box('oil_drum', 0.9, 1.2, (c, W, H) => {
    const out = [], col = RED, dark = shade(col, -0.38);
    out.push(rect(6, 4, W - 12, H - 8, P(col), 5));
    out.push(rect(W - 30, 6, 22, H - 12, F(dark, 0.45), 3));
    out.push(warnDiamond(W / 2, 60, 19, K.flameGlyph(W / 2, 61, 21, PAL.black)));
    for (const y of [34, 86]) out.push(rect(3, y - 5, W - 6, 10, P(shade(col, 0.08)), 5), rect(5, y + 0.5, W - 10, 3, F(dark, 0.5), 2));
    out.push(rect(3, 3, W - 6, 10, P(shade(col, -0.18)), 4), rect(3, H - 13, W - 6, 10, P(shade(col, -0.18)), 4));
    out.push(pathD('M22,13 q-1,10 2,15 q4,-4 3,-15 Z M30,13 q0,5 1.5,7 q2,-2 1.5,-7 Z', F(PAL.black)));
    out.push(hl('M14,18 L14,28 M14,42 L14,80', 3.5, 0.4));
    return out;
  }),

  box('neon_sign', 3.0, 1.2, (c, W, H) => {
    const out = [];
    out.push(tube('M130,24 L144,12 M170,24 L156,12', 3.5, CHROME, 2.5));
    out.push(rect(3, 21, W - 6, H - 24, P(C.charcoal), 9), rect(8, 26, W - 16, H - 34, S('#4a4460', 2), 6));
    out.push(studs([[13, 31], [W - 13, 31], [13, H - 13], [W - 13, H - 13]], 2.4, CHROME));
    // Tubes: frame, cocktail glass, an illegible flourish of script, and a bolt (it is live).
    out.push(neon(`M24,36 L${W - 24},36 Q${W - 14},36 ${W - 14},46 L${W - 14},92 Q${W - 14},102 ${W - 24},102 L24,102 Q14,102 14,92 L14,46 Q14,36 24,36 Z`, PINK, 3.5));
    out.push(neon('M34,48 L74,48 L54,72 Z M54,72 L54,90 M42,91 L66,91', TEAL, 4.5), neon('M62,44 L52,58', PINK, 3));
    out.push(neon('M96,84 C96,52 116,50 114,70 C112,86 124,88 130,70 C134,56 146,56 146,70 C146,84 158,86 164,70 C168,58 180,56 184,68 C186,78 196,82 204,76', PINK, 5));
    out.push(neon('M100,94 L200,94', TEAL, 3));
    out.push(neon('M254,44 L232,72 L250,72 L238,96 L268,62 L250,62 L262,44 Z', C.warn, 4.5));
    out.push(sparkle(274, 46, 8, '#fff', 0.95), sparkle(226, 92, 6, '#fff', 0.9));
    out.push(hangRing(W / 2, CHROME));
    return out;
  }),

  ball('disco_ball', 0.8, (c, W) => {
    const cx = W / 2, cy = W / 2 + 3, R = W / 2 - 5.5, r = c.r, tiles = [], rows = 9;
    const pal = ['#eaf6ff', '#c8dcec', '#a4bcd4', '#8098b4', '#d8e8f4', '#b4cce0'];
    for (let i = 0; i < rows; i++) {
      const a0 = -Math.PI / 2 + i * Math.PI / rows, a1 = a0 + Math.PI / rows, y0 = cy + R * Math.sin(a0), y1 = cy + R * Math.sin(a1), w0 = R * Math.cos(a0), w1 = R * Math.cos(a1), cols = 10;
      for (let j = 0; j < cols; j++) {
        const b0 = -Math.PI / 2 + j * Math.PI / cols, b1 = b0 + Math.PI / cols;
        const lit = 1 - (i / rows * 0.55 + j / cols * 0.55);
        let col = pal[Math.floor(r.range(0, pal.length))];
        col = lit > 0.5 ? shade(col, (lit - 0.5) * 0.7) : shade(col, (lit - 0.5) * 0.9);
        if (r.chance(0.09)) col = r.chance(0.5) ? PINK : TEAL;
        tiles.push(poly([[cx + w0 * Math.sin(b0), y0], [cx + w0 * Math.sin(b1), y0], [cx + w1 * Math.sin(b1), y1], [cx + w1 * Math.sin(b0), y1]], { fill: col, stroke: '#3a4658', strokeWidth: 1.2, strokeLinejoin: 'round' }));
      }
    }
    return [rect(cx - 9, 10, 18, 12, P(CHROME, 2.5), 2),
      circle(cx, cy, R, P('#8098b4')), g(tiles, { clipPath: c.clip(circle(cx, cy, R - 1)) }), circle(cx, cy, R, P('none')),
      sparkle(54, 58, 15), sparkle(104, 100, 10), sparkle(92, 44, 7), sparkle(46, 108, 6, '#fff', 0.8),
      hangRing(cx, CHROME, 5.5, 3.5, 2.5)];
  }),

  box('safe', 1.4, 1.4, (c, W, H) => {
    const out = [], col = '#3e4c4a', dark = shade(col, -0.4), light = shade(col, 0.18);
    out.push(rect(12, H - 13, 26, 10, P(C.ironDark), 2), rect(W - 38, H - 13, 26, 10, P(C.ironDark), 2));
    out.push(rect(3, 17, W - 6, H - 28, P(col), 6));
    out.push(rect(5, 104, W - 10, H - 117, F(dark, 0.45), 4), rect(W - 19, 19, 14, H - 32, F(dark, 0.4), 4));
    out.push(rect(15, 28, W - 30, H - 50, P(light), 4), rect(22, 35, W - 44, H - 64, S(PAL.gold, 2, 0.9), 3));
    out.push(rect(8, 40, 11, 18, P(C.ironLight, 2.5), 2), rect(8, 90, 11, 18, P(C.ironLight, 2.5), 2));
    // Combination dial.
    out.push(circle(54, 74, 18, P(CHROME)), circle(54, 74, 11.5, P('#2a2a2e', 2)));
    for (let i = 0; i < 12; i++) { const a = i * Math.PI / 6; out.push(line(54 + Math.cos(a) * 13.5, 74 + Math.sin(a) * 13.5, 54 + Math.cos(a) * 16.5, 74 + Math.sin(a) * 16.5, { stroke: O, strokeWidth: 1.5 })); }
    out.push(circle(54, 74, 4.5, P(CHROME, 2)), line(54, 74, 54, 64, { stroke: '#fff', strokeWidth: 2 }));
    // Three-spoke handle.
    for (const a of [-90, 30, 150]) { const q = a * Math.PI / 180; out.push(tube(`M98,74 L${n(98 + Math.cos(q) * 15)},${n(74 + Math.sin(q) * 15)}`, 3.5, PAL.brass, 2.5), circle(98 + Math.cos(q) * 16, 74 + Math.sin(q) * 16, 4, P(PAL.brass, 2))); }
    out.push(circle(98, 74, 6, P(PAL.brass, 2.5)));
    out.push(studs([[11, 25], [W - 11, 25], [11, H - 19], [W - 11, H - 19]], 3, C.ironLight));
    out.push(hl('M10,24 L10,84', 3, 0.25), hl('M20,33 h50', 2.5, 0.3));
    out.push(rect(60, 13, 20, 8, P(C.ironDark), 2), hangRing(W / 2));
    return out;
  }),

  box('scaffold_board', 3.2, 0.3, (c, W, H) => [
    timber(c, 3, 3, W - 6, H - 6, C.pine),
    // Paint from every job it has been on.
    pathD('M92,5 q10,6 4,12 q-8,2 -10,-6 Z M104,16 a3,3 0 1 0 0.1,0 Z', F(PINK, 0.9)), pathD('M208,10 q12,-6 18,2 q-2,10 -14,8 q-8,-2 -4,-10 Z M232,20 a2.5,2.5 0 1 0 0.1,0 Z', F(TEAL, 0.9)),
    pathD('M150,5 q3,8 0,12 q6,-4 4,-12 Z', F(C.cream, 0.9)),
    // Hoop-iron end bands.
    rect(3, 3, 17, H - 6, P(CHROME), 2), rect(W - 20, 3, 17, H - 6, P(CHROME), 2), rect(5, 18, 13, 7, F(STEEL, 0.6)), rect(W - 18, 18, 13, 7, F(STEEL, 0.6)),
    rivets([[11.5, 10], [11.5, 20], [W - 11.5, 10], [W - 11.5, 20]], 1.8),
  ]),

  box('speaker_stack', 1.4, 2.4, (c, W, H) => {
    const out = [], cab = '#2c2832', cloth = '#2a7a7c';
    const cabinet = (y, h) => rect(3, y, W - 6, h, P(cab), 5) + rect(12, y + 9, W - 24, h - 18, P(cloth, 2.5), 3) + rect(14, y + h - 24, W - 28, 13, F(O, 0.25)) + rect(12, y + 9, W - 24, h - 18, S(PINK, 2, 0.9), 3) +
      [[3, y], [W - 15, y], [3, y + h - 12], [W - 15, y + h - 12]].map(([x, yy]) => rect(x, yy, 12, 12, P(CHROME, 2.5), 3)).join('');
    out.push(cabinet(44, 92), cone(42, 90, 25), cone(98, 90, 25));
    out.push(cabinet(136, H - 139), cone(70, 186, 39));
    // Amp head: knobs, a red-hot power lamp and the live-wire mark.
    out.push(rect(9, 3, W - 18, 43, P(cab), 5), rect(15, 9, W - 30, 19, P('#c8b070', 2.5), 3));
    for (const x of [26, 42, 58, 74]) out.push(circle(x, 18.5, 5.5, P('#2a2a2e', 2)), line(x, 18.5, x + 2.5, 14.5, { stroke: '#fff', strokeWidth: 1.5 }));
    out.push(halo(c, 112, 18.5, 12, '#ff4030', 0.8), circle(112, 18.5, 4.5, P('#ff5a40', 2)), circle(111, 17.5, 1.5, F('#fff', 0.8)));
    out.push(rect(52, 31, 36, 9, F(O, 0.5), 2), rect(52, 30, 36, 3, P(CHROME, 1.5), 1.5));
    out.push(bolt(94, 18.5, 17, C.warn, 2));
    out.push(poly([[103, 232], [119, 204], [135, 232]], P(C.warn, 2.5)), bolt(119, 222, 15, PAL.black, 0));
    return out;
  }),

  box('phone_box', 1.1, 2.6, (c, W, H) => {
    const out = [], col = RED, dark = shade(col, -0.36);
    out.push(pathD(`M5,34 C18,-7 ${W - 18},-7 ${W - 5},34 L${W - 5},44 L5,44 Z`, P(col)), pathD(`M60,6 C84,8 98,20 ${W - 7},35 L${W - 7},42 L70,42 Z`, F(dark, 0.4)));
    out.push(rect(6, 42, W - 12, H - 56, P(col), 2), rect(W - 22, 44, 14, H - 60, F(dark, 0.4)));
    // Sign panel with a handset glyph (no lettering).
    out.push(rect(24, 20, W - 48, 17, P(PAL.white, 2.5), 3));
    out.push(pathD('M43,31 q0,-7 7,-7 l10,0 q7,0 7,7 l-5,0 q0,-3 -3,-3 l-8,0 q-3,0 -3,3 Z', F(PAL.black)));
    // Glazing: lots of small panes.
    out.push(rect(17, 54, W - 34, 146, P(c.lin([[0, '#e4f6f8', 0.92], [1, '#86c0cc', 0.88]], 0, 0, 1, 1), 2.5), 2));
    out.push(poly([[24, 120], [60, 58], [74, 58], [38, 120]], F('#fff', 0.4)), poly([[50, 190], [84, 130], [90, 130], [56, 190]], F('#fff', 0.3)));
    const bars = [];
    for (const x of [36, 74]) bars.push(`M${x},55 L${x},199`);
    for (let i = 1; i < 6; i++) bars.push(`M18,${54 + i * 24.3} L${W - 18},${54 + i * 24.3}`);
    out.push(pathD(bars.join(' '), S(O, 6.5)), pathD(bars.join(' '), S(col, 3)));
    out.push(rect(17, 54, W - 34, 146, P('none', 2.5), 2));
    out.push(rect(17, 208, W - 34, 28, S(dark, 2.5), 2), rect(W - 26, 150, 6, 16, P(PAL.brass, 2), 2));
    out.push(rect(3, H - 17, W - 6, 14, P('#3a3a40'), 2), hlLine(8, H - 13, 50, H - 13, 2, 0.25));
    out.push(hl('M11,50 L11,150', 3, 0.35), hl('M20,22 C28,12 40,8 54,7', 3, 0.35));
    return out;
  }),

  box('cement_hopper', 2.2, 2.0, (c, W, H) => {
    const out = [], col = STEEL, dark = PAL.metalDark, cem = C.concrete, cd = shade(cem, -0.3);
    // Legs and braces behind.
    out.push(tubes([['M14,60 L14,190', 8, dark], [`M${W - 14},60 L${W - 14},190`, 8, dark]], 3, 'butt'));
    out.push(tube('M16,120 L84,170', 4, dark, 2.5), tube(`M${W - 16},120 L${W - 84},170`, 4, dark, 2.5));
    out.push(rect(3, H - 12, 34, 9, P(dark), 2), rect(W - 37, H - 12, 34, 9, P(dark), 2));
    // Wet cement heaped in the top.
    out.push(pathD(`M18,32 Q30,8 62,14 Q84,2 112,10 Q144,3 164,14 Q194,10 ${W - 18},32 Z`, P(cem)));
    out.push(pathD('M40,22 q14,-8 28,0 M92,14 q16,-6 30,2 M146,20 q12,-6 24,2', S(cd, 2.5)), hl('M34,20 q10,-8 24,-5', 2.5, 0.5));
    // Hopper body.
    const body = [[6, 34], [W - 6, 34], [W - 6, 96], [142, 152], [78, 152], [6, 96]];
    out.push(poly(body, P(col)));
    out.push(poly([[146, 36], [W - 8, 36], [W - 8, 95], [141, 150], [118, 150], [150, 96]], F(dark, 0.5)));
    out.push(pathD('M6,96 L214,96', S(dark, 2.5)), studs([[22, 84], [66, 84], [110, 84], [154, 84], [198, 84]], 3));
    out.push(pathD('M30,104 L84,146 M190,104 L136,146', S(dark, 2, 0.7)));
    // Slop running down the side.
    out.push(pathD('M44,44 q-3,24 2,40 q4,8 8,0 q3,-14 0,-40 Z', P(cem, 2.5)), pathD('M168,44 q-2,14 1,22 q4,6 7,0 q2,-8 0,-22 Z', P(cem, 2.5)));
    out.push(hazard(c, 3, 28, W - 6, 17, { step: 11, r: 3, sw: 3 }));
    // Chute, gate lever, and a dollop on its way out.
    out.push(rect(86, 150, 48, 22, P(dark), 2), rect(80, 168, 60, 8, P(col), 2));
    out.push(tube('M134,160 L160,146', 4, C.warn, 2.5), circle(162, 145, 5.5, P(RED, 2.5)));
    out.push(pathD(`M96,176 Q94,188 100,${H - 4} L122,${H - 4} Q126,188 124,176 Z`, P(cem)), pathD(`M112,178 Q116,188 114,${H - 6} L121,${H - 6} Q124,188 122,178 Z`, F(cd, 0.5)));
    out.push(hl('M14,50 L14,90', 3, 0.35));
    return out;
  }),

  box('bar_shelf', 2.6, 1.6, (c, W, H) => {
    const out = [], wood = C.walnut, mir = c.lin([[0, '#dceff0'], [0.5, '#a8cfd0'], [1, '#c4e2e2']], 0, 0, 1, 1);
    out.push(rect(3, 3, W - 6, H - 6, P(wood), 4));
    out.push(rect(13, 15, W - 26, H - 28, P(mir, 2.5), 2));
    out.push(poly([[40, 144], [90, 16], [116, 16], [66, 144]], F('#fff', 0.35)), poly([[170, 144], [220, 16], [232, 16], [182, 144]], F('#fff', 0.28)));
    const kinds = [[0, '#4a8a4a'], [2, '#c8862c'], [1, '#d8e8ec'], [0, PINK], [2, '#3a6a9a'], [1, '#c8352c'], [0, '#c8862c'], [2, TEAL], [1, '#4a8a4a']];
    const row = (base, off) => { for (let i = 0; i < 9; i++) { const [k, col] = kinds[(i + off) % 9], x = 30 + i * 25, w = [16, 18, 15][(i + off) % 3], h = [50, 44, 54, 46][(i * 3 + off) % 4]; out.push(bottle(x, base, w, h, col, k, k === 1 ? null : C.cream)); } };
    row(77, 0);
    out.push(rect(8, 76, W - 16, 9, P(shade(wood, 0.18)), 2), rect(10, 81, W - 20, 3, F(O, 0.25)));
    row(H - 13, 4);
    out.push(rect(3, H - 15, W - 6, 12, P(shade(wood, 0.1)), 3));
    // Pink strip-light under the pelmet.
    out.push(rect(3, 3, W - 6, 14, P(shade(wood, 0.1)), 3), glowBar(22, 13, W - 44, 4, PINK, { halo: 4 }));
    out.push(hl('M9,7.5 h80', 2.5, 0.3));
    return out;
  }),
];
