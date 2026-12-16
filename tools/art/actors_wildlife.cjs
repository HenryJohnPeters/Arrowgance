// Ambient wildlife: Wildlife/<kind>.png, 128x64 = two 64x64 frames side by side, facing right.
// Runtime (Game/World/Scenery.cs, Critter):
//   flyers  (crow, pterosaur, dragonfly, dove, seagull, vulture, pigeon, mini_drone, robo_pigeon) pivot at
//           the frame centre (32,32); frames alternate while flying, frame 1 flashes briefly while perched.
//           Perching birds: frame 0 = wings folded (perched / tuck), frame 1 = wings raised (flap).
//           Always-airborne kinds (pterosaur, dragonfly, vulture, mini_drone): frame 0 = up, frame 1 = down.
//   ground  (rabbit, chicken, lizard, goat, armadillo, rattlesnake, alley_cat, rat, cleaner_bot, ibis, scarab,
//           desert_cat) pivot at (32,60): feet on y = 60. Frame 0 = idle, frame 1 = moving (hop / stride / slither).
// Outlines are 2.5 px (small sprites); sizes are a little larger than life so they read at game zoom.
const L = require('./lib.cjs');
const A = require('./actors_lib.cjs');
const { PAL, OUTLINE, shade } = L;
const { P, S, F, D, HL, dot, G, tr, rot, glow, cell } = A;

const SW = 2.5;
/** Painters bound to a scale k so strokes stay 2.5 px when a figure is drawn scaled. */
function kit(k = 1) {
  const s = (d, c, o = {}) => S(d, c, { sw: SW / k, dx: 2.5 / k, dy: 2.5 / k, op: 0.22, ...o });
  const ln = (d, c, w = 2) => D(d, c, w / k);
  /** Outlined stroke (a leg, a whisker-thick limb): outline then colour. */
  const limb = (d, c, w = 2.4) => D(d, OUTLINE, (w + 3.2) / k) + D(d, c, w / k);
  const eye = (x, y, r = 1.9, c = OUTLINE) => dot(x, y, r, c) + dot(x - r * 0.3, y - r * 0.35, r * 0.35, '#fff', 0.85);
  const hl = (d, w = 2, op = 0.35) => HL(d, w / k, op);
  const at = (inner, x, y, deg = 0) => G(inner, `translate(${L.n(x)} ${L.n(y)}) scale(${k})${deg ? ` rotate(${deg})` : ''}`);
  return { s, ln, limb, eye, hl, at, k };
}
const sheet = (f0, f1) => L.svg(128, 64, [cell(0, 0, 64, 64, 0, 0, f0), cell(64, 0, 64, 64, 0, 0, f1)]);

// ================================================================ songbird-shaped perching birds
// Origin = body centre; perched feet at y = +17. o: { body, wing, belly, head, beak, beakShape, legs, tail, eye, extra(kit) }
function perchBird(o, pose, k, ox = 32, oy = 33) {
  const K = kit(k), { s, ln, limb, eye, hl } = K, out = [], head = o.head || o.body, wing = o.wing || shade(o.body, -0.15);
  const tails = {
    fan: 'M-9,-1L-24,2L-26,7L-23,11L-8,7Z',
    short: 'M-9,-1L-21,1L-21,7L-8,6Z',
    long: 'M-9,-1L-25,0L-25,6L-8,7Z',
  };
  const beaks = {
    short: 'M18,-14.5L25,-11.5L18,-9Z',
    hook: 'M17.5,-15Q26,-16 27,-10Q23,-11.5 18,-9Z',
    long: 'M18,-14L29,-12.5L28.5,-10L18,-9.5Z',
  };
  const wingUp = 'M5,-5Q0,-18 -7,-28L-11,-26L-13,-30L-17,-26L-20,-29L-22,-24L-25,-25Q-18,-12 -8,-1Z';
  // legs (perched) or tucked
  if (pose === 'perch') out.push(limb('M-2,7v10M5,7v10', o.legs, 1.8), limb('M-2,17h3.5M5,17h3.5', o.legs, 1.6));
  else out.push(limb('M-2,7l-6,6M2,7l-5,7', o.legs, 2));
  if (pose === 'up') out.push(rot(s(wingUp, shade(wing, -0.25), { op: 0 }), -14, 0, -4));
  out.push(s(tails[o.tail || 'short'], shade(o.body, -0.12), { op: 0, inner: ln('M-12,2L-22,4M-12,5L-22,8', shade(o.body, -0.35), 1.5) }));
  const bodyD = P.blob([[-13, -1], [-6, -9], [6, -10], [13, -4], [12, 5], [2, 10], [-9, 8]]);
  out.push(s(bodyD, o.body, { inner: (o.belly ? F(P.ell(5, 9, 13, 7), o.belly) : '') + (o.bodyInner || ''), hi: hl('M-6,-6Q0,-9 6,-8') }));
  out.push(s(P.ell(12, -12, 7.5, 7), head, { op: 0.15, inner: o.headInner || '' }));
  out.push(s(beaks[o.beakShape || 'short'], o.beak, { op: 0 }));
  if (o.beakDot) out.push(dot(25, -11, 1.4, o.beakDot));
  out.push(o.eyeSvg ? o.eyeSvg(K) : eye(14.5, -13.5, 1.9, o.eye || OUTLINE));
  if (pose === 'perch') out.push(s(P.blob([[-10, -5], [2, -8], [9, -3], [4, 3], [-8, 5], [-19, 5]]), wing, { op: 0.15, inner: ln('M-13,2L-1,0M-8,4L3,2', shade(wing, -0.35), 1.6) + (o.wingInner || '') }));
  else out.push(s(wingUp, wing, { inner: ln('M-9,-24L-4,-8M-15,-23L-8,-6M-20,-22L-12,-5', shade(wing, -0.3), 1.6) + (o.wingInner || '') }));
  if (o.extra) out.push(o.extra(K, pose));
  return K.at(out.join(''), ox, oy);
}

// ================================================================ the kinds
const W = {
  // ---------------------------------------------------------------- medieval
  crow: () => {
    const o = { body: '#3c3a4c', wing: '#2e2c3c', beak: '#5c5868', beakShape: 'hook', legs: '#4a4652', tail: 'fan', eye: '#f4efe4', headInner: '' };
    o.eyeSvg = K => dot(14.5, -13.5, 2.2, '#e8e0c8') + dot(15, -13.5, 1.2, OUTLINE);
    return sheet(perchBird(o, 'perch', 1), perchBird(o, 'up', 1));
  },
  rabbit: () => {
    const c = '#a08060', dk = shade(c, -0.3), cream = '#efe2c8', inEar = '#e0a8a0';
    const K = kit(1), { s, ln, eye, hl, at } = K;
    const ear = (x, y, a) => rot(s(P.ell(0, -9, 3.8, 10), c, { op: 0, inner: F(P.ell(0.5, -9, 1.6, 7), inEar) }), a, 0, 0).replace('<g', `<g`) ;
    const earAt = (x, y, a) => tr(ear(0, 0, a), x, y);
    // sitting: haunch round, front paws down
    const sit = [
      s(P.ell(-14, 0, 4.5), PAL.white, { op: 0 }),
      s(P.blob([[-14, -2], [-8, -14], [4, -15], [10, -8], [9, 4], [-2, 6], [-13, 6]]), c, { inner: F(P.ell(8, 4, 8, 6), cream), hi: hl('M-8,-10Q-2,-14 4,-13') }),
      s('M-12,6L-12,2Q-6,0 4,4L6,6Z', shade(c, -0.1), { op: 0 }),
      s(P.rr(4, -2, 5, 8, 2.5), c, { op: 0 }),
      earAt(9, -20, -12), earAt(13, -20, 12),
      s(P.ell(15, -14, 7.5, 6.5), c, { op: 0.15 }),
      dot(22, -14, 1.6, '#c87070'), eye(17.5, -16, 1.8),
    ].join('');
    const hop = [
      s(P.ell(-17, -6, 4.5), PAL.white, { op: 0 }),
      s('M-12,-2L-26,4L-24,7L-10,4Z', c, { op: 0 }),
      s(P.blob([[-16, -4], [-6, -12], [8, -12], [16, -6], [12, 2], [-2, 3], [-14, 2]]), c, { inner: F(P.ell(4, 3, 10, 4), cream), hi: hl('M-8,-9Q0,-12 8,-10') }),
      s('M10,-2L19,5L16,7L7,1Z', c, { op: 0 }),
      earAt(12, -15, -70), earAt(14, -14, -58),
      s(P.ell(19, -11, 7.5, 6.5), c, { op: 0.15 }),
      dot(26, -11, 1.6, '#c87070'), eye(21.5, -13, 1.8),
    ].join('');
    return sheet(at(sit, 30, 54), at(hop, 30, 50));
  },
  chicken: () => {
    const c = '#c8783a', dk = '#8a4a22', comb = '#d8342a', leg = '#e8a838';
    const K = kit(1), { s, ln, limb, eye, hl, at } = K;
    const bodyAndHead = [
      s('M-8,-8L-18,-24L-12,-26L-6,-22L-4,-26L2,-14Z', '#3a3040', { op: 0, inner: ln('M-12,-20L-6,-12', '#6a5a70', 1.5) }),
      s(P.blob([[-12, -8], [-2, -14], [10, -14], [16, -6], [12, 6], [-2, 9], [-12, 4]]), c, { inner: ln('M-6,-2Q0,4 8,0M-4,3Q2,7 8,4', dk, 1.6), hi: hl('M-4,-10Q2,-13 8,-12') }),
      s('M-9,-7Q0,-11 7,-6Q6,1 -2,3Q-8,2 -12,-1Z', shade(c, -0.14), { op: 0, inner: ln('M-8,-3Q-2,-1 4,-4M-7,0Q-2,2 2,0', dk, 1.5) }),
      s('M10,-26Q12,-31 15,-27Q17,-31 20,-26L20,-22L10,-22Z', comb, { op: 0 }),
      s(P.ell(15, -18, 6.5, 7.5), c, { op: 0.15 }),
      s('M20,-20L27,-17.5L20,-15Z', '#f0c040', { op: 0 }),
      s(P.ell(20, -12, 2.4, 3.5), comb, { op: 0 }),
      eye(17, -20, 1.7),
    ].join('');
    const stand = [limb('M1,8v12M6,8v12', leg, 2), ln('M-2,20h7M3,20h8', leg, 2.4), bodyAndHead].join('');
    const peck = [limb('M2,8L-3,20M6,8L10,20', leg, 2), ln('M-6,20h7M7,20h8', leg, 2.4), rot(bodyAndHead, 30, 4, 7)].join('');
    return sheet(at(stand, 30, 40), at(peck, 25, 40));
  },
  // ---------------------------------------------------------------- prehistoric
  pterosaur: () => {
    const c = '#9a5a3a', mem = '#c87a46', crest = '#e86a30', K = kit(0.88), { s, ln, limb, eye, hl, at } = K;
    const bodyPart = [
      s('M-6,-2L-20,2L-22,5L-5,4Z', c, { op: 0 }),
      s(P.blob([[-8, -4], [2, -7], [12, -6], [16, -2], [10, 4], [-6, 4]]), c, { hi: hl('M-2,-5h8') }),
      limb('M2,3l-5,5M7,3l-3,6', '#7a4a30', 1.8),
      s('M14,-6L16,-12Q22,-15 28,-12L40,-6L28,-4Q20,-1 14,-2Z', c, { op: 0.15 }),
      s('M18,-13L4,-22L8,-15Z', crest, { op: 0 }),
      ln('M28,-8L38,-6', shade(c, -0.35), 1.5), eye(22, -10, 1.7),
    ].join('');
    const up = 'M10,-4L6,-14L0,-26L-6,-30L-4,-24L-12,-26L-8,-18L-16,-14Q-6,-6 -4,-2Z';
    const down = 'M10,0L6,10L-2,24L-8,27L-6,20L-14,20L-8,12L-16,6Q-6,4 -4,2Z';
    const wing = (d, far) => s(d, far ? shade(mem, -0.25) : mem, { op: far ? 0 : 0.2, inner: far ? '' : ln(d === up ? 'M6,-14L-6,-30M2,-6L-12,-26' : 'M6,10L-8,27M2,4L-14,20', shade(mem, -0.35), 1.5) });
    const f = d => [tr(wing(d, true), 6, d === up ? 2 : -2), bodyPart, wing(d, false)].join('');
    return sheet(at(f(up), 23, 39), at(f(down), 23, 27));
  },
  dragonfly: () => {
    const c = '#2e8a9a', eyeC = '#6ad04a', K = kit(1), { s, ln, eye, hl, at } = K;
    const wingF = (a, len) => rot(`<path d="${P.ell(0, -len / 2, 3.6, len / 2)}" fill="#e8fbff" fill-opacity="0.55" stroke="${OUTLINE}" stroke-width="1.8"/>` + ln(`M0,-2V${-len + 3}`, '#7ab8c8', 1.2), a, 0, 0);
    const wings = (a1, a2) => tr(wingF(a1, 22), 2, -3) + tr(wingF(a2, 20), -4, -3);
    const bodyD = [
      s(P.cap(-30, 1, 0, 0, 2.2, 3.4), c, { op: 0, inner: ln('M-25,-2v6M-20,-2v6M-15,-2v6M-10,-2v6M-5,-2v6', shade(c, -0.4), 1.4) }),
      s(P.ell(5, -1, 6.5, 4.2), c, { op: 0.2, hi: hl('M1,-3h5', 1.5, 0.5) }),
      s(P.ell(13, -2, 4.6, 4.6), eyeC, { op: 0, hi: hl('M11,-4q1,-1 3,-1', 1.5, 0.7) }),
      D('M3,3l-2,5M7,3l0,5', OUTLINE, 1.5),
    ].join('');
    const f0 = [wings(-30, -60), bodyD, tr(wingF(-15, 22), 4, -3), tr(wingF(-45, 20), -2, -3)].join('');
    const f1 = [wings(-110, -140), bodyD, tr(wingF(-160, 22), 4, -1), tr(wingF(-170, 20), -2, -1)].join('');
    return sheet(at(f0, 36, 36), at(f1, 36, 30));
  },
  lizard: () => {
    const c = '#6e9a3c', dk = '#4a6a2a', frill = '#e86a30', K = kit(1), { s, ln, limb, eye, hl, at } = K;
    const leg = (x, a) => tr(rot(limb('M0,0L0,7L4,8', dk, 2.2), a, 0, 0), x, 0);
    const f = (st) => [
      leg(-8, st ? 30 : -25), leg(8, st ? -25 : 30),
      s(st ? 'M-12,-3Q-22,-4 -28,0Q-32,4 -26,4Q-20,2 -12,3Z' : 'M-12,-3Q-22,-8 -28,-8Q-32,-6 -27,-4Q-20,-2 -12,3Z', c, { op: 0 }),
      s(P.blob([[-13, -2], [-4, -6], [8, -6], [14, -3], [10, 3], [-10, 3]]), c, { inner: [-8, -2, 4].map(x => dot(x, -2, 1.5, '#e8d060')).join('') + F(P.rr(-14, 1, 30, 4), shade(c, 0.25)), hi: hl('M-6,-4h10') }),
      s('M-6,-6L-4,-10L-1,-6L1,-10L4,-6L6,-10L8,-6Z', frill, { op: 0, sw: 2 }),
      leg(-6, st ? -25 : 30), leg(10, st ? 30 : -25),
      s(P.blob([[11, -6], [18, -7], [24, -4], [22, 0], [12, 1]]), c, { op: 0.15 }),
      ln('M18,-1.5h5', dk, 1.4), eye(17, -4.5, 1.6),
    ].join('');
    return sheet(at(f(0), 34, 51), at(f(1), 34, 51));
  },
  // ---------------------------------------------------------------- roman
  dove: () => {
    const o = { body: '#f1ede4', wing: '#ddd6c8', beak: '#8a7a78', legs: '#d8707a', tail: 'long', beakDot: '#f0d8d0', belly: '#faf7f0' };
    return sheet(perchBird(o, 'perch', 0.82, 32, 35), perchBird(o, 'up', 0.82, 32, 35));
  },
  seagull: () => {
    const o = { body: '#f4f1ea', wing: '#9aa6b4', beak: '#f0c040', beakShape: 'long', beakDot: '#d8402e', legs: '#e8a040', tail: 'short',
      wingInner: F('M-30,-2L-13,-2L-13,10L-30,10Z', '#2e2c38') + F('M-30,-40L-16,-27L-22,-20L-30,-22Z', '#2e2c38') + dot(-15, 2, 1.3, '#f4f1ea') };
    return sheet(perchBird(o, 'perch', 1.0), perchBird(o, 'up', 1.0));
  },
  goat: () => {
    const c = '#e2d6c0', patch = '#9a7a5a', dk = '#a8987c', horn = '#8a7a64', hoof = '#3e342e', K = kit(1), { s, ln, limb, eye, hl, at } = K;
    // legs: hip at (x,0), hoof at y = 16; far legs darker
    const leg = (x, a, far) => tr(rot(s(P.cap(0, 0, 0, 14, 2.9, 2.1), far ? shade(c, -0.24) : c, { op: 0, inner: F(P.rr(-6, 12, 12, 6), hoof) + D('M-6,12h12', OUTLINE, 1.2) }), a, 0, 0), x, 0);
    const f = (st) => [
      leg(-10, st ? 20 : 4, 1), leg(10, st ? -18 : -4, 1),
      s('M-15,-9L-20,-17L-14,-11Z', c, { op: 0, sw: 2 }),
      s(P.blob([[-16, -6], [-9, -12], [6, -13], [15, -8], [15, 1], [2, 4], [-14, 3]]), c, { inner: F(P.ell(-6, -10, 9, 5), patch) + ln('M-8,-2q2,3 0,5M0,-3q2,3 0,5', dk, 1.5), hi: hl('M-4,-10Q2,-12 8,-11') }),
      leg(-12, st ? -18 : 0), leg(12, st ? 20 : 0),
      s('M9,-9L15,-21L22,-19L17,-5Z', c, { op: 0 }),
      s('M15,-25Q8,-35 1,-30Q7,-29 13,-21Z', horn, { op: 0, inner: ln('M6,-31l2,3M10,-30l1,3', shade(horn, -0.3), 1.2) }),
      s(P.blob([[13, -24], [20, -26], [27, -21], [30, -15], [27, -12], [17, -16]]), c, { op: 0.15, inner: F(P.ell(16, -22, 5, 5), patch) }),
      s('M22,-14L25,-6L20,-8Z', '#b8a888', { op: 0, sw: 2 }),
      s('M13,-23L7,-21L12,-19Z', c, { op: 0, sw: 2 }),
      eye(21, -20.5, 1.7), D('M19.5,-23L23,-22', OUTLINE, 1.4),
    ].join('');
    return sheet(at(f(0), 31, 44), at(f(1), 31, 44));
  },
  // ---------------------------------------------------------------- west
  vulture: () => {
    const c = '#4a3a32', wingC = '#3e3028', ruff = '#ece4d4', head = '#d07a68', K = kit(0.86), { s, ln, eye, hl, at } = K;
    const up = 'M6,-4Q2,-16 -8,-26L-12,-24L-14,-30L-18,-25L-21,-30L-24,-24L-28,-27L-28,-20Q-18,-8 -10,0Z';
    const down = 'M6,2Q2,14 -8,24L-12,22L-14,28L-18,23L-21,28L-24,22L-28,24L-27,18Q-18,8 -10,2Z';
    const bodyPart = [
      s('M-10,-2L-24,-2L-26,4L-10,4Z', c, { op: 0, inner: ln('M-22,-2v6M-18,-2v6', shade(c, -0.35), 1.5) }),
      s(P.blob([[-12, -3], [0, -7], [12, -5], [16, 0], [10, 5], [-10, 4]]), c, { hi: hl('M-4,-5h10') }),
      s(P.ell(15, -4, 5.5, 4.5), ruff, { op: 0 }),
      s('M18,-7Q20,-12 26,-11Q30,-10 30,-6L26,-4Q22,-3 18,-4Z', head, { op: 0 }),
      s('M28,-8Q33,-8 33,-4Q31,-5 28,-4Z', '#e8d8b0', { op: 0, sw: 2 }),
      eye(25, -8.5, 1.5),
    ].join('');
    const wing = (d, far) => s(d, far ? shade(wingC, -0.25) : wingC, { op: 0, inner: far ? '' : ln(d === up ? 'M-2,-6L-18,-20M-6,-2L-24,-16' : 'M-2,4L-18,18M-6,2L-24,14', shade(wingC, 0.25), 1.5) });
    const f = d => [tr(wing(d, true), 7, d === up ? 3 : -3), bodyPart, wing(d, false)].join('');
    return sheet(at(f(up), 30, 39), at(f(down), 30, 27));
  },
  armadillo: () => {
    const shell = '#b89a74', band = '#8a6e4c', skin = '#d8b494', K = kit(1), { s, ln, limb, eye, hl, at } = K;
    const leg = (x, a) => tr(rot(s(P.cap(0, 0, 0, 7, 2.6, 2.2), skin, { op: 0 }) + ln('M0,8h3', OUTLINE, 1.5), a, 0, 0), x, 0);
    const f = st => [
      leg(-8, st ? 25 : 0), leg(8, st ? -25 : 0),
      s('M-14,-1Q-22,0 -26,6L-23,7Q-18,3 -13,3Z', skin, { op: 0 }),
      s(P.blob([[-16, 0], [-12, -10], [0, -15], [12, -11], [17, -2], [14, 2], [-14, 2]]), shell, { inner: ln('M-6,-14V2M-1,-15V2M4,-15V2M9,-13V2', band, 2) + [-12, -8, 12].map(x => dot(x, -4, 1.2, band)).join(''), hi: hl('M-10,-8Q-4,-13 4,-13') }),
      leg(-10, st ? -25 : 0), leg(10, st ? 25 : 0),
      s('M14,-8L18,-14L20,-8Z', skin, { op: 0, sw: 2 }),
      s('M13,-8Q20,-9 26,-4Q28,-1 25,0L14,0Z', skin, { op: 0.15 }),
      eye(19, -5, 1.4),
    ].join('');
    return sheet(at(f(0), 32, 52), at(f(1), 32, 52));
  },
  rattlesnake: () => {
    const c = '#c4a466', dk = '#7a5a34', belly = '#e8d8a8', K = kit(1), { s, ln, eye, hl, at } = K;
    const rattle = (x, y, a) => tr(rot(s(P.ell(0, 0, 2.6, 2), '#e8d8a8', { op: 0, sw: 2 }) + s(P.ell(0, -4, 2.4, 1.8), '#d8c898', { op: 0, sw: 2 }) + s(P.ell(0, -7.5, 2, 1.6), '#c8b888', { op: 0, sw: 2 }), a, 0, 0), x, y);
    const diamonds = pts => pts.map(q => F(`M${q[0] - 2.5},${q[1]}L${q[0]},${q[1] - 2.2}L${q[0] + 2.5},${q[1]}L${q[0]},${q[1] + 2.2}Z`, dk, 0.9)).join('');
    const headD = 'M0,-4Q6,-6 11,-3Q13,0 10,2Q5,3 0,2Z';
    // coiled, head raised, rattle up
    const coil = [
      rattle(-17, -9, -12),
      s(P.ell(-2, 0, 18, 5), shade(c, -0.12), { op: 0, inner: diamonds([[-12, -1], [-2, -3], [8, -2]]) + F(P.ell(-2, 3.5, 18, 2), belly) }),
      s('M-16,-4Q-20,-6 -17,-9L-13,-5Z', c, { op: 0, sw: 2 }),
      s('M-14,-5Q-14,-11 -2,-11Q10,-11 12,-5Q10,0 -2,0Q-14,0 -14,-5Z', c, { inner: diamonds([[-8, -7], [0, -8], [7, -6]]) + F(P.ell(-2, -1, 14, 2), belly) }),
      s('M4,-8Q2,-16 8,-21L13,-19Q8,-14 10,-8Z', c, { op: 0, inner: diamonds([[7, -14]]) }),
      tr(s(headD, c, { op: 0 }) + eye(6, -2, 1.4) + ln('M11,1l4,1.5l-1,2', '#d8342a', 1.2), 8, -22),
    ].join('');
    const slither = [
      rattle(-21, -4, -70),
      s('M-24,-2Q-18,-10 -10,-4Q-2,2 6,-4Q12,-8 16,-6L16,-1Q12,-3 6,1Q-2,8 -10,1Q-18,-4 -22,2Z', c, { inner: diamonds([[-15, -5], [-6, 0], [3, -1]]) + ln('M-22,2Q-18,-3 -10,2Q-2,8 6,1', belly, 1.5) }),
      tr(s(headD, c, { op: 0 }) + eye(6, -2, 1.4) + ln('M11,1l4,1.5l-1,2', '#d8342a', 1.2), 15, -4),
    ].join('');
    return sheet(at(coil, 32, 56), at(slither, 32, 56));
  },
  // ---------------------------------------------------------------- sixties
  pigeon: () => {
    const o = { body: '#9098ac', wing: '#7e869c', beak: '#3a3640', beakShape: 'short', legs: '#d8606a', tail: 'short', belly: '#a8aec0',
      headInner: F(P.ell(10, -3, 9, 4), '#6a9a8a'), bodyInner: F(P.ell(10, -9, 6, 3), '#8a6aa0', 0.8),
      wingInner: D('M-10,-2L2,-3M-12,1L0,0', '#2e2c38', 2) };
    o.eyeSvg = K => dot(14.5, -13.5, 2, '#f08a2a') + dot(14.8, -13.5, 1, OUTLINE);
    return sheet(perchBird(o, 'perch', 0.84, 32, 35), perchBird(o, 'up', 0.84, 32, 35));
  },
  alley_cat: () => {
    const c = '#d8843a', dk = '#9a5222', lt = '#f0c88a', K = kit(1), { s, ln, eye, hl, at } = K;
    const leg = (x, a, far) => tr(rot(s(P.cap(0, 0, 0, 14, 3.4, 3), far ? shade(c, -0.22) : c, { op: 0, inner: F(P.rr(-5, 12, 10, 6), lt) }), a, 0, 0), x, 0);
    const headD = P.blob([[-6, -6], [0, -9], [7, -7], [9, -1], [5, 4], [-4, 4], [-8, -1]]);
    const catHead = (x, y) => tr([
      s('M-6,-6L-6,-15L0,-8Z', c, { op: 0, sw: 2, inner: F('M-5,-8L-5,-12L-2,-8Z', '#e8a0a0') }), s('M1,-8L6,-15L7,-6Z', c, { op: 0, sw: 2 }),
      s(headD, c, { op: 0.15, inner: ln('M-2,-8l1,3M1,-8l0,3', dk, 1.3) }),
      F(P.ell(5, 1, 4, 3), lt), dot(9, -0.5, 1.3, '#d87070'), ln('M8,2l6,-1M8,3l6,1', '#f4efe4', 0.9),
      dot(3, -3, 1.9, '#b8e040') + dot(3.3, -3, 0.8, OUTLINE),
    ].join(''), x, y);
    const sitting = [
      s('M-12,0Q-22,0 -22,-8Q-22,-14 -18,-14', 'none', { op: 0 }), D('M-10,-1Q-23,-1 -22,-9Q-21,-14 -17,-14', OUTLINE, 7.5) + D('M-10,-1Q-23,-1 -22,-9Q-21,-14 -17,-14', c, 2.5),
      s(P.blob([[-13, 2], [-12, -10], [-4, -20], [5, -20], [8, -10], [6, 2]]), c, { inner: ln('M-10,-6l5,-2M-11,-1l5,-2M-2,-14l4,-1', dk, 1.6) + F(P.ell(5, -8, 4, 9), lt), hi: hl('M-8,-12Q-4,-18 2,-18') }),
      s(P.rr(1, -6, 5, 8, 2.5), c, { op: 0 }),
      catHead(5, -22),
    ].join('');
    const walking = [
      leg(-11, 0, 1), leg(10, 16, 1),
      D('M-15,-8Q-24,-14 -22,-26', OUTLINE, 7.5) + D('M-15,-8Q-24,-14 -22,-26', c, 2.5),
      s(P.blob([[-16, -6], [-8, -11], [8, -11], [14, -6], [12, 2], [-14, 2]]), c, { inner: ln('M-8,-10l2,5M-2,-11l2,5M4,-11l2,5', dk, 1.6) + F(P.ell(0, 3, 12, 3), lt), hi: hl('M-8,-9h12') }),
      leg(-9, 20), leg(12, -8),
      catHead(16, -12),
    ].join('');
    return sheet(at(sitting, 32, 58), at(walking, 30, 44));
  },
  rat: () => {
    const c = '#7a6c64', lt = '#a89890', pink = '#e8a0a0', K = kit(1), { s, ln, eye, hl, at } = K;
    const f = st => [
      D(st ? 'M-10,-2Q-18,2 -22,-2Q-26,-6 -30,-4' : 'M-10,-1Q-20,4 -28,2', OUTLINE, 5.5) + D(st ? 'M-10,-2Q-18,2 -22,-2Q-26,-6 -30,-4' : 'M-10,-1Q-20,4 -28,2', pink, 1.8),
      st ? ln('M-6,1l-3,3M4,1l4,3', OUTLINE, 2.2) : ln('M-6,1v3M4,1v3', OUTLINE, 2.2),
      s(P.blob(st ? [[-12, -2], [-4, -9], [6, -9], [12, -4], [8, 2], [-10, 2]] : [[-11, 0], [-6, -9], [4, -10], [10, -5], [8, 2], [-9, 2]]), c, { inner: F(P.ell(2, 2, 9, 3), lt), hi: hl('M-4,-7h6', 1.5) }),
      s(P.ell(4, -8, 3, 3.5), c, { op: 0, sw: 2, inner: F(P.ell(4, -8, 1.5, 2), pink) }),
      s('M7,-7Q14,-6 18,-2Q16,0 8,0Z', c, { op: 0.15 }),
      dot(18, -2, 1.4, pink), ln('M16,-2l5,-2M16,-1l5,1', '#d8d0c8', 0.8), eye(11, -4.5, 1.3),
    ].join('');
    return sheet(at(f(0), 34, 56), at(f(1), 34, 56));
  },
  // ---------------------------------------------------------------- future
  mini_drone: () => {
    const body = '#2a3a4e', trim = '#5d6b7c', cy = '#38e8d0', K = kit(1), { s, ln, hl, at } = K;
    const rotor = (x, w, op) => `<ellipse cx="${x}" cy="-12" rx="${w}" ry="1.8" fill="#c8f4ff" fill-opacity="${op}" stroke="${OUTLINE}" stroke-width="1.5"/>`;
    const f = st => [
      glow(0, 10, 8, cy, st ? 0.6 : 0.35),
      ln('M-10,-4L-14,-11M10,-4L14,-11', OUTLINE, 4.5), ln('M-10,-4L-14,-11M10,-4L14,-11', trim, 2),
      s(P.rr(-17, -13, 6, 3, 1.5), trim, { op: 0, sw: 2 }), s(P.rr(11, -13, 6, 3, 1.5), trim, { op: 0, sw: 2 }),
      rotor(-14, st ? 5 : 10, st ? 0.85 : 0.45), rotor(14, st ? 10 : 5, st ? 0.45 : 0.85),
      s('M-12,-4Q-12,-10 0,-10Q12,-10 13,-3L10,5Q0,8 -10,5Z', body, { inner: F(P.rr(-14, 1, 30, 3), '#e8b030') + F(P.rr(-12, 1, 3, 3), '#2a3444') + F(P.rr(-4, 1, 3, 3), '#2a3444') + F(P.rr(4, 1, 3, 3), '#2a3444'), hi: hl('M-7,-7h8', 1.5, 0.4) }),
      glow(7, -3, 6, '#ff4a6a', 0.5), dot(7, -3, 3.4, OUTLINE), dot(7, -3, 2.4, st ? '#ff4a6a' : '#ff8aa0'), dot(6.3, -3.7, 0.8, '#fff', 0.8),
      s(P.rr(-3, 6, 6, 4, 1.5), trim, { op: 0, sw: 2 }),
    ].join('');
    return sheet(at(f(0), 32, 32), at(f(1), 32, 31));
  },
  cleaner_bot: () => {
    const c = '#e4ebf0', trim = '#5d6b7c', cy = '#38e8d0', K = kit(1), { s, ln, hl, at } = K;
    const brush = (a) => tr(rot(s(P.ell(0, 0, 5.5), '#e8b030', { op: 0, sw: 2 }) + [0, 60, 120].map(b => ln(`M${-5 * Math.cos(b * Math.PI / 180)},${-5 * Math.sin(b * Math.PI / 180)}L${5 * Math.cos(b * Math.PI / 180)},${5 * Math.sin(b * Math.PI / 180)}`, '#8a6a20', 1.5)).join(''), a, 0, 0), 18, -2);
    const f = st => [
      s(P.ell(-9, -2, 4.5), '#2a3444', { op: 0, sw: 2 }) + dot(-9, -2, 1.5, trim),
      s('M-18,-3Q-18,-20 0,-21Q16,-20 18,-6L18,-3Z', c, { inner: F(P.rr(-20, -8, 40, 4), '#e8b030') + [-16, -10, -4, 2, 8, 14].map(x => F(`M${x},-4L${x + 3},-8L${x + 6},-8L${x + 3},-4Z`, '#2a3444')).join(''), hi: hl('M-12,-15Q-6,-19 2,-19', 2, 0.6) }),
      s(P.rr(-20, -4, 40, 5, 2), trim, { op: 0 }),
      s(P.ell(-12, 1.5, 4.2), '#2a3444', { op: 0, sw: 2 }), s(P.ell(8, 1.5, 4.2), '#2a3444', { op: 0, sw: 2 }), dot(-12, 1.5, 1.5, trim), dot(8, 1.5, 1.5, trim),
      brush(st ? 30 : 0),
      s(P.rr(4, -17, 11, 7, 3), '#2a3444', { op: 0, sw: 2 }), glow(10, -13.5, 6, cy, st ? 0.6 : 0.3), F(P.rr(6, -15, 7, 3, 1.5), st ? cy : '#9af4e8'),
      ln('M-6,-21L-8,-27', OUTLINE, 3.5) + dot(-8, -28, 2.6, OUTLINE) + dot(-8, -28, 1.6, st ? '#ff8a2a' : '#ffd08a'),
    ].join('');
    return sheet(at(f(0), 31, 54), at(f(1), 31, 54));
  },
  robo_pigeon: () => {
    const o = { body: '#9aa9ba', wing: '#5d6b7c', beak: '#e8b030', beakShape: 'short', legs: '#4b4f57', tail: 'short', belly: '#b8c4d0',
      bodyInner: D('M-4,-10L-2,10M6,-10L5,10', '#5d6b7c', 1.5) + [[-8, 0], [0, 4], [8, 2]].map(q => dot(q[0], q[1], 1.2, '#4b4f57')).join(''),
      headInner: D('M6,-14h14', '#5d6b7c', 1.5), wingInner: D('M-14,-1h10M-18,3h12', '#38e8d0', 1.6, 0.9) };
    o.eyeSvg = K => glow(15, -13.5, 5, '#38e8d0', 0.6) + dot(15, -13.5, 2.8, OUTLINE) + dot(15, -13.5, 1.8, '#38e8d0');
    o.extra = (K, pose) => K.limb('M8,-18L4,-25', '#8d99a8', 1.4) + dot(4, -26, 2.6, OUTLINE) + dot(4, -26, 1.6, '#f04a8a');
    return sheet(perchBird(o, 'perch', 0.86, 32, 35), perchBird(o, 'up', 0.86, 32, 35));
  },
  // ---------------------------------------------------------------- egypt
  // Sacred ibis: white body, bare black head and neck, long down-curved bill, black plumes. A wader, so a
  // ground critter: frame 0 stands, frame 1 strides with the bill down, probing.
  ibis: () => {
    const wh = '#f4f0e6', bk = '#2a2228', K = kit(1), { s, ln, limb, eye, hl, at } = K;
    const bird = (st) => [
      st ? limb('M-2,-16L-8,-1M4,-16L8,-1', bk, 1.8) : limb('M-1,-16L-2,-1M5,-16L6,-1', bk, 1.8),
      st ? ln('M-12,0h7M5,0h8', bk, 2) : ln('M-6,0h7M3,0h8', bk, 2),
      s('M-11,-24Q-21,-20 -23,-10Q-17,-14 -9,-17Z', bk, { op: 0, inner: ln('M-12,-20L-20,-12', '#5a5060', 1.4) }),
      s(P.blob([[-13, -22], [-6, -31], [6, -32], [13, -25], [9, -17], [-6, -15], [-12, -17]]), wh, { inner: ln('M-6,-24Q0,-21 7,-24M-4,-20Q2,-17 8,-20', '#c8c0b0', 1.5) + F('M-14,-22L-4,-19L-8,-14L-14,-16Z', bk, 0.85), hi: hl('M-6,-29Q0,-31 6,-30') }),
      st ? limb('M10,-27Q20,-30 24,-22', bk, 3.4) : limb('M10,-28Q16,-36 13,-44', bk, 3.4),
      st ? s(P.ell(26, -19, 4.2, 3.8), bk, { op: 0 }) : s(P.ell(14, -47, 4.4, 4), bk, { op: 0 }),
      st ? limb('M29,-18Q34,-12 32,-2', bk, 1.8) : limb('M18,-48Q28,-47 30,-36', bk, 1.8),
      st ? dot(27, -20.5, 1.2, '#e8dcc0') : dot(15.5, -48.5, 1.2, '#e8dcc0'),
    ].join('');
    return sheet(at(bird(0), 30, 60), at(bird(1), 26, 60));
  },
  // Scarab rolling its ball of dung: frame 0 resting beside it, frame 1 pushing (the ball's marks turn).
  scarab: () => {
    const c = '#26303e', sheen = '#5a9ab8', ball = '#8a6a44', K = kit(1), { s, ln, limb, eye, hl, at } = K;
    const dung = (x, a) => tr(s(P.ell(0, -8, 8), ball, { inner: rot(ln('M-5,-10l3,2M2,-4l3,-2M-2,-14l2,3', shade(ball, -0.35), 1.4), a, 0, -8), hi: hl('M-4,-12q2,-2 5,-2', 1.6, 0.4) }), x, 0);
    const beetle = (push) => {
      const legs = push ? limb('M-4,-6L-8,0M0,-6L-1,0M5,-8L10,-14M6,-6L11,-7', c, 1.4) : limb('M-5,-4L-8,0M0,-4L0,0M5,-4L8,0', c, 1.4);
      return [legs,
        s(P.blob([[-10, -5], [-8, -11], [0, -13], [7, -10], [9, -5], [0, -3]]), c, { inner: ln('M-1,-13L-1,-4', '#10141c', 1.4), hi: hl('M-6,-10Q-2,-12 2,-12', 1.6, 0.5) + F(P.ell(-4, -9, 3, 1.6), sheen, 0.55) }),
        s('M7,-10L12,-11L13,-7L9,-5Z', c, { op: 0, sw: 2 }), s('M12,-11l3,-3l1,2l-2,2ZM13,-8l3,0l-1,2Z', c, { op: 0, sw: 1.6 }),
      ].join('');
    };
    return sheet(at(dung(16, 0) + beetle(0), 26, 60), at(dung(19, 40) + rot(beetle(1), -14, -8, 0), 22, 60));
  },
  // Desert cat: a sandy wildcat with big ears, a ringed tail, and the temple's gold earring.
  desert_cat: () => {
    const c = '#d8b47a', dk = '#9a7442', lt = '#f4e4c0', K = kit(1), { s, ln, eye, hl, at } = K;
    const leg = (x, a, far) => tr(rot(s(P.cap(0, 0, 0, 14, 3.4, 3), far ? shade(c, -0.22) : c, { op: 0, inner: F(P.rr(-5, 12, 10, 6), lt) + ln('M-4,5h8', dk, 1.2) }), a, 0, 0), x, 0);
    const headD = P.blob([[-6, -6], [0, -9], [7, -7], [9, -1], [5, 4], [-4, 4], [-8, -1]]);
    const catHead = (x, y) => tr([
      s('M-7,-5L-7,-18L1,-8Z', c, { op: 0, sw: 2, inner: F('M-6,-8L-6,-14L-2,-8Z', '#e8b0a0') }), s('M1,-8L7,-18L8,-5Z', c, { op: 0, sw: 2 }),
      s(headD, c, { op: 0.15, inner: ln('M-2,-8l1,3M1,-8l0,3M3,-8l-0.5,3', dk, 1.3) }),
      F(P.ell(5, 1, 4, 3), lt), dot(9, -0.5, 1.3, '#c87060'), ln('M8,2l6,-1M8,3l6,1', '#f4efe4', 0.9),
      dot(3, -3, 1.9, '#9ac840') + dot(3.3, -3, 0.8, OUTLINE), ln('M0.5,-3.5l-2,1.5', OUTLINE, 1),
      dot(-5, 2, 1.6, '#e2b648'),
    ].join(''), x, y);
    const tail = d => D(d, OUTLINE, 7.5) + D(d, c, 2.5) + D(d, dk, 2.5, 1).replace('stroke-linecap="round"', 'stroke-dasharray="2.5 3.5" stroke-linecap="butt"');
    const sitting = [
      tail('M-10,-1Q-23,-1 -22,-9Q-21,-14 -17,-14'), dot(-17, -14, 2, OUTLINE),
      s(P.blob([[-13, 2], [-12, -10], [-4, -20], [5, -20], [8, -10], [6, 2]]), c, { inner: ln('M-10,-6l5,-2M-11,-1l5,-2M-2,-14l4,-1', dk, 1.6) + F(P.ell(5, -8, 4, 9), lt), hi: hl('M-8,-12Q-4,-18 2,-18') }),
      s(P.rr(1, -6, 5, 8, 2.5), c, { op: 0 }),
      catHead(5, -22),
    ].join('');
    const walking = [
      leg(-11, 0, 1), leg(10, 16, 1),
      tail('M-15,-8Q-26,-10 -26,-22'), dot(-26, -22, 2, OUTLINE),
      s(P.blob([[-16, -6], [-8, -11], [8, -11], [14, -6], [12, 2], [-14, 2]]), c, { inner: ln('M-8,-10l2,5M-2,-11l2,5M4,-11l2,5', dk, 1.6) + F(P.ell(0, 3, 12, 3), lt), hi: hl('M-8,-9h12') }),
      leg(-9, 20), leg(12, -8),
      catHead(16, -12),
    ].join('');
    return sheet(at(sitting, 32, 58), at(walking, 30, 44));
  },
};

const WILDLIFE = W;
module.exports = { WILDLIFE };
