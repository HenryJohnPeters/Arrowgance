// Shared helpers for the environment generators (gen_backgrounds / gen_tiles / gen_decor).
// Kept out of lib.cjs on purpose: lib.cjs is the cross-team contract, this file is ours.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const { n, pathD, rect, rng } = L;

const SCRATCH = process.env.ART_ENV_SCRATCH || '/tmp/claude-0/s/546216622752/scratchpad/art_env';

/** Reads width/height straight out of a PNG's IHDR chunk. */
function pngSize(file) { const b = fs.readFileSync(file); return [b.readUInt32BE(16), b.readUInt32BE(20)]; }
function assertSize(file, w, h) {
  const [pw, ph] = pngSize(file);
  if (pw !== w || ph !== h) throw new Error(`${path.basename(file)}: expected ${w}x${h}, got ${pw}x${ph}`);
  return file;
}
const dataUri = file => 'data:image/png;base64,' + fs.readFileSync(file).toString('base64');
const kb = file => Math.round(fs.statSync(file).size / 1024);

// Unlined shape shorthands (backgrounds and tiles have no outlines).
const P = (d, fill, o = {}) => pathD(d, { fill, ...o });
const R = (x, y, w, h, fill, o = {}, rx = 0) => rect(x, y, w, h, { fill, ...o }, rx);
const S = (d, stroke, w = 2, o = {}) => pathD(d, { fill: 'none', stroke, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', ...o });
/** Places local-space markup (origin = base centre, y up is negative) at x,y. */
const T = (x, y, inner, s = 1, flip = false, rot = 0) => `<g transform="translate(${n(x)},${n(y)})${rot ? ` rotate(${n(rot)})` : ''} scale(${n(flip ? -s : s)},${n(s)})">${inner}</g>`;
const pts2d = pts => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z';

/** Repeats markup at -w, 0, +w (and optionally the same in y) so anything crossing an edge wraps. */
function wrapX(inner, w) { return `<g id="wx">${inner}</g><use href="#wx" x="${-w}"/><use href="#wx" x="${w}"/>`; }
function wrapXY(inner, w, h) {
  let s = `<g id="wxy">${inner}</g>`;
  for (const dx of [-w, 0, w]) for (const dy of [-h, 0, h]) if (dx || dy) s += `<use href="#wxy" x="${dx}" y="${dy}"/>`;
  return s;
}

/** Preview: tile an image cols x rows at scale, on a neutral backdrop, to check seams. */
function tilePreviewSvg(file, cols, rows, scale = 1, bg = '#6d7a86') {
  const [w, h] = pngSize(file), tw = w * scale, th = h * scale;
  let s = `<rect width="${tw * cols}" height="${th * rows}" fill="${bg}"/>`;
  for (let i = 0; i < cols; i++) for (let j = 0; j < rows; j++) s += `<image href="${dataUri(file)}" x="${i * tw}" y="${j * th}" width="${tw}" height="${th}"/>`;
  return L.svg(tw * cols, th * rows, s);
}

module.exports = { SCRATCH, pngSize, assertSize, dataUri, kb, P, R, S, T, pts2d, wrapX, wrapXY, tilePreviewSvg, rng };

// ---------------------------------------------------------------- seam check
// Compares the wrap-around pixel step (last column -> first column) with ordinary neighbouring
// column steps. A seamless image has a wrap step no worse than its typical interior steps.
let _b = null, _pg = null;
async function seamOpen() { if (!_b) { _b = await require('playwright').chromium.launch(); _pg = await _b.newPage(); } return _pg; }
async function seamClose() { if (_b) { await _b.close(); _b = null; _pg = null; } }
async function seamScore(file, vertical = false) {
  const pg = await seamOpen();
  return pg.evaluate(async ({ uri, vertical }) => {
    const img = new Image(); img.src = uri; await img.decode();
    const c = document.createElement('canvas'); c.width = img.width; c.height = img.height;
    const ctx = c.getContext('2d'); ctx.drawImage(img, 0, 0);
    const d = ctx.getImageData(0, 0, c.width, c.height).data, w = c.width, h = c.height;
    const px = (x, y) => { const i = (y * w + x) * 4, a = d[i + 3] / 255; return [d[i] * a, d[i + 1] * a, d[i + 2] * a, d[i + 3]]; };
    const step = (a, b) => { let s = 0; const N = vertical ? w : h; for (let k = 0; k < N; k++) { const p = vertical ? px(k, a) : px(a, k), q = vertical ? px(k, b) : px(b, k); s += Math.abs(p[0] - q[0]) + Math.abs(p[1] - q[1]) + Math.abs(p[2] - q[2]) + Math.abs(p[3] - q[3]); } return s / N; };
    const M = vertical ? h : w; let worst = 0, sum = 0, cnt = 0;
    for (let a = 0; a < M - 1; a++) { const v = step(a, a + 1); worst = Math.max(worst, v); sum += v; cnt++; }
    return { seam: step(M - 1, 0), typical: sum / cnt, worst };
  }, { uri: dataUri(file), vertical });
}
Object.assign(module.exports, { seamScore, seamClose });

// ---------------------------------------------------------------- PNG re-encode
// Chromium writes screenshots with a fast, loose deflate. Re-filtering each row adaptively and
// deflating at level 9 is lossless and typically takes 30-50% off flat-colour art.
const zlib = require('node:zlib');
const CRC_T = (() => { const t = new Uint32Array(256); for (let i = 0; i < 256; i++) { let c = i; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; t[i] = c >>> 0; } return t; })();
function crc32(buf) { let c = 0xffffffff; for (let i = 0; i < buf.length; i++) c = CRC_T[(c ^ buf[i]) & 255] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; }
function chunk(type, data) { const len = Buffer.alloc(4); len.writeUInt32BE(data.length); const td = Buffer.concat([Buffer.from(type, 'ascii'), data]); const crc = Buffer.alloc(4); crc.writeUInt32BE(crc32(td)); return Buffer.concat([len, td, crc]); }
function optimisePng(file) {
  const b = fs.readFileSync(file); let p = 8, ihdr = null; const idat = [];
  while (p < b.length) { const len = b.readUInt32BE(p), type = b.toString('ascii', p + 4, p + 8), data = b.subarray(p + 8, p + 8 + len); if (type === 'IHDR') ihdr = Buffer.from(data); else if (type === 'IDAT') idat.push(data); p += 12 + len; }
  const w = ihdr.readUInt32BE(0), h = ihdr.readUInt32BE(4), depth = ihdr[8], ct = ihdr[9];
  if (depth !== 8 || (ct !== 6 && ct !== 2) || ihdr[12] !== 0) return file;   // only plain 8-bit RGB(A)
  const bpp = ct === 6 ? 4 : 3, stride = w * bpp, raw = zlib.inflateSync(Buffer.concat(idat)), px = Buffer.alloc(h * stride);
  const paeth = (a, bb, c) => { const q = a + bb - c, pa = Math.abs(q - a), pb = Math.abs(q - bb), pc = Math.abs(q - c); return pa <= pb && pa <= pc ? a : pb <= pc ? bb : c; };
  for (let y = 0; y < h; y++) {            // unfilter
    const f = raw[y * (stride + 1)], src = y * (stride + 1) + 1, dst = y * stride;
    for (let x = 0; x < stride; x++) {
      const a = x >= bpp ? px[dst + x - bpp] : 0, up = y ? px[dst + x - stride] : 0, c = x >= bpp && y ? px[dst + x - stride - bpp] : 0, v = raw[src + x];
      px[dst + x] = (f === 0 ? v : f === 1 ? v + a : f === 2 ? v + up : f === 3 ? v + ((a + up) >> 1) : v + paeth(a, up, c)) & 255;
    }
  }
  const out = Buffer.alloc(h * (stride + 1)), cand = [0, 1, 2, 3, 4].map(() => Buffer.alloc(stride));
  for (let y = 0; y < h; y++) {            // adaptive re-filter (minimum sum of absolute residuals)
    const row = y * stride; let best = 0, bestSum = Infinity;
    for (let f = 0; f < 5; f++) {
      let sum = 0; const cb = cand[f];
      for (let x = 0; x < stride; x++) {
        const a = x >= bpp ? px[row + x - bpp] : 0, up = y ? px[row + x - stride] : 0, c = x >= bpp && y ? px[row + x - stride - bpp] : 0, v = px[row + x];
        const r = (f === 0 ? v : f === 1 ? v - a : f === 2 ? v - up : f === 3 ? v - ((a + up) >> 1) : v - paeth(a, up, c)) & 255;
        cb[x] = r; sum += r < 128 ? r : 256 - r;
      }
      if (sum < bestSum) { bestSum = sum; best = f; }
    }
    out[y * (stride + 1)] = best; cand[best].copy(out, y * (stride + 1) + 1);
  }
  const png = Buffer.concat([b.subarray(0, 8), chunk('IHDR', ihdr), chunk('IDAT', zlib.deflateSync(out, { level: 9 })), chunk('IEND', Buffer.alloc(0))]);
  if (png.length < b.length) fs.writeFileSync(file, png);
  return file;
}
Object.assign(module.exports, { optimisePng });

// ---------------------------------------------------------------- z-order-safe wrapping
/** Splits markup into its top-level sibling elements. */
function splitTop(s) {
  const out = [], re = /<(\/?)[a-zA-Z]+[^>]*?(\/?)>/g; let depth = 0, start = 0, m;
  while ((m = re.exec(s))) {
    if (m[1]) depth--; else if (!m[2]) { depth++; continue; }
    if (depth === 0) { out.push(s.slice(start, re.lastIndex)); start = re.lastIndex; }
  }
  return out;
}
/** Repeats every top-level element at the given offsets right beside itself (keeps z-order across seams). */
function wrapEach(s, w, h = 0) {
  const offs = []; for (const dx of [-w, 0, w]) for (const dy of (h ? [-h, 0, h] : [0])) if (dx || dy) offs.push([dx, dy]);
  return splitTop(s).map(e => e + offs.map(([dx, dy]) => `<g transform="translate(${dx},${dy})">${e}</g>`).join('')).join('');
}
Object.assign(module.exports, { splitTop, wrapEach });
