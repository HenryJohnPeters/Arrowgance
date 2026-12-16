// Medieval props: warm timber, black iron, heraldic red and blue.
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, chain, lashing } = K;
const shared = require('./props_shared.cjs');
const E = ERA.medieval;

module.exports = [
  box('chandelier', 2.6, 1.2, (c, W, H) => {
    const out = [], iron = PAL.iron, xs = [24, 77, 130, 183, 236];
    out.push(chain(130, 20, 50, 72), chain(130, 20, 210, 72));
    // Far rim and hanging finial give the hoop some depth.
    out.push(tube('M12,84 Q130,116 248,84', 5, C.ironDark));
    out.push(tube('M130,86 L130,104', 4, iron), circle(130, 109, 7.5, P(iron)), circle(128, 107, 2, F('#fff', 0.35)));
    for (const x of xs) {
      out.push(flame(c, x, 51, 14, 24, { sw: 2.5 }));
      out.push(rect(x - 5, 49, 10, 22, P(PAL.white, 2.5), 2), rect(x + 1, 51, 3, 19, F(PAL.cloth, 0.7)));
      out.push(rect(x - 10, 67, 20, 6, P(PAL.brass, 2.5), 2));
    }
    out.push(rect(4, 72, W - 8, 17, P(iron), 7), rect(8, 82, W - 16, 5, F(PAL.black, 0.3), 3), hlLine(14, 76, 110, 76, 2.5, 0.25));
    out.push(studs([50, 103, 157, 210].map(x => [x, 80.5]), 3));
    out.push(hangRing(130));
    return out;
  }),

  box('powder_keg', 0.9, 1.1, (c, W, H) => shared.barrel(c, W, H, '#5a3d2a', PAL.brass, (w, h) => skull(w / 2, h * 0.47, 1.15))),

  box('portcullis', 3.0, 4.0, (c, W, H) => {
    const out = [], iron = PAL.iron, bar = '#5c626c', xs = [0, 1, 2, 3, 4, 5, 6].map(i => 24 + i * 42), ys = [112, 196, 280, 352];
    for (const y of ys) out.push(rect(5, y - 8, W - 10, 16, P(iron), 2), rect(7, y + 1, W - 14, 5, F(PAL.black, 0.3)));
    for (const x of xs) {
      out.push(poly([[x - 8, 40], [x + 8, 40], [x + 8, 366], [x, H - 4], [x - 8, 366]], P(bar)));
      out.push(poly([[x + 2, 54], [x + 6.5, 54], [x + 6.5, 365], [x + 2, 384]], F(PAL.black, 0.3)));
      out.push(poly([[x - 6, 368], [x, H - 8], [x + 6, 368]], F(PAL.metalLight, 0.85)));
      out.push(hlLine(x - 4.5, 60, x - 4.5, 180, 2, 0.3));
    }
    for (const y of ys) out.push(studs(xs.map(x => [x, y]), 3.4));
    out.push(rect(140, 12, 20, 14, P(iron), 2));
    out.push(rect(4, 22, W - 8, 34, P(iron, 4), 4), rect(7, 44, W - 14, 9, F(PAL.black, 0.3), 2), hlLine(14, 29, 130, 29, 3, 0.22));
    out.push(studs(xs.map(x => [x, 39]), 4));
    out.push(hangRing(W / 2, PAL.iron, 7.5, 5, 3));
    return out;
  }),

  box('drawbridge', 7.0, 0.5, (c, W, H) => {
    const out = [], beam = mix(PAL.wood, PAL.woodDark, 0.55), deck = PAL.woodLight, dark = shade(deck, -0.3);
    out.push(timber(c, 3, 14, W - 6, H - 17, beam));
    out.push(rect(3, 3, W - 6, 14, P(deck), 2));
    for (let x = 31; x < W - 12; x += 28) out.push(line(x, 5, x, 15, { stroke: dark, strokeWidth: 2 }));
    out.push(hlLine(8, 6.5, 200, 6.5, 2, 0.35));
    for (const x of [20, 185, 350, 515, 680]) out.push(strap(x - 8, 3, 16, H - 6, PAL.iron, { studs: 2 }));
    return out;
  }),

  box('hay_bale', 1.4, 1.0, (c, W, H) => {
    const out = [], col = C.hay, dark = shade(col, -0.3), light = shade(col, 0.4), r = c.r;
    // Tufts along the top edge, then the bale.
    for (let x = 12; x < W - 10; x += 11) { const t = r.range(3.5, 7); out.push(poly([[x - 5, 12], [x + r.range(-2, 2), t], [x + 5, 12]], P(col, 2.5))); }
    out.push(rect(3, 8, W - 6, H - 11, P(col), 9));
    out.push(rect(5, H * 0.64, W - 10, H * 0.36 - 5, F(dark, 0.3), 7));
    for (let i = 0; i < 26; i++) { const x = r.range(9, W - 30), y = r.range(16, H - 9), l = r.range(9, 22); out.push(pathD(`M${n(x)},${n(y)} l${n(l)},${n(r.range(-2.5, 2.5))}`, S(i % 3 ? dark : light, 2, i % 3 ? 0.7 : 0.8))); }
    for (const x of [40, 100]) out.push(rect(x - 3.5, 8, 7, H - 11, P('#8a6a3a', 2.5), 1));
    out.push(hl('M11,16 h30', 2.5, 0.4));
    return out;
  }),

  box('cauldron', 1.4, 1.1, (c, W, H) => {
    const out = [], col = C.ironDark;
    out.push(flame(c, 44, 30, 22, 24, { sw: 2.5, lean: -0.1 }), flame(c, 100, 30, 20, 21, { sw: 2.5 }), flame(c, 72, 30, 28, 27));
    // Boiling oil heaped above the rim.
    out.push(pathD('M20,30 Q24,17 38,21 Q46,12 58,19 Q72,11 84,19 Q96,13 104,21 Q118,18 120,30 Z', P('#e89a2a', 2.5)));
    out.push(circle(50, 23, 3, F(PAL.fireCore)), circle(88, 23, 3.5, F(PAL.fireCore)), circle(70, 21, 2.2, F(PAL.fireCore)));
    for (const x of [28, 112]) out.push(rect(x - 7, 94, 14, 13, P(col), 3));
    out.push(pathD('M12,30 C0,56 10,96 42,101 L98,101 C130,96 140,56 128,30 Z', P(col)));
    out.push(pathD('M98,34 C116,56 112,88 84,99 L98,99 C128,94 137,58 126,34 Z', F(PAL.black, 0.35)));
    out.push(hl('M22,44 C16,60 20,78 32,90', 3.5, 0.22));
    // Oil spilling over, lit from within.
    out.push(pathD('M34,32 q-1,16 4,22 q5,-4 3,-22 Z', P('#e89a2a', 2.5)));
    out.push(rect(6, 26, W - 12, 12, P(PAL.iron), 6), hlLine(14, 30, 60, 30, 2.5, 0.3));
    out.push(ringTube(104, 60, 8, 3.5, C.ironLight, 2.5), circle(104, 51, 3.2, P(C.ironLight, 2)));
    return out;
  }),

  box('bell', 1.6, 1.6, (c, W, H) => {
    const out = [], col = PAL.brass, dark = shade(col, -0.32);
    out.push(circle(80, 147, 9.5, P(PAL.iron)));
    out.push(rect(66, 17, 28, 16, P(dark), 3));
    out.push(pathD('M56,30 C50,62 46,92 30,116 C22,128 6,134 4,144 L4,150 Q80,156 156,150 L156,144 C154,134 138,128 130,116 C114,92 110,62 104,30 Q80,23 56,30 Z', P(col)));
    out.push(pathD('M92,29 C96,62 104,96 122,118 C132,130 148,134 153,146 L153,149 Q120,153 98,153 C108,120 96,70 82,27 Z', F(dark, 0.4)));
    out.push(pathD('M51,58 Q80,66 109,58 M33,112 Q80,126 127,112 M6,141 Q80,151 154,141', S(dark, 2.5)));
    out.push(hl('M60,40 C56,66 50,92 38,112', 4, 0.4));
    out.push(hangRing(80, PAL.iron, 7, 4.5, 2.5));
    return out;
  }),

  box('catapult_arm', 5.0, 0.4, (c, W, H) => {
    const out = [], col = PAL.wood;
    out.push(timber(c, 3, 9, W - 40, H - 14, col));
    for (const x of [150, 300]) out.push(lashing(x, 7, 16, H - 10));
    // Pivot plate near the heavy end.
    out.push(rect(34, 5, 44, H - 8, P(PAL.iron), 3), circle(56, H / 2 + 1, 7.5, P(PAL.metalLight, 2.5)), circle(56, H / 2 + 1, 2.5, { fill: O }));
    out.push(studs([[40, 11], [72, 11], [40, H - 9], [72, H - 9]], 2));
    // The cup: an iron spoon let into the tip.
    out.push(pathD(`M${W - 70},3 L${W - 62},3 Q${W - 36},25 ${W - 10},3 L${W - 3},3 L${W - 3},${H - 3} L${W - 70},${H - 3} Z`, P(PAL.iron)));
    out.push(pathD(`M${W - 68},${H - 12} L${W - 5},${H - 12} L${W - 5},${H - 5} L${W - 68},${H - 5} Z`, F(PAL.black, 0.3)));
    out.push(pathD(`M${W - 61},6 Q${W - 36},27 ${W - 11},6`, S(PAL.metalLight, 2, 0.6)));
    out.push(studs([[W - 64, 20], [W - 9, 20]], 2.2));
    return out;
  }),

  box('market_stall', 2.6, 2.2, (c, W, H) => {
    const out = [], wood = PAL.wood, dark = shade(wood, -0.3);
    // Back cloth so the stall reads as one solid thing.
    out.push(rect(24, 60, W - 48, 76, P('#4a3324')));
    out.push(timber(c, 14, 56, 14, H - 59, PAL.woodDark), timber(c, W - 28, 56, 14, H - 59, PAL.woodDark));
    // Front boards.
    out.push(rect(10, 144, W - 20, H - 147, P(wood), 2));
    out.push(rect(12, 186, W - 24, H - 191, F(dark, 0.35)));
    for (const x of [70, 130, 190]) out.push(line(x, 147, x, H - 5, { stroke: dark, strokeWidth: 2 }));
    out.push(poly([[130, 160], [150, 180], [130, 200], [110, 180]], P(E.a, 2.5)), poly([[130, 168], [142, 180], [130, 192], [118, 180]], F(E.accent)));
    // Goods: apples, loaves, a cheese.
    for (const [x, y] of [[46, 121], [60, 121], [74, 121], [53, 110], [67, 110], [60, 99]]) out.push(circle(x, y, 7.5, P(E.b, 2.5)), circle(x - 2.5, y - 2.5, 1.8, F('#fff', 0.5)));
    out.push(ellipse(118, 119, 19, 9.5, P('#d09a52', 2.5)), pathD('M107,116 l4,5 M116,114 l4,6 M125,115 l4,5', S(shade('#d09a52', -0.35), 2)));
    out.push(ellipse(138, 108, 17, 8.5, P('#d09a52', 2.5)), pathD('M129,105 l3,5 M137,104 l3,5 M145,105 l3,5', S(shade('#d09a52', -0.35), 2)));
    out.push(pathD('M176,128 L176,106 Q198,96 220,106 L220,128 Z', P(PAL.yellow, 2.5)), pathD('M176,106 Q198,116 220,106', S(shade(PAL.yellow, -0.3), 2)), circle(190, 119, 2.5, F(shade(PAL.yellow, -0.3))), circle(207, 122, 2, F(shade(PAL.yellow, -0.3))));
    out.push(rect(4, 127, W - 8, 18, P(PAL.woodLight), 3), rect(6, 138, W - 12, 5, F(dark, 0.35)));
    // Striped awning with a scalloped valance.
    const top = [[16, 4], [W - 16, 4]], bot = [[3, 54], [W - 3, 54]], k = 8;
    const awn = `M16,4 L${W - 16},4 L${W - 3},54 ` + Array.from({ length: k }, (_, i) => { const x1 = W - 3 - (i + 1) * (W - 6) / k; return `Q${n(x1 + (W - 6) / k / 2)},74 ${n(x1)},54`; }).join(' ') + ' Z';
    const clip = c.clip(pathD(awn));
    const stripes = [];
    for (let i = 0; i < k; i++) {
      const t0 = i / k, t1 = (i + 1) / k, xa = top[0][0] + (top[1][0] - top[0][0]) * t0, xb = top[0][0] + (top[1][0] - top[0][0]) * t1, xc = bot[0][0] + (bot[1][0] - bot[0][0]) * t1, xd = bot[0][0] + (bot[1][0] - bot[0][0]) * t0;
      stripes.push(poly([[xa, 0], [xb, 0], [xc, 54], [xc, 80], [xd, 80], [xd, 54]], F(i % 2 ? PAL.white : E.b)));
    }
    out.push(g(stripes, { clipPath: clip }), g([rect(0, 44, W, 40, F(O, 0.16))], { clipPath: clip }), line(5, 54, W - 5, 54, { stroke: O, strokeWidth: 2, opacity: 0.5 }), pathD(awn, P('none')));
    out.push(hl('M24,9 L16,40', 3, 0.35));
    return out;
  }),

  box('weapon_rack', 1.8, 1.6, (c, W, H) => {
    const out = [], wood = PAL.woodDark, shaft = PAL.woodLight, steel = PAL.metalLight, sd = PAL.metalDark;
    out.push(timber(c, 10, 46, 13, H - 49, wood), timber(c, W - 23, 46, 13, H - 49, wood));
    out.push(rect(3, H - 13, 30, 10, P(wood), 2), rect(W - 33, H - 13, 30, 10, P(wood), 2));
    out.push(timber(c, 5, 122, W - 10, 11, PAL.wood));
    const xs = [42, 74, 106, 138];
    for (const x of xs) out.push(rect(x - 3.5, 30, 7, H - 36, P(shaft, 2.5), 2));
    out.push(timber(c, 5, 62, W - 10, 11, PAL.wood));
    for (const x of xs) out.push(pathD(`M${x - 7},62 v11 M${x + 7},62 v11`, S(O, 2)));
    // Halberd.
    out.push(poly([[42, 3], [47, 24], [42, 34], [37, 24]], P(steel, 2.5)));
    out.push(pathD('M39,22 Q22,16 20,34 Q22,52 39,46 Q32,34 39,22 Z', P(steel, 2.5)), pathD('M36,40 Q25,46 22,36 Q26,48 38,45 Z', F(sd, 0.5)));
    out.push(poly([[45, 28], [58, 33], [45, 40]], P(steel, 2.5)));
    // Spear.
    out.push(poly([[74, 3], [82, 26], [74, 38], [66, 26]], P(steel, 2.5)), poly([[74, 6], [80, 26], [74, 35]], F(sd, 0.5)), rect(70, 36, 8, 7, P(PAL.iron, 2), 1));
    // Glaive.
    out.push(pathD('M103,44 L103,20 Q104,6 116,3 Q120,22 110,44 Z', P(steel, 2.5)), pathD('M108,42 Q117,22 115,6 Q119,24 110,43 Z', F(sd, 0.5)), rect(101, 42, 10, 6, P(PAL.iron, 2), 1));
    // Pike with a pennant.
    out.push(poly([[138, 3], [144, 20], [138, 30], [132, 20]], P(steel, 2.5)), poly([[138, 6], [143, 20], [138, 28]], F(sd, 0.5)));
    out.push(poly([[142, 32], [166, 37], [154, 43], [166, 50], [142, 50]], P(E.b, 2.5)));
    for (const x of [42, 74, 110, 138]) out.push(line(x - 2, 8, x - 3.5, 20, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.8 }));
    return out;
  }),

  box('gate', 0.6, 4.0, (c, W, H) => {
    const out = [], col = mix(PAL.wood, PAL.woodDark, 0.6), dark = shade(col, -0.3);
    out.push(timber(c, 3, 3, W - 6, H - 6, col, { grain: 0 }));
    out.push(line(W / 2, 6, W / 2, H - 6, { stroke: dark, strokeWidth: 2.5 }));
    out.push(grain(c, 17, 0, H, true, dark, 1), grain(c, 43, 0, H, true, dark, 1));
    for (const y of [70, 118, 282, 330]) out.push(studs([[17, y], [43, y]], 3.6, PAL.metalLight));
    for (const y of [22, 164, 236, H - 22]) out.push(strap(3, y - 11, W - 6, 22, PAL.iron, { studs: 3, sr: 3 }));
    // Heraldic shield: this is the objective.
    out.push(pathD('M14,180 L46,180 L46,203 Q46,216 30,224 Q14,216 14,203 Z', P(E.b)), pathD('M30,180 L46,180 L46,203 Q46,216 30,224 Z', F(E.a)), pathD('M14,180 L46,180 L46,203 Q46,216 30,224 Q14,216 14,203 Z', P('none')));
    out.push(poly(K.starPts(30, 199, 8, 3.4), P(E.accent, 1.5)));
    return out;
  }),

  box('siege_tower_wall', 0.6, 3.0, (c, W, H) => {
    const out = [], r = c.r, k = 10, bh = (H - 6) / k, cols = [PAL.woodLight, PAL.wood, mix(PAL.wood, PAL.woodLight, 0.5), shade(PAL.wood, -0.08)];
    for (let i = 0; i < k; i++) {
      const y = 3 + i * bh, col = cols[(i * 3 + 1) % cols.length], dark = shade(col, -0.3);
      out.push(rect(3, y, W - 6, bh, P(col), 2), rect(5, y + bh * 0.62, W - 10, bh * 0.38 - 1.5, F(dark, 0.35)));
      out.push(pathD(`M${n(r.range(12, 22))},${n(y + bh * 0.45)} h${n(r.range(12, 22))}`, S(dark, 2)));
      out.push(rivets([[9, y + bh / 2], [W - 9, y + bh / 2]], 1.8));
    }
    // Arrow slit and a nailed-on raw hide (they were hung on towers against fire).
    out.push(rect(26, 74, 8, 36, P(PAL.black, 2.5), 4));
    out.push(pathD('M8,186 Q30,180 53,187 L50,236 Q40,246 30,240 Q18,247 9,237 Z', P(C.hide)), pathD('M34,186 Q46,186 52,188 L49,235 Q42,243 34,240 Z', F(C.hideDark, 0.45)));
    out.push(rivets([[13, 191], [30, 188], [48, 192]], 2), pathD('M16,204 q6,10 2,22 M30,200 q4,12 0,26', S(C.hideDark, 2)));
    out.push(hlLine(6.5, 8, 6.5, 60, 2, 0.3));
    return out;
  }),
];
