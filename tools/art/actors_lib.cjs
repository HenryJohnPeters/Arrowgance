// Shared helpers for the character/gear/wildlife generators (gen_actors.cjs and actors_*.cjs).
// Builds on lib.cjs: path-data builders, the automatic "one shade shape low/right" painter, sheet
// cells with clipping, and PNG size checks. See docs/ART_PIPELINE.md for the layouts.
const fs = require('node:fs');
const L = require('./lib.cjs');
const { OUTLINE, shade, n } = L;

let _id = 0;
const uid = () => 'k' + (_id++);
const resetIds = () => { _id = 0; };

// ---------------------------------------------------------------- path data builders
const P = {
  ell: (cx, cy, rx, ry = rx) => `M${n(cx - rx)},${n(cy)}a${n(rx)},${n(ry)} 0 1,0 ${n(rx * 2)},0a${n(rx)},${n(ry)} 0 1,0 ${n(-rx * 2)},0Z`,
  rr: (x, y, w, h, r = 0) => {
    r = Math.max(0, Math.min(r, w / 2, h / 2));
    if (!r) return `M${n(x)},${n(y)}h${n(w)}v${n(h)}h${n(-w)}Z`;
    return `M${n(x + r)},${n(y)}h${n(w - 2 * r)}a${n(r)},${n(r)} 0 0 1 ${n(r)},${n(r)}v${n(h - 2 * r)}a${n(r)},${n(r)} 0 0 1 ${n(-r)},${n(r)}h${n(-(w - 2 * r))}a${n(r)},${n(r)} 0 0 1 ${n(-r)},${n(-r)}v${n(-(h - 2 * r))}a${n(r)},${n(r)} 0 0 1 ${n(r)},${n(-r)}Z`;
  },
  poly: pts => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join('L') + 'Z',
  open: pts => 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join('L'),
  /** Capsule / taper between two circles (any direction). */
  cap: (x1, y1, x2, y2, r1, r2 = r1) => {
    const dx = x2 - x1, dy = y2 - y1, len = Math.hypot(dx, dy) || 1, ux = dx / len, uy = dy / len, nx = -uy, ny = ux;
    // For a downward capsule (u = 0,1) the normal points left; arcs sweep "decreasing angle".
    return `M${n(x1 - nx * r1)},${n(y1 - ny * r1)}L${n(x2 - nx * r2)},${n(y2 - ny * r2)}A${n(r2)},${n(r2)} 0 0 1 ${n(x2 + nx * r2)},${n(y2 + ny * r2)}L${n(x1 + nx * r1)},${n(y1 + ny * r1)}A${n(r1)},${n(r1)} 0 0 1 ${n(x1 - nx * r1)},${n(y1 - ny * r1)}Z`;
  },
  /** Part of an ellipse above the horizontal line y = yCut (a dome / skull cap). */
  dome: (cx, cy, rx, ry, yCut) => {
    const t = Math.max(-1, Math.min(1, (yCut - cy) / ry)), hw = rx * Math.sqrt(1 - t * t), large = yCut > cy ? 1 : 0;
    return `M${n(cx - hw)},${n(yCut)}A${n(rx)},${n(ry)} 0 ${large} 1 ${n(cx + hw)},${n(yCut)}Z`;
  },
  blob: L.blob,
  /** Smooth open curve through points (Catmull-Rom). */
  curve: pts => {
    let d = `M${n(pts[0][0])},${n(pts[0][1])}`;
    for (let i = 0; i < pts.length - 1; i++) {
      const p0 = pts[Math.max(0, i - 1)], p1 = pts[i], p2 = pts[i + 1], p3 = pts[Math.min(pts.length - 1, i + 2)];
      d += `C${n(p1[0] + (p2[0] - p0[0]) / 6)},${n(p1[1] + (p2[1] - p0[1]) / 6)} ${n(p2[0] - (p3[0] - p1[0]) / 6)},${n(p2[1] - (p3[1] - p1[1]) / 6)} ${n(p2[0])},${n(p2[1])}`;
    }
    return d;
  },
};

// ---------------------------------------------------------------- painters
const SHADE_COL = '#1d0f1c';
/**
 * The house look in one call: outlined flat fill, optional `inner` markup clipped inside the shape
 * (stripes, plates, belts), then one darker crescent low/right (light comes from the top-left).
 * o: { sw, dx, dy, op (shade opacity, 0 = none), inner, hi (highlight markup, clipped), stroke }
 */
function S(d, fill, o = {}) {
  const sw = o.sw ?? 3, dx = o.dx ?? 4, dy = o.dy ?? 4, op = o.op ?? 0.24, stroke = o.stroke || OUTLINE;
  const st = `stroke="${stroke}" stroke-width="${sw}" stroke-linejoin="round" stroke-linecap="round"`;
  if (!op && !o.inner && !o.hi) return `<path d="${d}" fill="${fill}" ${st}/>`;
  const c = uid(), m = uid();
  let s = `<clipPath id="${c}"><path d="${d}"/></clipPath>`;
  s += `<path d="${d}" fill="${fill}" ${st}/>`;
  s += `<g clip-path="url(#${c})">${o.inner || ''}`;
  if (op) s += `<mask id="${m}" maskUnits="userSpaceOnUse" x="-600" y="-600" width="1400" height="1400"><rect x="-600" y="-600" width="1400" height="1400" fill="#fff"/><path d="${d}" transform="translate(${-dx},${-dy})" fill="#000"/></mask><rect x="-600" y="-600" width="1400" height="1400" fill="${SHADE_COL}" opacity="${op}" mask="url(#${m})"/>`;
  s += `${o.hi || ''}</g>`;
  s += `<path d="${d}" fill="none" ${st}/>`;
  return s;
}
/** Unlined fill. */
const F = (d, fill, op) => `<path d="${d}" fill="${fill}"${op !== undefined ? ` opacity="${op}"` : ''}/>`;
/** Detail stroke (no fill). */
const D = (d, col = OUTLINE, w = 2, op) => `<path d="${d}" fill="none" stroke="${col}" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"${op !== undefined ? ` opacity="${op}"` : ''}/>`;
/** Soft white highlight stroke. */
const HL = (d, w = 2.5, op = 0.38) => D(d, '#fff', w, op);
const dot = (x, y, r, col = OUTLINE, op) => `<circle cx="${n(x)}" cy="${n(y)}" r="${n(r)}" fill="${col}"${op !== undefined ? ` opacity="${op}"` : ''}/>`;
const G = (inner, tf) => `<g${tf ? ` transform="${tf}"` : ''}>${Array.isArray(inner) ? inner.join('') : inner}</g>`;
const rot = (inner, deg, cx = 0, cy = 0) => G(inner, `rotate(${n(deg)} ${n(cx)} ${n(cy)})`);
const tr = (inner, x, y) => G(inner, `translate(${n(x)} ${n(y)})`);
const glow = (x, y, r, col, op = 0.55) => { const id = uid(); return `<radialGradient id="${id}"><stop offset="0" stop-color="${col}" stop-opacity="${op}"/><stop offset="1" stop-color="${col}" stop-opacity="0"/></radialGradient><circle cx="${n(x)}" cy="${n(y)}" r="${n(r)}" fill="url(#${id})"/>`; };

/** A sheet cell: content is drawn with its origin at the anchor (ax, ay) and clipped to the cell. */
function cell(x, y, w, h, ax, ay, content) {
  const c = uid();
  return `<clipPath id="${c}"><rect x="${x}" y="${y}" width="${w}" height="${h}"/></clipPath><g clip-path="url(#${c})"><g transform="translate(${x + ax} ${y + ay})">${Array.isArray(content) ? content.join('') : (content || '')}</g></g>`;
}

function pngSize(file) { const b = fs.readFileSync(file); return [b.readUInt32BE(16), b.readUInt32BE(20)]; }

module.exports = { P, S, F, D, HL, dot, G, rot, tr, glow, cell, uid, resetIds, pngSize, SHADE_COL };
