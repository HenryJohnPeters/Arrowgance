// Fx part 3: pickups and the objective marker. These are tokens, not particles: bright, full
// colour (pickups are not tinted) with the house outline so they read over any background.
const K = require('./fx_kit.cjs');
const { L, OUTLINE, n, shade, circle, ellipse, rect, falloff, P, lined, fillOnly, stroke, poly, starPath } = K;

const W = '#ffffff';

function pickup_focus(c) {
  const glass = '#cfeeff', sand = '#f0c040', wood = '#8a5a30', gold = '#e0b040';
  let s = circle(32, 32, 31.5, { fill: c.rad(falloff('#58b8ff', 1.4, 0.25, 10, 0.85)) });
  const bulbs = 'M20,14 L44,14 Q44,26 35,31 Q33,32 35,33 Q44,38 44,50 L20,50 Q20,38 29,33 Q31,32 29,31 Q20,26 20,14Z';
  s += P(bulbs, lined(glass, 2.5));
  s += `<g clip-path="${c.clip(P(bulbs, {}))}">${P('M24,22 L40,22 Q38,28 32,31 Q26,28 24,22Z', fillOnly(sand))}${P('M22,50 Q24,40 32,38 Q40,40 42,50Z', fillOnly(sand))}${rect(31, 30, 2, 10, { fill: sand })}${rect(34, 10, 12, 44, { fill: '#6aa8d8', opacity: 0.35 })}</g>`;
  s += P(bulbs, { fill: 'none', stroke: OUTLINE, strokeWidth: 2.5, strokeLinejoin: 'round' }) + P('M23,18 Q23,25 28,29', stroke(W, 2, 0.9));
  for (const [x1, x2] of [[17, 17], [47, 47]]) s += rect(x1 - 2.5, 12, 5, 40, lined(wood, 2));
  s += rect(12, 7, 40, 8, lined(gold, 2.5, { rx: 2 })) + rect(12, 49, 40, 8, lined(gold, 2.5, { rx: 2 })) + P('M15,9.5 L30,9.5', stroke(W, 1.6, 0.7));
  return s;
}
function pickup_coin(c) {
  const g = '#f2c23c', gd = '#c8901e', gl = '#ffe590';
  let s = circle(32, 33, 28, lined(gd, 3)) + circle(31, 31, 27, lined(g, 3)) + circle(31, 31, 20.5, { fill: 'none', stroke: gd, strokeWidth: 2 });
  s += `<g clip-path="${c.clip(circle(31, 31, 25.5, {}))}">${P('M48,12 L60,60 L10,60Z', fillOnly(gd, 0.35))}</g>`;
  const arrow = 'M19,43 L38,24 L34,22 L45,18 L41,29 L39,25 L20,44Z';
  s += P('M20,45 L39,26 L35,24 L46,20 L42,31 L40,27 L21,46Z', fillOnly(gd, 0.9)) + P(arrow, { fill: gl, stroke: '#a8701a', strokeWidth: 1.5, strokeLinejoin: 'round' });
  s += P('M21,40 L17,40 L19,44 M24,37 L20,37 L22,41', stroke('#a8701a', 1.6));
  s += P('M14,22 Q18,13 28,10', stroke(W, 3, 0.75)) + circle(45, 14, 1.8, { fill: W });
  return s;
}
function pickup_relic(c) {
  const gold = '#e0b040', gd = '#b8842a', pu = '#a050e0', pd = '#6a2aa8', pl = '#e0b8ff';
  let s = circle(32, 32, 31.5, { fill: c.rad(falloff('#c070ff', 1.4, 0.25, 10, 0.85)) });
  s += P('M32,2 L35,8 L32,12 L29,8Z', lined(gold, 2)) + rect(30.5, 10, 3, 6, { fill: gold, stroke: OUTLINE, strokeWidth: 1.5 });
  s += P('M14,58 L50,58 L46,52 L18,52Z', lined(gd, 2.5)) + P('M28,52 L30,44 L34,44 L36,52Z', lined(gold, 2));
  const frame = 'M32,14 Q48,16 50,32 Q48,46 32,48 Q16,46 14,32 Q16,16 32,14Z';
  s += P(frame, lined(gold, 2.5)) + P('M32,14 Q48,16 50,32 Q48,46 32,48 L32,44 Q44,42 45,32 Q44,20 32,18Z', fillOnly(gd, 0.6));
  for (const a of [0, 60, 120, 180, 240, 300]) { const t = a * Math.PI / 180; s += circle(32 + Math.cos(t) * 15.5, 31 + Math.sin(t) * 15.5, 1.6, { fill: '#fff4c0' }); }
  const gem = poly([[32, 20], [41, 27], [38, 40], [26, 40], [23, 27]]);
  s += P(gem, lined(pu, 2)) + P(poly([[32, 20], [41, 27], [32, 29]]), fillOnly(pl, 0.9)) + P(poly([[41, 27], [38, 40], [32, 29]]), fillOnly(pd, 0.8)) + P(poly([[38, 40], [26, 40], [32, 29]]), fillOnly(shade(pu, -0.15), 0.8));
  s += P('M23,27 L32,29 L41,27 M32,29 L26,40 M32,29 L38,40', stroke(pd, 1, 0.7)) + P('M26,27 L31,22', stroke(W, 1.8, 0.95));
  return s;
}
function pickup_boost(c) {
  const g = '#58d860', gd = '#2a9a3a', gl = '#b8ffb0';
  let s = circle(32, 32, 31.5, { fill: c.rad(falloff('#60ff70', 1.4, 0.25, 10, 0.7)) });
  const chev = x => `M${x},14 L${x + 14},14 L${x + 28},32 L${x + 14},50 L${x},50 L${x + 14},32Z`;
  for (const [x, op] of [[4, 0.7], [16, 0.85], [28, 1]]) s += `<g opacity="${op}">${P(chev(x), lined(g, 2.5))}${P(`M${x + 14},32 L${x + 28},32 L${x + 14},50 L${x},50Z`, fillOnly(gd, 0.55))}${P(`M${x + 3},16.5 L${x + 13},16.5 L${x + 22},28`, stroke(gl, 2, 0.9))}</g>`;
  return s;
}
function target_marker(c) {
  const d = 'M6,12 L22,12 L32,30 L42,12 L58,12 L32,56Z';
  return P(d, lined(W, 3.5)) + `<g clip-path="${c.clip(P(d, {}))}">${P('M32,30 L64,0 L64,64 L32,64Z', fillOnly('#d2d2d2', 0.9))}</g>` + P(d, { fill: 'none', stroke: OUTLINE, strokeWidth: 3.5, strokeLinejoin: 'round' }) + P('M10,15 L20,15 L28,29', stroke(W, 0)) ;
}

module.exports = [
  { name: 'pickup_focus', w: 64, h: 64, draw: pickup_focus, kind: 'token' },
  { name: 'pickup_coin', w: 64, h: 64, draw: pickup_coin, kind: 'token' },
  { name: 'pickup_relic', w: 64, h: 64, draw: pickup_relic, kind: 'token' },
  { name: 'pickup_boost', w: 64, h: 64, draw: pickup_boost, kind: 'token' },
  { name: 'target_marker', w: 64, h: 64, draw: target_marker, kind: 'token' },
];
