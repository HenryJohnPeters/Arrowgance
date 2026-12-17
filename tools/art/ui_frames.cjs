// 9-slice frames for the menus: dark glass surfaces, flat rounded buttons, hairline edges, no outlines.
// Every frame is drawn at 2× (192 px for a 96 px frame, border 64 for 32) and the runtime builds its
// sprite at twice the pixels per unit, so hairlines stay sharp on phone screens.
// Rule for every frame here: anything that varies lives in the corners or along the edge it runs
// beside; the stretch bands only vary across the axis they stretch along, and the centre is flat.
// gen_ui.cjs verifies this pixel-by-pixel.
const L = require('./lib.cjs');
const { svg, n } = L;

const X = 2;                                   // authoring scale

/** Rounded-rectangle path. */
const rr = (x, y, w, h, r) => `M${n(x + r)},${n(y)} H${n(x + w - r)} A${n(r)},${n(r)} 0 0 1 ${n(x + w)},${n(y + r)} V${n(y + h - r)} A${n(r)},${n(r)} 0 0 1 ${n(x + w - r)},${n(y + h)} H${n(x + r)} A${n(r)},${n(r)} 0 0 1 ${n(x)},${n(y + h - r)} V${n(y + r)} A${n(r)},${n(r)} 0 0 1 ${n(x + r)},${n(y)} Z`;

/**
 * A vertical gradient in canvas pixels whose middle third (the vertical stretch band) is constant:
 * top → [band] → bottom. Colours are [hex, opacity].
 */
function vgrad(id, S, b, top, mid, bottom) {
  const st = (o, [c, a]) => `<stop offset="${o}" stop-color="${c}" stop-opacity="${a}"/>`;
  return `<linearGradient id="${id}" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="${S}">${st(0, top)}${st(b / S, mid)}${st(1 - b / S, mid)}${st(1, bottom)}</linearGradient>`;
}

/**
 * A surface: rounded body (flat or gradient fill) and a hairline just inside its edge whose
 * brightness falls from the top edge to the bottom one, the way light catches a pane of glass.
 */
function surface({ S = 96 * X, b = 32 * X, r, fill, fillOpacity = 1, grad = null, line, lineW = 1.5 * X }) {
  const defs = [], out = [];
  if (grad) defs.push(vgrad('f', S, b, ...grad));
  out.push(`<path d="${rr(0, 0, S, S, r)}" fill="${grad ? 'url(#f)' : fill}" fill-opacity="${grad ? 1 : fillOpacity}"/>`);
  if (line) {
    defs.push(vgrad('l', S, b, ...line));
    const h = lineW / 2;
    out.push(`<path d="${rr(h, h, S - lineW, S - lineW, r - h)}" fill="none" stroke="url(#l)" stroke-width="${lineW}"/>`);
  }
  return svg(S, S, out, defs.join(''));
}

const W = c => ['#ffffff', c];                 // white at an opacity
const glassLine = (top, mid, bottom) => [W(top), W(mid), W(bottom)];

/** Raised panel: deep slate glass, 26 px corners. */
const panel = () => surface({ r: 26 * X, fill: '#141a26', fillOpacity: 0.94, line: glassLine(0.16, 0.08, 0.05) });
/** Inset panel: darker and more see-through; used inside panels and over gameplay. */
const panelDark = () => surface({ r: 22 * X, fill: '#06090f', fillOpacity: 0.7, line: glassLine(0.1, 0.07, 0.05) });
/** Secondary button: lifted slate. */
const buttonSlate = () => surface({ r: 20 * X, fill: '#2a3346', fillOpacity: 0.97, line: glassLine(0.24, 0.11, 0.07) });
/** Quiet button: a pane of smoked glass with a clear edge; reads as "off" or "not now". */
const buttonGlass = () => surface({ r: 20 * X, fill: '#0b0f17', fillOpacity: 0.55, line: glassLine(0.22, 0.14, 0.11) });
/** Solid colour button: a soft top-lit gradient, a bright top edge and a slightly darker bottom one. */
const buttonSolid = (top, mid, bottom, edge) => surface({ r: 20 * X, grad: [[top, 1], [mid, 1], [bottom, 1]], line: [W(0.5), W(0.12), [edge, 0.55]] });
const buttonGold = () => buttonSolid('#f6cf74', '#e8b54b', '#d9a23c', '#9c6c18');
const buttonRed = () => buttonSolid('#de6153', '#c9483b', '#b73d32', '#6e1a12');

/** Pill chip, 64 logical, border 28: plain white so the runtime can tint it any colour. */
const chip = () => svg(64 * X, 64 * X, `<path d="${rr(0, 0, 64 * X, 64 * X, 28 * X)}" fill="#ffffff"/>`);

/** Speech bubble, 64 logical, border 20: warm paper white with the faintest edge. */
const tooltip = () => surface({ S: 64 * X, b: 20 * X, r: 18 * X, fill: '#f7f3ec', line: [['#000000', 0.04], ['#000000', 0.08], ['#000000', 0.16]] });

/**
 * Keyline, 96 logical, border 32: one white hairline round a clear centre, tinted gold at runtime and
 * set a few pixels inside a panel. It turns the panel into a document (a contract, a charter, a
 * summons), which is what the game's dialogs are.
 */
function keyline() {
  const S = 96 * X, lw = 1.5 * X, h = lw / 2, r = 16 * X;
  return svg(S, S, `<path d="${rr(h, h, S - lw, S - lw, r - h)}" fill="none" stroke="#ffffff" stroke-width="${lw}"/>`);
}

/** Meter trough, 64×32 logical, border 14: a dark capsule with a faint edge. */
function barBg() {
  const w = 64 * X, h = 32 * X, r = 14 * X, lw = 1.5 * X;
  return svg(w, h, [`<path d="${rr(0, 0, w, h, r)}" fill="#04060a" fill-opacity="0.45"/>`,
    `<path d="${rr(lw / 2, lw / 2, w - lw, h - lw, r - lw / 2)}" fill="none" stroke="#ffffff" stroke-opacity="0.1" stroke-width="${lw}"/>`]);
}
/** Meter fill, 64×32 logical, border 14: a white capsule (tinted at runtime), slightly deeper along its bottom. */
function barFill() {
  const w = 64 * X, h = 32 * X, r = 14 * X;
  return svg(w, h, [`<clipPath id="c"><path d="${rr(0, 0, w, h, r)}"/></clipPath>`,
    `<g clip-path="url(#c)"><rect width="${w}" height="${h}" fill="#ffffff"/><rect y="${h - 7 * X}" width="${w}" height="${7 * X}" fill="#000000" fill-opacity="0.14"/></g>`]);
}

const FRAMES = {
  panel: { svg: panel, size: [192, 192], border: 64 },
  panel_dark: { svg: panelDark, size: [192, 192], border: 64 },
  button: { svg: buttonSlate, size: [192, 192], border: 64 },
  button_gold: { svg: buttonGold, size: [192, 192], border: 64 },
  button_red: { svg: buttonRed, size: [192, 192], border: 64 },
  button_dark: { svg: buttonGlass, size: [192, 192], border: 64 },
  chip: { svg: chip, size: [128, 128], border: 56 },
  bar_bg: { svg: barBg, size: [128, 64], border: 28 },
  bar_fill: { svg: barFill, size: [128, 64], border: 28 },
  tooltip: { svg: tooltip, size: [128, 128], border: 40 },
  keyline: { svg: keyline, size: [192, 192], border: 64 },
};
module.exports = { FRAMES, rr };
