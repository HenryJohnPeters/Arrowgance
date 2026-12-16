// Brand pieces: logo (hand-built letterforms, no system fonts), app icon, splash arrow, time portal.
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { OUTLINE, shade, mix, rect, circle, ellipse, line, pathD, g, svg, n, rng, linearGradient, radialGradient } = L;
const { T, P, oline, hi, flat, pts2d, starPts, tf } = K;

// ---------------------------------------------------------------- geometry helpers
const bez = (p0, p1, p2, p3, k = 24) => Array.from({ length: k + 1 }, (_, i) => { const t = i / k, u = 1 - t; return [u * u * u * p0[0] + 3 * u * u * t * p1[0] + 3 * u * t * t * p2[0] + t * t * t * p3[0], u * u * u * p0[1] + 3 * u * u * t * p1[1] + 3 * u * t * t * p2[1] + t * t * t * p3[1]]; });
const arcPts = (cx, cy, r, a0, a1, k = 32, ry = r) => Array.from({ length: k + 1 }, (_, i) => { const a = (a0 + (a1 - a0) * i / k) * Math.PI / 180; return [cx + Math.cos(a) * r, cy + Math.sin(a) * ry]; });
const dedupe = pts => pts.filter((p, i) => !i || Math.hypot(p[0] - pts[i - 1][0], p[1] - pts[i - 1][1]) > 1e-6);
/** Closed outline of a stroke of varying width along a sampled centreline. wf(t) = full width at t in 0..1 (by arc length). */
function ribbon(pts, wf) {
  pts = dedupe(pts);
  const N = pts.length, len = [0];
  for (let i = 1; i < N; i++) len.push(len[i - 1] + Math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]));
  const Lr = [], Rr = [];
  for (let i = 0; i < N; i++) {
    const a = pts[Math.max(0, i - 1)], b = pts[Math.min(N - 1, i + 1)], dx = b[0] - a[0], dy = b[1] - a[1], d = Math.hypot(dx, dy) || 1;
    const w = wf(len[i] / len[N - 1]) / 2, nx = -dy / d, ny = dx / d;
    Lr.push([pts[i][0] + nx * w, pts[i][1] + ny * w]); Rr.push([pts[i][0] - nx * w, pts[i][1] - ny * w]);
  }
  return pts2d(Lr.concat(Rr.reverse()));
}
/** Arc-length resample helper: point and tangent at distance s along a polyline. */
function along(pts, s) {
  let acc = 0;
  for (let i = 1; i < pts.length; i++) { const d = Math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]); if (acc + d >= s) { const t = (s - acc) / d; return [pts[i - 1][0] + (pts[i][0] - pts[i - 1][0]) * t, pts[i - 1][1] + (pts[i][1] - pts[i - 1][1]) * t, Math.atan2(pts[i][1] - pts[i - 1][1], pts[i][0] - pts[i - 1][0])]; } acc += d; }
  const a = pts[pts.length - 2], b = pts[pts.length - 1]; return [b[0], b[1], Math.atan2(b[1] - a[1], b[0] - a[0])];
}

// ---------------------------------------------------------------- display capitals (unit box: cap height 100, baseline y=100)
/** A stem between two points with horizontally cut ends and gently flared (waisted) sides. */
function bar(x1, y1, x2, y2, w, fl = 3.2, fl2 = fl) {
  const len = Math.hypot(x2 - x1, y2 - y1), k = len / Math.abs(y2 - y1), h1 = (w / 2 + fl) * k, h2 = (w / 2 + fl2) * k, hm = (w / 2) * k, c = 2 * hm - (h1 + h2) / 2, mx = (x1 + x2) / 2, my = (y1 + y2) / 2;
  return `M${n(x1 - h1)},${n(y1)} Q${n(mx - c)},${n(my)} ${n(x2 - h2)},${n(y2)} L${n(x2 + h2)},${n(y2)} Q${n(mx + c)},${n(my)} ${n(x1 + h1)},${n(y1)} Z`;
}
const SW_ = 24, DW = 21;     // stem and diagonal weights
const S_SPINE = [].concat(bez([72, 28], [66, 6], [23, 4], [21, 29], 18), bez([21, 29], [19, 54], [71, 46], [69, 73], 22), bez([69, 73], [67, 97], [24, 96], [15, 73], 18));
const GLYPH = {
  A: { w: 106, d: [bar(51, 0, 14, 100, DW, 0, 3.2), bar(55, 0, 92, 100, DW, 0, 3.2), ribbon([[30, 59], [53, 76], [76, 59]], () => 11)] },
  R: { w: 94, d: [bar(18, 0, 18, 100, SW_), 'M18,0 H50 C78,0 90,13 90,29.5 C90,46 78,59 50,59 H18 Z M30,15 H50 C61,15 66,21.5 66,29.5 C66,37.5 61,44 50,44 H30 Z', bar(51, 54, 80, 100, DW + 1)] },
  O: { w: 106, d: ['M53,-2 C22,-2 3,20 3,50 C3,80 22,102 53,102 C84,102 103,80 103,50 C103,20 84,-2 53,-2 Z M53,14 C68,14 78,28 78,50 C78,72 68,86 53,86 C38,86 28,72 28,50 C28,28 38,14 53,14 Z'] },
  W: { w: 136, d: [bar(14, 0, 40, 100, DW), bar(68, 4, 40, 100, DW), bar(68, 4, 96, 100, DW), bar(122, 0, 96, 100, DW)] },
  D: { w: 102, d: [bar(18, 0, 18, 100, SW_), 'M18,0 H44 C82,0 99,22 99,50 C99,78 82,100 44,100 H18 Z M30,15 H44 C63,15 73,29 73,50 C73,71 63,85 44,85 H30 Z'] },
  Y: { w: 100, d: [bar(13, 0, 50, 56, DW), bar(87, 0, 50, 56, DW), bar(50, 48, 50, 100, SW_)] },
  N: { w: 106, d: [bar(18, 0, 18, 100, DW), bar(88, 0, 88, 100, DW), bar(21, 0, 85, 100, DW)] },
  M: { w: 128, d: [bar(18, 0, 18, 100, DW), bar(110, 0, 110, 100, DW), bar(22, 0, 64, 80, DW), bar(106, 0, 64, 80, DW)] },
  I: { w: 36, d: [bar(18, 0, 18, 100, SW_)] },
  C: { w: 96, d: [ribbon(arcPts(54, 50, 40.5, -47, -313, 48, 42.5), t => 16 + 10 * Math.sin(Math.PI * t) + 8 * Math.pow(Math.abs(2 * t - 1), 6))] },
  S: { w: 90, d: [ribbon(S_SPINE, t => 15.5 + 9.5 * Math.pow(Math.sin(Math.PI * t), 2) + 7 * Math.pow(Math.abs(2 * t - 1), 8))] },
};
const TRACK = 10;
const textWidth = s => [...s].reduce((a, c) => a + GLYPH[c].w + TRACK, -TRACK);
/** One pass over a word: every glyph path with the given paint. `at` is the transform into pixel space (paths are emitted flat so the pass is valid inside a clipPath). */
function word(s, at, paint) {
  let x = 0; const out = [];
  for (const c of s) { for (const d of GLYPH[c].d) out.push(pathD(d, { ...paint, transform: `${at} translate(${n(x)} 0)` })); x += GLYPH[c].w + TRACK; }
  return out.join('');
}
/**
 * Fully dressed lettering: outline, extruded lip, gold face with a bevel (light top-left, shade low-right).
 * x,y = top-left of the cap box; sc = px per unit.
 */
function lettering(s, x, y, sc, id, o = {}) {
  const { face = T.gold, light = T.goldLight, dark = T.goldDark, lip = T.goldDeep, ow = 9, drop = 9, bev = 4 } = o;
  const at = (dx, dy) => `translate(${n(x + dx)} ${n(y + dy)}) scale(${sc})`;
  const solid = (col, grow) => ({ fill: col, fillRule: 'evenodd', stroke: col, strokeWidth: n(grow * 2 / sc), strokeLinejoin: 'round' });
  const plain = col => ({ fill: col, fillRule: 'evenodd' }), clip = { clipRule: 'evenodd' };
  const out = [];
  out.push(word(s, at(0, drop), solid(OUTLINE, ow)), word(s, at(0, 0), solid(OUTLINE, ow)));
  out.push(word(s, at(0, drop), solid(lip, 1.5)));
  out.push(word(s, at(0, 0), solid(OUTLINE, 3)));
  // bevel: the whole face in `light`; `dark` wherever the face shifted down-right covers (leaves light on
  // the top-left edges); the face colour where both shifted copies overlap (leaves dark low-right).
  out.push(`<clipPath id="${id}b">${word(s, at(bev * 0.8, bev), clip)}</clipPath><clipPath id="${id}c">${word(s, at(-bev * 0.8, -bev), clip)}</clipPath>`);
  out.push(word(s, at(0, 0), plain(light)));
  out.push(g(word(s, at(0, 0), plain(dark)), { 'clip-path': `url(#${id}b)` }));
  out.push(g(g(word(s, at(0, 0), plain(face)), { 'clip-path': `url(#${id}b)` }), { 'clip-path': `url(#${id}c)` }));
  return out.join('');
}

// ---------------------------------------------------------------- the italic hand (broad-nib strokes, unit box: baseline 100, x-height 50)
const HAND = {
  H: { w: 80, d: ['M3,12 Q6,3 14,5 V100', 'M62,4 V100', 'M14,54 H62'] },
  B: { w: 72, d: ['M4,10 Q8,3 14,5 V100', 'M14,6 H34 C58,6 58,50 34,51 H14', 'M34,51 C66,52 66,100 34,100 H14'] },
  o: { w: 56, d: ['M28,50 C13,50 7,62 7,75 C7,90 15,100 28,100 C41,100 49,90 49,75 C49,62 43,50 28,50 Z'] },
  d: { w: 62, d: ['M47,62 C41,51 27,48 17,56 C5,66 5,90 17,98 C29,104 43,96 47,84', 'M47,2 V86 Q47,100 58,97'] },
  e: { w: 54, d: ['M8,77 H45 C47,59 37,50 28,50 C15,50 7,62 7,76 C7,92 17,100 29,100 C37,100 43,96 47,90'] },
  h: { w: 60, d: ['M3,9 Q7,1 12,3 V100', 'M12,68 C18,55 32,48 40,52 C48,56 48,64 48,72 V86 Q48,100 59,97'] },
  a: { w: 62, d: ['M47,62 C41,51 27,48 17,56 C5,66 5,90 17,98 C29,104 43,96 47,84', 'M47,52 V86 Q47,100 58,97'] },
  v: { w: 54, d: ['M3,56 Q6,50 10,53 L27,100 L47,52'] },
  i: { w: 30, d: ['M4,57 Q8,50 13,53 V86 Q13,100 24,97', 'M12,29 L15,26'] },
  u: { w: 62, d: ['M3,57 Q7,50 12,53 V80 C12,96 22,100 30,100 C40,100 47,90 47,80', 'M47,52 V86 Q47,100 58,97'] },
  r: { w: 44, d: ['M3,57 Q7,50 12,53 V100', 'M12,68 C18,56 28,50 40,54'] },
  ' ': { w: 30, d: [] },
};
/** Broad-nib calligraphy: each centreline is stroked several times, offset along the nib edge. */
function hand(s, x, y, sc, { ink = T.parchLight, ow = 5, nib = 5.2, pen = 4.2, slant = -13, track = 0 } = {}) {
  const offs = [-1, -0.5, 0, 0.5, 1].map(t => [0.74 * nib * t, -0.67 * nib * t]);
  const pass = (col, w) => { let cx = 0; const out = []; for (const c of s) { const gl = HAND[c]; for (const d of gl.d) for (const [ox, oy] of offs) out.push(pathD(d, { fill: 'none', stroke: col, strokeWidth: n(w), strokeLinecap: 'round', strokeLinejoin: 'round', transform: `translate(${n(cx + ox)} ${n(oy)})` })); cx += gl.w + track; } return out.join(''); };
  return g(pass(OUTLINE, pen + ow * 2 / sc) + pass(ink, pen), { transform: `translate(${n(x)} ${n(y)}) scale(${sc}) skewX(${slant})` });
}
const handWidth = (s, track = 0) => [...s].reduce((a, c) => a + HAND[c].w + track, 0);

// ---------------------------------------------------------------- a big, properly drawn arrow (splash, logo)
/** Arrow pointing +x with its tip at (0,0); length len. Returns svg in local space. */
function bigArrow(len, { shaftW = 9, sw = 4, fletch = T.wax, head = T.steelLight, scale = 1 } = {}) {
  const out = [], s = scale, hl = 54 * s, hw = 21 * s, fl = 76 * s, fw = 24 * s, x0 = -len;
  out.push(oline(`M${n(x0 + 6 * s)},0 H${n(-hl * 0.75)}`, T.wood, shaftW, sw, { strokeLinecap: 'butt' }));
  out.push(pathD(`M${n(x0 + 10 * s)},${n(-shaftW * 0.18)} H${n(-hl)}`, { stroke: '#fff', strokeWidth: shaftW * 0.22, opacity: 0.35, fill: 'none' }));
  // fletching: two vanes, the far one darker; a cut notch at the back
  const vane = dir => `M${n(x0 + fl)},0 L${n(x0 + fl * 0.78)},${n(dir * fw)} L${n(x0 + 2 * s)},${n(dir * fw)} L${n(x0 + 14 * s)},${n(dir * fw * 0.5)} L${n(x0 + 4 * s)},0 Z`;
  out.push(pathD(vane(1), P(shade(fletch, -0.22), sw)), pathD(vane(-1), P(fletch, sw)));
  for (const f of [0.3, 0.5, 0.7]) out.push(pathD(`M${n(x0 + fl * f)},${n(-fw + 2 * s)} L${n(x0 + fl * (f + 0.16))},${n(-3 * s)}`, { stroke: shade(fletch, -0.3), strokeWidth: 2 * s + 0.5, strokeLinecap: 'round', fill: 'none' }));
  out.push(pathD(`M${n(x0 + 8 * s)},${n(-fw + 4 * s)} H${n(x0 + fl * 0.6)}`, { stroke: '#fff', strokeWidth: 2.5 * s, strokeLinecap: 'round', opacity: 0.35, fill: 'none' }));
  out.push(line(x0 + 4 * s, 0, x0 + fl, 0, { strokeWidth: sw * 0.75 }));
  // nock and bindings
  out.push(rect(x0 - 2 * s, -shaftW / 2 - 1, 8 * s, shaftW + 2, P(T.gold, sw * 0.75), 2));
  out.push(rect(x0 + fl + 2 * s, -shaftW / 2 - 1.5, 9 * s, shaftW + 3, P(T.gold, sw * 0.75), 2), rect(-hl * 0.92, -shaftW / 2 - 2, 12 * s, shaftW + 4, P(T.gold, sw * 0.75), 2));
  // broadhead
  out.push(pathD(`M0,0 L${n(-hl)},${n(-hw)} L${n(-hl * 0.74)},0 L${n(-hl)},${n(hw)} Z`, P(head, sw)));
  out.push(flat(`M${n(-6 * s)},0 L${n(-hl + 3 * s)},${n(hw - 3 * s)} L${n(-hl * 0.74 + 2 * s)},0 Z`, T.steelDark, 0.65));
  out.push(pathD(`M${n(-hl + 8 * s)},${n(-hw + 7 * s)} L${n(-16 * s)},${n(-3.500 * s)}`, { stroke: '#fff', strokeWidth: 3 * s, strokeLinecap: 'round', opacity: 0.85, fill: 'none' }));
  return out.join('');
}

// ---------------------------------------------------------------- logo, 1024×512
/** Glyph's left edge (px) in a word set at x with scale sc. */
const glyphX = (s, i, x, sc) => x + [...s].slice(0, i).reduce((a, c) => a + GLYPH[c].w + TRACK, 0) * sc;
function logo() {
  const out = [], defs = [];
  // ARROW flush left, DYNAMICS flush right. The arrow's flight path threads the lettering: it dives
  // through the O of ARROW (behind its crown, in front of its foot), through the A of DYNAMICS the same
  // way, skims along under the line, turns up through the C, and the arrow itself bursts out top-right.
  const s1 = 1.32, s2 = 1.0, x1 = 46, y1 = 62, w2 = textWidth('DYNAMICS') * s2, x2 = 992 - w2, y2 = 250;
  const oX = glyphX('ARROW', 3, x1, s1) + 53 * s1, aX = glyphX('DYNAMICS', 3, x2, s2) + 53 * s2, cX = glyphX('DYNAMICS', 6, x2, s2) + 54 * s2;
  const dX = (oX + aX) / 2;
  const ang = -64 * Math.PI / 180, dir = [Math.cos(ang), Math.sin(ang)], alen = 236, nock = [cX + 20, 240], tip = [nock[0] + dir[0] * alen, nock[1] + dir[1] * alen];
  const o0 = [dX - 34, 38];
  const pts = dedupe([].concat(
    bez([26, 112], [80, 14], [dX - 120, -6], o0, 40),                                         // a long arc over A-R-R
    bez(o0, [dX + 14, 66], [dX + 6, 240], [dX, 330], 40),                                     // diving through the O and the A
    bez([dX, 330], [dX - 5, 418], [cX - 12, 420], [cX, 336], 40),                              // the swoop under the line
    bez([cX, 336], [cX + 4, 300], [nock[0] - dir[0] * 34, nock[1] - dir[1] * 34], nock, 20)));  // up through the C to the nock
  const trail = ribbon(pts, t => 1.8 + 11.5 * Math.pow(t, 0.7));
  const core = ribbon(pts, t => Math.max(0, 4 * Math.pow(t, 1.2) - 0.4));
  const trailPaint = () => pathD(trail, { fill: OUTLINE, stroke: OUTLINE, strokeWidth: 8, strokeLinejoin: 'round' }) + pathD(trail, { fill: T.waxLight }) + pathD(core, { fill: '#ffd7c0', opacity: 0.85 });
  const nicks = [];
  out.push(trailPaint(), ...nicks);                                         // the whole trail, behind the type
  out.push(lettering('ARROW', x1, y1, s1, 'la'));
  out.push(lettering('DYNAMICS', x2, y2, s2, 'lb', { ow: 8, drop: 8, bev: 3.5 }));
  // ... and again, in front, only where it crosses the foot of the O, the bar of the A and the foot of the C
  // (each zone starts and ends in open space or inside a counter, so the two passes meet invisibly)
  const zones = [[dX - 44, 150, 88, 78], [dX - 44, 293, 88, 60], [cX - 44, 306, 88, 70]];
  defs.push(`<clipPath id="front">${zones.map(([x, y, w, h]) => rect(x, y, w, h)).join('')}</clipPath>`);
  out.push(g(trailPaint(), { 'clip-path': 'url(#front)' }));
  out.push(tf(bigArrow(alen, { shaftW: 10, sw: 4, scale: 1.12 }), `translate(${n(tip[0])} ${n(tip[1])}) rotate(${n(ang * 180 / Math.PI)})`));
  // a few sparks where it punched out of the C
  for (const [x, y, r] of [[nock[0] - 26, nock[1] + 4, 9], [nock[0] + 28, nock[1] + 22, 7], [nock[0] - 6, nock[1] - 26, 6]]) out.push(pathD(pts2d(starPts(x, y, r, r * 0.38, 4)), P(T.goldLight, 2.5)));
  const hs = 0.62, hw = handWidth('Hood Behaviour', 3) * hs;
  out.push(hand('Hood Behaviour', 560 - hw / 2, 428, hs, { ow: 5, track: 3 }));
  return svg(1024, 512, out, defs.join(''));
}

// ---------------------------------------------------------------- splash arrow, 512×128
function splashArrow() {
  return svg(512, 128, tf(bigArrow(488, { shaftW: 12, sw: 4, scale: 1.55 }), 'translate(502 64)'));
}

// ---------------------------------------------------------------- app icon, 1024×1024, opaque
function appIcon() {
  const out = [], OW = 15, r = rng('appicon');
  const defs = [
    linearGradient('bg', [[0, '#0c1638'], [0.42, '#22408a'], [0.72, '#c4703a'], [1, '#f7b84a']]),
    radialGradient('sun', [[0, '#fff3c4', 1], [0.45, '#ffd070', 0.9], [0.8, '#f79a3c', 0.35], [1, '#f79a3c', 0]]),
    radialGradient('vig', [[0.6, '#000', 0], [1, '#050818', 0.45]]),
  ].join('');
  out.push(rect(0, 0, 1024, 1024, { fill: 'url(#bg)' }));
  out.push(circle(512, 560, 470, { fill: 'url(#sun)' }));
  // clock ticks round the glow: this bow bends time
  for (let i = 0; i < 12; i++) { const a = i * 30 * Math.PI / 180, r0 = i % 3 ? 418 : 400, r1 = 446; out.push(line(512 + Math.cos(a) * r0, 560 + Math.sin(a) * r0, 512 + Math.cos(a) * r1, 560 + Math.sin(a) * r1, { stroke: '#fff3c4', strokeWidth: i % 3 ? 9 : 14, opacity: 0.55 })); }
  out.push(rect(0, 0, 1024, 1024, { fill: 'url(#vig)' }));

  // the arrow's orbit: a tilted ellipse, far half behind the hood, near half in front
  const C = [512, 590], RX = 352, RY = 140, TILT = -16 * Math.PI / 180;
  const orb = a => { const x = Math.cos(a) * RX, y = Math.sin(a) * RY; return [C[0] + x * Math.cos(TILT) - y * Math.sin(TILT), C[1] + x * Math.sin(TILT) + y * Math.cos(TILT)]; };
  const seg = (a0, a1, k = 60) => Array.from({ length: k + 1 }, (_, i) => orb((a0 + (a1 - a0) * i / k) * Math.PI / 180));
  // parameter runs clockwise on screen: starts top-right behind the hood (-25°), goes over the back to the left (-180°), round the front (-360° = right).
  const A0 = -62, A1 = -368, wAt = a => 4 + 40 * Math.pow((a - A0) / (A1 - A0), 1.15);
  const part = (a0, a1) => ribbon(seg(a0, a1), t => wAt(a0 + (a1 - a0) * t));
  const back = part(A0, -180), front = part(-180, A1);
  const trailPaint = d => pathD(d, { fill: OUTLINE, stroke: OUTLINE, strokeWidth: OW * 1.5, strokeLinejoin: 'round' }) + pathD(d, { fill: '#ffe9a8' });
  out.push(trailPaint(back));

  // shoulders and hood
  const cloak = 'M352,690 C250,720 150,800 96,1040 L928,1040 C874,800 774,720 672,690 Z';
  out.push(pathD(cloak, P('#6b4326', OW)));
  out.push(flat('M620,700 C760,740 850,840 890,1040 L700,1040 C690,900 670,800 620,700 Z', '#4a2c18', 0.6));
  out.push(pathD('M330,760 C400,820 470,850 512,850 C554,850 624,820 694,760', { fill: 'none', stroke: '#4a2c18', strokeWidth: 12, strokeLinecap: 'round' }));
  const hood = 'M548,128 C590,96 640,104 664,120 C628,128 610,150 606,168 C700,230 762,350 764,480 C766,590 724,660 676,712 C620,760 404,760 348,712 C300,660 258,590 260,480 C262,330 372,170 548,128 Z';
  out.push(pathD(hood, P(L.PAL.leather, OW)));
  out.push(flat('M606,168 C700,230 762,350 764,480 C766,590 724,660 676,712 C650,734 600,746 560,750 C650,660 690,560 680,440 C672,330 640,240 606,168 Z', '#55351d', 0.65));
  out.push(pathD('M330,420 C340,330 400,240 480,190', { fill: 'none', stroke: '#a5713f', strokeWidth: 16, strokeLinecap: 'round', opacity: 0.9 }));
  // the opening: rolled rim, then the dark
  const rim = 'M514,262 C410,268 340,370 344,490 C348,610 426,704 514,708 C602,704 680,610 684,490 C688,370 618,268 514,262 Z';
  const face = 'M514,300 C434,306 380,390 383,490 C386,594 446,672 514,676 C582,672 642,594 645,490 C648,390 594,306 514,300 Z';
  out.push(pathD(rim, P('#8f5d36', OW * 0.8)));
  // A man in a hood, not a pair of lamps in a sack: the hood shadows the upper face, the jaw is lit.
  out.push(`<clipPath id="fc"><path d="${face}"/></clipPath>`);
  const skin = '#c98d64', fo = [];
  fo.push(rect(360, 280, 310, 420, { fill: skin }));
  fo.push(flat('M560,470 C600,520 620,600 600,690 L680,690 L680,440 Z', '#8a5a3c', 0.55));                                   // shade, right of face
  fo.push(flat('M400,548 C420,640 470,680 514,682 C558,680 608,640 628,548 C600,590 560,612 514,612 C468,612 428,590 400,548 Z', '#7a5038', 0.85));   // stubble band
  for (let i = 0; i < 34; i++) { const a = r.range(0.1, Math.PI - 0.1), rr = r.range(0.8, 1.02); fo.push(circle(514 + Math.cos(a) * 98 * rr, 560 + Math.sin(a) * 96 * rr, 3.4, { fill: '#3a2618', opacity: 0.85 })); }
  fo.push(pathD('M476,596 Q514,588 552,598', { fill: 'none', stroke: '#3a2618', strokeWidth: 9, strokeLinecap: 'round' }));   // a dry, flat mouth
  fo.push(pathD('M500,520 Q498,548 510,554 Q524,558 532,548', { fill: 'none', stroke: '#7a4e34', strokeWidth: 8, strokeLinecap: 'round' }));   // nose
  // the hood's shadow: everything above the cheekbones
  fo.push(pathD('M360,280 H670 V496 Q514,548 360,496 Z', { fill: '#1d1410' }));
  fo.push(flat('M360,496 Q514,548 670,496 V528 Q514,584 360,528 Z', '#1d1410', 0.38));
  out.push(g(fo, { 'clip-path': 'url(#fc)' }), pathD(face, { fill: 'none', stroke: OUTLINE, strokeWidth: OW * 0.6 }));
  // two eye glints in the dark, with a brow cut for attitude
  for (const sx of [-1, 1]) {
    const ex = 514 + sx * 58, ey = 452;
    out.push(ellipse(ex, ey, 21, 12, { fill: '#fffbe8', transform: `rotate(${-sx * 14} ${ex} ${ey})` }));
    out.push(pathD(`M${ex - sx * 30},${ey - 4} L${ex + sx * 26},${ey - 24}`, { stroke: '#1d1410', strokeWidth: 14, strokeLinecap: 'round', fill: 'none' }));
  }
  // clasp
  out.push(pathD(pts2d(starPts(512, 792, 46, 30, 4)), P(T.gold, OW * 0.7)), circle(512, 792, 12, { fill: T.wax, stroke: OUTLINE, strokeWidth: 6 }));

  // near half of the orbit, then the arrowhead leading it
  out.push(trailPaint(front));
  const tipA = A1 * Math.PI / 180, [hx, hy] = orb(tipA), [h2x, h2y] = orb(tipA + 0.02), ang = Math.atan2(hy - h2y, hx - h2x) * 180 / Math.PI;
  // a proper broadhead on a short length of shaft, riding the front of the trail (not a cursor)
  const sc = 2.1, hl = 54 * sc, hw = 21 * sc, shaft = 24;
  const ah = [];
  ah.push(pathD(`M${-shaft - hl * 0.6},0 H${-hl * 0.7}`, { stroke: OUTLINE, strokeWidth: 30, strokeLinecap: 'round', fill: 'none' }));
  ah.push(pathD(`M${-shaft - hl * 0.6},0 H${-hl * 0.7}`, { stroke: T.wood, strokeWidth: 16, strokeLinecap: 'round', fill: 'none' }));
  ah.push(pathD(`M${-shaft - hl * 0.6},-3 H${-hl * 0.8}`, { stroke: '#fff', strokeWidth: 4, strokeLinecap: 'round', opacity: 0.35, fill: 'none' }));
  ah.push(rect(-hl * 0.98, -14, 28, 28, P(T.gold, OW * 0.6), 5));
  ah.push(pathD(`M0,0 L${-hl},${-hw} L${-hl * 0.74},0 L${-hl},${hw} Z`, P(T.steelLight, OW * 0.8)));
  ah.push(flat(`M${-12},0 L${-hl + 8},${hw - 8} L${-hl * 0.74 + 4},0 Z`, T.steelDark, 0.65));
  ah.push(pathD(`M${-hl + 20},${-hw + 16} L${-34},${-7}`, { stroke: '#fff', strokeWidth: 10, strokeLinecap: 'round', opacity: 0.9, fill: 'none' }));
  const ar = ang * Math.PI / 180, lead = hl * 0.55;
  out.push(tf(ah.join(''), `translate(${n(hx + Math.cos(ar) * lead)} ${n(hy + Math.sin(ar) * lead)}) rotate(${n(ang)})`));
  return svg(1024, 1024, out, defs);
}

// ---------------------------------------------------------------- time portal, 512×512
function portal(size = 512, seed = 'portal', { ticks = true } = {}) {
  const r = rng(seed), c = size / 2, k = size / 512, out = [];
  const defs = [
    radialGradient('pg', [[0, '#bfe9ff', 0], [0.3, '#8fd4ff', 0.04], [0.56, '#6fc0ff', 0.3], [0.72, '#bfeaff', 0.75], [0.8, '#e8f8ff', 0.6], [0.9, '#4f9cf0', 0.28], [1, '#2a60d0', 0]]),
    `<filter id="pb" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="${n(2.2 * k)}"/></filter>`,
    `<filter id="ps" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="${n(0.7 * k)}"/></filter>`,
  ].join('');
  out.push(circle(c, c, 252 * k, { fill: 'url(#pg)' }));
  // swirl: spiral wisps, each a tapered ribbon winding inwards
  const wisp = (a0, sweep, r0, r1, w, col, op, blur) => {
    const pts = Array.from({ length: 41 }, (_, i) => { const t = i / 40, a = (a0 + sweep * t) * Math.PI / 180, rr = (r0 + (r1 - r0) * t * t) * k; return [c + Math.cos(a) * rr, c + Math.sin(a) * rr]; });
    return pathD(ribbon(pts, t => w * k * Math.sin(Math.PI * Math.pow(t, 0.7)) + 0.3), { fill: col, opacity: op, filter: blur ? `url(#${blur})` : undefined });
  };
  const cols = ['#ffffff', '#d8f3ff', '#9fdcff', '#6fb8ff', '#4f8cf0'];
  for (let i = 0; i < 26; i++) out.push(wisp(r.range(0, 360), r.range(70, 170), r.range(178, 238), r.range(120, 196), r.range(8, 22), r.pick(cols), r.range(0.25, 0.6), 'pb'));
  for (let i = 0; i < 22; i++) out.push(wisp(r.range(0, 360), r.range(50, 130), r.range(176, 232), r.range(150, 205), r.range(3, 8), r.pick(cols.slice(0, 3)), r.range(0.6, 0.95), 'ps'));
  if (ticks) {
    // clock face: a dial hairline and sixty ticks, bold on the hours
    out.push(circle(c, c, 213 * k, { fill: 'none', stroke: '#fff', strokeWidth: 2 * k, opacity: 0.55 }));
    for (let i = 0; i < 60; i++) { const a = i * 6 * Math.PI / 180, big = i % 5 === 0, r0 = (big ? 190 : 203) * k, r1 = 213 * k; out.push(line(c + Math.cos(a) * r0, c + Math.sin(a) * r0, c + Math.cos(a) * r1, c + Math.sin(a) * r1, { stroke: '#fff', strokeWidth: (big ? 6 : 2.2) * k, opacity: big ? 0.95 : 0.6 })); }
  }
  for (let i = 0; i < 9; i++) { const a = r.range(0, Math.PI * 2), rr = r.range(150, 240) * k; out.push(pathD(pts2d(starPts(c + Math.cos(a) * rr, c + Math.sin(a) * rr, r.range(5, 12) * k, 1.6 * k, 4)), { fill: '#fff', opacity: r.range(0.7, 1) })); }
  return svg(size, size, out, defs);
}

const BRAND = {
  logo: { svg: logo, size: [1024, 512] },
  icon: { svg: appIcon, size: [1024, 1024] },
  splash_arrow: { svg: splashArrow, size: [512, 128] },
  portal: { svg: () => portal(512, 'portal'), size: [512, 512] },
};
module.exports = { BRAND, portal, ribbon, bez, arcPts, dedupe, along, bigArrow, lettering, hand, textWidth, handWidth };
