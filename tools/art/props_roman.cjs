// Roman props: marble, terracotta, bronze, imperial red.
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, flameGlyph, spokedWheel, lashing } = K;
const E = ERA.roman;
const MARBLE = C.marble, MSH = C.marbleShade, BRONZE = C.bronze, RED = C.imperial, GOLD = PAL.gold;

/** Amphora, 60 x 90. deco(c) paints the belly. */
function amphora(c, W, H, body, deco) {
  const dark = shade(body, -0.3), out = [];
  const d = 'M24,22 C5,28 3,52 13,66 C20,76 25,79 26,83 L34,83 C35,79 40,76 47,66 C57,52 55,28 36,22 Z', clip = c.clip(pathD(d));
  out.push(tube('M25,11 C7,8 5,24 13,35', 4, shade(body, -0.1), 2.5), tube('M35,11 C53,8 55,24 47,35', 4, shade(body, -0.22), 2.5));
  out.push(rect(19, 80, 22, 7.5, P(shade(body, -0.15), 2.5), 2));
  out.push(rect(24, 7, 12, 17, P(body, 2.5)));
  out.push(pathD(d, F(body)));
  out.push(g([pathD('M38,20 C52,30 52,54 44,68 C40,76 36,80 34,84 L60,84 L60,20 Z', F(dark, 0.4)), deco(c)], { clipPath: clip }));
  out.push(pathD(d, P('none', 2.5)));
  out.push(hl('M15,36 C11,46 13,56 18,64', 2.5, 0.4));
  return out;
}

/** Trident head centred on x, prongs up to y = top. */
function trident(x, top, col = PAL.metalLight) {
  const dark = PAL.metalDark;
  return pathD(`M${x - 2.5},${top + 44} L${x - 2.5},${top + 34} Q${x - 13},${top + 34} ${x - 13},${top + 20} L${x - 16},${top + 20} L${x - 12},${top + 3} L${x - 8},${top + 20} L${x - 9},${top + 20} Q${x - 9},${top + 28} ${x - 2.5},${top + 28} L${x - 3.5},${top + 16} L${x},${top} L${x + 3.5},${top + 16} L${x + 2.5},${top + 28} Q${x + 9},${top + 28} ${x + 9},${top + 20} L${x + 8},${top + 20} L${x + 12},${top + 3} L${x + 16},${top + 20} L${x + 13},${top + 20} Q${x + 13},${top + 34} ${x + 2.5},${top + 34} L${x + 2.5},${top + 44} Z`, P(col, 2.5)) +
    pathD(`M${x + 9.5},${top + 21} L${x + 12},${top + 8} L${x + 14},${top + 20} Q${x + 12},${top + 32} ${x + 3},${top + 32} Z`, F(dark, 0.5)) + rect(x - 5, top + 42, 10, 6, P(BRONZE, 2), 1);
}

module.exports = [
  box('column_seg', 1.1, 1.6, (c, W, H) => {
    const out = [], dark = MSH;
    out.push(rect(3, 3, W - 6, H - 6, P(MARBLE), 2));
    for (let i = 0; i < 6; i++) { const x = 11 + i * 15.6; out.push(rect(x, 12, 9, H - 24, F(shade(dark, i > 3 ? -0.12 : 0.05), 0.55), 4.5), line(x + 1.5, 16, x + 1.5, H - 16, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.6 })); }
    out.push(rect(W - 30, 5, 25, H - 10, F(shade(dark, -0.2), 0.3)));
    out.push(line(5, 10, W - 5, 10, { stroke: shade(dark, -0.15), strokeWidth: 2 }), line(5, H - 10, W - 5, H - 10, { stroke: shade(dark, -0.15), strokeWidth: 2 }));
    out.push(polyline([[20, 60], [32, 74], [28, 92], [40, 104]], S('#9a9488', 1.5, 0.6)));
    out.push(poly([[W - 4.5, 4.5], [W - 16, 4.5], [W - 4.5, 15]], F(shade(dark, -0.3), 0.6)));
    return out;
  }),

  box('column_cap', 1.6, 0.5, (c, W, H) => {
    const out = [], dark = shade(MSH, -0.15);
    out.push(rect(27, 30, W - 54, H - 33, P(MARBLE), 1));
    for (let x = 38; x < W - 32; x += 15.6) out.push(rect(x - 4, 34, 8, H - 38, F(MSH, 0.6), 3));
    out.push(rect(24, 15, W - 48, 17, P(MARBLE), 2));
    for (let x = 40; x < W - 34; x += 13.5) out.push(ellipse(x, 23.5, 4.2, 5.5, { fill: MSH, stroke: dark, strokeWidth: 1.5 }));
    // Scroll volutes fill the lower corners.
    for (const s of [0, 1]) {
      const x = s ? W - 20 : 20, f = s ? -1 : 1;
      out.push(circle(x, 29, 16.5, P(MARBLE)));
      out.push(pathD(`M${x + f * 12},${29} a12,12 0 1 ${s ? 1 : 0} ${-f * 12},-12 a8,8 0 1 ${s ? 1 : 0} ${-f * 8},8 a4.5,4.5 0 1 ${s ? 1 : 0} ${f * 4.5},4.5`, S(dark, 2)));
    }
    out.push(rect(3, 3, W - 6, 13, P(MARBLE), 2), rect(5, 10.5, W - 10, 4, F(MSH, 0.7)), hlLine(8, 6.5, 80, 6.5, 2, 0.7));
    return out;
  }),

  box('statue', 1.0, 2.8, (c, W, H) => {
    const out = [], m = MARBLE, dark = MSH, deep = shade(MSH, -0.2);
    // Plinth.
    out.push(rect(3, 246, W - 6, H - 249, P(m), 2), rect(5, 264, W - 10, 11, F(dark, 0.6)), rect(9, 236, W - 18, 12, P(m), 2));
    out.push(line(8, 256, W - 8, 256, { stroke: deep, strokeWidth: 2 }));
    // Sandalled feet under the toga hem.
    out.push(rect(28, 226, 18, 12, P(m, 2.5), 4), rect(54, 226, 18, 12, P(m, 2.5), 4));
    // Raised arm with a scroll (his right, our left) drawn behind the body.
    out.push(tube('M22,86 L10,62 L14,40', 10, m), rect(7, 22, 13, 22, P(m, 2.5), 4), line(10, 28, 17, 28, { stroke: deep, strokeWidth: 1.5 }), line(10, 37, 17, 37, { stroke: deep, strokeWidth: 1.5 }));
    // Toga: broad shoulders tapering to the feet (top-heavy on purpose).
    const body = 'M10,92 Q14,70 50,68 Q86,70 91,92 L86,150 Q80,200 76,230 L24,230 Q20,200 15,150 Z', clip = c.clip(pathD(body));
    out.push(pathD(body, F(m)));
    out.push(g([pathD('M58,60 Q92,70 96,92 L90,150 Q84,200 80,232 L60,232 Q72,160 58,60 Z', F(dark, 0.75)),
      pathD('M16,84 Q50,112 88,150 L92,120 Q60,90 30,70 Z', F('#fff', 0.5)),
      pathD('M16,84 Q50,112 88,152 M30,72 Q62,92 91,122', S(deep, 2.5)),
      pathD('M30,130 Q34,180 30,230 M44,138 Q50,184 46,230 M60,150 Q66,190 62,230 M24,110 Q28,120 26,134', S(deep, 2.5))], { clipPath: clip }));
    out.push(pathD(body, P('none')));
    // Other arm folded across the chest.
    out.push(tube('M82,92 L84,116 L58,124', 9, m), circle(56, 124, 6.5, P(m, 2.5)));
    // Head: big, stern, laurelled.
    out.push(rect(42, 56, 16, 16, P(m, 2.5)));
    out.push(circle(50, 36, 27, F(m)));
    const hclip = c.clip(circle(50, 36, 27));
    out.push(g([circle(50, 36, 27, F(dark, 0.75)), circle(44, 32, 27, F(m)), pathD('M22,26 Q50,0 78,26 Q64,16 50,18 Q36,16 22,26 Z', F(dark, 0.6))], { clipPath: hclip }));
    out.push(circle(50, 36, 27, P('none')));
    out.push(pathD('M34,34 L46,37 M68,34 L56,37', S(O, 3)), circle(41, 42, 2.8, { fill: O }), circle(61, 42, 2.8, { fill: O }), pathD('M51,40 L53,50 L48,50', S(deep, 2.5)), pathD('M43,56 L58,56', S(deep, 2.5)));
    // Gilded laurel.
    for (const [x, y, a] of [[25, 30, -70], [29, 20, -50], [37, 12, -28], [47, 8, -8], [57, 9, 14], [66, 14, 36], [73, 22, 56], [76, 32, 74]]) out.push(ellipse(x, y, 7.5, 4, { ...P(GOLD, 2), transform: `rotate(${a} ${x} ${y})` }));
    out.push(hl('M14,96 L18,150', 3, 0.5));
    return out;
  }),

  box('amphora', 0.6, 0.9, (c, W, H) => [
    ...amphora(c, W, H, C.terracotta, () => g([rect(0, 38, 60, 15, F(C.wine)), pathD('M4,45.5 q4.5,-7 9,0 t9,0 t9,0 t9,0 t9,0 t9,0', S(C.cream, 2)), rect(0, 36, 60, 2.5, F(O, 0.7)), rect(0, 52.5, 60, 2.5, F(O, 0.7)), rect(0, 62, 60, 2.5, F(shade(C.terracotta, -0.35), 0.8))])),
    rect(20, 3, 20, 7, P(shade(C.terracotta, 0.12), 2.5), 3),
    pathD('M27,10 q0,7 2,9 q2,-3 1,-9 Z', F(C.wine)),
  ]),

  box('oil_amphora', 0.6, 0.9, (c, W, H) => [
    // Rag stopper, already smouldering.
    pathD('M23,9 L21,4 L27,6 L30,2.5 L33,6 L39,4 L37,9 Z', P(C.cream, 2)), circle(34, 4, 2.2, F(PAL.fire)),
    ...amphora(c, W, H, RED, () => g([rect(0, 32, 60, 27, F(PAL.black)), rect(0, 30, 60, 3, F(GOLD)), rect(0, 58, 60, 3, F(GOLD)),
      pathD('M0,72 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6', S(GOLD, 2.5)),
      flameGlyph(30, 45.5, 22, PAL.fire), flameGlyph(30, 48.5, 12, PAL.fireCore)])),
    rect(20, 7, 20, 6, P(shade(RED, -0.25), 2.5), 3),
    pathD('M38,13 q1,8 -1,12 q-3,-4 -2,-12 Z', F(PAL.black)),
  ]),

  box('brazier', 0.9, 1.2, (c, W, H) => {
    const out = [], dark = shade(BRONZE, -0.32);
    out.push(flame(c, 25, 50, 24, 32, { lean: -0.2 }), flame(c, 66, 50, 24, 35, { lean: 0.2 }), flame(c, 45, 52, 40, 49));
    for (const [x, r] of [[20, 6], [33, 7], [47, 7.5], [61, 7], [72, 6]]) out.push(circle(x, 47, r, P('#3a2a22', 2.5)), circle(x - 1, 46, r * 0.4, F(PAL.ember)));
    out.push(tubes([['M45,80 L14,114', 5, dark], ['M45,80 L76,114', 5, BRONZE], ['M45,80 L45,114', 5, BRONZE]]));
    out.push(ellipse(12, 114, 7, 3.5, P(dark, 2.5)), ellipse(78, 114, 7, 3.5, P(BRONZE, 2.5)), ellipse(45, 115, 6, 3, P(BRONZE, 2.5)));
    out.push(pathD('M7,48 L83,48 Q82,74 45,77 Q8,74 7,48 Z', P(BRONZE)), pathD('M56,50 L81,50 Q80,70 50,75 Q62,68 56,50 Z', F(dark, 0.45)));
    out.push(pathD('M16,61 q5,-7 10,0 t10,0 t10,0 t10,0 t10,0 t8,0', S(dark, 2)));
    out.push(circle(45, 82, 6.5, P(BRONZE, 2.5)));
    out.push(rect(3.5, 44, W - 7, 9, P(shade(BRONZE, 0.25)), 4), hlLine(10, 47.5, 40, 47.5, 2, 0.55));
    out.push(hl('M14,56 q2,10 10,14', 2.5, 0.4));
    return out;
  }),

  box('chariot', 3.0, 1.5, (c, W, H) => {
    const out = [], wood = PAL.wood;
    // Pole and yoke reaching forward (right).
    out.push(tube('M150,98 Q230,92 284,58', 7, wood));
    out.push(tube('M270,34 Q296,56 280,84', 7, BRONZE), circle(268, 33, 6, P(GOLD, 2.5)), circle(279, 86, 6, P(GOLD, 2.5)));
    out.push(ringTube(292, 64, 4, 2.5, PAL.iron, 2));
    // Reins sagging back to the rail.
    out.push(pathD('M176,22 Q226,74 272,40', S(O, 5)), pathD('M176,22 Q226,74 272,40', S(PAL.leather, 2)));
    // The car: low at the back, curling high at the front.
    const car = 'M14,104 L14,52 Q14,44 24,44 Q96,50 140,30 Q164,18 170,5 L184,5 Q196,40 184,84 Q180,100 170,108 L22,108 Q14,108 14,104 Z', clip = c.clip(pathD(car));
    out.push(pathD(car, F(RED)));
    out.push(g([pathD('M0,84 L200,84 L200,120 L0,120 Z', F(shade(RED, -0.35), 0.5)), pathD('M150,0 Q176,60 150,120 L200,120 L200,0 Z', F(shade(RED, -0.35), 0.35)),
      pathD('M14,56 Q96,62 142,42 Q170,28 176,5', S(GOLD, 7)), pathD('M14,56 Q96,62 142,42 Q170,28 176,5', S(shade(GOLD, -0.3), 1.5)),
      rect(0, 96, 200, 16, F(GOLD)), line(0, 96, 200, 96, { stroke: shade(GOLD, -0.3), strokeWidth: 1.5 })], { clipPath: clip }));
    // Laurel wreath emblem.
    out.push(circle(156, 62, 11, S(GOLD, 4)), circle(156, 62, 11, S(shade(GOLD, -0.35), 1.2)), circle(156, 62, 3, F(GOLD)));
    out.push(pathD(car, P('none')));
    out.push(hl('M22,50 Q80,54 120,42', 2.5, 0.35));
    // Rear step.
    out.push(rect(4, 100, 22, 8, P(PAL.woodDark), 2));
    out.push(spokedWheel(88, 87, 60, { col: PAL.woodLight, spokes: 8, rim: 9, hubCol: BRONZE, hub: 11, tyre: BRONZE }));
    return out;
  }),

  box('awning', 3.2, 0.3, (c, W, H) => {
    const out = [], k = 10, sw = (W - 12) / k;
    let d = `M6,8 L${W - 6},8 L${W - 6},19 `;
    for (let i = k - 1; i >= 0; i--) d += `Q${n(6 + (i + 0.5) * sw)},${H + 5} ${n(6 + i * sw)},19 `;
    d += 'Z';
    const clip = c.clip(pathD(d)), stripes = [];
    for (let i = 0; i < k * 2; i++) stripes.push(rect(6 + i * sw / 2, 0, sw / 2 + 0.5, H, F(i % 2 ? C.cream : RED)));
    out.push(g(stripes, { clipPath: clip }), g([rect(0, 19, W, 12, F(O, 0.18))], { clipPath: clip }), pathD(d, P('none', 2.5)));
    out.push(rect(3, 3, W - 6, 8, P(PAL.woodDark, 2.5), 3), hlLine(8, 5.5, 90, 5.5, 1.5, 0.4));
    for (const x of [30, 110, 210, 290]) out.push(rect(x - 3, 2.5, 6, 9, P(BRONZE, 2), 1.5));
    return out;
  }),

  box('scaffold', 3.2, 0.3, (c, W, H) => [
    timber(c, 3, 3, W - 6, H - 6, C.pine),
    pathD('M96,5 q6,10 2,20 q8,-8 4,-20 Z M186,5 q3,8 0,13 q6,-5 4,-13 Z', F(C.marble, 0.9)),
    lashing(22, 2.5, 20, H - 5, PAL.rope), lashing(W - 42, 2.5, 20, H - 5, PAL.rope),
  ]),

  box('lion_cage', 3.0, 2.2, (c, W, H) => {
    const out = [], wood = mix(PAL.wood, PAL.woodDark, 0.5), bar = '#5c626c';
    for (let i = 1; i <= 8; i++) { const x = 20 + i * 28.9; out.push(rect(x - 4.5, 22, 9, 172, P(bar)), rect(x + 1, 24, 2.5, 168, F(PAL.black, 0.3)), hlLine(x - 2, 30, x - 2, 90, 1.5, 0.4)); }
    out.push(rect(18, 104, W - 36, 9, P(PAL.iron), 2));
    out.push(timber(c, 3, 20, 19, 174, wood), timber(c, W - 22, 20, 19, 174, wood));
    out.push(timber(c, 3, 3, W - 6, 23, wood), timber(c, 3, H - 31, W - 6, 28, wood));
    // Bronze corner plates and a lion-mask ring plaque.
    for (const [x, y] of [[3, 3], [W - 27, 3], [3, H - 27], [W - 27, H - 27]]) out.push(rect(x, y, 24, 24, P(BRONZE), 3), K.studs([[x + 12, y + 12]], 3.5, GOLD));
    out.push(circle(150, 17, 11, P(GOLD)), circle(145.5, 15, 1.8, { fill: O }), circle(154.5, 15, 1.8, { fill: O }), poly([[147.5, 18.5], [152.5, 18.5], [150, 22]], { fill: O }), ringTube(150, 26, 4.5, 2.5, BRONZE, 2));
    for (let i = 0; i < 8; i++) { const a = (i * 45 + 22) * Math.PI / 180; out.push(circle(150 + Math.cos(a) * 11, 17 + Math.sin(a) * 11, 2.6, a > 0.3 && a < 2.9 ? F('none') : P(BRONZE, 2))); }
    // Something has been at the woodwork.
    out.push(pathD('M196,196 l-10,16 M206,195 l-10,18 M216,196 l-9,16', S(shade(wood, -0.5), 3)));
    return out;
  }),

  box('sluice_gate', 0.5, 3.0, (c, W, H) => {
    const out = [], wood = '#7a5636', dark = shade(wood, -0.35);
    // Lifting screw and handle on top.
    out.push(rect(21, 3, 8, 26, P(PAL.metal, 2.5), 2));
    for (const y of [10, 15, 20]) out.push(line(22, y + 1.5, 28, y - 1.5, { strokeWidth: 1.5 }));
    out.push(rect(6, 3, W - 12, 7, P(PAL.iron, 2.5), 3));
    out.push(timber(c, 3, 26, W - 6, H - 29, wood, { grain: 0 }));
    out.push(line(18, 30, 18, H - 6, { stroke: dark, strokeWidth: 2 }), line(32, 30, 32, H - 6, { stroke: dark, strokeWidth: 2 }));
    // Wet below the waterline, with leaks.
    out.push(rect(4.5, 168, W - 9, H - 172.5, F('#1e3a5a', 0.38)));
    out.push(pathD('M5,168 q5,-5 10,0 t10,0 t10,0 t10,0', S(PAL.water, 3)), pathD('M5,168 q5,-5 10,0 t10,0 t10,0 t10,0', S('#fff', 1.2, 0.7)));
    for (const [x, y, l] of [[18, 176, 30], [32, 200, 44], [18, 236, 26]]) out.push(pathD(`M${x},${y} q2.5,${l / 2} 0,${l}`, S('#9ad0f0', 3)), circle(x, y + l + 5, 2.2, F('#9ad0f0')));
    out.push(ellipse(34, H - 12, 9, 6, F(E.leaf, 0.7)), ellipse(13, H - 8, 7, 4, F(E.leaf, 0.7)));
    for (const y of [44, 138, 258]) out.push(strap(3, y, W - 6, 13, BRONZE, { studs: 3, sr: 2.4, stud: GOLD }));
    // Wave plaque: this holds water back.
    out.push(rect(10, 78, 30, 30, P(BRONZE, 2.5), 4), pathD('M14,88 q3.5,-5 7,0 t7,0 t7,0 M14,98 q3.5,-5 7,0 t7,0 t7,0', S(PAL.water, 3)));
    return out;
  }),

  box('trident_rack', 1.8, 1.6, (c, W, H) => {
    const out = [], wood = PAL.wood, post = mix(PAL.wood, PAL.woodDark, 0.6);
    out.push(timber(c, 10, 52, 13, H - 55, post), timber(c, W - 23, 52, 13, H - 55, post));
    out.push(rect(3, H - 13, 30, 10, P(post), 2), rect(W - 33, H - 13, 30, 10, P(post), 2));
    out.push(timber(c, 5, 124, W - 10, 11, wood));
    const xs = [50, 90, 130];
    for (const x of xs) out.push(rect(x - 3.5, 46, 7, H - 52, P(PAL.woodLight, 2.5), 2));
    // Imperial-red top rail with bronze caps.
    out.push(rect(5, 66, W - 10, 12, P(RED), 2), rect(7, 73, W - 14, 3.5, F(shade(RED, -0.4), 0.5)));
    out.push(rect(3, 64, 14, 16, P(BRONZE, 2.5), 2), rect(W - 17, 64, 14, 16, P(BRONZE, 2.5), 2));
    for (const x of xs) out.push(pathD(`M${x - 7},66 v12 M${x + 7},66 v12`, S(O, 2)));
    out.push(trident(50, 5), trident(90, 3), trident(130, 5));
    for (const x of xs) out.push(line(x - 1.2, x === 90 ? 9 : 11, x - 2.2, x === 90 ? 20 : 22, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.8 }));
    // A retiarius net slung over the lower rail.
    const net = 'M100,124 Q134,120 168,126 L160,152 Q134,160 108,152 Z', clip = c.clip(pathD(net));
    const mesh = [];
    for (let i = -6; i < 12; i++) mesh.push(line(96 + i * 9, 118, 96 + i * 9 + 30, 162, { stroke: shade(PAL.rope, -0.4), strokeWidth: 1.5 }), line(96 + i * 9 + 30, 118, 96 + i * 9, 162, { stroke: shade(PAL.rope, -0.4), strokeWidth: 1.5 }));
    out.push(pathD(net, F(PAL.rope, 0.9)), g(mesh, { clipPath: clip }), pathD(net, P('none', 2.5)));
    return out;
  }),
];
