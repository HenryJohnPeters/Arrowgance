// The 51 UI icons, 96×96. One visual language: light fills (gold for objects, parchment for
// abstract glyphs, colour only where it means something), a 4 px warm-black outline so they hold
// at 40 px, one shade low/right and one highlight top/left. Nothing relies on a dark line alone,
// so every icon reads on parchment and on the ink panels.
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { OUTLINE, shade, rect, circle, ellipse, line, poly, pathD, g, svg, n } = L;
const { T, P, oline, hi, flat, pts2d, starPts, roundPoly, gearPath, tf, rot, hourglass, arrow } = K;

const O = 4;                                   // icon outline weight
const Pi = (fill, o = {}) => P(fill, O, o);
const GLYPH = T.parchLight, GLYPH_LO = '#cfbd92';
let _id = 0;

/** Outlined shape with a crescent of shade low/right (the base fill is clipped, offset up/left). */
function shaded(d, fill, { dx = 5, dy = 5, sw = O, lo = null, extra = '' } = {}) {
  const id = 'c' + (++_id);
  return `<clipPath id="${id}"><path d="${d}" clip-rule="evenodd"/></clipPath>` +
    pathD(d, { fill: lo || shade(fill, -0.24), fillRule: 'evenodd' }) +
    g(pathD(d, { fill, fillRule: 'evenodd', transform: `translate(${-dx} ${-dy})` }) + extra, { 'clip-path': `url(#${id})` }) +
    pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: sw, strokeLinejoin: 'round', strokeLinecap: 'round' });
}
/** Several shapes merged into one silhouette: one outline round the union, flat fill. */
function union(ds, fill, sw = O) {
  return ds.map(d => pathD(d, { fill: OUTLINE, stroke: OUTLINE, strokeWidth: sw * 2, strokeLinejoin: 'round' })).join('') + ds.map(d => pathD(d, { fill })).join('');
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
function coin(cx, cy, R) {
  return shaded(circ(cx, cy, R), T.gold, { dx: R * 0.13, dy: R * 0.13 }) +
    circle(cx, cy, R * 0.72, { fill: 'none', stroke: T.goldDark, strokeWidth: R * 0.075 }) +
    // the stamp: an arrow, flying up
    pathD(`M${n(cx)},${n(cy - R * 0.52)} l${n(R * 0.24)},${n(R * 0.3)} h${n(-R * 0.15)} v${n(R * 0.42)} l${n(R * 0.15)},${n(R * 0.16)} v${n(R * 0.14)} l${n(-R * 0.24)},${n(-R * 0.16)} l${n(-R * 0.24)},${n(R * 0.16)} v${n(-R * 0.14)} l${n(R * 0.15)},${n(-R * 0.16)} v${n(-R * 0.42)} h${n(-R * 0.15)} Z`, { fill: T.goldDeep, stroke: T.goldDeep, strokeWidth: 1.5, strokeLinejoin: 'round' }) +
    hi(`M${n(cx - R * 0.74)},${n(cy - R * 0.36)} A${n(R * 0.84)},${n(R * 0.84)} 0 0 1 ${n(cx - R * 0.3)},${n(cy - R * 0.78)}`, R * 0.1, 0.7);
}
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
function bowShape({ drawn = false } = {}) {
  // upright, belly to the right; tips at (40,8) and (40,88)
  const out = [], limb = 'M40,8 C50,10 70,26 70,48 C70,70 50,86 40,88';
  const nock = drawn ? [12, 48] : [40, 48];
  out.push(oline(`M40,9 L${nock[0]},${nock[1]} L40,87`, T.parchLight, 2.5, 2.2, { strokeLinejoin: 'round' }));
  out.push(oline(limb, T.wood, 8, O));
  out.push(pathD('M43,13 C52,17 64,30 65.500,44', { fill: 'none', stroke: '#fff', strokeWidth: 2.5, strokeLinecap: 'round', opacity: 0.4 }));
  out.push(oline('M69.200,39 C70.300,45 70.300,51 69.200,57', T.leatherDark, 10, O, { strokeLinecap: 'butt' }));
  out.push(circle(40, 9, 3.5, Pi(T.gold, { strokeWidth: 3 })), circle(40, 87, 3.5, Pi(T.gold, { strokeWidth: 3 })));
  return out.join('');
}
function skull(cx, cy, s = 1) {
  const d = `M${cx - 25 * s},${cy - 4 * s} C${cx - 25 * s},${cy - 34 * s} ${cx + 25 * s},${cy - 34 * s} ${cx + 25 * s},${cy - 4 * s} C${cx + 25 * s},${cy + 6 * s} ${cx + 20 * s},${cy + 10 * s} ${cx + 15 * s},${cy + 13 * s} V${cy + 24 * s} Q${cx + 15 * s},${cy + 28 * s} ${cx + 11 * s},${cy + 28 * s} H${cx - 11 * s} Q${cx - 15 * s},${cy + 28 * s} ${cx - 15 * s},${cy + 24 * s} V${cy + 13 * s} C${cx - 20 * s},${cy + 10 * s} ${cx - 25 * s},${cy + 6 * s} ${cx - 25 * s},${cy - 4 * s} Z`;
  return shaded(d, T.bone, { dx: 5 * s, dy: 3 * s, lo: '#c4b592' }) +
    ellipse(cx - 10 * s, cy - 2 * s, 7 * s, 8 * s, { fill: OUTLINE }) + ellipse(cx + 10 * s, cy - 2 * s, 7 * s, 8 * s, { fill: OUTLINE }) +
    pathD(`M${cx},${cy + 7 * s} l${4 * s},${7 * s} h${-8 * s} Z`, { fill: OUTLINE }) +
    line(cx - 5 * s, cy + 20 * s, cx - 5 * s, cy + 27 * s, { strokeWidth: 2.5 }) + line(cx + 5 * s, cy + 20 * s, cx + 5 * s, cy + 27 * s, { strokeWidth: 2.5 });
}
function key(len = 58) {
  // drawn pointing right along y=0: bow ring at x=0, bit at x=len
  const ring = circ(0, 0, 13) + ' ' + circ(0, 0, 5.5);
  return union([`M10,-4 H${len} V4 H10 Z`, `M${len - 16},2 h7 v13 h-7 Z`, `M${len - 5},2 h6 v10 h-6 Z`], T.gold) +
    pathD(ring, { fill: T.gold, fillRule: 'evenodd', stroke: OUTLINE, strokeWidth: O, strokeLinejoin: 'round' }) +
    pathD(`M10,-4 H${len} V4 H10 Z`, { fill: T.gold }) + hi(`M-8,-6 A10,10 0 0 1 3,-9.500`, 2.5, 0.7) + hi(`M16,-1.500 H${len - 8}`, 2, 0.5);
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
I.coin = () => coin(48, 48, 39);
I.star = () => shaded(roundPoly(starPts(48, 51, 43, 18.5), 3), T.gold, { dx: 6, dy: 5 }) + hi('M30,41 L41,39 L46,27', 3.5, 0.65);
// Unearned star: a pale, sunken slot (not a dark blot) so it reads on parchment AND on ink.
I.star_empty = () => pathD(roundPoly(starPts(48, 51, 43, 18.5), 3), Pi('#b3a27c')) + pathD(roundPoly(starPts(48, 52, 29, 12.5), 2), { fill: '#8a7754' }) +
  pathD(roundPoly(starPts(48, 52, 29, 12.5), 2), { fill: 'none', stroke: '#6a5a3e', strokeWidth: 2, strokeLinejoin: 'round' }) + hi('M30,41 L41,39 L46,27', 3, 0.4);
I.lock = () => oline('M30,46 V32 a18,18 0 0 1 36,0 V46', T.steel, 9, O, { strokeLinecap: 'butt' }) + hi('M32,30 a16,16 0 0 1 11,-13.500', 2.5, 0.8) +
  shaded(rrect(16, 42, 64, 46, 9), T.gold, { dx: 6, dy: 5 }) + hi('M24,49 H50', 3, 0.6) +
  circle(48, 60, 7, { fill: OUTLINE }) + pathD('M44.500,62 H51.500 L54,77 H42 Z', { fill: OUTLINE, stroke: OUTLINE, strokeWidth: 2, strokeLinejoin: 'round' });
I.pause = () => [22, 54].map(x => shaded(rrect(x, 14, 20, 68, 5), GLYPH, { lo: GLYPH_LO, dx: 4, dy: 6 })).join('');
I.play = () => shaded(roundPoly([[24, 12], [84, 48], [24, 84]], 7), GLYPH, { lo: GLYPH_LO, dx: 3, dy: 7 });
I.next = () => shaded(roundPoly([[10, 36], [44, 36], [44, 14], [88, 48], [44, 82], [44, 60], [10, 60]], 4), GLYPH, { lo: GLYPH_LO, dx: 2, dy: 6 });
I.back = () => shaded(roundPoly([[86, 36], [52, 36], [52, 14], [8, 48], [52, 82], [52, 60], [86, 60]], 4), GLYPH, { lo: GLYPH_LO, dx: 2, dy: 6 });
I.retry = () => curvedArrow(48, 49, 28, -35, -335, 11, GLYPH, 16);
I.replay = () => curvedArrow(48, 50, 31, -130, 150, 9, GLYPH, 14) + pathD(roundPoly([[40, 36], [63, 50], [40, 64]], 3), Pi(T.gold));
I.settings = () => shaded(gearPath(48, 48, 42, 30, 8, 0.52) + ' ' + circ(48, 48, 12), T.gold, { dx: 5, dy: 5 }) + hi('M27,38 A23,23 0 0 1 40,26.500', 3, 0.6);
I.share = () => {
  const nodes = [[70, 22], [24, 48], [70, 74]], ln = 'M70,22 L24,48 L70,74';
  return oline(ln, GLYPH, 6, O) + nodes.map(([x, y]) => shaded(circ(x, y, 13), T.gold, { dx: 3, dy: 3 }) + hi(`M${x - 7},${y - 3} a8,8 0 0 1 5,-5`, 2.5, 0.7)).join('');
};
I.home = () => rect(60, 14, 11, 22, Pi(T.parchDark), 2) +
  shaded('M20,44 H76 V84 Q76,87 73,87 H23 Q20,87 20,84 Z', T.parchLight, { lo: GLYPH_LO, dx: 8, dy: 0 }) +
  pathD('M40,87 V66 a8,8 0 0 1 16,0 V87 Z', Pi(T.leather)) + circle(52, 76, 1.8, { fill: T.goldLight }) +
  shaded(roundPoly([[5, 48], [48, 9], [91, 48], [84, 55], [48, 23], [12, 55]], 3), T.wax, { dx: 3, dy: 4 }) + hi('M22,36 L46,15', 3, 0.4);
I.shop = () => {
  const aw = 'M14,14 H82 L90,42 a10,9 0 0 1 -21,0 a10,9 0 0 1 -21,0 a10,9 0 0 1 -21,0 a10,9 0 0 1 -21,0 Z', out = [];
  out.push(oline('M19,46 V84 M77,46 V84', T.wood, 5, O, { strokeLinecap: 'butt' }));
  out.push(rect(10, 66, 76, 20, Pi(T.wood), 4), flat('M12,78 H84 V82 Q84,84 82,84 H14 Q12,84 12,82 Z', T.woodDark, 0.6), hi('M16,71 H50', 2.5, 0.45));
  out.push('<clipPath id="aw"><path d="' + aw + '"/></clipPath>', pathD(aw, Pi(T.parchLight)));
  out.push(g([rect(6, 10, 21, 50, { fill: T.wax }), rect(48, 10, 21, 50, { fill: T.wax }), rect(0, 36, 96, 20, { fill: OUTLINE, opacity: 0.14 })], { 'clip-path': 'url(#aw)' }));
  out.push(pathD(aw, { fill: 'none', stroke: OUTLINE, strokeWidth: O, strokeLinejoin: 'round' }), hi('M19,19 H40', 2.5, 0.5));
  return out.join('');
};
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
I.quiver = () => quiver(1, 3);
I.check = () => oline('M18,52 L39,72 L79,24', T.green, 13, O) + hi('M22,50 L26,54 M44,60 L74,24', 3, 0.4);
I.cross = () => pathD('M24,24 L72,72 M72,24 L24,72', { fill: 'none', stroke: OUTLINE, strokeWidth: 13 + O * 2, strokeLinecap: 'round' }) + pathD('M24,24 L72,72 M72,24 L24,72', { fill: 'none', stroke: T.wax, strokeWidth: 13, strokeLinecap: 'round' }) + hi('M22,26 L38,42 M60,28 L72,20', 3, 0.35);
I.ad = () => rot(shaded('M18,12 H78 V66 L62,86 H18 Z', T.parchLight, { lo: GLYPH_LO, dx: 5, dy: 4 }) + pathD('M78,66 H66 Q62,66 62,70 V86 Z', Pi(T.parchDark)) +
  pathD(roundPoly([[36, 24], [64, 41], [36, 58]], 4), Pi(T.wax)) + pathD('M28,70 H52 M28,78 H44', { stroke: T.inkLine, strokeWidth: 3.5, strokeLinecap: 'round', opacity: 0.7, fill: 'none' }), -6, 48, 48);
I.daily = () => '<clipPath id="dl"><path d="' + rrect(12, 18, 72, 68, 8) + '"/></clipPath>' + pathD(rrect(12, 18, 72, 68, 8), Pi(T.parchLight)) +
  g([rect(10, 16, 76, 22, { fill: T.wax }), rect(10, 78, 76, 10, { fill: GLYPH_LO })], { 'clip-path': 'url(#dl)' }) + line(12, 38, 84, 38, { strokeWidth: 3 }) +
  pathD(rrect(12, 18, 72, 68, 8), { fill: 'none', stroke: OUTLINE, strokeWidth: O }) +
  [30, 66].map(x => rect(x - 4.5, 8, 9, 20, Pi(T.steel, { strokeWidth: 3 }), 4.5)).join('') +
  pathD(roundPoly(starPts(48, 60, 18, 7.5), 1.5), P(T.gold, 3));
I.trophy = () => oline('M26,22 C6,20 8,46 30,46 M70,22 C90,20 88,46 66,46', T.gold, 6, O) +
  rect(42, 54, 12, 20, Pi(T.goldDark)) + rect(28, 72, 40, 15, Pi(T.gold), 4) + flat('M30,81 H66 V83 Q66,85 64,85 H32 Q30,85 30,83 Z', T.goldDark, 0.7) +
  shaded('M22,10 H74 V30 C74,50 62,60 48,60 C34,60 22,50 22,30 Z', T.gold, { dx: 7, dy: 4 }) + hi('M30,17 V31 C30,38 33,44 37,48', 3.5, 0.6) +
  pathD(roundPoly(starPts(50, 33, 11, 4.5), 1), { fill: T.goldDeep, opacity: 0.75 });
// The Royal Warrant: a gold crown with a jewelled band. Marks the full game wherever it appears.
I.crown = () => shaded('M12,34 L31,54 L48,24 L65,54 L84,34 L76,72 H20 Z', T.gold, { dx: 6, dy: 4 }) +
  rect(18, 68, 60, 16, Pi(T.goldDark), 3) + flat('M21,79 H75 V81 Q75,82 74,82 H22 Q21,82 21,81 Z', T.goldDeep, 0.6) +
  [[12, 30], [48, 19], [84, 30]].map(([x, y]) => circle(x, y, 6.5, Pi(T.goldLight, { strokeWidth: 3 }))).join('') +
  circle(48, 76, 5, P(T.wax, 2.5)) + circle(31, 76, 3.8, P(T.blue, 2.5)) + circle(65, 76, 3.8, P(T.blue, 2.5)) +
  pathD(roundPoly(starPts(48, 50, 8, 3.4, 4), 0.8), { fill: T.goldDeep, opacity: 0.7 }) + hi('M20,42 L27,62', 3.5, 0.55);
I.music = () => union([ell(28, 72, 13, 10.5), ell(66, 64, 13, 10.5), 'M34,24 H41 V72 H34 Z', 'M72,16 H79 V64 H72 Z', 'M34,22 L79,11 V26 L34,37 Z'], T.gold) +
  flat(ell(30, 74.5, 9, 6.5), T.goldDark, 0.55) + flat(ell(68, 66.5, 9, 6.5), T.goldDark, 0.55) + hi('M38,24.500 L74,15.500', 2.5, 0.6);
I.sound = () => shaded(roundPoly([[10, 36], [28, 36], [52, 14], [52, 82], [28, 60], [10, 60]], 4), GLYPH, { lo: GLYPH_LO, dx: 3, dy: 6 }) + line(28, 37, 28, 59, { strokeWidth: 2.5, opacity: 0.5 }) +
  oline('M64,34 Q74,48 64,62', T.gold, 6, O) + oline('M76,22 Q94,48 76,74', T.gold, 6, O);
I.vibrate = () => oline('M18,28 l-7,10 l7,10 l-7,10 l7,10', T.gold, 5, O) + oline('M78,28 l7,10 l-7,10 l7,10 l-7,10', T.gold, 5, O) +
  shaded(rrect(30, 10, 36, 76, 8), GLYPH, { lo: GLYPH_LO, dx: 4, dy: 4 }) + rect(37, 20, 22, 48, { fill: T.ink }, 3) + flat('M39,22 H52 L44,66 H39 Z', '#fff', 0.12) + circle(48, 77, 3.5, { fill: OUTLINE });
I.info = () => shaded(circ(48, 48, 40), GLYPH, { lo: GLYPH_LO, dx: 5, dy: 5 }) + circle(48, 48, 32.5, { fill: 'none', stroke: T.gold, strokeWidth: 3 }) +
  circle(48, 28, 7, { fill: T.ink }) + pathD('M39,42 H54 V66 H59 V73 H37 V66 H42 V49 H39 Z', { fill: T.ink, stroke: T.ink, strokeWidth: 2, strokeLinejoin: 'round' });
I.bow = () => tf(bowShape(), 'translate(48 48) rotate(30) scale(0.9) translate(-54 -48)');
I.outfit = () => shaded('M48,7 C33,7 25,19 26,35 L8,49 L15,71 L28,65 L26,88 H70 L68,65 L81,71 L88,49 L70,35 C71,19 63,7 48,7 Z', T.leather, { dx: 5, dy: 4 }) +
  pathD('M27,36 C34,46 42,49 48,49 C54,49 62,46 69,36', { fill: 'none', stroke: T.leatherDark, strokeWidth: 3, strokeLinecap: 'round' }) +
  ellipse(48, 30, 12.5, 14.5, { fill: '#1c1612', stroke: OUTLINE, strokeWidth: 2.5 }) + circle(43.5, 30, 2.3, { fill: T.goldLight }) + circle(52.5, 30, 2.3, { fill: T.goldLight }) +
  rect(27.5, 66, 41, 8, { fill: T.leatherDark, stroke: OUTLINE, strokeWidth: 2.5 }) + rect(43, 64.5, 10, 11, P(T.gold, 2.5), 2) + hi('M32,17 C35,13 39,11 43,10.500', 3, 0.35);
I.trail = () => rot([
  pathD('M6,38 Q30,36 56,30 L56,40 Q30,42 6,38 Z', P('#8ff0ff', 3)), pathD('M14,60 Q34,58 56,58 L56,66 Q34,64 14,60 Z', P('#8ff0ff', 3)),
  pathD('M2,49 Q30,42 60,38 L60,60 Q30,54 2,49 Z', Pi('#4fb4f0')), flat('M14,49 Q36,45 60,43 V55 Q36,52 14,49 Z', '#c9f6ff'),
  pathD('M92,49 L58,31 L64,49 L58,67 Z', Pi(T.gold)), flat('M88,49 L60,64 L65,49 Z', T.goldDark, 0.6), hi('M64,37 L78,44.500', 2.5, 0.7),
  spark4(20, 26, 8), spark4(34, 74, 6.5),
].join(''), -32, 48, 48);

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
I.type_assassination = () => rot([
  shaded('M48,2 C55,14 59,24 58,34 L56,58 H40 L38,34 C37,24 41,14 48,2 Z', T.steelLight, { lo: T.steelDark, dx: 7, dy: 0 }), line(48, 12, 48, 54, { stroke: T.steelDark, strokeWidth: 2, opacity: 0.6 }),
  rect(41.500, 62, 13, 22, Pi(T.wax), 3), pathD('M42,69 h12 M42,76 h12', { stroke: T.waxDark, strokeWidth: 2.5, fill: 'none' }),
  rect(26, 54, 44, 10, Pi(T.gold), 5), hi('M31,57.500 H46', 2, 0.6), circle(48, 88, 7, Pi(T.gold)),
].join(''), 222, 48, 47);
I.type_rescue = () => {
  const out = [];
  // an opened manacle with a snapped link, and the key that did it
  out.push(oline('M9.05,72 a8,6 0 1 0 16,0 a8,6 0 1 0 -16,0 Z', T.steelDark, 5, 3));
  out.push(oline('M58,16 A26,26 0 1 0 64,52', T.steel, 10, O, { strokeLinecap: 'butt' }));
  out.push(hi('M19,26 A23,23 0 0 1 38,13', 3, 0.75));
  out.push(rect(52, 7, 13, 17, Pi(T.steelDark, { strokeWidth: 3 }), 3));
  out.push(tf(key(46), 'translate(78 80) rotate(-142)'));
  return out.join('');
};
I.type_ambush = () => {
  // a leafy bush (scalloped clump, not a blob) with a pair of eyes and an arrowhead poking out
  const lobes = [[22, 66, 17], [30, 44, 17], [48, 32, 19], [66, 42, 18], [76, 64, 16], [48, 64, 26], [36, 76, 13], [62, 78, 13]];
  const out = [];
  out.push(union(lobes.map(([x, y, r]) => circ(x, y, r)), T.green));
  for (const [x, y, r] of [[66, 42, 18], [76, 64, 16], [62, 78, 13], [48, 64, 26]]) out.push(flat(`M${n(x + r * 0.95)},${n(y)} A${r},${r} 0 0 1 ${n(x - r * 0.3)},${n(y + r * 0.95)} A${n(r * 1.1)},${n(r * 1.1)} 0 0 0 ${n(x + r * 0.95)},${n(y)} Z`, T.greenDark, 0.7));
  out.push(pathD('M18,52 q3,-9 11,-12 M40,24 q6,-5 14,-3 M17,70 q-1,-6 2,-10', { fill: 'none', stroke: T.greenLight, strokeWidth: 3.5, strokeLinecap: 'round' }));
  out.push(pathD('M26,60 l-5,-4 M70,30 l5,-3 M60,86 l4,4', { fill: 'none', stroke: T.greenDark, strokeWidth: 3, strokeLinecap: 'round' }));
  // an arrow nocked somewhere inside, pointing out of the leaves
  out.push(oline('M68,40 L80,28', T.wood, 3.5, 3));
  out.push(tf(pathD('M4,0 L-16,-10 L-10,0 L-16,10 Z', Pi(T.steelLight, { strokeWidth: 3.5 })) + flat('M1,0 L-14,8 L-10,0 Z', T.steelDark, 0.6), 'translate(88 20) rotate(-45)'));
  // the gap in the leaves, and who is in it
  out.push(pathD('M27,56 Q46,44 66,55 Q46,66 27,56 Z', { fill: '#16210f', stroke: OUTLINE, strokeWidth: 3 }));
  for (const x of [38, 55]) out.push(ellipse(x, 55.5, 6.5, 5.4, { fill: T.white }), circle(x + 2.6, 56.5, 3, { fill: OUTLINE }));
  out.push(pathD('M29,48 L44,52 M64,47 L50,52', { fill: 'none', stroke: '#16210f', strokeWidth: 4, strokeLinecap: 'round' }));
  return out.join('');
};
I.type_siege = () => {
  const tower = 'M28,36 H68 L72,88 H24 Z', top = 'M18,34 V12 H30 V20 H42 V12 H54 V20 H66 V12 H78 V34 Q78,38 74,38 H22 Q18,38 18,34 Z';
  return shaded(tower, '#b9b4a6', { dx: 8, dy: 0, lo: '#8a867c' }) + pathD('M41,88 V72 a7,7 0 0 1 14,0 V88 Z', { fill: OUTLINE }) + rect(45.500, 46, 5, 13, { fill: OUTLINE }, 2.5) +
    pathD('M30,52 h8 M58,64 h8 M32,76 h6', { fill: 'none', stroke: '#8a867c', strokeWidth: 2.5, strokeLinecap: 'round' }) +
    shaded(top, '#cfcabb', { dx: 5, dy: 3, lo: '#9a968a' }) +
    pathD(pts2d(starPts(76, 58, 17, 7, 7, 0.2)), Pi(L.PAL.fire)) + pathD(pts2d(starPts(76, 58, 8, 3.5, 7, 0.2)), { fill: L.PAL.fireCore }) +
    pathD('M62,50 l-8,-5 l2,-8', { fill: 'none', stroke: OUTLINE, strokeWidth: 2.5, strokeLinecap: 'round', strokeLinejoin: 'round' });
};
I.type_hunt = () => {
  const col = '#c98f52', pad = 'M48,44 C60,44 74,60 72,74 C70,86 58,84 48,82 C38,84 26,86 24,74 C22,60 36,44 48,44 Z', out = [];
  for (const [x, y, a] of [[17, 46, -28], [36, 26, -9], [60, 26, 9], [79, 46, 28]]) {
    out.push(rot(pathD(`M${x - 4.5},${y - 10} L${x},${y - 22} L${x + 4.5},${y - 10} Z`, P(T.bone, 2.5)) + shaded(ell(x, y, 9.5, 13), col, { dx: 3, dy: 3 }), a, x, y));
  }
  out.push(shaded(pad, col, { dx: 5, dy: 5 }), hi('M36,58 Q40,52 46,50', 3, 0.4));
  return out.join('');
};
I.type_sabotage = () => {
  const jaw = 'M-10,-52 L-10,-38 Q-10,-33 -6,-31 L-6,34 Q-6,40 0,40 Q6,40 6,34 L6,-31 Q10,-33 10,-38 L10,-52 L4,-52 L4,-42 L-4,-42 L-4,-52 Z';
  return shaded(gearPath(42, 50, 37, 26, 8, 0.52) + ' ' + circ(42, 50, 10), T.steel, { dx: 5, dy: 5 }) + hi('M24,41 A20,20 0 0 1 35,30.500', 3, 0.7) +
    tf(shaded(jaw, T.gold, { dx: 3, dy: 0 }), 'translate(54 54) rotate(40) scale(0.94)') +
    pathD('M13,13 l7,7 M9,27 l8,2 M27,9 l2,8', { fill: 'none', stroke: OUTLINE, strokeWidth: 7, strokeLinecap: 'round' }) + pathD('M13,13 l7,7 M9,27 l8,2 M27,9 l2,8', { fill: 'none', stroke: L.PAL.fireCore, strokeWidth: 3, strokeLinecap: 'round' });
};
I.type_boss = () => skull(48, 58, 1.05) +
  shaded('M20,36 L16,8 L32,20 L48,4 L64,20 L80,8 L76,36 Z', T.gold, { dx: 5, dy: 4 }) + rect(19, 30, 58, 9, Pi(T.gold), 3) +
  circle(48, 22, 4.5, P(T.wax, 2.5)) + circle(29, 26, 3, P(T.wax, 2)) + circle(67, 26, 3, P(T.wax, 2)) + hi('M23,15 L30,21', 2.5, 0.6);

/** Extended Warranty: an hourglass standing on a contract scroll, the deal closed with a wax seal. */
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
I.type_ambush = fit(I.type_ambush, 0.9, 0, -1);

const ICONS = {};
for (const [k, fn] of Object.entries(I)) ICONS['icon_' + k] = { svg: () => { _id = 0; return svg(96, 96, fn()); }, size: [96, 96] };
module.exports = { ICONS, I, coin, gem, skull, key, spark4, shaded, union, circ, ell, rrect, curvedArrow, HEADS, ARROW_COL, bowShape };
