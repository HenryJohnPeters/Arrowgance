// Shared art pipeline library: SVG authoring helpers + PNG rasterisation through headless Chromium.
// Every generator script in tools/art uses this so the whole game shares one hand, one outline
// weight and one light direction. See docs/ART_PIPELINE.md for the style rules.
const { chromium } = require('playwright');
const fs = require('node:fs');
const path = require('node:path');

const ROOT = path.resolve(__dirname, '../../Assets/ArrowDynamics/Resources/Art');
const PPU = 100;

// ---------------------------------------------------------------- style constants
const OUTLINE = '#2a1b12';      // warm near-black used for every outline
const SW = 3;                   // outline width in px at 100 px/unit (use 2.5 for tiny, 4 for huge)

const PAL = {
  wood: '#a8733c', woodDark: '#7d5228', woodLight: '#c99a5e',
  stone: '#8d8a82', stoneDark: '#6a665e', stoneLight: '#b3b0a6',
  metal: '#6e7f93', metalDark: '#4a5868', metalLight: '#a9b8c8',
  iron: '#4b4f57', gold: '#e0b040', brass: '#c9953a', copper: '#b86a3a',
  glass: '#a8e0ee', ice: '#c4ecff', bone: '#e8dfc4', cloth: '#c9b78a',
  rope: '#c8a868', leather: '#7a4e2c', skin: ['#f0c8a0', '#d9a07a', '#b97a56', '#8a5a3c'],
  red: '#c8352c', blue: '#2e5c9e', green: '#5f8f3c', purple: '#6a3a8a', yellow: '#e8c040',
  fire: '#ff8a2a', fireCore: '#ffe070', ember: '#ff4a20', water: '#3a8ad8', lava: '#ff5a1a',
  white: '#f4efe4', black: '#1c1612',
};

const ERA = {
  medieval:    { accent: '#d9a441', a: '#2e5c9e', b: '#c8352c', ground: '#5c4a32', leaf: '#5f8f3c', rock: '#7c766c' },
  prehistoric: { accent: '#e86a30', a: '#7a2e4a', b: '#6e7a2c', ground: '#4a3428', leaf: '#6e7a2c', rock: '#5e4e48' },
  roman:       { accent: '#c8352c', a: '#e8dcc0', b: '#c9953a', ground: '#8a6a48', leaf: '#6a8a48', rock: '#c8bca8' },
  west:        { accent: '#c8622c', a: '#9a5a34', b: '#3a6aa8', ground: '#9a5a34', leaf: '#8a9a4c', rock: '#b06a40' },
  sixties:     { accent: '#f03e8c', a: '#1c1840', b: '#38c8c8', ground: '#3a3a44', leaf: '#4a6a5a', rock: '#6a5a58' },
  future:      { accent: '#38e8d0', a: '#183c6c', b: '#f04a8a', ground: '#1e2a3a', leaf: '#3ac89a', rock: '#2a3a4e' },
  egypt:       { accent: '#3b5bd6', a: '#d8b878', b: '#c9953a', ground: '#a07a48', leaf: '#5f8a3c', rock: '#c9a26a' },
};

// ---------------------------------------------------------------- colour maths
function hexToRgb(h) { h = h.replace('#', ''); return [0, 2, 4].map(i => parseInt(h.slice(i, i + 2), 16)); }
function rgbToHex(r, g, b) { return '#' + [r, g, b].map(v => Math.max(0, Math.min(255, Math.round(v))).toString(16).padStart(2, '0')).join(''); }
/** amt in -1..1: negative darkens, positive lightens. */
function shade(hex, amt) {
  const [r, g, b] = hexToRgb(hex);
  if (amt < 0) return rgbToHex(r * (1 + amt), g * (1 + amt * 0.95), b * (1 + amt * 0.85));
  return rgbToHex(r + (255 - r) * amt, g + (255 - g) * amt, b + (255 - b) * amt);
}
function mix(a, b, t) { const A = hexToRgb(a), B = hexToRgb(b); return rgbToHex(A[0] + (B[0] - A[0]) * t, A[1] + (B[1] - A[1]) * t, A[2] + (B[2] - A[2]) * t); }

// ---------------------------------------------------------------- deterministic randomness
function rng(seed) {
  let s = 0; for (const c of String(seed)) s = (Math.imul(s, 31) + c.charCodeAt(0)) | 0;
  s = (s ^ 0x9e3779b9) >>> 0 || 1;
  const next = () => { s ^= s << 13; s >>>= 0; s ^= s >>> 17; s ^= s << 5; s >>>= 0; return s / 4294967296; };
  next(); next();
  return { next, range: (a, b) => a + (b - a) * next(), int: (a, b) => Math.floor(a + (b - a) * next()), pick: arr => arr[Math.floor(next() * arr.length)], chance: p => next() < p };
}

// ---------------------------------------------------------------- svg primitives
const n = v => (Math.round(v * 100) / 100).toString();
function attrs(o) { return Object.entries(o || {}).filter(([, v]) => v !== undefined && v !== null).map(([k, v]) => ` ${k.replace(/[A-Z]/g, m => '-' + m.toLowerCase())}="${v}"`).join(''); }
/** Default paint: filled, outlined with the house outline. Pass {stroke:'none'} for unlined shapes. */
function paint(fill, o = {}) { return { fill, stroke: OUTLINE, strokeWidth: SW, strokeLinejoin: 'round', strokeLinecap: 'round', ...o }; }
const rect = (x, y, w, h, p = {}, r = 0) => `<rect x="${n(x)}" y="${n(y)}" width="${n(w)}" height="${n(h)}"${r ? ` rx="${n(r)}"` : ''}${attrs(p)}/>`;
const circle = (cx, cy, r, p = {}) => `<circle cx="${n(cx)}" cy="${n(cy)}" r="${n(r)}"${attrs(p)}/>`;
const ellipse = (cx, cy, rx, ry, p = {}) => `<ellipse cx="${n(cx)}" cy="${n(cy)}" rx="${n(rx)}" ry="${n(ry)}"${attrs(p)}/>`;
const line = (x1, y1, x2, y2, p = {}) => `<line x1="${n(x1)}" y1="${n(y1)}" x2="${n(x2)}" y2="${n(y2)}"${attrs({ stroke: OUTLINE, strokeWidth: SW, strokeLinecap: 'round', ...p })}/>`;
const poly = (pts, p = {}) => `<polygon points="${pts.map(q => n(q[0]) + ',' + n(q[1])).join(' ')}"${attrs(p)}/>`;
const polyline = (pts, p = {}) => `<polyline points="${pts.map(q => n(q[0]) + ',' + n(q[1])).join(' ')}"${attrs({ fill: 'none', stroke: OUTLINE, strokeWidth: SW, strokeLinecap: 'round', strokeLinejoin: 'round', ...p })}/>`;
const pathD = (d, p = {}) => `<path d="${d}"${attrs(p)}/>`;
const g = (inner, p = {}) => `<g${attrs(p)}>${Array.isArray(inner) ? inner.join('') : inner}</g>`;
const text = (x, y, s, p = {}) => `<text x="${n(x)}" y="${n(y)}"${attrs(p)}>${s}</text>`;
/** A detail stroke: thin, unlined, in a shade colour. For wood grain, cracks, folds. */
const detail = (pts, colour, w = 2) => polyline(pts, { stroke: colour, strokeWidth: w });

/** Polygon with slightly wobbly corners, for a hand-cut look. jitter in px. */
function wobble(pts, r, jitter = 1.5) { return pts.map(([x, y]) => [x + r.range(-jitter, jitter), y + r.range(-jitter, jitter)]); }
/** Smooth closed blob through points (Catmull-Rom → cubic Bézier). */
function blob(pts) {
  const N = pts.length; let d = `M${n(pts[0][0])},${n(pts[0][1])}`;
  for (let i = 0; i < N; i++) {
    const p0 = pts[(i - 1 + N) % N], p1 = pts[i], p2 = pts[(i + 1) % N], p3 = pts[(i + 2) % N];
    d += ` C${n(p1[0] + (p2[0] - p0[0]) / 6)},${n(p1[1] + (p2[1] - p0[1]) / 6)} ${n(p2[0] - (p3[0] - p1[0]) / 6)},${n(p2[1] - (p3[1] - p1[1]) / 6)} ${n(p2[0])},${n(p2[1])}`;
  }
  return d + 'Z';
}
function linearGradient(id, stops, x1 = 0, y1 = 0, x2 = 0, y2 = 1) {
  return `<linearGradient id="${id}" x1="${x1}" y1="${y1}" x2="${x2}" y2="${y2}">${stops.map(([o, c, a]) => `<stop offset="${o}" stop-color="${c}"${a !== undefined ? ` stop-opacity="${a}"` : ''}/>`).join('')}</linearGradient>`;
}
function radialGradient(id, stops, cx = 0.5, cy = 0.5, r = 0.5) {
  return `<radialGradient id="${id}" cx="${cx}" cy="${cy}" r="${r}">${stops.map(([o, c, a]) => `<stop offset="${o}" stop-color="${c}"${a !== undefined ? ` stop-opacity="${a}"` : ''}/>`).join('')}</radialGradient>`;
}
/** Wraps body markup in an <svg> of the given pixel size. */
function svg(w, h, body, defs = '') {
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}">${defs ? `<defs>${defs}</defs>` : ''}${Array.isArray(body) ? body.join('') : body}</svg>`;
}

// ---------------------------------------------------------------- rasteriser
let _browser = null, _page = null;
async function open() { if (!_browser) { _browser = await chromium.launch(); _page = await _browser.newPage({ deviceScaleFactor: 1 }); } }
async function close() { if (_browser) { await _browser.close(); _browser = null; _page = null; } }

/** Renders an SVG string to a transparent PNG. `out` is relative to Resources/Art unless absolute. */
async function render(svgString, out) {
  await open();
  const m = svgString.match(/width="([\d.]+)" height="([\d.]+)"/);
  const w = Math.ceil(parseFloat(m[1])), h = Math.ceil(parseFloat(m[2]));
  const file = path.isAbsolute(out) ? out : path.join(ROOT, out);
  fs.mkdirSync(path.dirname(file), { recursive: true });
  await _page.setViewportSize({ width: Math.max(w, 8), height: Math.max(h, 8) });
  await _page.setContent(`<html><body style="margin:0;background:transparent;overflow:hidden">${svgString}</body></html>`);
  await _page.screenshot({ path: file, omitBackground: true, clip: { x: 0, y: 0, width: w, height: h } });
  return file;
}

/**
 * Builds a labelled contact sheet PNG from already-rendered files so a batch can be reviewed at
 * a glance. items: [{file, label}], drawn on a mid-grey checker so transparency and outlines show.
 */
async function contactSheet(items, out, cell = 220, cols = 6) {
  await open();
  const rows = Math.ceil(items.length / cols), W = cols * cell, H = rows * (cell + 22);
  const html = `<html><body style="margin:0;width:${W}px;background:#6d7a86;font:11px sans-serif;color:#fff">
  <div style="display:grid;grid-template-columns:repeat(${cols},${cell}px)">${items.map(it => {
    const data = fs.readFileSync(path.isAbsolute(it.file) ? it.file : path.join(ROOT, it.file)).toString('base64');
    return `<div style="height:${cell + 22}px;display:flex;flex-direction:column;align-items:center;justify-content:flex-end;outline:1px solid #5a6672;background:repeating-conic-gradient(#7f8c98 0 25%,#6d7a86 0 50%) 0 0/24px 24px"><img src="data:image/png;base64,${data}" style="max-width:${cell - 8}px;max-height:${cell - 8}px;margin:auto"><div style="background:#222c;width:100%;text-align:center;padding:3px 0">${it.label}</div></div>`;
  }).join('')}</div></body></html>`;
  await _page.setViewportSize({ width: W, height: Math.max(H, 8) });
  await _page.setContent(html);
  fs.mkdirSync(path.dirname(out), { recursive: true });
  await _page.screenshot({ path: out, clip: { x: 0, y: 0, width: W, height: H } });
  return out;
}

module.exports = { ROOT, PPU, OUTLINE, SW, PAL, ERA, shade, mix, hexToRgb, rgbToHex, rng, n, attrs, paint, rect, circle, ellipse, line, poly, polyline, pathD, g, text, detail, wobble, blob, linearGradient, radialGradient, svg, open, close, render, contactSheet };
