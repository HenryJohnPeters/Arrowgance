// Style exemplars: three props drawn the house way. Other generators should look like these.
//   node tools/art/gen_exemplar.cjs
const L = require('./lib.cjs');
const { PAL, OUTLINE, shade, paint, rect, circle, ellipse, line, poly, pathD, g, detail, svg, rng, wobble } = L;

/** Wooden crate, 1.0 x 1.0 m => 100 x 100 px. Canvas equals the collider; 2 px safe margin. */
function crate(w = 100, h = 100, seed = 'crate') {
  const r = rng(seed), m = 3, base = PAL.wood, dark = shade(base, -0.22), light = shade(base, 0.22);
  const out = [];
  out.push(rect(m, m, w - m * 2, h - m * 2, paint(base), 4));
  // Bottom/right shade block, top/left highlight: light comes from the top-left.
  out.push(rect(m + 3, h * 0.62, w - m * 2 - 6, h * 0.38 - m - 3, { fill: dark, opacity: 0.35 }, 3));
  // Planks.
  for (let i = 1; i < 4; i++) out.push(detail([[m + 4, m + i * (h - m * 2) / 4 + r.range(-1, 1)], [w - m - 4, m + i * (h - m * 2) / 4 + r.range(-1, 1)]], dark, 2));
  // Frame.
  const f = Math.min(w, h) * 0.13;
  out.push(rect(m, m, w - m * 2, f, paint(light), 3), rect(m, h - m - f, w - m * 2, f, paint(shade(base, -0.08)), 3));
  out.push(rect(m, m, f, h - m * 2, paint(light), 3), rect(w - m - f, m, f, h - m * 2, paint(shade(base, -0.08)), 3));
  // Cross brace and nails.
  out.push(line(m + f, m + f, w - m - f, h - m - f, { stroke: OUTLINE, strokeWidth: f * 0.9 + 4 }), line(m + f, m + f, w - m - f, h - m - f, { stroke: base, strokeWidth: f * 0.9 - 2 }));
  for (const [x, y] of [[m + f / 2, m + f / 2], [w - m - f / 2, m + f / 2], [m + f / 2, h - m - f / 2], [w - m - f / 2, h - m - f / 2]]) out.push(circle(x, y, 2.2, { fill: OUTLINE }));
  out.push(pathD(`M${m + 6},${m + 6} h${w * 0.3}`, { stroke: '#fff', strokeWidth: 2.5, strokeLinecap: 'round', opacity: 0.35, fill: 'none' }));
  return svg(w, h, out);
}

/** Barrel, 0.9 x 1.2 m => 90 x 120 px. */
function barrel(w = 90, h = 120, body = PAL.wood, hoop = PAL.iron, mark = null) {
  const m = 3, dark = shade(body, -0.25), out = [];
  const d = `M${w * 0.16},${m} Q${m - 6},${h / 2} ${w * 0.16},${h - m} L${w * 0.84},${h - m} Q${w - m + 6},${h / 2} ${w * 0.84},${m} Z`;
  out.push(pathD(d, paint(body)));
  out.push(pathD(`M${w * 0.58},${m + 2} Q${w - m + 2},${h / 2} ${w * 0.6},${h - m - 2} L${w * 0.82},${h - m - 2} Q${w - m + 3},${h / 2} ${w * 0.82},${m + 2} Z`, { fill: dark, opacity: 0.4 }));
  for (const fx of [0.33, 0.5, 0.67]) out.push(pathD(`M${w * fx},${m + 4} Q${w * (fx + (fx - 0.5) * 0.35)},${h / 2} ${w * fx},${h - m - 4}`, { stroke: dark, strokeWidth: 2, fill: 'none', strokeLinecap: 'round' }));
  for (const fy of [0.2, 0.8]) out.push(pathD(`M${w * 0.1},${h * fy - 5} Q${w / 2},${h * fy + (fy < 0.5 ? -3 : 3) - 5} ${w * 0.9},${h * fy - 5} L${w * 0.92},${h * fy + 5} Q${w / 2},${h * fy + (fy < 0.5 ? -3 : 3) + 5} ${w * 0.08},${h * fy + 5} Z`, paint(hoop)));
  out.push(pathD(`M${w * 0.24},${m + 8} Q${w * 0.13},${h / 2} ${w * 0.24},${h - m - 8}`, { stroke: '#fff', strokeWidth: 3, fill: 'none', strokeLinecap: 'round', opacity: 0.3 }));
  if (mark) out.push(mark(w, h));
  return svg(w, h, out);
}

async function main() {
  const files = [];
  files.push({ file: await L.render(crate(), 'Props/crate.png'), label: 'crate 1.0x1.0' });
  files.push({ file: await L.render(barrel(), 'Props/barrel.png'), label: 'barrel 0.9x1.2' });
  const skull = (w, h) => g([circle(w / 2, h * 0.47, 11, paint(PAL.bone, { strokeWidth: 2.5 })), rect(w / 2 - 6, h * 0.53, 12, 8, paint(PAL.bone, { strokeWidth: 2.5 }), 2), circle(w / 2 - 4, h * 0.46, 2.6, { fill: OUTLINE }), circle(w / 2 + 4, h * 0.46, 2.6, { fill: OUTLINE })]);
  files.push({ file: await L.render(barrel(90, 110, '#5a3d2a', PAL.brass, skull), 'Props/powder_keg.png'), label: 'powder_keg 0.9x1.1' });
  await L.contactSheet(files, process.argv[2] || '/tmp/exemplar.png', 220, 3);
  await L.close();
}
main();
