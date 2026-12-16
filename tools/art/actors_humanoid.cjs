// Parametric humanoid: one generator, every two-legged character is a config (see actors_cast.cjs).
// Sheet layout and anchors are the contract in docs/ART_PIPELINE.md ("Humanoid sheet, 512x256").
//
// Local frames used by the part painters (origin = the joint the runtime rotates about):
//   head  : neck pivot. Skull centre (2,-26), radius ~26. Faces right (3/4 view).
//   torso : neck. Shoulder (0,8), hip (0,52).
//   arms  : shoulder -> elbow (0,30); elbow -> hand (0,30).
//   legs  : hip -> knee (0,38); knee -> ankle (0,30), sole y = 40, toe to +x.
//   shield: centre.   held item: grip, pointing +x.
const L = require('./lib.cjs');
const A = require('./actors_lib.cjs');
const { PAL, OUTLINE, shade, mix, rng } = L;
const { P, S, F, D, HL, dot, G, rot, tr, glow, cell } = A;

const METAL = '#9aa9ba', STEEL_D = '#5d6b7c', BONE = PAL.bone, DARK = '#241710';
const HC = { x: 2, y: -26, r: 25.5 };
const rad = d => d * Math.PI / 180;
/** Point on a circle round the skull centre; angles are screen-clockwise, 0 = right, 270 = top. */
const AP = (deg, rr = 27) => [HC.x + rr * Math.cos(rad(deg)), HC.y + rr * Math.sin(rad(deg))];
const pt = p => `${L.n(p[0])},${L.n(p[1])}`;
/** Closed shape: clockwise arc round the skull from a0 to a1, then back along `inner` points. */
function arcShape(a0, a1, inner, rr = 27) {
  const large = ((a1 - a0 + 360) % 360) > 180 ? 1 : 0;
  return `M${pt(AP(a0, rr))}A${rr},${rr} 0 ${large} 1 ${pt(AP(a1, rr))}` + inner.map(p => 'L' + pt(p)).join('') + 'Z';
}

// ================================================================ FACE
function face(f = {}, skin) {
  const o = [], ey = -25 + (f.ey || 0), e1 = 9, e2 = 20.5, col = f.eyeCol || OUTLINE;
  const eyes = f.eyes || 'dot';
  if (eyes === 'dot') o.push(dot(e1, ey, 3.3, col), dot(e2, ey, 2.9, col));
  else if (eyes === 'wide') o.push(S(P.ell(e1, ey, 5, 5.5), '#fff', { sw: 2, op: 0 }), S(P.ell(e2, ey, 4.2, 5), '#fff', { sw: 2, op: 0 }), dot(e1 + 1, ey, 2.4, col), dot(e2 + 1, ey, 2.2, col));
  else if (eyes === 'closed') o.push(D(`M${e1 - 4},${ey}q4,4 8,0`, col, 2.5), D(`M${e2 - 3.5},${ey}q3.5,4 7,0`, col, 2.5));
  else if (eyes === 'squint') o.push(D(`M${e1 - 4},${ey}h8`, col, 3), D(`M${e2 - 3.5},${ey}h7`, col, 3));
  else if (eyes === 'glint') o.push(dot(e1, ey, 3, f.glint || '#fff3d0'), dot(e2, ey, 2.6, f.glint || '#fff3d0'));
  const by = ey - 7.5, bc = f.browCol || OUTLINE, bw = f.browW || 3;
  const B = { angry: [[-5, -2.5, 4.5, 2], [-3.5, 2, 4.5, -2]], worried: [[-5, 2, 4.5, -2.5], [-3.5, -2.5, 4.5, 1.5]], flat: [[-5, 0, 4.5, 0], [-3.5, 0, 4.5, 0]], smug: [[-5, 1, 4.5, 1.5], [-3.5, -3, 4.5, -4]], sad: [[-5, 1.5, 4.5, -1.5], [-3.5, -1.5, 4.5, 1.5]] }[f.brow === undefined ? 'flat' : f.brow];
  if (B) o.push(D(`M${e1 + B[0][0]},${by + B[0][1]}L${e1 + B[0][2]},${by + B[0][3]}`, bc, bw), D(`M${e2 + B[1][0]},${by + B[1][1]}L${e2 + B[1][2]},${by + B[1][3]}`, bc, bw));
  if (f.nose !== false) {
    const big = f.nose === 'big' ? 1.5 : 1;
    o.push(F(`M23,-23L27,-23q${6 * big},3 ${3.5 * big},${8 * big}q-2,2.5 -7,1Z`, skin), D(`M27.2,-23q${6 * big},3 ${3.5 * big},${8 * big}q-2,2.5 -6,1`, OUTLINE, 2.5));
    o.push(F(`M27,-17q${3 * big},0 ${3 * big},${3 * big}l-4,1Z`, A.SHADE_COL, 0.18));
  }
  if (f.mouth === 'grin') o.push(D('M9,-11q7,5 14,0', OUTLINE, 2.5));
  else if (f.mouth === 'frown') o.push(D('M10,-9q6,-4 12,-1', OUTLINE, 2.5));
  else if (f.mouth === 'o') o.push(S(P.ell(16, -10, 3, 3.5), '#5a2a22', { sw: 2, op: 0 }));
  else if (f.mouth === 'line') o.push(D('M11,-10h10', OUTLINE, 2.5));
  if (f.cheek) o.push(dot(4, -15, 4.5, '#e86a5a', 0.35));
  if (f.paint) o.push(D('M3,-18L24,-18', f.paint, 3.5), D('M5,-13L20,-13', f.paint, 2.5));
  if (f.scar) o.push(D('M3,-36L8,-16', '#8a4a3a', 2));
  return o.join('');
}

// ================================================================ HAIR / BEARDS  -> { back, front }
const HAIR = {
  none: () => ({}),
  short: c => ({ front: S(arcShape(150, 318, [[14, -41], [2, -40], [-5, -33], [-6, -22], [-13, -15]]), c) + HL('M-12,-46q8,-6 16,-5', 2.5, 0.25) }),
  bowl: c => ({ front: S(arcShape(140, 335, [[20, -37], [-1, -36], [-3, -17], [-14, -9]]), c) + HL('M-12,-46q8,-6 16,-5', 2.5, 0.25) }),
  slick: c => ({ front: S(`M${pt(AP(150))}A27,27 0 0 1 ${pt(AP(250))}Q10,-60 26,-48Q14,-46 4,-42L-6,-32L-7,-22L-13,-15Z`, c) + HL('M-8,-48q10,-7 22,-3', 2.5, 0.3) }),
  quiff: c => ({ front: S(`M${pt(AP(150))}A27,27 0 0 1 ${pt(AP(240))}Q6,-68 30,-58Q36,-50 26,-40Q14,-46 2,-40L-6,-32L-7,-22L-13,-15Z`, c) + HL('M-6,-50q12,-10 26,-4', 2.5, 0.3) }),
  curly: c => ({ front: S(`M${pt(AP(150))}q-6,-6 -1,-11q-5,-7 2,-12q-2,-9 7,-11q3,-8 12,-6q7,-6 14,0q9,-2 11,6q6,3 4,9q-8,-4 -14,-1q-8,-2 -14,2L-5,-30L-6,-22L-13,-15Z`, c) }),
  wild: (c, seed = 'wild') => {
    const r = rng(seed), pts = [];
    for (let a = 118; a <= 322; a += 12) pts.push(AP(a, ((a - 118) / 12) % 2 ? 28 : r.range(36, 43)));
    return { back: S(P.poly([[-10, -10], ...pts, [10, -40]]), c), front: S(arcShape(160, 318, [[16, -42], [8, -37], [0, -41], [-5, -33], [-8, -24], [-14, -16]]), c, { op: 0 }) };
  },
  tonsure: c => ({ front: S(`M${pt(AP(128))}A27,27 0 0 1 ${pt(AP(236))}Q-12,-38 -7,-30L-6,-22Q-8,-12 -13,-6Z`, c) + S('M2,-45Q14,-50 27,-41L27,-36Q14,-43 3,-39Z', c, { op: 0 }) }),
  bun: c => ({ back: S(P.ell(-20, -46, 10, 10), c), front: HAIR.short(c).front }),
  topknot: c => ({ back: S(P.ell(-2, -58, 8, 9), c) + D('M-9,-52h14', '#e8dfc4', 3), front: HAIR.short(c).front }),
  ponytail: c => ({ back: S('M-20,-40Q-44,-40 -40,-10Q-34,-4 -30,-12Q-32,-28 -18,-30Z', c), front: HAIR.short(c).front }),
  long: c => ({ back: S(P.blob([[-24, -40], [-30, -18], [-28, 6], [-12, 10], [-6, -6], [-4, -30]]), c), front: HAIR.bowl(c).front }),
  bob: c => ({ back: S(P.blob([[-26, -40], [-31, -16], [-22, -2], [-6, -6], [-4, -30]]), c), front: S(arcShape(150, 338, [[22, -34], [12, -38], [0, -36], [-3, -17], [-12, -8]], 27.5), c) + HL('M-12,-46q8,-6 16,-5', 2.5, 0.3) }),
  beehive: c => ({ back: S(P.blob([[-26, -20], [-31, -52], [-24, -82], [0, -96], [24, -84], [31, -56], [27, -40], [0, -30]]), c) + HL('M-18,-74q6,-12 18,-14', 3, 0.3) + D('M-22,-62q24,-10 48,0', shade(c, -0.25), 2) + D('M-12,-82q14,-6 28,0', shade(c, -0.25), 2), front: S(arcShape(150, 332, [[18, -38], [6, -42], [-3, -34], [-5, -18], [-13, -10]]), c, { op: 0 }) }),
  mohawk: c => ({ back: S('M-24,-34Q-30,-66 -6,-70Q20,-74 30,-52L20,-46Q8,-56 -8,-52Z', c), front: S(arcShape(170, 300, [[6, -44], [-6, -36], [-10, -24]]), shade(c, -0.3), { op: 0 }) }),
  sweep: c => ({ front: S(`M${pt(AP(150))}A27,27 0 0 1 ${pt(AP(260))}Q22,-62 38,-40Q30,-34 24,-36Q14,-44 2,-40L-6,-32L-7,-22L-13,-15Z`, c) + HL('M-4,-50q14,-8 28,2', 2.5, 0.35) }),
};
const BEARD = {
  full: (c, len = 0) => S(`M-9,-20C-13,-4 -6,${7 + len} 9,${7 + len}C23,${7 + len} 29,-4 27.5,-17C23,-12 19,-11 15,-12C7,-10 -2,-12 -9,-20Z`, c),
  bushy: (c, len = 8) => S(`M-10,-22q-8,8 -5,16q-3,8 4,12q2,${6 + len} 10,${4 + len}q6,6 10,-1q8,-1 8,-9q6,-6 4,-14q-3,-6 -6,-8q-4,5 -8,4q-8,2 -17,-4Z`, c),
  goatee: c => S('M11,-10Q10,2 18,5Q25,2 24,-10Q17,-7 11,-10Z', c, { op: 0 }),
  stache: c => S('M8,-14Q14,-20 19,-15Q24,-20 31,-13Q25,-10 20,-12Q14,-9 8,-14Z', c, { op: 0, sw: 2.5 }),
  walrus: c => S('M7,-15Q13,-21 19,-16Q25,-21 31,-15Q33,-6 28,-4Q25,-10 19,-10Q13,-10 10,-3Q5,-6 7,-15Z', c, { op: 0, sw: 2.5 }),
  chops: c => S('M-9,-28Q-12,-8 4,-4Q8,-10 4,-14Q-2,-18 -3,-28Z', c, { op: 0 }),
  stubble: c => F('M-6,-14Q4,4 18,2Q28,-2 27,-14Q18,-6 6,-8Z', c, 0.25),
};

// ================================================================ HEADGEAR  -> { back, front, noSkull, noFace }
const feather = (x, y, ang, len, c, w = 8) => tr(rot(S(`M0,0Q${-w},${-len * 0.5} 0,${-len}Q${w},${-len * 0.5} 0,0Z`, c, { sw: 2.5, op: 0.18 }) + D(`M0,-2L0,${-len + 3}`, shade(c, -0.3), 1.5), ang, 0, 0), x, y);
const plume = (x, y, c, s = 1) => tr(S(`M0,2Q${-6 * s},${-22 * s} ${-26 * s},${-26 * s}Q${-44 * s},${-26 * s} ${-46 * s},${-6 * s}Q${-34 * s},${-16 * s} ${-26 * s},${-10 * s}Q${-12 * s},${-6 * s} ${-6 * s},4Z`, c) + D(`M${-8 * s},${-10 * s}q${-10 * s},${-10 * s} ${-26 * s},${-6 * s}`, shade(c, -0.25), 2), x, y);
function cowboy(c, o = {}) {
  const band = o.band || shade(c, -0.4), h = o.h || 24, bw = o.brim || 44, tilt = o.tilt ?? 5;
  const crown = S(`M-17,-42Q-20,${-42 - h} -5,${-42 - h}Q2,${-38 - h} 9,${-42 - h}Q23,${-42 - h} 21,-42Z`, c) + F(P.rr(-17, -48, 38, 6, 0), band) + D('M-17,-48h38', OUTLINE, 2);
  const brim = S(`M${2 - bw},-46Q-28,-37 2,-38Q32,-37 ${2 + bw},-47Q32,-31 2,-31Q-28,-31 ${2 - bw},-46Z`, c) + HL(`M${-bw + 14},-39q12,3 26,3`, 2, 0.3);
  return { front: rot(crown + brim, tilt, 2, -40) };
}
const GEAR = {
  none: () => ({}),
  cap: (c, trim) => ({ front: S(P.dome(2, -26, 27.5, 27.5, -31), c) + S(P.rr(-17, -34, 13, 24, 6), c, { op: 0 }) + D('M-10,-12Q4,2 18,-4', shade(c, -0.3), 2.5) + D('M-12,-50Q-6,-40 -8,-32M6,-53Q8,-44 8,-32', shade(c, -0.25), 2) + (trim ? F(P.rr(-25, -35, 54, 4, 2), trim) + D('M-25,-31h54', OUTLINE, 2) : '') }),
  straw: (c = '#e3c46e') => ({ front: S(P.dome(2, -40, 19, 18, -40), c) + F(P.rr(-17, -46, 38, 5, 0), '#8a5a3c') + S(P.ell(2, -39, 41, 6.5), c) + D('M-30,-39q32,5 64,0', shade(c, -0.25), 2) + HL('M-12,-52q6,-4 12,-4', 2.5, 0.35) }),
  bycocket: (c, fc = PAL.white) => ({ back: feather(-8, -50, -50, 34, fc), front: S('M-25,-33Q-22,-62 6,-58Q22,-56 30,-45L54,-35Q34,-29 20,-32L-25,-31Z', c) + D('M-25,-33Q-10,-42 20,-32', shade(c, -0.3), 2.5) + HL('M-14,-50q8,-6 18,-4', 2.5, 0.3) }),
  floppy: (c, band = PAL.gold, fc = '#3a9a8a') => ({ back: feather(18, -50, -62, 44, fc, 10), front: S(P.blob([[-27, -37], [-36, -54], [-18, -70], [10, -68], [31, -57], [32, -42], [6, -39]]), c) + S(P.rr(-25, -43, 55, 8, 3), band, { op: 0 }) + HL('M-22,-58q8,-8 22,-7', 3, 0.3) + dot(20, -39, 3, PAL.red) }),
  greathelm: (o = {}) => {
    const m = o.metal || METAL, trim = o.trim || PAL.brass;
    return { noSkull: true, back: o.plume ? plume(0, -52, o.plume, 1.15) : '', front: S('M-23,-50Q2,-59 27,-50L30,-4Q30,2 23,2L-18,2Q-25,2 -25,-4Z', m, { inner: F(P.rr(12, -60, 6, 70), trim) + F(P.rr(-30, -32, 70, 5), trim) + D('M12,-60v70M18,-60v70M-30,-32h70M-30,-27h70', OUTLINE, 2), hi: HL('M-17,-44Q-18,-28 -18,-12', 3, 0.4) }) + S(P.rr(1, -32, 29, 6, 2.5), DARK, { op: 0, sw: 2 }) + dot(9, -29, 1.6, '#fff3d0') + dot(22, -29, 1.5, '#fff3d0') + [[5, -16], [5, -9], [24, -16], [24, -9]].map(q => dot(q[0], q[1], 1.6, OUTLINE)).join('') };
  },
  openHelm: (o = {}) => {
    const m = o.metal || METAL, trim = o.trim || PAL.brass, s = [], b = [];
    if (o.plume) b.push(plume(-2, -52, o.plume, o.plumeS || 1.1));
    if (o.horns) b.push(S('M-14,-48Q-34,-56 -32,-80Q-20,-66 -6,-56Z', o.horns), S('M16,-50Q34,-58 34,-84Q20,-70 8,-56Z', o.horns));
    s.push(S(`M-25,-30A27.5,27.5 0 0 1 29,-30L29,-30L-3,-30L-3,-8Q-10,-2 -22,-4Q-27,-14 -25,-30Z`, m, { hi: HL('M-16,-44Q-8,-52 4,-52', 3, 0.4) }));
    s.push(S(P.rr(-26, -36, 56, 6.5, 2), trim, { op: 0 }));
    if (o.nasal !== false) s.push(S(P.rr(16.5, -34, 5.5, 17, 2), m, { op: 0, sw: 2.5 }));
    if (o.cheek) s.push(S('M-5,-31L7,-31Q10,-16 4,-4L-5,-7Z', m, { sw: 2.5 }));
    if (o.neck) s.push(S('M-24,-10L-36,-2L-34,-9L-26,-18Z', m, { sw: 2.5, op: 0 }));
    if (o.crown) s.push(S('M-24,-37L-26,-52L-15,-44L-7,-56L2,-45L11,-56L19,-44L30,-52L28,-37Z', o.crown, { op: 0.15 }) + dot(2, -41, 2.5, PAL.red) + dot(-13, -41, 2, PAL.blue) + dot(17, -41, 2, PAL.blue));
    if (o.crest) s.unshift(S('M-27,-34Q-32,-70 2,-71Q30,-71 30,-44L23,-47Q20,-59 2,-59Q-17,-59 -19,-36Z', o.crest) + D('M-22,-56L-15,-50M-10,-66L-6,-57M4,-69L4,-59M18,-66L14,-57', shade(o.crest, -0.3), 2));
    return { back: b.join(''), front: s.join('') };
  },
  gladiator: (o = {}) => {
    const m = o.metal || PAL.brass, cr = o.crest || PAL.red, hi = o.h || 1;
    return { noFace: true, back: S(`M-20,-48Q-26,${-74 * hi} -4,${-80 * hi}Q20,${-80 * hi} 24,-50Z`, cr) + D(`M-12,-56L-12,${-66 * hi}M-2,-56L-2,${-72 * hi}M8,-56L8,${-70 * hi}M17,-54L17,${-62 * hi}`, shade(cr, -0.3), 2), front: S(P.dome(2, -26, 27.5, 27.5, -33), m, { hi: HL('M-16,-46Q-8,-53 4,-53', 3, 0.45) }) + S('M-3,-34L30,-34L31,-10Q28,3 16,3L2,3Q-4,-4 -3,-34Z', shade(m, -0.08), { inner: [[4, -27], [11, -27], [18, -27], [25, -27], [4, -19], [11, -19], [18, -19], [25, -19], [7, -11], [14, -11], [21, -11], [10, -4], [17, -4]].map(q => dot(q[0], q[1], 2.3, DARK)).join('') }) + S(P.ell(3, -34, 39, 7), m, { hi: HL('M-28,-36q14,-4 30,-4', 2.5, 0.45) }) + (o.gem ? dot(20, -34, 3, o.gem) : '') };
  },
  laurel: (c = '#8aa040') => ({ front: [[-22, -30, 60], [-21, -40, 40], [-15, -48, 20], [-6, -53, 0], [5, -54, -20], [15, -51, -40], [22, -45, -60]].map(q => rot(S(P.ell(q[0], q[1], 6.5, 3.4), c, { sw: 2, op: 0 }), q[2] - 60, q[0], q[1])).join('') }),
  headband: (c, tail = true) => ({ back: tail ? S('M-24,-36Q-38,-34 -40,-22L-34,-24Q-32,-30 -24,-30Z', c, { sw: 2.5, op: 0 }) : '', front: S(`M${pt(AP(196, 27))}A27,27 0 0 1 ${pt(AP(338, 27))}L${pt(AP(350, 27))}A27,27 0 0 0 ${pt(AP(184, 27))}Z`, c, { op: 0, sw: 2.5 }) }),
  bandband: c => ({ front: S('M-24,-38Q2,-46 28,-36L28,-30Q2,-40 -24,-31Z', c, { op: 0, sw: 2.5 }) }),
  cowboy,
  bowler: (c, band) => ({ front: S(P.dome(2, -42, 21, 21, -42), c, { hi: HL('M-10,-56q5,-5 12,-5', 3, 0.3) }) + F(P.rr(-19, -48, 42, 5), band || shade(c, -0.4)) + S(P.rr(-28, -44.5, 60, 6.5, 3.2), c, { op: 0 }) }),
  tophat: (c, band = PAL.red, h = 40) => ({ front: rot(S(`M-16,-43L-19,${-43 - h}Q2,${-47 - h} 23,${-43 - h}L20,-43Z`, c, { hi: HL(`M-12,-50L-14,${-38 - h}`, 3, 0.25) }) + F(P.rr(-17, -53, 38, 8), band) + D('M-17,-53h37', OUTLINE, 2) + S(P.rr(-29, -45.5, 62, 6.5, 3.2), c, { op: 0 }), -4, 2, -42) }),
  slouch: c => ({ front: rot(S('M-17,-41Q-18,-60 -2,-62Q16,-64 21,-43Z', c) + S('M-40,-36Q-20,-44 2,-41Q24,-42 36,-52Q44,-50 40,-42Q24,-32 2,-33Q-22,-32 -40,-36Z', c) + D('M-12,-46q14,-4 30,0', shade(c, -0.3), 2), 3, 2, -40) }),
  trilby: (c, band, o = {}) => ({ front: rot(S('M-18,-42L-16,-59Q-6,-65 2,-60Q10,-65 20,-58L22,-42Z', c, { hi: HL('M-11,-56q5,-4 10,-3', 2.5, 0.3) }) + F(P.rr(-18, -49, 40, 6), band || shade(c, -0.45)) + D('M-18,-49h40', OUTLINE, 2) + S(o.up ? 'M-30,-44Q2,-36 34,-45L36,-39Q2,-30 -30,-38Z' : 'M-29,-41Q2,-35 36,-37L37,-42Q2,-46 -29,-46Z', c, { op: 0 }), o.tilt ?? 6, 2, -42) }),
  flatcap: c => ({ front: S('M-25,-35Q-25,-56 4,-56Q24,-55 31,-44L42,-38Q42,-34 34,-34L-25,-33Z', c, { hi: HL('M-14,-48q8,-5 18,-4', 2.5, 0.3) }) + D('M30,-44Q24,-38 14,-36', shade(c, -0.35), 2) + dot(4, -55, 2.5, shade(c, -0.3)) }),
  hardhat: (c = '#f2c230') => ({ front: S('M-25,-36A27,23 0 0 1 29,-36Z', c, { hi: HL('M-16,-48Q-8,-56 4,-56', 3.5, 0.5) }) + S('M-4,-59h12v23h-12Z', c, { op: 0, sw: 2.5 }) + S(P.rr(-28, -39, 70, 6.5, 3), c, { op: 0.1 }) }),
  skullmask: (o = {}) => {
    const c = o.bone || BONE, fs = o.feathers || ['#7a2e4a', '#e86a30', '#6e7a2c'];
    return { noSkull: true, back: feather(-16, -44, -75, 44, fs[0], 10) + feather(-10, -50, -50, 48, fs[1], 10) + feather(-2, -54, -28, 44, fs[2], 10) + S('M-10,-44Q-26,-60 -22,-84Q-12,-72 0,-54Z', c) + S('M14,-50Q22,-70 40,-78Q34,-62 24,-48Z', c), front: S(P.blob([[-25, -22], [-23, -46], [0, -57], [22, -50], [33, -32], [41, -12], [33, -1], [18, -6], [2, -4], [-14, -8]]), c, { hi: HL('M-14,-44q8,-7 18,-7', 3, 0.5) }) + S(P.ell(8, -30, 6.5, 7.5), DARK, { op: 0, sw: 2 }) + S(P.ell(23, -28, 5.5, 6.5), DARK, { op: 0, sw: 2 }) + dot(9, -29, 2, '#ff9a3a') + dot(24, -27, 1.8, '#ff9a3a') + F('M33,-18l5,2l-5,5Z', DARK) + D('M4,-5v6M11,-6v6M18,-7v6M25,-5v5', OUTLINE, 2) + D('M-18,-34q-4,10 0,20', shade(c, -0.25), 2) };
  },
  chiefskull: (o = {}) => {
    const c = o.bone || BONE, fc = o.crest || '#e86a30';
    return { back: S('M-18,-50Q-30,-90 -2,-98Q8,-80 4,-56Z', fc) + S('M-2,-54Q0,-96 26,-96Q26,-76 14,-54Z', shade(fc, -0.15)) + S('M-16,-44Q-50,-48 -56,-84Q-34,-66 -14,-56Z', c), front: S('M-26,-30A28,28 0 0 1 30,-30L32,-24L-26,-24Z', c, { hi: HL('M-16,-46Q-8,-53 6,-53', 3, 0.5) }) + S('M-22,-25l5,9l5,-9ZM-9,-25l5,9l5,-9ZM20,-25l5,9l5,-9Z', c, { op: 0, sw: 2.5 }) + S(P.ell(-4, -40, 5, 5.5), DARK, { op: 0, sw: 2 }) + S(P.ell(16, -41, 5, 5.5), DARK, { op: 0, sw: 2 }) + S('M18,-46Q52,-48 60,-88Q36,-72 12,-58Z', c, { hi: HL('M24,-52q18,-6 28,-22', 2.5, 0.45) }) + D('M30,-56l4,6M40,-64l5,5', shade(c, -0.3), 2) };
  },
};

/** The mercenary's hood: face in shadow, two eye glints. Options tweak it per outfit. */
function hood(c, o = {}) {
  const lining = o.lining || DARK, skin = o.skin || PAL.skin[1], s = [];
  const tail = o.tail === false ? [] : [[-36, -18], [-45, -10], [-36, -3]];
  const shape = P.blob([[22, -53], [2, -58], [-17, -53], [-28, -38], [-30, -22], ...tail, [-23, -2], [-27, 9], [-12, 16], [8, 18], [23, 13], [26, 3], [28, -8], [31, -24], [29, -42]]);
  s.push(S(shape, c, { inner: o.inner || '', hi: HL('M-18,-44Q-10,-53 4,-54', 3, 0.3) }));
  s.push(D('M-22,-3Q0,6 25,2', shade(c, -0.32), 2.5));
  if (o.trim) s.push(D('M-25,10Q-10,17 8,18Q20,16 24,12', o.trim, 3));
  s.push(S(P.blob([[12, -45], [24, -38], [27.5, -24], [25, -10], [14, -4], [3, -9], [-1, -24], [3, -38]]), lining, { op: 0, inner: o.noChin ? '' : F(P.ell(15, -2, 15, 12), skin) + F(P.ell(13, -15, 16, 6), A.SHADE_COL, 0.35) + D('M14,-9h8', OUTLINE, 2, 0.7) }));
  if (!o.noEyes) s.push(dot(11, -25, 3, o.glint || '#fff3d0'), dot(21.5, -25, 2.6, o.glint || '#fff3d0'));
  if (o.brow) s.push(D('M6,-32L14,-29.5M18,-29.5L25,-32', o.glint || '#fff3d0', 2, 0.6));
  return s.join('');
}

// ================================================================ HEAD
function head(h) {
  if (h.custom) return h.custom;
  const o = [], gear = h.gear || {}, hair = h.hair || {}, skin = h.skin;
  o.push(gear.back || '', hair.back || '');
  if (!gear.noSkull) {
    o.push(S(P.ell(HC.x, HC.y, HC.r, HC.r), skin, { dx: 3, dy: 4, op: 0.16 }));
    if (h.ear !== false) o.push(S(P.ell(-9, -21, 4.5, 6), shade(skin, -0.1), { sw: 2.5, op: 0 }));
    if (!gear.noFace) o.push(face(h.face, skin));
    o.push(h.beard || '', hair.front || '');
  }
  o.push(gear.front || '', h.over || '');
  return o.join('');
}

// ================================================================ TORSO
/** Torso outline + geometry for the given build. */
function torsoGeo(b) {
  const w = (b.w || 18) + 3, belly = b.belly || 0, xl = -w + 1, xr = w + 2, top = -3, bot = 61;
  const d = `M${xl},8Q${xl},${top} ${xl + 10},${top}L${xr - 10},${top}Q${xr},${top} ${xr},8C${xr + belly * 0.5},20 ${xr + belly * 1.3},46 ${xr - 1},55Q${xr - 1},${bot} ${xr - 8},${bot}L${xl + 8},${bot}Q${xl},${bot} ${xl},53Z`;
  return { d, w, xl, xr, belly, cx: 5, top, bot };
}
// Overlays: functions (geo) -> svg, drawn clipped inside the torso shape.
const T = {
  belt: (c = PAL.leather, y = 43, h = 6, buckle = PAL.brass) => g => F(P.rr(-40, y, 90, h), c) + D(`M-40,${y}h90M-40,${y + h}h90`, OUTLINE, 2) + (buckle ? S(P.rr(g.cx + 2, y - 1.5, 8, h + 3, 1.5), buckle, { sw: 2, op: 0 }) : ''),
  rope: (y = 43) => g => D(`M-40,${y + 2}h90`, OUTLINE, 6) + D(`M-40,${y + 2}h90`, PAL.rope, 3.5) + D(`M${g.cx + 6},${y + 3}q-3,10 1,16M${g.cx + 8},${y + 3}q4,8 2,14`, OUTLINE, 5) + D(`M${g.cx + 6},${y + 3}q-3,10 1,16M${g.cx + 8},${y + 3}q4,8 2,14`, PAL.rope, 2.5),
  strap: (c = PAL.leather, w = 7) => g => `<path d="M${g.xl - 3},-2L${g.xr + 4},${42}" stroke="${OUTLINE}" stroke-width="${w + 4}"/><path d="M${g.xl - 3},-2L${g.xr + 4},${42}" stroke="${c}" stroke-width="${w}"/>`,
  halves: (a, b) => g => F(P.rr(-40, -10, 40 + g.cx, 90), a) + F(P.rr(g.cx, -10, 50, 90), b) + D(`M${g.cx},-10v90`, OUTLINE, 2),
  quarters: (a, b) => g => F(P.rr(-40, -10, 40 + g.cx, 34), a) + F(P.rr(g.cx, -10, 50, 34), b) + F(P.rr(-40, 24, 40 + g.cx, 60), b) + F(P.rr(g.cx, 24, 50, 60), a) + D(`M${g.cx},-10v90M-40,24h90`, OUTLINE, 2),
  panel: (c, x0, x1, line = true) => g => F(P.rr(x0, -10, x1 - x0, 90), c) + (line ? D(`M${x0},-10v90M${x1},-10v90`, OUTLINE, 2) : ''),
  bands: (c = METAL, y0 = 4, y1 = 44, step = 8) => g => { let s = F(P.rr(-40, y0, 90, y1 - y0), c); for (let y = y0; y <= y1 + 0.1; y += step) s += D(`M-40,${y}h90`, OUTLINE, 2); for (let y = y0; y < y1; y += step) s += HL(`M${g.xl + 5},${y + 2.5}h10`, 2, 0.5); return s + D(`M${g.cx + 1},${y0}v${y1 - y0}`, STEEL_D, 2) + [0, 1, 2, 3, 4].map(i => dot(g.cx + 1, y0 + 4 + i * step, 1.5, PAL.brass)).join(''); },
  plate: (c = METAL, trim = PAL.brass) => g => F(P.rr(-40, -10, 90, 90), c) + HL(`M${g.xl + 5},6Q${g.xl + 4},20 ${g.xl + 7},34`, 3.5, 0.5) + D(`M${g.xl + 2},30Q${g.cx},40 ${g.xr},28`, STEEL_D, 2) + D(`M${g.cx + 2},2Q${g.cx + 5},18 ${g.cx + 2},33`, STEEL_D, 2) + (trim ? F(P.rr(-40, 40, 90, 5), trim) + D('M-40,40h90M-40,45h90', OUTLINE, 2) + F(P.rr(-40, -6, 90, 5), trim) + D('M-40,-1h90', OUTLINE, 2) : ''),
  quilt: c => g => { let s = ''; for (let i = -6; i < 8; i++) s += D(`M${i * 10},-10l50,80M${i * 10},-10l-50,80`, c, 1.5, 0.7); return s; },
  fur: (c, spots, skin) => g => F(P.poly([[g.xl - 4, -8], [g.xl + 12, -8], [g.xr + 6, 26], [g.xr + 6, 80], [g.xl - 4, 80]]), c) + D(P.open([[g.xl + 12, -6], [g.xl + 18, 2], [g.xl + 19, 8], [g.xl + 26, 12], [g.xl + 27, 19], [g.xr - 2, 22], [g.xr + 6, 27]]), OUTLINE, 2.5) + (spots ? [[g.xl + 7, 12], [g.xl + 14, 30], [g.xl + 6, 44], [g.cx + 4, 36], [g.cx + 8, 52], [g.xl + 14, 54]].map(q => dot(q[0], q[1], 2.8, spots)).join('') : D(`M${g.xl + 6},20l3,7M${g.xl + 14},36l3,7M${g.cx + 3},32l3,7M${g.cx - 4},50l3,6M${g.cx + 9},48l3,6`, shade(c, -0.3), 2)),
  toga: (c, stripe) => g => F(P.poly([[g.xl - 4, -8], [g.xl + 14, -8], [g.xr + 6, 30], [g.xr + 6, 46], [g.xl - 4, 30]]), shade(c, 0.25)) + (stripe ? `<path d="M${g.xl + 14},-8L${g.xr + 6},30" stroke="${stripe}" stroke-width="6" fill="none"/>` : '') + D(`M${g.xl + 14},-8L${g.xr + 6},30`, OUTLINE, 2) + D(`M${g.xl + 2},4Q${g.cx},22 ${g.xr},38M${g.xl},16Q${g.cx - 4},34 ${g.xr - 4},48M${g.xl + 3},36Q${g.cx - 2},50 ${g.cx + 6},60`, shade(c, -0.25), 2),
  suit: (shirt = PAL.white, tie = PAL.red, btn) => g => { const x = g.cx + 2; return F(P.poly([[x - 9, -6], [x + 9, -6], [x + 1, 26]]), shirt) + S(P.poly([[x - 2, -3], [x + 3, -3], [x + 4, 16], [x + 0.5, 22], [x - 3, 16]]), tie, { sw: 2, op: 0 }) + D(`M${x - 9},-6L${x + 1},26L${x + 9},-6`, OUTLINE, 2.5) + D(`M${x + 1},26v40`, OUTLINE, 2) + dot(x + 4, 34, 2, btn || OUTLINE) + dot(x + 4, 44, 2, btn || OUTLINE); },
  open: (shirt, o = {}) => g => { const x = g.cx + 1; return F(P.rr(x - 7, -10, 15, 90), shirt) + D(`M${x - 7},-10v90M${x + 8},-10v90`, OUTLINE, 2.5) + (o.buttons === false ? '' : [6, 16, 26, 36].map(y => dot(x + 0.5, y, 1.7, o.btn || OUTLINE)).join('')) + (o.tie ? S(P.poly([[x - 2, -3], [x + 3, -3], [x + 4, 18], [x + 0.5, 24], [x - 3, 18]]), o.tie, { sw: 2, op: 0 }) : ''); },
  hivis: (stripe = '#f4f0d8') => g => F(P.rr(g.xl + 5, -10, 6, 90), stripe) + F(P.rr(g.xr - 12, -10, 6, 90), stripe) + F(P.rr(-40, 30, 90, 6), stripe) + D(`M${g.xl + 5},-10v40M${g.xl + 11},-10v40M${g.xr - 12},-10v40M${g.xr - 6},-10v40M-40,30h90M-40,36h90`, OUTLINE, 1.5, 0.6),
  rings: (c1, c2) => g => [[g.xl + 9, 10, 9], [g.cx + 8, 30, 10], [g.xl + 8, 48, 8]].map(q => `<circle cx="${q[0]}" cy="${q[1]}" r="${q[2]}" fill="${c1}"/><circle cx="${q[0]}" cy="${q[1]}" r="${q[2] * 0.5}" fill="${c2}"/>`).join(''),
  hstripes: (c, step = 10, h = 5, y0 = 0) => g => { let s = ''; for (let y = y0; y < 70; y += step) s += F(P.rr(-40, y, 90, h), c); return s; },
  vstripes: (c, step = 6, w = 1.5) => g => { let s = ''; for (let x = -36; x < 40; x += step) s += D(`M${x},-10v90`, c, w, 0.8); return s; },
  dynamite: () => g => { let s = ''; for (let i = 0; i < 4; i++) { const x = g.xl + 4 + i * 8.6; s += S(P.rr(x, 10, 7.5, 28, 2.5), '#d8402e', { sw: 2, op: 0.15 }) + D(`M${x + 3.7},10q1,-6 5,-7`, '#3a2a1a', 1.8); } return s + F(P.rr(-40, 19, 90, 5), '#3a2a22') + F(P.rr(-40, 28, 90, 4), '#3a2a22'); },
  ribs: (c = BONE) => g => S(P.rr(g.xl + 3, 1, g.w * 2 - 5, 40, 9), c, { sw: 2.5, inner: [9, 17, 25, 33].map(y => D(`M${g.xl},${y}Q${g.cx},${y + 5} ${g.xr},${y}`, OUTLINE, 2.5)).join('') }) + D(`M${g.cx + 1},3v36`, OUTLINE, 2.5),
  shell: (c, line) => g => F(P.rr(-40, -10, 90, 56), c) + D(`M${g.xl},12Q${g.cx},20 ${g.xr},10M${g.xl},28Q${g.cx},36 ${g.xr},26M${g.cx - 6},-4v48M${g.cx + 8},-4v48`, line || shade(c, -0.35), 2.5) + D('M-40,46h90', OUTLINE, 2),
  mail: (c = '#59606c') => g => { let s = F(P.rr(-40, -10, 90, 90), c); for (let y = 2; y < 62; y += 6) for (let x = -34 + (y % 12 ? 3 : 0); x < 40; x += 6) s += D(`M${x},${y}q2,3 4,0`, shade(c, 0.35), 1.3); return s; },
  harlequin: (a, b) => g => { let s = F(P.rr(-40, -10, 90, 90), a); for (let j = -1; j < 6; j++) for (let i = -4; i < 5; i++) s += F(P.poly([[i * 12 + (j % 2 ? 6 : 0), j * 12 - 6], [i * 12 + 6 + (j % 2 ? 6 : 0), j * 12], [i * 12 + (j % 2 ? 6 : 0), j * 12 + 6], [i * 12 - 6 + (j % 2 ? 6 : 0), j * 12]]), b); return s; },
  wraps: c => g => [0, 9, 18, 27, 36, 45, 54].map((y, i) => D(`M-40,${y + (i % 2 ? 4 : -2)}L50,${y + (i % 2 ? -3 : 5)}`, c, 2)).join(''),
  emblem: (kind, c, y = 20, s = 1) => g => {
    const x = g.cx + 1; let d;
    if (kind === 'chevron') d = `M${x - 9},${y + 5}L${x},${y - 6}L${x + 9},${y + 5}L${x + 9},${y + 11}L${x},${y}L${x - 9},${y + 11}Z`;
    else if (kind === 'diamond') d = `M${x},${y - 9}L${x + 8},${y}L${x},${y + 9}L${x - 8},${y}Z`;
    else if (kind === 'star') { const p = []; for (let i = 0; i < 10; i++) { const a = rad(-90 + i * 36), r = (i % 2 ? 4 : 9.5) * s; p.push([x + r * Math.cos(a), y + r * Math.sin(a)]); } d = P.poly(p); }
    else if (kind === 'thorn') d = `M${x - 8},${y + 9}Q${x - 2},${y} ${x - 9},${y - 9}Q${x + 4},${y - 6} ${x + 1},${y + 1}Q${x + 9},${y - 4} ${x + 9},${y - 10}Q${x + 13},${y + 6} ${x - 8},${y + 9}Z`;
    else if (kind === 'sun') return dot(x, y, 6 * s, c) + [0, 45, 90, 135, 180, 225, 270, 315].map(a => D(`M${x + 8 * s * Math.cos(rad(a))},${y + 8 * s * Math.sin(rad(a))}L${x + 11.5 * s * Math.cos(rad(a))},${y + 11.5 * s * Math.sin(rad(a))}`, c, 2.5)).join('');
    else if (kind === 'eagle') d = `M${x},${y - 6}Q${x - 6},${y - 10} ${x - 13},${y - 5}Q${x - 8},${y - 3} ${x - 5},${y + 2}L${x},${y + 9}L${x + 5},${y + 2}Q${x + 8},${y - 3} ${x + 13},${y - 5}Q${x + 6},${y - 10} ${x},${y - 6}Z`;
    else if (kind === 'bolt') d = `M${x + 3},${y - 10}L${x - 6},${y + 2}L${x},${y + 2}L${x - 3},${y + 11}L${x + 7},${y - 2}L${x + 1},${y - 2}Z`;
    else d = P.ell(x, y, 6 * s);
    return S(d, c, { sw: 2, op: 0 });
  },
  light: (x, y, r, c) => g => dot(x, y, r + 1.5, OUTLINE) + dot(x, y, r, c) + dot(x - r * 0.3, y - r * 0.3, r * 0.35, '#fff', 0.8),
  lines: (d, c = OUTLINE, w = 2) => g => D(d, c, w),
  raw: fn => fn,
};

/** t: { col, over: [T...], skirt: {len, col, flare, split, hem, tails}, top: svg (unclipped, on top), under: svg } */
function torso(t, b) {
  const g = torsoGeo(b), o = [];
  if (t.under) o.push(typeof t.under === 'function' ? t.under(g) : t.under);
  if (t.skirt) {
    const k = t.skirt, len = k.len || 70, fl = k.flare ?? 4, c = k.col || t.col, y0 = 46;
    const d = k.tails
      ? `M${g.xl},${y0}L${g.xr},${y0}L${g.xr + fl},${len - 8}Q${g.xr - 4},${len - 2} ${g.cx + 6},${len - 14}L${g.cx + 2},${y0 + 16}L${g.cx - 4},${len}Q${g.xl - fl + 4},${len + 4} ${g.xl - fl},${len - 2}Z`
      : `M${g.xl},${y0}L${g.xr},${y0}L${g.xr + fl},${len}Q${g.cx},${len + 4} ${g.xl - fl},${len}Z`;
    let inner = (k.over || []).map(f => f(g)).join('');
    if (k.hem) inner += `<path d="M${g.xl - fl - 4},${len - 1}Q${g.cx},${len + 3} ${g.xr + fl + 4},${len - 1}" stroke="${k.hem}" stroke-width="7" fill="none"/>` + D(`M${g.xl - fl - 4},${len - 5}Q${g.cx},${len - 1} ${g.xr + fl + 4},${len - 5}`, OUTLINE, 1.5);
    if (k.split) inner += D(`M${g.cx + 5},${y0 + 14}L${g.cx + 6},${len + 4}`, OUTLINE, 2);
    if (k.folds !== false && !k.tails) inner += D(`M${g.xl + 6},${y0 + 16}L${g.xl + 3},${len - 4}M${g.xr - 8},${y0 + 18}L${g.xr - 5},${len - 5}`, shade(c, -0.28), 2);
    if (k.strips) for (let x = g.xl - fl; x < g.xr + fl; x += 8) inner += D(`M${x},${y0 + 14}V${len + 6}`, OUTLINE, 2);
    o.push(S(d, c, { inner }));
  }
  const inner = (t.over || []).map(f => f(g)).join('');
  o.push(S(g.d, t.col, { inner, hi: t.hi === false ? '' : HL(`M${g.xl + 4},5Q${g.xl + 3},14 ${g.xl + 4},22`, 3, 0.22) }));
  if (t.top) o.push(typeof t.top === 'function' ? t.top(g) : t.top);
  return o.join('');
}

// ================================================================ LIMBS
/** a: { col, r, pauldron: {col, trim, big}, bands: [col,...], robot } */
function upperArm(a, b) {
  const r = Math.min(12.2, (a.r || 8.5) * (b.limb || 1)), o = [];
  o.push(S(P.cap(0, 0, 0, 30, r, r * 0.92), a.col, { dx: 3, dy: 2, inner: (a.stripe ? F(P.rr(-20, 14, 40, 6), a.stripe) + D('M-20,14h40M-20,20h40', OUTLINE, 1.5) : '') + (a.inner || '') }));
  if (a.joint) o.push(S(P.ell(0, 30, r * 0.75, r * 0.75), a.joint, { sw: 2.5, op: 0 }));
  if (a.pauldron) { const p = a.pauldron, w = r + (p.big ? 8 : 4.5), h = p.big ? 11.5 : 10.5; /* shoulder anchor is 14 px below the cell top */ o.push(S(`M${-w},5Q${-w - 1},${-h} 0,${-h}Q${w + 1},${-h} ${w},5Q0,10 ${-w},5Z`, p.col, { hi: HL(`M${-w + 4},-3Q${-w + 5},${-h + 4} -1,${-h + 3}`, 2.5, 0.45) })); if (p.trim) o.push(D(`M${-w + 1},4Q0,9 ${w - 1},4`, p.trim, 2.5)); if (p.spike) o.push(S(`M${-w + 3},${-h + 3}L${-w - 7},${-h - 1}L${-w + 1},${-h + 9}Z`, p.col, { sw: 2.5, op: 0 })); }
  if (a.cuffTop) o.push(S(P.rr(-r - 1, 20, r * 2 + 2, 8, 3), a.cuffTop, { sw: 2.5, op: 0 }));
  return o.join('');
}
/** a: { col, r, hand, cuff, bracer, claw } */
function lowerArm(a, b) {
  const r = Math.min(10.3, (a.r || 7.4) * (b.limb || 1)), o = [], hand = a.hand;
  if (a.claw) o.push(S(`M-5,26L-7,36Q-6,40 -3,36L-2,30ZM5,26L7,36Q6,40 3,36L2,30Z`, a.claw, { sw: 2.5, op: 0 }) + S(P.ell(0, 27, r * 0.9, r * 0.9), a.claw, { sw: 2.5, op: 0 }));
  else o.push(S(P.ell(0, 30, r + 0.8, r + 1.4), hand, { dx: 2, dy: 2, sw: 2.5 }));
  o.push(S(P.cap(0, 0, 0, 23, r, r * 0.92), a.col, { dx: 3, dy: 2, inner: a.inner || '' }));
  if (a.bracer) o.push(S(P.rr(-r - 1, 8, r * 2 + 2, 16, 3), a.bracer, { sw: 2.5, hi: HL(`M${-r + 2},11v9`, 2, 0.4) }));
  if (a.cuff) o.push(S(P.rr(-r - 1.2, 19, r * 2 + 2.4, 7, 2.5), a.cuff, { sw: 2.5, op: 0 }));
  if (a.joint) o.push(S(P.ell(0, 0, r * 0.7, r * 0.7), a.joint, { sw: 2.5, op: 0 }));
  return o.join('');
}
/** l: { col, r, knee: metal col, inner } */
function upperLeg(l, b) {
  const r = (l.r || 10.3) * (b.leg || 1), o = [];
  o.push(S(P.cap(0, 0, 0, 38, Math.min(r, 10.3), r * 0.86), l.col, { dx: 3, dy: 2, inner: l.inner || '' }));
  if (l.knee) o.push(S(P.ell(1, 37, r * 0.8, r * 0.8), l.knee, { sw: 2.5, hi: HL('M-3,34q2,-3 5,-3', 2, 0.5) }));
  if (l.hem) o.push(S(P.rr(-r - 1, l.hemY || 26, r * 2 + 2, 7, 2.5), l.hem, { sw: 2.5, op: 0 }));
  return o.join('');
}
/** l: { col, r, foot: 'shoe'|'boot'|'bare'|'sandal'|'pointed'|'metal'|'robot'|'wrap', footCol, top (boot top y), sole, skin } */
function lowerLeg(l, b) {
  const r = (l.r || 8.3) * (b.leg || 1), rt = Math.min(r, 8.3), o = [], fc = l.footCol || PAL.leather, kind = l.foot || 'shoe';
  const shin = () => S(P.cap(0, 0, 0, 27, rt, r * 0.88), l.col, { dx: 3, dy: 2, inner: l.inner || '' });
  const footD = (toe = 25, top = 25) => `M-8.5,40L-8.5,31Q-8.5,${top} -1,${top}L6,${top}Q10,31 ${toe - 7},32Q${toe},33 ${toe},40Z`;
  if (kind === 'bare' || kind === 'sandal') {
    o.push(S(footD(24, 26), l.skin, { sw: 2.5, dx: 2, dy: 2 }));
    if (kind === 'sandal') o.push(F(P.rr(-10, 37.5, 37, 3), fc) + D('M-9,37.5h34', OUTLINE, 1.5) + D('M2,27L8,37M12,31.5L14,37M-6,30L-2,37', fc, 2.5));
    else o.push(D('M19,35v4M15,34.5v4', shade(l.skin, -0.3), 1.5));
    o.push(shin());
    if (l.wrap) o.push(D('M-7,12L7,17M-7,19L7,24M-6,5L7,10', l.wrap, 2.5));
  } else if (kind === 'boot') {
    const top = l.top ?? 10;
    o.push(shin());
    o.push(S(`M${-r - 1},${top}L${r + 1},${top}L${r * 0.9 + 0.5},25Q10,31 18,32Q25,33 25,40L-8.5,40L-8.5,30Z`, fc, { dx: 3, dy: 2, hi: HL(`M${-r + 2},${top + 4}v10`, 2, 0.3) }));
    if (l.cuff) o.push(S(P.rr(-r - 2, top - 2, r * 2 + 4, 7, 2.5), l.cuff, { sw: 2.5, op: 0 }));
    if (l.sole) o.push(F(P.rr(-9, 37.5, 34, 3), l.sole));
  } else if (kind === 'metal') {
    o.push(S(footD(26, 25), fc, { sw: 2.5, inner: D('M4,26L10,40M12,30L16,40', OUTLINE, 2) }));
    o.push(S(P.cap(0, 0, 0, 27, rt, r * 0.9), fc, { dx: 3, dy: 2, hi: HL(`M${-rt + 2.5},2v18`, 2.5, 0.45) }));
  } else if (kind === 'robot') {
    o.push(S('M-9,40L-7,31L8,29L24,34Q26,37 25,40Z', fc, { sw: 2.5 }));
    o.push(shin());
    if (l.joint) o.push(S(P.ell(0, 0, r * 0.7, r * 0.7), l.joint, { sw: 2.5, op: 0 }), S(P.ell(0, 29, r * 0.6, r * 0.6), l.joint, { sw: 2.5, op: 0 }));
  } else if (kind === 'pointed') {
    o.push(S('M-8.5,40L-8.5,31Q-8.5,25 -1,25L6,25Q10,31 20,33Q30,34 35,29Q34,39 26,40Z', fc, { sw: 2.5 }));
    if (l.bell) o.push(S(P.ell(36, 28, 3.5, 3.5), l.bell, { sw: 2, op: 0 }));
    o.push(shin());
  } else {
    o.push(S(footD(25, 25), fc, { sw: 2.5, dx: 2, dy: 2 }));
    if (l.sole) o.push(F(P.rr(-9, 37.5, 34, 3), l.sole));
    o.push(shin());
    if (l.spat) o.push(S('M-8,24L7,24Q10,30 14,31L-8.5,33Z', l.spat, { sw: 2, op: 0 }));
  }
  if (l.greave) o.push(S(P.rr(-r - 1, 2, r * 2 + 2, 22, 4), l.greave, { sw: 2.5, hi: HL(`M${-r + 2},6v12`, 2, 0.45) }));
  if (l.spur) o.push(D('M-9,34h-5', PAL.metalLight, 2.5) + dot(-15, 34, 2.5, PAL.gold));
  return o.join('');
}

// ================================================================ SHEET
/**
 * cfg: { build: {w, belly, limb, leg}, head, torso, armU, armL, legU, legL, shield (svg), held (svg) }
 * Returns the 512x256 sheet SVG.
 */
function sheet(cfg) {
  const b = cfg.build || {};
  const body = [
    cell(0, 0, 192, 192, 96, 150, head(cfg.head)),
    cell(192, 0, 128, 128, 64, 30, torso(cfg.torso, b)),
    cell(320, 0, 64, 64, 32, 14, upperArm(cfg.armU, b)),
    cell(384, 0, 64, 64, 32, 12, lowerArm(cfg.armL, b)),
    cell(320, 64, 64, 64, 32, 12, upperLeg(cfg.legU, b)),
    cell(384, 64, 64, 64, 22, 10, lowerLeg(cfg.legL, b)),
    cfg.shield ? cell(448, 0, 64, 128, 32, 64, cfg.shield) : '',
    cfg.held ? cell(192, 128, 256, 64, 40, 32, cfg.held) : '',
  ];
  return L.svg(512, 256, body);
}

module.exports = { sheet, head, face, hood, torso, torsoGeo, upperArm, lowerArm, upperLeg, lowerLeg, HAIR, BEARD, GEAR, T, AP, arcShape, feather, plume, METAL, STEEL_D, BONE, DARK, HC };
