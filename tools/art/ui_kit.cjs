// Shared kit for the UI and FX generators: the ledger theme colours, a few drawing helpers that sit
// on top of lib.cjs, a tiny PNG reader for self-checks, and HTML preview-sheet helpers.
// (lib.cjs is shared with the other artists and is not modified; extras live here.)
const fs = require('node:fs');
const path = require('node:path');
const zlib = require('node:zlib');
const L = require('./lib.cjs');
const { OUTLINE, shade, n, pathD, g, circle, poly } = L;

const SHEETS = '/tmp/claude-0/s/546216622752/scratchpad/art_ui';

// ---------------------------------------------------------------- theme: illuminated contract ledger
const T = {
  parch: '#ecdcb0', parchLight: '#f7edcf', parchDark: '#d3ba84', parchDeep: '#b0935c',
  ink: '#232b3c', inkDeep: '#161c29', inkLight: '#3c4862', inkLine: '#3a2c20',
  gold: '#dba93a', goldLight: '#f6da7c', goldDark: '#a87a26', goldDeep: '#7c5718',
  wax: '#b8281f', waxDark: '#7e1913', waxLight: '#e05a46',
  leather: '#8f5d36', leatherDark: '#653d20', leatherLight: '#b88250',
  steel: '#aebccb', steelDark: '#75869a', steelLight: '#dde6ee',
  wood: '#a8733c', woodDark: '#7d5228',
  green: '#6c9a3e', greenDark: '#48702a', greenLight: '#a6cf62',
  blue: '#3f7fc4', blueLight: '#8fd0f4', blueDark: '#28508a',
  purple: '#7a44a8', purpleLight: '#b78ae0', purpleDark: '#4c2670',
  bone: '#efe6cc', white: '#fffdf4',
};

// ---------------------------------------------------------------- drawing helpers
/** House paint with a custom outline weight. */
const P = (fill, sw = 3, o = {}) => L.paint(fill, { strokeWidth: sw, ...o });
/** A stroked path with the house outline around it (two passes). d is path data. */
function oline(d, colour, w, ow = 3, o = {}) {
  const base = { fill: 'none', strokeLinecap: 'round', strokeLinejoin: 'round', ...o };
  return pathD(d, { ...base, stroke: OUTLINE, strokeWidth: w + ow * 2 }) + pathD(d, { ...base, stroke: colour, strokeWidth: w });
}
/** Unlined soft highlight stroke. */
const hi = (d, w = 3, op = 0.45, col = '#fff') => pathD(d, { fill: 'none', stroke: col, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: op });
/** Unlined flat shape (shade blocks, glints). */
const flat = (d, fill, op = 1) => pathD(d, { fill, opacity: op === 1 ? undefined : op });
const pts2d = (pts, close = true) => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + (close ? 'Z' : '');
/** Points of a star: k tips, outer radius R, inner radius r, rotated so a tip points up. */
function starPts(cx, cy, R, r, k = 5, rot = -Math.PI / 2) {
  const out = [];
  for (let i = 0; i < k * 2; i++) { const a = rot + i * Math.PI / k, q = i % 2 ? r : R; out.push([cx + Math.cos(a) * q, cy + Math.sin(a) * q]); }
  return out;
}
/** Rounded-corner closed path through polygon points (corner radius rad). */
function roundPoly(pts, rad) {
  const N = pts.length; let d = '';
  for (let i = 0; i < N; i++) {
    const p0 = pts[(i - 1 + N) % N], p1 = pts[i], p2 = pts[(i + 1) % N];
    const v0 = [p0[0] - p1[0], p0[1] - p1[1]], v2 = [p2[0] - p1[0], p2[1] - p1[1]];
    const l0 = Math.hypot(...v0), l2 = Math.hypot(...v2), r = Math.min(rad, l0 / 2, l2 / 2);
    const a = [p1[0] + v0[0] / l0 * r, p1[1] + v0[1] / l0 * r], b = [p1[0] + v2[0] / l2 * r, p1[1] + v2[1] / l2 * r];
    d += `${i ? 'L' : 'M'}${n(a[0])},${n(a[1])} Q${n(p1[0])},${n(p1[1])} ${n(b[0])},${n(b[1])} `;
  }
  return d + 'Z';
}
/** Gear outline path: teeth count k, outer radius R, root radius r. */
function gearPath(cx, cy, R, r, k = 8, toothFrac = 0.5) {
  const step = Math.PI * 2 / k, half = step * toothFrac / 2, pts = [];
  for (let i = 0; i < k; i++) {
    const a = i * step - Math.PI / 2;
    pts.push([cx + Math.cos(a - half * 1.25) * r, cy + Math.sin(a - half * 1.25) * r]);
    pts.push([cx + Math.cos(a - half * 0.8) * R, cy + Math.sin(a - half * 0.8) * R]);
    pts.push([cx + Math.cos(a + half * 0.8) * R, cy + Math.sin(a + half * 0.8) * R]);
    pts.push([cx + Math.cos(a + half * 1.25) * r, cy + Math.sin(a + half * 1.25) * r]);
  }
  return pts2d(pts);
}
/** Transform wrapper. */
const tf = (inner, t) => g(inner, { transform: t });
const rot = (inner, deg, cx, cy) => tf(inner, `rotate(${n(deg)} ${n(cx)} ${n(cy)})`);

/**
 * Hourglass drawn in a box centred on (cx,cy), total width w, height h. Frame colour `frame`,
 * sand colour `sand`. sw = outline weight. Used by icons, pickups, the narrator portrait and the app icon.
 */
function hourglass(cx, cy, w, h, { frame = T.gold, glass = T.parchLight, sand = T.blue, sw = 3, top = 0.45, bottom = 0.7 } = {}) {
  const x0 = cx - w / 2, x1 = cx + w / 2, y0 = cy - h / 2, y1 = cy + h / 2, cap = h * 0.13, neck = w * 0.07;
  const gx0 = x0 + w * 0.13, gx1 = x1 - w * 0.13, gy0 = y0 + cap, gy1 = y1 - cap;
  const bulb = `M${n(gx0)},${n(gy0)} L${n(gx1)},${n(gy0)} C${n(gx1)},${n(cy - h * 0.2)} ${n(cx + neck)},${n(cy - h * 0.06)} ${n(cx + neck)},${n(cy)} C${n(cx + neck)},${n(cy + h * 0.06)} ${n(gx1)},${n(cy + h * 0.2)} ${n(gx1)},${n(gy1)} L${n(gx0)},${n(gy1)} C${n(gx0)},${n(cy + h * 0.2)} ${n(cx - neck)},${n(cy + h * 0.06)} ${n(cx - neck)},${n(cy)} C${n(cx - neck)},${n(cy - h * 0.06)} ${n(gx0)},${n(cy - h * 0.2)} ${n(gx0)},${n(gy0)} Z`;
  const id = 'hg' + Math.round(cx * 7 + cy * 13 + w * 3 + h);
  const out = [];
  out.push(pathD(bulb, P(glass, sw)));
  // Sand: a little left in the top bulb, a heap in the bottom, both clipped to the glass.
  const sandTopY = gy0 + (cy - gy0) * (1 - top), heapY = gy1 - (gy1 - cy) * bottom;
  out.push(`<clipPath id="${id}"><path d="${bulb}"/></clipPath>`);
  out.push(g([
    L.rect(x0, sandTopY, w, cy - sandTopY, { fill: sand }),
    pathD(`M${n(gx0 - 2)},${n(gy1 + 2)} L${n(gx0 - 2)},${n(gy1 - (gy1 - heapY) * 0.45)} Q${n(cx)},${n(heapY - (gy1 - heapY) * 0.5)} ${n(gx1 + 2)},${n(gy1 - (gy1 - heapY) * 0.45)} L${n(gx1 + 2)},${n(gy1 + 2)} Z`, { fill: sand }),
    L.rect(cx - Math.max(1, neck * 0.5), cy, Math.max(2, neck), gy1 - cy, { fill: sand }),
    pathD(`M${n(cx + w * 0.12)},${n(gy0)} L${n(gx1 + 2)},${n(gy0)} L${n(gx1 + 2)},${n(gy1)} L${n(cx + w * 0.16)},${n(gy1)} C${n(cx + w * 0.3)},${n(cy + h * 0.16)} ${n(cx + neck + 1)},${n(cy + h * 0.05)} ${n(cx + neck * 0.4)},${n(cy)} C${n(cx + neck + 1)},${n(cy - h * 0.05)} ${n(cx + w * 0.3)},${n(cy - h * 0.16)} ${n(cx + w * 0.12)},${n(gy0)} Z`, { fill: '#3a2c20', opacity: 0.16 }),
  ], { 'clip-path': `url(#${id})` }));
  out.push(pathD(bulb, { fill: 'none', stroke: OUTLINE, strokeWidth: sw, strokeLinejoin: 'round' }));
  out.push(hi(`M${n(gx0 + w * 0.1)},${n(gy0 + h * 0.07)} Q${n(gx0 + w * 0.1)},${n(cy - h * 0.2)} ${n(cx - w * 0.12)},${n(cy - h * 0.11)}`, Math.max(1.5, w * 0.05), 0.75));
  const r = Math.min(cap * 0.45, 6);
  out.push(L.rect(x0, y0, w, cap, P(frame, sw), r), L.rect(x0, y1 - cap, w, cap, P(shade(frame, -0.12), sw), r));
  out.push(hi(`M${n(x0 + w * 0.14)},${n(y0 + cap * 0.38)} H${n(x0 + w * 0.5)}`, Math.max(1.5, cap * 0.22), 0.5));
  return out.join('');
}

/**
 * A complete arrow along a straight line from the nock (x1,y1) to the tip (x2,y2).
 * head: (len, tipX, tipY, angleDeg) => svg drawn in a frame where the tip is at (0,0) pointing +x.
 */
function arrow(x1, y1, x2, y2, { shaftW = 4, shaft = T.wood, fletch = T.wax, sw = 3, headLen = 22, headW = 16, headFill = T.steel, fletchLen = 20, fletchW = 9, head = null } = {}) {
  const ang = Math.atan2(y2 - y1, x2 - x1) * 180 / Math.PI, len = Math.hypot(x2 - x1, y2 - y1);
  const out = [];
  // drawn in a local frame: nock at (0,0), tip at (len,0)
  out.push(oline(`M2,0 H${n(len - headLen * 0.7)}`, shaft, shaftW, sw, { strokeLinecap: 'butt' }));
  const f = (s) => pathD(`M${n(fletchLen * 0.12)},0 L0,${n(s * fletchW)} L${n(fletchLen * 0.72)},${n(s * fletchW)} L${n(fletchLen)},0 Z`, P(s < 0 ? fletch : shade(fletch, -0.18), sw));
  out.push(f(-1), f(1));
  out.push(L.line(fletchLen * 0.3, 0, fletchLen * 0.95, 0, { strokeWidth: Math.max(1.5, sw * 0.6) }));
  if (head) out.push(tf(head(), `translate(${n(len)} 0)`));
  else {
    out.push(pathD(`M0,0 L${n(-headLen)},${n(-headW / 2)} L${n(-headLen * 0.72)},0 L${n(-headLen)},${n(headW / 2)} Z`, { ...P(headFill, sw), transform: `translate(${n(len)} 0)` }));
    out.push(pathD(`M${n(-headLen * 0.2)},0 L${n(-headLen * 0.9)},${n(headW * 0.36)} L${n(-headLen * 0.72)},0 Z`, { fill: shade(headFill, -0.3), opacity: 0.6, transform: `translate(${n(len)} 0)` }));
  }
  return tf(out, `translate(${n(x1)} ${n(y1)}) rotate(${n(ang)})`);
}

// ---------------------------------------------------------------- PNG reading (for self-checks)
/** Decodes an 8-bit RGB/RGBA non-interlaced PNG. Returns {w,h,ch,data,px(x,y)->[r,g,b,a]}. */
function readPng(file) {
  const buf = fs.readFileSync(file);
  let off = 8, w = 0, h = 0, depth = 0, ctype = 0; const idat = [];
  while (off < buf.length) {
    const len = buf.readUInt32BE(off), type = buf.toString('latin1', off + 4, off + 8), body = buf.subarray(off + 8, off + 8 + len);
    if (type === 'IHDR') { w = body.readUInt32BE(0); h = body.readUInt32BE(4); depth = body[8]; ctype = body[9]; if (body[12]) throw new Error('interlaced png'); }
    else if (type === 'IDAT') idat.push(body);
    off += 12 + len;
  }
  if (depth !== 8 || (ctype !== 6 && ctype !== 2)) throw new Error(`unsupported png ${depth}/${ctype}: ${file}`);
  const ch = ctype === 6 ? 4 : 3, raw = zlib.inflateSync(Buffer.concat(idat)), stride = w * ch, data = Buffer.alloc(stride * h);
  for (let y = 0; y < h; y++) {
    const f = raw[y * (stride + 1)], src = y * (stride + 1) + 1, dst = y * stride;
    for (let i = 0; i < stride; i++) {
      const a = i >= ch ? data[dst + i - ch] : 0, b = y ? data[dst - stride + i] : 0, c = (i >= ch && y) ? data[dst - stride + i - ch] : 0;
      let v = raw[src + i];
      if (f === 1) v += a; else if (f === 2) v += b; else if (f === 3) v += (a + b) >> 1;
      else if (f === 4) { const p = a + b - c, pa = Math.abs(p - a), pb = Math.abs(p - b), pc = Math.abs(p - c); v += (pa <= pb && pa <= pc) ? a : (pb <= pc ? b : c); }
      data[dst + i] = v & 255;
    }
  }
  const px = (x, y) => { const i = (y * w + x) * ch; return [data[i], data[i + 1], data[i + 2], ch === 4 ? data[i + 3] : 255]; };
  return { w, h, ch, data, px };
}
function pngSize(file) { const b = fs.readFileSync(file); return [b.readUInt32BE(16), b.readUInt32BE(20)]; }

/** 9-slice safety: the stretch bands must not vary along the axis they stretch in. Returns worst channel delta. */
function sliceDelta(file, border) {
  const p = readPng(file); let worst = 0;
  const d = (a, b) => Math.max(Math.abs(a[0] - b[0]), Math.abs(a[1] - b[1]), Math.abs(a[2] - b[2]), Math.abs(a[3] - b[3]));
  for (let y = 0; y < p.h; y++) { const ref = p.px(border, y); for (let x = border; x < p.w - border; x++) worst = Math.max(worst, d(ref, p.px(x, y))); }
  for (let x = 0; x < p.w; x++) { const ref = p.px(x, border); for (let y = border; y < p.h - border; y++) worst = Math.max(worst, d(ref, p.px(x, y))); }
  return worst;
}
/** Seam check for a strip that tiles along `axis`: wrap-around step vs the largest interior step (mean abs diff, premultiplied). */
function seamRatio(file, axis) {
  const p = readPng(file), len = axis === 'x' ? p.w : p.h, span = axis === 'x' ? p.h : p.w;
  const at = (i, j) => { const q = axis === 'x' ? p.px(i, j) : p.px(j, i), a = q[3] / 255; return [q[0] * a, q[1] * a, q[2] * a, q[3]]; };
  const step = (i0, i1) => { let s = 0; for (let j = 0; j < span; j++) { const a = at(i0, j), b = at(i1, j); s += Math.abs(a[0] - b[0]) + Math.abs(a[1] - b[1]) + Math.abs(a[2] - b[2]) + Math.abs(a[3] - b[3]); } return s / span / 4; };
  let inner = 0; for (let i = 0; i < len - 1; i++) inner = Math.max(inner, step(i, i + 1));
  return { seam: step(len - 1, 0), inner };
}
function alphaStats(file) {
  const p = readPng(file); let min = 255, max = 0;
  if (p.ch === 3) return { min: 255, max: 255, p };
  for (let i = 3; i < p.data.length; i += 4) { const a = p.data[i]; if (a < min) min = a; if (a > max) max = a; }
  return { min, max, p };
}

// ---------------------------------------------------------------- preview sheets
const dataUri = file => 'data:image/png;base64,' + fs.readFileSync(path.isAbsolute(file) ? file : path.join(L.ROOT, file)).toString('base64');
/** Screenshot arbitrary HTML (through lib.render's page) by wrapping it in an SVG foreignObject. */
async function htmlShot(html, w, h, out) {
  fs.mkdirSync(path.dirname(out), { recursive: true });
  return L.render(`<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}"><foreignObject x="0" y="0" width="${w}" height="${h}"><div style="width:${w}px;height:${h}px;font:11px sans-serif;color:#fff;overflow:hidden">${html}</div></foreignObject></svg>`, out);
}
/**
 * A div showing `file` stretched to w×h the way a 9-slice renderer would. `border` is the drawn border
 * width; `slice` the border in image pixels (larger for frames drawn at 2×).
 */
const nineSlice = (file, border, w, h, extra = '', slice = border) => `<div style="box-sizing:border-box;width:${w}px;height:${h}px;border:${border}px solid transparent;border-image:url(${dataUri(file)}) ${slice} fill stretch;${extra}"></div>`;

/** Runs the spec table against the files on disk. Returns printable lines and a failure count. */
function checkSpec(folder, spec) {
  const dir = path.join(L.ROOT, folder), lines = []; let bad = 0;
  for (const [name, [w, h]] of Object.entries(spec)) {
    const f = path.join(dir, name + '.png');
    if (!fs.existsSync(f)) { lines.push(`MISSING  ${folder}/${name}.png (want ${w}x${h})`); bad++; continue; }
    const [pw, ph] = pngSize(f);
    if (pw !== w || ph !== h) { lines.push(`BAD SIZE ${folder}/${name}.png is ${pw}x${ph}, want ${w}x${h}`); bad++; }
  }
  const extra = fs.readdirSync(dir).filter(f => f.endsWith('.png') && !(f.slice(0, -4) in spec));
  for (const e of extra) { lines.push(`EXTRA    ${folder}/${e} is not in the spec`); bad++; }
  lines.push(`${folder}: ${Object.keys(spec).length - lines.filter(l => /^(MISSING|BAD)/.test(l)).length}/${Object.keys(spec).length} spec files present at the right size, ${extra.length} unexpected`);
  return { lines, bad };
}

module.exports = { SHEETS, T, P, oline, hi, flat, pts2d, starPts, roundPoly, gearPath, tf, rot, hourglass, arrow, readPng, pngSize, sliceDelta, seamRatio, alphaStats, dataUri, htmlShot, nineSlice, checkSpec };
