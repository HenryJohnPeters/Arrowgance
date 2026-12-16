// Effects kit: soft-edged shapes for Fx/ sprites. Particles and glows are drawn white/neutral
// (the runtime tints them) with soft alpha edges; tokens (pickups, marker) keep the house outline.
const L = require('./lib.cjs');
const { OUTLINE, n, pathD, circle, ellipse, rect, shade } = L;

/** One sprite's <defs> bookkeeping, with stable ids. */
function ctx() {
  let k = 0; const defs = [];
  const c = {
    defs,
    id: p => `${p}${++k}`,
    /** Gaussian blur filter id (user-space region covering the canvas plus margin). */
    blur(std) { const id = c.id('b'); defs.push(`<filter id="${id}" x="-50%" y="-50%" width="200%" height="200%"><feGaussianBlur stdDeviation="${std}"/></filter>`); return `url(#${id})`; },
    rad(stops, cx = 0.5, cy = 0.5, r = 0.5, extra = '') { const id = c.id('r'); defs.push(`<radialGradient id="${id}" cx="${cx}" cy="${cy}" r="${r}"${extra}>${stops.map(([o, col, a]) => `<stop offset="${o}" stop-color="${col}" stop-opacity="${a ?? 1}"/>`).join('')}</radialGradient>`); return `url(#${id})`; },
    lin(stops, x1 = 0, y1 = 0, x2 = 0, y2 = 1, extra = '') { const id = c.id('l'); defs.push(`<linearGradient id="${id}" x1="${x1}" y1="${y1}" x2="${x2}" y2="${y2}"${extra}>${stops.map(([o, col, a]) => `<stop offset="${o}" stop-color="${col}" stop-opacity="${a ?? 1}"/>`).join('')}</linearGradient>`); return `url(#${id})`; },
    clip(shape) { const id = c.id('c'); defs.push(`<clipPath id="${id}">${shape}</clipPath>`); return `url(#${id})`; },
    svg(w, h, body) { return L.svg(w, h, body, defs.join('')); },
  };
  return c;
}

/** Smooth falloff stops for a radial glow: alpha = (1 - t)^p, reaching exactly 0 at the rim. */
function falloff(col, p = 2, core = 0, steps = 12, peak = 1) {
  const out = [];
  for (let i = 0; i <= steps; i++) { const t = i / steps, u = t <= core ? 0 : (t - core) / (1 - core); out.push([n(t), col, n(peak * Math.pow(1 - u, p))]); }
  return out;
}
const P = (d, o) => pathD(d, o);
const lined = (fill, sw = 2.5, o = {}) => ({ fill, stroke: OUTLINE, strokeWidth: sw, strokeLinejoin: 'round', strokeLinecap: 'round', ...o });
const fillOnly = (fill, op = 1, o = {}) => ({ fill, opacity: op, ...o });
const stroke = (col, w = 2, op = 1, o = {}) => ({ fill: 'none', stroke: col, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: op, ...o });
const poly = pts => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z';
/** Five-point star path centred at (cx,cy). */
function starPath(cx, cy, R, r, pts = 5, rot = -90) {
  const a = []; for (let i = 0; i < pts * 2; i++) { const ang = (rot + i * 180 / pts) * Math.PI / 180, rr = i % 2 ? r : R; a.push([cx + Math.cos(ang) * rr, cy + Math.sin(ang) * rr]); }
  return poly(a);
}

module.exports = { L, OUTLINE, n, shade, circle, ellipse, rect, ctx, falloff, P, lined, fillOnly, stroke, poly, starPath };
