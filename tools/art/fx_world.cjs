// Fx part 2: world effects — flame frames, clouds, portal swirl, and the tiling strips
// (laser tiles in y; rope / chain / water_top / lava_top tile in x).
const K = require('./fx_kit.cjs');
const U = require('./env_util.cjs');
const { L, OUTLINE, n, shade, circle, ellipse, rect, falloff, P, lined, fillOnly, stroke, poly } = K;

const W = '#ffffff';

// ---------------------------------------------------------------- flame: 3 frames of 64x96, base pivot (32,90)
function flameFrame(x0, f) {
  const k = [[0, 0, 0], [2, -7, 7], [-2, 7, -6]][f], sc = [[1, 1], [1.06, 0.9], [0.95, 0.96]][f];   // per-frame tongue offsets
  const bx = x0 + 32, by = 90;
  const outer = `M${bx - 24},${by - 6} Q${bx - 29},${by - 34} ${bx - 15 + k[0] * 2},${by - 52} Q${bx - 18 + k[1]},${by - 62} ${bx - 12 + k[1]},${by - 74} Q${bx - 4},${by - 60} ${bx - 1},${by - 56}` +
    ` Q${bx + 1 + k[0]},${by - 74} ${bx + 4 + k[0] * 3},${by - 86} Q${bx + 14},${by - 68} ${bx + 12},${by - 52} Q${bx + 18 + k[2]},${by - 60} ${bx + 19 + k[2]},${by - 66}` +
    ` Q${bx + 30},${by - 40} ${bx + 24},${by - 6} Q${bx},${by + 4} ${bx - 24},${by - 6}Z`;
  const mid = `M${bx - 15},${by - 6} Q${bx - 19},${by - 28} ${bx - 8},${by - 42} Q${bx - 6 + k[1]},${by - 50} ${bx - 4 + k[1]},${by - 56} Q${bx + 2},${by - 44} ${bx + 3 + k[0]},${by - 62}` +
    ` Q${bx + 12},${by - 46} ${bx + 10},${by - 38} Q${bx + 19},${by - 24} ${bx + 15},${by - 6} Q${bx},${by} ${bx - 15},${by - 6}Z`;
  const core = `M${bx - 8},${by - 6} Q${bx - 10},${by - 20} ${bx - 1 + k[0]},${by - 34} Q${bx + 10},${by - 20} ${bx + 8},${by - 6} Q${bx},${by - 2} ${bx - 8},${by - 6}Z`;
  return `<g transform="translate(${bx},${by}) scale(${sc[0]},${sc[1]}) translate(${-bx},${-by})">` + P(outer, lined('#ff7a1e', 2.5)) + P(mid, fillOnly('#ffb030')) + P(core, fillOnly('#fff2b0')) + P(`M${bx - 14},${by - 18} Q${bx - 18},${by - 34} ${bx - 10},${by - 44}`, stroke('#ffd070', 2, 0.8)) +
    circle(bx + 14 - k[0] * 3, by - 76 + k[2], 2.6, lined('#ffb030', 1.5)) + '</g>';
}
function flame() { return flameFrame(0, 0) + flameFrame(64, 1) + flameFrame(128, 2); }

// ---------------------------------------------------------------- clouds (no outline: background element)
function cloud(c, seed, lobes) {
  const shapeC = lobes.map(([x, y, r]) => circle(x, y, r, { fill: W })).join('') + rect(lobes[0][0], 118, lobes[lobes.length - 1][0] - lobes[0][0], 44, { fill: W, rx: 16 });
  const cl = c.clip(lobes.map(([x, y, r]) => circle(x, y, r, {})).join('') + rect(lobes[0][0], 118, lobes[lobes.length - 1][0] - lobes[0][0], 44, { rx: 16 }));
  const under = rect(0, 118, 512, 80, { fill: c.lin([[0, '#dfe5ec', 0], [0.4, '#dfe5ec', 1], [1, '#c9d2dc', 1]]) });
  const lit = lobes.map(([x, y, r]) => circle(x - r * 0.2, y - r * 0.25, r * 0.55, { fill: W })).join('');
  return `<g filter="${c.blur(1.4)}">${shapeC}<g clip-path="${cl}">${under}${lit}</g></g>`;
}
const cloud_1 = c => cloud(c, 'c1', [[70, 138, 40], [130, 112, 58], [210, 92, 72], [300, 100, 66], [376, 120, 52], [442, 140, 38]]);
const cloud_2 = c => cloud(c, 'c2', [[96, 132, 46], [168, 96, 66], [252, 68, 62], [330, 98, 60], [404, 130, 44]]);

// ---------------------------------------------------------------- portal swirl
function portal(c) {
  let arms = '';
  const N = 5;
  for (let i = 0; i < N; i++) {
    const a0 = i * Math.PI * 2 / N; let outer = [], inner = [];
    for (let t = 0; t <= 1.0001; t += 0.05) { const r = 10 + t * 104, a = a0 + t * 3.4, wd = 2 + 13 * Math.sin(Math.PI * Math.min(1, t * 1.15)); outer.push([128 + Math.cos(a) * (r + wd / 2), 128 + Math.sin(a) * (r + wd / 2)]); inner.unshift([128 + Math.cos(a - 0.08) * (r - wd / 2), 128 + Math.sin(a - 0.08) * (r - wd / 2)]); }
    arms += P(poly([...outer, ...inner]), fillOnly(W, 0.85 - i * 0.04));
  }
  return circle(128, 128, 124, { fill: c.rad(falloff(W, 1.6, 0, 12, 0.55)) }) + `<g filter="${c.blur(2.5)}">${arms}</g>` + `<g opacity="0.9">${arms}</g>` + circle(128, 128, 30, { fill: c.rad([[0, W, 1], [0.6, W, 0.8], [1, W, 0]]) });
}

// ---------------------------------------------------------------- tiling strips
function laser(c) {
  const g = c.lin([[0, W, 0], [0.22, W, 0.12], [0.36, W, 0.5], [0.44, W, 1], [0.56, W, 1], [0.64, W, 0.5], [0.78, W, 0.12], [1, W, 0]], 0, 0, 1, 0);
  const band = c.lin([[0, W, 0], [0.5, W, 0.35], [1, W, 0]], 0, 0, 0, 1);
  return rect(0, 0, 32, 32, { fill: g }) + rect(14, 0, 4, 32, { fill: W }) + rect(10, 0, 12, 32, { fill: band });
}
function rope(c) {
  const rp = '#c8a868', dk = shade(rp, -0.3), lt = shade(rp, 0.25);
  let s = rect(3, 0, 10, 64, { fill: rp });
  let st = '';
  for (let y = -16; y < 80; y += 8) st += P(poly([[3, y + 8], [13, y], [13, y + 4], [3, y + 12]]), fillOnly(dk, 0.55)) + P(`M3.5,${y + 7} L12.5,${y - 0.5}`, stroke(lt, 1.6, 0.9));
  s += `<g clip-path="${c.clip(rect(3, 0, 10, 64, {}))}">${st}</g>`;
  s += rect(1.5, 0, 2.5, 64, { fill: OUTLINE }) + rect(12, 0, 2.5, 64, { fill: OUTLINE });
  return s;
}
function chain(c) {
  const m = '#8a96a4', lt = '#c8d2dc', dk = '#4a5260';
  let s = '';
  for (const y of [0, 32, 64]) s += rect(5.5, y - 13, 5, 26, { fill: m, stroke: OUTLINE, strokeWidth: 2, rx: 2.5 }) + rect(7, y - 10, 1.5, 20, { fill: lt, opacity: 0.8 });
  for (const y of [16, 48]) s += ellipse(8, y, 5.2, 12, { fill: 'none', stroke: OUTLINE, strokeWidth: 6 }) + ellipse(8, y, 5.2, 12, { fill: 'none', stroke: m, strokeWidth: 3 }) +
    P(`M4.2,${y - 4} Q4.5,${y - 10} 8,${y - 11.5}`, stroke(lt, 1.3)) + P(`M11.8,${y + 4} Q11.5,${y + 10} 8,${y + 11.5}`, stroke(dk, 1.3));
  return s;
}
/** Periodic wave (period 256) for the surface strips. */
const wave = (x, base, seed) => base + 2.2 * Math.sin(2 * Math.PI * x / 64 + seed) + 1.1 * Math.sin(2 * Math.PI * x / 128 + seed * 2) + 0.6 * Math.sin(2 * Math.PI * x / 32 + seed * 3);
function wavePath(base, seed, bottom) { let d = `M-2,${bottom}`; for (let x = -2; x <= 258; x += 2) d += ` L${x},${n(wave(x, base, seed))}`; return d + ` L258,${bottom}Z`; }
function waveLine(base, seed, off = 0) { let d = ''; for (let x = -2; x <= 258; x += 2) d += `${d ? ' L' : 'M'}${x},${n(wave(x, base, seed) + off)}`; return d; }

function water_top(c) {
  const r = L.rng('fx-water');
  let s = P(wavePath(10, 0.4, 32), fillOnly(c.lin([[0, W, 0.75], [0.25, W, 0.45], [0.6, W, 0.16], [1, W, 0]], 0, 0, 0, 1)));
  s += P(waveLine(10, 0.4), stroke(W, 3.2)) + P(waveLine(10, 0.4, 5), stroke(W, 1.4, 0.45, { strokeDasharray: '18 14' }));
  let foam = '';
  for (let i = 0; i < 10; i++) { const x = r.range(0, 256), y = wave(x, 10, 0.4) + r.range(4, 13); foam += circle(x, y, r.range(1, 2.2), { fill: W, opacity: 0.75 }); }
  for (let i = 0; i < 4; i++) { const x = r.range(0, 256); foam += P(`M${n(x)},${n(wave(x, 10, 0.4) - 2.5)} L${n(x + 7)},${n(wave(x + 7, 10, 0.4) - 2.5)}`, stroke(W, 1.6, 0.9)); }
  return s + U.wrapEach(foam, 256);
}
function lava_top(c) {
  const r = L.rng('fx-lava');
  let s = P(wavePath(11, 1.3, 32), fillOnly(c.lin([[0, W, 1], [0.22, '#ffe9b0', 0.85], [0.6, '#ffd890', 0.35], [1, '#ffd890', 0]], 0, 0, 0, 1)));
  let crust = '';
  for (let i = 0; i < 6; i++) {
    const x = i * 256 / 6 + r.range(4, 22), w = r.range(16, 28), y = wave(x + w / 2, 11, 1.3) + 3.5;
    crust += P(`M${n(x)},${n(y)} Q${n(x + w * 0.2)},${n(y - 3)} ${n(x + w * 0.55)},${n(y - 2)} Q${n(x + w)},${n(y - 1)} ${n(x + w)},${n(y + 3)} Q${n(x + w * 0.6)},${n(y + 8)} ${n(x + w * 0.2)},${n(y + 6)} Q${n(x - 2)},${n(y + 4)} ${n(x)},${n(y)}Z`, lined('#5a2410', 1.6, { stroke: '#2a1008' })) +
      P(`M${n(x + w * 0.2)},${n(y + 2)} L${n(x + w * 0.4)},${n(y + 1)} L${n(x + w * 0.55)},${n(y + 3)} L${n(x + w * 0.8)},${n(y + 2)}`, stroke('#ffb040', 1.3));
  }
  let bub = '';
  for (let i = 0; i < 5; i++) { const x = r.range(0, 256), y = wave(x, 11, 1.3); bub += circle(x, y - r.range(1, 3), r.range(2.4, 4.2), { fill: '#fff4d0', stroke: '#c85010', strokeWidth: 1.4 }); }
  for (let i = 0; i < 3; i++) { const x = r.range(0, 256), y = wave(x, 11, 1.3) - r.range(5, 8); bub += circle(x, y, 1.4, { fill: '#fff4d0' }); }
  s += P(waveLine(11, 1.3), stroke('#fff8e0', 2.6)) + P(waveLine(11, 1.3, -1.4), stroke('#c85010', 1.2, 0.6));
  return s + U.wrapEach(crust + bub, 256);
}

module.exports = [
  { name: 'flame', w: 192, h: 96, draw: flame, kind: 'frames' },
  { name: 'cloud_1', w: 512, h: 192, draw: cloud_1, kind: 'cloud' },
  { name: 'cloud_2', w: 512, h: 192, draw: cloud_2, kind: 'cloud' },
  { name: 'portal', w: 256, h: 256, draw: portal, kind: 'glow' },
  { name: 'laser', w: 32, h: 32, draw: laser, kind: 'strip', tile: 'y' },
  // Ropes and chains are drawn upright, then turned to run along x: the runtime draws them with a
  // LineRenderer in Tile mode, which repeats the texture's U axis along the line.
  { name: 'rope', w: 64, h: 16, draw: c => `<g transform="translate(0,16) rotate(-90)">${rope(c)}</g>`, kind: 'strip', tile: 'x' },
  { name: 'chain', w: 64, h: 16, draw: c => `<g transform="translate(0,16) rotate(-90)">${chain(c)}</g>`, kind: 'strip', tile: 'x' },
  { name: 'water_top', w: 256, h: 32, draw: water_top, kind: 'strip', tile: 'x' },
  { name: 'lava_top', w: 256, h: 32, draw: lava_top, kind: 'strip', tile: 'x' },
];
