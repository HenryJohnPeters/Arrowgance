// Far-future props: dark steel panels with cyan and magenta glow strips.
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, skull, bolt, hazard, warnDiamond, glowBar, halo, neon, sparkle } = K;
const E = ERA.future;
const STEEL = C.fsteel, PANEL = C.fpanel, LIGHT = C.flight, CYAN = C.cyan, MAG = C.magenta, WARN = C.warn;

/** Dark steel cap/plate with the standard shade + highlight. */
function plate(x, y, w, h, col = STEEL, r = 4, sw = 3) {
  return rect(x, y, w, h, P(col, sw), r) + rect(x + 2, y + h * 0.62, w - 4, h * 0.38 - 2, F(PAL.black, 0.28), Math.max(1, r - 2)) + hlLine(x + 6, y + 4.5, x + Math.min(w * 0.45, 70), y + 4.5, 2, 0.3);
}
/** Six-armed snowflake: the Cryo mark. */
function snowflake(cx, cy, r, col = '#fff', w = 3) {
  const out = [];
  for (let i = 0; i < 6; i++) {
    const a = i * Math.PI / 3 + Math.PI / 6, ux = Math.cos(a), uy = Math.sin(a);
    out.push(`M${n(cx)},${n(cy)} L${n(cx + ux * r)},${n(cy + uy * r)}`);
    for (const s of [-1, 1]) { const b = a + s * 0.9; out.push(`M${n(cx + ux * r * 0.6)},${n(cy + uy * r * 0.6)} l${n(Math.cos(b) * r * 0.32)},${n(Math.sin(b) * r * 0.32)}`); }
  }
  return pathD(out.join(' '), S(col, w));
}

module.exports = [
  box('power_cell', 0.8, 1.2, (c, W, H) => {
    const out = [];
    out.push(halo(c, W / 2, H / 2, 46, CYAN, 0.55));
    // Glowing core between two caps.
    out.push(rect(10, 22, W - 20, H - 44, P(c.lin([[0, '#1a8a9a'], [0.5, '#d8fffa'], [1, '#1a8a9a']], 0, 0, 1, 0)), 3));
    out.push(polyline([[18, 34], [26, 44], [20, 52], [28, 62]], S('#fff', 2, 0.9)), polyline([[62, 60], [54, 70], [60, 78], [52, 88]], S('#fff', 2, 0.9)));
    out.push(rect(6, 26, 7, H - 52, P(STEEL, 2.5), 2), rect(W - 13, 26, 7, H - 52, P(STEEL, 2.5), 2));
    out.push(bolt(W / 2, H / 2, 46, WARN, 3));
    out.push(plate(5, 3, W - 10, 25, STEEL, 6), plate(5, H - 28, W - 10, 25, STEEL, 6));
    out.push(hazard(c, 5, 19, W - 10, 10, { step: 8 }), hazard(c, 5, H - 29, W - 10, 10, { step: 8 }));
    out.push(glowBar(26, 9, W - 52, 4, CYAN), glowBar(26, H - 12, W - 52, 4, CYAN));
    // It is not stable: arcs escaping round the seals.
    out.push(polyline([[8, 34], [3, 40], [9, 44], [4, 50]], S('#fff', 2)), polyline([[W - 8, 74], [W - 3, 80], [W - 9, 84], [W - 4, 90]], S('#fff', 2)));
    return out;
  }),

  box('coolant_tank', 1.2, 1.8, (c, W, H) => {
    const out = [], shell = '#dbe8f0', dark = '#8aa4ba', ice = '#bfe8ff';
    out.push(rect(46, 3, 28, 14, P(STEEL), 3), rect(36, 8, 48, 6, P(LIGHT, 2.5), 3));
    out.push(tube(`M${W - 14},40 L${W - 7},40 L${W - 7},150 L${W - 16},150`, 5, '#5ab4e8'));
    out.push(rect(8, 14, W - 20, H - 30, P(shell), 22));
    out.push(pathD(`M70,17 Q${W - 14},18 ${W - 14},40 L${W - 14},140 Q${W - 14},160 86,162 Q96,100 70,17 Z`, F(dark, 0.4)));
    // Sight glass with coolant and bubbles.
    out.push(rect(22, 52, 22, 92, P(c.lin([[0, '#e8fbff'], [0.3, '#7ad0f8'], [1, '#2a7ad0']]), 2.5), 11));
    out.push(circle(33, 100, 3.5, S('#fff', 1.5, 0.9)), circle(30, 120, 2.5, S('#fff', 1.5, 0.9)), circle(36, 78, 2.5, S('#fff', 1.5, 0.9)), line(27, 60, 27, 86, { stroke: '#fff', strokeWidth: 2, opacity: 0.7 }));
    // Cryo mark.
    out.push(circle(74, 92, 23, P('#2a6ac0')), snowflake(74, 92, 17, '#fff', 3));
    // Band with icicles, frost creeping up from the base.
    out.push(rect(6, 34, W - 16, 10, P('#6a9cc8'), 3));
    for (const [x, l] of [[18, 12], [29, 20], [52, 9], [61, 15], [88, 18], [99, 10]]) out.push(poly([[x - 5, 43], [x + 5, 43], [x, 43 + l]], P('#f2fbff', 2)));
    out.push(pathD(`M10,150 Q16,134 26,142 Q34,128 46,140 Q56,130 66,142 Q78,132 88,142 Q98,134 ${W - 13},148 L${W - 13},162 L10,162 Z`, P('#f2fbff', 2.5)));
    out.push(plate(3, H - 22, W - 6, 19, STEEL, 3), glowBar(18, H - 12, W - 36, 4, '#7ad8ff'));
    out.push(hl('M17,40 L17,26 Q22,19 34,18', 3, 0.7));
    out.push(sparkle(98, 62, 7), sparkle(20, 154, 6));
    return out;
  }),

  box('container', 3.2, 2.0, (c, W, H) => {
    const out = [], col = STEEL, dark = shade(col, -0.35);
    out.push(rect(4, 15, W - 8, H - 19, P(col, 4), 5));
    // Corrugation.
    for (let x = 34; x < W - 100; x += 22) out.push(rect(x, 34, 9, H - 56, F(PAL.black, 0.25), 2), line(x - 2, 36, x - 2, H - 24, { stroke: LIGHT, strokeWidth: 1.5, opacity: 0.6 }));
    out.push(rect(6, 130, W - 12, 50, F(PAL.black, 0.18)));
    // Magenta ID band with block glyphs (not text).
    out.push(rect(30, 92, 180, 30, P(MAG, 2.5), 2));
    for (const [x, w] of [[38, 14], [56, 6], [66, 22], [94, 6], [104, 12], [122, 28], [156, 8], [170, 18], [194, 8]]) out.push(rect(x, 99, w, 16, F('#fff', 0.85)));
    // Door end (right) with lock bars and a status light.
    out.push(rect(W - 92, 30, 76, H - 50, P(shade(col, 0.08), 2.5), 2), line(W - 54, 32, W - 54, H - 22, { strokeWidth: 2.5 }));
    for (const x of [W - 74, W - 34]) out.push(rect(x - 2.5, 36, 5, H - 62, P(LIGHT, 2), 2), rect(x - 6, 96, 12, 8, P(LIGHT, 2), 2));
    out.push(halo(c, W - 54, 54, 14, CYAN, 0.7), circle(W - 54, 54, 5, P(CYAN, 2)));
    out.push(hazard(c, W - 92, H - 34, 76, 12, { step: 9 }));
    // Frame rails and corner castings.
    out.push(plate(4, 15, W - 8, 18, shade(col, 0.12), 4, 4), plate(4, H - 22, W - 8, 18, shade(col, -0.1), 4, 4));
    out.push(glowBar(26, H - 15, 150, 4, CYAN));
    for (const [x, y] of [[4, 15], [W - 26, 15], [4, H - 26], [W - 26, H - 26]]) out.push(rect(x, y, 22, 22, P(LIGHT), 3), rect(x + 7, y + 7, 8, 8, F(O), 2));
    // Mag-clamp plate at top centre for the crane cable.
    out.push(rect(126, 3, 68, 16, P(LIGHT), 4), glowBar(138, 9, 44, 4, CYAN), rect(152, 3, 16, 5, P(dark, 2), 1));
    out.push(hl('M12,38 L12,120', 3, 0.25));
    return out;
  }),

  box('hover_pad', 3.0, 0.4, (c, W, H) => {
    const out = [];
    // Lift glow under the emitters.
    for (const x of [62, 150, 238]) out.push(rect(x - 30, 26, 60, 13, { fill: c.lin([[0, CYAN, 0.75], [1, CYAN, 0]]) }, 4));
    out.push(poly([[16, 14], [W - 16, 14], [W - 40, 30], [40, 30]], P(PANEL)), poly([[150, 16], [W - 20, 16], [W - 42, 28], [150, 28]], F(PAL.black, 0.3)));
    for (const x of [62, 150, 238]) out.push(glowBar(x - 22, 27, 44, 5, CYAN));
    // Flat deck: its top edge is the walkable surface at the very top of the canvas.
    out.push(rect(3, 3, W - 6, 14, P(LIGHT), 3), rect(5, 11.5, W - 10, 4, F(PAL.black, 0.25)), hlLine(10, 6.5, 120, 6.5, 2, 0.4));
    for (let x = 60; x < W - 40; x += 30) out.push(line(x, 8, x + 12, 8, { stroke: shade(LIGHT, -0.4), strokeWidth: 2 }));
    out.push(rect(6, 6, 20, 8, P(WARN, 2), 2), rect(W - 26, 6, 20, 8, P(MAG, 2), 2));
    return out;
  }),

  box('glass_tube', 1.0, 3.0, (c, W, H) => {
    const out = [];
    const fill = c.lin([[0, '#9aeef0', 0.75], [0.2, '#c8fbff', 0.35], [0.55, '#c8fbff', 0.12], [0.85, '#7ad8e8', 0.4], [1, '#4ab8d0', 0.75]], 0, 0, 1, 0);
    out.push(rect(9, 20, W - 18, H - 40, P(fill), 2));
    out.push(line(20, 34, 20, 136, { stroke: '#fff', strokeWidth: 5, opacity: 0.7 }), line(29, 44, 29, 96, { stroke: '#fff', strokeWidth: 2.5, opacity: 0.6 }), line(20, 166, 20, 262, { stroke: '#fff', strokeWidth: 5, opacity: 0.55 }), line(W - 20, 60, W - 20, 240, { stroke: '#fff', strokeWidth: 2.5, opacity: 0.4 }));
    out.push(rect(6, 144, W - 12, 10, P(LIGHT, 2.5), 3));
    out.push(plate(3, 3, W - 6, 21, STEEL, 4), plate(3, H - 24, W - 6, 21, STEEL, 4));
    out.push(glowBar(16, 11, W - 32, 4, CYAN), glowBar(16, H - 16, W - 32, 4, CYAN));
    return out;
  }),

  box('server_rack', 1.0, 2.2, (c, W, H) => {
    const out = [], r = c.r, leds = [CYAN, MAG, '#7af07a', WARN, CYAN, CYAN];
    out.push(rect(3, 3, W - 6, H - 6, P(PANEL), 4), rect(W - 16, 5, 11, H - 10, F(PAL.black, 0.3), 2));
    out.push(glowBar(22, 9, W - 44, 4, MAG));
    for (let i = 0; i < 6; i++) {
      const y = 20 + i * 28;
      out.push(rect(10, y, W - 20, 23, P(STEEL, 2.5), 2), rect(12, y + 15, W - 24, 6, F(PAL.black, 0.3)));
      for (let k = 0; k < 4; k++) { const col = leds[Math.floor(r.range(0, leds.length))]; out.push(rect(15 + k * 8, y + 5, 5, 5, F(col), 1), rect(13.5 + k * 8, y + 3.5, 8, 8, F(col, 0.3), 2)); }
      for (let k = 0; k < 5; k++) out.push(line(54 + k * 6, y + 5, 54 + k * 6, y + 12, { stroke: O, strokeWidth: 2 }));
      out.push(rect(15, y + 15.5, 30 + ((i * 17) % 28), 3, F(CYAN, 0.9), 1.5));
    }
    // Power stage at the bottom: the live part.
    out.push(rect(10, 190, W - 20, 22, P(shade(STEEL, -0.2), 2.5), 2));
    out.push(poly([[20, 208], [32, 192], [44, 208]], P(WARN, 2)), bolt(32, 202.5, 11, PAL.black, 0));
    out.push(tube('M62,201 q10,-10 20,0', 3, MAG, 2), circle(62, 201, 3.5, P(LIGHT, 2)), circle(82, 201, 3.5, P(LIGHT, 2)));
    out.push(hl('M7.5,10 L7.5,120', 2.5, 0.25));
    return out;
  }),

  box('drone_dock', 1.6, 0.6, (c, W, H) => {
    const out = [];
    // Charging field between the prongs.
    out.push(rect(44, 6, 72, 32, { fill: c.lin([[0, CYAN, 0], [1, CYAN, 0.6]]) }, 3));
    out.push(neon('M50,14 Q80,42 110,14', CYAN, 3));
    for (const s of [0, 1]) {
      const x = s ? W - 44 : 28;
      out.push(rect(x, 4, 16, 36, P(LIGHT), 4), rect(x + (s ? 0 : 9), 6, 7, 32, F(PAL.black, s ? 0 : 0.25), 2), rect(x + (s ? -6 : 16), 10, 6, 10, P(STEEL, 2.5), 2));
      out.push(halo(c, x + 8, 11, 9, MAG, 0.7), circle(x + 8, 11, 3.5, P(MAG, 1.5)));
    }
    out.push(poly([[14, 36], [W - 14, 36], [W - 3, H - 3], [3, H - 3]], P(STEEL)), poly([[86, 38], [W - 16, 38], [W - 6, H - 5], [86, H - 5]], F(PAL.black, 0.28)));
    out.push(ellipse(80, 37, 30, 5, P(PANEL, 2.5)), ellipse(80, 36.5, 20, 2.5, F(CYAN, 0.9)));
    out.push(glowBar(38, 46, W - 76, 5, CYAN), hl('M18,41 h40', 2, 0.3));
    return out;
  }),

  box('robot_arm', 3.6, 0.5, (c, W, H) => {
    const out = [], shell = '#9aa8ba', dark = shade(shell, -0.38);
    // Arm casing between two square joint housings.
    out.push(rect(40, 10, W - 80, H - 20, P(shell), 3), rect(42, 29, W - 84, 9, F(dark, 0.4)), hlLine(56, 14, 190, 14, 2.5, 0.5));
    out.push(hazard(c, 218, 10, 46, H - 20, { step: 9 }));
    out.push(glowBar(66, 30, 110, 4, CYAN));
    // Hydraulic ram along the top.
    out.push(rect(70, 5, 96, 11, P(STEEL, 2.5), 3), rect(166, 8, 62, 5, P(C.chrome, 2), 1), rect(226, 5, 12, 11, P(STEEL, 2.5), 2));
    out.push(tube('M276,40 q14,8 28,0', 3, PANEL, 2));
    for (const x of [3, W - 49]) {
      out.push(plate(x, 3, 46, H - 6, STEEL, 6));
      out.push(circle(x + 23, H / 2, 14, P(LIGHT)), circle(x + 23, H / 2, 6, P(PANEL, 2.5)), circle(x + 23, H / 2, 2, F(CYAN)));
      for (let i = 0; i < 6; i++) { const a = i * Math.PI / 3; out.push(circle(x + 23 + Math.cos(a) * 10, H / 2 + Math.sin(a) * 10, 1.4, { fill: O })); }
    }
    return out;
  }),

  box('flying_car', 3.8, 1.3, (c, W, H) => {
    const out = [], col = '#2c5a9a', dark = shade(col, -0.4), light = shade(col, 0.25);
    // Lift pods and their wash.
    for (const x of [86, 290]) {
      out.push(rect(x - 38, 104, 76, 24, { fill: c.lin([[0, CYAN, 0.8], [1, CYAN, 0]]) }, 6));
      out.push(rect(x - 44, 86, 88, 22, P(PANEL), 10), glowBar(x - 32, 102, 64, 5, CYAN), hlLine(x - 34, 91, x, 91, 2, 0.25));
    }
    // Tail fin.
    out.push(poly([[10, 54], [4, 6], [44, 6], [78, 46]], P(col)), poly([[26, 8], [44, 8], [76, 46], [50, 48]], F(dark, 0.4)), glowBar(12, 12, 24, 4, MAG));
    const body = `M6,70 Q4,50 30,46 L112,40 Q160,34 210,36 L300,44 L352,56 Q${W - 4},62 ${W - 6},78 Q${W - 8},92 350,94 L40,98 Q8,96 6,70 Z`, clip = c.clip(pathD(body));
    // Bubble canopy.
    out.push(pathD('M122,42 Q158,4 212,4 Q262,6 292,44 Z', P(c.lin([[0, '#d8fffa', 0.9], [1, '#38c8d8', 0.75]], 0, 0, 1, 1))));
    out.push(pathD('M150,36 Q170,14 204,10', S('#fff', 4, 0.7)), pathD('M214,4 L218,42', S(O, 2.5)));
    out.push(pathD(body, F(col)));
    out.push(g([rect(0, 76, W, 30, F(dark, 0.5)), pathD(`M30,48 L112,42 Q160,36 210,38 L300,46 L352,58`, S(light, 5, 0.8)),
      pathD(`M0,72 L${W},76`, S(MAG, 4)), pathD(`M0,72 L${W},76`, S('#fff', 1.2, 0.7))], { clipPath: clip }));
    out.push(pathD(body, P('none')));
    // Fuel cell behind a hazard frame: what goes up when it is wrecked.
    out.push(hazard(c, 50, 54, 58, 14, { step: 7 }), halo(c, 79, 61, 16, WARN, 0.8), rect(62, 56.5, 34, 9, P('#fff0a0', 2), 4.5));
    out.push(pathD('M232,48 L236,92 M158,44 L158,94', S(dark, 2)));
    out.push(halo(c, W - 12, 72, 16, '#d8fffa', 0.8), rect(W - 22, 66, 14, 10, P('#d8fffa', 2), 5));
    out.push(glowBar(6, 60, 5, 22, MAG));
    return out;
  }),

  box('mirror_panel', 0.3, 2.4, (c, W, H) => {
    const out = [];
    const fill = c.lin([[0, '#ffffff'], [0.3, '#bfe0f6'], [0.48, '#ffffff'], [0.7, '#cfc0f4'], [1, '#8ae0ec']], 0, 0, 1, 1);
    out.push(rect(6.5, 12, W - 13, H - 24, P(fill, 2.5), 1));
    const clip = c.clip(rect(8, 13, W - 16, H - 26));
    out.push(g([poly([[0, 70], [30, 30], [30, 44], [0, 84]], F('#fff', 0.85)), poly([[0, 150], [30, 110], [30, 116], [0, 156]], F('#fff', 0.7)), poly([[0, 206], [30, 166], [30, 184], [0, 224]], F('#fff', 0.6)),
      line(W / 2 + 3, 14, W / 2 + 3, H - 14, { stroke: '#6a9ad0', strokeWidth: 1.5, opacity: 0.5 })], { clipPath: clip }));
    out.push(rect(6.5, 12, W - 13, H - 24, P('none', 2.5), 1));
    out.push(rect(2.5, 2.5, W - 5, 13, P(STEEL, 2.5), 3), rect(2.5, H - 15.5, W - 5, 13, P(STEEL, 2.5), 3));
    out.push(rect(8, 6, W - 16, 4, F(CYAN), 2), rect(8, H - 10, W - 16, 4, F(MAG), 2));
    out.push(sparkle(11, 60, 7), sparkle(19, 170, 5));
    return out;
  }),

  box('plasma_barrel', 0.9, 1.2, (c, W, H) => {
    const out = [];
    out.push(halo(c, W / 2, H / 2, 50, MAG, 0.5));
    out.push(rect(9, 24, W - 18, H - 48, P(c.rad([[0, '#ffffff'], [0.25, '#ffc0e0'], [0.6, MAG], [1, '#5a1a6a']], 0.5, 0.5, 0.62)), 4));
    // Plasma tendrils round a white-hot core.
    out.push(pathD('M45,60 C30,50 26,38 34,32 M45,60 C62,54 68,40 60,32 M45,60 C30,68 24,82 32,90 M45,60 C60,70 66,82 58,90 M45,60 C24,58 18,64 16,72 M45,60 C66,60 72,54 74,46', S('#fff', 2.2, 0.85)));
    out.push(circle(45, 60, 9, F('#fff')), circle(45, 60, 14, F('#fff', 0.35)));
    out.push(rect(5, 26, 8, H - 52, P(STEEL, 2.5), 2), rect(W - 13, 26, 8, H - 52, P(STEEL, 2.5), 2));
    out.push(plate(3, 3, W - 6, 26, STEEL, 7), plate(3, H - 29, W - 6, 26, STEEL, 7));
    out.push(hazard(c, 3, 20, W - 6, 10, { step: 8 }), hazard(c, 3, H - 30, W - 6, 10, { step: 8 }));
    out.push(poly([[36, 18], [45, 4.5], [54, 18]], P(WARN, 2)), line(45, 9, 45, 13.5, { stroke: PAL.black, strokeWidth: 2.2 }), circle(45, 15.8, 1.2, F(PAL.black)));
    out.push(glowBar(24, H - 13, W - 48, 4, MAG));
    return out;
  }),

  box('cryo_pod', 1.4, 2.6, (c, W, H) => {
    const out = [];
    // Coolant line up the back.
    out.push(tube(`M${W - 12},60 L${W - 6},60 L${W - 6},206 L${W - 14},206`, 4, '#5ab4e8', 2.5));
    // Window: tinted but see-through, the occupant is drawn behind it.
    out.push(rect(13, 36, W - 26, 182, P(c.lin([[0, '#e4fbff', 0.42], [0.5, '#bfe8ff', 0.14], [1, '#7ac8f0', 0.4]], 0, 0, 1, 1)), 4));
    const clip = c.clip(rect(14.5, 37.5, W - 29, 179, {}, 3));
    out.push(g([
      // Frost creeping in from the corners.
      pathD('M10,220 L10,170 Q22,186 28,202 Q46,204 62,220 Z', F('#fff', 0.8)), pathD(`M${W - 10},220 L${W - 10},180 Q${W - 24},192 ${W - 30},206 Q${W - 44},208 ${W - 56},220 Z`, F('#fff', 0.8)),
      pathD('M10,30 L10,74 Q22,60 26,50 Q40,48 54,30 Z', F('#fff', 0.75)), pathD(`M${W - 10},30 L${W - 10},62 Q${W - 20},52 ${W - 24},46 Q${W - 34},44 ${W - 44},30 Z`, F('#fff', 0.7)),
      poly([[26, 150], [70, 60], [84, 60], [40, 150]], F('#fff', 0.3)), poly([[52, 160], [92, 78], [98, 78], [58, 160]], F('#fff', 0.22)),
    ], { clipPath: clip }));
    out.push(sparkle(34, 186, 7), sparkle(104, 60, 6), sparkle(100, 194, 5));
    // Retaining straps: this is a cage.
    for (const y of [96, 166]) out.push(rect(8, y, W - 16, 8, P(LIGHT, 2.5), 3), studs([[16, y + 4], [W - 16, y + 4]], 2, C.chrome));
    out.push(rect(6, 34, 11, 186, P(STEEL), 3), rect(W - 17, 34, 11, 186, P(STEEL), 3));
    // Domed cap.
    out.push(pathD(`M5,40 Q5,3 ${W / 2},3 Q${W - 5},3 ${W - 5},40 Z`, P(STEEL)), pathD(`M84,6 Q${W - 8},10 ${W - 8},38 L96,38 Q100,20 84,6 Z`, F(PAL.black, 0.28)));
    out.push(glowBar(38, 24, W - 76, 5, CYAN), hl('M14,30 Q18,12 50,8', 3, 0.3));
    // Base with the controls.
    out.push(plate(3, 214, W - 6, H - 217, STEEL, 5));
    out.push(rect(14, 223, 44, 24, P('#12303c', 2.5), 3), circle(36, 235, 9, F('#2a6ac0')), snowflake(36, 235, 7.5, '#fff', 1.8));
    out.push(circle(76, 229, 4.5, P(MAG, 2)), circle(92, 229, 4.5, P(CYAN, 2)), rect(70, 239, 54, 5, F(O, 0.6), 2), glowBar(72, 240, 30, 3, CYAN, { halo: 2 }));
    out.push(circle(114, 229, 6, P(LIGHT, 2)), line(114, 229, 118, 226, { strokeWidth: 2 }));
    return out;
  }),
];
