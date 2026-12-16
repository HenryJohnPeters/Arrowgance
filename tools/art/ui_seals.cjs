// Era medallions, 256×256: a gold-rimmed round seal per era with one emblem in that era's palette.
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { OUTLINE, PAL, ERA, shade, rect, circle, ellipse, line, pathD, g, svg, n, rng } = L;
const { T, P, oline, hi, flat, pts2d, starPts, tf, rot } = K;

const C = 128, RIM = 122, FIELD = 97;

/** The shared seal: milled gold rim, clipped field, emblem, glass-free flat lighting. */
function seal(field, emblem, { rim = T.gold } = {}) {
  const out = [];
  out.push(circle(C, C, RIM, P(shade(rim, -0.26), 4)));
  out.push(`<clipPath id="rimc"><circle cx="${C}" cy="${C}" r="${RIM - 2}"/></clipPath>`, g(circle(C - 5, C - 6, RIM, { fill: rim }), { 'clip-path': 'url(#rimc)' }));
  for (let i = 0; i < 40; i++) { const a = i * 9 * Math.PI / 180; out.push(line(C + Math.cos(a) * 108, C + Math.sin(a) * 108, C + Math.cos(a) * 116, C + Math.sin(a) * 116, { stroke: T.goldDark, strokeWidth: 3 })); }
  out.push(circle(C, C, 119.5, { fill: 'none', stroke: T.goldDeep, strokeWidth: 1.5, opacity: 0.5 }));
  out.push(pathD(`M${C - 104},${C - 46} A114,114 0 0 1 ${C - 46},${C - 104}`, { fill: 'none', stroke: '#fff', strokeWidth: 6, strokeLinecap: 'round', opacity: 0.55 }));
  out.push(`<clipPath id="fld"><circle cx="${C}" cy="${C}" r="${FIELD}"/></clipPath>`);
  out.push(circle(C, C, FIELD + 4, { fill: T.goldDeep }), circle(C, C, FIELD, { fill: field }));
  out.push(g(emblem, { 'clip-path': 'url(#fld)' }));
  // inner shadow from the raised rim (top-left) and the field's outline
  out.push(pathD(`M${C - 92},${C - 22} A94,94 0 0 1 ${C - 22},${C - 92}`, { fill: 'none', stroke: '#000', strokeWidth: 5, strokeLinecap: 'round', opacity: 0.16 }));
  out.push(circle(C, C, FIELD, { fill: 'none', stroke: OUTLINE, strokeWidth: 3.5 }), circle(C, C, RIM, { fill: 'none', stroke: OUTLINE, strokeWidth: 4 }));
  return svg(256, 256, out);
}
const Ps = (fill, o = {}) => P(fill, 3.5, o);

function medieval() {
  const stone = '#bdb8aa', lo = '#8f8a7e', e = [];
  e.push(rect(20, 150, 216, 90, { fill: '#86b8e0' }));
  e.push(ellipse(128, 246, 150, 62, Ps(ERA.medieval.leaf)));
  // curtain wall with crenels, then the keep
  e.push(pathD('M34,216 V160 H50 V170 H66 V160 H82 V170 H98 V216 Z', Ps(stone)), pathD('M158,216 V170 H174 V160 H190 V170 H206 V160 H222 V216 Z', Ps(stone)));
  e.push(flat('M82,172 H96 V214 H82 Z', lo, 0.6), flat('M206,162 H220 V214 H206 Z', lo, 0.6));
  e.push(pathD('M96,222 V96 H160 V222 Z', Ps(stone)), flat('M140,98 H158 V220 H140 Z', lo, 0.6));
  e.push(pathD('M86,98 V66 H102 V78 H120 V66 H136 V78 H154 V66 H170 V98 Q170,102 166,102 H90 Q86,102 86,98 Z', Ps(shade(stone, 0.12))), flat('M152,80 H168 V98 H152 Z', lo, 0.6));
  e.push(pathD('M116,222 V186 a12,12 0 0 1 24,0 V222 Z', { fill: OUTLINE }), rect(124, 122, 8, 28, { fill: OUTLINE }, 4));
  e.push(pathD('M104,136 h12 M142,158 h10 M104,176 h8 M144,118 h8', { fill: 'none', stroke: lo, strokeWidth: 3, strokeLinecap: 'round' }));
  e.push(line(128, 66, 128, 36, { strokeWidth: 4 }), pathD('M130,38 L168,46 L130,56 Z', Ps(ERA.medieval.b)));
  e.push(hi('M92,72 V92', 3, 0.5));
  return seal(ERA.medieval.a, e);
}

function prehistoric() {
  const e = [], r = rng('seal-pre');
  e.push(circle(128, 150, 74, { fill: '#e0784a' }), circle(128, 150, 50, { fill: '#ffb060', opacity: 0.8 }));
  // eruption
  e.push(pathD(L.blob([[104, 70], [112, 48], [128, 40], [146, 48], [154, 70], [140, 82], [118, 82]]), Ps('#5a4650')));
  e.push(pathD('M110,96 Q104,70 116,58 Q118,78 128,62 Q132,80 142,56 Q152,74 146,96 Z', Ps(PAL.lava)), flat('M120,96 Q118,80 126,74 Q130,84 136,72 Q142,84 138,96 Z', PAL.fireCore));
  // the volcano
  e.push(pathD('M30,214 L102,98 Q128,88 154,98 L226,214 Z', Ps('#5e4e48')), flat('M146,100 L226,214 H176 Z', '#3e302e', 0.6));
  e.push(pathD('M104,100 Q128,112 152,100 L146,112 Q150,134 162,150 Q150,144 142,126 Q138,150 126,166 Q128,134 118,116 Q112,134 100,140 Q110,120 104,100 Z', Ps(PAL.lava)));
  e.push(flat('M118,106 Q128,112 140,106 L136,120 Q132,140 128,150 Q128,126 118,106 Z', PAL.fireCore, 0.9));
  for (const [x, y, s] of [[84, 62, 5], [176, 70, 6], [70, 96, 4], [186, 44, 4]]) e.push(circle(x, y, s, Ps(PAL.lava, { strokeWidth: 2.5 })));
  e.push(rect(20, 204, 216, 40, { fill: ERA.prehistoric.ground, stroke: OUTLINE, strokeWidth: 3.5 }));
  // a mammoth tusk across the foreground
  const tusk = 'M50,150 C40,210 110,236 196,196 C202,192 204,186 198,184 C130,204 86,196 74,150 C72,140 52,140 50,150 Z';
  e.push(pathD(tusk, Ps(PAL.bone)), flat('M60,188 C90,226 150,222 196,196 C202,192 204,186 198,184 C150,206 100,214 60,188 Z', '#b9aa84', 0.7));
  e.push(pathD('M60,170 q8,2 12,-2 M68,190 q8,0 12,-6 M84,204 q8,-2 10,-8', { fill: 'none', stroke: '#b9aa84', strokeWidth: 2.5, strokeLinecap: 'round' }), hi('M58,152 Q60,176 74,192', 3, 0.6));
  return seal(ERA.prehistoric.a, e);
}

function roman() {
  const marble = '#efe6d0', lo = '#bdae8e', e = [];
  e.push(circle(128, 128, 70, { fill: '#d8483a', opacity: 0.55 }));
  // laurel: two sprays rising from the bottom, leaves alternating either side of the stem
  const spray = [oline('M124,214 C70,206 40,150 60,62', T.goldDark, 3.5, 2.5)];
  for (let i = 0; i < 9; i++) {
    const phi = 104 + i * 15.5, a = phi * Math.PI / 180, px = 128 + Math.cos(a) * 80, py = 128 + Math.sin(a) * 80;
    for (const side of [-1, 1]) spray.push(tf(pathD('M0,0 C7,-9 21,-9 29,0 C21,7 7,7 0,0 Z', Ps(side < 0 ? '#ecc458' : T.gold, { strokeWidth: 3 })) + line(4, 0, 20, 0, { stroke: T.goldDeep, strokeWidth: 1.8 }), `translate(${n(px)} ${n(py)}) rotate(${n(phi + 90 + side * 34)})`));
  }
  e.push(spray.join(''), tf(spray.join(''), 'translate(256 0) scale(-1 1)'));
  // column
  e.push(rect(96, 190, 64, 14, Ps(marble), 3), rect(102, 178, 52, 14, Ps(marble), 3));
  e.push(pathD('M108,180 L110,82 H146 L148,180 Z', Ps(marble)), flat('M136,84 H145 L147,178 H137 Z', lo, 0.6));
  e.push(pathD('M118,90 V174 M128,90 V174 M138,90 V174', { fill: 'none', stroke: lo, strokeWidth: 3, strokeLinecap: 'round' }));
  e.push(rect(98, 54, 60, 12, Ps(marble), 3));
  e.push(pathD('M100,84 C88,84 86,66 98,66 H158 C170,66 168,84 156,84 Z', Ps(marble)), circle(101, 75, 4, { fill: 'none', stroke: lo, strokeWidth: 2.5 }), circle(155, 75, 4, { fill: 'none', stroke: lo, strokeWidth: 2.5 }));
  e.push(hi('M113,92 V150', 3, 0.7), flat('M146,192 H158 V202 H146 Z', lo, 0.6));
  return seal(ERA.roman.accent, e);
}

function west() {
  const e = [], cactus = (x, y, s) => tf(pathD('M-7,40 V-26 a7,7 0 0 1 14,0 V40 Z', Ps('#6f9150')) + oline('M-7,10 H-18 a4,4 0 0 1 -4,-4 V-8', '#6f9150', 9, 3.5) + oline('M7,18 H18 a4,4 0 0 0 4,-4 V-2', '#6f9150', 9, 3.5) + pathD('M-7,40 V-26 a7,7 0 0 1 14,0 V40 Z', { fill: '#6f9150' }) + pathD('M0,-22 V36', { stroke: '#4c6a36', strokeWidth: 2.5, strokeLinecap: 'round', fill: 'none' }), `translate(${x} ${y}) scale(${s})`);
  e.push(rect(20, 20, 216, 120, { fill: ERA.west.b }), circle(128, 168, 62, { fill: '#f0a860' }), circle(128, 168, 44, { fill: '#ffe0a0' }));
  e.push(pathD('M20,176 H52 V160 H96 V176 H150 V166 H196 V176 H236 V240 H20 Z', Ps(ERA.west.rock)), flat('M80,160 H96 V176 H80 Z M180,166 H196 V176 H180 Z', '#7c4426', 0.6));
  e.push(rect(20, 192, 216, 50, { fill: ERA.west.accent, stroke: OUTLINE, strokeWidth: 3.5 }));
  e.push(cactus(58, 176, 1.05), cactus(200, 180, 0.9));
  // sheriff's star: five points, ball tips, a plain boss
  const pts = starPts(128, 116, 66, 29, 5), tips = starPts(128, 116, 66, 66, 5).filter((_, i) => i % 2 === 0);
  e.push(tips.map(([x, y]) => circle(x, y, 8, { fill: OUTLINE, stroke: OUTLINE, strokeWidth: 7 })).join(''));
  e.push(pathD(pts2d(pts), Ps(T.gold, { strokeWidth: 4 })), tips.map(([x, y]) => circle(x, y, 8, { fill: T.gold })).join(''));
  e.push(flat(pts2d([pts[2], pts[3], pts[4], pts[5], pts[6], [128, 116]]), T.goldDark, 0.55));
  e.push(circle(128, 116, 19, Ps(T.goldLight, { strokeWidth: 3 })), circle(128, 116, 11, { fill: 'none', stroke: T.goldDark, strokeWidth: 2.5 }));
  e.push(hi('M106,104 L92,98 M122,72 L128,58', 3.5, 0.7));
  return seal(ERA.west.b, e);
}

function sixties() {
  const e = [], pink = ERA.sixties.accent, teal = ERA.sixties.b;
  const neon = (d, col, w = 6) => pathD(d, { fill: 'none', stroke: col, strokeWidth: w + 9, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: 0.25 }) + pathD(d, { fill: 'none', stroke: col, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round' }) + pathD(d, { fill: 'none', stroke: '#fff', strokeWidth: w * 0.32, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: 0.85 });
  // paisley-free: just two flat spotlights on the charcoal
  e.push(flat('M20,20 H120 L60,240 H20 Z', '#2c2660', 0.7), flat('M170,20 H236 V120 Z', '#2c2660', 0.7));
  // the record
  e.push(circle(112, 122, 76, Ps('#16141c', { strokeWidth: 4 })));
  for (const rr of [66, 57, 48, 39]) e.push(circle(112, 122, rr, { fill: 'none', stroke: '#3a3648', strokeWidth: 2.5 }));
  e.push(pathD('M58,92 A62,62 0 0 1 92,62', { fill: 'none', stroke: '#fff', strokeWidth: 7, strokeLinecap: 'round', opacity: 0.25 }), pathD('M166,152 A62,62 0 0 1 132,182', { fill: 'none', stroke: '#fff', strokeWidth: 7, strokeLinecap: 'round', opacity: 0.12 }));
  e.push(circle(112, 122, 28, Ps(pink, { strokeWidth: 3 })), flat('M112,94 A28,28 0 0 1 140,122 L112,122 Z', '#fff', 0.22), circle(112, 122, 16, { fill: 'none', stroke: '#fff', strokeWidth: 2, opacity: 0.7 }), circle(112, 122, 5, { fill: OUTLINE }));
  // a neon martini, the sign over every club door in Soho
  e.push(neon('M146,118 H214 L180,160 Z', teal), neon('M180,160 V206 M160,208 H200', teal));
  e.push(neon('M192,112 L202,88', pink, 4), circle(188, 124, 7, { fill: pink, stroke: '#fff', strokeWidth: 1.5 }));
  return seal(ERA.sixties.a, e);
}

function future() {
  const e = [], cyan = ERA.future.accent, mag = ERA.future.b;
  for (let i = 0; i < 9; i++) e.push(line(20 + i * 27, 20, 20 + i * 27, 236, { stroke: cyan, strokeWidth: 1.5, opacity: 0.14 }), line(20, 20 + i * 27, 236, 20 + i * 27, { stroke: cyan, strokeWidth: 1.5, opacity: 0.14 }));
  e.push(circle(128, 128, 84, { fill: ERA.future.a, opacity: 0.8 }));
  // atom orbits round a robot's eye
  const orbit = deg => `<ellipse cx="128" cy="128" rx="90" ry="34" transform="rotate(${deg} 128 128)" fill="none" stroke="${OUTLINE}" stroke-width="10"/>`;
  const orbit2 = deg => `<ellipse cx="128" cy="128" rx="90" ry="34" transform="rotate(${deg} 128 128)" fill="none" stroke="${cyan}" stroke-width="4.500"/>`;
  e.push([0, 60, 120].map(orbit).join(''), [0, 60, 120].map(orbit2).join(''));
  e.push(circle(128, 128, 44, Ps(PAL.metal, { strokeWidth: 4 })), flat('M128,84 A44,44 0 0 1 128,172 A60,60 0 0 0 128,84 Z', PAL.metalDark, 0.7), circle(128, 128, 33, Ps('#0c1424', { strokeWidth: 3 })));
  e.push(circle(128, 128, 24, { fill: 'none', stroke: cyan, strokeWidth: 12, opacity: 0.25 }), circle(128, 128, 24, { fill: 'none', stroke: cyan, strokeWidth: 6 }), circle(128, 128, 9, { fill: mag }), circle(128, 128, 9, { fill: 'none', stroke: '#fff', strokeWidth: 1.5, opacity: 0.6 }));
  e.push(ellipse(116, 114, 8, 5, { fill: '#fff', opacity: 0.85, transform: 'rotate(-35 116 114)' }));
  for (const a of [45, 135, 225, 315]) e.push(circle(128 + Math.cos(a * Math.PI / 180) * 38.5, 128 + Math.sin(a * Math.PI / 180) * 38.5, 2.6, { fill: OUTLINE }));
  for (const [deg, t] of [[0, 20], [60, 200], [120, 110]]) { const a = t * Math.PI / 180, x = Math.cos(a) * 90, y = Math.sin(a) * 34, d = deg * Math.PI / 180; e.push(circle(128 + x * Math.cos(d) - y * Math.sin(d), 128 + x * Math.sin(d) + y * Math.cos(d), 8, Ps(mag, { strokeWidth: 3 }))); }
  return seal('#0f1e3c', e);
}

function egypt() {
  const e = [], E = ERA.egypt, lapis = E.accent, sand = '#e2c58c', stoneLo = '#b48a52';
  // dusk sky over the river, the sun disc with its rays behind the apex
  e.push(rect(20, 150, 216, 40, { fill: '#5a7fe0', opacity: 0.55 }));
  for (let i = 0; i < 11; i++) { const a = (200 + i * 14) * Math.PI / 180; e.push(pathD(`M${n(128 + Math.cos(a - 0.05) * 50)},${n(84 + Math.sin(a - 0.05) * 50)} L${n(128 + Math.cos(a) * 92)},${n(84 + Math.sin(a) * 92)} L${n(128 + Math.cos(a + 0.05) * 50)},${n(84 + Math.sin(a + 0.05) * 50)} Z`, { fill: T.goldLight, opacity: 0.55 })); }
  e.push(circle(128, 84, 44, Ps(T.gold)), circle(128, 84, 34, { fill: T.goldLight, opacity: 0.55 }), hi('M96,70 A34,34 0 0 1 112,52', 4, 0.6));
  // the Nile and its far bank
  e.push(rect(20, 196, 216, 50, { fill: '#3f8f88', stroke: OUTLINE, strokeWidth: 3.5 }), pathD('M40,212 h26 M90,222 h34 M150,210 h30 M190,226 h22', { fill: 'none', stroke: '#9fd6cc', strokeWidth: 3, strokeLinecap: 'round' }));
  // the pyramid: a lit front face, a shaded flank, a gilded capstone
  e.push(pathD('M128,62 L34,198 H184 Z', Ps(sand)), pathD('M128,62 L184,198 H222 Z', Ps(stoneLo)));
  e.push(pathD('M62,158 H158 M48,178 H170 M80,132 H146 M96,108 H138', { fill: 'none', stroke: stoneLo, strokeWidth: 2.5, opacity: 0.7, strokeLinecap: 'round' }));
  e.push(pathD('M128,62 L113,84 H137 Z', Ps(T.gold, { strokeWidth: 3 })), pathD('M128,62 L137,84 H146 Z', Ps(T.goldDark, { strokeWidth: 3 })), hi('M122,74 L127,67', 2.5, 0.8));
  // the watching eye on the face (wedjat): brow, lidded eye with lapis iris, cheek mark and spiral
  const ex = 112, ey = 148;
  e.push(pathD(`M${ex - 26},${ey - 15} Q${ex},${ey - 24} ${ex + 26},${ey - 15}`, { fill: 'none', stroke: OUTLINE, strokeWidth: 6, strokeLinecap: 'round' }));
  e.push(pathD(`M${ex - 26},${ey} Q${ex},${ey - 18} ${ex + 26},${ey} Q${ex},${ey + 13} ${ex - 26},${ey} Z`, Ps('#fbf3dc', { strokeWidth: 3.5 })));
  e.push(circle(ex + 1, ey - 2, 8.5, { fill: lapis, stroke: OUTLINE, strokeWidth: 3 }), circle(ex + 1, ey - 2, 3.5, { fill: OUTLINE }), circle(ex - 2, ey - 5, 2, { fill: '#fff', opacity: 0.9 }));
  e.push(pathD(`M${ex + 26},${ey} H${ex + 40}`, { fill: 'none', stroke: OUTLINE, strokeWidth: 5, strokeLinecap: 'round' }));
  e.push(pathD(`M${ex - 6},${ey + 8} L${ex - 8},${ey + 30}`, { fill: 'none', stroke: OUTLINE, strokeWidth: 5, strokeLinecap: 'round' }));
  e.push(pathD(`M${ex + 8},${ey + 7} C${ex + 10},${ey + 22} ${ex + 24},${ey + 30} ${ex + 30},${ey + 22} C${ex + 34},${ey + 16} ${ex + 26},${ey + 12} ${ex + 22},${ey + 18}`, { fill: 'none', stroke: OUTLINE, strokeWidth: 5, strokeLinecap: 'round' }));
  // palms on the far bank
  const fronds = [-160, -120, -80, -40, -5].map(a => tf(pathD('M0,0 C8,-6 18,-5 27,3 C17,2 8,3 0,4 Z', Ps(E.leaf, { strokeWidth: 2.5 })), `rotate(${a})`)).join('');
  for (const [x, s] of [[208, 1], [48, 0.8]]) e.push(tf(oline('M0,0 C2,-14 2,-26 -2,-38', '#7a5a34', 5, 3) + tf(fronds, 'translate(-2 -38)'), `translate(${x} 198) scale(${s})`));
  return seal(lapis, e);
}

const SEALS = {
  era_medieval: { svg: medieval, size: [256, 256] }, era_prehistoric: { svg: prehistoric, size: [256, 256] }, era_roman: { svg: roman, size: [256, 256] },
  era_west: { svg: west, size: [256, 256] }, era_sixties: { svg: sixties, size: [256, 256] }, era_future: { svg: future, size: [256, 256] },
  era_egypt: { svg: egypt, size: [256, 256] },
};
module.exports = { SEALS, seal };
