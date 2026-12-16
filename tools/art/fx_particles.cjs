// Fx part 1: particles, flashes, weather and screen overlays. White/neutral so the runtime can
// tint them; soft alpha edges; nothing touches the canvas border unless it is meant to tile.
const K = require('./fx_kit.cjs');
const { L, OUTLINE, n, circle, ellipse, rect, falloff, P, lined, fillOnly, stroke, poly, starPath } = K;

const W = '#ffffff';

function dot(c) { return circle(32, 32, 31, { fill: c.rad([[0, W, 1], [0.5, W, 1], [0.66, W, 0.85], [0.8, W, 0.45], [0.92, W, 0.12], [1, W, 0]]) }); }
function spark(c) {
  const lens = 'M2,8 Q20,1.5 52,4.5 Q62,6.5 62,8 Q62,9.5 52,11.5 Q20,14.5 2,8Z';
  return `<g filter="${c.blur(1.3)}">${P(lens, fillOnly(W, 0.75))}</g>` + P('M8,8 Q24,5 50,6.6 Q57,7.4 58,8 Q57,8.6 50,9.4 Q24,11 8,8Z', fillOnly(W));
}
function smoke(c) {
  const cs = [[64, 70, 38], [40, 78, 26], [88, 80, 26], [52, 50, 26], [80, 48, 28], [64, 36, 22]];
  const body = cs.map(([x, y, r]) => circle(x, y, r, { fill: W })).join('');
  const shadeC = cs.map(([x, y, r]) => circle(x + r * 0.22, y + r * 0.3, r * 0.8, { fill: '#cfd3d8' })).join('');
  const clipId = c.clip(cs.map(([x, y, r]) => circle(x, y, r, {})).join(''));
  return `<g filter="${c.blur(3.2)}">${body}<g clip-path="${clipId}" opacity="0.9">${shadeC}${cs.map(([x, y, r]) => circle(x - r * 0.12, y - r * 0.16, r * 0.82, { fill: W })).join('')}</g></g>`;
}
function splinter(c) {
  const d = poly([[2, 9], [12, 5.5], [24, 6.5], [33, 3.5], [46, 2.5], [38, 8], [45, 11], [30, 11], [20, 13.5], [8, 12.5]]);
  return P(d, lined('#f6f1e8', 2)) + P('M6,11 L22,11.5 L38,9 L44,10.5 L30,10.8 L20,12.6 L8,12Z', fillOnly('#c9bda8', 0.8)) + P('M8,9 L30,8 M16,7.5 L26,7.3', stroke('#b8aa94', 1.2)) + P('M10,7 L22,7.4', stroke(W, 1.2, 0.9));
}
function shard(c) {
  const d = poly([[6, 34], [19, 4], [35, 27], [24, 36]]);
  return P(d, lined('#f4fbff', 2, { fillOpacity: 0.9 })) + P(poly([[19, 4], [35, 27], [24, 36], [20, 20]]), fillOnly('#c6d4dc', 0.75)) + P('M10,30 L19,9', stroke(W, 2.5)) + P('M20,20 L24,35', stroke('#a8b8c4', 1.2));
}
function chunk(c) {
  const d = poly([[4, 24], [10, 9], [24, 4], [36, 14], [35, 30], [20, 36], [9, 33]]);
  return P(d, lined('#eeeeee', 2)) + P(poly([[24, 4], [36, 14], [35, 30], [20, 36], [22, 20]]), fillOnly('#b9b9b9', 0.8)) + P('M22,20 L24,5 M22,20 L9,24', stroke('#a0a0a0', 1.4)) + P('M8,20 L12,11 L20,7', stroke(W, 2, 0.9));
}
function leafP(c) {
  const d = 'M5,27 Q4,10 26,5 Q28,4 27,7 Q24,26 7,28 Q5,28.5 5,27Z';
  return P('M5,27 L2,30', stroke(OUTLINE, 3.5)) + P('M5,27 L2.5,29.5', stroke('#e8ecdf', 1.6)) + P(d, lined('#f2f6ea', 2)) + P('M8,26 Q24,22 26,7 Q27,24 8,27Z', fillOnly('#c8d0b8', 0.9)) + P('M6,26 Q14,16 25,7', stroke('#a8b098', 1.4)) + P('M11,20 L9,15 M15,16 L14,11 M13,21 L18,22 M17,17 L22,18', stroke('#a8b098', 1.1));
}
function feather(c) {
  const vane = 'M6,11 Q14,3 30,3.5 Q42,4 46,9 Q40,11.5 30,12 L36,15 Q24,17.5 12,15 Q7,14 6,11Z';
  return P(vane, lined('#f8f8f6', 2)) + P('M8,12.5 Q20,11.5 30,11 L36,15 Q24,17.5 12,15Z', fillOnly('#cfcfcf', 0.85)) +
    P('M2,13 Q20,10 45,8.5', stroke(OUTLINE, 3.2)) + P('M2.5,13 Q20,10 44.5,8.6', stroke('#e8e4dc', 1.5)) + P('M14,7 L18,10 M22,5.5 L26,9.6 M30,5 L34,9.2 M16,13 L20,10.8 M24,14 L28,10.6', stroke('#bdbdbd', 1));
}
function ember(c) { return circle(12, 12, 11.5, { fill: c.rad(falloff(W, 1.8, 0.18, 10)) }) + circle(12, 12, 3.2, { fill: W }); }
function star(c) {
  const d = starPath(32, 34, 29, 13);
  return P(d, lined(W, 3)) + `<g clip-path="${c.clip(P(d, {}))}">${P(poly([[64, 18], [64, 64], [14, 64]]), fillOnly('#d4d4d4', 0.9))}</g>` + P(d, { fill: 'none', stroke: OUTLINE, strokeWidth: 3, strokeLinejoin: 'round' }) +
    P('M24,30 L29.5,17', stroke(W, 0)) + circle(27, 29, 2.6, { fill: '#ffffff' });
}
function ring(c) {
  return circle(128, 128, 112, { fill: c.rad([[0, W, 0], [0.6, W, 0], [0.86, W, 0.12], [0.97, W, 0.3], [1, W, 0]], 0.5, 0.5, 0.5) }) +
    `<g filter="${c.blur(2.4)}">${circle(128, 128, 112, { fill: 'none', stroke: W, strokeWidth: 9 })}</g>` + circle(128, 128, 112, { fill: 'none', stroke: W, strokeWidth: 4 });
}
function glow(c) { return circle(128, 128, 127.5, { fill: c.rad(falloff(W, 2.2, 0, 16)) }); }
function rain(c) { return `<g filter="${c.blur(0.5)}">${rect(2.6, 3, 2.8, 58, { fill: c.lin([[0, W, 0], [0.6, W, 0.55], [1, W, 1]]), rx: 1.4 })}</g>`; }
function snow(c) { return circle(8, 8, 7.5, { fill: c.rad([[0, W, 1], [0.45, W, 1], [0.7, W, 0.6], [1, W, 0]]) }); }
function ash(c) {
  return `<g filter="${c.blur(0.45)}">${P(poly([[3, 7], [7, 3], [12, 4], [13, 9], [9, 13], [4, 11]]), fillOnly('#f0eeec'))}${P(poly([[12, 4], [13, 9], [9, 13], [8, 8]]), fillOnly('#c4c0bc'))}</g>`;
}
function vignette(c) { return rect(0, 0, 512, 512, { fill: c.rad([[0, '#000', 0], [0.5, '#000', 0], [0.66, '#000', 0.18], [0.8, '#000', 0.5], [0.92, '#000', 0.82], [1, '#000', 1]], 0.5, 0.5, 0.7072) }); }
function trail(c) {
  const g = c.lin([[0, W, 0], [0.06, W, 1], [0.7, W, 0.85], [1, W, 0]], 0, 0, 1, 0);
  return `<g filter="${c.blur(1.6)}">${rect(2, 4, 124, 8, { fill: g, rx: 4 })}</g>` + rect(4, 7, 116, 2, { fill: c.lin([[0, W, 0], [0.08, W, 1], [0.6, W, 0.8], [1, W, 0]], 0, 0, 1, 0), rx: 1 });
}
function bolt(c) {
  const r = L.rng('fx-bolt'), pts = [[1, 16]];
  for (let i = 1; i < 9; i++) pts.push([i * 14 + r.range(-3, 3), 16 + (i % 2 ? -1 : 1) * r.range(4, 9)]);
  pts.push([127, 16]);
  const d = 'M' + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L');
  const br = `M${n(pts[4][0])},${n(pts[4][1])} L${n(pts[4][0] + 10)},${n(pts[4][1] - 8)} L${n(pts[4][0] + 22)},${n(pts[4][1] - 6)}`;
  return `<g filter="${c.blur(2.2)}">${P(d, stroke(W, 7, 0.65))}${P(br, stroke(W, 4, 0.5))}</g>` + P(d, stroke(W, 3)) + P(br, stroke(W, 1.6, 0.9));
}
function frost(c) {
  let s = circle(64, 64, 60, { fill: c.rad(falloff('#d8f4ff', 2, 0, 10, 0.6)) });
  const spike = (a, len, wd, col) => { const t = a * Math.PI / 180, ux = Math.cos(t), uy = Math.sin(t), px = -uy, py = ux; const b = [64 + ux * 10, 64 + uy * 10], tip = [64 + ux * len, 64 + uy * len], m = [64 + ux * len * 0.55, 64 + uy * len * 0.55];
    return P(poly([b, [m[0] + px * wd, m[1] + py * wd], tip, [m[0] - px * wd, m[1] - py * wd]]), lined(col, 2, { stroke: '#3a6a8a' })) + P(poly([b, [m[0] - px * wd, m[1] - py * wd], tip]), fillOnly('#9cc8e4', 0.6)) + P(`M${n(b[0] + px * 2)},${n(b[1] + py * 2)} L${n(m[0] + px * wd * 0.4)},${n(m[1] + py * wd * 0.4)}`, stroke(W, 1.6, 0.9)); };
  for (let i = 0; i < 8; i++) s += spike(i * 45 + 22.5, 38, 5, '#e2f4ff');
  for (let i = 0; i < 6; i++) s += spike(i * 60 - 90, 58, 8, '#f4fbff');
  s += P(starPath(64, 64, 14, 6, 6, -90), lined('#ffffff', 2, { stroke: '#3a6a8a' }));
  return s;
}
function white() { return rect(0, 0, 4, 4, { fill: W }); }

module.exports = [
  { name: 'dot', w: 64, h: 64, draw: dot, kind: 'particle' },
  { name: 'spark', w: 64, h: 16, draw: spark, kind: 'particle' },
  { name: 'smoke', w: 128, h: 128, draw: smoke, kind: 'particle' },
  { name: 'splinter', w: 48, h: 16, draw: splinter, kind: 'particle' },
  { name: 'shard', w: 40, h: 40, draw: shard, kind: 'particle' },
  { name: 'chunk', w: 40, h: 40, draw: chunk, kind: 'particle' },
  { name: 'leaf', w: 32, h: 32, draw: leafP, kind: 'particle' },
  { name: 'feather', w: 48, h: 20, draw: feather, kind: 'particle' },
  { name: 'ember', w: 24, h: 24, draw: ember, kind: 'particle' },
  { name: 'star', w: 64, h: 64, draw: star, kind: 'particle' },
  { name: 'ring', w: 256, h: 256, draw: ring, kind: 'glow' },
  { name: 'glow', w: 256, h: 256, draw: glow, kind: 'glow' },
  { name: 'rain', w: 8, h: 64, draw: rain, kind: 'particle' },
  { name: 'snow', w: 16, h: 16, draw: snow, kind: 'particle' },
  { name: 'ash', w: 16, h: 16, draw: ash, kind: 'particle' },
  { name: 'vignette', w: 512, h: 512, draw: vignette, kind: 'overlay' },
  { name: 'trail', w: 128, h: 16, draw: trail, kind: 'glow' },
  { name: 'bolt', w: 128, h: 32, draw: bolt, kind: 'glow' },
  { name: 'frost', w: 128, h: 128, draw: frost, kind: 'particle' },
  { name: 'white', w: 4, h: 4, draw: white, kind: 'solid' },
];
