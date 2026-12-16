// Background layers for egypt (Pyramid Schemes, the Nile, 1250 BC). Same contract as env_bg_a/b:
// returns { far, mid, near } as finished SVG strings (2048x768, seamless in x, transparent sky).
const K = require('./env_bg_kit.cjs');
const { W, H, Y, ridge, under, frond, layer, P, R, S, T, n, rng, mix } = K;
const { circle, ellipse } = K.L;
const C = (x, y, r, fill, o = {}) => circle(x, y, r, { fill, ...o });
const E = (x, y, rx, ry, fill, o = {}) => ellipse(x, y, rx, ry, { fill, ...o });

/** Periodic run of flat-topped desert cliffs (mesas). Returns { svg, hAt } like jagged(). */
function mesas(seed, base, amp, nP, fill, lit, strata) {
  const r = rng(seed), pts = [[0, base]], faces = [];
  for (let i = 0; i < nP; i++) {
    const x0 = i / nP * W, sw = W / nP, h = base + amp * r.range(0.45, 1);
    const a = x0 + sw * r.range(0.08, 0.2), b = a + sw * r.range(0.08, 0.14), c = x0 + sw * r.range(0.62, 0.78), d = c + sw * r.range(0.08, 0.16);
    const step = r.chance(0.5) ? [[b + (c - b) * 0.4, h], [b + (c - b) * 0.42, h - amp * 0.18], [c, h - amp * 0.18]] : [[c, h]];
    pts.push([a, base + amp * r.range(0, 0.12)], [b, h], ...step, [d, base + amp * r.range(0, 0.1)]);
    faces.push([[a, base], [b, h], [b + sw * 0.05, h], [a + sw * 0.07, base]]);
  }
  pts.push([W, base]);
  let s = P(`M0,${H + 2} ` + pts.map(p => `L${n(p[0])},${n(Y(p[1]))}`).join(' ') + ` L${W},${H + 2}Z`, fill);
  for (const f of faces) s += P('M' + f.map(p => `${n(p[0])},${n(Y(p[1]))}`).join(' L') + 'Z', lit, { opacity: 0.55 });
  const hAt = x => { x = ((x % W) + W) % W; for (let i = 1; i < pts.length; i++) if (x <= pts[i][0]) { const [x1, h1] = pts[i - 1], [x2, h2] = pts[i]; return h1 + (h2 - h1) * (x - x1) / Math.max(1e-6, x2 - x1); } return base; };
  if (strata) for (const k of [0.35, 0.6]) { let d = ''; for (let x = 0; x <= W; x += 16) d += `${x ? 'L' : 'M'}${x},${n(Y(Math.min(hAt(x) - 6, base + amp * k)))}`; s += S(d, strata, 3, { opacity: 0.45 }); }
  return { svg: s, hAt };
}
/** A pyramid on its base line: lit west face, shaded east face, optional gilded cap. */
const pyramid = (w, h, lit, sh, cap) => P(`M${-w / 2},0 L0,${-h} L${w / 2},0Z`, sh) + P(`M${-w / 2},0 L0,${-h} L${w * 0.1},0Z`, lit)
  + (cap ? P(`M${-w * 0.06},${-h * 0.88} L0,${-h} L${w * 0.06},${-h * 0.88}Z`, cap) : '');
/** Date palm: curved trunk and a crown of comb fronds. */
function palm(h, lean, col, trunk, seed, k = 1) {
  const r = rng(seed);
  let s = S(`M0,6 Q${n(lean * 0.2)},${n(-h * 0.55)} ${n(lean)},${n(-h)}`, trunk, 9 * k);
  for (let i = 0; i < 9; i++) {
    const a = (-176 + i * 21 + r.range(-6, 6)) * Math.PI / 180, len = r.range(62, 86) * k, ex = Math.cos(a) * len, ey = Math.sin(a) * len * 0.5 + 26 * k;
    s += frond(`M${n(lean)},${n(-h)} Q${n(lean + ex * 0.55)},${n(-h + Math.sin(a) * len * 0.8 - 10 * k)} ${n(lean + ex)},${n(-h + ey)}`, col, 15 * k, '3 3.5');
  }
  return s + C(lean, -h, 8 * k, col);
}
/** Papyrus clump: stems with fan-shaped umbels. */
function papyrus(seed, hgt, col, head, k = 1) {
  const r = rng(seed); let s = '';
  for (let i = 0; i < 7; i++) {
    const x = r.range(-26, 26) * k, h = hgt * r.range(0.6, 1), lean = x * 0.5 + r.range(-10, 10);
    s += S(`M${n(x * 0.3)},4 Q${n(x * 0.5)},${n(-h * 0.5)} ${n(lean)},${n(-h)}`, col, 3.5 * k);
    const R0 = r.range(12, 17) * k; let d = `M${n(lean)},${n(-h + 2)}`;
    for (let j = 0; j <= 8; j++) { const a = (-160 + j * 17.5) * Math.PI / 180, rr = R0 * (j % 2 ? 0.8 : 1); d += ` L${n(lean + Math.cos(a) * rr)},${n(-h + Math.sin(a) * rr)}`; }
    s += P(d + 'Z', head);
  }
  for (let i = 0; i < 5; i++) { const x = r.range(-20, 20) * k; s += P(`M${n(x - 5 * k)},4 Q${n(x)},${n(-16 * k)} ${n(x + r.range(-10, 10) * k)},${n(-30 * k)} Q${n(x + 3 * k)},${n(-12 * k)} ${n(x + 5 * k)},4Z`, col); }
  return s;
}

function egypt(era) {
  const hz = era.haze;

  // ---- far: desert cliffs, dunes, the pyramid field, a thin green line of the valley
  const fA = '#e2cc9e', fB = '#d8bf8e', fC = '#c9ad7c', fL = '#f2e2bc', fG = '#a8ae80', fGd = '#949c70';
  const r0 = rng('egyfar');
  const cliffs = mesas('egycliff', 150, 70, 5, fA, fL, fC);
  let far = cliffs.svg;
  const dune = ridge('egydune', 96, 26, [1, 2, 3]);
  // pyramids: the great three, and a far pair
  for (const [x, w, h, cap] of [[1180, 380, 236, '#f6e6a8'], [1450, 300, 186, null], [1640, 168, 104, null], [330, 210, 128, null], [470, 150, 92, null]])
    far += T(x, Y(dune(x) - 10), pyramid(w, h, fL, fC, cap));
  far += T(1180, Y(dune(1180) - 10), P('M-190,0 L-150,-14 L-110,0Z', fC, { opacity: 0.6 }));
  far += under(dune, fB);
  for (let i = 0; i < 10; i++) { const x = r0.range(0, W); far += E(x, Y(dune(x) - 6), r0.range(80, 160), 6, fL, { opacity: 0.45 }); }
  // the valley: a low band of fields and tiny palms
  const vb = ridge('egyvalley', 46, 6, [2, 3, 5]);
  far += under(vb, fG);
  for (let x = 10; x < W; x += r0.range(18, 46)) { const y = Y(vb(x)) + 2, hh = r0.range(22, 38); far += S(`M${n(x)},${n(y)} L${n(x + 2)},${n(y - hh)}`, fGd, 3) + E(x + 2, y - hh, 11, 4, fGd) + E(x - 3, y - hh + 3, 7, 3, fGd); }

  // ---- mid: pylon temple, hypostyle colonnade, obelisks, sphinx avenue, palms, a mudbrick village
  const mC = '#c6a272', mD = '#a48256', mL = '#dcbf8c', mW = '#b89868', mG = '#74925a', mGd = '#5a7646', mTr = '#8e7250', mBr = '#ae845a', mBrD = '#8e6a48', mFlag = '#5a74c0';
  const g = ridge('egymid', 112, 18, [1, 2, 3]);
  const rm = rng('egymid2');
  let mid = '';
  // pylon gate with flagstaffs
  const tower = sx => P(`M${sx * 30},0 L${sx * 38},-196 L${sx * 156},-196 L${sx * 170},0Z`, mC) + R(Math.min(sx * 34, sx * 160), -206, 126, 12, mL) + P(`M${sx * 150},-196 L${sx * 170},0 L${sx * 130},0 L${sx * 118},-196Z`, mD, { opacity: sx > 0 ? 0.5 : 0 })
    + [-160, -130, -100].map(y => R(Math.min(sx * 60, sx * 138), y, 78, 3, mD, { opacity: 0.55 })).join('') + R(sx > 0 ? 70 : -110, -88, 40, 60, mD, { opacity: 0.35 }, 3);
  let pylon = tower(-1) + tower(1) + R(-34, -142, 68, 142, mC) + R(-38, -150, 76, 12, mL) + R(-18, -112, 36, 112, mD);
  for (const x of [-128, -72, 72, 128]) pylon += R(x - 3, -262, 6, 262, mTr) + P(`M${x + 3},-258 l34,8 l-34,8Z`, mFlag);
  mid += T(560, Y(g(560)) + 4, pylon);
  // hypostyle colonnade: papyrus-bundle columns, sky between them
  let hall = R(-210, -170, 420, 18, mC) + R(-210, -176, 420, 7, mL) + R(-210, -10, 420, 16, mC);
  for (let x = -190; x <= 190; x += 47.5) hall += R(x - 11, -150, 22, 142, mL) + R(x + 3, -150, 8, 142, mW, { opacity: 0.9 }) + P(`M${x - 11},-150 Q${x - 22},-162 ${x - 16},-168 L${x + 16},-168 Q${x + 22},-162 ${x + 11},-150Z`, mC) + R(x - 14, -40, 28, 6, mD, { opacity: 0.5 });
  mid += T(1260, Y(g(1260)), hall);
  // obelisk pair before the pylon
  const obel = h => P(`M-12,0 L-8,${-h} L0,${-h - 16} L8,${-h} L12,0Z`, mL) + P(`M2,0 L4,${-h} L0,${-h - 16} L8,${-h} L12,0Z`, mD, { opacity: 0.45 });
  mid += T(360, Y(g(360)), obel(230)) + T(760, Y(g(760)), obel(214));
  // sphinx avenue
  const sphinx = P('M-34,0 L-34,-14 Q-30,-24 -14,-24 L14,-26 L18,-44 Q22,-52 30,-48 L34,-36 L36,-26 L44,-18 L46,0Z', mC) + R(-40, -2, 92, 8, mD);
  for (const x of [850, 930, 1010]) mid += T(x, Y(g(x)), sphinx);
  // mudbrick village with a domed granary
  const house = (w, h, seed) => { const r = rng(seed); return R(-w / 2, -h, w, h + 6, r.chance(0.5) ? mBr : mBrD) + R(-w / 2 - 3, -h - 6, w + 6, 8, mBrD) + R(-6, -h * 0.55, 12, h * 0.55 + 2, '#7a5a3e') + (r.chance(0.6) ? R(w * 0.2, -h * 0.75, 9, 7, '#7a5a3e') : '') + R(w / 2 - w * 0.3, -h, w * 0.3, h, '#7a5a3e', { opacity: 0.2 }); };
  for (const [x, w, hh] of [[1640, 70, 54], [1706, 58, 76], [1772, 80, 48], [1860, 62, 62], [96, 64, 52], [-10, 70, 66]]) mid += T(x, Y(g(x)), house(w, hh, 'h' + x));
  mid += T(1818, Y(g(1818)), P('M-30,6 L-30,-34 Q-30,-70 0,-74 Q30,-70 30,-34 L30,6Z', mBr) + R(-8, -20, 16, 26, '#7a5a3e'));
  mid += under(g, mC);
  for (const [x, hh, ln, s2] of [[220, 200, 16, 1], [262, 168, -18, 0.85], [980, 186, 12, 0.95], [1530, 210, -14, 1], [1572, 172, 18, 0.85], [1960, 196, 10, 1], [2000, 160, -16, 0.8]])
    mid += T(x, Y(g(x)), palm(hh, ln, rm.chance(0.5) ? mG : mGd, mTr, 'palm' + x, s2));
  for (let i = 0; i < 16; i++) { const x = rm.range(0, W), rr = rm.range(12, 22); mid += C(x, Y(g(x) + rr * 0.1), rr, mGd) + E(x - 4, Y(g(x) + rr * 0.5), rr * 0.6, rr * 0.34, mG, { opacity: 0.55 }); }

  // ---- near: reeds and papyrus, mudbrick walls, scaffolding and a ramp with a block on a sledge
  const nC = '#7c5e40', nD = '#5c4430', nL = '#9e7e5a', nG = '#4e6a34', nGl = '#6a8846', nHead = '#7c9a4e', nWood = '#6a4c30', nRope = '#a88a5a';
  const ng = ridge('egynear', 56, 10, [1, 2, 4]);
  const rn = rng('egynear2');
  let near = '';
  // scaffold: poles, ledgers, braces, a plank walk, and a block being hauled up the ramp
  let sc = '';
  for (const x of [-160, -80, 0, 80, 160]) sc += R(x - 5, -250, 10, 256, nWood);
  for (const y of [-246, -170, -92]) sc += R(-176, y, 352, 9, nWood) + R(-176, y - 4, 352, 5, nL, { opacity: 0.4 });
  for (const [x0, y0, x1, y1] of [[-160, -92, -80, -170], [-80, -170, 0, -246], [0, -92, 80, -170], [80, -170, 160, -246], [-160, -170, -80, -246], [80, -92, 160, -170]]) sc += S(`M${x0},${y0} L${x1},${y1}`, nWood, 5);
  for (const [x, y] of [[-160, -92], [-80, -170], [0, -246], [80, -170], [160, -92], [0, -92]]) sc += R(x - 8, y - 4, 16, 14, nRope);
  sc += R(-176, -260, 352, 8, nD);
  near += T(1320, Y(ng(1320)), sc);
  near += T(1180, Y(ng(1180)), P('M-180,6 L-180,-24 L90,-160 L140,-160 L140,6Z', nC) + P('M-180,-24 L90,-160 L96,-152 L-174,-16Z', nL, { opacity: 0.5 })
    + T(-30, -100, R(-40, -46, 80, 46, nL) + R(-40, -46, 80, 8, '#bca07a') + R(-46, 0, 92, 7, nWood) + S('M46,-30 L120,-62', nRope, 3), 1, false, -27));
  // mudbrick enclosure wall with a gate
  let wall = R(-220, -120, 440, 126, nC) + R(-220, -128, 440, 10, nL, { opacity: 0.55 });
  for (let y = -110; y < 0; y += 16) for (let x = -220 + ((y / 16) % 2 ? 0 : 20); x < 220; x += 40) wall += R(x, y, 38, 2.5, nD, { opacity: 0.45 });
  wall += P('M-40,6 L-40,-70 Q0,-96 40,-70 L40,6Z', nD) + R(-52, -90, 104, 14, nL);
  near += T(420, Y(ng(420)), wall);
  // stacked casing blocks and a shaduf by the water
  near += T(780, Y(ng(780)), R(-90, -44, 84, 46, nL) + R(-4, -44, 84, 46, nC) + R(-50, -90, 84, 46, nC) + R(-90, -44, 84, 6, '#bca07a', { opacity: 0.7 }) + R(-50, -90, 84, 6, '#bca07a', { opacity: 0.7 }));
  near += T(1760, Y(ng(1760)), R(-6, -150, 12, 156, nWood) + R(-30, -150, 60, 10, nWood) + S('M-120,-100 L130,-190', nWood, 7) + C(-120, -100, 18, nC) + S('M130,-190 L130,-60', nRope, 2.5) + P('M118,-60 L142,-60 L138,-40 L122,-40Z', nC));
  // palms and reeds in front
  for (const [x, hh, ln] of [[40, 330, 24], [1010, 300, -20], [1960, 340, 18]]) near += T(x, Y(ng(x)), palm(hh, ln, nG, nWood, 'npalm' + x, 1.5));
  for (const [x, hh, s2] of [[150, 150, 1.4], [660, 120, 1.2], [930, 140, 1.3], [1560, 160, 1.4], [1880, 130, 1.2], [2030, 120, 1.1]]) near += T(x, Y(ng(x)), papyrus('pap' + x, hh, rn.chance(0.5) ? nG : nGl, nHead, s2));
  near += under(ng, nC);
  for (let x = 0; x < W; x += rn.range(14, 30)) { const y = Y(ng(x)) + 2, k = rn.range(18, 40); near += P(`M${n(x - 4)},${n(y)} Q${n(x - 2)},${n(y - k * 0.6)} ${n(x + rn.range(-8, 8))},${n(y - k)} Q${n(x + 2)},${n(y - k * 0.5)} ${n(x + 4)},${n(y)}Z`, rn.chance(0.5) ? nG : nGl); }

  return {
    far: layer({ body: far, haze: hz, hazeFrom: 0.7, hazeMax: 0.75 }),
    mid: layer({ body: mid, haze: hz, hazeFrom: 0.7, hazeMax: 0.55 }),
    near: layer({ body: near, haze: hz, hazeFrom: 0.86, hazeMax: 0.22 }),
  };
}

module.exports = { egypt };
