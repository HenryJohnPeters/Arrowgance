// Wild West props: sun-bleached plank, rust, canvas, a little denim blue.
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, halo, letters, starPts, spokedWheel, ironWheel, lashing } = K;
const shared = require('./props_shared.cjs');
const E = ERA.west;
const PLANK = C.bleached, RUST = C.rust, TNT_RED = '#c23a2c';

module.exports = [
  box('dynamite', 0.8, 0.7, (c, W, H) => {
    const out = [], dark = shade(PLANK, -0.3);
    // Fuse with a lit end, then the sticks, then the crate in front of them.
    out.push(pathD('M40,18 q2,-9 10,-8 q8,1 10,-2', S(O, 5.5)), pathD('M40,18 q2,-9 10,-8 q8,1 10,-2', S(PAL.cloth, 2)));
    out.push(poly(starPts(61, 9, 6, 2.6, 6), P(PAL.fireCore, 1.5)), circle(61, 9, 2, F('#fff')));
    for (let i = 0; i < 5; i++) { const x = 9 + i * 12.6; out.push(rect(x, 14 + (i % 2) * 2, 11.5, 30, P(TNT_RED, 2.5), 2.5), rect(x + 7, 16 + (i % 2) * 2, 3, 26, F(shade(TNT_RED, -0.35), 0.5)), line(x + 2, 20 + (i % 2) * 2, x + 9.5, 20 + (i % 2) * 2, { stroke: shade(TNT_RED, 0.5), strokeWidth: 1.5 })); }
    out.push(rect(3, 32, W - 6, H - 35, P(PLANK), 3));
    out.push(rect(5, 54, W - 10, H - 59, F(dark, 0.35), 2), line(6, 49, W - 6, 49, { stroke: dark, strokeWidth: 2 }));
    out.push(rect(3, 32, W - 6, 7, P(shade(PLANK, 0.2), 2.5), 2));
    out.push(letters('TNT', W / 2, 53, 13, PAL.black, 3.2));
    out.push(rivets([[8, 35.5], [W - 8, 35.5], [8, H - 8], [W - 8, H - 8]], 1.6));
    return out;
  }),

  box('tnt_barrel', 0.9, 1.2, (c, W, H) => shared.barrel(c, W, H, TNT_RED, PAL.black, (w, h) =>
    rect(13, 44, w - 26, 32, P(C.cream, 2.5), 2) + letters('TNT', w / 2, 60, 17, PAL.black, 4))),

  box('mine_cart', 2.0, 1.2, (c, W, H) => {
    const out = [], col = mix(PAL.iron, RUST, 0.45), dark = shade(col, -0.35), ore = '#7a6a5e';
    // Ore heaped over the rim, with a few nuggets catching the light.
    out.push(pathD('M22,30 L30,14 L52,6 L72,12 L92,4 L118,10 L138,5 L160,14 L178,30 Z', P(ore)));
    out.push(pathD('M52,6 L60,22 L44,30 M92,4 L98,20 L78,28 M138,5 L132,22 L150,30 M72,12 L60,22 M118,10 L98,20 L132,22', S(shade(ore, -0.35), 2)));
    for (const [x, y] of [[66, 14], [108, 13], [146, 17], [36, 22]]) out.push(poly([[x - 6, y + 4], [x - 2, y - 4], [x + 5, y - 3], [x + 7, y + 4]], P(PAL.gold, 2)), line(x - 2, y - 1, x + 2, y - 1, { stroke: '#fff', strokeWidth: 1.5, opacity: 0.8 }));
    out.push(tube(`M${W - 30},84 L${W - 6},84`, 4, PAL.iron, 2.5), ringTube(W - 9, 84, 4.5, 3, PAL.iron, 2.5));
    out.push(poly([[8, 28], [W - 8, 28], [W - 26, 90], [26, 90]], P(col)));
    out.push(poly([[124, 31], [W - 11, 31], [W - 28, 88], [112, 88]], F(dark, 0.45)), poly([[20, 72], [W - 20, 72], [W - 27, 88], [27, 88]], F(dark, 0.35)));
    for (const x of [66, 134]) out.push(line(x, 38, x + (x < 100 ? 3 : -3), 88, { stroke: dark, strokeWidth: 3 }));
    out.push(rivets([[30, 48], [34, 62], [38, 76], [W - 30, 48], [W - 34, 62], [W - 38, 76], [100, 48], [100, 62], [100, 76]], 2.2));
    out.push(pathD('M46,44 q4,14 0,26 M152,50 q-3,10 1,22', S(RUST, 3, 0.8)));
    out.push(rect(4, 23, W - 8, 11, P(PAL.iron), 4), hlLine(12, 27, 90, 27, 2.5, 0.3));
    out.push(rect(30, 88, W - 60, 10, P(PAL.iron), 2));
    out.push(ironWheel(56, 99, 19), ironWheel(W - 56, 99, 19));
    return out;
  }),

  box('water_tank', 3.2, 2.6, (c, W, H) => {
    const out = [], col = PLANK, dark = shade(col, -0.32), roof = '#7a5a44';
    const body = [[13, 44], [W - 13, 44], [W - 20, H - 16], [20, H - 16]];
    out.push(poly(body, P(col, 4)));
    const clip = c.clip(poly(body));
    const inner = [poly([[W * 0.66, 40], [W, 40], [W, H], [W * 0.62, H]], F(dark, 0.4))];
    for (let i = 1; i < 11; i++) { const x = 13 + i * (W - 26) / 11, xb = 20 + i * (W - 40) / 11; inner.push(line(x, 46, xb, H - 18, { stroke: dark, strokeWidth: 2.5 })); }
    // Damp streaks under the bands.
    inner.push(pathD('M70,96 q5,26 -2,50 M74,96 q8,18 6,36 M210,170 q6,24 0,44 M150,96 q-4,16 2,30', S('#6a5a48', 4, 0.5)));
    out.push(g(inner, { clipPath: clip }));
    for (const y of [84, 158, 226]) { const dx = (y - 44) / (H - 60) * 7; out.push(rect(10 + dx, y - 7, W - 20 - dx * 2, 14, P(mix(PAL.iron, RUST, 0.35)), 3), rect(12 + dx, y + 1, W - 24 - dx * 2, 4, F(PAL.black, 0.3)), studs([[32 + dx, y], [W / 2, y], [W - 32 - dx, y]], 3)); }
    out.push(hl('M26,56 L31,150', 4, 0.3));
    // Spigot with a drip, bottom right.
    out.push(rect(W - 92, 196, 30, 12, P(PAL.iron), 3), rect(W - 72, 204, 11, 18, P(PAL.iron), 2), pathD(`M${W - 66.5},228 q5,8 0,11 q-5,-3 0,-11 Z`, P(PAL.water, 2)));
    // Shallow plank roof and the deck it stands on.
    out.push(poly([[4, 46], [4, 36], [W / 2, 4], [W - 4, 36], [W - 4, 46]], P(roof, 4)));
    out.push(poly([[W / 2, 7], [W - 7, 38], [W - 7, 43], [W / 2, 43]], F(PAL.black, 0.22)));
    for (const x of [60, 110, 210, 260]) out.push(line(x, 43, W / 2 + (x - W / 2) * 0.12, 12, { stroke: shade(roof, -0.35), strokeWidth: 2.5 }));
    out.push(hl('M30,31 L130,12', 3, 0.3));
    out.push(timber(c, 4, H - 19, W - 8, 15, PAL.woodDark, { sw: 4 }));
    return out;
  }),

  box('saloon_sign', 3.0, 1.0, (c, W, H) => {
    const out = [], col = PLANK, dark = shade(col, -0.32), panel = '#8a3428';
    out.push(tube('M128,24 L143,12 M172,24 L157,12', 3.5, PAL.iron, 2.5));
    const d = `M15,22 L${W - 15},22 Q${W - 3},22 ${W - 3},34 L${W - 3},47 Q${W - 13},59.5 ${W - 3},72 L${W - 3},85 Q${W - 3},97 ${W - 15},97 L15,97 Q3,97 3,85 L3,72 Q13,59.5 3,47 L3,34 Q3,22 15,22 Z`;
    out.push(pathD(d, P(col)));
    out.push(rect(8, 76, W - 16, 18, F(dark, 0.32), 6));
    out.push(pathD('M14,46 h34 M250,72 h34 M16,74 h20 M262,44 h22', S(dark, 2)));
    out.push(rect(26, 30, W - 52, 59, P(panel), 8), rect(31, 35, W - 62, 49, S(C.cream, 2, 0.9), 5));
    // Beer mug between two stars: a saloon without a word of text.
    out.push(tube('M166,50 q16,0 16,11 q0,11 -16,11', 4, C.cream, 2.5));
    out.push(rect(134, 46, 32, 34, P('#e0a030', 2.5), 3), rect(155, 48, 9, 30, F(shade('#e0a030', -0.3), 0.5)), line(144, 54, 144, 74, { stroke: shade('#e0a030', -0.3), strokeWidth: 2 }));
    out.push(pathD('M130,48 q-2,-9 8,-8 q4,-7 12,-3 q8,-5 13,2 q9,0 7,9 q-2,5 -8,3 l-2,6 q-4,2 -5,-3 l-18,0 q-6,2 -7,-6 Z', P(PAL.white, 2.5)));
    for (const x of [72, 228]) out.push(poly(starPts(x, 60, 18), P(PAL.gold, 2.5)), poly(starPts(x, 60, 8), F(shade(PAL.gold, 0.4))));
    out.push(circle(50, 44, 3, { fill: O }), circle(252, 78, 3, { fill: O }), circle(243, 40, 2.5, { fill: O }));
    out.push(rivets([[12, 30], [W - 12, 30], [12, 89], [W - 12, 89]], 2.2));
    out.push(hl('M16,27 h70', 2.5, 0.4));
    out.push(hangRing(W / 2));
    return out;
  }),

  box('whiskey_barrel', 0.9, 1.2, (c, W, H) => [
    ...shared.barrel(c, W, H, C.oak, C.rust, (w, h) => letters('XXX', w / 2, 56, 19, '#2a1b12', 4.5)),
    // Cork bung and a brass tap.
    rect(39, 78, 12, 8, P(PAL.brass, 2.5), 2), rect(42.5, 84, 5, 9, P(PAL.brass, 2), 1), rect(37, 75, 16, 4, P(shade(PAL.brass, 0.3), 2), 2),
  ]),

  box('oil_lamp', 0.4, 0.6, (c, W, H) => {
    const out = [], brass = PAL.brass;
    out.push(halo(c, 20, 22, 19, PAL.fireCore, 0.55));
    const chimney = 'M12,35 Q1,23 13,11 L14,4 L26,4 L27,11 Q39,23 28,35 Z';
    out.push(pathD(chimney, P(c.lin([[0, '#fff', 0.55], [1, PAL.glass, 0.5]], 0, 0, 1, 1), 2.5)));
    out.push(flame(c, 20, 33, 11, 18, { sw: 2 }));
    out.push(pathD('M9,24 Q8,16 14,11', S('#fff', 2, 0.8)));
    out.push(pathD('M4,57 L36,57 L33,50 Q38,43 27,39 L13,39 Q2,43 7,50 Z', P(brass, 2.5)), pathD('M25,41 Q35,44 31,50 L33,55 L23,55 Z', F(shade(brass, -0.35), 0.5)));
    out.push(rect(12, 33, 16, 7, P(shade(brass, -0.2), 2.5), 2), rect(28, 34.5, 6, 3.5, P(brass, 2), 1));
    out.push(hl('M9,46 q-1,4 0,8', 2, 0.5));
    return out;
  }),

  box('wagon', 3.4, 1.6, (c, W, H) => {
    const out = [], col = PLANK, dark = shade(col, -0.32), canvas = C.canvas, cd = shade(canvas, -0.28);
    // Tongue and driver's seat at the front (right).
    out.push(tube('M296,112 L330,120', 6, PAL.woodDark));
    out.push(rect(286, 62, 34, 9, P(PAL.woodDark), 2), rect(296, 68, 8, 20, P(PAL.woodDark), 1));
    // Canvas bonnet on its hoops.
    const bonnet = 'M22,88 L20,40 Q26,6 86,4 L232,4 Q286,6 296,34 L290,88 Z', clip = c.clip(pathD(bonnet));
    out.push(pathD(bonnet, F(canvas)));
    out.push(g([pathD('M0,62 L340,62 L340,100 L0,100 Z', F(cd, 0.4)), pathD('M240,0 Q286,40 276,100 L340,100 L340,0 Z', F(cd, 0.35)),
      pathD('M76,5 Q66,46 72,88 M132,4 Q124,46 128,88 M188,4 Q182,46 186,88 M242,6 Q240,46 242,88', S(cd, 3)),
      pathD('M150,30 l26,-3 l3,24 l-27,3 Z', F(shade(canvas, -0.12))), pathD('M150,30 l26,-3 l3,24 l-27,3 Z', S(cd, 2)), pathD('M154,26 v6 M164,25 v6 M174,24 v6', S(O, 1.5))], { clipPath: clip }));
    out.push(pathD(bonnet, P('none')));
    out.push(pathD('M22,40 Q28,10 86,7', S('#fff', 3, 0.5)));
    // Wagon box.
    out.push(poly([[14, 84], [306, 84], [298, 120], [22, 120]], P(col)));
    out.push(poly([[18, 106], [302, 106], [299, 118], [21, 118]], F(dark, 0.35)), line(17, 101, 303, 101, { stroke: dark, strokeWidth: 2 }));
    out.push(rect(12, 81, 296, 8, P(shade(col, 0.22), 2.5), 2));
    for (const x of [60, 160, 262]) out.push(strap(x - 5, 86, 10, 34, mix(PAL.iron, RUST, 0.3), { studs: 2, sr: 2 }));
    // Water barrel lashed to the side.
    out.push(rect(194, 92, 30, 36, P(PAL.wood, 2.5), 8), rect(192, 100, 34, 5, P(PAL.iron, 2), 1), rect(192, 116, 34, 5, P(PAL.iron, 2), 1));
    out.push(spokedWheel(74, 119, 39, { col: PAL.woodLight, spokes: 10, rim: 7, tyre: PAL.iron, hubCol: RUST }));
    out.push(spokedWheel(256, 125, 33, { col: PAL.woodLight, spokes: 8, rim: 6.5, tyre: PAL.iron, hubCol: RUST }));
    return out;
  }),

  box('train_car', 8.0, 3.0, (c, W, H) => {
    const out = [], body = '#a44a30', dark = shade(body, -0.32), trim = '#e2c070', roof = '#5a4a44', iron = PAL.iron;
    // Running gear first: bogies, truss, couplers.
    out.push(rect(2, 228, 26, 12, P(iron), 3), rect(W - 28, 228, 26, 12, P(iron), 3));
    out.push(pathD('M250,240 L330,270 L470,270 L550,240', S(O, 7)), pathD('M250,240 L330,270 L470,270 L550,240', S(C.ironLight, 2.5)));
    out.push(rect(350, 238, 100, 30, P('#5a4636'), 3), line(400, 240, 400, 266, { strokeWidth: 2 }), rect(353, 256, 94, 10, F(PAL.black, 0.25)));
    for (const bx of [150, W - 150]) {
      out.push(rect(bx - 74, 256, 148, 12, P(iron), 4));
      out.push(ironWheel(bx - 42, 268, 29), ironWheel(bx + 42, 268, 29));
      out.push(rect(bx - 20, 244, 40, 16, P(C.ironDark), 3));
    }
    // End platforms with railings and steps.
    for (const s of [0, 1]) {
      const x = s ? W - 30 : 6;
      out.push(rect(x, 150, 24, 5, P(iron, 2.5), 2), line(x + 4, 154, x + 4, 222, { strokeWidth: 6 }), line(x + 4, 154, x + 4, 222, { stroke: C.ironLight, strokeWidth: 2 }), line(x + 20, 154, x + 20, 222, { strokeWidth: 6 }), line(x + 20, 154, x + 20, 222, { stroke: C.ironLight, strokeWidth: 2 }), rect(x, 184, 24, 5, P(iron, 2.5), 2));
    }
    out.push(rect(4, 220, W - 8, 20, P(C.ironDark, 4), 3), hlLine(14, 225, 300, 225, 2.5, 0.2));
    // Body.
    out.push(rect(30, 24, W - 60, 198, P(body, 4), 3));
    out.push(rect(33, 176, W - 66, 43, F(dark, 0.4)), rect(W - 110, 27, 77, 192, F(dark, 0.25)));
    for (let x = 122; x < W - 110; x += 24) out.push(line(x, 146, x, 218, { stroke: dark, strokeWidth: 2 }));
    out.push(rect(30, 128, W - 60, 14, P(trim), 2), rect(32, 136, W - 64, 4, F(shade(trim, -0.35), 0.5)));
    out.push(rect(30, 30, W - 60, 12, P(shade(body, -0.18)), 1));
    // Windows: cream frames, some blinds half drawn.
    for (let i = 0; i < 6; i++) {
      const x = 132 + i * 92;
      out.push(rect(x, 52, 72, 66, P(C.cream), 3));
      out.push(rect(x + 7, 59, 58, 52, P(c.lin([[0, '#cfeaf2'], [1, '#6aa6c0']], 0, 0, 1, 1), 2.5), 2));
      const bl = [20, 0, 30, 12, 0, 24][i];
      if (bl) out.push(rect(x + 8.5, 60.5, 55, bl, F('#5a7a5a')), line(x + 8, 60 + bl, x + 64, 60 + bl, { strokeWidth: 2 }));
      out.push(line(x + 16, 98, x + 34, 68, { stroke: '#fff', strokeWidth: 3, opacity: 0.6 }), line(x + 28, 100, x + 40, 80, { stroke: '#fff', strokeWidth: 2, opacity: 0.5 }));
    }
    // Doors at both ends.
    for (const x of [44, W - 110]) {
      out.push(rect(x, 48, 66, 172, P(shade(body, -0.12)), 3), rect(x + 8, 150, 50, 60, S(dark, 2.5), 2));
      out.push(rect(x + 12, 60, 42, 58, P(c.lin([[0, '#cfeaf2'], [1, '#6aa6c0']], 0, 0, 1, 1), 2.5), 2), line(x + 20, 104, x + 34, 78, { stroke: '#fff', strokeWidth: 3, opacity: 0.6 }));
      out.push(circle(x + (x < 400 ? 56 : 10), 136, 4.5, P(PAL.brass, 2)));
    }
    // Flat roof: its top edge is the walkable surface, right at the top of the canvas.
    out.push(rect(4, 4, W - 8, 24, P(roof, 4), 5), rect(7, 19, W - 14, 7, F(PAL.black, 0.3), 2), hlLine(16, 9.5, 420, 9.5, 3, 0.22));
    for (let x = 60; x < W - 20; x += 85) out.push(line(x, 7, x, 26, { stroke: shade(roof, -0.4), strokeWidth: 2 }));
    // Lamp on the leading (right) end.
    out.push(rect(W - 24, 96, 14, 20, P(PAL.brass, 2.5), 3), rect(W - 21, 100, 8, 11, F(PAL.fireCore)), rect(W - 21, 90, 8, 7, P(iron, 2), 1));
    return out;
  }),

  box('piano', 2.4, 1.6, (c, W, H) => {
    const out = [], col = C.walnut, dark = shade(col, -0.38), light = shade(col, 0.2);
    // Legs, pedals and base.
    out.push(rect(7, 104, 17, H - 107, P(col), 4), rect(W - 24, 104, 17, H - 107, P(col), 4));
    out.push(rect(104, H - 14, 9, 11, P(PAL.brass, 2), 2), rect(127, H - 14, 9, 11, P(PAL.brass, 2), 2));
    out.push(rect(12, 110, W - 24, H - 124, P(col), 2), rect(30, 120, W - 60, H - 144, P(shade(col, -0.14), 2.5), 3), rect(14, H - 30, W - 28, 14, F(dark, 0.4)));
    // Upper cabinet with a fretwork panel and two candle sconces.
    out.push(rect(8, 24, W - 16, 70, P(col), 3), rect(W - 52, 27, 41, 64, F(dark, 0.35)));
    out.push(rect(34, 36, W - 68, 46, P(light, 2.5), 4));
    out.push(pathD('M120,44 q-22,0 -22,15 q0,15 22,15 q22,0 22,-15 q0,-15 -22,-15 Z M98,59 h-44 M142,59 h44 M70,48 q-10,11 0,22 M170,48 q10,11 0,22', S(dark, 2.5)));
    for (const x of [22, W - 22]) out.push(rect(x - 3, 50, 6, 15, P(PAL.white, 2), 1), rect(x - 7, 64, 14, 5, P(PAL.brass, 2), 2), flame(c, x, 51, 8, 13, { sw: 1.8 }));
    // Keyboard.
    out.push(rect(3, 90, W - 6, 24, P(light), 3), rect(5, 107, W - 10, 5, F(dark, 0.4)));
    out.push(rect(14, 93, W - 28, 13, P(PAL.white, 2.5), 1));
    for (let x = 14 + 9.63; x < W - 16; x += 9.63) out.push(line(x, 94, x, 105, { stroke: O, strokeWidth: 1.2, opacity: 0.7 }));
    for (let i = 0; i < 21; i++) if (![2, 6, 9, 13, 16, 20].includes(i)) out.push(rect(14 + (i + 1) * 9.63 - 2.8, 93.5, 5.6, 7.5, F(PAL.black)));
    // Lid, then the eye-bolt the rope goes through.
    out.push(rect(3, 17, W - 6, 11, P(light), 3), hlLine(10, 21, 110, 21, 2.5, 0.35));
    out.push(hangRing(W / 2));
    return out;
  }),

  box('cactus', 1.0, 2.2, (c, W, H) => {
    const out = [], col = C.cactus, dark = shade(col, -0.32), r = c.r;
    const parts = [[`M50,${H - 22} L50,20`, 28, col], ['M40,138 L17,138 L17,84', 17, col], ['M60,108 L83,108 L83,50', 17, col]];
    // Spines first so they poke out from behind the silhouette.
    const spine = (x, y, dx, dy) => line(x, y, x + dx, y + dy, { stroke: O, strokeWidth: 1.6 });
    for (let y = 16; y < H - 10; y += 15) out.push(spine(35, y, -6, -3), spine(65, y + 7, 6, -3));
    for (let y = 84; y < 132; y += 13) out.push(spine(8, y, -5, -3));
    for (let y = 52; y < 104; y += 13) out.push(spine(92, y, 5, -3));
    out.push(spine(17, 74, -4, -6), spine(83, 40, 4, -6), spine(12, 147, -5, 4), spine(88, 117, 5, 4));
    out.push(tubes(parts));
    // Shade side and ribs.
    out.push(pathD(`M58,${H - 16} L58,22`, S(dark, 10, 0.4)), pathD('M88,104 L88,52', S(dark, 5, 0.4)), pathD('M22,134 L22,86', S(dark, 5, 0.4)), pathD('M20,143 L40,143 M62,113 L84,113', S(dark, 5, 0.35)));
    out.push(pathD(`M43,${H - 16} L43,24 M51,${H - 16} L51,16 M14,128 L14,86 M80,100 L80,52`, S(dark, 2, 0.8)));
    out.push(pathD('M40,30 L40,96', S('#fff', 3, 0.3)));
    for (let i = 0; i < 9; i++) { const y = 30 + i * 20; out.push(pathD(`M${47 + (i % 2) * 8},${y} l-3,-3 m3,3 l3,-3`, S(C.cream, 1.5, 0.9))); }
    out.push(pathD(`M22,${H - 3} Q30,${H - 15} 50,${H - 13} Q70,${H - 15} 78,${H - 3} Z`, P('#c8a06a')), pathD(`M36,${H - 8} h10 M56,${H - 7} h12`, S(shade('#c8a06a', -0.3), 2)));
    // Flowers: the one soft thing on it.
    for (const [x, y] of [[50, 9], [83, 42]]) { for (const a of [-60, 0, 60]) out.push(ellipse(x, y - 1, 3.6, 6, { ...P('#f0a0b8', 1.8), transform: `rotate(${a} ${x} ${y + 3})` })); out.push(circle(x, y + 2, 2.4, F(PAL.yellow))); }
    return out;
  }),

  box('mine_support', 0.4, 3.0, (c, W, H) => {
    const col = '#a58866', dark = shade(col, -0.36), r = c.r, out = [];
    const L1 = [], R1 = [];
    for (let y = 16; y <= H - 3; y += (H - 19) / 8) { L1.push([6 + r.range(-1.5, 1.5), y]); R1.unshift([W - 6 + r.range(-1.5, 1.5), y]); }
    const pts = [...L1, ...R1], clip = c.clip(poly(pts));
    out.push(poly(pts, F(col)));
    out.push(g([rect(W * 0.6, 0, W, H, F(dark, 0.38)),
      // Bark left on in strips, axe cuts, a long split.
      pathD('M6,40 q7,20 2,46 l-6,0 Z M36,150 q-8,22 -3,52 l6,0 Z M6,232 q6,18 2,36 l-6,0 Z', F('#6a4a30', 0.9))], { clipPath: clip }));
    out.push(pathD('M12,108 l8,5 l-8,5 M12,124 l8,5 l-8,5 M22,210 l8,5 l-8,5', S(dark, 2)));
    out.push(K.crack(c, 22, 30, 4, 70, shade(col, -0.5), 5, 2), K.crack(c, 18, 236, -2, 50, shade(col, -0.5), 4, 2));
    out.push(poly(pts, P('none')));
    out.push(hlLine(10.5, 24, 10.5, 96, 2.5, 0.3));
    // Header block and wedge: this is what the roof sits on.
    out.push(poly([[4, 20], [14, 20], [10, 30]], P(PAL.woodDark, 2.5)), poly([[W - 4, 20], [W - 14, 20], [W - 10, 30]], P(PAL.woodDark, 2.5)));
    out.push(timber(c, 3, 3, W - 6, 18, shade(col, -0.12)));
    out.push(pathD('M15,54 v12 M25,54 v12', S(O, 5)), pathD('M15,54 v12 M25,54 v12 M15,54 h10', S(C.ironLight, 2)));
    return out;
  }),
];
