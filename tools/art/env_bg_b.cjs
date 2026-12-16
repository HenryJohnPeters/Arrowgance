// Background layers for the Wild West, 1966 London at night and New Croydon 2491.
const K = require('./env_bg_kit.cjs');
const { W, H, Y, ridge, under, cren, windows, layer, P, R, S, T, n, rng, mix } = K;
const { circle, ellipse, linearGradient } = K.L;
const C = (x, y, r, fill, o = {}) => circle(x, y, r, { fill, ...o });
const E = (x, y, rx, ry, fill, o = {}) => ellipse(x, y, rx, ry, { fill, ...o });
const ring = (x, y, rx, ry, col, w = 3, o = {}) => ellipse(x, y, rx, ry, { fill: 'none', stroke: col, strokeWidth: w, ...o });

// =============================================================== WILD WEST
/** Flat-topped mesa/butte on local axes (origin base centre). */
function mesa(w, h, seed, c, l, d) {
  const r = rng(seed), tw = w * r.range(0.5, 0.62), sk = h * r.range(0.3, 0.4), st = r.range(6, 14), a = -tw / 2, b = tw / 2;
  const nx = a + tw * r.range(0.3, 0.6);
  const pts = [[-w / 2, 10], [a - w * 0.07, -sk], [a - 8, -sk - 6], [a - 5, -h * 0.7], [a + 5, -h * 0.72], [a + 7, -h], [nx, -h], [nx + 4, -h + st], [b - 6, -h + st], [b - 3, -h * 0.66], [b + 7, -h * 0.64], [b + 9, -sk - 4], [b + w * 0.07, -sk], [w / 2, 10]];
  let s = P('M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z', c);
  s += P(`M${n(a - 8)},${n(-sk - 6)} L${n(a - 5)},${n(-h * 0.7)} L${n(a + 5)},${n(-h * 0.72)} L${n(a + 7)},${n(-h)} L${n(a + tw * 0.2)},${n(-h)} L${n(a + tw * 0.16)},${n(-sk - 2)}Z`, l, { opacity: 0.5 });
  s += P(`M${n(b - tw * 0.2)},${n(-h + st)} L${n(b - 6)},${n(-h + st)} L${n(b - 3)},${n(-h * 0.66)} L${n(b + 7)},${n(-h * 0.64)} L${n(b + 9)},${n(-sk - 4)} L${n(b - tw * 0.14)},${n(-sk - 2)}Z`, d, { opacity: 0.35 });
  for (const f of [0.84, 0.56]) s += S(`M${n(a + 8)},${n(-h * f)} H${n(b - 8)}`, d, 2.5, { opacity: 0.4 });
  s += S(`M${n(a - w * 0.05)},${n(-sk * 0.9)} L${n(-w * 0.36)},4 M${n(a + tw * 0.3)},${n(-sk)} L${n(a + tw * 0.2)},6 M${n(b)},${n(-sk)} L${n(b + w * 0.06)},6`, d, 2, { opacity: 0.3 });
  return s;
}
function saguaro(h, c, l, d, seed) {
  const r = rng(seed), w = 34, a1 = h * r.range(0.36, 0.5), a2 = h * r.range(0.5, 0.66);
  const arm = (side, y, up, reach) => S(`M0,${-y} H${side * reach} Q${side * (reach + 14)},${-y} ${side * (reach + 14)},${-y - 14} V${-y - up}`, c, 24);
  let s = arm(-1, a1, h * 0.3, 26) + arm(1, a2, h * 0.24, 22);
  s += P(`M${-w / 2},8 V${-h + w / 2} Q${-w / 2},${-h} 0,${-h} Q${w / 2},${-h} ${w / 2},${-h + w / 2} V8Z`, c);
  s += S(`M-7,${-h + 12} V2 M5,${-h + 10} V2`, d, 2.5, { opacity: 0.6 }) + S(`M-13,${-h + 20} V0`, l, 3, { opacity: 0.6 });
  s += S(`M${-40 - 5},${-a1 - 10} V${-a1 - h * 0.3 + 6}`, l, 3, { opacity: 0.6 }) + S(`M${36 - 5},${-a2 - 10} V${-a2 - h * 0.24 + 6}`, l, 3, { opacity: 0.6 });
  return s;
}
function west(era) {
  const hz = era.haze;
  // ---- far: mesas and buttes
  const fA = '#e6ae8c', fB = '#d7926e', fL = '#f2c8a4', fD = '#bf7758';
  const back = ridge('westfarA', 70, 14, [1, 2, 3]), front = ridge('westfarB', 46, 10, [1, 3, 4]);
  let far = '';
  for (const [x, w, h] of [[110, 340, 150], [560, 240, 190], [1060, 420, 140], [1500, 200, 200], [1860, 300, 160]]) far += T(x, H - 56, mesa(w, h, 'fb' + x, fA, fL, fA));
  far += under(back, fA);
  for (const [x, w, h] of [[300, 430, 222], [770, 150, 262], [905, 74, 190], [1290, 540, 196], [1716, 250, 268], [1975, 130, 180]]) far += T(x, H - 40, mesa(w, h, 'ff' + x, fB, fL, fD));
  far += under(front, fB);
  const r0 = rng('westfar');
  for (let i = 0; i < 10; i++) { const x = r0.range(0, W); far += E(x, Y(front(x) - 14), r0.range(60, 140), 5, fL, { opacity: 0.45 }); }

  // ---- mid: canyon walls, rail trestle with a train, telegraph poles
  const mB = '#cc7c56', mC = '#b9623f', mD = '#8e4830', mL = '#dc9468', mT = '#6f3a2a';
  const floor = ridge('westmid', 92, 9, [2, 3, 5]);
  const PL = 236;   // plateau and rail level
  let mid = '';
  for (const [x, w, h] of [[190, 380, 150], [1716, 440, 132], [2010, 130, 112], [1450, 110, 90]]) mid += T(x, Y(PL - 8), mesa(w, h, 'mb' + x, mB, mL, mD));
  // trestle
  let tr = R(470, Y(PL + 2), 950, 12, mT) + R(470, Y(PL + 6), 950, 3, mL, { opacity: 0.5 });
  for (let x = 560; x <= 1340; x += 65) {
    tr += S(`M${x - 5},${Y(PL - 8)} L${x - 17},${Y(84)} M${x + 5},${Y(PL - 8)} L${x + 17},${Y(84)}`, mT, 5) + S(`M${x - 10},${Y(190)} H${x + 10} M${x - 13},${Y(140)} H${x + 13}`, mT, 4);
    if (x < 1340) tr += S(`M${x + 8},${Y(PL - 10)} L${x + 54},${Y(190)} M${x + 57},${Y(PL - 10)} L${x + 10},${Y(190)} M${x + 10},${Y(190)} L${x + 52},${Y(140)} M${x + 55},${Y(190)} L${x + 13},${Y(140)}`, mT, 2.5) + S(`M${x + 10},${Y(190)} H${x + 55} M${x + 13},${Y(140)} H${x + 52}`, mT, 3);
  }
  mid += tr;
  // train
  const wheel = (x, r2) => C(x, -r2, r2, mT) + C(x, -r2, r2 * 0.4, mC);
  let train = R(-8, -46, 86, 26, mT, {}, 10) + R(-52, -62, 48, 48, mT, {}, 3) + R(-58, -68, 60, 8, mT, {}, 3) + R(-42, -54, 16, 16, mL, { opacity: 0.6 }, 2)
    + P('M52,-46 L48,-76 L68,-76 L64,-46Z', mT) + R(44, -82, 28, 8, mT, {}, 3) + R(22, -56, 12, 12, mT, {}, 5) + P('M78,-20 L104,-2 L78,-2Z', mT)
    + wheel(-34, 15) + wheel(4, 15) + wheel(40, 11) + wheel(64, 11) + S('M-34,-15 H40', mL, 3, { opacity: 0.6 });
  for (const x of [-124, -218]) train += R(x - 40, -58, 80, 44, mT, {}, 3) + R(x - 44, -64, 88, 8, mT, {}, 3) + wheel(x - 24, 10) + wheel(x + 24, 10) + S(`M${x - 46},-12 H${x + 52}`, mT, 4) + S(`M${x - 12},-54 V-18 M${x + 12},-54 V-18`, mC, 2, { opacity: 0.6 });
  mid += [[58, -98, 15], [36, -124, 21], [0, -146, 27], [-48, -158, 30], [-104, -160, 26], [-150, -154, 20]].map(([x, y, r2]) => C(1010 + x, Y(PL + 12) + y, r2, '#f4d2b0', { opacity: 0.55 })).join('');
  mid += T(1010, Y(PL + 12), train);
  // canyon floor then the two plateaux (wrapping through the seam)
  mid += under(floor, mC);
  mid += E(1000, Y(70), 230, 12, mL, { opacity: 0.4 }) + E(860, Y(52), 150, 8, mL, { opacity: 0.3 });
  const wallL = `M-4,${H + 2} V${Y(PL)} H506 L516,${Y(196)} L540,${Y(190)} L548,${Y(146)} L586,${Y(138)} L598,${Y(104)} L690,${Y(86)} V${H + 2}Z`;
  const wallR = `M${W + 4},${H + 2} V${Y(PL)} H1384 L1372,${Y(200)} L1348,${Y(192)} L1340,${Y(150)} L1300,${Y(140)} L1290,${Y(106)} L1200,${Y(86)} V${H + 2}Z`;
  mid += P(wallL, mC) + P(wallR, mC);
  mid += P(`M440,${Y(PL)} H506 L516,${Y(196)} L540,${Y(190)} L548,${Y(146)} L586,${Y(138)} L598,${Y(104)} L560,${Y(100)} L520,${Y(140)} L500,${Y(190)}Z`, mD, { opacity: 0.4 });
  mid += P(`M1384,${Y(PL)} L1372,${Y(200)} L1348,${Y(192)} L1340,${Y(150)} L1300,${Y(140)} L1290,${Y(106)} L1320,${Y(100)} L1372,${Y(140)} L1410,${Y(190)} L1440,${Y(PL)}Z`, mL, { opacity: 0.4 });
  for (const [x0, x1] of [[-4, 506], [1384, W + 4]]) mid += R(x0, Y(PL), x1 - x0, 7, mL, { opacity: 0.55 });
  for (const [hh, x1, x2] of [[196, 508, 1378], [150, 540, 1344], [118, 590, 1296]]) mid += S(`M-4,${Y(hh)} H${x1}`, mD, 2.5, { opacity: 0.35 }) + S(`M${x2},${Y(hh)} H${W + 4}`, mD, 2.5, { opacity: 0.35 });
  const rm = rng('westmid2');
  for (let i = 0; i < 16; i++) { const x = rm.pick([rm.range(0, 480), rm.range(1410, W)]), y = Y(rm.range(20, 180)); mid += S(`M${n(x)},${n(y)} h${n(rm.range(40, 110))}`, mD, 2.5, { opacity: 0.3 }); }
  // telegraph line
  const NP = 11, px = k => 50 + k * W / NP;
  for (let k = 0; k < NP; k++) {
    const x = px(k), top = Y(PL + 92);
    mid += R(x - 3, top, 6, 96, mT) + R(x - 17, top + 8, 34, 5, mT) + R(x - 13, top + 22, 26, 4, mT) + [-15, 13].map(d => R(x + d, top + 3, 3, 6, mT)).join('');
    mid += S(`M${n(x - 15)},${top + 6} Q${n(x + W / NP / 2 - 15)},${top + 34} ${n(x + W / NP - 15)},${top + 6}`, mT, 1.6) + S(`M${n(x + 15)},${top + 6} Q${n(x + W / NP / 2 + 15)},${top + 30} ${n(x + W / NP + 15)},${top + 6}`, mT, 1.6);
  }
  for (const [x, w] of [[120, 46], [372, 30], [1560, 40], [1900, 34], [300, 22], [1960, 20]]) mid += P(`M${x - w / 2},${Y(PL) + 2} L${x - w * 0.3},${Y(PL + w * 0.4)} L${x + w * 0.1},${Y(PL + w * 0.5)} L${x + w / 2},${Y(PL) + 2}Z`, mD);

  // ---- near: cacti, rail fence, scrub, water tower
  const nC = '#6a3323', nD = '#4a2016', nL = '#8f4d34', nG = '#465035', nGl = '#667248', nW = '#55301f', nWl = '#7c4a30';
  const ng = ridge('westnear', 60, 12, [1, 2, 4]);
  const rn = rng('westnear2');
  const sage = (w, col, seed) => { const r = rng(seed); let d = `M${-w / 2},6`; const k = 11; for (let i = 0; i <= k; i++) { const a = Math.PI * (1 - i / k), rr = w / 2 * r.range(0.8, 1.1); d += ` L${n(Math.cos(a) * rr)},${n(-Math.sin(a) * rr * 0.9 - 4)} L${n(Math.cos(a - 0.14) * rr * 0.62)},${n(-Math.sin(a - 0.14) * rr * 0.56)}`; } return P(d + ` L${w / 2},6Z`, col); };
  let near = '';
  // dead tree with a vulture
  near += T(1800, Y(ng(1800)), S('M0,6 Q-8,-70 4,-130 Q8,-170 -6,-214', nW, 15) + S('M2,-120 Q40,-150 70,-196 M56,-176 L92,-180 M0,-160 Q-40,-184 -64,-232 M-48,-204 L-84,-204 M-4,-206 L16,-250', nW, 8)
    + P('M54,-200 Q50,-224 66,-232 Q72,-246 84,-238 L96,-234 L86,-229 Q92,-206 72,-196Z', nD) + S('M56,-200 L48,-180', nD, 5));
  // water tower
  let wt = S('M-52,6 L-40,-118 M52,6 L40,-118 M-18,6 L-14,-118 M18,6 L14,-118', nW, 8) + S('M-50,-20 L42,-106 M50,-20 L-42,-106 M-49,-60 H49', nW, 4);
  wt += R(-66, -128, 132, 12, nW, {}, 2) + P('M-58,-128 L-62,-214 L62,-214 L58,-128Z', nC) + P('M-58,-128 L-62,-214 L-36,-214 L-34,-128Z', nL, { opacity: 0.5 });
  for (const x of [-30, -8, 14, 36]) wt += S(`M${x},-212 V-130`, nD, 2, { opacity: 0.5 });
  wt += R(-64, -196, 128, 6, nD, { opacity: 0.8 }) + R(-61, -152, 122, 6, nD, { opacity: 0.8 }) + P('M-72,-212 L0,-256 L72,-212Z', nD) + P('M-72,-212 L0,-256 L-10,-212Z', nL, { opacity: 0.4 }) + S('M0,-256 V-272', nD, 4);
  wt += S('M58,-150 L112,-120 M112,-120 V-90', nW, 6) + S('M-84,6 V-128 M-70,6 V-128', nW, 3) + [-108, -84, -60, -36, -12].map(y => S(`M-84,${y} H-70`, nW, 3)).join('');
  near += T(1556, Y(ng(1556)), wt);
  for (const [x, hh] of [[212, 236], [320, 140], [1250, 244], [1946, 180]]) near += T(x, Y(ng(x)), saguaro(hh, nG, nGl, '#333c28', 'ns' + x));
  // rocks
  const rock = (w, hh) => P(`M${-w / 2},8 L${-w * 0.4},${-hh * 0.6} L${-w * 0.14},${-hh} L${w * 0.2},${-hh * 0.86} L${w * 0.44},${-hh * 0.4} L${w / 2},8Z`, nC) + P(`M${-w / 2},8 L${-w * 0.4},${-hh * 0.6} L${-w * 0.14},${-hh} L${-w * 0.04},${-hh * 0.5} L${-w * 0.2},8Z`, nL, { opacity: 0.55 });
  near += T(60, Y(ng(60)), rock(150, 80)) + T(1404, Y(ng(1404)), rock(130, 70)) + T(1450, Y(ng(1450)), rock(80, 40)) + T(1030, Y(ng(1030)), rock(90, 44));
  near += under(ng, nC);
  // split-rail fence with a wagon wheel and a skull
  for (const off of [58, 30]) { let d = ''; for (let x = 430; x <= 970; x += 90) d += (d ? ' L' : 'M') + `${x},${n(Y(ng(x) + off + rn.range(-5, 5)))}`; near += S(d, nW, 8) + S(d, nWl, 2, { opacity: 0.5, transform: 'translate(0,-2.5)' }); }
  for (let x = 430; x <= 970; x += 90) near += T(x, Y(ng(x)), R(-6, -78, 12, 86, nW, {}, 3) + R(-6, -78, 4, 84, nWl, { opacity: 0.5 }, 2), 1, false, rn.range(-5, 5));
  near += T(700, Y(ng(700)), ring(0, -44, 42, 42, nD, 7) + [0, 45, 90, 135].map(a => S('M-40,-44 H40', nD, 4, { transform: `rotate(${a} 0 -44)` })).join('') + C(0, -44, 9, nD), 1, false, 8);
  near += T(610, Y(ng(610) + 76), P('M-16,-2 Q-18,-22 0,-22 Q18,-22 16,-2 L8,14 L-8,14Z', nL) + S('M-14,-16 Q-32,-20 -34,-34 M14,-16 Q32,-20 34,-34', nL, 5) + C(-6, -8, 3.5, nD) + C(6, -8, 3.5, nD));
  // prickly pear and barrel
  near += T(1100, Y(ng(1100)), [[0, -30, 22, 32, 0], [-28, -62, 18, 26, -24], [22, -70, 17, 25, 20], [-6, -100, 14, 20, 0]].map(([x, y, a, b, rot]) => E(x, y, a, b, nG, { transform: `rotate(${rot} ${x} ${y})` })).join('') + E(-6, -38, 8, 18, nGl, { opacity: 0.5 }) + C(-8, -122, 6, '#a8553c') + C(30, -96, 5, '#a8553c'));
  near += T(1662, Y(ng(1662)), R(-22, -58, 44, 64, nW, {}, 8) + R(-23, -46, 46, 5, nD) + R(-23, -18, 46, 5, nD) + R(-18, -56, 8, 58, nWl, { opacity: 0.4 }, 4));
  for (const [x, w, c2] of [[130, 90, nG], [400, 70, nGl], [560, 100, nG], [840, 76, nG], [1180, 64, nGl], [1340, 96, nG], [1730, 80, nGl], [1880, 104, nG], [2020, 70, nGl]]) near += T(x, Y(ng(x)), sage(w, c2, 'sg' + x));
  for (let x = 20; x < W; x += rn.range(60, 130)) near += S(`M${n(x)},${n(Y(ng(x)) + 2)} l-6,-12 M${n(x)},${n(Y(ng(x)) + 2)} l1,-16 M${n(x)},${n(Y(ng(x)) + 2)} l8,-11`, nD, 2.5);

  return {
    far: layer({ body: far, haze: hz, hazeFrom: 0.74, hazeMax: 0.7 }),
    mid: layer({ body: mid, haze: hz, hazeFrom: 0.7, hazeMax: 0.5 }),
    near: layer({ body: near, haze: hz, hazeFrom: 0.86, hazeMax: 0.2 }),
  };
}

// =============================================================== SIXTIES (London, night)
function sixties(era) {
  const hz = era.haze;
  const WARM = '#ffd58a', TEAL = '#58e0d6', PINK = '#ff5aa0';
  // ---- far: skyline with lit windows
  const fA = '#8d649e', fB = '#735490', fD = '#5f447c';
  const r0 = rng('sixfar');
  let far = '', glow = '';
  for (let x = 0; x < W;) { const w = r0.range(46, 110), h = r0.range(100, 190); far += R(x, Y(h), w + 1, h + 2, fA); if (r0.chance(0.3)) far += R(x + w * 0.2, Y(h + 18), w * 0.5, 20, fA); x += w; }
  const lit = (p, col = WARM, op = 0.6) => () => r0.chance(p) ? col : null;
  for (let x = 0; x < W;) {
    const w = Math.min(r0.range(38, 92), W - x + 1), h = r0.range(74, 168), kind = r0.next();
    let b = R(x, Y(h), w + 1, h + 2, fB);
    if (kind < 0.2) b += R(x + w * 0.18, Y(h + 22), w * 0.64, 24, fB);
    else if (kind < 0.38) b += P(`M${n(x)},${Y(h) + 1} L${n(x + w / 2)},${n(Y(h + w * 0.3))} L${n(x + w)},${Y(h) + 1}Z`, fB);
    else if (kind < 0.56) b += R(x + w * 0.2, Y(h + 20), 7, 22, fB) + R(x + w * 0.62, Y(h + 26), 7, 28, fB);
    else if (kind < 0.66) b += S(`M${n(x + w * 0.5)},${Y(h)} v-34 M${n(x + w * 0.5 - 8)},${Y(h + 22)} h16`, fB, 2);
    b += `<g opacity="0.55">${windows(x + 7, Y(h) + 9, Math.floor((w - 10) / 11), Math.floor((h - 30) / 15), 4, 6, 7, 9, lit(0.22))}</g>`;
    far += b; x += w;
  }
  // landmarks-in-spirit: a dome, two steeples, slab blocks, factory stacks, a mast (all generic)
  far += T(520, H, R(-84, -128, 168, 130, fB) + R(-46, -170, 92, 44, fB) + [-34, -17, 0, 17, 34].map(x => R(x - 2, -166, 4, 34, fD, { opacity: 0.6 })).join('') + P('M-50,-168 Q-48,-236 0,-244 Q48,-236 50,-168Z', fB) + P('M-50,-168 Q-48,-236 0,-244 Q-22,-226 -24,-168Z', fA, { opacity: 0.5 }) + R(-9, -264, 18, 22, fB) + S('M0,-264 V-286', fB, 3)
    + `<g opacity="0.5">${windows(-72, -112, 9, 4, 5, 8, 12, 16, lit(0.3))}</g>`);
  const steeple = h => R(-20, -h * 0.5, 40, h * 0.5 + 2, fB) + R(-15, -h * 0.66, 30, h * 0.17, fB) + R(-10, -h * 0.76, 20, h * 0.11, fB) + P(`M-11,${-h * 0.75} L0,${-h} L11,${-h * 0.75}Z`, fB) + R(-3, -h * 0.62, 6, 12, fD) + R(-4, -h * 0.4, 8, 14, fD);
  far += T(985, H, steeple(262)) + T(1652, H, steeple(226));
  for (const [x, w, h] of [[214, 72, 252], [1846, 64, 236], [1900, 50, 196]]) far += T(x, H, R(-w / 2, -h, w, h + 2, fB) + R(-w / 2 + 6, -h - 10, w * 0.4, 12, fB) + `<g opacity="0.6">${windows(-w / 2 + 6, -h + 10, Math.floor((w - 8) / 10), Math.floor((h - 40) / 13), 5, 6, 5, 7, lit(0.34))}</g>`);
  far += T(1250, H, [[-44, 250], [0, 276], [44, 232]].map(([x, h]) => P(`M${x - 11},2 L${x - 7},${-h} L${x + 7},${-h} L${x + 11},2Z`, fB) + R(x - 9, -h - 5, 18, 7, fB)).join('') + R(-84, -120, 168, 122, fB)
    + [[14, -292, 16], [34, -314, 22], [66, -330, 26], [106, -338, 22]].map(([x, y, r2]) => C(x, y, r2, fA, { opacity: 0.4 })).join(''));
  far += T(1470, H, P('M-22,2 L-2,-282 L2,-282 L22,2Z', 'none', { stroke: fB, strokeWidth: 3 }) + [[-18, -50], [-14, -100], [-10, -150], [-7, -200], [-4, -246]].map(([x, y], i, a) => S(`M${x},${y} H${-x} L${i + 1 < a.length ? a[i + 1][0] : 0},${i + 1 < a.length ? a[i + 1][1] : -282}`, fB, 2)).join('') + R(-30, -70, 60, 72, fB));
  glow += C(1470, Y(286), 4, '#ff7090') + C(1250, Y(280), 3, '#ff7090');

  // ---- mid: terraces, gasometer, cranes, billboards, neon
  const mC = '#48315f', mD = '#33214a', mL = '#644a80', mR = '#3c2853';
  const g = () => 96;
  const rm = rng('sixmid');
  let mid = '', mglow = '';
  const win = (p = 0.5) => rm.chance(p) ? (rm.chance(0.14) ? TEAL : rm.chance(0.1) ? '#ff9ac0' : WARM) : mD;
  // terraced houses
  const terrace = (x0, k, hw, wallH, step = 0) => {
    let s = '';
    for (let i = 0; i < k; i++) {
      const x = x0 + i * hw, base = wallH + i * step;
      s += R(x, Y(base), hw + 1, base + 2, mC) + P(`M${x - 2},${Y(base) + 1} L${x + 8},${Y(base + 34)} L${x + hw - 8},${Y(base + 34)} L${x + hw + 2},${Y(base) + 1}Z`, mR) + S(`M${x + 8},${Y(base + 34)} H${x + hw - 8}`, mL, 2.5, { opacity: 0.7 });
      s += R(x + hw - 12, Y(base + 58), 22, 44, mC) + R(x + hw - 14, Y(base + 60), 26, 5, mL, { opacity: 0.6 }) + [0, 8, 16].map(d => R(x + hw - 11 + d, Y(base + 70), 5, 11, mD)).join('');
      for (let f = 0; f < 2; f++) for (let c = 0; c < 2; c++) s += R(x + 9 + c * (hw - 30), Y(base - 16 - f * 44), 12, 20, win(0.5), { opacity: 0.9 });
      s += R(x + hw / 2 - 6, Y(34), 12, 30, mD) + R(x, Y(base - 60), hw, 2.5, mL, { opacity: 0.25 });
    }
    return s;
  };
  // gasometer
  let gas = R(-100, -146, 200, 150, mC) + R(-100, -146, 200, 7, mL, { opacity: 0.6 }) + R(-100, -146, 26, 148, mL, { opacity: 0.2 }) + P('M-100,-146 Q0,-166 100,-146Z', mC);
  for (let x = -114; x <= 114; x += 38) gas += S(`M${x},4 V-252`, mD, 5);
  for (const y of [-252, -190, -128, -66]) gas += S(`M-114,${y} H114`, mD, 4);
  for (let x = -114; x < 114; x += 38) for (const y of [-252, -190]) gas += S(`M${x},${y} L${x + 38},${y + 62} M${x + 38},${y} L${x},${y + 62}`, mD, 1.6);
  mid += T(880, Y(96), gas);
  // tower cranes and a steel frame under construction
  const crane = (h, jib, cj) => {
    let s = S(`M-9,4 V${-h} M9,4 V${-h}`, mD, 3.5);
    for (let y = 0; y > -h + 18; y -= 18) s += S(`M-9,${y} L9,${y - 18} M9,${y} L-9,${y - 18}`, mD, 1.6);
    s += S(`M0,${-h} L0,${-h - 46} L${jib},${-h - 8} M0,${-h - 46} L${-cj},${-h - 8} M${-cj},${-h - 8} H${jib} M${-cj},${-h + 2} H${jib}`, mD, 3);
    for (let x = 0; x < jib - 12; x += 22) s += S(`M${x},${-h + 2} L${x + 11},${-h - 8} L${x + 22},${-h + 2}`, mD, 1.6);
    s += R(-cj - 2, -h, 30, 26, mD) + R(-16, -h - 8, 22, 22, mD) + R(-12, -h - 4, 9, 9, WARM, { opacity: 0.8 });
    s += S(`M${jib * 0.62},${-h + 2} V${-h + 96}`, mD, 1.6) + S(`M${jib * 0.62},${-h + 96} q-8,12 2,16`, mD, 3);
    return s;
  };
  mid += T(1188, Y(96), crane(232, 250, 80)) + T(1500, Y(96), crane(176, 170, 60), 1, true);
  let frame = '';
  for (let x = 1290; x <= 1450; x += 40) frame += S(`M${x},${Y(92)} V${Y(96 + (x < 1420 ? 190 : 140))}`, mD, 4);
  for (const hh of [150, 196, 242]) frame += S(`M1290,${Y(hh)} H${hh > 240 ? 1410 : 1450}`, mD, 4);
  mid += frame + R(1284, Y(150), 172, 56, mC) + windows(1296, Y(140), 6, 2, 12, 12, 15, 9, () => win(0.3));
  mglow += C(1188, Y(96 + 232 + 50), 4, '#ff6080') + C(1500, Y(96 + 176 + 50), 4, '#ff6080');
  // sawtooth factory with a stack
  mid += T(700, Y(96), R(-90, -84, 180, 88, mC) + [-90, -45, 0, 45].map(x => P(`M${x},-83 L${x},-116 L${x + 45},-83Z`, mR) + P(`M${x},-83 L${x},-116 L${x + 7},-110 L${x + 7},-83Z`, WARM, { opacity: 0.55 })).join('') + P('M62,2 L66,-214 L82,-214 L86,2Z', mC) + R(63, -220, 22, 8, mL, { opacity: 0.6 }) + windows(-78, -62, 6, 2, 10, 14, 12, 12, () => win(0.4)));
  mid += terrace(-4, 9, 62, 150) + terrace(1700, 6, 60, 150, 7);
  // picture house block with neon
  mid += T(1620, Y(96), R(-74, -176, 148, 180, mC) + R(-84, -186, 168, 14, mR) + R(-74, -176, 148, 5, mL, { opacity: 0.5 }) + R(-60, -52, 120, 10, mR) + R(-40, -42, 80, 44, mD) + windows(-58, -150, 3, 2, 22, 26, 22, 14, () => win(0.6)));
  mglow += S(`M1576,${Y(96 + 150)} V${Y(96 + 76)}`, PINK, 4) + [0, 1, 2, 3].map(i => C(1576, Y(96 + 142 - i * 20), 5, '#ffd0e4')).join('') + S(`M1640,${Y(96 + 58)} h44 l-12,-9 m12,9 l-12,9`, TEAL, 3.5) + S(`M1560,${Y(96 + 54)} H1680`, PINK, 2.5);
  // billboards on scaffolds
  const board = (w, h, legs, art) => S(`M${-w * 0.34},4 V${-legs} M${w * 0.34},4 V${-legs} M${-w * 0.34},0 L${w * 0.34},${-legs} M${w * 0.34},0 L${-w * 0.34},${-legs}`, mD, 3) + R(-w / 2 - 4, -legs - h - 4, w + 8, h + 8, mD) + R(-w / 2, -legs - h, w, h, mR) + art;
  mid += T(310, Y(96 + 184), board(150, 74, 30, C(-36, -68, 24, '#b84a86') + P('M-4,-90 H70 V-76 H-4Z M-4,-66 H70 V-52 H-4Z', '#3f9aa2') + P('M-75,-30 L-40,-30 L-20,-44 L20,-44 L40,-30 L75,-30 L75,-34 L42,-34 L22,-48 L-22,-48 L-42,-34 L-75,-34Z', '#e0c070', { opacity: 0.5 })));
  mid += T(1060, Y(96), board(170, 90, 170, P('M-85,-170 L-20,-260 L10,-260 L-55,-170Z M-25,-170 L40,-260 L70,-260 L5,-170Z', '#3f9aa2') + C(50, -200, 26, '#b84a86') + C(50, -200, 13, '#e0c070', { opacity: 0.7 })));
  mglow += ring(274, Y(96 + 184 + 68), 24, 24, PINK, 3) + S(`M${1060 - 85},${Y(96 + 170 + 94)} H${1060 + 85}`, TEAL, 3);
  mid += R(-4, Y(96), W + 8, 100, mC) + R(-4, Y(96), W + 8, 4, mL, { opacity: 0.35 });
  // street-level glow and a few shop windows
  for (let x = 30; x < W; x += rm.range(70, 150)) mid += R(x, Y(70), rm.range(18, 40), 16, win(0.8), { opacity: 0.55 });

  // ---- near: rooftops with chimneys and aerials, a fire escape, a lamp row
  const nC = '#1e1934', nD = '#120e22', nL = '#3a3158', nR = '#262042';
  const rn = rng('sixnear');
  let near = '', nglow = '';
  const chimney = (w, h, pots) => { let s = R(-w / 2, -h, w, h + 4, nC) + R(-w / 2 - 4, -h - 2, w + 8, 8, nC) + R(-w / 2, -h + 6, 7, h - 6, nL, { opacity: 0.5 }); for (let i = 0; i < pots; i++) { const x = -w / 2 + 6 + i * (w - 12) / Math.max(1, pots - 1); s += R(x - 5, -h - 18, 10, 18, nC, {}, 2) + R(x - 6, -h - 20, 12, 4, nL, { opacity: 0.6 }); } return s; };
  const aerialH = h => S(`M0,2 V${-h} M-22,${-h + 4} H22 M-22,${-h - 12} V${-h + 20} M22,${-h - 12} V${-h + 20}`, nC, 3);
  const aerialX = h => S(`M0,2 V${-h} M-20,${-h + 30} L20,${-h} M20,${-h + 30} L-20,${-h}`, nC, 3) + S(`M-12,${-h + 44} H12`, nC, 3);
  const litWin = (x, y, w, h, on, col = WARM) => R(x, y, w, h, on ? col : nD, { opacity: on ? 0.92 : 1 }) + S(`M${x + w / 2},${y} V${y + h} M${x},${y + h * 0.45} H${x + w}`, nC, 3) + R(x - 3, y + h, w + 6, 5, nL, { opacity: 0.6 });
  // 1: pitched slate roof with stacks
  near += P(`M-4,${H + 2} V${Y(72)} L26,${Y(132)} H306 L336,${Y(72)} V${H + 2}Z`, nR) + S(`M26,${Y(132)} H306`, nL, 4, { opacity: 0.8 });
  for (let i = 1; i < 4; i++) near += S(`M${26 - i * 7.5},${Y(132 - i * 15)} H${306 + i * 7.5}`, nL, 1.6, { opacity: 0.3 });
  near += P(`M150,${Y(84)} L158,${Y(116)} H206 L214,${Y(84)}Z`, WARM, { opacity: 0.8 }) + S(`M182,${Y(116)} V${Y(84)}`, nR, 3);
  near += T(84, Y(120), chimney(48, 74, 4)) + T(268, Y(120), chimney(36, 60, 3)) + T(98, Y(196), aerialH(92)) + T(264, Y(180), aerialX(84));
  near += R(-4, Y(72), 340, 74, nC) + R(-4, Y(72), 340, 5, nL, { opacity: 0.5 });
  // 2: tall block with fire escape and roof tank
  near += R(330, Y(262), 236, 264, nC) + R(322, Y(270), 252, 12, nC) + R(322, Y(270), 252, 4, nL, { opacity: 0.6 }) + R(330, Y(258), 14, 258, nL, { opacity: 0.25 });
  const pattern = [[1, 0, 1], [0, 1, 1], [1, 1, 0]];
  for (let f = 0; f < 3; f++) for (let c = 0; c < 3; c++) near += litWin(352 + c * 70, Y(232 - f * 76), 40, 50, pattern[f][c], (f + c) % 4 === 3 ? TEAL : WARM);
  let fe = '';
  for (let f = 0; f < 3; f++) {
    const y = Y(170 - f * 76);
    fe += S(`M386,${y} H548`, nL, 5) + S(`M386,${y - 24} H548`, nL, 2.5); for (let x = 386; x <= 548; x += 18) fe += S(`M${x},${y} V${y - 24}`, nL, 2);
    if (f < 2) fe += S(`M408,${y + 2} L512,${y + 74} M408,${y - 20} L512,${y + 52}`, nL, 2.5) + [0, 1, 2, 3, 4].map(i => S(`M${420 + i * 20},${y + 10 + i * 14} v-20`, nL, 1.6)).join('');
  }
  fe += S(`M420,${Y(18)} V${Y(-40)} M440,${Y(18)} V${Y(-40)}`, nL, 2.5);
  near += fe;
  near += T(500, Y(274), S('M-26,2 L-22,-36 M26,2 L22,-36 M-24,-14 L24,-30 M24,-14 L-24,-30', nC, 4) + R(-34, -84, 68, 50, nC, {}, 4) + P('M-38,-84 L0,-104 L38,-84Z', nC) + R(-34, -84, 10, 50, nL, { opacity: 0.5 }) + S('M-34,-62 H34', nL, 2, { opacity: 0.5 }));
  near += T(366, Y(274), aerialH(70));
  // 3: low flat roof with shed, washing line and a cat
  near += R(566, Y(96), 340, 100, nC) + R(560, Y(104), 352, 12, nC) + R(560, Y(104), 352, 4, nL, { opacity: 0.6 });
  near += T(640, Y(104), R(-40, -56, 80, 58, nC) + P('M-48,-54 L-40,-74 L48,-62 L48,-54Z', nR) + litWin(-22, -44, 26, 24, true)) + T(864, Y(104), chimney(40, 64, 3));
  near += S(`M700,${Y(104)} V${Y(190)} M836,${Y(104)} V${Y(190)}`, nC, 4) + S(`M700,${Y(186)} Q768,${Y(170)} 836,${Y(186)}`, nL, 1.6);
  near += P(`M716,${Y(181)} h24 l4,34 h-30Z`, nL, { opacity: 0.8 }) + P(`M756,${Y(177)} h30 v20 h-8 v18 h-14 v-18 h-8Z`, nL, { opacity: 0.65 }) + P(`M800,${Y(180)} h18 v40 h-18Z`, nL, { opacity: 0.8 });
  near += T(596, Y(116), P('M-16,2 Q-18,-14 -6,-16 L-4,-26 L1,-20 L6,-20 L11,-27 L12,-14 Q16,-6 12,2Z', nD) + S('M-14,0 Q-30,-2 -28,-18', nD, 4));
  // neon rooftop sign
  near += S(`M760,${Y(104)} V${Y(104) + 0} M930,${Y(60)} V${Y(60)}`, nC, 1);
  // 4: bridge parapet with a lamp row
  near += R(906, Y(64), 740, 68, nC) + R(906, Y(64), 740, 5, nL, { opacity: 0.55 });
  for (let x = 924; x < 1640; x += 16) near += R(x, Y(98), 4, 36, nC);
  near += R(906, Y(102), 740, 6, nC);
  for (let x = 980; x <= 1580; x += 150) {
    near += R(x - 12, Y(112), 24, 50, nC, {}, 3) + R(x - 4, Y(250), 8, 140, nC) + S(`M${x},${Y(248)} q0,-26 20,-26 q16,0 16,14`, nC, 5) + R(x - 9, Y(190), 18, 6, nC, {}, 2);
    near += P(`M${x + 26},${Y(260)} l10,-10 l10,10 l-4,22 h-12Z`, nC) + P(`M${x + 29},${Y(256)} h14 l-3,16 h-8Z`, '#ffe6a8');
    nglow += C(x + 36, Y(248), 13, '#ffd27a');
  }
  // 5: pitched roof with dormer
  near += P(`M1640,${H + 2} V${Y(84)} L1672,${Y(150)} H1876 L1908,${Y(84)} V${H + 2}Z`, nR) + S(`M1672,${Y(150)} H1876`, nL, 4, { opacity: 0.8 });
  for (let i = 1; i < 4; i++) near += S(`M${1672 - i * 8},${Y(150 - i * 16.5)} H${1876 + i * 8}`, nL, 1.6, { opacity: 0.3 });
  near += T(1730, Y(84), R(-30, -52, 60, 54, nC) + P('M-38,-50 L0,-78 L38,-50Z', nC) + litWin(-16, -42, 32, 30, true, '#ff9ac0')) + T(1840, Y(140), chimney(44, 70, 4)) + T(1852, Y(214), aerialX(80)) + T(1690, Y(140), aerialH(60));
  near += R(1640, Y(84), 270, 86, nC) + R(1640, Y(84), 270, 5, nL, { opacity: 0.5 });
  // 6: flat roof with vents and a neon sign
  near += R(1906, Y(112), 146, 116, nC) + R(1900, Y(120), 152, 12, nC) + R(1900, Y(120), 152, 4, nL, { opacity: 0.6 });
  near += T(1950, Y(120), S('M0,2 V-30 Q0,-42 12,-42', nC, 9)) + T(2010, Y(120), chimney(30, 40, 2));
  near += S(`M588,${Y(196)} V${Y(104)} M688,${Y(196)} V${Y(104)}`, nC, 4) + R(580, Y(250), 116, 60, nD) + R(580, Y(250), 116, 60, 'none', { stroke: nC, strokeWidth: 4 });
  nglow += ring(612, Y(220), 16, 16, PINK, 3.5) + S(`M640,${Y(234)} h42 M640,${Y(220)} h30 M640,${Y(206)} h42`, TEAL, 3.5);
  for (const [x, hh, on] of [[40, 36, 1], [120, 36, 0], [250, 36, 1], [1930, 60, 1], [1990, 60, 0]]) near += litWin(x, Y(hh + 26), 30, 34, !!on);

  return {
    far: layer({ body: far, glow, haze: hz, hazeFrom: 0.72, hazeMax: 0.6, blur: 4 }),
    mid: layer({ body: mid, glow: mglow, haze: hz, hazeFrom: 0.74, hazeMax: 0.5, blur: 5 }),
    near: layer({ body: near, glow: nglow, haze: hz, hazeFrom: 0.88, hazeMax: 0.18, blur: 9 }),
  };
}

// =============================================================== FUTURE (New Croydon, 2491)
function future(era) {
  const hz = era.haze;
  const CY = '#6ff0ea', MG = '#ff5aa8', AM = '#ffc866';
  // ---- far: immense glass towers with light bands
  const fA = '#2c7399', fB = '#225e88', fL = '#58bcd6', fBand = '#9af0f4';
  const r0 = rng('futfar');
  /** Tapered tower: base width w0, top width w1, height h, optional lean of the top. */
  const tower = (w0, w1, h, top, c, bands, lean = 0) => {
    const xl = y => -w0 / 2 + (w0 - w1) / 2 * (-y / h) + lean * (-y / h), xr = y => w0 / 2 - (w0 - w1) / 2 * (-y / h) + lean * (-y / h);
    let s = P(`M${n(xl(0))},4 L${n(xl(-h))},${-h} L${n(xr(-h))},${-h} L${n(xr(0))},4Z`, c);
    if (top === 'slant') s += P(`M${n(xl(-h))},${-h + 1} L${n(xr(-h))},${n(-h - w1 * 0.7)} L${n(xr(-h))},${-h + 1}Z`, c);
    if (top === 'spire') s += P(`M${n(lean - w1 * 0.16)},${-h + 1} L${n(lean)},${n(-h - 70)} L${n(lean + w1 * 0.16)},${-h + 1}Z`, c) + R(lean - w1 * 0.3, -h - 10, w1 * 0.6, 11, c);
    if (top === 'round') s += E(lean, -h, w1 / 2, w1 * 0.34, c);
    if (top === 'step') s += R(lean - w1 * 0.32, -h - 30, w1 * 0.64, 32, c) + R(lean - w1 * 0.14, -h - 54, w1 * 0.28, 26, c);
    if (bands) {
      s += P(`M${n(xl(0))},4 L${n(xl(-h))},${-h} L${n(xl(-h) + w1 * 0.22)},${-h} L${n(xl(0) + w0 * 0.22)},4Z`, fL, { opacity: 0.22 });
      for (let y = -h + 12; y < -8; y += r0.range(14, 30)) { const a = xl(y) + 3, b = xr(y) - 3; s += R(a, y, b - a, r0.chance(0.2) ? 4 : 2, fBand, { opacity: r0.range(0.2, 0.6) }); }
      if (r0.chance(0.6)) s += S(`M${n((xl(0) + xr(0)) / 2 + w0 * 0.16)},0 L${n((xl(-h) + xr(-h)) / 2 + w1 * 0.16)},${-h + 4}`, fBand, 1.6, { opacity: 0.35 });
    }
    return s;
  };
  let far = R(-4, Y(84), W + 8, 88, fA), glow = '';
  for (const [x, w0, w1, h] of [[90, 150, 110, 180], [380, 200, 120, 220], [700, 130, 100, 160], [980, 220, 140, 236], [1330, 160, 110, 190], [1600, 190, 130, 214], [1900, 150, 100, 170]]) far += T(x, H, tower(w0, w1, h, 'none', fA, false));
  const spec = [[40, 70, 44, 216, 'slant'], [170, 96, 60, 262, 'step'], [290, 56, 40, 180, 'round'], [450, 110, 54, 292, 'spire', 6], [575, 64, 48, 206, 'slant'], [660, 84, 70, 150, 'none'], [800, 76, 40, 250, 'round', -5],
    [900, 60, 46, 190, 'step'], [1060, 130, 60, 280, 'slant', 8], [1190, 70, 50, 226, 'spire'], [1300, 90, 74, 170, 'none'], [1420, 66, 40, 262, 'round'], [1540, 104, 70, 216, 'step'], [1690, 80, 36, 296, 'spire', -6], [1800, 70, 54, 196, 'slant'], [1930, 96, 60, 240, 'round'], [2010, 54, 40, 170, 'none']];
  for (const [x, w0, w1, h, top, lean] of spec) far += T(x, H, tower(w0, w1, h, top, fB, true, lean || 0));
  for (const [x1, x2, hh] of [[170, 290, 150], [800, 900, 160], [1420, 1540, 180], [1060, 1190, 130]]) far += R(x1, Y(hh), x2 - x1, 7, fB) + R(x1, Y(hh), x2 - x1, 2, fBand, { opacity: 0.4 });
  glow += [[450, 362], [1690, 366], [1190, 296]].map(([x, hh]) => C(x + (x === 450 ? 6 : x === 1690 ? -6 : 0), Y(hh), 3.5, '#ff8aa8')).join('');

  // ---- mid: sky-lanes, antenna spires, holo-rings, a transit tube
  const mC = '#153a62', mD = '#0e2a4a', mL = '#2c6c96', mW = '#7ae8ee';
  const rm = rng('futmid');
  let mid = '', mglow = '';
  // traffic streaks (behind the buildings)
  const lane = (hh, dir, col, seed) => { const r = rng(seed); let s = ''; for (let x = r.range(0, 120); x < W; x += r.range(130, 300)) { const len = r.range(50, 120), y = Y(hh) + r.range(-5, 5); s += R(dir > 0 ? x - len : x, y - 1.5, len, 3, `url(#${dir > 0 ? 'stR' : 'stL'}${col})`); mglow += E(x + dir * 3, y, 5, 2.5, col === 'c' ? '#d8ffff' : col === 'm' ? '#ffd0e4' : '#fff0c8'); } return s; };
  mid += lane(338, 1, 'c', 'l1') + lane(300, -1, 'm', 'l2') + lane(366, -1, 'a', 'l3') + lane(262, 1, 'c', 'l4');
  const block = (w, h, kind, seed) => {
    const r = rng(seed); let s = R(-w / 2, -h, w, h + 4, mC);
    if (kind === 'slant') s += P(`M${-w / 2},${-h + 1} L${w / 2},${-h - w * 0.4} V${-h + 1}Z`, mC);
    if (kind === 'dome') s += P(`M${-w / 2},${-h + 1} A${w / 2},${w * 0.36} 0 0 1 ${w / 2},${-h + 1}Z`, mC) + S(`M${-w * 0.25},${-h} Q${-w * 0.2},${-h - w * 0.26} 0,${-h - w * 0.36} M${w * 0.25},${-h} Q${w * 0.2},${-h - w * 0.26} 0,${-h - w * 0.36}`, mL, 2, { opacity: 0.6 });
    if (kind === 'fin') s += P(`M${-w / 2},${-h + 1} L${-w / 2},${-h - 40} L${-w * 0.2},${-h + 1}Z`, mC) + R(w * 0.1, -h - 16, w * 0.3, 18, mC);
    s += R(-w / 2, -h - (kind === 'fin' ? 40 : 0), 5, h + (kind === 'fin' ? 40 : 0), mL, { opacity: 0.5 });
    for (let y = -h + 16; y < -14; y += 15) if (r.chance(0.7)) { const a = r.range(-w / 2 + 8, 0), b = r.range(8, w / 2 - a - 6); s += R(a, y, b, 3, mW, { opacity: r.range(0.25, 0.7) }); }
    return s;
  };
  const spire = h => P(`M-7,4 L-2.5,${-h} L2.5,${-h} L7,4Z`, mC) + [0.5, 0.66, 0.8].map(f => S(`M${-16 * (1 - f) - 4},${-h * f} H${16 * (1 - f) + 4}`, mC, 3)).join('') + C(0, -h * 0.5 - 8, 9, mC) + S(`M-7,4 L-2.5,${-h}`, mL, 1.6, { opacity: 0.7 });
  const GB = 104;
  const blocks = [[60, 130, 150, 'slant'], [210, 110, 110, 'dome'], [330, 80, 190, 'fin'], [520, 150, 96, 'none'], [640, 76, 170, 'slant'], [760, 120, 124, 'dome'], [930, 90, 204, 'fin'], [1050, 130, 100, 'none'], [1200, 100, 166, 'slant'],
    [1340, 150, 120, 'dome'], [1480, 70, 150, 'none'], [1590, 110, 186, 'fin'], [1740, 130, 110, 'slant'], [1880, 90, 160, 'dome'], [1990, 100, 96, 'none']];
  for (const [x, hh] of [[330, 270], [930, 278], [1590, 262], [1200, 240], [640, 240]]) { mid += T(x + 10, Y(GB), spire(hh)); mglow += C(x + 10, Y(GB + hh + 2), 4, MG); }
  for (const [x, w, hh, kind] of blocks) mid += T(x, Y(GB), block(w, hh, kind, 'blk' + x));
  // holo-rings and a floating holo panel
  mglow += ring(340, Y(GB + 214), 58, 12, CY, 3) + ring(340, Y(GB + 236), 40, 8, CY, 2.5) + ring(1600, Y(GB + 214), 50, 10, MG, 3) + ring(940, Y(GB + 240), 44, 9, AM, 2.5);
  mglow += ring(1420, Y(330), 82, 24, CY, 3.5) + ring(1420, Y(330), 54, 15, MG, 2.5);
  mid += E(1420, Y(330), 82, 24, CY, { opacity: 0.1 });
  mid += R(1056, Y(GB + 196), 96, 60, CY, { opacity: 0.16 }, 4) + R(1066, Y(GB + 186), 50, 6, CY, { opacity: 0.6 }) + R(1066, Y(GB + 172), 76, 6, CY, { opacity: 0.45 }) + R(1066, Y(GB + 158), 34, 6, MG, { opacity: 0.6 }) + C(1130, Y(GB + 156), 9, MG, { opacity: 0.5 });
  mglow += R(1056, Y(GB + 196), 96, 60, 'none', { stroke: CY, strokeWidth: 2 }, 4);
  // transit tube on pylons with a pod train
  for (let x = 128; x < W; x += 256) mid += P(`M${x - 12},${Y(GB) + 4} L${x - 5},${Y(GB + 66)} H${x + 5} L${x + 12},${Y(GB) + 4}Z`, mD) + R(x - 16, Y(GB + 72), 32, 8, mD, {}, 3);
  mid += R(-4, Y(GB + 84), W + 8, 13, mD) + R(-4, Y(GB + 84), W + 8, 3, mL, { opacity: 0.7 });
  mid += T(760, Y(GB + 84), R(-110, -22, 220, 22, mD, {}, 11) + R(-96, -17, 192, 6, mW, { opacity: 0.75 }, 3) + [-36, 36].map(x => R(x - 1.5, -22, 3, 22, mC)).join(''));
  mglow += R(646, Y(GB + 96), 6, 3, CY) + R(866, Y(GB + 96), 6, 3, MG);
  mid += R(-4, Y(GB), W + 8, GB + 4, mC) + R(-4, Y(GB), W + 8, 3, mL, { opacity: 0.5 });
  for (let x = 10; x < W; x += rm.range(40, 120)) mid += R(x, Y(rm.range(40, 92)), rm.range(14, 50), 3, mW, { opacity: rm.range(0.15, 0.45) });

  // ---- near: gantries, pipes, vent stacks with glow strips
  const nC = '#0b1a2e', nD = '#06101c', nL = '#24486c';
  let near = '', nglow = '';
  const DK = 66;
  // gantry
  const pylon = h => { let s = S(`M-17,4 V${-h} M17,4 V${-h}`, nC, 6); for (let y = 0; y > -h + 30; y -= 34) s += S(`M-17,${y} L17,${y - 34} M17,${y} L-17,${y - 34}`, nC, 3); return s + R(-26, -8, 52, 12, nC) + S(`M-20,4 V${-h}`, nL, 1.6, { opacity: 0.8 }); };
  near += T(310, Y(DK), pylon(214)) + T(900, Y(DK), pylon(214));
  let beam = S(`M270,${Y(DK + 244)} H940 M270,${Y(DK + 208)} H940`, nC, 7);
  for (let x = 270; x < 940; x += 37.2) beam += S(`M${n(x)},${Y(DK + 208)} L${n(x + 18.6)},${Y(DK + 244)} L${n(x + 37.2)},${Y(DK + 208)}`, nC, 3);
  near += beam + S(`M270,${Y(DK + 247)} H940`, nL, 2, { opacity: 0.9 });
  for (const [x, col, drop] of [[430, CY, 44], [605, AM, 70], [780, CY, 44]]) { near += S(`M${x},${Y(DK + 208)} v${drop}`, nC, 3) + R(x - 12, Y(DK + 208) + drop, 24, 16, nC, {}, 4); nglow += R(x - 8, Y(DK + 208) + drop + 11, 16, 4, col, {}, 2); }
  near += S(`M330,${Y(DK + 204)} Q470,${Y(DK + 120)} 606,${Y(DK + 176)} Q760,${Y(DK + 110)} 884,${Y(DK + 204)}`, nC, 3);
  // vent stacks
  const stack = (w, h, col) => {
    let s = R(-w / 2, -h, w, h + 4, nC) + R(-w / 2 - 6, -h - 4, w + 12, 12, nC, {}, 3) + R(-w / 2 - 4, -h * 0.5, w + 8, 9, nC, {}, 2) + R(-w / 2, -h + 8, 5, h - 8, nL, { opacity: 0.7 });
    for (let y = -h + 22; y < -h + 62; y += 10) s += R(-w * 0.2, y, w * 0.56, 4, nD);
    nglowLocal.push([w * 0.22, -h * 0.5 + 16, 4, h * 0.5 - 30, col]);
    return s;
  };
  let nglowLocal = [];
  for (const [x, w, hh, col] of [[1082, 62, 232, CY], [1160, 44, 164, MG], [1702, 72, 240, CY], [1792, 42, 130, AM]]) {
    nglowLocal = []; near += T(x, Y(DK), stack(w, hh, col));
    for (const [a, b, c, d, e] of nglowLocal) nglow += R(x + a, Y(DK) + b, c, d, e, {}, 2);
  }
  for (const [x, hh] of [[1082, DK + 232], [1702, DK + 240]]) near += [[6, -30, 20], [22, -62, 28], [50, -92, 34]].map(([a, b, r2]) => C(x + a, Y(hh) + b, r2, nL, { opacity: 0.3 })).join('');
  // pipe runs
  const pipe = (x1, x2, hh, w) => { let s = R(x1, Y(hh + w), x2 - x1, w, nC) + R(x1, Y(hh + w), x2 - x1, 3, nL, { opacity: 0.8 }); for (let x = x1 + 50; x < x2 - 20; x += 110) s += R(x - 5, Y(hh + w + 4), 10, w + 8, nC, {}, 2); return s; };
  near += pipe(930, 1700, DK + 30, 20) + pipe(1000, 1640, DK + 62, 14);
  near += S(`M1250,${Y(DK + 69)} V${Y(DK + 140)} Q1250,${Y(DK + 160)} 1270,${Y(DK + 160)} H1330`, nC, 14) + R(1243, Y(DK + 120), 14, 8, nL, { opacity: 0.6 });
  for (let x = 960; x < 1700; x += 185) near += R(x - 5, Y(DK + 30), 10, 32, nC);
  // spherical tank
  near += T(1400, Y(DK), S('M-52,4 L-36,-70 M52,4 L36,-70 M0,4 V-60', nC, 8) + C(0, -128, 74, nC) + P('M-74,-128 A74,74 0 0 1 -20,-199 A90,90 0 0 0 -52,-128 A90,90 0 0 0 -30,-66 A74,74 0 0 1 -74,-128Z', nL, { opacity: 0.4 }) + R(-76, -134, 152, 12, nC, {}, 3) + R(-76, -134, 152, 3, nL, { opacity: 0.8 }));
  for (let x = -60; x <= 60; x += 24) nglow += C(1400 + x, Y(DK + 128), 2.6, MG);
  // dish and railing through the seam
  near += T(1960, Y(DK), S('M0,4 V-80', nC, 8) + P('M-44,-120 Q-6,-64 44,-84 Q4,-92 -44,-120Z', nC) + S('M4,-92 L26,-126', nC, 3) + C(27, -128, 5, nC));
  nglow += C(1987, Y(DK + 128), 3, AM);
  for (let x = 1850; x <= W + 250; x += 40) near += R(x - 2, Y(DK + 40), 4, 42, nC);
  near += R(1850, Y(DK + 42), W + 250 - 1850, 4, nC) + R(1850, Y(DK + 22), W + 250 - 1850, 3, nC) + R(1850, Y(DK + 43), W + 250 - 1850, 1.6, nL, { opacity: 0.8 });
  // crates and deck
  near += R(100, Y(DK + 50), 70, 52, nC, {}, 4) + R(120, Y(DK + 90), 50, 42, nC, {}, 4) + R(100, Y(DK + 50), 70, 3, nL, { opacity: 0.7 }) + R(120, Y(DK + 90), 50, 3, nL, { opacity: 0.7 }) + R(520, Y(DK + 44), 90, 46, nC, {}, 4) + R(520, Y(DK + 44), 90, 3, nL, { opacity: 0.7 });
  nglow += R(112, Y(DK + 26), 20, 4, CY, {}, 2) + R(532, Y(DK + 22), 30, 4, MG, {}, 2);
  near += R(-4, Y(DK), W + 8, DK + 4, nC) + R(-4, Y(DK), W + 8, 3, nL, { opacity: 0.9 });
  for (let x = 0; x < W; x += 128) near += R(x, Y(DK - 4), 2, DK, nD) + R(x + 16, Y(DK - 16), 40, 4, nL, { opacity: 0.35 });
  for (let x = 64; x < W; x += 256) nglow += R(x, Y(DK - 30), 46, 3, CY, {}, 1.5);

  const defs = [['c', CY], ['m', MG], ['a', AM]].map(([k, col]) => linearGradient('stR' + k, [[0, col, 0], [1, col, 0.85]], 0, 0, 1, 0) + linearGradient('stL' + k, [[0, col, 0.85], [1, col, 0]], 0, 0, 1, 0)).join('');
  return {
    far: layer({ body: far, glow, haze: hz, hazeFrom: 0.7, hazeMax: 0.65, blur: 4 }),
    mid: layer({ body: mid, glow: mglow, haze: hz, hazeFrom: 0.74, hazeMax: 0.45, blur: 5, defs }),
    near: layer({ body: near, glow: nglow, haze: hz, hazeFrom: 0.88, hazeMax: 0.15, blur: 7 }),
  };
}

module.exports = { west, sixties, future };
