// Background layers for medieval, prehistoric and roman. Each builder returns
// { far, mid, near } as finished SVG strings (2048x768, seamless in x, transparent sky).
const K = require('./env_bg_kit.cjs');
const { W, H, Y, ridge, under, jagged, cren, frond, layer, P, R, S, T, n, rng, mix } = K;
const { circle, ellipse } = K.L;
const C = (x, y, r, fill, o = {}) => circle(x, y, r, { fill, ...o });
const E = (x, y, rx, ry, fill, o = {}) => ellipse(x, y, rx, ry, { fill, ...o });

// =============================================================== shared pieces
/** Castle on local axes: about 300 wide, 175 tall, origin at base centre. */
function castle(c, d, l) {
  const tower = (x, w, h, roof) => {
    let t = R(x - w / 2, -h, w, h + 2, c) + R(x + w / 2 - w * 0.3, -h, w * 0.3, h, d, { opacity: 0.3 });
    t += roof ? P(`M${x - w / 2 - 5},${-h} L${x},${-h - roof} L${x + w / 2 + 5},${-h}Z`, d) : cren(x - w / 2 - 3, -h, w + 6, 8, 6, 9, c);
    return t + R(x - 2, -h + 14, 4, 11, d);
  };
  let s = R(-130, -62, 260, 64, c) + cren(-130, -62, 262, 10, 8, 9, c);
  s += tower(62, 50, 132, 0) + tower(-128, 34, 98, 36) + tower(128, 34, 88, 30) + tower(-46, 28, 118, 40);
  s += R(-130, -62, 60, 62, l, { opacity: 0.25 });
  s += P('M-12,2 L-12,-22 Q0,-38 12,-22 L12,2Z', d);
  s += S('M62,-141 L62,-172', d, 2) + P('M62,-172 L84,-166 L62,-159Z', d);
  for (const [x, y] of [[50, -100], [74, -100], [50, -70], [74, -70], [-46, -80], [-128, -60]]) s += R(x - 2, y, 4, 9, d);
  return s;
}
function cottage(w, h, c, roof, d, gable, rnd) {
  const rh = w * (gable ? 0.55 : 0.42);
  let s = R(-w / 2, -h, w, h + 44, c);
  s += gable ? P(`M${-w / 2 - 7},${-h + 2} L0,${-h - rh} L${w / 2 + 7},${-h + 2}Z`, roof)
    : P(`M${-w / 2 - 7},${-h + 2} L${-w / 2 + 12},${-h - rh} L${w / 2 - 12},${-h - rh} L${w / 2 + 7},${-h + 2}Z`, roof);
  const cx = (gable ? 0.22 : 0.28) * w * (rnd.chance(0.5) ? 1 : -1);
  s = R(cx - 5, -h - rh * 0.95 - 8, 10, rh * 0.8, c) + s;
  s += R(-w * 0.3, -h * 0.72, 9, 11, d) + R(w * 0.14, -h * 0.72, 9, 11, d) + R(-5, -h * 0.5, 11, h * 0.5 + 4, d, { opacity: 0.8 });
  return s;
}
/** Canopy mass: overlapping discs standing on a ridge, with a few lit crescents. */
function forest(seed, fn, x0, x1, c, l, lift, rmin, rmax, litP = 0.4) {
  const r = rng(seed); let s = '', hi = '';
  for (let x = x0; x <= x1; x += r.range(rmin * 0.7, rmin * 1.2)) {
    const rad = r.range(rmin, rmax), cy = Y(fn(x) + lift + r.range(-14, 22));
    s += C(x, cy, rad, c) + R(x - rad * 0.75, cy, rad * 1.5, H - cy + 2, c);
    if (l && r.chance(litP)) hi += E(x - rad * 0.22, cy - rad * 0.3, rad * 0.62, rad * 0.5, l, { opacity: 0.45 });
  }
  return s + hi;
}
const lens = (h, w, fill, o = {}) => P(`M0,2 Q${-w},${-h * 0.45} 0,${-h} Q${w},${-h * 0.45} 0,2Z`, fill, o);
const tufts = (seed, fn, c, step = 26, hgt = 14) => {
  const r = rng(seed); let s = '';
  for (let x = 0; x < W; x += r.range(step * 0.6, step * 1.4)) { const y = Y(fn(x)) + 2, k = r.range(0.7, 1.4) * hgt; s += P(`M${n(x - 6)},${n(y)} L${n(x - 9)},${n(y - k * 0.7)} L${n(x - 2)},${n(y - 2)} L${n(x)},${n(y - k)} L${n(x + 3)},${n(y - 2)} L${n(x + 8)},${n(y - k * 0.6)} L${n(x + 6)},${n(y)}Z`, c); }
  return s;
};

// =============================================================== MEDIEVAL
function medieval(era) {
  const hz = era.haze;
  // ---- far: rolling hills, castle on a crag
  const fA = '#a9c0cf', fB = '#97b2c4', fC = '#86a3b8', fL = '#bdd0db';
  const back = ridge('medfarA', 168, 46, [1, 2, 3]), front = ridge('medfarB', 116, 36, [2, 3, 5]);
  let far = under(back, fA);
  const r0 = rng('medfar');
  for (let i = 0; i < 9; i++) { const x = r0.range(0, W); far += E(x, Y(back(x) - 18), r0.range(60, 120), 7, fL, { opacity: 0.35 }); }
  far += T(430, Y(back(430) - 4), R(-9, -44, 18, 46, fC) + cren(-12, -44, 24, 6, 4, 6, fC) + R(-2, -34, 4, 8, fA), 1);
  const crag = P('M-215,20 L-160,-38 L-124,-52 L-98,-100 L-70,-112 L-55,-150 L62,-150 L80,-118 L108,-106 L128,-58 L166,-42 L215,20Z', fC)
    + P('M-160,-38 L-124,-52 L-98,-100 L-70,-112 L-55,-150 L-22,-150 L-48,-96 L-84,-66 L-110,-20Z', fL, { opacity: 0.45 })
    + S('M20,-148 L34,-96 L22,-60 M80,-118 L64,-80', fB, 2.5, { opacity: 0.7 });
  far += T(1400, Y(back(1400) - 26), crag + T(4, -148, castle(fC, '#7896ac', fL), 0.66));
  far += under(front, fB);
  for (let i = 0; i < 26; i++) { const x = r0.range(0, W), rr = r0.range(7, 13); far += C(x, Y(front(x) + rr * 0.3), rr, fC, { opacity: 0.85 }) + C(x + rr * 1.2, Y(front(x + rr) + rr * 0.1), rr * 0.75, fC, { opacity: 0.85 }); }
  for (let i = 0; i < 7; i++) { const x = r0.range(0, W); far += S(`M${n(x)},${n(Y(front(x) - 10))} q60,22 150,26`, fC, 2, { opacity: 0.45 }); }

  // ---- mid: forest line, village, church, windmill
  const mC = '#6a9a86', mB = '#7eab98', mD = '#527f6c', mL = '#93bca6', mRoof = '#8fae98', mWall = '#79a691';
  const g = ridge('medmid', 150, 26, [1, 2, 4]);
  const rm = rng('medmid2');
  let mid = forest('mf0', g, -40, 540, mB, null, 78, 28, 44) + forest('mf1', g, 1030, 1540, mB, null, 74, 28, 44) + forest('mf2', g, 1840, 2100, mB, null, 76, 28, 44);
  for (const [x, hh] of [[70, 150], [215, 170], [330, 140], [1120, 160], [1290, 175], [1440, 150], [1930, 165], [2010, 145]]) {
    const y = Y(g(x) + 60); mid += P(`M${x - 26},${y} L${x - 10},${y - hh * 0.4} L${x - 19},${y - hh * 0.4} L${x - 6},${y - hh * 0.72} L${x - 12},${y - hh * 0.72} L${x},${y - hh} L${x + 12},${y - hh * 0.72} L${x + 6},${y - hh * 0.72} L${x + 19},${y - hh * 0.4} L${x + 10},${y - hh * 0.4} L${x + 26},${y}Z`, mB);
  }
  // windmill hill behind the front forest
  mid += E(1690, Y(g(1690) - 10), 250, 78, mC);
  const sail = a => T(0, -112, S('M0,0 L0,-84', mD, 4) + R(3, -84, 17, 62, mD, { opacity: 0.85 }) + S('M3,-68 h17 M3,-52 h17 M3,-38 h17', mC, 1.5), 1, false, a);
  mid += T(1690, Y(g(1690) + 62), P('M-30,6 L-21,-108 Q0,-134 21,-108 L30,6Z', mWall) + P('M6,-118 L21,-108 L30,6 L12,6Z', mD, { opacity: 0.3 }) + R(-6, -22, 12, 28, mD) + R(-4, -78, 8, 10, mD)
    + sail(24) + sail(114) + sail(204) + sail(294) + C(0, -112, 5, mD));
  mid += under(g, mC);
  mid += forest('mf3', g, -30, 500, mC, mL, 40, 24, 38) + forest('mf4', g, 1060, 1500, mC, mL, 38, 24, 38) + forest('mf5', g, 1850, 2090, mC, mL, 40, 24, 38);
  for (let i = 0; i < 40; i++) { const x = rm.pick([[0, 500], [1060, 1500], [1850, 2048]]); const xx = rm.range(x[0], x[1]); mid += R(xx, Y(g(xx) + 30), rm.range(4, 7), rm.range(20, 34), mD, { opacity: 0.55 }, 2); }
  // patchwork fields on the open ground
  for (const [x, w] of [[600, 150], [860, 190], [1600, 170], [1790, 120]]) mid += E(x, Y(g(x) - 34), w, 16, mL, { opacity: 0.3 }) + S(`M${x - w},${n(Y(g(x) - 20))} q${w},-14 ${w * 2},0`, mD, 2.5, { opacity: 0.4 });
  // village
  const house = (x, w, h, gable, lift = 0) => T(x, Y(g(x) + lift), cottage(w, h, mWall, mRoof, mD, gable, rm));
  mid += house(640, 84, 50, true, 30) + house(930, 96, 52, false, 30) + house(730, 70, 46, false, 34);
  const church = R(-96, -70, 130, 76, mWall) + P('M-104,-68 L-88,-112 L30,-112 L40,-68Z', mRoof)
    + R(34, -130, 52, 136, mWall) + R(70, -130, 16, 132, mD, { opacity: 0.25 }) + P('M28,-128 L60,-246 L92,-128Z', mRoof) + P('M60,-246 L92,-128 L74,-128Z', mD, { opacity: 0.3 })
    + S('M60,-262 V-244 M53,-255 H67', mD, 3)
    + [-74, -44, -14].map(x => P(`M${x - 6},-22 V-46 Q${x},-58 ${x + 6},-46 V-22Z`, mD)).join('') + P('M53,-92 V-108 Q60,-118 67,-108 V-92Z', mD) + P('M52,2 V-26 Q60,-38 68,-26 V2Z', mD);
  mid += T(800, Y(g(800) + 6), church);
  mid += house(585, 104, 56, false, 2) + house(700, 76, 60, true, 0) + house(905, 110, 54, false, 0) + house(1000, 70, 58, true, 2);
  for (const x of [545, 655, 965, 1045]) mid += C(x, Y(g(x) + 22), 22, mC) + C(x + 16, Y(g(x) + 10), 16, mC) + E(x - 5, Y(g(x) + 30), 12, 9, mL, { opacity: 0.4 });

  // ---- near: hedgerows, fences, haystacks, standing stones
  const nC = '#2f5540', nD = '#21402f', nL = '#477052', nHay = '#566b3e', nHayL = '#748a4c', nStone = '#3d5a50', nStoneL = '#58786a';
  const ng = ridge('mednear', 62, 15, [1, 3, 4]);
  const rn = rng('mednear2');
  let near = '';
  // big oak behind the hedge
  near += T(250, Y(ng(250)), P('M-22,6 Q-12,-60 -18,-120 L-60,-170 L-48,-178 L-8,-140 L-4,-200 L10,-200 L12,-136 L52,-180 L62,-170 L20,-112 Q14,-50 26,6Z', nD)
    + [[-70, -200, 62], [-10, -250, 70], [62, -214, 60], [0, -196, 58], [-112, -160, 40], [108, -168, 42]].map(([x, y, r]) => C(x, y, r, nC)).join('')
    + [[-84, -222, 34, 24], [-24, -278, 40, 26], [50, -236, 30, 20]].map(([x, y, a, b]) => E(x, y, a, b, nL, { opacity: 0.5 })).join(''));
  near += forest('nh0', ng, -30, 400, nC, nL, 34, 26, 44, 0.5) + forest('nh1', ng, 1190, 1500, nC, nL, 30, 24, 40, 0.5);
  // standing stones
  const stone = (w, h, lean) => T(0, 0, P(`M${-w / 2},6 L${-w / 2 + 4},${-h * 0.8} Q${-w * 0.3},${-h} 0,${-h} Q${w * 0.42},${-h * 0.98} ${w / 2},${-h * 0.76} L${w / 2 + 3},6Z`, nStone)
    + P(`M${-w / 2},6 L${-w / 2 + 4},${-h * 0.8} Q${-w * 0.3},${-h} 0,${-h} L${-w * 0.12},${-h * 0.5} L${-w * 0.2},6Z`, nStoneL, { opacity: 0.6 }) + S(`M${w * 0.1},${-h * 0.7} l-6,${h * 0.2} l8,${h * 0.14}`, nD, 2, { opacity: 0.5 }), 1, false, lean);
  for (const [x, w, h, a] of [[1580, 44, 150, -3], [1668, 52, 188, 2], [1900, 40, 120, 5], [1968, 46, 164, -2]]) near += T(x, Y(ng(x)) + 4, stone(w, h, a));
  near += T(1746, Y(ng(1746)) + 4, stone(40, 150, 0)) + T(1830, Y(ng(1830)) + 4, stone(42, 150, 0)) + T(1788, Y(ng(1788) + 148), R(-74, -30, 148, 32, nStone, {}, 6) + R(-74, -30, 148, 10, nStoneL, { opacity: 0.6 }, 5));
  near += under(ng, nC);
  // fence run with a gate
  let rails = '';
  for (const off of [50, 28]) { let d = ''; for (let x = 440; x <= 860; x += 60) d += (d ? ' L' : 'M') + `${x},${n(Y(ng(x) + off + rn.range(-3, 3)))}`; rails += S(d, nD, 6); }
  near += rails;
  for (let x = 440; x <= 860; x += 60) near += T(x, Y(ng(x)), P('M-5,6 L-5,-64 L0,-70 L5,-64 L5,6Z', nD), 1, false, rn.range(-4, 4));
  near += T(912, Y(ng(912)), R(-52, -78, 9, 84, nD) + R(43, -78, 9, 84, nD) + S('M-46,-62 H46 M-46,-22 H46 M-44,-22 L44,-62', nD, 6) + C(-48, -82, 7, nD));
  // crow on a post
  near += T(620, Y(ng(620) + 70), P('M-12,0 Q-10,-14 2,-14 Q8,-22 14,-16 L22,-14 L14,-11 Q12,0 0,2 L-22,6Z', nD));
  // haystacks
  const hay = s => T(0, 0, P('M-58,6 Q-66,-58 -20,-92 Q0,-104 20,-92 Q66,-58 58,6Z', nHay) + P('M-58,6 Q-66,-58 -20,-92 Q0,-104 8,-98 Q-34,-56 -30,6Z', nHayL, { opacity: 0.55 })
    + S('M-8,-96 L-4,-122 M10,-70 l8,40 M-30,-52 l-8,34 M32,-48 l10,36', nD, 2.5, { opacity: 0.55 }), s);
  near += T(1030, Y(ng(1030)), hay(1)) + T(1126, Y(ng(1126)), hay(0.74));
  // reeds and tufts
  for (let i = 0; i < 16; i++) { const x = 1880 + rn.range(0, 150), hh = rn.range(50, 110); near += S(`M${n(x)},${n(Y(ng(x)))} q${n(rn.range(-6, 6))},${n(-hh * 0.5)} ${n(rn.range(-12, 12))},${n(-hh)}`, nD, 3); }
  near += tufts('medtuft', ng, nC, 24, 16) + tufts('medtuft2', ng, nL, 90, 12);

  return {
    far: layer({ body: far, haze: hz, hazeFrom: 0.76, hazeMax: 0.6 }),
    mid: layer({ body: mid, haze: hz, hazeFrom: 0.72, hazeMax: 0.55 }),
    near: layer({ body: near, haze: hz, hazeFrom: 0.86, hazeMax: 0.22 }),
  };
}

// =============================================================== PREHISTORIC
function prehistoric(era) {
  const hz = era.haze;
  // ---- far: volcanoes and jagged ranges
  const fA = '#d99f8c', fB = '#c7857f', fC = '#b97878', fL = '#ebc0a2';
  let far = jagged('prefarA', 80, 120, 7, fA, fL, 0.35).svg, glow = '';
  const volcano = (w, h, cw) => P(`M${-w / 2},8 Q${-w * 0.17},${-h * 0.5} ${-cw / 2},${-h} L${-cw * 0.2},${-h + 9} L${cw * 0.15},${-h + 5} L${cw / 2},${-h - 2} Q${w * 0.17},${-h * 0.5} ${w / 2},8Z`, fB)
    + P(`M${-w / 2},8 Q${-w * 0.17},${-h * 0.5} ${-cw / 2},${-h} L${-cw * 0.2},${-h + 9} Q${-w * 0.08},${-h * 0.45} ${-w * 0.16},8Z`, fL, { opacity: 0.32 })
    + S(`M${cw * 0.3},${-h + 12} Q${w * 0.1},${-h * 0.5} ${w * 0.22},${-h * 0.18} M${-cw * 0.05},${-h + 20} Q${-w * 0.01},${-h * 0.6} ${w * 0.05},${-h * 0.3}`, fC, 2.5, { opacity: 0.55 });
  // smoke plume first so the cone overlaps its root
  far += [[0, -262, 24], [14, -300, 32], [44, -344, 42], [92, -380, 50], [156, -402, 46], [222, -412, 38], [282, -410, 28], [330, -404, 18]].map(([x, y, r]) => C(640 + x, H + y, r, '#f6dcc4', { opacity: 0.5 })).join('');
  far += T(640, H, volcano(780, 262, 74)) + T(1500, H, volcano(540, 196, 54)) + T(1985, H, volcano(430, 150, 44));
  glow += E(640, Y(258), 30, 6, '#ffb45c') + S(`M648,${Y(250)} Q676,${Y(190)} 700,${Y(150)} Q716,${Y(120)} 706,${Y(96)}`, '#ff9a52', 4) + S(`M626,${Y(248)} Q612,${Y(210)} 596,${Y(186)}`, '#ff9a52', 3);
  far += jagged('prefarB', 44, 72, 10, fC, fL, 0.2).svg;

  // ---- mid: tree ferns, cycads, rock arches, skeleton ridge
  const mC = '#96525f', mD = '#7a3f50', mL = '#b56e74', mP = '#8a5a55', mPl = '#a37262', mBone = '#f2d2b4';
  const g = ridge('premid', 132, 30, [1, 2, 3]);
  const rm = rng('premid2');
  const treeFern = (h, lean, col, seed) => {
    const r = rng(seed); let s = S(`M0,6 Q${lean * 0.3},${-h * 0.5} ${lean},${-h}`, col, 11);
    for (let i = 0; i < 9; i++) { const a = (-172 + i * 20.5 + r.range(-5, 5)) * Math.PI / 180, len = r.range(74, 104), ex = Math.cos(a) * len, ey = Math.sin(a) * len * 0.55 + 22; s += frond(`M${lean},${-h} Q${n(lean + ex * 0.55)},${n(-h + Math.sin(a) * len * 0.9 - 8)} ${n(lean + ex)},${n(-h + ey)}`, col, 17, '4 4'); }
    return s + C(lean, -h, 9, col);
  };
  const cycad = (col, col2, seed) => {
    const r = rng(seed); let s = '';
    for (let i = 0; i < 11; i++) { const a = (-168 + i * 15.6 + r.range(-4, 4)) * Math.PI / 180, len = r.range(92, 120); s += frond(`M0,-58 Q${n(Math.cos(a) * len * 0.5)},${n(-58 + Math.sin(a) * len * 0.62)} ${n(Math.cos(a) * len)},${n(-58 + Math.sin(a) * len * 0.8 + 16)}`, col, 15, '3.5 3.5'); }
    return s + P('M-24,6 Q-32,-34 -18,-64 L18,-64 Q32,-34 24,6Z', col) + S('M-22,-14 L22,-30 M-24,-34 L20,-50 M-22,-28 L22,-12 M-20,-50 L22,-34', col2, 2, { opacity: 0.6 });
  };
  let mid = '';
  // back rocks: hoodoo stack and the arch
  mid += T(262, Y(g(262)), P('M-70,10 L-62,-70 L-40,-96 L-44,-150 L-30,-176 L-34,-214 L-14,-236 L14,-232 L30,-204 L24,-170 L40,-146 L34,-98 L58,-66 L72,10Z', mC)
    + P('M-62,-70 L-40,-96 L-44,-150 L-30,-176 L-34,-214 L-14,-236 L-2,-234 L-14,-170 L-22,-96 L-34,10 L-70,10Z', mL, { opacity: 0.4 }) + S('M-40,-96 L34,-98 M-30,-176 L24,-170 M-44,-150 L40,-146', mD, 2.5, { opacity: 0.5 }));
  mid += T(1490, Y(g(1490)) + 6, K.L.pathD('M-236,14 L-222,-140 L-186,-226 L-124,-262 L-46,-250 L36,-270 L118,-254 L186,-212 L224,-118 L244,14Z M-118,14 L-114,-84 Q-98,-170 -18,-180 Q70,-176 94,-96 L104,14Z', { fill: mC, fillRule: 'evenodd' })
    + P('M-222,-140 L-186,-226 L-124,-262 L-46,-250 L-70,-214 L-150,-190 L-190,-60 L-236,14Z', mL, { opacity: 0.4 })
    + S('M-186,-226 L-60,-214 L20,-232 L118,-254 M-114,-84 Q-98,-170 -18,-180', mD, 2.5, { opacity: 0.45 }) + S('M150,-170 L170,-90 L160,-30 M200,-120 L214,-40', mD, 2.5, { opacity: 0.45 }));
  mid += T(120, Y(g(120)), treeFern(214, 16, mP, 'tf1'));
  mid += T(1010, Y(g(1010)), treeFern(190, -14, mP, 'tf2')) + T(1795, Y(g(1795)), treeFern(226, 12, mP, 'tf3')) + T(1955, Y(g(1955)), treeFern(170, -10, mP, 'tf4')) + T(430, Y(g(430)), treeFern(168, 8, mP, 'tf5'));
  // skeleton hill
  mid += E(900, Y(g(900) - 16), 300, 86, mC);
  mid += under(g, mC);
  const hill = x => g(900) - 16 + 86 * Math.sqrt(Math.max(0, 1 - ((x - 900) / 300) ** 2));
  let sk = '', sp = '';
  for (let x = 690; x <= 1090; x += 10) sp += (sp ? ' L' : 'M') + `${x},${n(Y(Math.max(hill(x), g(x)) + 44 + 14 * Math.sin((x - 690) / 400 * Math.PI)))}`;
  sk += S(sp, mBone, 8);
  for (let x = 760; x <= 1010; x += 30) { const top = Y(Math.max(hill(x), g(x)) + 44 + 14 * Math.sin((x - 690) / 400 * Math.PI)), len = 64 - Math.abs(x - 890) * 0.2; sk += S(`M${x},${n(top)} q-26,${n(len * 0.5)} -8,${n(len)}`, mBone, 5.5) + R(x - 4, top - 12, 8, 12, mBone, {}, 3); }
  for (let x = 1030; x <= 1090; x += 20) sk += R(x - 3, Y(hill(x) + 60) - 4, 6, 9, mBone, {}, 3);
  const skTop = Y(Math.max(hill(690), g(690)) + 44);
  sk += P(`M690,${n(skTop - 8)} q-34,-26 -74,-8 q-30,12 -52,40 l44,2 l8,-10 l10,10 l40,-6 q16,-8 24,-20Z`, mBone) + C(640, skTop - 6, 6, mC) + S(`M572,${n(skTop + 34)} q50,16 98,-6`, mBone, 6);
  sk += S(`M1090,${n(Y(hill(1090) + 44))} q60,10 110,50`, mBone, 6);
  mid += sk;
  for (const [x, s2] of [[560, 1], [1262, 0.9], [1340, 0.7], [20, 0.8], [1660, 0.85]]) mid += T(x, Y(g(x)), cycad(mP, mD, 'cy' + x), s2);
  for (let i = 0; i < 30; i++) { const x = rm.range(0, W), y = Y(g(x)) + 4, c2 = i % 3 ? mP : mPl; for (const k of [-1, 0, 1]) mid += S(`M${n(x)},${n(y)} q${n(k * 14 + rm.range(-6, 6))},${n(-rm.range(22, 40))} ${n(k * 34 + rm.range(-8, 8))},${n(-rm.range(12, 34))}`, c2, 5); }
  for (const x of [330, 760, 1180, 1700, 1900]) mid += E(x, Y(g(x) - 40), rm.range(60, 110), 10, mL, { opacity: 0.25 });

  // ---- near: boulders, fern fronds, bones
  const nC = '#4a2333', nD = '#35161f', nL = '#6c3c49', nP = '#4c3a2c', nPl = '#66532f', nBone = '#b58c7a', nBoneL = '#d2ab92';
  const ng = ridge('prenear', 58, 13, [1, 2, 5]);
  const rn = rng('prenear2');
  const boulder = (w, h, seed) => {
    const r = rng(seed), pts = [], N = 9;
    for (let i = 0; i <= N; i++) { const a = Math.PI * (1 - i / N), k = r.range(0.86, 1.06); pts.push([Math.cos(a) * w / 2 * k, -Math.sin(a) * h * k - (i === 0 || i === N ? -8 : 0)]); }
    const lit = pts.slice(0, 5).concat([[pts[4][0] - w * 0.16, -h * 0.45], [-w * 0.2, 8]]);
    return P(K.L.blob(pts.concat([[w * 0.3, 14], [-w * 0.3, 14]])), nC) + P('M' + lit.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z', nL, { opacity: 0.5 }) + S(`M${n(w * 0.12)},${n(-h * 0.8)} l${n(w * 0.08)},${n(h * 0.3)} l${n(-w * 0.06)},${n(h * 0.24)}`, nD, 2.5, { opacity: 0.7 });
  };
  const fernClump = (seed, len, col, k = 7) => { const r = rng(seed); let s = ''; for (let i = 0; i < k; i++) { const a = (-160 + i * 140 / (k - 1) + r.range(-6, 6)) * Math.PI / 180, l2 = len * r.range(0.7, 1.05); s += frond(`M0,6 Q${n(Math.cos(a) * l2 * 0.5)},${n(Math.sin(a) * l2 * 1.1)} ${n(Math.cos(a) * l2)},${n(Math.sin(a) * l2 * 0.72 + 10)}`, col, 26, '5.5 5.5', 3.5); } return s; };
  let near = '';
  // spire rocks
  near += T(1520, Y(ng(1520)) + 6, P('M-90,8 L-70,-90 L-52,-110 L-40,-214 L-24,-250 L-8,-208 L4,-130 L26,-170 L40,-150 L52,-70 L88,8Z', nC) + P('M-70,-90 L-52,-110 L-40,-214 L-24,-250 L-20,-150 L-34,-60 L-56,8 L-90,8Z', nL, { opacity: 0.5 }) + S('M4,-130 L-6,-60 L6,-20', nD, 2.5, { opacity: 0.7 }));
  // giant ribs
  for (const [x, hh, bend] of [[876, 150, 44], [936, 200, 58], [1000, 232, 66], [1066, 214, 62], [1128, 166, 50]]) near += S(`M${x},${n(Y(ng(x)) + 6)} C${x - 14},${n(Y(ng(x) + hh * 0.6))} ${x + bend * 0.2},${n(Y(ng(x) + hh))} ${x + bend * 1.5},${n(Y(ng(x) + hh * 0.86))}`, nBone, 15) + S(`M${x - 3},${n(Y(ng(x)) - 6)} C${x - 17},${n(Y(ng(x) + hh * 0.6))} ${x + bend * 0.2 - 3},${n(Y(ng(x) + hh) + 4)} ${x + bend * 1.2},${n(Y(ng(x) + hh * 0.9))}`, nBoneL, 3.5, { opacity: 0.7 });
  near += T(1340, Y(ng(1340)) + 4, P('M-96,6 Q-110,-50 -70,-84 L-96,-150 L-52,-104 Q-20,-120 10,-96 L52,-132 L36,-80 Q84,-66 108,-30 L60,-22 L70,6Z', nBone) + P('M-70,-84 L-96,-150 L-52,-104 Q-20,-120 10,-96 L-10,-70 Q-50,-78 -74,-40Z', nBoneL, { opacity: 0.55 }) + C(-8, -52, 13, nC) + S('M44,-24 l4,14 M24,-20 l2,12', nC, 3));
  near += T(170, Y(ng(170)), boulder(230, 130, 'b1')) + T(330, Y(ng(330)), boulder(130, 76, 'b2')) + T(690, Y(ng(690)), boulder(170, 104, 'b3')) + T(1800, Y(ng(1800)), boulder(210, 150, 'b4')) + T(1938, Y(ng(1938)), boulder(120, 80, 'b5'));
  near += under(ng, nC);
  for (const [x, len, col] of [[60, 150, nP], [440, 190, nP], [560, 130, nPl], [790, 150, nP], [1206, 96, nPl], [1470, 170, nP], [1650, 190, nP], [1700, 120, nPl], [2010, 160, nP]]) near += T(x, Y(ng(x)), fernClump('fc' + x, len, col));
  for (let i = 0; i < 9; i++) { const x = 1560 + i * 9 + rn.range(-3, 3) + (i > 4 ? 380 : 0), hh = rn.range(90, 170); let s = S(`M${n(x)},${n(Y(ng(x)))} v${n(-hh)}`, nP, 4); for (let k = 20; k < hh; k += 20) s += S(`M${n(x - 9)},${n(Y(ng(x) + k + 7))} L${n(x)},${n(Y(ng(x) + k))} L${n(x + 9)},${n(Y(ng(x) + k + 7))}`, nP, 2.5); near += s; }
  near += tufts('pretuft', ng, nC, 30, 13);

  return {
    far: layer({ body: far, glow, haze: hz, hazeFrom: 0.76, hazeMax: 0.6, blur: 5 }),
    mid: layer({ body: mid, haze: hz, hazeFrom: 0.68, hazeMax: 0.55 }),
    near: layer({ body: near, haze: hz, hazeFrom: 0.86, hazeMax: 0.2 }),
  };
}

// =============================================================== ROMAN
function roman(era) {
  const hz = era.haze;
  // ---- far: hills with cypress lines, distant aqueduct
  const fA = '#a9bdcb', fB = '#96aec0', fC = '#819bb1', fL = '#c3d2dc';
  const back = ridge('romfarA', 146, 40, [1, 2, 3]), front = ridge('romfarB', 92, 32, [1, 2, 4]);
  const r0 = rng('romfar');
  let far = under(back, fA);
  for (let i = 0; i < 8; i++) { const x = r0.range(0, W); far += E(x, Y(back(x) - 20), r0.range(70, 130), 7, fL, { opacity: 0.4 }); }
  // aqueduct: two tiers of arches cut out of one silhouette
  let aq = `M820,${Y(232)} H1564 V${H} H820Z`;
  for (let x = 832; x + 56 <= 1560; x += 73) aq += ` M${x},${Y(60)} V${Y(142)} A28,28 0 0 1 ${x + 56},${Y(142)} V${Y(60)}Z`;
  for (let x = 826; x + 24 <= 1562; x += 36.5) aq += ` M${n(x)},${Y(184)} V${Y(206)} A12,12 0 0 1 ${n(x + 24)},${Y(206)} V${Y(184)}Z`;
  far += K.L.pathD(aq, { fill: fB, fillRule: 'evenodd' }) + R(820, Y(232), 744, 5, fL, { opacity: 0.6 }) + R(820, Y(178), 744, 4, fC, { opacity: 0.5 });
  far += E(790, Y(96), 210, 150, fA) + E(1600, Y(90), 220, 156, fA) + E(740, Y(210), 90, 10, fL, { opacity: 0.4 });
  // hilltop temple
  far += T(330, Y(back(330) - 4), R(-40, -8, 80, 10, fC) + [-32, -19, -6, 7, 20, 32].map(x => R(x - 3, -40, 6, 34, fC)).join('') + R(-38, -46, 76, 7, fC) + P('M-42,-46 L0,-66 L42,-46Z', fC));
  const cyp = (x, fn, hh, col) => T(x, Y(fn(x)) + 2, lens(hh, hh * 0.2, col));
  for (const [x0, k] of [[200, 5], [460, 6], [1700, 7], [1900, 4]]) for (let i = 0; i < k; i++) far += cyp(x0 + i * 19 + r0.range(-4, 4), back, r0.range(30, 48), fC);
  far += [690, 712, 738, 1560, 1586, 1640, 1662].map(x => T(x, Y(232 + (x < 1000 ? 4 : 2)), lens(r0.range(34, 50), 8, fC))).join('');
  far += under(front, fB);
  for (const [x0, k] of [[60, 8], [600, 5], [1020, 9], [1380, 6], [1790, 5]]) for (let i = 0; i < k; i++) far += cyp(x0 + i * 22 + r0.range(-5, 5), front, r0.range(34, 58), fC);
  for (let i = 0; i < 12; i++) { const x = r0.range(0, W); far += R(x, Y(front(x) - 2) - 12, r0.range(16, 30), 14, fL, { opacity: 0.7 }) + P(`M${n(x - 3)},${n(Y(front(x) - 2) - 12)} l${n(12)},-7 h10 l12,7Z`, fC, { opacity: 0.6 }); }

  // ---- mid: temple, colonnade, amphitheatre arcades, umbrella pines
  const mC = '#c9ad88', mD = '#a3866a', mL = '#e2d0ae', mRoof = '#c48a68', mG = '#74906c', mGd = '#5d7a5c', mTr = '#8c7860';
  const g = ridge('rommid', 118, 20, [1, 2, 3]);
  const pine = (h, lean, s2, seed) => { const r = rng(seed); return T(0, 0, S(`M0,6 Q${lean * 0.2},${-h * 0.5} ${lean},${-h}`, mTr, 8) + S(`M${lean * 0.6},${-h * 0.72} L${lean - 40},${-h + 4} M${lean * 0.7},${-h * 0.8} L${lean + 44},${-h + 2}`, mTr, 5)
    + E(lean, -h - 6, 86, 20, mGd) + [-56, -18, 26, 60].map((x, i) => C(lean + x, -h - 16 - (i % 2) * 8, 30 + r.range(-4, 6), mG)).join('') + E(lean, -h - 12, 82, 20, mG) + E(lean - 20, -h - 34, 40, 11, '#93ab84', { opacity: 0.55 }), s2); };
  const cypM = (h, col = mGd) => lens(h, h * 0.16, col) + P(`M0,2 Q${-h * 0.16},${-h * 0.45} 0,${-h} Q${-h * 0.02},${-h * 0.5} ${-h * 0.03},2Z`, mG, { opacity: 0.6 });
  let mid = '';
  for (const [x, hh] of [[330, 150], [362, 120], [598, 140], [2030, 150], [1012, 130]]) mid += T(x, Y(g(x)), cypM(hh));
  // amphitheatre
  let amp = P('M-300,8 L-300,-234 L52,-234 L60,-212 L92,-206 L100,-184 L300,-184 L300,8Z', mC) + P('M-300,8 L-300,-234 L-250,-234 L-250,8Z', mL, { opacity: 0.35 }) + P('M210,8 L210,-184 L300,-184 L300,8Z', mD, { opacity: 0.25 });
  for (const y of [-62, -124, -184]) amp += R(-300, y - 3, 600, 5, mL, { opacity: 0.55 });
  for (let a = -78; a <= 78; a += 12) {
    const xc = 300 * Math.sin(a * Math.PI / 180), hw = 300 * (Math.sin((a + 6) * Math.PI / 180) - Math.sin((a - 6) * Math.PI / 180)) * 0.31;
    for (const y of [0, -62, -124]) amp += P(`M${n(xc - hw)},${y - 6} V${y - 36} A${n(hw)},${n(Math.min(hw, 13))} 0 0 1 ${n(xc + hw)},${y - 36} V${y - 6}Z`, mD);
    if (xc < 40) amp += R(xc - hw * 0.5, -218, hw, 14, mD, { opacity: 0.8 });
  }
  mid += T(1260, Y(g(1260)) + 4, amp);
  // temple on a rise
  mid += E(470, Y(g(470) - 14), 210, 44, mC);
  const temple = R(-124, -14, 248, 20, mC) + R(-116, -26, 232, 14, mL) + R(-98, -138, 196, 114, mD)
    + [-90, -54, -18, 18, 54, 90].map(x => R(x - 8, -134, 16, 108, mL) + R(x + 3, -134, 5, 108, mC, { opacity: 0.7 }) + R(x - 11, -138, 22, 6, mL)).join('')
    + R(-108, -156, 216, 20, mC) + R(-108, -156, 216, 5, mL) + P('M-118,-156 L0,-208 L118,-156Z', mC) + P('M-84,-160 L0,-196 L84,-160Z', mD, { opacity: 0.4 }) + P('M0,-208 l-7,-14 l7,-8 l7,8Z', mRoof);
  mid += T(470, Y(g(470) + 24), temple);
  // domed hall
  mid += T(1740, Y(g(1740)), R(-80, -110, 160, 116, mC) + P('M-80,-108 A80,62 0 0 1 80,-108Z', mRoof) + R(-90, -116, 180, 10, mL) + R(-6, -178, 12, 12, mRoof)
    + R(-60, -84, 120, 90, mD, { opacity: 0.5 }) + [-52, -26, 0, 26, 52].map(x => R(x - 6, -84, 12, 86, mL)).join('') + P('M-70,-84 L0,-106 L70,-84Z', mC));
  // houses
  const insula = (w, h, floors, seed) => { const r = rng(seed); let s = R(-w / 2, -h, w, h + 6, r.chance(0.5) ? mC : mL) + P(`M${-w / 2 - 6},${-h + 2} L${-w / 2 + 10},${-h - 16} L${w / 2 - 10},${-h - 16} L${w / 2 + 6},${-h + 2}Z`, mRoof) + R(w / 2 - w * 0.25, -h, w * 0.25, h, mD, { opacity: 0.25 }); for (let f = 0; f < floors; f++) for (let x = -w / 2 + 12; x < w / 2 - 14; x += 22) s += R(x, -h + 14 + f * 30, 8, 12, mD); return s; };
  for (const [x, w, hh, f] of [[70, 110, 96, 3], [176, 90, 70, 2], [258, 76, 108, 3], [1596, 96, 84, 2], [1880, 100, 92, 3], [1966, 80, 66, 2]]) mid += T(x, Y(g(x)), insula(w, hh, f, 'ins' + x));
  // free-standing colonnade (sky shows between the columns)
  let col = R(-112, -10, 224, 16, mC) + R(-112, -120, 224, 16, mC) + R(-112, -120, 224, 5, mL);
  for (let x = -100; x <= 100; x += 33.3) col += R(x - 6.5, -106, 13, 98, mL) + R(x + 2, -106, 4.5, 98, mC, { opacity: 0.8 }) + R(x - 9, -106, 18, 5, mL);
  mid += T(800, Y(g(800)), col) + T(872, Y(g(872) + 120), P('M-40,2 L-36,-14 L-22,-10 L-14,-22 L6,-18 L40,2Z', mC));
  // victory column
  mid += T(1905, Y(g(1905)), R(-16, -30, 32, 36, mC) + R(-8, -250, 16, 222, mL) + R(-2, -250, 6, 222, mC, { opacity: 0.7 }) + R(-14, -258, 28, 9, mC) + P('M-5,-258 L-6,-284 Q0,-296 6,-284 L5,-258Z', mD) + [-200, -160, -120, -80].map(y => S(`M-8,${y} l16,-10`, mD, 2, { opacity: 0.4 })).join(''));
  mid += under(g, mC);
  for (const [x, hh, ln, s2] of [[200, 190, 16, 1], [650, 170, -14, 0.9], [1030, 150, 10, 0.72], [1570, 200, -12, 1], [1990, 176, 14, 0.85]]) mid += T(x, Y(g(x)), pine(hh, ln, s2, 'pine' + x));
  const rm = rng('rommid2');
  for (let i = 0; i < 26; i++) { const x = rm.range(0, W), rr = rm.range(14, 26); mid += C(x, Y(g(x) + rr * 0.2), rr, mG) + E(x - 4, Y(g(x) + rr * 0.6), rr * 0.6, rr * 0.36, '#93ab84', { opacity: 0.45 }); }
  for (const x of [120, 700, 1110, 1500]) mid += E(x, Y(g(x) - 30), rm.range(70, 120), 9, mL, { opacity: 0.4 });

  // ---- near: broken columns, statues, vine trellis
  const nC = '#6b5846', nD = '#4f3e2e', nL = '#93806a', nG = '#4f6238', nGl = '#6c8048', nGrape = '#5a3550';
  const ng = ridge('romnear', 58, 11, [1, 2, 4]);
  const rn = rng('romnear2');
  const column = (h, w, broken, seed) => {
    const r = rng(seed); let top = '';
    if (broken) { top = `L${-w / 2},${-h}`; for (let i = 1; i <= 4; i++) top += ` L${n(-w / 2 + w * i / 4)},${n(-h + (i === 4 ? 0 : r.range(-14, 16)))}`; }
    let s = broken ? P(`M${-w / 2},0 ${top} L${w / 2},0Z`, nC) : R(-w / 2, -h, w, h, nC);
    for (let i = 1; i < 5; i++) s += R(-w / 2 + w * i / 5 - 1.5, -h + (broken ? 18 : 0), 3, h - (broken ? 18 : 0), i < 3 ? nL : nD, { opacity: 0.5 });
    s += R(-w / 2, -h + (broken ? 18 : 0), w * 0.24, h - (broken ? 18 : 0), nL, { opacity: 0.45 });
    s += R(-w * 0.72, -16, w * 1.44, 22, nC, {}, 3) + R(-w * 0.62, -26, w * 1.24, 12, nC, {}, 3) + R(-w * 0.72, -16, w * 1.44, 4, nL, { opacity: 0.6 });
    if (!broken) s += R(-w * 0.62, -h - 8, w * 1.24, 12, nC, {}, 3) + R(-w * 0.74, -h - 20, w * 1.48, 14, nC, {}, 2) + R(-w * 0.74, -h - 20, w * 1.48, 4, nL, { opacity: 0.6 });
    return s;
  };
  let near = '';
  near += T(1856, Y(ng(1856)), lens(300, 44, nG) + P('M0,2 Q-44,-135 0,-300 Q-8,-150 -10,2Z', nGl, { opacity: 0.6 })) + T(1950, Y(ng(1950)), lens(210, 34, nG) + P('M0,2 Q-34,-95 0,-210 Q-6,-100 -8,2Z', nGl, { opacity: 0.6 }));
  near += T(130, Y(ng(130)), column(236, 44, false, 'c1')) + T(300, Y(ng(300)), column(236, 44, false, 'c2'));
  near += T(215, Y(ng(215) + 256), P('M-124,0 L-124,-34 L96,-34 L112,-22 L104,-8 L122,0Z', nC) + R(-124, -34, 222, 6, nL, { opacity: 0.6 }) + R(-124, -14, 240, 3, nD, { opacity: 0.5 }));
  near += T(430, Y(ng(430)), column(128, 44, true, 'c3')) + T(1500, Y(ng(1500)), column(170, 40, true, 'c4'));
  near += T(536, Y(ng(536)) - 20, R(-34, -22, 68, 44, nC, {}, 6) + [-18, -6, 6, 18].map(x => R(x - 1.5, -20, 3, 40, nD, { opacity: 0.5 })).join('') + E(-34, 0, 9, 22, nL, { opacity: 0.7 }), 1, false, -8);
  // statue
  near += T(770, Y(ng(770)), R(-50, -86, 100, 92, nC) + R(-58, -96, 116, 14, nC, {}, 3) + R(-58, -14, 116, 20, nC, {}, 3) + R(-58, -96, 116, 4, nL, { opacity: 0.6 }) + R(-50, -82, 22, 70, nL, { opacity: 0.35 }) + R(-30, -66, 60, 34, nD, { opacity: 0.35 }, 3)
    + P('M-30,-96 Q-40,-170 -22,-214 L-12,-226 L12,-226 L24,-212 L62,-262 L72,-254 L36,-196 Q40,-150 34,-96Z', nC) + C(0, -244, 20, nC) + P('M-18,-256 q18,-14 36,0 l-4,6 q-14,-9 -28,0Z', nL, { opacity: 0.7 })
    + C(70, -266, 15, 'none', { stroke: nC, strokeWidth: 6 }) + S('M-20,-200 Q0,-150 -14,-100 M2,-206 Q22,-160 10,-100 M-22,-214 L24,-190', nD, 2.5, { opacity: 0.6 }) + P('M-30,-96 Q-40,-170 -22,-214 L-12,-226 L-6,-226 Q-22,-160 -16,-96Z', nL, { opacity: 0.45 }));
  // amphorae
  const amph = s2 => T(0, 0, P('M-8,-78 L8,-78 L8,-66 Q30,-50 22,-22 Q14,-4 4,6 L-4,6 Q-14,-4 -22,-22 Q-30,-50 -8,-66Z', nC) + S('M-8,-72 Q-26,-70 -18,-48 M8,-72 Q26,-70 18,-48', nC, 5) + P('M-8,-66 Q-30,-50 -22,-22 Q-16,-8 -8,2 Q-16,-30 -4,-66Z', nL, { opacity: 0.5 }), s2);
  near += T(624, Y(ng(624)), amph(1)) + T(664, Y(ng(664)), amph(0.8), 1, false, 14) + T(1640, Y(ng(1640)), amph(1.1));
  // vine trellis
  let tr = '';
  for (const x of [-200, -100, 0, 100, 200]) tr += R(x - 7, -214, 14, 220, nD);
  tr += R(-226, -222, 452, 12, nD) + R(-226, -196, 452, 7, nD);
  for (let x = -220; x < 220; x += 28) tr += S(`M${x},-216 l14,22 l14,-22`, nD, 3.5);
  const rv = rng('vine');
  for (let i = 0; i < 44; i++) { const x = rv.range(-226, 226), y = -214 + rv.range(-24, 26) + (rv.chance(0.25) ? rv.range(20, 70) : 0); tr += C(x, y, rv.range(13, 22), rv.chance(0.6) ? nG : nGl); }
  for (const x of [-150, -50, 46, 150]) { tr += S(`M${x},-190 q${rv.range(-12, 12)},40 ${rv.range(-6, 6)},${n(rv.range(60, 110))}`, nG, 3.5); for (let k = 0; k < 3; k++) tr += C(x + rv.range(-10, 10), -150 + k * 34, rv.range(9, 14), nGl); }
  for (const [x, y] of [[-170, -176], [-76, -168], [22, -172], [120, -164], [184, -176]]) tr += [[0, 0], [9, 0], [-9, 0], [4.5, 9], [-4.5, 9], [0, 18]].map(([a, b]) => C(x + a, y + b, 6, nGrape)).join('');
  near += T(1160, Y(ng(1160)), tr);
  // balustrade
  let bal = R(-150, -74, 300, 12, nC, {}, 3) + R(-150, -12, 300, 18, nC, {}, 3) + R(-150, -74, 300, 4, nL, { opacity: 0.6 });
  for (let x = -136; x <= 136; x += 22.6) bal += P(`M${n(x - 4)},-10 Q${n(x - 11)},-34 ${n(x - 4)},-46 L${n(x - 4)},-64 L${n(x + 4)},-64 L${n(x + 4)},-46 Q${n(x + 11)},-34 ${n(x + 4)},-10Z`, nC);
  bal += R(-162, -92, 26, 98, nC) + R(136, -92, 26, 98, nC) + C(-149, -100, 13, nC) + C(149, -100, 13, nC) + R(-162, -92, 8, 96, nL, { opacity: 0.45 });
  near += T(1690, Y(ng(1690)), bal);
  near += under(ng, nC);
  for (const [x, w, hh] of [[20, 80, 40], [900, 70, 34], [956, 50, 50], [1420, 90, 36], [2000, 70, 30]]) near += T(x, Y(ng(x)), R(-w / 2, -hh, w, hh + 6, nC, {}, 4) + R(-w / 2, -hh, w, 6, nL, { opacity: 0.55 }, 3), 1, false, rn.range(-7, 7));
  near += forest('rnb0', ng, 840, 1010, nG, nGl, 4, 16, 28, 0.6) + forest('rnb1', ng, 1380, 1470, nG, nGl, 2, 16, 26, 0.6) + forest('rnb2', ng, 0, 60, nG, nGl, 2, 14, 24, 0.6);
  near += tufts('romtuft', ng, nG, 44, 12);

  return {
    far: layer({ body: far, haze: hz, hazeFrom: 0.72, hazeMax: 0.75 }),
    mid: layer({ body: mid, haze: hz, hazeFrom: 0.7, hazeMax: 0.55 }),
    near: layer({ body: near, haze: hz, hazeFrom: 0.86, hazeMax: 0.22 }),
  };
}

module.exports = { medieval, prehistoric, roman, forest, lens, tufts };
