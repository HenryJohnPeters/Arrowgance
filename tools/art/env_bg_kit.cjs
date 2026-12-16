// Background kit: canvas constants, periodic ridges, layer assembly (wrap + haze fade + glows).
// Layers are flat silhouettes with no outlines; see docs/ART_PIPELINE.md "Backgrounds".
const L = require('./lib.cjs');
const U = require('./env_util.cjs');
const { n, rng, mix, shade } = L;
const { P, R, S, T } = U;

const W = 2048, H = 768;
/** Height above the bottom edge -> canvas y. */
const Y = h => H - h;

/** Smooth periodic ridge (period = W). Returns h(x) in px above the bottom edge. */
function ridge(seed, base, amp, ks = [1, 2, 3, 5]) {
  const r = rng(seed), hs = ks.map(k => ({ k, a: r.range(0.5, 1) / Math.pow(k, 0.8), p: r.range(0, Math.PI * 2) }));
  const tot = hs.reduce((s, h) => s + h.a, 0);
  return x => base + amp * hs.reduce((s, h) => s + h.a * Math.sin(2 * Math.PI * h.k * x / W + h.p), 0) / tot;
}
/** Fills everything under a ridge function. */
function under(fn, fill, step = 12, o = {}) {
  let d = `M-4,${H + 2}`;
  for (let x = -4; x <= W + 4; x += step) d += ` L${n(x)},${n(Y(fn(x)))}`;
  return P(d + ` L${W + 4},${H + 2}Z`, fill, o);
}
/** Jagged periodic range: nP peaks, returns fill path + lit left faces + h(x). */
function jagged(seed, base, amp, nP, fill, light, lightOp = 0.5) {
  const r = rng(seed), pts = [[0, base]], faces = [];
  for (let i = 0; i < nP; i++) {
    const x0 = i / nP * W, sw = W / nP, px = x0 + sw * r.range(0.38, 0.62), ph = base + amp * r.range(0.45, 1);
    const a = [x0 + sw * r.range(0.1, 0.24), base + amp * r.range(0.05, 0.28)];
    const b = [px - sw * r.range(0.07, 0.12), ph - amp * r.range(0.08, 0.2)];
    const c = [px + sw * r.range(0.06, 0.14), ph - amp * r.range(0.12, 0.3)];
    const e = [x0 + sw * r.range(0.76, 0.92), base + amp * r.range(0, 0.22)];
    pts.push(a, b, [px, ph], c, e);
    faces.push([a, b, [px, ph], [px + sw * 0.03, ph - amp * 0.45], [px - sw * 0.1, base - 4]]);
  }
  pts.push([W, base]);
  let s = P(`M0,${H + 2} ` + pts.map(p => `L${n(p[0])},${n(Y(p[1]))}`).join(' ') + ` L${W},${H + 2}Z`, fill);
  if (light) for (const f of faces) s += P('M' + f.map(p => `${n(p[0])},${n(Y(p[1]))}`).join(' L') + 'Z', light, { opacity: lightOp });
  const hAt = x => { x = ((x % W) + W) % W; for (let i = 1; i < pts.length; i++) if (x <= pts[i][0]) { const [x1, h1] = pts[i - 1], [x2, h2] = pts[i]; return h1 + (h2 - h1) * (x - x1) / Math.max(1e-6, x2 - x1); } return base; };
  return { svg: s, hAt };
}

/** Row of merlons standing on line y. */
function cren(x, y, w, mer, gap, hgt, fill) { let s = ''; for (let i = x; i < x + w - mer * 0.5; i += mer + gap) s += R(i, y - hgt, mer, hgt + 1, fill); return s; }
/** Grid of windows; `lit(i,j)` returns a fill or null. */
function windows(x, y, cols, rows, ww, wh, gx, gy, lit) {
  let s = '';
  for (let i = 0; i < cols; i++) for (let j = 0; j < rows; j++) { const f = lit(i, j); if (f) s += R(x + i * (ww + gx), y + j * (wh + gy), ww, wh, f); }
  return s;
}
/** Comb-leaf frond: a curve drawn with a dashed fat stroke reads as pinnate leaflets. */
function frond(d, col, width = 18, dash = '3 4', rib = 2.5) {
  return L.pathD(d, { fill: 'none', stroke: col, strokeWidth: width, strokeDasharray: dash }) + S(d, col, rib);
}

/**
 * Assembles a layer: body wrapped at ±W, optional glow shapes (blurred copy + crisp copy),
 * then a haze fade towards the base, masked by the layer's own alpha.
 */
/** Splits markup into its top-level sibling elements. */
function splitTop(s) {
  const out = [], re = /<(\/?)[a-zA-Z]+[^>]*?(\/?)>/g; let depth = 0, start = 0, m;
  while ((m = re.exec(s))) {
    if (m[1]) depth--; else if (!m[2]) { depth++; continue; }
    if (depth === 0) { out.push(s.slice(start, re.lastIndex)); start = re.lastIndex; }
  }
  return out;
}
/** Wraps every top-level element at -W and +W right next to itself, so z-order survives the seam. */
function wrapEach(s) {
  return splitTop(s).map(e => `${e}<g transform="translate(${-W})">${e}</g><g transform="translate(${W})">${e}</g>`).join('');
}

/**
 * Assembles a layer: body wrapped at ±W, optional glow shapes (blurred copy + crisp copy),
 * then a haze fade towards the base, masked by the layer's own alpha.
 */
function layer({ body, glow = '', haze, hazeFrom = 0.6, hazeMax = 0.5, blur = 6, defs = '' }) {
  let s = `<g id="LY">${wrapEach(body)}`;
  if (glow) s += `<g filter="url(#gl)" opacity="0.9"><g id="wg">${wrapEach(glow)}</g></g><use href="#wg"/>`;
  s += '</g>';
  s += `<rect width="${W}" height="${H}" fill="url(#hz)" mask="url(#hm)"/>`;
  const d = defs
    + L.linearGradient('hz', [[0, haze, 0], [hazeFrom, haze, 0], [1, haze, hazeMax]])
    + `<mask id="hm" maskUnits="userSpaceOnUse" x="0" y="0" width="${W}" height="${H}" style="mask-type:alpha"><use href="#LY"/></mask>`
    + `<filter id="gl" filterUnits="userSpaceOnUse" x="0" y="0" width="${W}" height="${H}"><feGaussianBlur stdDeviation="${blur}"/></filter>`;
  return L.svg(W, H, s, d);
}

module.exports = { W, H, Y, ridge, under, jagged, cren, windows, frond, layer, P, R, S, T, n, rng, mix, shade, L };
