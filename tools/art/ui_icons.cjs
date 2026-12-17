// Illustrated UI icons, 96×96: the item art (arrow types, upgrade tracks, the relic, the warranty and
// the focus hourglass). Light fills, a 4 px warm-black outline so they hold at 40 px, one shade
// low/right and one highlight top/left, like the rest of the game's art. The interface glyphs
// (buttons, places, contract types, the Crown, coin and stars) are flat and live in ui_glyphs.cjs;
// both sets are merged into ICONS below.
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { OUTLINE, shade, rect, circle, ellipse, line, poly, pathD, g, svg, n } = L;
const { T, P, oline, hi, flat, pts2d, starPts, roundPoly, gearPath, tf, rot, hourglass, arrow } = K;

const O = 4;                                   // icon outline weight
const Pi = (fill, o = {}) => P(fill, O, o);
const GLYPH_LO = '#cfbd92';
let _id = 0;

/** Outlined shape with a crescent of shade low/right (the base fill is clipped, offset up/left). */
function shaded(d, fill, { dx = 5, dy = 5, sw = O, lo = null, extra = '' } = {}) {
  const id = 'c' + (++_id);
  return `<clipPath id="${id}"><path d="${d}" clip-rule="evenodd"/></clipPath>` +
    pathD(d, { fill: lo || shade(fill, -0.24), fillRule: 'evenodd' }) +
    g(pathD(d, { fill, fillRule: 'evenodd', transform: `translate(${-dx} ${-dy})` }) + extra, { 'clip-path': `url(#${id})` }) +
    pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: sw, strokeLinejoin: 'round', strokeLinecap: 'round' });
}
const circ = (cx, cy, r) => `M${n(cx - r)},${n(cy)} a${n(r)},${n(r)} 0 1 0 ${n(r * 2)},0 a${n(r)},${n(r)} 0 1 0 ${n(-r * 2)},0 Z`;
const ell = (cx, cy, rx, ry) => `M${n(cx - rx)},${n(cy)} a${n(rx)},${n(ry)} 0 1 0 ${n(rx * 2)},0 a${n(rx)},${n(ry)} 0 1 0 ${n(-rx * 2)},0 Z`;
const rrect = (x, y, w, h, r) => `M${n(x + r)},${n(y)} H${n(x + w - r)} Q${n(x + w)},${n(y)} ${n(x + w)},${n(y + r)} V${n(y + h - r)} Q${n(x + w)},${n(y + h)} ${n(x + w - r)},${n(y + h)} H${n(x + r)} Q${n(x)},${n(y + h)} ${n(x)},${n(y + h - r)} V${n(y + r)} Q${n(x)},${n(y)} ${n(x + r)},${n(y)} Z`;
const pol = (cx, cy, r, deg) => [cx + Math.cos(deg * Math.PI / 180) * r, cy + Math.sin(deg * Math.PI / 180) * r];
/** Thick circular arrow: arc from a0 to a1 (degrees, clockwise if a1>a0) with a head at a1. */
function curvedArrow(cx, cy, r, a0, a1, w, fill, head = 15) {
  const dir = a1 > a0 ? 1 : -1, [x0, y0] = pol(cx, cy, r, a0), ah = a1 - dir * (head / r) * 57.3 * 0.55, [x1, y1] = pol(cx, cy, r, ah);
  const large = Math.abs(ah - a0) > 180 ? 1 : 0, arc = `M${n(x0)},${n(y0)} A${r},${r} 0 ${large} ${dir > 0 ? 1 : 0} ${n(x1)},${n(y1)}`;
  const tip = pol(cx, cy, r, a1 + dir * 6), b1 = pol(cx, cy, r + head, ah), b2 = pol(cx, cy, r - head, ah), hd = pts2d([tip, b1, b2]);
  const st = { fill: 'none', strokeLinecap: 'round' };
  return pathD(arc, { ...st, stroke: OUTLINE, strokeWidth: w + O * 2 }) + pathD(hd, { fill: OUTLINE, stroke: OUTLINE, strokeWidth: O * 2, strokeLinejoin: 'round' }) +
    pathD(arc, { ...st, stroke: fill, strokeWidth: w }) + pathD(hd, { fill, stroke: fill, strokeWidth: 1, strokeLinejoin: 'round' });
}
const spark4 = (cx, cy, R, fill = T.goldLight, sw = 2.5) => pathD(pts2d(starPts(cx, cy, R, R * 0.36, 4)), P(fill, sw));

// ---------------------------------------------------------------- shared objects
function quiver(scale = 1, arrows = 3) {
  const out = [], xs = arrows === 3 ? [36, 48, 60] : [32, 40, 48, 56, 64], cols = [T.wax, T.parchLight, T.wax, T.parchLight, T.wax];
  xs.forEach((x, i) => {
    const top = 12 + (i % 2) * 6 + (arrows === 5 && i === 2 ? -4 : 0);
    out.push(oline(`M${x},${top + 6} V46`, T.wood, 3, 2.5, { strokeLinecap: 'butt' }));
    out.push(pathD(`M${x},${top} l7,7 v13 l-7,-6 l-7,6 v-13 Z`, P(cols[i], 3)));
  });
  const body = 'M27,40 H69 L62,84 Q61,90 55,90 H41 Q35,90 34,84 Z';
  out.push(shaded(body, T.leather, { dx: 7, dy: 2 }));
  out.push(pathD('M25,36 H71 Q74,36 73.500,40 L72,48 H24 L22.500,40 Q22,36 25,36 Z', Pi(T.gold)));
  out.push(hi('M30,41 H44', 2.5, 0.6), hi('M35,56 L38,80', 3, 0.3));
  out.push(pathD('M36,66 H61', { stroke: T.leatherDark, strokeWidth: 3, strokeLinecap: 'round', fill: 'none' }));
  return tf(out, `rotate(18 48 52) translate(${n(48 * (1 - scale))} ${n(52 * (1 - scale))}) scale(${scale})`);
}
// ---------------------------------------------------------------- arrow-type heads (local frame: tip at 0,0, pointing +x)
const HEADS = {
  standard: () => pathD('M2,0 L-24,-11 L-36,0 L-24,11 Z', Pi(T.steel)) + flat('M-2,0 L-24,9 L-33,0 Z', T.steelDark, 0.7) + hi('M-22,-6.500 L-8,-1.500', 2.5, 0.8),
  fire: () => {
    // the flame stays upright on screen (the arrow frame is rotated -45°)
    const fl = 'M0,-30 C4,-18 20,-10 18,8 C17,20 8,26 0,26 C-10,26 -19,19 -18,7 C-17.500,0 -13,-4 -11,-10 C-8,-6 -6,-4 -4,-4 C-7,-14 -4,-22 0,-30 Z';
    const core = 'M1,-6 C4,2 10,6 9,13 C8.500,19 4,21.500 0,21.500 C-5,21.500 -9,18 -8.500,12.500 C-8,8 -5,6 -3.500,2 C-1,4 0,2 1,-6 Z';
    return pathD('M4,0 L-14,-7 L-14,7 Z', Pi(T.steelDark)) + tf(pathD(fl, Pi(L.PAL.fire)) + flat('M6,-12 C16,-4 18,6 16,12 C14,20 8,24 2,25 C12,16 12,2 6,-12 Z', L.PAL.ember, 0.55) + pathD(core, { fill: L.PAL.fireCore }), 'translate(-20 0) rotate(45) scale(0.92) translate(0 -1)');
  },
  split: () => {
    const out = [], col = '#a9d651';
    const prong = a => tf(oline('M-38,0 H-18', T.wood, 4.5, 3.5, { strokeLinecap: 'butt' }) + pathD('M3,0 L-22,-12.500 L-16,0 L-22,12.500 Z', Pi(col)) + flat('M-2,0 L-19,9 L-14.500,0 Z', T.greenDark, 0.55), `translate(-38 0) rotate(${a}) translate(38 0)`);
    out.push(prong(-42), prong(42), prong(0));
    out.push(circle(-38, 0, 6, Pi(T.gold, { strokeWidth: 3 })));
    return out.join('');
  },
  pierce: () => pathD('M4,0 L-40,-7.500 L-46,0 L-40,7.500 Z', Pi('#d5deee')) + flat('M0,0 L-40,6 L-44,0 Z', T.steelDark, 0.6) + hi('M-36,-3.500 L-10,-0.500', 2, 0.9) +
    rect(-58, -9.500, 13, 19, Pi(L.PAL.iron), 3) + hi('M-55,-5.500 H-49', 2, 0.35),
  explosive: () => {
    const out = [];
    out.push(oline('M-6,4 C2,2 4,10 8,9', T.parchDark, 3, 2.5));
    out.push(rect(-46, -11.500, 42, 23, Pi(L.PAL.red), 4));
    out.push(flat('M-44,3 H-6 V7.500 Q-6,9.500 -8,9.500 H-42 Q-44,9.500 -44,7.500 Z', T.waxDark, 0.6));
    out.push(line(-36, -10, -36, 10, { stroke: T.waxDark, strokeWidth: 3 }), line(-14, -10, -14, 10, { stroke: T.waxDark, strokeWidth: 3 }));
    out.push(hi('M-32,-6.500 H-18', 2.5, 0.5));
    out.push(pathD(pts2d(starPts(9, 9, 10, 4, 6)), P(L.PAL.fireCore, 2.5)));
    return out.join('');
  },
  frost: () => {
    const c = '#8fdcff', out = [];
    const shard = (a, s) => tf(pathD('M0,0 L-8,-6 L-24,0 L-8,6 Z', Pi(c, { strokeWidth: 3 })) + flat('M-2,0 L-8,-4 L-20,0 Z', '#fff', 0.7), `translate(-33 0) rotate(${a}) scale(${s}) translate(24 0)`);
    out.push(shard(-58, 1.25), shard(58, 1.25));
    out.push(pathD('M4,0 L-16,-13 L-44,0 L-16,13 Z', Pi(c)));
    out.push(flat('M1,0 L-16,-10.500 L-40,0 Z', '#e4f7ff', 0.95), flat('M1,0 L-16,10.500 L-40,0 Z', '#4fa8dc', 0.55));
    out.push(pathD('M1,0 H-40 M-16,-11 V11', { stroke: '#fff', strokeWidth: 1.6, opacity: 0.8, fill: 'none' }));
    return out.join('');
  },
  shock: () => {
    // like the flame, the bolt stays upright on screen
    const bolt = 'M13,-32 L-19,5 L-4,5 L-13,32 L21,-10 L6,-10 Z';
    return pathD('M4,0 L-14,-7 L-14,7 Z', Pi(T.steelDark)) +
      tf(pathD(bolt, Pi('#ffe24a')) + flat('M21,-10 L-13,32 L-8,14 L9,-10 Z', '#e0a020', 0.6) + hi('M7,-23 L-8,-5', 3, 0.9) + spark4(-22, -17, 6.5, '#fff7c0', 2) + spark4(22, 16, 5.5, '#fff7c0', 2), 'translate(-17 0) rotate(45) scale(0.95)');
  },
};
const ARROW_COL = { standard: '#e8e2d0', fire: '#ff8a2a', split: '#b8e060', pierce: '#c8d4e8', explosive: '#ff4a3a', frost: '#7ad8ff', shock: '#ffe84a' };
function arrowIcon(id) {
  const tip = { split: [75, 21], pierce: [87, 9], fire: [78, 20], shock: [77, 21], explosive: [70, 26] }[id] || [81, 15];
  return arrow(12, 84, tip[0], tip[1], { shaftW: 5, sw: O, fletch: ARROW_COL[id], fletchLen: 26, fletchW: 11, headLen: id === 'split' ? 54 : id === 'pierce' ? 62 : 40, head: HEADS[id] });
}

// ---------------------------------------------------------------- the icons
const I = {};
function gem(cx, cy, w, h, col = T.purple) {
  const pts = [[cx, cy - h / 2], [cx + w / 2, cy - h * 0.16], [cx + w / 2, cy + h * 0.16], [cx, cy + h / 2], [cx - w / 2, cy + h * 0.16], [cx - w / 2, cy - h * 0.16]];
  return pathD(pts2d(pts), P(col, 3)) + flat(pts2d([pts[0], [cx, cy - h * 0.1], pts[5]]), '#fff', 0.45) + flat(pts2d([pts[5], [cx, cy - h * 0.1], [cx, cy + h * 0.16], pts[4]]), '#fff', 0.2) +
    flat(pts2d([pts[1], pts[2], pts[3], [cx, cy + h * 0.16], [cx, cy - h * 0.1]]), '#201030', 0.3) + pathD(pts2d([pts[5], [cx, cy - h * 0.1], pts[1]], false) + ` M${cx},${cy - h * 0.1} V${cy + h * 0.16} L${n(pts[4][0])},${n(pts[4][1])} M${cx},${cy + h * 0.16} L${n(pts[2][0])},${n(pts[2][1])}`, { fill: 'none', stroke: T.purpleDark, strokeWidth: 1.5, opacity: 0.8 });
}
I.relic = () => shaded('M20,80 V44 C20,26 34,14 48,7 C62,14 76,26 76,44 V80 Z', T.gold, { dx: 6, dy: 3 }) +
  rect(12, 76, 72, 13, Pi(T.gold), 4) + flat('M14,83 H82 V85 Q82,87 80,87 H16 Q14,87 14,85 Z', T.goldDark, 0.7) + hi('M27,40 C28,30 34,23 42,18', 3, 0.6) +
  gem(48, 46, 34, 46);
I.focus = () => circle(48, 48, 41, Pi(T.blue)) + circle(48, 48, 33, { fill: T.blueLight, opacity: 0.55 }) + hi('M16,36 A34,34 0 0 1 36,16', 3.5, 0.5) +
  hourglass(48, 48, 40, 60, { sw: 3.5, sand: T.blue, frame: T.gold });
for (const id of Object.keys(ARROW_COL)) I['arrow_' + id] = () => arrowIcon(id);
const fit = (fn, sc, dx = 0, dy = 0) => () => tf(fn(), `translate(${48 + dx} ${48 + dy}) scale(${sc}) translate(-48 -48)`);
I.arrow_shock = fit(I.arrow_shock, 0.95, -1, 2);

// ---- upgrade tracks
I.up_quiver = () => quiver(0.92, 5) + circle(74, 74, 15, Pi(T.green)) + pathD('M74,65 V83 M65,74 H83', { stroke: T.parchLight, strokeWidth: 5.5, strokeLinecap: 'round', fill: 'none' });
I.up_power = () => tf([
  oline('M52,9 L12,48 L52,87', T.parchLight, 3, 2.5, { strokeLinejoin: 'round' }),
  oline('M52,8 C60,10 80,26 80,48 C80,70 60,86 52,88', T.wood, 8, O), hi('M56,13 C64,18 74,30 75.500,44', 2.5, 0.4),
  oline('M79.200,40 C80.300,45 80.300,51 79.200,56', T.leatherDark, 10, O, { strokeLinecap: 'butt' }),
  circle(52, 9, 3.5, Pi(T.gold, { strokeWidth: 3 })), circle(52, 87, 3.5, Pi(T.gold, { strokeWidth: 3 })),
  arrow(10, 48, 98, 48, { shaftW: 4.5, sw: 3.5, fletch: T.wax, fletchLen: 17, fletchW: 8, headLen: 24, headW: 20 }),
].join(''), 'translate(48 48) rotate(-18) scale(0.86) translate(-53 -48)');
I.up_penetration = () => {
  const out = [];
  out.push(oline('M5,48 H36', T.wood, 5, O, { strokeLinecap: 'butt' }));
  out.push(pathD('M4,48 l5,-8 h12 l5,8 l-5,8 h-12 Z', P(T.wax, 3)), line(9, 48, 24, 48, { strokeWidth: 2 }));
  out.push(shaded('M32,6 H58 V90 H32 Z', T.steel, { dx: 8, dy: 0 }), hi('M37,12 V40', 3, 0.6));
  for (const y of [14, 82]) out.push(circle(38.500, y, 2.6, { fill: T.steelDark }), circle(51.500, y, 2.6, { fill: T.steelDark }));
  out.push(pathD('M46,30 l4,8 l-5,4 M47,66 l3,-8 l-4,-3', { fill: 'none', stroke: OUTLINE, strokeWidth: 2.5, strokeLinecap: 'round', strokeLinejoin: 'round' }));
  out.push(pathD(pts2d(starPts(57, 48, 19, 9, 8, 0.2)), Pi(T.goldLight)));
  out.push(pathD('M94,48 L62,32 L69,48 L62,64 Z', Pi('#d5deee')), flat('M89,48 L64,60.500 L69,48 Z', T.steelDark, 0.6), hi('M68,39 L80,45', 2.5, 0.9));
  return out.join('');
};
I.up_steering = () => {
  // an arrow that has plainly changed its mind mid-flight: fletching low-left, an S-bend, head up-right
  const d = 'M16,82 C40,82 34,46 54,40 C70,35 70,28 78,16';
  const out = [oline(d, T.gold, 9, O)];
  out.push(pathD('M18,79.5 C38,79 34,48 52,40.5', { fill: 'none', stroke: T.goldLight, strokeWidth: 2.5, strokeLinecap: 'round', opacity: 0.8 }));
  // fletching on the straight tail end
  for (const s of [-1, 1]) out.push(pathD(`M14,82 L6,${82 + s * 11} L22,${82 + s * 11} L30,82 Z`, Pi(s < 0 ? T.wax : T.waxDark, { strokeWidth: 3.5 })));
  // broadhead, along the path's final tangent (from (70,28) to (78,16))
  const ang = Math.atan2(16 - 28, 78 - 70) * 180 / Math.PI;
  out.push(tf(pathD('M14,0 L-12,-13 L-6,0 L-12,13 Z', Pi(T.steelLight)) + flat('M11,0 L-9,10 L-5,0 Z', T.steelDark, 0.6), `translate(80 13) rotate(${n(ang)})`));
  // the dotted line it was SUPPOSED to take
  out.push(pathD('M30,82 L84,82', { fill: 'none', stroke: T.inkLine, strokeWidth: 4.5, strokeLinecap: 'round', strokeDasharray: '0.1 9', opacity: 0.7 }));
  return out.join('');
};
I.up_focus = () => hourglass(48, 48, 56, 82, { sw: O, sand: T.blue, frame: T.gold });
I.up_regen = () => curvedArrow(48, 48, 37, -60, 235, 8, T.blueLight, 14) + hourglass(48, 48, 34, 50, { sw: 3.5, sand: T.blue, frame: T.gold });
I.up_slots = () => {
  // a bandolier strap with three special heads standing in its loops
  const out = [], heads = [[21, L.PAL.fire, 26], [48, '#8fdcff', 14], [75, '#ffe24a', 26]];
  for (const [x, col, top] of heads) {
    out.push(oline(`M${x},${top + 18} V74`, T.wood, 5, 3.5, { strokeLinecap: 'butt' }));
    out.push(pathD(`M${x},${top - 8} L${x + 13},${top + 24} L${x},${top + 16} L${x - 13},${top + 24} Z`, Pi(col)), flat(`M${x},${top - 3} L${x + 10},${top + 21} L${x},${top + 15} Z`, OUTLINE, 0.2));
  }
  out.push(tf(shaded(rrect(2, 54, 92, 26, 6), T.leather, { dx: 0, dy: 7 }) + hi('M9,59.500 H40', 2.5, 0.35), ''));
  for (const [x] of heads) out.push(rect(x - 9.500, 58, 19, 18, P(T.leatherDark, 3), 3), rect(x - 4, 62, 8, 4, { fill: T.gold }, 2));
  return tf(out, 'rotate(-10 48 52)');
};

// ---- mission types
I.warranty = () => {
  const out = [];
  // scroll: the sheet, then a roll at each end
  out.push(shaded(rrect(14, 50, 68, 34, 3), T.parchLight, { lo: GLYPH_LO, dx: 3, dy: 4 }));
  out.push(pathD('M50,60 H74 M50,67 H74 M50,74 H64', { fill: 'none', stroke: T.inkLine, strokeWidth: 3, strokeLinecap: 'round', opacity: 0.6 }));
  for (const x of [7, 75]) out.push(shaded(rrect(x, 45, 14, 44, 6), T.parch, { lo: T.parchDark, dx: 3, dy: 3 }), pathD(`M${x + 4},52 V82`, { fill: 'none', stroke: T.parchDark, strokeWidth: 2.5, strokeLinecap: 'round' }));
  // the glass
  out.push(hourglass(34, 42, 34, 66, { sw: 3.5, sand: T.blue, frame: T.gold }));
  // wax seal with its ribbon tails
  for (const s of [-1, 1]) out.push(pathD(`M${66 + s * 3},76 L${66 + s * 10},91 L${66 + s * 4},88 L${66 + s * 1},92 Z`, Pi(s < 0 ? T.wax : T.waxDark, { strokeWidth: 3 })));
  out.push(shaded(roundPoly(starPts(66, 72, 15, 12.5, 10), 2), T.wax, { lo: T.waxDark, dx: 3, dy: 3, sw: 3.5 }));
  out.push(circle(66, 72, 8, { fill: 'none', stroke: T.waxDark, strokeWidth: 2.5 }), oline('M62,72 L65.500,75.500 L71,68', T.waxLight, 2.5, 0), hi('M57,66 A10,10 0 0 1 62,62', 2.5, 0.6));
  return out.join('');
};

I.up_penetration = fit(I.up_penetration, 0.92);
I.up_steering = fit(I.up_steering, 0.9, -1, -3);
I.up_slots = fit(I.up_slots, 0.9, 0, 1);

Object.assign(I, require('./ui_glyphs.cjs').G);

const ICONS = {};
for (const [k, fn] of Object.entries(I)) ICONS['icon_' + k] = { svg: () => { _id = 0; return svg(96, 96, fn()); }, size: [96, 96] };
module.exports = { ICONS, I, gem, spark4, shaded, circ, ell, rrect, curvedArrow, HEADS, ARROW_COL };
