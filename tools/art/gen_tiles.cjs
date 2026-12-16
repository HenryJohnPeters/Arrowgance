// Seamless fills: nine material tiles, and per era a ground body, a structure/rock body and a
// 256x64 surface strip.   node tools/art/gen_tiles.cjs [era ...]
// With era names, only those eras' tiles (and previews) are written; the materials are skipped.
// Tiles are deliberately LOW CONTRAST and unlined: the runtime draws outlines over them.
// Everything is wrapped at ±256 so shapes crossing an edge reappear on the other side; the
// surface strips reuse their era's ground body underneath so they sit on it without a join.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const U = require('./env_util.cjs');
const { PAL, ERA, shade, mix, rng, n, blob } = L;
const { P, R, S, wrapEach } = U;
const C = (x, y, r, fill, o = {}) => L.circle(x, y, r, { fill, ...o });
const E = (x, y, rx, ry, fill, o = {}) => L.ellipse(x, y, rx, ry, { fill, ...o });
/** Stroke with butt caps: for lines that span the tile exactly, so wrapped copies never overlap. */
const SB = (d, stroke, w, o = {}) => S(d, stroke, w, { strokeLinecap: 'butt', ...o });

const TS = 256;
const ERAS = ['medieval', 'prehistoric', 'roman', 'west', 'sixties', 'future', 'egypt'];
// Ground/rock/surface colours as EraDefs.cs has them (lib.ERA carries ground and rock too).
const TOP = { medieval: '#5F8F3C', prehistoric: '#6E7A2C', roman: '#B89A68', west: '#C88A4C', sixties: '#55555F', future: '#3A566E', egypt: '#D8B878' };

// ---------------------------------------------------------------- texture kit
/** Irregular rounded patch. */
function patch(r, x, y, rad, k = 7, rough = 0.3) {
  const pts = []; for (let i = 0; i < k; i++) { const a = i / k * Math.PI * 2, q = rad * (1 + r.range(-rough, rough)); pts.push([x + Math.cos(a) * q, y + Math.sin(a) * q * r.range(0.7, 1)]); }
  return blob(pts);
}
/** Soft tonal mottling: big patches a few percent lighter/darker than the base. */
function mottle(seed, base, count, amt, rmin, rmax, h = TS) {
  const r = rng(seed); let s = '';
  for (let i = 0; i < count; i++) s += P(patch(r, r.range(0, TS), r.range(0, h), r.range(rmin, rmax)), shade(base, r.chance(0.5) ? amt : -amt), { opacity: r.range(0.35, 0.7) });
  return s;
}
function speckle(seed, cols, count, rmin, rmax, op = 0.6, h = TS) {
  const r = rng(seed); let s = '';
  for (let i = 0; i < count; i++) s += C(r.range(0, TS), r.range(0, h), r.range(rmin, rmax), r.pick(cols), { opacity: op });
  return s;
}
/** Horizontal line that undulates with a whole number of waves across the tile. */
function wavy(y, amp, k, ph, k2 = 0, amp2 = 0) {
  let d = ''; for (let x = 0; x <= TS; x += 8) d += (d ? ' L' : 'M') + `${x},${n(y + amp * Math.sin(2 * Math.PI * k * x / TS + ph) + amp2 * Math.sin(2 * Math.PI * k2 * x / TS + ph * 1.7))}`;
  return d;
}
/** Band between two wavy lines. */
function band(y1, y2, amp, k, ph, fill, o = {}) {
  let d = ''; for (let x = 0; x <= TS; x += 8) d += (d ? ' L' : 'M') + `${x},${n(y1 + amp * Math.sin(2 * Math.PI * k * x / TS + ph))}`;
  for (let x = TS; x >= 0; x -= 8) d += ` L${x},${n(y2 + amp * Math.sin(2 * Math.PI * (k + 1) * x / TS + ph * 1.3))}`;
  return P(d + 'Z', fill, o);
}
/** A pebble: rounded stone with a lit top and a shadow lip. */
function pebble(r, x, y, rad, col) {
  const d = patch(r, x, y, rad, 6, 0.22);
  return P(d, shade(col, -0.22), { transform: `translate(1.5,2)`, opacity: 0.5 }) + P(d, col) + E(x - rad * 0.2, y - rad * 0.3, rad * 0.5, rad * 0.28, shade(col, 0.2), { opacity: 0.5 });
}
/** Running-bond masonry. Returns blocks drawn slightly inset so the base colour reads as mortar. */
function masonry(seed, base, rows, cols, { tint = 0.05, gap = 3, round = 2, hi = 0.1, split = 0, cols2 = null }) {
  const r = rng(seed), bh = TS / rows, bw = TS / cols; let s = '';
  for (let j = 0; j < rows; j++) for (let i = 0; i < cols; i++) {
    const x = i * bw + (j % 2 ? bw / 2 : 0), y = j * bh, c = cols2 && r.chance(0.3) ? r.pick(cols2) : shade(base, r.range(-tint, tint));
    const parts = split && r.chance(split) ? [[x, bw / 2], [x + bw / 2, bw / 2]] : [[x, bw]];
    for (const [px, pw] of parts) s += `<g>${R(px + gap / 2, y + gap / 2, pw - gap, bh - gap, c, {}, round)}${R(px + gap / 2 + 1, y + gap / 2 + 1, pw - gap - 2, 2, shade(c, hi), { opacity: 0.55 }, 1)}${R(px + gap / 2 + 1, y + bh - gap / 2 - 3, pw - gap - 2, 2, shade(c, -hi * 1.4), { opacity: 0.4 }, 1)}</g>`;
  }
  return s;
}
function cracks(seed, col, count, len, w = 2, op = 0.55, h = TS) {
  const r = rng(seed); let s = '';
  for (let i = 0; i < count; i++) { let x = r.range(0, TS), y = r.range(0, h), a = r.range(0, Math.PI * 2), d = `M${n(x)},${n(y)}`; for (let k = 0; k < 4; k++) { a += r.range(-0.8, 0.8); x += Math.cos(a) * len / 4; y += Math.sin(a) * len / 4; d += ` L${n(x)},${n(y)}`; } s += S(d, col, w, { opacity: op }); }
  return s;
}

// ---------------------------------------------------------------- material fills
const MATERIAL = {
  wood() {
    const b = PAL.wood, r = rng('t-wood'); let s = '';
    for (let j = 0; j < 4; j++) {
      const y = j * 64; s += R(0, y, TS, 64, shade(b, [0.03, -0.03, 0.05, -0.01][j]));
      for (let k = 0; k < 4; k++) s += SB(wavy(y + 10 + k * 14 + r.range(-3, 3), r.range(1.5, 4), r.int(1, 4), r.range(0, 6), r.int(2, 6), 1.5), shade(b, -0.14), 1.6, { opacity: 0.5 });
      s += R(0, y, TS, 2.5, shade(b, -0.24), { opacity: 0.8 }) + R(0, y + 2.5, TS, 1.5, shade(b, 0.2), { opacity: 0.4 });
      const jx = r.range(20, 236); s += R(jx, y + 2, 2.5, 62, shade(b, -0.22), { opacity: 0.7 }) + C(jx - 7, y + 12, 2, shade(b, -0.3), { opacity: 0.7 }) + C(jx + 9, y + 52, 2, shade(b, -0.3), { opacity: 0.7 });
    }
    for (const [x, y] of [[70, 34], [190, 160]]) s += `<g>${E(x, y, 9, 5.5, shade(b, -0.2), { opacity: 0.7 })}${E(x, y, 14, 9, 'none', { stroke: shade(b, -0.14), strokeWidth: 1.6, opacity: 0.6 })}${E(x, y, 4, 2.4, shade(b, -0.34), { opacity: 0.7 })}</g>`;
    return [b, s];
  },
  stone() {
    const b = PAL.stone;
    return [b, mottle('t-stone', b, 16, 0.07, 26, 60) + cracks('t-stone-c', shade(b, -0.28), 5, 70, 2, 0.5) + speckle('t-stone-s', [shade(b, -0.2), shade(b, 0.2)], 46, 1.2, 3.2, 0.5)];
  },
  metal() {
    const b = PAL.metal, r = rng('t-metal'); let s = '';
    for (let i = 0; i < 46; i++) { const y = r.range(0, TS), x = r.range(0, TS); s += R(x, y, r.range(30, 120), 1.5, r.chance(0.5) ? shade(b, 0.16) : shade(b, -0.14), { opacity: 0.35 }); }
    for (const v of [0, 128]) s += R(0, v - 1.5, TS, 3, shade(b, -0.24), { opacity: 0.8 }) + R(0, v + 1.5, TS, 1.5, shade(b, 0.22), { opacity: 0.5 }) + R(v - 1.5, 0, 3, TS, shade(b, -0.24), { opacity: 0.8 }) + R(v + 1.5, 0, 1.5, TS, shade(b, 0.22), { opacity: 0.5 });
    for (const x of [14, 114, 142, 242]) for (const y of [14, 114, 142, 242]) s += `<g>${C(x, y, 4, shade(b, -0.22))}${C(x - 1, y - 1, 1.8, shade(b, 0.3), { opacity: 0.8 })}</g>`;
    return [b, s];
  },
  glass() {
    const b = PAL.glass; let s = '';
    s += P('M30,256 L86,256 L342,0 L286,0Z', '#ffffff', { opacity: 0.26 }) + P('M104,256 L122,256 L378,0 L360,0Z', '#ffffff', { opacity: 0.2 }) + P('M-60,256 L-20,256 L236,0 L196,0Z', shade(b, -0.12), { opacity: 0.25 });
    const r = rng('t-glass'); for (let i = 0; i < 7; i++) s += C(r.range(0, TS), r.range(0, TS), r.range(2, 5), 'none', { stroke: '#ffffff', strokeWidth: 1.4, opacity: 0.45 });
    return [b, s];
  },
  dirt() {
    const b = '#7d5e40', r = rng('t-dirt'); let s = mottle('t-dirt', b, 16, 0.07, 22, 52);
    for (let i = 0; i < 11; i++) s += pebble(r, r.range(0, TS), r.range(0, TS), r.range(4, 9), mix(b, '#a39884', 0.5));
    for (let i = 0; i < 7; i++) { const x = r.range(0, TS), y = r.range(0, TS); s += S(`M${n(x)},${n(y)} q${n(r.range(-14, 14))},${n(r.range(6, 16))} ${n(r.range(-10, 10))},${n(r.range(18, 34))}`, shade(b, -0.22), 1.8, { opacity: 0.5 }); }
    return [b, s + speckle('t-dirt-s', [shade(b, -0.22), shade(b, 0.16)], 50, 1, 2.6, 0.5)];
  },
  cloth() {
    const b = PAL.cloth, r = rng('t-cloth'); let s = '';
    for (let v = 0; v < TS; v += 8) s += R(0, v + 5, TS, 2, shade(b, -0.14), { opacity: 0.4 }) + R(v + 5, 0, 2, TS, shade(b, 0.2), { opacity: 0.35 });
    for (let j = 0; j < TS / 8; j++) for (let i = j % 2; i < TS / 8; i += 2) s += R(i * 8 + 0.5, j * 8 + 0.5, 4, 4, shade(b, 0.14), { opacity: 0.3 }, 1);
    for (let i = 0; i < 12; i++) s += R(r.range(0, TS), r.int(0, 32) * 8 + 5, r.range(14, 46), 2, shade(b, -0.24), { opacity: 0.35 });
    return [b, s];
  },
  ice() {
    const b = PAL.ice, r = rng('t-ice'); let s = '';
    for (let i = 0; i < 9; i++) { const x = r.range(0, TS), y = r.range(0, TS), w = r.range(40, 100), h = r.range(30, 80); s += P(`M${n(x)},${n(y)} L${n(x + w)},${n(y + r.range(-20, 20))} L${n(x + w * r.range(0.4, 0.9))},${n(y + h)} L${n(x - w * 0.2)},${n(y + h * 0.6)}Z`, r.chance(0.55) ? '#ffffff' : shade(b, -0.16), { opacity: r.range(0.16, 0.32) }); }
    return [b, s + cracks('t-ice-c', '#ffffff', 6, 90, 2, 0.75) + cracks('t-ice-d', shade(b, -0.3), 3, 60, 1.5, 0.4) + speckle('t-ice-s', ['#ffffff'], 16, 1, 2.4, 0.8)];
  },
  bone() {
    const b = PAL.bone, r = rng('t-bone'); let s = mottle('t-bone', b, 10, 0.05, 26, 56);
    for (let i = 0; i < 12; i++) s += SB(wavy(i * 21.33 + r.range(-4, 4), r.range(1, 3), r.int(1, 3), r.range(0, 6)), shade(b, -0.14), 1.5, { opacity: 0.4 });
    for (let i = 0; i < 26; i++) s += E(r.range(0, TS), r.range(0, TS), r.range(2, 5), r.range(1, 2), shade(b, -0.26), { opacity: 0.4 });
    return [b, s];
  },
  crystal() {
    const b = '#9b82d8', r = rng('t-crystal'), N = 4, cs = TS / N, jit = []; let s = '';
    for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) jit.push([r.range(-20, 20), r.range(-20, 20)]);
    const pt = (i, j) => { const q = jit[((j % N) + N) % N * N + ((i % N) + N) % N]; return [i * cs + q[0], j * cs + q[1]]; };
    for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) {
      const a = pt(i, j), bb = pt(i + 1, j), c = pt(i + 1, j + 1), d = pt(i, j + 1), flip = r.chance(0.5);
      for (const tri of flip ? [[a, bb, c], [a, c, d]] : [[a, bb, d], [bb, c, d]]) { const t = r.range(-0.07, 0.09); s += P('M' + tri.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z', shade(b, t), { stroke: shade(b, 0.22), strokeWidth: 1.2, strokeOpacity: 0.4, strokeLinejoin: 'round' }); }
    }
    return [b, s + speckle('t-crystal-s', ['#ffffff'], 10, 1, 2.2, 0.7)];
  },
};

// ---------------------------------------------------------------- era ground bodies
const TERRAIN = {
  medieval(h = TS) {   // loam with stones
    const b = ERA.medieval.ground, r = rng('tr-med'); let s = mottle('tr-med', b, 14, 0.08, 24, 54, TS);
    for (let i = 0; i < 9; i++) s += pebble(r, r.range(0, TS), r.range(0, TS), r.range(6, 15), mix(b, ERA.medieval.rock, 0.62));
    for (let i = 0; i < 8; i++) { const x = r.range(0, TS), y = r.range(0, TS); s += S(`M${n(x)},${n(y)} q${n(r.range(-16, 16))},${n(r.range(8, 18))} ${n(r.range(-12, 12))},${n(r.range(20, 40))}`, shade(b, -0.25), 2, { opacity: 0.5 }); }
    return [b, s + speckle('tr-med-s', [shade(b, -0.25), shade(b, 0.14)], 44, 1, 2.8, 0.5)];
  },
  prehistoric() {      // dark volcanic earth
    const b = ERA.prehistoric.ground, r = rng('tr-pre'); let s = mottle('tr-pre', b, 12, 0.09, 24, 50);
    for (let i = 0; i < 12; i++) { const x = r.range(0, TS), y = r.range(0, TS), w = r.range(14, 34); s += `<g>${P(`M${n(x)},${n(y)} l${n(w * 0.6)},${n(-w * 0.3)} l${n(w * 0.5)},${n(w * 0.25)} l${n(-w * 0.2)},${n(w * 0.5)} l${n(-w * 0.7)},${n(w * 0.1)}Z`, shade(b, -0.2))}${S(`M${n(x)},${n(y)} l${n(w * 0.6)},${n(-w * 0.3)} l${n(w * 0.5)},${n(w * 0.25)}`, shade(b, 0.16), 1.6, { opacity: 0.6 })}</g>`; }
    s += cracks('tr-pre-c', shade(b, -0.34), 5, 60, 2, 0.5);
    return [b, s + speckle('tr-pre-s', [shade(b, -0.3), shade(b, 0.12)], 40, 1, 2.6, 0.5) + speckle('tr-pre-e', [ERA.prehistoric.accent], 9, 1.2, 2.4, 0.35)];
  },
  roman() {            // pale packed earth / sandstone
    const b = ERA.roman.ground, r = rng('tr-rom'); let s = '';
    const ys = [0, 44, 96, 150, 204];
    ys.forEach((y, i) => { s += band(y + 8, y + 30 + (i % 2) * 10, 4, 1 + (i % 2), i * 1.3, shade(b, i % 2 ? 0.07 : -0.06), { opacity: 0.7 }); });
    for (let i = 0; i < 8; i++) s += pebble(r, r.range(0, TS), r.range(0, TS), r.range(4, 9), mix(b, ERA.roman.rock, 0.55));
    for (let i = 0; i < 6; i++) { const x = r.range(0, TS), y = r.range(0, TS), w = r.range(6, 11); s += P(`M${n(x)},${n(y)} l${n(w)},${n(-w * 0.3)} l${n(-w * 0.3)},${n(w * 0.8)}Z`, mix(b, '#b86a48', 0.6), { opacity: 0.8 }); }
    return [b, s + speckle('tr-rom-s', [shade(b, -0.2), shade(b, 0.2)], 46, 1, 2.4, 0.45)];
  },
  west() {             // red desert strata
    const b = ERA.west.ground, r = rng('tr-west'); let s = '';
    const bands = [[0, 26, -0.07], [34, 52, 0.1], [70, 104, -0.04], [112, 126, 0.16], [150, 190, -0.08], [200, 214, 0.07], [226, 250, -0.05]];
    bands.forEach(([y1, y2, t], i) => { s += band(y1, y2, 3.5, 1 + (i % 3), i * 0.9, shade(b, t), { opacity: 0.75 }); });
    for (const y of [30, 108, 146, 220]) s += SB(wavy(y, 3, 2, y), shade(b, -0.22), 1.6, { opacity: 0.4 });
    for (let i = 0; i < 7; i++) s += pebble(r, r.range(0, TS), r.range(0, TS), r.range(3, 7), shade(b, 0.14));
    return [b, s + cracks('tr-west-c', shade(b, -0.26), 4, 50, 1.8, 0.4) + speckle('tr-west-s', [shade(b, -0.2), shade(b, 0.2)], 36, 1, 2.2, 0.45)];
  },
  sixties() {          // clay and tarmac hardcore over brick rubble
    const b = ERA.sixties.ground, r = rng('tr-six'); let s = mottle('tr-six', b, 12, 0.08, 24, 50);
    for (let i = 0; i < 12; i++) { const x = r.range(0, TS), y = r.range(0, TS), w = r.range(16, 26), a = r.range(-40, 40), c = mix(b, r.chance(0.7) ? '#8a4a3c' : '#8a8478', 0.5); s += `<g transform="rotate(${n(a)} ${n(x)} ${n(y)})">${R(x, y, w, w * 0.45, c, {}, 2)}${R(x + 1, y + 1, w - 2, 2, shade(c, 0.16), { opacity: 0.6 }, 1)}</g>`; }
    for (let i = 0; i < 8; i++) s += pebble(r, r.range(0, TS), r.range(0, TS), r.range(3, 7), mix(b, '#8a8a90', 0.5));
    return [b, s + speckle('tr-six-s', [shade(b, -0.3), shade(b, 0.18)], 60, 1, 2.4, 0.5)];
  },
  future() {           // dark deck plating
    const b = ERA.future.ground, r = rng('tr-fut'); let s = '';
    for (let j = 0; j < 2; j++) for (let i = 0; i < 2; i++) {
      const x = i * 128 + (j ? 64 : 0), y = j * 128, c = shade(b, r.range(-0.04, 0.06));
      s += `<g>${R(x + 2, y + 2, 124, 124, c, {}, 4)}${R(x + 4, y + 3, 120, 2, shade(b, 0.2), { opacity: 0.5 }, 1)}${R(x + 4, y + 123, 120, 2, shade(b, -0.3), { opacity: 0.5 }, 1)}${[[12, 12], [116, 12], [12, 116], [116, 116]].map(([a, d]) => C(x + a, y + d, 3, shade(b, -0.3)) + C(x + a - 0.8, y + d - 0.8, 1.2, shade(b, 0.3), { opacity: 0.7 })).join('')}</g>`;
      if ((i + j) % 2 === 0) s += `<g>${[0, 1, 2].map(k => R(x + 40, y + 50 + k * 12, 48, 5, shade(b, -0.28), {}, 2.5)).join('')}</g>`;
      else s += `<g>${R(x + 34, y + 58, 60, 12, shade(b, -0.2), {}, 6)}${R(x + 40, y + 62, 14, 4, ERA.future.accent, { opacity: 0.4 }, 2)}</g>`;
    }
    return [shade(b, -0.25), s];
  },
  egypt() {            // Nile-bank sand over silt: wind ripples, a few pebbles and potsherds
    const b = ERA.egypt.ground, r = rng('tr-egy'); let s = mottle('tr-egy', b, 10, 0.06, 28, 60);
    [[18, 40, 0.06], [92, 118, -0.05], [160, 182, 0.07], [214, 236, -0.04]].forEach(([y1, y2, t], i) => { s += band(y1, y2, 4, 1 + (i % 2), i * 1.1, shade(b, t), { opacity: 0.6 }); });
    for (const [y, k] of [[10, 3], [58, 2], [74, 3], [132, 2], [146, 3], [198, 2], [250, 3]]) s += SB(wavy(y, 2.5, k, y * 0.1), shade(b, -0.16), 1.5, { opacity: 0.45 }) + SB(wavy(y + 3, 2.5, k, y * 0.1), shade(b, 0.18), 1.2, { opacity: 0.4 });
    for (let i = 0; i < 7; i++) s += pebble(r, r.range(0, TS), r.range(0, TS), r.range(3, 7), mix(b, ERA.egypt.rock, 0.5));
    for (let i = 0; i < 4; i++) { const x = r.range(0, TS), y = r.range(0, TS), w = r.range(7, 11); s += P(`M${n(x)},${n(y)} l${n(w)},${n(-w * 0.25)} l${n(-w * 0.2)},${n(w * 0.7)}Z`, mix(b, '#b8603a', 0.55), { opacity: 0.8 }); }
    return [b, s + speckle('tr-egy-s', [shade(b, -0.2), shade(b, 0.22)], 50, 1, 2.2, 0.45)];
  },
};

// ---------------------------------------------------------------- era structure bodies
const ROCK = {
  medieval() {         // castle ashlar
    const b = ERA.medieval.rock;
    return [shade(b, -0.2), masonry('rk-med', b, 4, 2, { tint: 0.05, gap: 4, round: 3, hi: 0.12, split: 0.35 }) + speckle('rk-med-s', [shade(b, -0.22)], 26, 1, 2.4, 0.4) + cracks('rk-med-c', shade(b, -0.26), 2, 40, 1.8, 0.45)];
  },
  prehistoric() {      // cave rock: cracked facets
    const b = ERA.prehistoric.rock, r = rng('rk-pre'), N = 4, cs = TS / N, jit = []; let s = '';
    for (let k = 0; k < N * N; k++) jit.push([r.range(-22, 22), r.range(-22, 22)]);
    const pt = (i, j) => { const q = jit[((j % N) + N) % N * N + ((i % N) + N) % N]; return [i * cs + q[0], j * cs + q[1]]; };
    for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) {
      const q = [pt(i, j), pt(i + 1, j), pt(i + 1, j + 1), pt(i, j + 1)], c = shade(b, r.range(-0.07, 0.07));
      s += `<g>${P('M' + q.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z', c, { stroke: shade(b, -0.26), strokeWidth: 2.5, strokeLinejoin: 'round', strokeOpacity: 0.7 })}${S(`M${n(q[0][0] + 5)},${n(q[0][1] + 5)} L${n(q[1][0] - 5)},${n(q[1][1] + 5)}`, shade(b, 0.18), 2, { opacity: 0.5 })}</g>`;
    }
    return [b, s + speckle('rk-pre-s', [shade(b, -0.24), shade(b, 0.14)], 30, 1, 2.6, 0.45)];
  },
  roman() {            // marble blocks with veins
    const b = ERA.roman.rock, r = rng('rk-rom'); let s = masonry('rk-rom', b, 4, 2, { tint: 0.03, gap: 2, round: 1, hi: 0.1 });
    for (let i = 0; i < 9; i++) { let x = r.range(0, TS), y = r.range(0, TS), d = `M${n(x)},${n(y)}`; for (let k = 0; k < 4; k++) { x += r.range(14, 30); y += r.range(-12, 16); d += ` L${n(x)},${n(y)}`; } s += S(d, mix(b, '#8a8690', 0.6), r.range(1.2, 2.2), { opacity: 0.4 }); }
    return [shade(b, -0.14), s];
  },
  west() {             // adobe bricks
    const b = ERA.west.rock, r = rng('rk-west'); let s = masonry('rk-west', b, 6, 3, { tint: 0.05, gap: 4, round: 5, hi: 0.1 });
    for (let i = 0; i < 34; i++) { const x = r.range(0, TS), y = r.range(0, TS), a = r.range(-0.5, 0.5); s += S(`M${n(x)},${n(y)} l${n(Math.cos(a) * 9)},${n(Math.sin(a) * 9)}`, shade(b, 0.26), 1.4, { opacity: 0.5 }); }
    return [mix(shade(b, -0.14), '#8a6a50', 0.3), s + cracks('rk-west-c', shade(b, -0.26), 3, 36, 1.8, 0.45)];
  },
  sixties() {          // London stock brick
    const b = ERA.sixties.rock;
    return [mix(b, '#8c8480', 0.45), masonry('rk-six', b, 8, 4, { tint: 0.06, gap: 3, round: 1, hi: 0.08, cols2: [mix(b, '#8a7450', 0.4), shade(b, -0.14), mix(b, '#7a4a40', 0.4)] }) + speckle('rk-six-s', [shade(b, -0.3)], 24, 1, 2.2, 0.35)];
  },
  future() {           // steel panels with seams
    const b = ERA.future.rock, r = rng('rk-fut'); let s = '';
    for (let j = 0; j < 2; j++) for (let i = 0; i < 2; i++) {
      const x = i * 128, y = j * 128, c = shade(b, r.range(-0.03, 0.05));
      s += `<g>${R(x + 1.5, y + 1.5, 125, 125, c, {}, 3)}${R(x + 10, y + 10, 108, 108, 'none', { stroke: shade(b, 0.14), strokeWidth: 1.6, opacity: 0.6 }, 6)}${R(x + 3, y + 2.5, 122, 2, shade(b, 0.22), { opacity: 0.5 }, 1)}</g>`;
      for (let k = 16; k < 128; k += 32) s += C(x + k, y + 5.5, 1.8, shade(b, -0.3)) + C(x + 5.5, y + k, 1.8, shade(b, -0.3));
      s += (i + j) % 2 ? `<g>${[0, 1, 2, 3].map(k => R(x + 80, y + 26 + k * 9, 24, 4, shade(b, -0.25), {}, 2)).join('')}</g>` : P(`M${x + 22},${y + 104} l12,-12 h10 l-12,12Z M${x + 42},${y + 104} l12,-12 h10 l-12,12Z`, shade(b, 0.16), { opacity: 0.6 });
    }
    return [shade(b, -0.3), s];
  },
  egypt() {            // dressed sandstone and limestone ashlar, chisel-dressed, the odd mason's mark
    const b = ERA.egypt.rock, r = rng('rk-egy'); let s = masonry('rk-egy', b, 4, 2, { tint: 0.04, gap: 3, round: 1.5, hi: 0.12, split: 0.25, cols2: [mix(b, '#ece2c8', 0.45), shade(b, -0.08)] });
    for (let i = 0; i < 26; i++) { const x = r.range(0, TS), y = r.range(0, TS), a = r.range(-0.3, 0.3); s += S(`M${n(x)},${n(y)} l${n(Math.cos(a + 1.2) * 6)},${n(Math.sin(a + 1.2) * 6)}`, shade(b, -0.18), 1.3, { opacity: 0.45 }); }
    for (const [x, y] of [[40, 30], [176, 160]]) s += S(`M${x - 5},${y + 6} L${x},${y - 6} L${x + 5},${y + 6} M${x - 7},${y} h14`, mix(b, '#b8442e', 0.5), 1.6, { opacity: 0.55 });
    return [shade(b, -0.16), s + speckle('rk-egy-s', [shade(b, -0.2), shade(b, 0.16)], 30, 1, 2, 0.4) + cracks('rk-egy-c', shade(b, -0.24), 2, 34, 1.6, 0.4)];
  },
};

// ---------------------------------------------------------------- surface strips (256x64)
// Each returns markup drawn over the era's ground body; the top edge (y = 0) is the walkable surface.
const SURFACE = {
  medieval() {         // grass tufts hanging over loam
    const c = TOP.medieval, r = rng('tp-med'), K = TS / 8, d1 = [], blades0 = '';
    for (let k = 0; k < K; k++) d1.push(14 + 9 * Math.abs(Math.sin(k * 8 * 2 * Math.PI / TS * 3 + 1)) + r.range(0, 9));
    const edge = (drop, f) => { const y0 = d1[K - 1] * f + (d1[0] + drop - d1[K - 1] * f) * 0.6; let d = `M0,-2 L0,${n(y0)}`; for (let k = 0; k < K; k++) d += ` L${k * 8 + 2},${n(d1[k] + drop)} L${k * 8 + 5},${n(d1[k] * f)}`; return d + ` L${TS},${n(y0)} L${TS},-2Z`; };
    const lip = edge(6, 0.6), back = edge(14, 0.9); let blades = blades0;
    for (let i = 0; i < 26; i++) { const x = r.range(0, TS); blades += S(`M${n(x)},${n(r.range(3, 9))} q${n(r.range(-3, 3))},${n(r.range(5, 9))} ${n(r.range(-5, 5))},${n(r.range(10, 17))}`, shade(c, -0.2), 1.8, { opacity: 0.6 }); }
    return P(back, '#1c1408', { opacity: 0.3 }) + P(back, shade(c, -0.26), { transform: 'translate(0,-4)' }) + P(lip, c) + blades + R(0, -2, TS, 6, shade(c, 0.22), { opacity: 0.75 }) + speckle('tp-med-f', ['#f0e8b0', '#ffffff'], 7, 1.4, 2.2, 0.8, 10);
  },
  prehistoric() {      // moss and fern scrub over volcanic earth
    const c = TOP.prehistoric, r = rng('tp-pre'), e = [], q = [];
    for (let k = 0; k < 16; k++) { e.push(13 + r.range(-2, 3)); q.push(16 + 10 * Math.abs(Math.sin(k * 16 * 2 * Math.PI / TS * 2.5)) + r.range(0, 8)); }
    let lip = `M0,-2 L0,${n(e[0])}`;
    for (let k = 0; k < 16; k++) lip += ` Q${k * 16 + 8},${n(q[k])} ${k * 16 + 16},${n(e[(k + 1) % 16])}`;
    lip += ` L${TS},-2Z`;
    let ferns = '';
    for (let i = 0; i < 9; i++) { const x = i * 28.44 + r.range(-6, 6), len = r.range(16, 30), dx = r.range(-10, 10); const d = `M${n(x)},10 Q${n(x + dx * 0.3)},${n(10 + len * 0.6)} ${n(x + dx)},${n(10 + len)}`; ferns += `<g>${L.pathD(d, { fill: 'none', stroke: shade(c, -0.18), strokeWidth: 9, strokeDasharray: '2.5 2.5' })}${S(d, shade(c, -0.18), 1.8)}</g>`; }
    return P(lip, '#150c06', { opacity: 0.3, transform: 'translate(0,5)' }) + ferns + P(lip, c) + mottle('tp-pre-m', c, 8, 0.1, 6, 14, 10) + R(0, -2, TS, 5, shade(c, 0.2), { opacity: 0.7 });
  },
  roman() {            // pale paving slabs on a rubble bed
    const c = TOP.roman, r = rng('tp-rom'); let s = R(0, 0, TS, 34, shade(ERA.roman.ground, -0.18), { opacity: 0.55 });
    for (let x = 0; x < TS; x += 21.33) s += pebbleFlat(x + 10.6 + r.range(-2, 2), 27 + r.range(-1.5, 1.5), r.range(8, 10), r.range(4.5, 6), mix(c, ERA.roman.ground, 0.45));
    for (const [x, w] of [[0, 70], [70, 58], [128, 74], [202, 54]]) { const cc = shade(c, r.range(-0.05, 0.06)); s += `<g>${R(x + 1.5, 0, w - 3, 20, cc, {}, 2)}${R(x + 3, 0, w - 6, 4, shade(cc, 0.22), { opacity: 0.7 }, 1)}${R(x + 3, 16, w - 6, 3, shade(cc, -0.2), { opacity: 0.5 }, 1)}</g>`; }
    return s + cracks('tp-rom-c', shade(c, -0.25), 2, 16, 1.5, 0.5, 16);
  },
  west() {             // wind-blown sand lip
    const c = TOP.west, r = rng('tp-west'); let lip = 'M0,-2';
    for (let x = 0; x <= TS; x += 8) lip += ` L${x},${n(15 + 5 * Math.sin(x * 2 * Math.PI / TS * 2) + 3 * Math.sin(x * 2 * Math.PI / TS * 5 + 1))}`;
    lip += ` L${TS},-2Z`;
    let s = P(lip, '#2a1408', { opacity: 0.25, transform: 'translate(0,5)' }) + P(lip, c);
    for (const x of [22, 96, 150, 214]) s += P(`M${x - 9},14 Q${x},${n(r.range(28, 40))} ${x + 9},14Z`, c);
    s += SB(wavy(8, 1.5, 3, 0.5), shade(c, -0.16), 1.6, { opacity: 0.5 }) + R(0, -2, TS, 5, shade(c, 0.24), { opacity: 0.7 });
    for (let i = 0; i < 6; i++) s += pebbleFlat(r.range(0, TS), r.range(5, 11), r.range(3, 5), r.range(2, 3), shade(c, -0.2));
    return s;
  },
  sixties() {          // pavement slab and granite kerb over tarmac
    const c = TOP.sixties; let s = R(0, 0, TS, 10, shade(c, 0.1)) + R(0, 0, TS, 3, shade(c, 0.3), { opacity: 0.7 }) + R(0, 10, TS, 2, shade(c, -0.3), { opacity: 0.7 });
    for (let x = 0; x < TS; x += 64) s += R(x - 1, 0, 2, 10, shade(c, -0.25), { opacity: 0.6 });
    for (let x = 0; x < TS; x += 128) s += `<g>${R(x + 1.5, 12, 125, 20, c, {}, 3)}${R(x + 3, 13, 122, 3, shade(c, 0.24), { opacity: 0.6 }, 1)}${R(x + 3, 28, 122, 3, shade(c, -0.24), { opacity: 0.5 }, 1)}</g>`;
    s += R(0, 32, TS, 5, '#15151c', { opacity: 0.45 }) + speckle('tp-six-s', [shade(c, -0.2), shade(c, 0.2)], 26, 0.8, 1.6, 0.5, 30);
    return s;
  },
  future() {           // lit deck edge
    const c = TOP.future, a = ERA.future.accent; let s = R(0, 0, TS, 24, c) + R(0, 0, TS, 3, shade(c, 0.3), { opacity: 0.8 }) + R(0, 24, TS, 5, shade(c, -0.4)) + R(0, 29, TS, 5, '#04080e', { opacity: 0.4 });
    s += R(0, 4, TS, 14, a, { opacity: 0.12 }) + R(0, 9, TS, 4, a, { opacity: 0.95 }) + R(0, 10, TS, 1.5, '#e8fffb', { opacity: 0.8 });
    for (let x = 0; x < TS; x += 64) s += R(x - 1, 0, 2, 24, shade(c, -0.35), { opacity: 0.8 }) + C(x + 10, 19, 1.8, shade(c, -0.4)) + C(x + 54, 19, 1.8, shade(c, -0.4));
    for (let x = 32; x < TS; x += 128) s += R(x - 14, 25, 28, 3, a, { opacity: 0.35 }, 1.5);
    return s;
  },
  egypt() {            // drifted sand lip with halfa-grass tufts
    const c = TOP.egypt, r = rng('tp-egy'), g = '#8a9a52'; let lip = 'M0,-2';
    for (let x = 0; x <= TS; x += 8) lip += ` L${x},${n(14 + 4 * Math.sin(x * 2 * Math.PI / TS * 2 + 0.6) + 2.5 * Math.sin(x * 2 * Math.PI / TS * 5))}`;
    lip += ` L${TS},-2Z`;
    let s = P(lip, '#2a1408', { opacity: 0.22, transform: 'translate(0,5)' }) + P(lip, c);
    for (const x of [40, 132, 206]) s += P(`M${x - 11},14 Q${x},${n(r.range(26, 34))} ${x + 11},14Z`, c);
    s += SB(wavy(7, 1.5, 3, 0.2), shade(c, -0.14), 1.5, { opacity: 0.5 }) + R(0, -2, TS, 5, shade(c, 0.22), { opacity: 0.7 });
    for (const x0 of [18, 88, 170, 236]) {            // dry halfa grass drooping over the lip
      let t = ''; for (let k = 0; k < 7; k++) { const x = x0 + r.range(-8, 8), h = r.range(12, 22), lean = (k % 2 ? 1 : -1) * r.range(3, 9); t += S(`M${n(x)},${n(r.range(1, 5))} q${n(lean * 0.6)},${n(h * 0.35)} ${n(lean)},${n(h)}`, [g, shade(g, -0.2), '#b8a45c'][k % 3], 2.2); }
      s += `<g>${P(`M${x0 - 10},6 Q${x0},-2 ${x0 + 10},6Z`, shade(g, -0.25), { opacity: 0.8 })}${t}</g>`;
    }
    for (let i = 0; i < 5; i++) s += pebbleFlat(r.range(0, TS), r.range(6, 11), r.range(2.5, 4), r.range(1.6, 2.4), shade(c, -0.2));
    return s;
  },
};
function pebbleFlat(x, y, rx, ry, col) { return `<g>${E(x + 1, y + 1.5, rx, ry, shade(col, -0.3), { opacity: 0.5 })}${E(x, y, rx, ry, col)}${E(x - rx * 0.2, y - ry * 0.3, rx * 0.5, ry * 0.35, shade(col, 0.22), { opacity: 0.5 })}</g>`; }

// ---------------------------------------------------------------- assembly
const tileSvg = ([base, inner], h = TS) => L.svg(TS, h, R(0, 0, TS, h, base) + wrapEach(inner, TS, TS));
const stripSvg = (era) => { const [base, inner] = TERRAIN[era](); return L.svg(TS, 64, R(0, 0, TS, 64, base) + wrapEach(inner, TS, TS) + wrapEach(SURFACE[era](), TS)); };

async function main() {
  const want = process.argv.slice(2).filter(a => ERAS.includes(a)), eras = want.length ? want : ERAS;
  fs.mkdirSync(U.SCRATCH, { recursive: true });
  const made = []; let bad = 0;
  const emit = async (name, svg, w, h, tileY) => {
    const f = await L.render(svg, `Tiles/${name}.png`); U.optimisePng(f); U.assertSize(f, w, h);
    const sx = await U.seamScore(f), sy = tileY ? await U.seamScore(f, true) : null;
    const ok = sx.seam <= sx.worst * 1.3 + 1 && (!sy || sy.seam <= sy.worst * 1.3 + 1);
    if (!ok) bad++;
    console.log(`${ok ? 'ok  ' : 'WARN'} ${name}.png ${w}x${h} ${U.kb(f)} KB  seam x ${sx.seam.toFixed(2)}/${sx.worst.toFixed(2)}${sy ? `  y ${sy.seam.toFixed(2)}/${sy.worst.toFixed(2)}` : ''}`);
    made.push({ name, file: f });
  };
  if (!want.length) for (const m of Object.keys(MATERIAL)) await emit(m, tileSvg(MATERIAL[m]()), TS, TS, true);
  for (const era of eras) {
    await emit(`terrain_${era}`, tileSvg(TERRAIN[era]()), TS, TS, true);
    await emit(`rock_${era}`, tileSvg(ROCK[era]()), TS, TS, true);
    await emit(`terrain_${era}_top`, stripSvg(era), TS, 64, false);
  }
  // ---- previews: 3x3 tilings of the materials; per era a ground mock (strip over body) + rock
  const by = Object.fromEntries(made.map(m => [m.name, U.dataUri(m.file)]));
  const img = (name, x, y, w, h) => `<image href="${by[name]}" x="${x}" y="${y}" width="${w}" height="${h}"/>`;
  const label = (x, y, t) => `<text x="${x + 6}" y="${y + 16}" font-family="sans-serif" font-size="13" fill="#fff" stroke="#000" stroke-width="3" paint-order="stroke">${t}</text>`;
  let s = '', i = 0; const cell = 396, sc = 0.5, t = TS * sc;
  if (!want.length) for (const m of Object.keys(MATERIAL)) { const ox = (i % 5) * cell + 6, oy = Math.floor(i / 5) * cell + 6; for (let a = 0; a < 3; a++) for (let b = 0; b < 3; b++) s += img(m, ox + a * t, oy + b * t, t, t); s += label(ox, oy, m + ' (3x3)'); i++; }
  if (!want.length) await L.render(L.svg(cell * 5, cell * 2, `<rect width="100%" height="100%" fill="#6d7a86"/>` + s), path.join(U.SCRATCH, 'tiles_materials.png'));
  for (let c0 = 0; c0 < eras.length; c0 += 3) {
    const half = eras.slice(c0, c0 + 3);
    s = ''; const RW = 1480, RH = 420;
    half.forEach((era, k) => {
      const oy = k * RH + 10;
      // ground mock at 1:1: sky, strip on the body's top row, two more body rows
      s += `<rect x="10" y="${oy}" width="768" height="${RH - 20}" fill="#9cc4e4"/>`;
      for (let a = 0; a < 3; a++) { for (let b = 0; b < 2; b++) s += img(`terrain_${era}`, 10 + a * TS, oy + 60 + b * TS, TS, TS); s += img(`terrain_${era}_top`, 10 + a * TS, oy + 60, TS, 64); }
      s += `<rect x="10" y="${oy + RH - 20}" width="768" height="60" fill="#6d7a86"/>` + label(10, oy, `terrain_${era} + _top (1:1, 3 wide)`);
      for (let a = 0; a < 3; a++) for (let b = 0; b < 3; b++) s += img(`rock_${era}`, 800 + a * t, oy + b * t, t, t);
      s += label(800, oy, `rock_${era} (3x3 @50%)`);
      for (let a = 0; a < 1; a++) s += img(`rock_${era}`, 1204 + a * TS, oy, TS, TS) + img(`terrain_${era}`, 1204, oy + 132, TS, TS);
      s += label(1204, oy, '1:1');
    });
    await L.render(L.svg(RW, RH * 3, `<rect width="100%" height="100%" fill="#6d7a86"/>` + s), path.join(U.SCRATCH, `tiles_eras_${half[0]}.png`));
  }
  await U.seamClose(); await L.close();
  console.log(`${made.length} tiles written, ${bad} warnings. Previews: ${U.SCRATCH}/tiles_materials.png, tiles_eras_*.png`);
  if (bad) process.exitCode = 1;
}
main().catch(e => { console.error(e); process.exit(1); });
