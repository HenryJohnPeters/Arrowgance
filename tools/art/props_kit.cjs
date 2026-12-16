// Prop artist's kit: helpers shared by the props_<era>.cjs files. Builds on lib.cjs (never edits it).
// Every helper returns an SVG string. Coordinates are canvas pixels (100 px = 1 m).
const L = require('./lib.cjs');
const { PAL, ERA, OUTLINE: O, shade, mix, paint, rect, circle, ellipse, line, poly, polyline, pathD, g, rng, wobble, blob, n } = L;

// ---------------------------------------------------------------- paints
/** Filled + house outline (sw 3 by default; 2.5 for tiny parts, 4 for huge silhouettes). */
const P = (fill, sw = 3, extra) => paint(fill, { strokeWidth: sw, ...(extra || {}) });
/** Flat unlined fill (shade shapes, highlights, painted marks). */
const F = (fill, opacity) => ({ fill, opacity });
/** Unfilled stroke (detail lines). */
const S = (stroke, w = 2, opacity) => ({ fill: 'none', stroke, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', opacity });
const D = a => 'M' + a.map(q => n(q[0]) + ',' + n(q[1])).join(' L');
const DZ = a => D(a) + 'Z';

/** Extra palette for props: things lib.PAL does not name. */
const C = {
  ironDark: '#3a3d44', ironLight: '#6a6f78', rust: '#9a5a38', steel: '#8a96a4', chrome: '#d4dde6',
  bleached: '#b8935e', bleachedLight: '#d4b483', pine: '#d0ae6c', walnut: '#6a3e24', oak: '#b8793a',
  hay: '#dcb64c', canvas: '#e8dcc0', hide: '#b08a5a', hideDark: '#8a6440', ivory: '#f0e6c8',
  caveRock: '#7d6a60', marble: '#e6dfd0', marbleShade: '#b9ae9a', terracotta: '#c8703c', bronze: '#b8843a',
  imperial: '#c8352c', wine: '#6a2a4a', cream: '#f0e4c4', charcoal: '#2a2638', concrete: '#a8a59c',
  pink: '#f03e8c', teal: '#38c8c8', fsteel: '#3d4a5e', fpanel: '#2a3446', flight: '#6a7c94',
  cyan: '#38e8d0', magenta: '#f04a8a', warn: '#f0c030', cactus: '#6a9a52',
};

// ---------------------------------------------------------------- per-prop context
/** One per sprite: seeded rng plus <defs> bookkeeping (gradients, clip paths) with stable ids. */
function ctx(skin, W, H) {
  let k = 0; const defs = [];
  const c = {
    skin, W, H, r: rng(skin), defs,
    id: p => `${p || 'd'}${++k}`,
    lin(stops, x1 = 0, y1 = 0, x2 = 0, y2 = 1) { const id = c.id('lg'); defs.push(L.linearGradient(id, stops, x1, y1, x2, y2)); return `url(#${id})`; },
    rad(stops, cx = 0.5, cy = 0.5, r = 0.5) { const id = c.id('rg'); defs.push(L.radialGradient(id, stops, cx, cy, r)); return `url(#${id})`; },
    clip(shape) { const id = c.id('cp'); defs.push(`<clipPath id="${id}">${shape}</clipPath>`); return `url(#${id})`; },
  };
  return c;
}

// ---------------------------------------------------------------- strokes with an outline
/** A stroked path of visible thickness t in colour col, wrapped in the house outline (ow each side). */
function tube(d, t, col, ow = 3, cap = 'round') {
  return pathD(d, { fill: 'none', stroke: O, strokeWidth: t + ow * 2, strokeLinecap: cap, strokeLinejoin: 'round' }) +
    pathD(d, { fill: 'none', stroke: col, strokeWidth: t, strokeLinecap: cap, strokeLinejoin: 'round' });
}
/** Several tubes that merge into one silhouette (all outlines first, then all fills). items: [d, t, col]. */
function tubes(items, ow = 3, cap = 'round') {
  return items.map(([d, t]) => pathD(d, { fill: 'none', stroke: O, strokeWidth: t + ow * 2, strokeLinecap: cap, strokeLinejoin: 'round' })).join('') +
    items.map(([d, t, col]) => pathD(d, { fill: 'none', stroke: col, strokeWidth: t, strokeLinecap: cap, strokeLinejoin: 'round' })).join('');
}
/** Outlined ring (hanging eye, hoop). r is the centreline radius, t the visible thickness. */
function ringTube(cx, cy, r, t, col, ow = 3) {
  return circle(cx, cy, r, { fill: 'none', stroke: O, strokeWidth: t + ow * 2 }) + circle(cx, cy, r, { fill: 'none', stroke: col, strokeWidth: t });
}
/** The standard hanging eye at a prop's top centre: ring whose outline just clears the canvas top. */
function hangRing(cx, col = PAL.iron, r = 6.5, t = 4, ow = 2.5) {
  const cy = r + t / 2 + ow + 1;
  return ringTube(cx, cy, r, t, col, ow) + pathD(`M${n(cx - r * 0.7)},${n(cy - r * 0.7)} A${r},${r} 0 0 1 ${n(cx + r * 0.2)},${n(cy - r)}`, S('#fff', 1.5, 0.45));
}
const hl = (d, w = 2.5, op = 0.35) => pathD(d, S('#fff', w, op));
const hlLine = (x1, y1, x2, y2, w = 2.5, op = 0.35) => line(x1, y1, x2, y2, { stroke: '#fff', strokeWidth: w, opacity: op });
const rivets = (list, r = 2, col = O) => list.map(([x, y]) => circle(x, y, r, { fill: col })).join('');
/** Raised rivet: light dot with a dark rim, for dark iron where a black dot would vanish. */
const studs = (list, r = 2.6, col = PAL.metalLight) => list.map(([x, y]) => circle(x, y, r, { fill: col, stroke: O, strokeWidth: 1.5 })).join('');

// ---------------------------------------------------------------- materials
/** Broken grain strokes along a horizontal or vertical run. */
function grain(c, x0, y0, len, vert, col, count = 2, spread = 6) {
  const out = [];
  for (let i = 0; i < count; i++) {
    const off = (i - (count - 1) / 2) * spread;
    let t = c.r.range(4, 18);
    while (t < len - 12) {
      const seg = Math.min(c.r.range(16, 46), len - 6 - t), wob = c.r.range(-1, 1);
      out.push(vert ? pathD(`M${n(x0 + off)},${n(y0 + t)} q${n(wob)},${n(seg / 2)} 0,${n(seg)}`, S(col, 2)) : pathD(`M${n(x0 + t)},${n(y0 + off)} q${n(seg / 2)},${n(wob)} ${n(seg)},0`, S(col, 2)));
      t += seg + c.r.range(14, 40);
    }
  }
  return out.join('');
}
/** Square-ended timber (plank, beam, post): base, low/right shade, grain, top/left highlight. */
function timber(c, x, y, w, h, col, o = {}) {
  const vert = h > w, dark = shade(col, -0.26), sw = o.sw || 3, out = [];
  out.push(rect(x, y, w, h, P(col, sw), o.r ?? 2));
  const e = sw / 2 + 0.5;
  if (vert) {
    out.push(rect(x + w * 0.6, y + e, w * 0.4 - e, h - e * 2, F(dark, 0.35), 1));
    if (o.grain !== 0) out.push(grain(c, x + w / 2, y, h, true, dark, o.grain || (w > 26 ? 2 : 1), w * 0.3));
    out.push(hlLine(x + e + 2.5, y + 7, x + e + 2.5, y + Math.min(h * 0.4, 90), 2.5, 0.3));
  } else {
    out.push(rect(x + e, y + h * 0.6, w - e * 2, h * 0.4 - e, F(dark, 0.35), 1));
    if (o.grain !== 0) out.push(grain(c, x, y + h / 2, w, false, dark, o.grain || (h > 26 ? 2 : 1), h * 0.3));
    out.push(hlLine(x + 7, y + e + 2.5, x + Math.min(w * 0.4, 90), y + e + 2.5, 2.5, 0.3));
  }
  return out.join('');
}
/** Iron (or bronze) strap across a timber, with studs. */
function strap(x, y, w, h, col = PAL.iron, o = {}) {
  const vert = h > w, k = o.studs ?? 2, pts = [];
  for (let i = 0; i < k; i++) pts.push(vert ? [x + w / 2, y + h * (i + 0.5) / k] : [x + w * (i + 0.5) / k, y + h / 2]);
  return rect(x, y, w, h, P(col, o.sw || 3), o.r ?? 1.5) + (vert ? rect(x + w * 0.6, y + 2, w * 0.4 - 2, h - 4, F(shade(col, -0.3), 0.4)) : rect(x + 2, y + h * 0.6, w - 4, h * 0.4 - 2, F(shade(col, -0.3), 0.4))) +
    studs(pts, o.sr || Math.min(2.8, Math.min(w, h) * 0.24), o.stud || shade(col, 0.45));
}
/** Dressed/rough stone box: base, shade, chisel marks and a crack. */
function stoneBox(c, x, y, w, h, col, o = {}) {
  const dark = shade(col, -0.26), light = shade(col, 0.25), sw = o.sw || 3, e = sw / 2 + 0.5, out = [];
  out.push(rect(x, y, w, h, P(col, sw), o.r ?? 4));
  out.push(rect(x + e, y + h * 0.66, w - e * 2, h * 0.34 - e, F(dark, 0.35), 2));
  out.push(rect(x + w - Math.min(w * 0.14, 16) - e, y + e, Math.min(w * 0.14, 16), h - e * 2, F(dark, 0.22), 2));
  out.push(pathD(`M${n(x + e + 3)},${n(y + h * 0.45)} L${n(x + e + 3)},${n(y + e + 3)} L${n(x + Math.min(w * 0.55, 120))},${n(y + e + 3)}`, S(light, 2.5, 0.8)));
  const k = o.chips ?? Math.round(w * h / 2600);
  for (let i = 0; i < k; i++) { const px = x + c.r.range(10, w - 16), py = y + c.r.range(8, h - 8), l = c.r.range(4, 9); out.push(pathD(`M${n(px)},${n(py)} l${n(l)},${n(c.r.range(-2, 2))}`, S(dark, 2, 0.8))); }
  return out.join('');
}
/** Zig-zag crack starting at (x, y) heading (dx, dy) overall. */
function crack(c, x, y, dx, dy, col, steps = 4, w = 2) {
  const pts = [[x, y]], len = Math.hypot(dx, dy), nx = -dy / len, ny = dx / len;
  for (let i = 1; i <= steps; i++) { const j = i === steps ? 0 : c.r.range(-0.18, 0.18) * len; pts.push([x + dx * i / steps + nx * j, y + dy * i / steps + ny * j]); }
  return polyline(pts, S(col, w));
}
/** Shaded ball: outlined disc, low-right crescent of shade, soft top-left highlight. */
function sphere(c, cx, cy, R, col, o = {}) {
  const sw = o.sw || 3, dark = o.dark || shade(col, -0.3), clip = c.clip(circle(cx, cy, R));
  return circle(cx, cy, R, { fill: col }) +
    g([circle(cx, cy, R, { fill: dark, opacity: o.shadeOp ?? 0.5 }), circle(cx - R * 0.14, cy - R * 0.16, R * 0.98, { fill: col })], { clipPath: clip }) +
    (o.inner || '') +
    ellipse(cx - R * 0.42, cy - R * 0.46, R * 0.2, R * 0.12, { fill: '#fff', opacity: o.hi ?? 0.3, transform: `rotate(-40 ${n(cx - R * 0.42)} ${n(cy - R * 0.46)})` }) +
    circle(cx, cy, R, { fill: 'none', stroke: O, strokeWidth: sw });
}
/** Glass / ice / liquid panel: gradient fill (the one place gradients are allowed), outline, sheen. */
function glass(c, x, y, w, h, o = {}) {
  const tint = o.tint || PAL.glass, a0 = o.a0 ?? 0.8, a1 = o.a1 ?? 0.5, sw = o.sw ?? 3;
  const fill = c.lin([[0, shade(tint, 0.45), a0], [1, tint, a1]], 0, 0, 1, 1);
  return rect(x, y, w, h, P(fill, sw), o.r ?? 2);
}
/** Diagonal sheen strokes for glass, clipped by the caller's geometry (kept short on purpose). */
function sheen(x, y, len, w = 3, op = 0.6) {
  return line(x, y + len, x + len * 0.55, y, { stroke: '#fff', strokeWidth: w, opacity: op }) + line(x + len * 0.5, y + len * 1.05, x + len * 0.85, y + len * 0.45, { stroke: '#fff', strokeWidth: w * 0.6, opacity: op * 0.8 });
}

// ---------------------------------------------------------------- gameplay motifs
/** Flame: the Igniter mark. (cx, by) is the base centre, w x h the overall size. */
function flame(c, cx, by, w, h, o = {}) {
  const lean = o.lean ?? 0.08, sw = o.sw ?? 3;
  const shape = (s, y0) => {
    const a = w * s, b = h * s;
    return `M${n(cx - a * 0.5)},${n(y0 - b * 0.2)} C${n(cx - a * 0.56)},${n(y0 - b * 0.52)} ${n(cx - a * 0.1)},${n(y0 - b * 0.6)} ${n(cx + a * lean)},${n(y0 - b)} C${n(cx + a * 0.14)},${n(y0 - b * 0.76)} ${n(cx + a * 0.56)},${n(y0 - b * 0.56)} ${n(cx + a * 0.5)},${n(y0 - b * 0.2)} C${n(cx + a * 0.46)},${n(y0 + b * 0.03)} ${n(cx + a * 0.2)},${n(y0)} ${n(cx)},${n(y0)} C${n(cx - a * 0.2)},${n(y0)} ${n(cx - a * 0.46)},${n(y0 + b * 0.03)} ${n(cx - a * 0.5)},${n(y0 - b * 0.2)}Z`;
  };
  return pathD(shape(1, by), P(o.outer || PAL.fire, sw)) + pathD(shape(0.56, by - Math.max(1.5, h * 0.05)), F(o.core || PAL.fireCore));
}
/** Skull: the "this will kill you" mark. s = 1 is about 22 px wide. */
function skull(cx, cy, s = 1, col = PAL.bone) {
  const sw = Math.max(2, Math.min(3, 2.5 * s));
  return g([circle(cx, cy, 11 * s, P(col, sw)), rect(cx - 6 * s, cy + 6 * s, 12 * s, 8 * s, P(col, sw), 2 * s), rect(cx - 6 * s + sw / 2, cy + 4 * s, 12 * s - sw, 5 * s, F(col)),
    circle(cx - 4.2 * s, cy + 0.5 * s, 2.9 * s, { fill: O }), circle(cx + 4.2 * s, cy + 0.5 * s, 2.9 * s, { fill: O }),
    poly([[cx, cy + 4.5 * s], [cx - 1.6 * s, cy + 7.5 * s], [cx + 1.6 * s, cy + 7.5 * s]], { fill: O }),
    s >= 1.2 ? line(cx - 2 * s, cy + 10 * s, cx - 2 * s, cy + 14 * s, { strokeWidth: 1.5 }) + line(cx + 2 * s, cy + 10 * s, cx + 2 * s, cy + 14 * s, { strokeWidth: 1.5 }) : '']);
}
/** Lightning bolt: the Electrified mark. h is the overall height. */
function bolt(cx, cy, h, col = C.warn, sw = 2.5) {
  const s = h / 40;
  return poly([[5, -20], [-9, 3], [-1, 3], [-6, 20], [9, -5], [1, -5], [7, -20]].map(([x, y]) => [cx + x * s, cy + y * s]), P(col, sw));
}
/** Yellow/black hazard chevrons inside a rect. */
function hazard(c, x, y, w, h, o = {}) {
  const a = o.a || C.warn, b = o.b || PAL.black, step = o.step || 10, sw = o.sw ?? 2.5, rr = o.r || 0;
  const clip = c.clip(rect(x, y, w, h, {}, rr)), stripes = [];
  for (let sx = x - h - step * 2; sx < x + w + step; sx += step * 2) stripes.push(poly([[sx, y + h], [sx + step, y + h], [sx + step + h, y], [sx + h, y]], { fill: b }));
  return rect(x, y, w, h, { fill: a }, rr) + g(stripes, { clipPath: clip }) + rect(x, y, w, h, { fill: 'none', stroke: O, strokeWidth: sw, strokeLinejoin: 'round' }, rr);
}
/** Warning diamond with an inner mark. */
function warnDiamond(cx, cy, r, inner = '', col = C.warn, sw = 2.5) {
  return poly([[cx, cy - r], [cx + r, cy], [cx, cy + r], [cx - r, cy]], P(col, sw)) + inner;
}
/** Small solid black flame glyph for warning labels. */
function flameGlyph(cx, cy, h, col = PAL.black) {
  const s = h / 20;
  return pathD(`M${n(cx)},${n(cy - 10 * s)} C${n(cx + 2 * s)},${n(cy - 4 * s)} ${n(cx + 8 * s)},${n(cy - 2 * s)} ${n(cx + 6 * s)},${n(cy + 5 * s)} C${n(cx + 5 * s)},${n(cy + 10 * s)} ${n(cx - 5 * s)},${n(cy + 10 * s)} ${n(cx - 6 * s)},${n(cy + 5 * s)} C${n(cx - 7 * s)},${n(cy)} ${n(cx - 2 * s)},${n(cy - 2 * s)} ${n(cx)},${n(cy - 10 * s)}Z`, F(col));
}
/** Glowing strip / tube light: soft halo, coloured bar, white-hot core. */
function glowBar(x, y, w, h, col, o = {}) {
  const rr = Math.min(w, h) / 2, sw = o.sw ?? 1.5, vert = h > w, halo = o.halo ?? 3;
  return rect(x - halo, y - halo, w + halo * 2, h + halo * 2, F(col, 0.3), rr + halo) + rect(x, y, w, h, P(col, sw), rr) +
    (vert ? rect(x + w * 0.25, y + 2, w * 0.4, h - 4, F('#fff', 0.6), rr) : rect(x + 2, y + h * 0.2, w - 4, h * 0.4, F('#fff', 0.6), rr));
}
/** Soft radial glow (no outline). */
function halo(c, cx, cy, r, col, a = 0.6) { return circle(cx, cy, r, { fill: c.rad([[0, col, a], [1, col, 0]]) }); }
/** Neon tube along a path: halo, tube, hot core. */
function neon(d, col, t = 5) {
  return pathD(d, S(col, t + 9, 0.22)) + pathD(d, S(col, t + 3, 0.35)) + pathD(d, S(col, t)) + pathD(d, S('#fff', Math.max(1.2, t * 0.32), 0.85));
}
/** Stroke-drawn capital letters (T, N, X only): no font dependency, so renders are byte-stable anywhere. */
const GLYPH = { T: [[[0, 0], [1, 0]], [[0.5, 0], [0.5, 1]]], N: [[[0, 1], [0, 0], [1, 1], [1, 0]]], X: [[[0, 0], [1, 1]], [[1, 0], [0, 1]]] };
function letters(str, cx, cy, h, col, w = 3) {
  const gw = h * 0.66, gap = h * 0.3, total = str.length * gw + (str.length - 1) * gap, out = [];
  let x = cx - total / 2;
  for (const ch of str) { for (const st of GLYPH[ch]) out.push(polyline(st.map(([u, v]) => [x + u * gw, cy - h / 2 + v * h]), { stroke: col, strokeWidth: w, strokeLinecap: 'square', strokeLinejoin: 'miter' })); x += gw + gap; }
  return out.join('');
}
/** Five-point star polygon points. */
function starPts(cx, cy, R, r = R * 0.45, k = 5, rot = -90) {
  const pts = [];
  for (let i = 0; i < k * 2; i++) { const a = (rot + i * 180 / k) * Math.PI / 180, q = i % 2 ? r : R; pts.push([cx + Math.cos(a) * q, cy + Math.sin(a) * q]); }
  return pts;
}
/** Four-point sparkle. */
const sparkle = (cx, cy, R, col = '#fff', op = 0.95) => poly(starPts(cx, cy, R, R * 0.22, 4), F(col, op));

// ---------------------------------------------------------------- hardware
/** Chain between two points: alternating face-on and edge-on links. */
function chain(x1, y1, x2, y2, o = {}) {
  const col = o.col || C.ironLight, ll = o.len || 11, lw = o.w || 6.5, dx = x2 - x1, dy = y2 - y1, len = Math.hypot(dx, dy);
  const cnt = Math.max(1, Math.round(len / (ll * 0.72))), ang = Math.atan2(dy, dx) * 180 / Math.PI, out = [];
  for (let i = 0; i < cnt; i++) {
    const t = (i + 0.5) / cnt, cx = x1 + dx * t, cy = y1 + dy * t, tr = `rotate(${n(ang)} ${n(cx)} ${n(cy)})`;
    if (i % 2 === 0) out.push(ellipse(cx, cy, ll / 2, lw / 2, { fill: 'none', stroke: O, strokeWidth: 5.5, transform: tr }) + ellipse(cx, cy, ll / 2, lw / 2, { fill: 'none', stroke: col, strokeWidth: 2.2, transform: tr }));
    else out.push(line(cx - ll / 2, cy, cx + ll / 2, cy, { stroke: O, strokeWidth: 5.5, transform: tr }) + line(cx - ll / 2, cy, cx + ll / 2, cy, { stroke: col, strokeWidth: 2.2, transform: tr }));
  }
  return out.join('');
}
/** Wooden spoked wheel (see-through between spokes). r is the outer radius including outline. */
function spokedWheel(cx, cy, r, o = {}) {
  const col = o.col || PAL.wood, rim = o.rim || Math.max(5, r * 0.17), k = o.spokes || 8, sp = o.spoke || Math.max(3, r * 0.09), rm = r - rim / 2 - 3, hub = o.hub || r * 0.2, rot = o.rot ?? 11, items = [];
  for (let i = 0; i < k; i++) { const a = (rot + i * 360 / k) * Math.PI / 180; items.push([`M${n(cx)},${n(cy)} L${n(cx + Math.cos(a) * rm)},${n(cy + Math.sin(a) * rm)}`, sp, shade(col, -0.12)]); }
  return tubes(items, 2.5, 'butt') + ringTube(cx, cy, rm, rim, col) +
    (o.tyre ? circle(cx, cy, rm + rim / 2 - 1, { fill: 'none', stroke: o.tyre, strokeWidth: 2.5 }) : '') +
    pathD(`M${n(cx - rm * 0.72)},${n(cy - rm * 0.69)} A${n(rm)},${n(rm)} 0 0 1 ${n(cx - rm * 0.1)},${n(cy - rm * 0.995)}`, S('#fff', 2.5, 0.35)) +
    circle(cx, cy, hub, P(o.hubCol || PAL.iron)) + circle(cx, cy, hub * 0.38, { fill: O });
}
/** Solid iron wheel (mine cart, bogie). */
function ironWheel(cx, cy, r, col = PAL.iron) {
  return circle(cx, cy, r - 1.5, P(col)) + circle(cx, cy, r * 0.62, { fill: shade(col, 0.22), stroke: O, strokeWidth: 2 }) +
    pathD(`M${n(cx - r * 0.5)},${n(cy + r * 0.3)} A${n(r * 0.62)},${n(r * 0.62)} 0 0 0 ${n(cx + r * 0.5)},${n(cy + r * 0.3)}`, S(shade(col, -0.3), 2.5, 0.6)) + circle(cx, cy, r * 0.22, { fill: O });
}
/** Rubber tyre with a chrome hubcap. */
function tyre(cx, cy, r) {
  return circle(cx, cy, r - 1.5, P('#2b2826')) + circle(cx, cy, r * 0.6, P('#e8e4d8', 2)) + circle(cx, cy, r * 0.42, P(C.chrome, 2)) +
    pathD(`M${n(cx - r * 0.28)},${n(cy - r * 0.2)} A${n(r * 0.34)},${n(r * 0.34)} 0 0 1 ${n(cx + r * 0.05)},${n(cy - r * 0.34)}`, S('#fff', 2, 0.8)) + circle(cx, cy, r * 0.12, { fill: O });
}
/** Rope lashing wrapped round a bar. */
function lashing(x, y, w, h, col = PAL.rope, sw = 2.5) {
  const vert = h > w, k = Math.max(2, Math.round((vert ? h : w) / 5)), out = [rect(x, y, w, h, P(col, sw), 2)];
  for (let i = 1; i < k; i++) out.push(vert ? line(x + 1, y + h * i / k + 1, x + w - 1, y + h * i / k - 1.5, { stroke: shade(col, -0.35), strokeWidth: 1.5 }) : line(x + w * i / k - 1.5, y + 1, x + w * i / k + 1, y + h - 1, { stroke: shade(col, -0.35), strokeWidth: 1.5 }));
  return out.join('');
}

// ---------------------------------------------------------------- table entries
/** Box prop: size in metres (canvas = size x 100). draw(c, W, H) returns SVG body markup. */
const box = (skin, w, h, draw) => ({ skin, w, h, draw });
/** Circular prop: radius in metres (canvas = 2r x 100, disc fills it). */
const ball = (skin, r, draw) => ({ skin, w: r * 2, h: r * 2, radius: r, draw });
/** Non-catalogue sprite with a fixed pixel size (switch parts). */
const sprite = (skin, pw, ph, draw) => ({ skin, w: pw / 100, h: ph / 100, extra: true, draw });

module.exports = { box, ball, sprite, L, PAL, ERA, O, C, shade, mix, paint, rect, circle, ellipse, line, poly, polyline, pathD, g, rng, wobble, blob, n,
  P, F, S, D, DZ, ctx, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, bolt, hazard, warnDiamond, flameGlyph, glowBar, halo, neon, letters, starPts, sparkle, chain, spokedWheel, ironWheel, tyre, lashing };
