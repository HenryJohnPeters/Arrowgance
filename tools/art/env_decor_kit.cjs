// Decor drawing kit: the exemplar look (flat fill, warm-black outline, one shade shape, one
// highlight, a few detail strokes) wrapped in short helpers so each prop stays a few lines.
const L = require('./lib.cjs');
const { PAL, ERA, OUTLINE, shade, mix, paint, rect, circle, ellipse, pathD, rng, blob, n } = L;

let DEFS = [];
const resetDefs = () => { DEFS = []; };
const takeDefs = () => DEFS.join('');

const O = (fill, sw = 3, o = {}) => paint(fill, { strokeWidth: sw, ...o });
/** Outlined shapes. */
const PO = (d, fill, sw = 3, o = {}) => pathD(d, O(fill, sw, o));
const RO = (x, y, w, h, fill, r = 0, sw = 3, o = {}) => rect(x, y, w, h, O(fill, sw, o), r);
const CO = (x, y, r, fill, sw = 3, o = {}) => circle(x, y, r, O(fill, sw, o));
const EO = (x, y, rx, ry, fill, sw = 3, o = {}) => ellipse(x, y, rx, ry, O(fill, sw, o));
/** Unlined fills: shade shapes, highlights, inlays. */
const F = (d, fill, op = 1, o = {}) => pathD(d, { fill, opacity: op, ...o });
const FR = (x, y, w, h, fill, op = 1, r = 0, o = {}) => rect(x, y, w, h, { fill, opacity: op, ...o }, r);
const FC = (x, y, r, fill, op = 1) => circle(x, y, r, { fill, opacity: op });
const FE = (x, y, rx, ry, fill, op = 1, o = {}) => ellipse(x, y, rx, ry, { fill, opacity: op, ...o });
/** Detail stroke and highlight stroke. */
const D = (d, col, w = 2, op = 1, o = {}) => pathD(d, { fill: 'none', stroke: col, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: op, ...o });
const HI = (d, w = 2.5, op = 0.35) => D(d, '#ffffff', w, op);
/** Thick outlined stroke for posts, pipes, branches and cables. */
const BAR = (d, width, fill, sw = 3, cap = 'round') => pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: width + sw * 2, strokeLinecap: cap, strokeLinejoin: 'round' }) + pathD(d, { fill: 'none', stroke: fill, strokeWidth: width, strokeLinecap: cap, strokeLinejoin: 'round' });
/** Several bars that fuse into one outlined shape (all outlines first, then all fills). */
const BARS = (list, fill, sw = 3, cap = 'round') => list.map(([d, w]) => pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: w + sw * 2, strokeLinecap: cap, strokeLinejoin: 'round' })).join('') + list.map(([d, w, f]) => pathD(d, { fill: 'none', stroke: f || fill, strokeWidth: w, strokeLinecap: cap, strokeLinejoin: 'round' })).join('');
const G = (inner, transform, o = {}) => `<g${transform ? ` transform="${transform}"` : ''}${L.attrs(o)}>${inner}</g>`;

/** Soft radial halo (holograms, neon, flames, lamps). */
function glow(cx, cy, r, col, op = 0.6) { const id = 'dg' + DEFS.length; DEFS.push(L.radialGradient(id, [[0, col, op], [0.45, col, op * 0.45], [1, col, 0]])); return circle(cx, cy, r, { fill: `url(#${id})` }); }
function glowE(cx, cy, rx, ry, col, op = 0.6) { const id = 'dg' + DEFS.length; DEFS.push(L.radialGradient(id, [[0, col, op], [0.45, col, op * 0.45], [1, col, 0]])); return ellipse(cx, cy, rx, ry, { fill: `url(#${id})` }); }
/** Linear gradient paint (glass, liquids, glows only). */
function grad(stops, x1 = 0, y1 = 0, x2 = 0, y2 = 1) { const id = 'dl' + DEFS.length; DEFS.push(L.linearGradient(id, stops, x1, y1, x2, y2)); return `url(#${id})`; }
function clipped(d, inner) { const id = 'dc' + DEFS.length; DEFS.push(`<clipPath id="${id}"><path d="${d}"/></clipPath>`); return `<g clip-path="url(#${id})">${inner}</g>`; }

/** Spoked wheel you can see through. */
function wheel(cx, cy, r, rim, col, spokes = 8, sw = 3, rot = 0) {
  let s = circle(cx, cy, r - rim / 2, { fill: 'none', stroke: OUTLINE, strokeWidth: rim + sw * 2 }), sp = [];
  for (let i = 0; i < spokes / 2; i++) { const a = rot + i * Math.PI * 2 / spokes; sp.push([`M${n(cx - Math.cos(a) * (r - rim))},${n(cy - Math.sin(a) * (r - rim))} L${n(cx + Math.cos(a) * (r - rim))},${n(cy + Math.sin(a) * (r - rim))}`, Math.max(3, rim * 0.5)]); }
  s += BARS(sp, shade(col, 0.1), Math.min(sw, 2.5), 'butt');
  s += circle(cx, cy, r - rim / 2, { fill: 'none', stroke: col, strokeWidth: rim });
  s += D(`M${n(cx - (r - rim / 2) * 0.72)},${n(cy - (r - rim / 2) * 0.72)} A${n(r - rim / 2)},${n(r - rim / 2)} 0 0 1 ${n(cx)},${n(cy - r + rim / 2)}`, '#ffffff', 2, 0.3);
  return s + CO(cx, cy, Math.max(4, r * 0.2), shade(col, -0.2), sw);
}
/** Leaf-shaped lens from a to b, bulging `wd` each side. */
function leaf(ax, ay, bx, by, wd, fill, sw = 3, rib = null) {
  const mx = (ax + bx) / 2, my = (ay + by) / 2, dx = bx - ax, dy = by - ay, len = Math.hypot(dx, dy) || 1, nx = -dy / len * wd, ny = dx / len * wd;
  return PO(`M${n(ax)},${n(ay)} Q${n(mx + nx)},${n(my + ny)} ${n(bx)},${n(by)} Q${n(mx - nx)},${n(my - ny)} ${n(ax)},${n(ay)}Z`, fill, sw) + (rib ? D(`M${n(ax)},${n(ay)} L${n(ax + dx * 0.82)},${n(ay + dy * 0.82)}`, rib, 2, 0.7) : '');
}
/** Curved frond: outlined crescent along a quadratic, with leaflet ticks. */
function frondO(ax, ay, cx, cy, bx, by, wd, fill, dark, sw = 3) {
  const dx = bx - ax, dy = by - ay, len = Math.hypot(dx, dy) || 1, nx = -dy / len * wd, ny = dx / len * wd;
  let s = PO(`M${n(ax)},${n(ay)} Q${n(cx + nx)},${n(cy + ny)} ${n(bx)},${n(by)} Q${n(cx - nx)},${n(cy - ny)} ${n(ax)},${n(ay)}Z`, fill, sw);
  s += D(`M${n(ax)},${n(ay)} Q${n(cx)},${n(cy)} ${n(ax + dx * 0.9)},${n(ay + dy * 0.9)}`, dark, 2, 0.8);
  for (const t of [0.3, 0.48, 0.66, 0.8]) { const u = 1 - t, px = u * u * ax + 2 * u * t * cx + t * t * bx, py = u * u * ay + 2 * u * t * cy + t * t * by, k = (1 - t) * 0.9 + 0.2; s += D(`M${n(px + nx * 0.42 * k)},${n(py + ny * 0.42 * k)} L${n(px)},${n(py)} L${n(px - nx * 0.42 * k)},${n(py - ny * 0.42 * k)}`, dark, 1.8, 0.6); }
  return s;
}
const pts2d = pts => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z';

module.exports = { L, PAL, ERA, OUTLINE, shade, mix, rng, blob, n, O, PO, RO, CO, EO, F, FR, FC, FE, D, HI, BAR, BARS, G, glow, glowE, grad, clipped, wheel, leaf, frondO, pts2d, resetDefs, takeDefs };

// ---------------------------------------------------------------- additions for gen_decor.cjs
/**
 * Union of circles drawn as one outlined mass (foliage, smoke-like masses, rock piles): outline
 * ring under everything, base fill, lower-right shade crescent on every lobe, soft top-left
 * highlights on the lobes listed in `hi` (indices; default: the highest third).
 */
function clump(cs, fill, sw = 3, o = {}) {
  const dark = o.dark || shade(fill, -0.26), light = o.light || shade(fill, 0.2);
  let s = cs.map(([x, y, r]) => circle(x, y, r + sw / 2, { fill: OUTLINE })).join('');
  const union = cs.map(([x, y, r]) => circle(x, y, Math.max(1, r - sw / 2), {})).join('');
  const id = 'dk' + DEFS.length; DEFS.push(`<clipPath id="${id}">${union}</clipPath>`);
  let inner = cs.map(([x, y, r]) => circle(x, y, r, { fill: dark })).join('');
  inner += cs.map(([x, y, r]) => circle(x - r * 0.16, y - r * 0.2, r * 0.9, { fill })).join('');
  const order = cs.map((c, i) => [c[1] - c[2], i]).sort((a, b) => a[0] - b[0]);
  const his = o.hi || order.slice(0, Math.max(1, Math.round(cs.length / 3))).map(q => q[1]);
  inner += his.map(i => { const [x, y, r] = cs[i]; return circle(x - r * 0.32, y - r * 0.38, r * 0.38, { fill: light, opacity: 0.55 }); }).join('');
  if (o.extra) inner += o.extra;
  return s + `<g clip-path="url(#${id})">${inner}</g>`;
}
/** Outlined rectangle with the exemplar's shade block (low/right) and highlight stroke. */
function slab(x, y, w, h, fill, sw = 3, r = 2, o = {}) {
  const dark = shade(fill, -0.24);
  let s = rect(x, y, w, h, paint(fill, { strokeWidth: sw }), r);
  s += rect(x + w * (o.sx ?? 0.62), y + sw / 2 + 1, w * (1 - (o.sx ?? 0.62)) - sw / 2 - 1, h - sw - 2, { fill: dark, opacity: o.op ?? 0.35 }, Math.max(0, r - 1));
  if (o.hi !== false) s += HI(`M${n(x + sw + 2)},${n(y + sw + 2)} L${n(x + sw + 2)},${n(y + Math.min(h - sw - 3, h * 0.55))}`, 2.5, 0.35);
  return s;
}
/** Text in the house serif, unlined. */
function label(x, y, s, size, fill, o = {}) {
  return L.text(x, y, s, { fontFamily: o.font || "Georgia, 'DejaVu Serif', serif", fontSize: size, fontWeight: o.weight || 'bold', fill, textAnchor: o.anchor || 'middle', letterSpacing: o.ls, opacity: o.op, stroke: o.stroke, strokeWidth: o.strokeWidth, paintOrder: o.stroke ? 'stroke' : undefined, transform: o.transform });
}
/** Soft blurred copy of some markup (neon tubes, hologram edges). */
function bloom(inner, std = 4, op = 0.8) { const id = 'db' + DEFS.length; DEFS.push(`<filter id="${id}" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="${std}"/></filter>`); return `<g filter="url(#${id})" opacity="${op}">${inner}</g>`; }
const MD = pts => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L');
Object.assign(module.exports, { clump, slab, label, bloom, MD });
