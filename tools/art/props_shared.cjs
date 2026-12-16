// Props available in every era: timber, stone, iron. Neutral storybook materials.
const K = require('./props_kit.cjs');
const { box, ball, PAL, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen, flame, skull } = K;

/** Wooden crate (the house exemplar). opts: cross = X brace, corners = iron corner plates. */
function crate(c, W, H, o = {}) {
  const r = c.r, m = 3, base = o.col || PAL.wood, dark = shade(base, -0.22), light = shade(base, 0.22), out = [];
  const f = Math.min(W, H) * (o.frame || 0.13), rows = o.rows || 4;
  out.push(rect(m, m, W - m * 2, H - m * 2, P(base), 4));
  out.push(rect(m + 3, H * 0.62, W - m * 2 - 6, H * 0.38 - m - 3, F(dark, 0.35), 3));
  for (let i = 1; i < rows; i++) { const y = m + i * (H - m * 2) / rows; out.push(polyline([[m + 4, y + r.range(-1, 1)], [W - m - 4, y + r.range(-1, 1)]], S(dark, 2))); }
  const brace = (x1, y1, x2, y2) => line(x1, y1, x2, y2, { stroke: O, strokeWidth: f * 0.9 + 4 }) + line(x1, y1, x2, y2, { stroke: base, strokeWidth: f * 0.9 - 2 });
  if (o.cross) out.push(brace(W - m - f, m + f, m + f, H - m - f));
  out.push(brace(m + f, m + f, W - m - f, H - m - f));
  out.push(rect(m, m, W - m * 2, f, P(light), 3), rect(m, H - m - f, W - m * 2, f, P(shade(base, -0.08)), 3));
  out.push(rect(m, m, f, H - m * 2, P(light), 3), rect(W - m - f, m, f, H - m * 2, P(shade(base, -0.08)), 3));
  const cs = [[m + f / 2, m + f / 2], [W - m - f / 2, m + f / 2], [m + f / 2, H - m - f / 2], [W - m - f / 2, H - m - f / 2]];
  if (o.corners) {
    const k = f * 1.7;
    for (const [sx, sy] of [[0, 0], [1, 0], [0, 1], [1, 1]]) {
      const x = sx ? W - m : m, y = sy ? H - m : m, dx = sx ? -1 : 1, dy = sy ? -1 : 1;
      out.push(poly([[x, y], [x + dx * k, y], [x + dx * k, y + dy * f * 0.75], [x + dx * f * 0.75, y + dy * f * 0.75], [x + dx * f * 0.75, y + dy * k], [x, y + dy * k]], P(PAL.iron)));
      out.push(studs([[x + dx * f * 0.4, y + dy * f * 0.4], [x + dx * k * 0.78, y + dy * f * 0.38], [x + dx * f * 0.38, y + dy * k * 0.78]], 2.4));
    }
  } else for (const [x, y] of cs) out.push(circle(x, y, 2.2, { fill: O }));
  out.push(hl(`M${m + 6},${m + 6} h${W * 0.3}`));
  return out;
}

/** Barrel (the house exemplar). mark(W, H) draws a label over the staves. */
function barrel(c, W, H, body = PAL.wood, hoop = PAL.iron, mark = null) {
  const m = 3, dark = shade(body, -0.25), out = [];
  out.push(pathD(`M${W * 0.16},${m} Q${m - 6},${H / 2} ${W * 0.16},${H - m} L${W * 0.84},${H - m} Q${W - m + 6},${H / 2} ${W * 0.84},${m} Z`, P(body)));
  out.push(pathD(`M${W * 0.58},${m + 2} Q${W - m + 2},${H / 2} ${W * 0.6},${H - m - 2} L${W * 0.82},${H - m - 2} Q${W - m + 3},${H / 2} ${W * 0.82},${m + 2} Z`, F(dark, 0.4)));
  for (const fx of [0.33, 0.5, 0.67]) out.push(pathD(`M${W * fx},${m + 4} Q${W * (fx + (fx - 0.5) * 0.35)},${H / 2} ${W * fx},${H - m - 4}`, S(dark, 2)));
  if (mark) out.push(mark(W, H));
  for (const fy of [0.2, 0.8]) out.push(pathD(`M${W * 0.1},${H * fy - 5} Q${W / 2},${H * fy + (fy < 0.5 ? -3 : 3) - 5} ${W * 0.9},${H * fy - 5} L${W * 0.92},${H * fy + 5} Q${W / 2},${H * fy + (fy < 0.5 ? -3 : 3) + 5} ${W * 0.08},${H * fy + 5} Z`, P(hoop)));
  out.push(pathD(`M${W * 0.24},${m + 8} Q${W * 0.13},${H / 2} ${W * 0.24},${H - m - 8}`, S('#fff', 3, 0.3)));
  return out;
}

/** Rolling boulder: a disc that fills the canvas, faceted so its spin reads. */
function boulder(c, W, col, sw) {
  const R = W / 2 - sw / 2 - 0.5, cx = W / 2, cy = W / 2, dark = shade(col, -0.3), light = shade(col, 0.22), r = c.r, s = W / 180;
  const inner = [];
  // Facet planes: a lit cap top-left, a dark wedge bottom-right, and a few hard edges.
  inner.push(pathD(blob([[cx - R * 0.78, cy - R * 0.2], [cx - R * 0.5, cy - R * 0.68], [cx + R * 0.05, cy - R * 0.84], [cx + R * 0.2, cy - R * 0.5], [cx - R * 0.25, cy - R * 0.22]]), F(light, 0.55)));
  inner.push(pathD(D([[cx + R * 0.2, cy - R * 0.5], [cx + R * 0.52, cy - R * 0.08], [cx + R * 0.3, cy + R * 0.42], [cx - R * 0.2, cy + R * 0.62]]), S(dark, 2.5 * Math.max(1, s * 0.8), 0.8)));
  inner.push(pathD(D([[cx - R * 0.25, cy - R * 0.22], [cx - R * 0.42, cy + R * 0.25], [cx - R * 0.2, cy + R * 0.62]]), S(dark, 2.5 * Math.max(1, s * 0.8), 0.6)));
  inner.push(pathD(D([[cx + R * 0.52, cy - R * 0.08], [cx + R * 0.86, cy - R * 0.2]]), S(dark, 2.5, 0.7)));
  inner.push(crack(c, cx - R * 0.6, cy + R * 0.5, R * 0.3, -R * 0.22, dark, 3, 2));
  for (let i = 0; i < Math.round(7 * s); i++) { const a = r.range(0, 6.28), q = r.range(0.2, 0.8) * R; inner.push(circle(cx + Math.cos(a) * q, cy + Math.sin(a) * q, r.range(1.5, 3.2), F(dark, 0.55))); }
  return [sphere(c, cx, cy, R, col, { sw, dark, inner: inner.join(''), hi: 0.2 })];
}

module.exports = [
  box('crate', 1.0, 1.0, (c, W, H) => crate(c, W, H)),
  box('crate_large', 1.6, 1.6, (c, W, H) => crate(c, W, H, { cross: true, corners: true, rows: 6, frame: 0.11, col: mix(PAL.wood, PAL.woodDark, 0.25) })),
  box('barrel', 0.9, 1.2, (c, W, H) => barrel(c, W, H)),

  box('plank', 3.0, 0.3, (c, W, H) => [
    timber(c, 3, 3, W - 6, H - 6, PAL.woodLight),
    rivets([[11, 10], [11, 20], [W - 11, 10], [W - 11, 20]], 2),
  ]),

  box('beam', 0.4, 3.0, (c, W, H) => {
    const col = mix(PAL.wood, PAL.woodDark, 0.45), dark = shade(col, -0.3);
    return [timber(c, 3, 3, W - 6, H - 6, col),
      line(5, 16, W - 5, 16, { stroke: dark, strokeWidth: 2 }), line(5, H - 16, W - 5, H - 16, { stroke: dark, strokeWidth: 2 }),
      ellipse(16, 96, 5, 7, { fill: dark, opacity: 0.7 }), ellipse(24, 212, 4, 6, { fill: dark, opacity: 0.7 }),
      pathD('M9,86 q7,-12 14,0 M17,202 q7,-11 13,0', S(dark, 2))];
  }),

  box('stone_block', 1.2, 1.2, (c, W, H) => [
    stoneBox(c, 3, 3, W - 6, H - 6, PAL.stone, { r: 5, chips: 6 }),
    rect(13, 13, W - 26, H - 26, S(shade(PAL.stone, -0.24), 2, 0.55), 3),
    crack(c, W - 5, 34, -34, 26, shade(PAL.stone, -0.38), 4, 2.5),
  ]),

  box('stone_slab', 3.0, 0.5, (c, W, H) => [
    stoneBox(c, 3, 3, W - 6, H - 6, PAL.stone, { r: 3, chips: 8 }),
    crack(c, 96, 4, 14, 26, shade(PAL.stone, -0.38), 3, 2.5),
    crack(c, 214, H - 4, -10, -20, shade(PAL.stone, -0.38), 3, 2.5),
  ]),

  ball('boulder', 0.9, (c, W) => boulder(c, W, PAL.stone, 3)),
  ball('boulder_large', 1.5, (c, W) => boulder(c, W, mix(PAL.stone, PAL.stoneDark, 0.35), 4)),

  box('cage', 2.0, 2.4, (c, W, H) => {
    const out = [], bar = '#5c626c', iron = PAL.iron;
    // Bars first (transparent between them: the captive is drawn behind).
    for (let i = 0; i < 7; i++) { const x = 16 + i * 28; out.push(rect(x - 4.5, 38, 9, 180, P(bar)), rect(x + 1, 40, 2.5, 176, F(shade(bar, -0.3), 0.5)), hlLine(x - 2, 48, x - 2, 110, 1.5, 0.4)); }
    out.push(rect(3, 122, W - 6, 11, P(iron), 3));
    out.push(studs([0, 1, 2, 3, 4, 5, 6].map(i => [16 + i * 28, 127.5]), 2.4));
    out.push(rect(92, 16, 16, 12, P(iron), 2));
    out.push(pathD(`M3,44 L3,36 Q3,24 16,24 L${W - 16},24 Q${W - 3},24 ${W - 3},36 L${W - 3},44 Z`, P(iron)));
    out.push(hlLine(14, 29, 90, 29, 2.5, 0.25));
    out.push(rect(3, 212, W - 6, H - 215, P(iron), 4), rect(5, 226, W - 10, 9, F(PAL.black, 0.3), 3), hlLine(12, 217, 80, 217, 2.5, 0.22));
    // Padlock on the door band.
    out.push(pathD('M134,126 v-7 a8,8 0 0 1 16,0 v7', S(O, 7)), pathD('M134,126 v-7 a8,8 0 0 1 16,0 v7', S(PAL.metalLight, 2.5)));
    out.push(rect(129, 124, 26, 20, P(PAL.brass, 2.5), 3), circle(142, 132, 2.6, { fill: O }), line(142, 133, 142, 138, { strokeWidth: 2 }));
    out.push(hangRing(W / 2));
    return out;
  }),

  box('sack', 1.0, 0.8, (c, W, H) => {
    const col = PAL.cloth, dark = shade(col, -0.28);
    const body = 'M12,76 C2,62 2,36 14,26 C26,18 38,22 42,20 L58,20 C62,22 74,18 86,26 C98,36 98,62 88,76 C70,79 30,79 12,76 Z';
    return [poly([[40, 21], [33, 6], [44, 9], [50, 4], [56, 9], [67, 6], [60, 21]], P(shade(col, 0.1), 2.5)),
      pathD(body, P(col)),
      pathD('M56,30 C82,24 92,44 86,74 C70,77 52,77 40,76 C66,70 70,48 56,30 Z', F(dark, 0.32)),
      pathD('M22,40 q-6,16 0,30 M38,34 q-5,20 2,38 M74,36 q6,18 0,34', S(dark, 2, 0.8)),
      rect(47, 46, 20, 18, P(shade(col, -0.12), 2), 2), pathD('M47,51 h-4 M47,58 h-4 M67,51 h4 M67,58 h4 M53,46 v-4 M61,46 v-4', S(O, 1.5)),
      tube('M39,21 L61,21', 3.5, PAL.rope, 2.5), tube('M57,22 q8,4 7,12', 2, PAL.rope, 2),
      hl('M16,34 q-6,10 -4,24', 3, 0.35)];
  }),

  box('torch', 0.3, 1.0, (c, W, H) => [
    rect(11, 44, 8, H - 47, P(PAL.woodDark, 2.5), 2),
    hlLine(13.5, 52, 13.5, 80, 1.5, 0.3),
    rect(7, 70, 16, 8, P(PAL.iron, 2.5), 2),
    flame(c, 15, 43, 23, 40, { sw: 2.5 }),
    poly([[5, 38], [25, 38], [21, 51], [9, 51]], P(PAL.iron, 2.5)),
    line(8, 42, 22, 42, { stroke: PAL.metalLight, strokeWidth: 1.5, opacity: 0.7 }),
  ]),

  box('spikes', 2.0, 0.5, (c, W, H) => {
    const out = [], k = 8, bw = (W - 8) / k;
    for (let i = 0; i < k; i++) {
      const x = 4 + i * bw;
      out.push(poly([[x + 1, 40], [x + bw / 2, 3.5], [x + bw - 1, 40]], P(PAL.metalLight)));
      out.push(poly([[x + bw / 2, 6], [x + bw - 3.5, 39], [x + bw / 2, 39]], F(PAL.metalDark, 0.55)));
      out.push(line(x + bw / 2 - 1.5, 12, x + 7, 32, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.7 }));
    }
    out.push(rect(3, 36, W - 6, H - 39, P(PAL.iron), 2), rect(5, 42, W - 10, 4, F(PAL.black, 0.3)));
    out.push(studs([0, 1, 2, 3, 4, 5, 6, 7, 8].map(i => [8 + i * (W - 16) / 8, 41]), 2));
    return out;
  }),

  box('glass_pane', 0.2, 2.4, (c, W, H) => [
    glass(c, 5.5, 8, 9, H - 16, { sw: 2.5, a0: 0.9, a1: 0.65 }),
    line(8.5, 20, 8.5, 92, { stroke: '#fff', strokeWidth: 2, opacity: 0.8 }), line(11.5, 120, 11.5, 150, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.6 }),
    line(8.5, 176, 8.5, 206, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.5 }),
    rect(2.5, 2.5, 15, 9, P(PAL.woodDark, 2.5), 2), rect(2.5, H - 11.5, 15, 9, P(PAL.woodDark, 2.5), 2),
  ]),

  box('weight', 1.2, 1.0, (c, W, H) => {
    const col = PAL.iron, dark = C.ironDark;
    return [tube('M43,30 L43,22 A17,14 0 0 1 77,22 L77,30', 7, shade(col, 0.12)),
      poly([[20, 28], [100, 28], [W - 3, H - 3], [3, H - 3]], P(col)),
      poly([[78, 30], [99, 30], [W - 5, H - 5], [70, H - 5]], F(dark, 0.6)),
      poly([[5, H - 16], [W - 5, H - 16], [W - 4, H - 4.5], [4, H - 4.5]], F(PAL.black, 0.3)),
      rect(16, 26, 88, 10, P(shade(col, 0.1)), 3),
      circle(57, 62, 17, S(shade(col, 0.4), 3, 0.8)), pathD('M47,56 L57,68 L67,56 M47,64 L57,76 L67,64', S(shade(col, 0.4), 3, 0.8)),
      hl('M22,42 L11,88', 3, 0.3)];
  }),

  box('ladder', 0.8, 3.0, (c, W, H) => {
    const out = [], col = PAL.wood;
    for (let i = 0; i < 8; i++) { const y = 20 + i * 37; out.push(rect(10, y, W - 20, 9, P(shade(col, 0.15), 2.5), 2), rect(12, y + 5.5, W - 24, 2.5, F(shade(col, -0.3), 0.4))); }
    out.push(timber(c, 3, 3, 13, H - 6, col), timber(c, W - 16, 3, 13, H - 6, col));
    return out;
  }),
];
module.exports.crate = crate;
module.exports.barrel = barrel;
