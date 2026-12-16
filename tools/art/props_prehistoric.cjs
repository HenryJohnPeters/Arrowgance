// Prehistoric props: bone, hide, rough cave rock, lava-orange accents.
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, halo, lashing } = K;
const E = ERA.prehistoric;
const ROCK = C.caveRock, BONE = PAL.bone, CORD = '#7a4e2c';

/** A long bone lying along a segment: shaft with knuckled ends. */
function bone(x1, y1, x2, y2, t, col = BONE) {
  const dx = x2 - x1, dy = y2 - y1, len = Math.hypot(dx, dy), ux = dx / len, uy = dy / len, px = -uy, py = ux, k = t * 0.62, items = [];
  items.push([`M${n(x1)},${n(y1)} L${n(x2)},${n(y2)}`, t, col]);
  for (const [x, y] of [[x1, y1], [x2, y2]]) for (const s of [-1, 1]) items.push([`M${n(x + px * s * k * 0.75)},${n(y + py * s * k * 0.75)} l0.01,0`, t * 0.95, col]);
  return tubes(items) + pathD(`M${n(x1 + ux * t + px * t * 0.18)},${n(y1 + uy * t + py * t * 0.18)} L${n(x2 - ux * t + px * t * 0.18)},${n(y2 - uy * t + py * t * 0.18)}`, S(shade(col, -0.25), 2, 0.55));
}

module.exports = [
  box('stalactite', 0.8, 2.2, (c, W, H) => {
    const col = ROCK, dark = shade(col, -0.32), light = shade(col, 0.25);
    const pts = [[3, 3], [W - 3, 3], [W - 4, 34], [W - 10, 70], [W - 13, 104], [W - 22, 138], [W - 30, 176], [41, H - 3], [32, 172], [23, 132], [14, 98], [9, 64], [4, 30]];
    return [poly(pts, P(col)),
      poly([[46, 5], [W - 5, 5], [W - 6, 34], [W - 12, 70], [W - 15, 104], [W - 24, 138], [W - 32, 176], [41, H - 8], [44, 150], [52, 96], [44, 52]], F(dark, 0.42)),
      poly([[36, 180], [41, H - 8], [46, 180]], F(light, 0.6)),
      pathD('M6,30 Q40,40 76,34 M10,64 Q40,74 70,68 M15,98 Q40,107 66,103 M24,134 Q40,141 58,138', S(dark, 2, 0.75)),
      rect(3, 3, W - 6, 9, P(shade(col, -0.18)), 2),
      hl('M10,16 L16,84', 3, 0.3), hl('M22,104 L30,150', 2.5, 0.25)];
  }),

  ball('log', 0.6, (c, W) => {
    const cx = W / 2, cy = W / 2, R = W / 2 - 2, bark = '#6a452a', wood = '#d4a868', dark = shade(wood, -0.3), r = c.r, out = [];
    out.push(circle(cx, cy, R, P(bark)));
    for (let i = 0; i < 14; i++) { const a = i / 14 * 6.283 + r.range(-0.1, 0.1); out.push(line(cx + Math.cos(a) * (R - 8), cy + Math.sin(a) * (R - 8), cx + Math.cos(a) * (R - 2.5), cy + Math.sin(a) * (R - 2.5), { stroke: shade(bark, -0.4), strokeWidth: 2 })); }
    out.push(circle(cx, cy, R - 10, P(wood, 2.5)));
    const clip = c.clip(circle(cx, cy, R - 11));
    out.push(g([circle(cx, cy, R - 10, F(dark, 0.4)), circle(cx - 7, cy - 8, R - 11, F(wood))], { clipPath: clip }));
    for (const q of [36, 26, 16, 7]) out.push(circle(cx + 2, cy + 2, q, S(dark, 2, 0.75)));
    out.push(polyline([[cx + 2, cy + 2], [cx + 20, cy - 16], [cx + 30, cy - 34]], S(shade(wood, -0.5), 2.5)), polyline([[cx + 2, cy + 2], [cx - 22, cy + 18]], S(shade(wood, -0.5), 2.5)));
    out.push(pathD(`M${cx - 36},${cy - 14} A40,40 0 0 1 ${cx - 12},${cy - 37}`, S('#fff', 3, 0.35)));
    return out;
  }),

  box('bone_cage', 2.0, 2.4, (c, W, H) => {
    const out = [], xs = [22, 53, 84, 116, 147, 178];
    // Ribs bow outwards from the middle; gaps stay transparent for the captive.
    xs.forEach((x, i) => {
      const bow = (i < 3 ? -1 : 1) * (10 - Math.abs(i - 2.5) * 2);
      const d = `M${x},40 Q${x + bow},128 ${x},214`;
      out.push(tube(d, 9, BONE), pathD(`M${x + 2.5},48 Q${x + bow + 2.5},128 ${x + 2.5},206`, S(shade(BONE, -0.25), 2, 0.6)));
    });
    out.push(tube('M12,128 Q100,120 188,128', 4, CORD, 2.5));
    out.push(bone(13, 33, W - 13, 33, 13), bone(13, H - 18, W - 13, H - 18, 15));
    for (const x of xs) out.push(lashing(x - 8, 24, 16, 18, CORD), lashing(x - 8, H - 28, 16, 20, CORD));
    // Rope loop to hang it by, tied round the top bone.
    out.push(ringTube(100, 13, 8, 4, PAL.rope, 2.5), lashing(89, 22, 22, 22, PAL.rope));
    return out;
  }),

  ball('gas_pod', 0.6, (c, W) => {
    const cx = W / 2, cy = W / 2, R = W / 2 - 2, skin = E.a, out = [];
    const fill = c.rad([[0, '#fff0a0'], [0.3, PAL.fireCore], [0.62, PAL.fire], [1, mix(skin, PAL.ember, 0.25)]], 0.46, 0.5, 0.56);
    out.push(circle(cx, cy, R, P(fill)));
    const clip = c.clip(circle(cx, cy, R - 1));
    // Stretched skin: dark veins creeping in from the rim, pores, a thick lower lip.
    const veins = ['M4,50 Q22,52 30,40 Q34,34 44,34', 'M30,40 Q30,52 38,58', 'M18,96 Q28,86 28,74 Q30,66 40,66', 'M66,116 Q62,100 72,92 Q76,84 70,78', 'M72,92 Q84,94 88,86', 'M116,62 Q100,60 94,50 Q90,42 80,42', 'M94,50 Q98,40 92,30', 'M58,4 Q56,16 62,22', 'M104,100 Q96,92 98,82'];
    out.push(g([pathD('M0,74 Q60,104 120,74 L120,120 L0,120 Z', F(skin, 0.5)), ...veins.map(d => pathD(d, S(shade(skin, -0.25), 3.5))),
      ...[[22, 62, 4], [46, 96, 5], [84, 104, 4], [100, 70, 3.5], [40, 20, 3.5], [78, 16, 4]].map(([x, y, q]) => circle(x, y, q, P(shade(skin, 0.15), 2)))], { clipPath: clip }));
    out.push(ellipse(42, 38, 11, 6, { fill: '#fff', opacity: 0.45, transform: 'rotate(-35 42 38)' }));
    // Hairline splits glowing white-hot: it is about to go.
    out.push(polyline([[52, 54], [58, 62], [54, 70], [62, 76]], S('#fffbe0', 2.5)), polyline([[70, 50], [76, 58], [72, 64]], S('#fffbe0', 2)));
    out.push(circle(cx, cy, R, P('none')));
    return out;
  }),

  ball('dino_egg', 0.5, (c, W) => {
    const col = '#efe6c6', dark = shade(col, -0.3), r = c.r, out = [];
    const d = 'M50,3 C76,3 97,36 97,60 C97,83 76,97 50,97 C24,97 3,83 3,60 C3,36 24,3 50,3 Z', clip = c.clip(pathD(d));
    out.push(pathD(d, F(col)));
    out.push(g([pathD(d, F(dark, 0.45)), ellipse(42, 46, 46, 50, F(col)),
      ...[[30, 30, 7, 5, E.a], [62, 22, 5, 4, E.b], [72, 48, 9, 6, E.a], [26, 62, 6, 8, E.b], [50, 74, 8, 5, E.a], [78, 76, 6, 5, E.b], [44, 46, 4, 3, E.b], [14, 44, 4, 5, E.a], [60, 90, 5, 3, E.b]].map(([x, y, a, b, k]) => ellipse(x, y, a, b, { fill: k, opacity: 0.6, transform: `rotate(${n(r.range(-40, 40))} ${x} ${y})` }))], { clipPath: clip }));
    out.push(ellipse(30, 26, 9, 5, { fill: '#fff', opacity: 0.7, transform: 'rotate(-48 30 26)' }));
    out.push(polyline([[56, 4], [52, 14], [60, 20], [55, 28], [62, 34]], S(O, 2)), polyline([[60, 20], [68, 22]], S(O, 2)));
    out.push(pathD(d, P('none')));
    return out;
  }),

  box('totem', 1.0, 1.4, (c, W, H) => {
    const col = '#9a5c34', dark = shade(col, -0.35), light = shade(col, 0.2), out = [];
    out.push(rect(3, 3, W - 6, H - 6, P(col), 5));
    out.push(rect(W - 24, 5, 19, H - 10, F(dark, 0.4), 3));
    // Painted bands top and bottom so stacked segments read as one pole.
    out.push(rect(3, 3, W - 6, 13, P(E.accent), 3), rect(3, H - 16, W - 6, 13, P(E.a), 3));
    for (let x = 14; x < W - 8; x += 12) out.push(poly([[x - 5, H - 5], [x, H - 13], [x + 5, H - 5]], F(BONE)));
    for (let x = 14; x < W - 8; x += 12) out.push(poly([[x - 5, 5], [x, 13], [x + 5, 5]], F(shade(E.accent, -0.4), 0.7)));
    // The face: heavy brow, ringed eyes, block nose, toothy mouth.
    out.push(pathD('M9,36 L50,46 L91,36 L91,24 L50,32 L9,24 Z', P(dark)));
    for (const x of [29, 71]) out.push(circle(x, 58, 14, P(E.accent)), circle(x, 58, 9, P(BONE, 2.5)), circle(x, 59, 4, { fill: O }));
    out.push(pathD('M43,50 L57,50 L62,86 L38,86 Z', P(light)), pathD('M52,52 L57,52 L61,84 L52,84 Z', F(dark, 0.4)), circle(44, 81, 2.4, { fill: O }), circle(56, 81, 2.4, { fill: O }));
    out.push(rect(16, 94, 68, 24, P(E.a), 5));
    for (let i = 0; i < 6; i++) { const x = 20 + i * 10.4; out.push(poly([[x, 96], [x + 8.4, 96], [x + 4.2, 108]], F(BONE)), i < 5 ? poly([[x + 5.2, 116], [x + 13.6, 116], [x + 9.4, 105]], F(BONE)) : ''); }
    out.push(rect(16, 94, 68, 24, P('none'), 5));
    out.push(pathD('M10,44 v40 M90,44 v40', S(dark, 2, 0.6)), hl('M9,20 v60', 2.5, 0.3));
    return out;
  }),

  box('tusk_spikes', 2.0, 0.7, (c, W, H) => {
    const out = [], ivory = C.ivory, dark = shade(ivory, -0.3);
    const tusk = (x, lean, h) => {
      const tipX = x + lean, top = H - 14 - h;
      return pathD(`M${x - 14},${H - 12} Q${x - 13 + lean * 0.1},${top + h * 0.42} ${tipX},${top} Q${x + 13 + lean * 0.7},${top + h * 0.5} ${x + 14},${H - 12} Z`, P(ivory)) +
        pathD(`M${x + 3},${H - 13} Q${x + 5 + lean * 0.5},${top + h * 0.5} ${tipX},${top + 6} Q${x + 11.5 + lean * 0.7},${top + h * 0.5} ${x + 12.5},${H - 13} Z`, F(dark, 0.5)) +
        pathD(`M${x - 12},${H - 21} q12,5 24,0 M${x - 11},${H - 29} q11,5 22,0`, S(CORD, 2.5)) +
        pathD(`M${x - 8},${H - 34} Q${x - 7 + lean * 0.2},${top + h * 0.5} ${tipX - lean * 0.25},${top + 12}`, S('#fff', 2, 0.7));
    };
    out.push(tusk(24, 10, 49), tusk(62, -9, 42), tusk(100, 11, 53), tusk(138, -10, 45), tusk(175, 10, 50));
    out.push(pathD(blob([[7, H - 6], [12, H - 15], [40, H - 19], [74, H - 15], [106, H - 20], [140, H - 15], [172, H - 19], [W - 12, H - 15], [W - 7, H - 6], [150, H - 4], [50, H - 4]]), P(mix(ROCK, E.ground, 0.4))));
    out.push(pathD('M14,60 h20 M60,62 h26 M120,61 h22 M160,62 h18', S(shade(E.ground, -0.3), 2, 0.7)));
    return out;
  }),

  box('campfire', 1.2, 0.6, (c, W, H) => {
    const out = [], log = '#7a4e2c';
    out.push(flame(c, 36, 46, 26, 30, { lean: -0.15 }), flame(c, 86, 46, 24, 26, { lean: 0.2 }));
    out.push(tube('M18,47 L88,30', 8, log), tube('M102,47 L34,30', 8, shade(log, 0.12)));
    out.push(flame(c, 60, 49, 40, 46));
    for (const [x, w, k] of [[14, 12, 0], [36, 13, 1], [60, 14, 0], [84, 13, 1], [106, 12, 0]]) out.push(ellipse(x, H - 9, w, 7, P(k ? ROCK : shade(ROCK, 0.18))), pathD(`M${x - w + 4},${H - 12} q${w * 0.6},-4 ${w},-1`, S('#fff', 1.5, 0.35)));
    return out;
  }),

  box('hide_tent', 2.6, 2.2, (c, W, H) => {
    const out = [], hide = C.hide, dark = C.hideDark, pole = '#7a4e2c';
    out.push(tubes([['M112,44 L148,9', 5, pole], ['M148,44 L112,9', 5, pole], ['M130,44 L130,8', 5, shade(pole, 0.15)]], 2.5));
    const d = `M4,${H - 3} C4,128 44,42 130,34 C216,42 256,128 256,${H - 3} Z`, clip = c.clip(pathD(d));
    out.push(pathD(d, F(hide)));
    out.push(g([
      pathD(`M130,34 C200,60 214,140 204,${H} L260,${H} L260,30 Z`, F(dark, 0.4)),
      pathD('M130,34 C96,60 66,120 58,220', S(shade(hide, -0.4), 2.5)), pathD('M130,34 C164,60 194,120 202,220', S(shade(hide, -0.4), 2.5)),
      pathD('M24,150 Q60,138 92,150 M168,150 Q200,138 238,150 M70,90 Q130,74 190,90', S(shade(hide, -0.4), 2.5)),
      // Lighter patch and stitches.
      pathD('M30,160 L64,154 L70,196 L28,202 Z', P(shade(hide, 0.22), 2.5)), pathD('M36,158 v-6 M48,156 v-6 M60,154 v-6 M26,172 h-6 M26,186 h-6', S(O, 1.5)),
      // Ochre hand print and spiral: the era's signature paint.
      pathD('M196,122 a9,9 0 1 1 -9,-9 a5.5,5.5 0 1 1 5.5,5.5 a2.5,2.5 0 1 1 -2.5,-2.5', S(E.accent, 3.5)),
    ], { clipPath: clip }));
    // Door flap, framed by a pair of mammoth tusks.
    out.push(pathD(`M98,${H - 3} Q100,126 130,112 Q160,126 162,${H - 3} Z`, P('#33231b')));
    out.push(tube(`M90,${H - 11} Q84,140 126,106`, 9, C.ivory), tube(`M170,${H - 11} Q176,140 134,106`, 9, C.ivory));
    out.push(pathD(`M94,${H - 10} Q90,146 122,112`, S(shade(C.ivory, -0.3), 2, 0.6)), pathD(`M174,${H - 10} Q178,146 140,112`, S(shade(C.ivory, -0.3), 2, 0.6)));
    out.push(lashing(118, 98, 24, 14, CORD));
    out.push(pathD(d, P('none')));
    for (const [x, w] of [[22, 16], [52, 12], [208, 13], [238, 16]]) out.push(ellipse(x, H - 11, w, 7.5, P(ROCK)));
    out.push(hl('M40,150 C54,104 80,70 112,50', 4, 0.3));
    return out;
  }),

  box('rock_slab', 3.2, 0.6, (c, W, H) => {
    const col = ROCK, dark = shade(col, -0.32), light = shade(col, 0.25), r = c.r, top = [], bot = [];
    for (let x = 3; x <= W - 3; x += (W - 6) / 9) { top.push([x, 3.5 + r.range(0, 3.5)]); bot.unshift([x, H - 3.5 - r.range(0, 3.5)]); }
    top[0][1] = 3.5; top[top.length - 1][1] = 3.5; bot[0][1] = H - 3.5; bot[bot.length - 1][1] = H - 3.5;
    const pts = [...top, ...bot], clip = c.clip(poly(pts));
    return [poly(pts, F(col)),
      g([rect(0, H * 0.62, W, H, F(dark, 0.4)), rect(0, 0, W, 15, F(light, 0.45)),
        pathD('M0,24 Q80,18 150,26 T320,22 M0,39 Q90,45 180,38 T320,42', S(dark, 2, 0.7)),
        ellipse(70, 6, 30, 7, F(E.leaf, 0.75)), ellipse(232, 5, 22, 6, F(E.leaf, 0.75))], { clipPath: clip }),
      crack(c, 128, 5, 10, 28, shade(col, -0.45), 3, 2.5), crack(c, 262, H - 5, -8, -22, shade(col, -0.45), 3, 2.5),
      poly(pts, P('none'))];
  }),

  box('meat_rack', 1.8, 1.8, (c, W, H) => {
    const out = [], pole = '#8a5a34', meat = '#c0503c', fat = '#f0d8b8';
    // Hanging things first, then the frame over their cords.
    const cord = (x, y1, y2) => line(x, y1, x, y2, { stroke: O, strokeWidth: 2 });
    // Haunch.
    out.push(cord(48, 30, 46), pathD('M48,42 C66,46 72,70 64,84 C56,96 38,94 32,80 C26,64 34,46 48,42 Z', P(meat)), pathD('M56,50 C66,58 66,76 58,86 C68,80 70,62 62,50 Z', F(shade(meat, -0.3), 0.5)), ellipse(42, 62, 5, 8, F(fat, 0.75)), rect(44, 34, 8, 12, P(BONE, 2.5), 3));
    // Rack of ribs.
    out.push(cord(92, 30, 44), rect(74, 42, 36, 46, P(meat), 6));
    for (const y of [50, 60, 70, 80]) out.push(tube(`M72,${y} h40`, 3, BONE, 2));
    // Two fish on a string.
    for (const x of [130, 150]) out.push(cord(x, 30, 44), pathD(`M${x},42 C${x + 9},52 ${x + 9},72 ${x},82 C${x - 9},72 ${x - 9},52 ${x},42 Z`, P('#8aa0a8', 2.5)), poly([[x, 80], [x - 7, 93], [x + 7, 93]], P('#8aa0a8', 2.5)), circle(x - 2, 52, 1.8, { fill: O }), pathD(`M${x - 5},60 q5,4 10,0`, S(shade('#8aa0a8', -0.3), 1.5)));
    // Jerky strips over the lower pole.
    for (let i = 0; i < 6; i++) { const x = 40 + i * 19, l = 30 + ((i * 7) % 3) * 7; out.push(rect(x - 6, 110, 12, l, P(i % 2 ? '#8a3a2c' : '#a04632', 2.5), 4)); }
    out.push(tubes([['M12,171 L26,14', 8, pole], ['M168,171 L154,14', 8, pole]]));
    out.push(tube('M10,112 L170,112', 6, shade(pole, 0.12)), tube('M10,28 L170,28', 7, shade(pole, 0.12)));
    out.push(lashing(15, 21, 18, 15, PAL.rope), lashing(147, 21, 18, 15, PAL.rope), lashing(9, 105, 16, 14, PAL.rope), lashing(155, 105, 16, 14, PAL.rope));
    out.push(tubes([['M26,16 L20,8', 5, pole], ['M26,16 L33,8', 5, pole], ['M154,16 L160,8', 5, pole], ['M154,16 L147,8', 5, pole]], 2.5));
    return out;
  }),

  box('ice_block', 1.4, 1.4, (c, W, H) => {
    const ice = PAL.ice, deep = '#7cc0e8', out = [];
    const fill = c.lin([[0, '#eefaff', 0.95], [1, deep, 0.9]], 0, 0, 1, 1);
    out.push(rect(3, 3, W - 6, H - 6, P(fill), 9));
    const clip = c.clip(rect(4.5, 4.5, W - 9, H - 9, {}, 8));
    out.push(g([
      // Bevels: bright top and left faces, deeper blue at the bottom right.
      poly([[0, 0], [W, 0], [W - 18, 18], [18, 18], [18, H - 18], [0, H]], F('#fff', 0.45)),
      poly([[W, H], [0, H], [18, H - 18], [W - 18, H - 18], [W - 18, 18], [W, 0]], F('#3a8ad8', 0.28)),
      // Something small that did not get away in time.
      pathD('M52,84 C62,72 82,72 92,84 C82,96 62,96 52,84 Z M92,84 l12,-9 l0,18 Z', F('#3a6a9a', 0.38)),
      poly([[30, 110], [62, 26], [78, 26], [46, 110]], F('#fff', 0.4)), poly([[58, 116], [90, 32], [97, 32], [65, 116]], F('#fff', 0.3)),
    ], { clipPath: clip }));
    out.push(polyline([[104, 20], [92, 44], [102, 58], [90, 78]], S('#fff', 2.5, 0.9)), polyline([[102, 58], [116, 66]], S('#fff', 2, 0.9)), polyline([[24, 122], [40, 112], [44, 96]], S('#fff', 2, 0.8)));
    // Snow cap.
    out.push(pathD(`M5,13 Q5,5 14,5 L${W - 14},5 Q${W - 5},5 ${W - 5},13 Q${W - 12},22 ${W - 24},15 Q${W - 40},24 ${W - 56},15 Q70,22 56,14 Q40,24 26,15 Q12,23 5,13 Z`, P('#fff', 2.5)));
    out.push(rect(3, 3, W - 6, H - 6, P('none'), 9));
    return out;
  }),
];
