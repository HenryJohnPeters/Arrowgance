// Parametric quadrupeds + the patrol drone. Layout: docs/ART_PIPELINE.md ("Quadruped sheet, 512x256").
// Local frames: body = cell top-left (neck 236,60; hips 214,112 and 66,112; tail root 30,58);
// head = neck pivot (cell 36,70), faces +x; legs = hip (cell 32,14), sole at y = 104;
// tail = root (cell 112,32), extends to -x.
const L = require('./lib.cjs');
const A = require('./actors_lib.cjs');
const { PAL, ERA, OUTLINE, shade, mix, rng } = L;
const { P, S, F, D, HL, dot, G, rot, tr, glow, cell } = A;
const DARK = '#241710', BONE = '#efe6cc';

/** Tapered tube through a centre line: pts [[x,y]...], widths per point. Returns closed path data. */
function tube(pts, w) {
  const Lp = [], Rp = [];
  for (let i = 0; i < pts.length; i++) {
    const a = pts[Math.max(0, i - 1)], b = pts[Math.min(pts.length - 1, i + 1)];
    const dx = b[0] - a[0], dy = b[1] - a[1], len = Math.hypot(dx, dy) || 1, nx = -dy / len, ny = dx / len, h = w[i] / 2;
    Lp.push([pts[i][0] + nx * h, pts[i][1] + ny * h]); Rp.push([pts[i][0] - nx * h, pts[i][1] - ny * h]);
  }
  const e = pts[pts.length - 1], p = pts[pts.length - 2], dx = e[0] - p[0], dy = e[1] - p[1], len = Math.hypot(dx, dy) || 1, t = w[w.length - 1] / 2;
  return P.blob([...Lp, [e[0] + dx / len * t, e[1] + dy / len * t], ...Rp.reverse()]);
}
const eyeDot = (x, y, r = 3.6, c = OUTLINE) => dot(x, y, r, c) + dot(x - r * 0.3, y - r * 0.35, r * 0.3, '#fff', 0.8);
const spikes = (pts, h, c, seed) => { const r = rng(seed); let d = `M${pts[0][0]},${pts[0][1]}`; for (let i = 0; i < pts.length - 1; i++) { const a = pts[i], b = pts[i + 1], mx = (a[0] + b[0]) / 2, my = (a[1] + b[1]) / 2, dx = b[0] - a[0], dy = b[1] - a[1], len = Math.hypot(dx, dy) || 1, k = h * r.range(0.75, 1.2); d += `L${L.n(mx + dy / len * k - dx * 0.15)},${L.n(my - dx / len * k)}L${b[0]},${b[1]}`; } return S(d + 'Z', c, { op: 0.12 }); };
/** Points along a polyline, subdivided every ~step px (for spiky ridges). */
function along(pts, step) { const out = [pts[0]]; for (let i = 0; i < pts.length - 1; i++) { const a = pts[i], b = pts[i + 1], n = Math.max(1, Math.round(Math.hypot(b[0] - a[0], b[1] - a[1]) / step)); for (let k = 1; k <= n; k++) out.push([a[0] + (b[0] - a[0]) * k / n, a[1] + (b[1] - a[1]) * k / n]); } return out; }

// ---------------------------------------------------------------- legs
/** o: { col, rt, rb, foot: 'paw'|'hoof'|'pad'|'metal', footCol, rear, inner, plate } */
function leg(o) {
  const rt = o.rt || 14, rb = o.rb || 8, fx = o.foot === 'pad' ? 4 : o.foot === 'hoof' ? 5 : 10, s = [];
  const d = o.rear
    ? `M${-rt},0Q${-rt},-11 0,-11Q${rt + 2},-11 ${rt + 2},2Q${rt + 2},32 ${rb + 1},56L${rb},86Q${rb + fx},90 ${rb + fx},99L${rb + fx},104L${-rb - 2},104L${-rb - 2},86Q${-rb - 11},62 ${-rt},34Z`
    : `M${-rt},0Q${-rt},-11 0,-11Q${rt},-11 ${rt},0L${rb},86Q${rb + fx},90 ${rb + fx},99L${rb + fx},104L${-rb - 2},104L${-rb},86Z`;
  let inner = o.inner || '';
  if (o.foot === 'hoof') inner += F(P.rr(-40, 91, 80, 20), o.footCol || '#2a2220') + D('M-40,91h80', OUTLINE, 2);
  if (o.foot === 'pad') inner += [-0.6, 0.15, 0.9].map(k => S(P.ell(k * rb + 2, 103, 5, 5.5), o.footCol || BONE, { sw: 2, op: 0 })).join('');
  if (o.foot === 'paw') inner += D(`M${rb + 3},97v7M${rb - 3},96v8`, shade(o.col, -0.4), 2) + (o.footCol ? F(P.rr(-40, 94, 80, 12), o.footCol, 0.9) : '');
  if (o.foot === 'metal') inner += F(P.rr(-40, 90, 80, 20), o.footCol || '#2a3444') + D('M-40,90h80', OUTLINE, 2);
  s.push(S(d, o.col, { inner, dx: 4, dy: 2, hi: o.hi === false ? '' : HL(`M${-rt + 5},4Q${-rt + 6},24 ${-rb + 3},60`, 2.5, 0.2) }));
  if (o.over) s.push(o.over);
  return s.join('');
}

// ---------------------------------------------------------------- sheet
/** cfg: { body: svg, head: svg, front: legCfg|svg, rear: legCfg|svg, tail: svg } */
function sheet(cfg) {
  const lg = x => typeof x === 'string' ? x : leg(x);
  return L.svg(512, 256, [
    cell(0, 0, 288, 160, 0, 0, cfg.body),
    // headScale/tailScale shrink a part about its pivot so it stays inside its cell (no clipped outlines)
    cell(288, 0, 160, 128, 36, 70, cfg.headScale ? G(cfg.head, `scale(${cfg.headScale})`) : cfg.head),
    cell(448, 0, 64, 128, 32, 14, lg(cfg.front)),
    cell(448, 128, 64, 128, 32, 14, lg(typeof cfg.rear === 'string' ? cfg.rear : { rear: true, ...cfg.rear })),
    cell(288, 128, 128, 64, 112, 32, cfg.tailScale ? G(cfg.tail, `scale(${cfg.tailScale})`) : cfg.tail),
  ]);
}
/** Body: outlined blob + lighter underside + clipped extras. o: { pts, col, belly, bellyY, inner, back (svg behind), top (svg over) } */
function body(o) {
  const d = P.blob(o.pts);
  let inner = '';
  if (o.belly) inner += F(`M0,${o.bellyY}Q144,${o.bellyY + 22} 288,${o.bellyY - 16}L288,170L0,170Z`, o.belly);
  inner += o.inner || '';
  return (o.back || '') + S(d, o.col, { sw: 3, dx: 7, dy: 7, inner, hi: HL(o.hl || 'M60,36Q110,22 160,24', 4, 0.2) }) + (o.top || '');
}

// ================================================================ the beasts
const BEASTS = {
  // ---- The Beast of Little Dribbling: an enormous boar
  med_boar: () => {
    const c = '#5d4232', dk = '#3a2a22', lt = '#8a6a50';
    return {
      headScale: 0.94,
      body: body({
        pts: [[22, 64], [40, 36], [100, 20], [168, 12], [228, 20], [262, 50], [268, 94], [240, 134], [150, 148], [70, 140], [26, 114]], col: c, belly: lt, bellyY: 118,
        back: spikes(along([[40, 40], [100, 22], [168, 14], [232, 22]], 13), 12, dk, 'boarback'),
        inner: D('M70,60l6,10M96,48l6,10M120,64l6,10M150,46l6,10M176,62l6,10M200,44l6,10M110,90l6,10M160,92l6,10M210,84l6,10M60,96l6,10', dk, 2.5, 0.6) + F(P.ell(214, 60, 44, 40), dk, 0.25),
      }),
      head: spikes(along([[-30, -26], [-8, -50], [26, -50]], 11), 11, dk, 'boarhead')
        + S('M-4,-38L0,-66L22,-42Z', c, { inner: F('M2,-42L3,-58L14,-44Z', '#b87a6a') })
        + S(P.blob([[-28, -30], [-10, -50], [24, -48], [58, -30], [90, -12], [106, 2], [107, 22], [90, 30], [56, 36], [20, 42], [-14, 36], [-33, 6]]), c, { dx: 5, dy: 6, inner: F(P.ell(30, 40, 50, 16), lt, 0.6) + D('M4,-20l5,9M22,-30l5,9M0,6l5,9M24,2l5,9', dk, 2.5, 0.6), hi: HL('M-8,-38Q10,-46 26,-40', 3, 0.2) })
        + S('M84,34Q86,14 96,2Q100,18 94,34Z', shade(BONE, -0.18), { sw: 2.5, op: 0 })
        + S(P.ell(101, 12, 9, 13), '#c08878', { sw: 2.5, inner: dot(100, 7, 2.2, dk) + dot(102, 16, 2.2, dk) })
        + S('M60,38Q62,12 78,-8Q84,14 76,36Z', BONE, { sw: 2.5, hi: HL('M68,24Q69,10 76,0', 2, 0.6) })
        + eyeDot(48, -14, 4) + D('M36,-27L58,-17', OUTLINE, 3.5) + D('M36,18Q50,24 62,20', dk, 2.5),
      front: { col: c, rt: 15, rb: 8, foot: 'hoof' }, rear: { col: c, rt: 18, rb: 8, foot: 'hoof' },
      tail: S(tube([[4, 0], [-12, -6], [-22, 2], [-16, 12], [-8, 6]], [8, 7, 6, 5, 4]), c, { sw: 2.5 }) + S(P.blob([[-8, 2], [-2, 10], [-10, 16], [-14, 8]]), dk, { sw: 2.5, op: 0 }),
    };
  },
  // ---- Mammoth
  pre_mammoth: () => {
    const c = '#8f5c3a', dk = '#5f3a26', lt = '#b07a4e';
    const fringe = pts => { const r = rng('mam' + pts.length); let d = `M${pts[0][0]},${pts[0][1] - 30}`; pts.forEach((q, i) => { d += `L${q[0]},${q[1]}L${q[0] + 7},${q[1] - 9 - r.range(0, 4)}`; }); return S(d + `L${pts[pts.length - 1][0] + 8},${pts[pts.length - 1][1] - 30}Z`, dk, { op: 0 }); };
    return {
      headScale: 0.86, tailScale: 0.84,
      body: body({
        pts: [[20, 72], [34, 38], [90, 12], [160, 6], [225, 12], [264, 42], [270, 96], [246, 136], [150, 146], [60, 142], [22, 118]], col: c, hl: 'M60,34Q110,16 170,16',
        back: fringe(along([[34, 150], [250, 152]], 14).map((q, i) => [q[0], q[1] + (i % 2 ? 5 : 0)])),
        inner: D('M60,50q4,14 0,26M90,36q4,14 0,26M120,52q4,14 0,26M150,34q4,14 0,26M182,52q4,14 0,26M212,36q4,14 0,26M76,90q4,14 0,26M108,96q4,14 0,26M140,90q4,14 0,26M172,98q4,14 0,26M204,90q4,14 0,26M238,70q4,14 0,26', dk, 2.5, 0.7) + F(P.ell(150, 20, 90, 20), lt, 0.35),
      }),
      head: S(tube([[36, 16], [58, 42], [88, 48], [112, 30], [118, 8]], [11, 10, 8, 6, 3]), shade(BONE, -0.2), { sw: 2.5, op: 0 })
        + spikes(along([[-24, -48], [0, -66], [34, -66]], 10), 9, dk, 'mamtop')
        + S(P.blob([[-30, -20], [-24, -50], [4, -67], [40, -62], [62, -42], [70, -14], [62, 8], [40, 22], [6, 28], [-24, 18]]), c, { dx: 5, dy: 6, inner: D('M-8,-40q4,10 0,20M14,-52q4,10 0,20M36,-44q4,10 0,18M0,-6q4,10 0,18', dk, 2.5, 0.7), hi: HL('M-12,-48Q6,-60 28,-56', 3, 0.22) })
        + S(tube([[50, -12], [72, 4], [80, 26], [76, 42], [86, 52], [100, 46]], [24, 21, 17, 14, 11, 9]), c, { sw: 3, dx: 4, dy: 3, inner: D('M62,4l14,-8M68,18l15,-5M70,32l14,-2M74,44l10,4', dk, 2, 0.7) })
        + S(tube([[30, 12], [50, 40], [82, 50], [110, 34], [120, 8]], [13, 12, 10, 7, 3]), BONE, { sw: 3, dx: 3, dy: 3, hi: HL('M38,22Q52,40 80,44', 2.5, 0.6) })
        + S(P.blob([[-22, -28], [2, -34], [14, -8], [4, 18], [-18, 10], [-26, -8]]), shade(c, -0.12), { sw: 3, inner: D('M-6,-22Q4,-6 -4,10', dk, 2.5, 0.7) })
        + eyeDot(40, -24, 4) + D('M28,-35L50,-30', OUTLINE, 3.5),
      front: { col: c, rt: 24, rb: 19, foot: 'pad', inner: D('M-10,20q4,12 0,24M8,40q4,12 0,24M-4,62q4,10 0,18', dk, 2.5, 0.7) },
      rear: { col: c, rt: 25, rb: 19, foot: 'pad', inner: D('M-8,16q4,12 0,24M8,38q4,12 0,24M-4,62q4,10 0,18', dk, 2.5, 0.7) },
      tail: S(tube([[4, -2], [-12, 4], [-18, 20]], [10, 8, 6]), c, { sw: 2.5 }) + S(P.blob([[-22, 16], [-12, 18], [-12, 30], [-20, 31], [-24, 26]]), dk, { sw: 2.5, op: 0 }),
    };
  },
  // ---- Sabre-tooth
  pre_sabretooth: () => {
    const c = '#d9a352', dk = '#7a4a26', lt = '#f0dcae';
    const stripes = pts => pts.map(q => S(`M${q[0]},${q[1]}Q${q[0] + 7},${q[1] + q[2] * 0.5} ${q[0] + 2},${q[1] + q[2]}Q${q[0] - 3},${q[1] + q[2] * 0.5} ${q[0]},${q[1]}Z`, dk, { sw: 1.5, op: 0, stroke: dk })).join('');
    return {
      body: body({
        pts: [[22, 68], [40, 46], [110, 42], [180, 38], [232, 34], [262, 56], [264, 96], [236, 122], [150, 118], [80, 124], [34, 116]], col: c, belly: lt, bellyY: 98, hl: 'M60,50Q110,42 170,42',
        inner: stripes([[60, 38, 30], [86, 36, 34], [112, 36, 32], [138, 34, 34], [164, 32, 30], [190, 30, 32], [44, 50, 22]]),
      }),
      head: S('M14,-36Q16,-58 30,-52Q34,-44 32,-34Z', shade(c, -0.2), { sw: 2.5, op: 0 })
        + S('M-10,10L-24,18L-12,20L-18,32L-2,26Z', c, { sw: 2.5, op: 0.1 })
        + S(P.blob([[-24, -18], [-10, -40], [20, -46], [50, -36], [72, -18], [82, -2], [78, 12], [52, 20], [20, 26], [-10, 24], [-27, 6]]), c, { dx: 4, dy: 5, inner: F(P.ell(62, 12, 26, 13), lt) + F(P.ell(20, 30, 40, 10), lt) + stripes([[2, -44, 16], [18, -48, 16], [-12, -30, 14], [-14, -4, 14]]), hi: HL('M-6,-32Q8,-42 24,-40', 3, 0.25) })
        + S('M-4,-34Q-6,-58 10,-54Q18,-44 16,-32Z', c, { sw: 2.5, inner: F('M2,-36Q1,-50 9,-48Q13,-42 11,-34Z', '#b8785a') })
        + S('M66,10Q68,30 74,44Q78,28 77,9Z', shade(BONE, -0.15), { sw: 2.5, op: 0 })
        + S('M52,13Q54,36 62,52Q68,34 66,11Z', '#fbf6e6', { sw: 2.5, hi: HL('M57,18Q58,32 61,42', 2, 0.7) })
        + S('M76,-8Q86,-8 86,-1Q82,5 76,2Z', dk, { sw: 2.5, op: 0 }) + D('M52,12Q66,14 80,6', OUTLINE, 2.5)
        + eyeDot(44, -16, 3.8) + D('M32,-27L54,-18', OUTLINE, 3.5) + dot(58, 2, 1.3, dk) + dot(64, 4, 1.3, dk),
      front: { col: c, rt: 13, rb: 8, foot: 'paw', footCol: lt }, rear: { col: c, rt: 17, rb: 7.5, foot: 'paw', footCol: lt, inner: stripes([[-8, 6, 18], [4, 10, 18]]) },
      tail: S(tube([[4, 0], [-16, -8], [-30, -10]], [11, 9, 7]), c, { sw: 2.5, inner: D('M-10,-12v12M-20,-16v12', dk, 3) }),
    };
  },
  // ---- Arena lion
  rom_lion: () => {
    const c = '#dba95c', mane = '#8f4f24', md = '#6a3618', lt = '#f0dcae';
    const ring = (cx, cy, r0, r1, n, seed) => { const r = rng(seed), p = []; for (let i = 0; i < n * 2; i++) { const a = i / (n * 2) * Math.PI * 2, rr = i % 2 ? r1 * r.range(0.94, 1.06) : r0; p.push([cx + rr * Math.cos(a), cy + rr * Math.sin(a) * 0.98]); } return P.blob(p); };
    return {
      headScale: 0.9,
      body: body({
        pts: [[22, 66], [42, 44], [110, 42], [180, 36], [232, 32], [264, 56], [266, 100], [238, 126], [150, 118], [80, 124], [34, 114]], col: c, belly: lt, bellyY: 100, hl: 'M60,50Q110,42 170,42',
        inner: F(P.ell(236, 70, 40, 60), mane, 0.9) + D('M196,50q6,24 0,50', md, 2.5),
      }),
      head: S(ring(8, -8, 34, 45, 11, 'mane'), mane, { dx: 6, dy: 6, inner: D('M-18,-30q-6,10 -4,22M-4,-42q-4,8 -2,16M-22,4q0,10 6,18M0,22q6,6 14,6M24,-46q-2,6 0,10', md, 2.5) })
        + S('M8,-34Q4,-52 18,-52Q28,-46 26,-34Z', c, { sw: 2.5, inner: F('M13,-36Q11,-46 18,-46Q22,-42 21,-36Z', '#b8785a') })
        + S(P.blob([[2, -30], [30, -38], [56, -26], [72, -10], [78, 6], [70, 18], [48, 22], [22, 22], [4, 12], [-2, -10]]), c, { dx: 4, dy: 5, inner: F(P.ell(62, 12, 24, 13), lt), hi: HL('M10,-26Q22,-34 36,-30', 3, 0.25) })
        + S('M70,-8Q82,-8 82,0Q78,6 70,3Z', '#5a2a22', { sw: 2.5, op: 0 }) + D('M74,4Q72,12 62,12M74,6Q78,13 70,16', OUTLINE, 2.5)
        + S('M40,20Q48,34 58,20Z', mane, { sw: 2.5, op: 0 })
        + eyeDot(42, -12, 3.8) + D('M30,-23L52,-15', OUTLINE, 3.5) + dot(56, 4, 1.3, md) + dot(61, 7, 1.3, md),
      front: { col: c, rt: 13, rb: 8.5, foot: 'paw', footCol: lt }, rear: { col: c, rt: 17, rb: 8, foot: 'paw', footCol: lt },
      tail: S(tube([[4, 0], [-28, 10], [-60, 14], [-84, 4], [-96, -12]], [8, 7, 7, 6, 6]), c, { sw: 2.5 }) + S(P.blob([[-90, -8], [-102, -6], [-108, -22], [-98, -30], [-88, -20]]), mane, { sw: 2.5 }),
    };
  },
  // ---- Grizzly
  west_bear: () => {
    const c = '#7d5436', dk = '#553622', lt = '#c9a070';
    return {
      body: body({
        pts: [[20, 72], [36, 38], [96, 20], [170, 14], [228, 22], [264, 52], [268, 100], [242, 136], [150, 144], [64, 140], [22, 116]], col: c, hl: 'M60,38Q110,24 170,24',
        back: spikes(along([[150, 16], [226, 22]], 12), 7, c, 'bearhump'),
        inner: D('M70,56l5,10M100,44l5,10M130,60l5,10M160,42l5,10M190,58l5,10M90,96l5,10M140,100l5,10M190,96l5,10M224,70l5,10', dk, 2.5, 0.6) + F(P.ell(150, 150, 100, 22), dk, 0.3),
      }),
      head: S(P.ell(28, -42, 11, 11), dk, { sw: 2.5, op: 0 })
        + S('M-12,14L-26,20L-14,24L-18,34L-4,28Z', c, { sw: 2.5, op: 0.1 })
        + S(P.blob([[-26, -14], [-14, -40], [18, -47], [48, -38], [66, -22], [84, -8], [90, 6], [78, 20], [44, 26], [10, 28], [-18, 22], [-31, 4]]), c, { dx: 5, dy: 6, inner: F(P.blob([[52, -8], [78, -10], [94, 6], [78, 24], [50, 22]]), lt) + D('M-6,-22l5,9M12,-32l5,9M-10,2l5,9M14,4l5,9', dk, 2.5, 0.6), hi: HL('M-10,-34Q6,-44 24,-42', 3, 0.22) })
        + S(P.ell(0, -40, 11, 11), c, { sw: 2.5, inner: dot(1, -39, 5.5, '#a87058') })
        + S(P.ell(86, 1, 7, 6), '#2a1e1a', { sw: 2.5, op: 0, hi: HL('M83,-2h4', 1.5, 0.6) }) + D('M84,8Q78,16 64,14', OUTLINE, 2.5) + S('M66,13L69,20L72,13Z', '#fbf6e6', { sw: 1.5, op: 0 })
        + eyeDot(46, -16, 3.8) + D('M34,-27L56,-19', OUTLINE, 3.5),
      front: { col: c, rt: 17, rb: 11, foot: 'paw', footCol: dk }, rear: { col: c, rt: 21, rb: 11, foot: 'paw', footCol: dk },
      tail: S(P.ell(-6, 2, 12, 10), c, { sw: 2.5 }),
    };
  },
  // ---- Guard dog 'Princess': a bulldog with a studded collar and a bow
  six_dog: () => {
    const c = '#d9b48c', patch = '#8a5a3a', lt = '#f6efe2', pink = ERA.sixties.accent;
    const bow = (x, y, s = 1) => tr(S(`M0,0L${-11 * s},${-7 * s}L${-11 * s},${7 * s}ZM0,0L${11 * s},${-7 * s}L${11 * s},${7 * s}Z`, pink, { sw: 2.5, op: 0.15 }) + S(P.ell(0, 0, 3.6 * s, 3.6 * s), shade(pink, -0.2), { sw: 2, op: 0 }), x, y);
    return {
      body: body({
        pts: [[26, 66], [44, 46], [110, 44], [180, 40], [230, 36], [262, 58], [266, 100], [242, 132], [150, 124], [80, 128], [36, 116]], col: c, belly: lt, bellyY: 106, hl: 'M60,52Q110,46 170,44',
        inner: F(P.blob([[70, 30], [130, 34], [140, 70], [100, 84], [64, 66]]), patch) + F(P.ell(250, 100, 30, 40), lt),
      }),
      head: S('M-2,-34Q-12,-46 2,-52Q16,-48 14,-30Z', patch, { sw: 2.5 })
        + S(P.blob([[-22, -22], [-10, -40], [22, -44], [50, -38], [66, -22], [72, -4], [70, 16], [54, 28], [24, 30], [-6, 26], [-25, 8]]), c, { dx: 4, dy: 5, inner: F(P.blob([[24, -34], [52, -34], [58, -8], [36, 0], [22, -14]]), patch) + F(P.blob([[40, -2], [74, -8], [80, 20], [56, 34], [34, 24]]), lt), hi: HL('M-8,-32Q6,-42 20,-40', 3, 0.25) })
        + S('M40,6Q38,30 52,34Q64,32 62,12', lt, { sw: 2.5, op: 0.12 })
        + S(P.rr(52, 6, 24, 11, 5), lt, { sw: 2.5, op: 0 }) + S('M56,8L59,1L62,8Z', '#fff', { sw: 1.5, op: 0 }) + S('M67,8L70,1L73,8Z', '#fff', { sw: 1.5, op: 0 })
        + S(P.ell(71, -9, 7, 5.5), '#2a1e1a', { sw: 2.5, op: 0, hi: HL('M68,-11h4', 1.5, 0.6) })
        + D('M22,-38Q30,-34 38,-37M20,-31Q30,-28 40,-30', shade(c, -0.3), 2)
        + eyeDot(40, -18, 3.8) + D('M30,-28L50,-21', OUTLINE, 3.5)
        + S(tube([[-14, -30], [-8, -4], [-12, 26]], [10, 11, 10]), pink, { sw: 2.5, inner: [[-13, -20], [-9, -8], [-9, 6], [-11, 18]].map(q => dot(q[0], q[1], 2.4, PAL.gold)).join('') }) + bow(-17, -33, 1),
      front: { col: c, rt: 14, rb: 9.5, foot: 'paw', footCol: lt }, rear: { col: c, rt: 17, rb: 9, foot: 'paw', footCol: lt },
      tail: S(tube([[4, 0], [-10, -8], [-16, -20]], [10, 8, 6]), c, { sw: 2.5 }),
    };
  },
  // ---- K-9000: plated robot hound with an antenna tail
  fut_hound: () => {
    const c = '#44546a', lt = '#8d9db4', dk = '#2a3444', ec = ERA.future.b, cy = ERA.future.accent;
    const riv = pts => pts.map(q => dot(q[0], q[1], 2, dk)).join('');
    return {
      body: S(P.poly([[24, 60], [50, 40], [120, 38], [200, 34], [248, 40], [266, 66], [258, 102], [226, 120], [150, 110], [84, 118], [42, 116], [22, 92]]), c, {
        dx: 7, dy: 7, inner: F(P.poly([[90, 30], [190, 28], [200, 70], [150, 80], [84, 74]]), lt) + D(P.poly([[90, 30], [190, 28], [200, 70], [150, 80], [84, 74]]), OUTLINE, 2.5) + D('M60,40L70,116M222,36L214,120', OUTLINE, 2.5) + F(P.rr(100, 50, 84, 7, 3), cy) + D(P.rr(100, 50, 84, 7, 3), OUTLINE, 2) + riv([[98, 38], [182, 36], [44, 60], [40, 100], [240, 52], [244, 96]]) + F('M0,96L288,84L288,170L0,170Z', dk, 0.5),
        hi: HL('M56,46Q110,40 170,38', 3.5, 0.3),
      }) + glow(142, 53, 26, cy, 0.35),
      head: S('M-4,-28L-12,-60L10,-36Z', lt, { sw: 2.5 }) + S('M14,-34L12,-62L30,-36Z', lt, { sw: 2.5, op: 0.1 })
        + S(P.poly([[8, 16], [80, 12], [72, 28], [22, 34]]), lt, { sw: 2.5, inner: D('M24,18l5,7l5,-7l5,7l5,-7l5,7l5,-7l5,7l5,-7', OUTLINE, 2) })
        + S(P.poly([[-20, -24], [6, -38], [46, -34], [86, -10], [94, 6], [80, 16], [40, 20], [0, 24], [-22, 12]]), c, { dx: 4, dy: 5, inner: D('M6,-38L0,24M46,-34L50,20', OUTLINE, 2.5) + riv([[-12, -14], [-12, 6], [22, 12], [66, 8]]), hi: HL('M-8,-24Q10,-34 34,-32', 3, 0.3) })
        + S(P.poly([[26, -24], [50, -22], [78, -8], [74, -2], [28, -12]]), '#141a26', { sw: 2.5, op: 0 }) + glow(56, -12, 20, ec, 0.5) + F(P.poly([[36, -19], [50, -17], [70, -8], [68, -5], [36, -14]]), ec)
        + S(P.ell(90, 5, 5, 4.5), dk, { sw: 2.5, op: 0 })
        + S(P.ell(-4, -4, 13, 15), dk, { sw: 2.5, inner: D(P.ell(-4, -4, 7, 9), lt, 2.5) }),
      front: { col: c, rt: 12, rb: 7, foot: 'metal', inner: F(P.rr(-40, 34, 80, 9), lt) + D('M-40,34h80M-40,43h80', OUTLINE, 2) + dot(0, 0, 6, lt) + D(P.ell(0, 0, 6, 6), OUTLINE, 2) },
      rear: { col: c, rt: 15, rb: 6.5, foot: 'metal', inner: F(P.rr(-40, 40, 80, 9), lt) + D('M-40,40h80M-40,49h80', OUTLINE, 2) + dot(0, 2, 7, lt) + D(P.ell(0, 2, 7, 7), OUTLINE, 2) },
      tail: D('M2,0L-22,-10L-46,-20', OUTLINE, 9) + D('M2,0L-22,-10L-46,-20', lt, 4.5) + D('M-10,-9l4,8M-22,-14l4,8M-34,-19l4,8', OUTLINE, 2) + S(P.ell(0, 0, 8, 8), dk, { sw: 2.5 }) + glow(-50, -22, 16, cy, 0.6) + S(P.ell(-50, -22, 6, 6), cy, { sw: 2.5, op: 0 }) + dot(-52, -24, 1.8, '#fff', 0.8),
    };
  },
  // ---- Nile crocodile: long and low, short bent legs splayed, long ridged tail
  egy_croc: () => {
    const c = '#6f7a42', dk = '#4a522c', lt = '#cfc08a', tooth = '#f6f0de';
    const plates = (x0, x1, ys, w = 11, h = 9, op = 0.5) => { let d = ''; ys.forEach((y, k) => { for (let x = x0 + (k % 2) * 7; x < x1; x += 14) d += P.rr(x, y, w, h, 3); }); return D(d, dk, 1.6, op); };
    const crocLeg = (rear) => {
      const pts = rear ? [[0, -6], [10, 24], [16, 54], [6, 76], [-6, 94]] : [[0, -6], [-8, 28], [-14, 58], [-4, 80], [6, 94]];
      const w = rear ? [38, 32, 25, 19, 15] : [30, 26, 21, 17, 14];
      const toes = rear ? [[-16, 104], [-16, 94], [0, 88], [22, 91], [34, 98], [34, 104]] : [[-10, 104], [-10, 94], [6, 89], [22, 92], [31, 99], [31, 104]];
      return S(P.blob(toes), c, { sw: 2.5, op: 0.1, inner: D(rear ? 'M16,93l6,11M25,95l5,9' : 'M14,94l5,10M22,95l5,9', dk, 2) })
        + S(tube(pts, w), c, { dx: 4, dy: 2, inner: plates(-20, 20, rear ? [8, 22] : [6, 20], 9, 8, 0.45) + D(rear ? 'M-12,60q10,6 20,2M-10,74q8,4 16,0' : 'M-16,62q10,4 18,0M-12,76q8,4 14,0', dk, 1.8, 0.6), hi: HL(rear ? 'M-10,2Q-6,20 0,40' : 'M-8,2Q-12,20 -14,40', 2.5, 0.25) })
        + D(rear ? 'M29,103l3,1M33,99l2,-1' : 'M26,103l3,1M30,99l2,-1', '#e8e0c8', 1.6);
    };
    const toothRow = (x0, x1, y, up) => { let d = ''; for (let x = x0; x < x1; x += 8) d += up ? `M${x},${y}l3,-6l3,6Z` : `M${x},${y}l3,6l3,-6Z`; return S(d, tooth, { sw: 1.8, op: 0 }); };
    return {
      body: body({
        pts: [[4, 56], [40, 51], [90, 55], [150, 57], [210, 59], [252, 65], [277, 84], [282, 110], [270, 136], [230, 151], [150, 157], [90, 156], [50, 145], [24, 118], [6, 92]], col: c, belly: lt, bellyY: 136, hl: 'M40,58Q120,54 200,62',
        back: spikes(along([[12, 54], [90, 55], [150, 57], [210, 59], [256, 66]], 11), 8, dk, 'crocback'),
        inner: F('M0,40L288,40L288,74Q150,66 0,72Z', dk, 0.3) + plates(24, 266, [80, 96, 112], 11, 9, 0.4) + F(P.blob([[60, 84], [96, 78], [104, 104], [70, 112]]), dk, 0.25) + F(P.blob([[160, 86], [196, 80], [204, 108], [168, 114]]), dk, 0.25)
          + D('M70,146v10M90,148v10M110,149v10M130,150v10M150,150v10M170,149v10M190,147v10M210,144v10M230,139v10', shade(lt, -0.3), 1.8),
      }),
      head: S(P.blob([[-30, 26], [4, 32], [60, 34], [100, 33], [117, 30], [112, 40], [80, 45], [30, 47], [-6, 49], [-30, 42]]), lt, { sw: 3, dx: 3, dy: 3, inner: D('M0,40h60M-10,44h40', shade(lt, -0.3), 1.6, 0.7) })
        + toothRow(24, 110, 31, true)
        + S(P.blob([[-32, -2], [-16, -14], [2, -18], [20, -12], [40, -4], [70, 2], [98, 8], [114, 12], [121, 20], [117, 28], [96, 30], [60, 30], [20, 31], [-10, 32], [-32, 24]]), c, { dx: 4, dy: 5, inner: plates(-28, 30, [-2, 12], 10, 8, 0.45) + D('M40,10q20,2 40,10M48,20q20,0 40,4', dk, 1.6, 0.55), hi: HL('M-20,-8Q0,-16 22,-10', 3, 0.25) })
        + toothRow(30, 112, 29, false)
        + S(P.ell(110, 12, 6, 4.5), c, { sw: 2.5, op: 0 }) + dot(111, 11.5, 1.6, OUTLINE)
        + S(P.ell(6, -14, 11, 8), c, { sw: 2.5, op: 0.15 }) + S(P.ell(8, -15, 5.5, 4.8), '#d8c848', { sw: 2, op: 0 }) + F(P.rr(7, -19.5, 2.4, 9, 1.2), OUTLINE) + dot(6.5, -17, 1, '#fff', 0.8)
        + D('M-4,-23L18,-19', OUTLINE, 3.5) + D('M20,31Q14,36 8,32', OUTLINE, 2),
      front: crocLeg(false), rear: crocLeg(true),
      tail: spikes(along([[-106, 24], [-98, 19], [-80, 12], [-58, 7], [-34, 2], [-10, -1], [12, -3]], 9), 7, dk, 'croctail')
        + S(tube([[14, 16], [-10, 17], [-34, 19], [-58, 21], [-80, 23], [-98, 25], [-108, 26]], [38, 34, 28, 22, 16, 10, 4]), c, { sw: 3, dx: 3, dy: 3, inner: F('M-120,26L20,26L20,40L-120,40Z', lt, 0.8) + D('M-20,0l-3,30M-44,4l-3,26M-68,10l-3,20M-88,15l-2,14', dk, 4, 0.5) + plates(-100, 10, [8], 9, 7, 0.4), hi: HL('M8,4Q-30,8 -70,16', 2.5, 0.25) }),
    };
  },
};

// ================================================================ patrol drone (single sprite, 256x128)
function drone() {
  const c = '#44546a', lt = '#8d9db4', dk = '#2a3444', cy = ERA.future.accent, red = '#ff3a3a';
  const rotor = (x, y) => `<ellipse cx="${x}" cy="${y - 9}" rx="40" ry="6.5" fill="#cfe8f0" fill-opacity="0.45" stroke="${OUTLINE}" stroke-width="2" stroke-opacity="0.55"/>` + HL(`M${x - 28},${y - 10}h22`, 2, 0.6) + D(`M${x},${y - 9}v12`, OUTLINE, 7) + D(`M${x},${y - 9}v12`, lt, 3) + S(P.rr(x - 15, y, 30, 15, 6), dk, { sw: 3, hi: HL(`M${x - 9},${y + 4}h10`, 2, 0.35) }) + S(P.ell(x, y - 9, 4.5, 3.5), lt, { sw: 2, op: 0 });
  const o = [];
  // arms to the rotors (behind the hull), thruster glow underneath
  o.push(D('M78,56L52,40M178,56L204,40', OUTLINE, 11), D('M78,56L52,40M178,56L204,40', c, 5.5));
  o.push(rotor(50, 38), rotor(206, 38));
  o.push(glow(128, 104, 30, cy, 0.5));
  o.push(S(P.poly([[108, 88], [148, 88], [142, 102], [114, 102]]), dk, { sw: 3 }) + F(P.rr(116, 99, 24, 4, 2), cy));
  o.push(S(P.blob([[70, 66], [86, 42], [128, 34], [170, 40], [190, 62], [180, 84], [128, 94], [80, 86]]), c, { dx: 6, dy: 6, inner: F(P.blob([[92, 40], [128, 30], [164, 38], [170, 54], [128, 48], [90, 56]]), lt) + D(P.blob([[92, 40], [128, 30], [164, 38], [170, 54], [128, 48], [90, 56]]), OUTLINE, 2.5) + [78, 90, 102].map(x => F(P.poly([[x, 92], [x + 7, 70], [x + 13, 70], [x + 6, 92]]), '#e8b030')).join('') + D('M72,70h46', OUTLINE, 2), hi: HL('M98,42Q122,34 150,38', 3, 0.5) }));
  o.push(glow(154, 66, 34, red, 0.5), S(P.ell(154, 66, 19, 19), dk, { sw: 3 }), S(P.ell(154, 66, 12.5, 12.5), red, { sw: 2.5, op: 0.2 }), dot(150, 62, 4, '#fff', 0.85), dot(158, 70, 2, '#ffb0a0', 0.8));
  o.push(D('M112,36L104,16', OUTLINE, 5), D('M112,36L104,16', lt, 2), S(P.ell(104, 14, 4.5, 4.5), red, { sw: 2.5, op: 0 }));
  o.push(S(P.rr(64, 60, 12, 16, 3), dk, { sw: 2.5, op: 0 }) + F(P.rr(62, 64, 5, 8, 2), cy));
  return L.svg(256, 128, o);
}

module.exports = { BEASTS, sheet, drone, leg, body, tube };
