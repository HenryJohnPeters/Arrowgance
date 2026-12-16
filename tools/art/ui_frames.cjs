// 9-slice frames for the ledger UI. Rule for every frame here: decoration lives in the corners
// (inside the stated border); the stretch bands only contain lines that run along the stretch
// axis, and the centre is flat. gen_ui.cjs verifies this pixel-by-pixel.
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { OUTLINE, shade, rect, pathD, circle, svg, n } = L;
const { T, P } = K;

/** Rounded-rect outline as a stroke only. */
const rr = (x, y, w, h, r, stroke, sw, extra = {}) => rect(x, y, w, h, { fill: 'none', stroke, strokeWidth: sw, ...extra }, r);

/** Parchment (or ink) panel, 96×96, border 32. */
function panel(dark) {
  const S = 96, base = dark ? T.ink : T.parch, edge = dark ? T.inkDeep : T.parchDark, rule = dark ? T.gold : T.inkLine, out = [];
  // Sheet thickness: a darker lip along the bottom, then the face.
  out.push(rect(2, 2, 92, 92, P(dark ? '#0f131c' : T.parchDeep, 3), 9));
  out.push(rect(3.5, 3.5, 89, 86, { fill: base }, 7.5));
  // Deckled edge: a darker band hugging the outline, nibbled only in the corners so it stretches cleanly.
  out.push(rr(6, 6, 84, 81, 5.5, edge, 5, { opacity: dark ? 0.9 : 0.75 }));
  const nib = (x, y, sx, sy) => pathD(`M${n(x)},${n(y + sy * 20)} q${n(sx * 4)},${n(-sy * 3)} ${n(sx * 3)},${n(-sy * 7)} q${n(-sx * 1)},${n(-sy * 5)} ${n(sx * 4)},${n(-sy * 6)} q${n(sx * 6)},${n(-sy * 2)} ${n(sx * 6)},${n(-sy * 4)} q${n(sx * 3)},${n(-sy * 3)} ${n(sx * 7)},${n(-sy * 3)} L${n(x)},${n(y)} Z`, { fill: edge, opacity: dark ? 0.9 : 0.75 });
  out.push(nib(8.5, 8.5, 1, 1), nib(87.5, 8.5, -1, 1), nib(8.5, 84.5, 1, -1), nib(87.5, 84.5, -1, -1));
  // Ink rule, inset, with ledger-style notched corners; a second hairline inside it.
  const a = 13, b = 83, by = 80, k = 9;
  const ruled = `M${a + k},${a} H${b - k} a${k},${k} 0 0 0 ${k},${k} V${by - k} a${k},${k} 0 0 0 ${-k},${k} H${a + k} a${k},${k} 0 0 0 ${-k},${-k} V${a + k} a${k},${k} 0 0 0 ${k},${-k} Z`;
  out.push(pathD(ruled, { fill: 'none', stroke: rule, strokeWidth: 2, opacity: dark ? 0.95 : 0.8 }));
  out.push(rr(a + 4.5, a + 4.5, b - a - 9, by - a - 9, 2, rule, 1, { opacity: dark ? 0.55 : 0.4 }));
  // Illuminator's flourishes: a pair of little scrolls leaving each corner stud along the rules (all inside the 32 px corner).
  const curl = 'M5.5,4.5 C9,6.5 13,6.8 16,5 C17.6,3.8 17,1.6 15.2,1.9 C14,2.2 14,3.6 15,3.9';
  const curlCol = dark ? T.gold : T.goldDark;
  for (const [x, y, sx, sy] of [[a + 1.5, a + 1.5, 1, 1], [b - 1.5, a + 1.5, -1, 1], [a + 1.5, by - 1.5, 1, -1], [b - 1.5, by - 1.5, -1, -1]]) {
    for (const flip of [false, true]) {
      const t = `translate(${x} ${y}) scale(${sx * 0.74} ${sy * 0.74})${flip ? ' matrix(0 1 1 0 0 0)' : ''}`;
      out.push(pathD(curl, { fill: 'none', stroke: curlCol, strokeWidth: 2.2, strokeLinecap: 'round', transform: t }));
    }
  }
  // Gold-leaf studs in the notches.
  for (const [x, y] of [[a + 1.5, a + 1.5], [b - 1.5, a + 1.5], [a + 1.5, by - 1.5], [b - 1.5, by - 1.5]]) {
    out.push(pathD(`M${x},${y - 5} L${x + 5},${y} L${x},${y + 5} L${x - 5},${y} Z`, P(T.gold, 1.6)));
    out.push(pathD(`M${x - 2.4},${y - 0.6} L${x},${y - 3}`, { stroke: T.goldLight, strokeWidth: 1.4, strokeLinecap: 'round', fill: 'none' }));
  }
  // One highlight along the top edge of the sheet.
  out.push(pathD('M12,5.6 H84', { stroke: '#fff', strokeWidth: 1.6, strokeLinecap: 'round', opacity: dark ? 0.14 : 0.5, fill: 'none' }));
  return svg(S, S, out);
}

/** Chunky button, 96×96, border 32: outline, face, top highlight, bottom shade lip, corner studs. */
function button(base, { stud = null, rule = null } = {}) {
  const S = 96, lip = shade(base, -0.42), lo = shade(base, -0.16), hiC = shade(base, 0.32), out = [];
  out.push(rect(2, 2, 92, 92, P(lip, 3), 15));                         // body = lip colour
  out.push(rect(3.5, 3.5, 89, 80, { fill: base }, 13.5));               // face, leaving a 9 px lip
  out.push(pathD("M3.5,72 H92.5 Q92.5,83.5 79,83.5 H17 Q3.5,83.5 3.5,72 Z", { fill: lo }));   // lower face shade (flat band)
  out.push(pathD('M16,84.2 H80', { stroke: shade(base, -0.55), strokeWidth: 1.6, strokeLinecap: 'round', opacity: 0.55, fill: 'none' }));
  out.push(pathD('M15,8.2 H81', { stroke: hiC, strokeWidth: 3.4, strokeLinecap: 'round', fill: 'none' }));   // top highlight
  out.push(pathD('M8.4,15 V22', { stroke: hiC, strokeWidth: 3, strokeLinecap: 'round', opacity: 0.8, fill: 'none' }));
  if (rule) out.push(rr(9.5, 12.5, 77, 64, 8, rule, 1.6, { opacity: 0.7 }));
  if (stud) for (const [x, y] of [[17, 20], [79, 20], [17, 70], [79, 70]]) {
    out.push(circle(x, y, 3.6, P(stud, 1.6)), circle(x - 1, y - 1.1, 1.1, { fill: '#fff', opacity: 0.7 }));
  }
  return svg(S, S, out);
}

/** Pill chip, 64×64, border 28. Pale so the runtime can tint it. Corner radii stop short of the stretch band. */
function chip() {
  const out = [];
  out.push(rect(2, 2, 60, 60, P('#b9ab8c', 3), 26));
  out.push(rect(3.5, 3.5, 57, 53, { fill: '#f8f1dc' }, 20.5));
  out.push(rect(7.5, 7.5, 49, 45, { fill: 'none', stroke: '#cdbf9c', strokeWidth: 1.5 }, 16.5));
  out.push(pathD('M20,6.6 H44', { stroke: '#fff', strokeWidth: 2, strokeLinecap: 'round', fill: 'none' }));
  return svg(64, 64, out);
}

/** Tooltip, 64×64, border 20: ink box with a gold hairline. */
function tooltip() {
  const out = [];
  out.push(rect(2, 2, 60, 60, P(T.inkDeep, 3), 9));
  out.push(rect(3.5, 3.5, 57, 54, { fill: T.ink }, 7.5));
  out.push(rect(7.5, 7.5, 49, 46, { fill: 'none', stroke: T.gold, strokeWidth: 1.5, opacity: 0.9 }, 4.5));
  for (const [x, y] of [[7.5, 7.5], [56.5, 7.5], [7.5, 53.5], [56.5, 53.5]]) out.push(circle(x, y, 2.6, P(T.gold, 1.2)));
  out.push(pathD('M14,5.4 H50', { stroke: '#fff', strokeWidth: 1.4, strokeLinecap: 'round', opacity: 0.16, fill: 'none' }));
  return svg(64, 64, out);
}

/** Meter trough, 64×32, border 14. */
function barBg() {
  const out = [], clip = '<clipPath id="bg"><rect x="3" y="3" width="58" height="26" rx="11"/></clipPath>';
  out.push(rect(1.5, 1.5, 61, 29, P(T.inkDeep, 3), 12.5));
  out.push(rect(3, 3, 58, 26, { fill: T.ink }, 11));
  out.push(L.g([rect(0, 0, 64, 7.5, { fill: '#0d1119' }), rect(0, 26.5, 64, 6, { fill: T.inkLight, opacity: 0.55 })], { 'clip-path': 'url(#bg)' }));   // inner top shadow, bottom catch-light
  return svg(64, 32, out, clip);
}
/** Meter fill, 64×32, border 14: near-white (tintable), inset 5 px so it sits inside bar_bg at the same rect. */
function barFill() {
  const out = [], clip = '<clipPath id="bf"><rect x="5" y="5.5" width="54" height="21" rx="8.5"/></clipPath>';
  out.push(L.g([rect(0, 0, 64, 32, { fill: '#fbf8ee' }), rect(0, 21.5, 64, 12, { fill: '#d6d0c0' }), rect(12, 8, 40, 2.6, { fill: '#fff' }, 1.3)], { 'clip-path': 'url(#bf)' }));
  return svg(64, 32, out, clip);
}

const FRAMES = {
  panel: { svg: () => panel(false), size: [96, 96], border: 32 },
  panel_dark: { svg: () => panel(true), size: [96, 96], border: 32 },
  button: { svg: () => button(T.leather, { stud: T.gold }), size: [96, 96], border: 32 },
  button_gold: { svg: () => button(T.gold, { rule: T.goldDeep }), size: [96, 96], border: 32 },
  button_red: { svg: () => button(T.wax, { rule: T.waxDark }), size: [96, 96], border: 32 },
  button_dark: { svg: () => button('#3a4358', { rule: T.gold }), size: [96, 96], border: 32 },
  chip: { svg: chip, size: [64, 64], border: 28 },
  bar_bg: { svg: barBg, size: [64, 32], border: 14 },
  bar_fill: { svg: barFill, size: [64, 32], border: 14 },
  tooltip: { svg: tooltip, size: [64, 64], border: 20 },
};
module.exports = { FRAMES };
