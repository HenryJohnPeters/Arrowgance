// Decor drawings, part C: sixties (London 1966, night) and future (New Croydon 2491). See gen_decor.cjs.
const K = require('./env_decor_kit.cjs');
const { L, PAL, ERA, OUTLINE, shade, mix, n, O, PO, RO, CO, EO, F, FR, FC, FE, D, HI, BAR, BARS, G, glow, glowE, grad, clipped, wheel, leaf, frondO, pts2d, clump, slab, label, bloom, MD } = K;
const { rect, circle, ellipse, pathD } = L;

const PINK = ERA.sixties.accent, TEAL = ERA.sixties.b, IRON = '#3e5654', CHROME = '#c8d2dc', CREAM = '#f0e4c4';
const CYAN = ERA.future.accent, MAG = ERA.future.b, STEEL = '#3d4a5e', STEEL2 = '#5a6a80', PANEL = '#2a3446', WARN = '#f0c030';
const SANS = "'DejaVu Sans', Arial, sans-serif";

/** Neon tube: blurred halo + outlined bright tube with a white-hot core. */
function neon(d, col, w = 5) {
  return bloom(pathD(d, { fill: 'none', stroke: col, strokeWidth: w * 3, strokeLinecap: 'round', strokeLinejoin: 'round' }), 5, 0.75) +
    pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: w + 4, strokeLinecap: 'round', strokeLinejoin: 'round' }) +
    pathD(d, { fill: 'none', stroke: col, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round' }) +
    pathD(d, { fill: 'none', stroke: '#fff', strokeWidth: w * 0.35, strokeLinecap: 'round', strokeLinejoin: 'round', opacity: 0.8 });
}
/** Horizontal scanlines over a region (hologram / screen texture). */
function scan(x, y, w, h, col, step = 4, op = 0.25) { let d = ''; for (let yy = y + 1; yy < y + h; yy += step) d += `M${x},${yy} L${x + w},${yy} `; return pathD(d, { stroke: col, strokeWidth: 1.2, opacity: op }); }
/** Hologram projector puck at base centre x, top y. */
function emitter(x, y, w, B, col) {
  return PO(`M${x - w / 2},${B} L${x - w / 2 + 4},${y} L${x + w / 2 - 4},${y} L${x + w / 2},${B}Z`, STEEL, 3) + FR(x + w * 0.1, y + 2, w * 0.34, B - y - 3, '#000', 0.3) +
    RO(x - w * 0.3, y - 4, w * 0.6, 6, col, 2, 2.5) + glowE(x, y - 2, w * 0.6, 8, col, 0.8);
}

// ================================================================== sixties
function street_lamp(W, H, r) {
  const B = H - 3, ir = IRON, lt = shade(IRON, 0.3);
  let s = glow(40, 52, 40, '#ffd27a', 0.7);
  s += PO(`M20,${B} L24,${B - 46} L30,${B - 56} L50,${B - 56} L56,${B - 46} L60,${B}Z`, ir) + D(`M33,${B - 50} L33,${B - 6} M40,${B - 50} L40,${B - 6} M47,${B - 50} L47,${B - 6}`, lt, 2, 0.8);
  s += PO(`M34,${B - 56} L36,100 L44,100 L46,${B - 56}Z`, ir) + D(`M38,${B - 60} L38,110`, lt, 2, 0.7);
  for (const y of [B - 120, 200, 140]) s += RO(31, y, 18, 8, ir, 2, 2.5);
  s += BAR('M18,112 L62,112', 4, ir, 2.5) + CO(18, 112, 4, ir, 2) + CO(62, 112, 4, ir, 2);
  s += PO('M30,100 L50,100 L54,84 L26,84Z', ir, 3);
  const glass = 'M24,84 L56,84 L62,36 L18,36Z';
  s += PO(glass, '#ffe08a') + clipped(glass, rect(0, 30, 80, 60, { fill: grad([[0, '#fff8d8'], [1, '#ffc050']]) }) + D('M40,36 L40,84', ir, 3) + FR(44, 36, 20, 50, '#c88a30', 0.35)) + PO(glass, 'none');
  s += PO('M12,38 L68,38 L58,24 L22,24Z', ir, 3) + PO('M30,24 L50,24 L44,12 L36,12Z', ir, 2.5) + CO(40, 9, 4, ir, 2.5) + D('M20,40 L32,40', lt, 2, 0.6);
  return s;
}
function pillar_box(W, H, r) {
  const B = H - 3, red = '#c8302c';
  let s = RO(8, B - 12, 64, 12, '#2a2a30', 2, 3);
  const body = `M12,34 L68,34 L68,${B - 12} L12,${B - 12}Z`;
  s += PO(body, red) + clipped(body, FR(48, 30, 24, 130, '#000', 0.25) + FR(12, 50, 56, 3, '#000', 0.25)) + PO(body, 'none') + HI(`M18,40 L18,${B - 20}`, 3, 0.4);
  s += PO('M6,34 Q6,14 40,12 Q74,14 74,34Z', red) + RO(4, 30, 72, 8, shade(red, -0.08), 3, 3) + F('M50,14 Q74,16 74,30 L56,30Z', '#000', 0.2) + HI('M14,28 Q18,18 34,16', 2.5, 0.45);
  s += RO(20, 54, 40, 8, '#2a1b12', 2, 2) + FR(22, 50, 36, 4, shade(red, -0.2));
  s += RO(26, 76, 28, 22, CREAM, 1, 2.5) + D('M30,82 L50,82 M30,88 L46,88 M30,93 L48,93', '#5a5a62', 1.6);
  s += CO(40, 116, 4, '#d9a441', 2);
  return s;
}
function scooter(W, H, r) {
  const B = H - 3, body = '#48b0a8', dk = shade(body, -0.3);
  const wh = (x) => CO(x, B - 18, 18, '#2a2a30', 3) + CO(x, B - 18, 8, CHROME, 2.5) + FC(x - 2, B - 20, 2, '#fff');
  let s = wh(42) + wh(146);
  for (const [a, l] of [[-150, 30], [-128, 36], [-105, 40], [-80, 38], [-58, 32]]) {
    const ex = 132 + Math.cos(a * Math.PI / 180) * l, ey = 34 + Math.sin(a * Math.PI / 180) * l;
    s += BAR(`M132,34 L${n(ex)},${n(ey)}`, 2, CHROME, 1.5) + CO(ex, ey, 5.5, CHROME, 2) + FC(ex - 1.5, ey - 1.5, 2, '#fff');
  }
  s += PO(`M134,96 L124,46 L138,40 L150,80 Q160,82 166,94 L160,96Z`, body) + F('M140,48 L150,80 L156,94 L146,94Z', dk, 0.5);
  s += PO(`M122,78 Q150,70 168,${B - 22} L124,${B - 22}Z`, body, 3);
  s += PO(`M16,${B - 22} Q10,62 34,56 L92,54 Q108,60 104,${B - 22}Z`, body) + F(`M70,56 L92,54 Q108,60 104,${B - 22} L70,${B - 22}Z`, dk, 0.4) + HI('M22,74 Q24,62 38,60', 2.5, 0.45);
  s += RO(56, B - 30, 80, 10, CREAM, 2, 3);
  s += RO(30, 44, 62, 12, '#3a2a22', 6, 3) + HI('M38,47 L80,47', 2, 0.35);
  s += BAR('M118,36 L146,32', 4, CHROME, 2.5) + PO('M126,28 L142,28 L146,42 L122,42Z', body, 2.5) + CO(146, 40, 6, '#ffe08a', 2.5) + glow(152, 40, 12, '#fff0b0', 0.6);
  s += CO(70, 70, 7, CREAM, 2) + CO(70, 70, 3, PINK, 1.5);
  return s;
}
function billboard(W, H, r) {
  const sw = 4, B = H - 3, st = '#4a4a54';
  let s = BARS([[`M130,210 L130,${B}`, 14], [`M370,210 L370,${B}`, 14], [`M140,232 L360,${B - 10}`, 6], [`M360,232 L140,${B - 10}`, 6]], st, 3, 'butt');
  s += BAR('M60,226 L440,226', 6, st, 3, 'butt') + BARS([['M70,226 L70,206', 3], ['M250,226 L250,206', 3], ['M430,226 L430,206', 3]], st, 2);
  s += RO(10, 12, 480, 196, '#2a2a34', 4, sw);
  const bd = 'M22,24 L478,24 L478,196 L22,196Z';
  let p = FR(0, 0, 500, 300, '#f4e8cc');
  for (let i = 0; i < 9; i++) p += F(`M250,110 L${n(250 + Math.cos(i * 0.7) * 400)},${n(110 + Math.sin(i * 0.7) * 400)} L${n(250 + Math.cos(i * 0.7 + 0.35) * 400)},${n(110 + Math.sin(i * 0.7 + 0.35) * 400)}Z`, '#f8d8a0', 0.6);
  p += CO(120, 110, 64, PINK, 0) + CO(120, 110, 46, CREAM, 0) + CO(120, 110, 28, TEAL, 0) + FC(120, 110, 12, PINK);
  p += PO('M86,96 L154,96 Q152,140 120,146 Q88,140 86,96Z', '#ffffff', 3) + BAR('M152,106 Q172,108 166,124 Q160,132 148,128', 5, '#ffffff', 3) + EO(120, 96, 34, 6, '#a86a3a', 3) + PO('M70,148 Q120,160 170,148 L166,156 Q120,166 74,156Z', '#ffffff', 3);
  p += D('M108,80 Q100,66 110,56 Q118,46 110,36 M130,80 Q122,66 132,56 Q140,46 132,36', '#ffffff', 4, 0.9);
  p += label(340, 84, 'A NICE CUP', 34, '#2a1b12', { font: SANS, ls: 1 }) + label(340, 124, 'OF TEA', 40, PINK, { font: SANS, ls: 2, stroke: '#2a1b12', strokeWidth: 3 }) + label(340, 162, 'SOLVES MOST THINGS', 18, '#2a1b12', { font: SANS, ls: 1.5, weight: 'normal' });
  p += F('M420,24 L478,24 L478,196 L400,196Z', '#000', 0.1);
  s += clipped(bd, p) + PO(bd, 'none', 3);
  s += neon('M16,18 L484,18 L484,202 L16,202Z', PINK, 4);
  for (const x of [90, 250, 410]) s += BAR(`M${x},226 L${x},240`, 2, st, 1.5) + PO(`M${x - 14},214 L${x + 14},214 L${x + 8},206 L${x - 8},206Z`, st, 2.5);
  return s;
}
function jukebox(W, H, r) {
  const B = H - 3, wd = '#8a3a2a';
  const body = `M8,${B} L8,64 Q8,6 60,6 Q112,6 112,64 L112,${B}Z`;
  let s = glow(60, 70, 60, PINK, 0.4);
  s += PO(body, wd) + clipped(body, FR(84, 0, 40, 180, '#000', 0.25)) + PO(body, 'none');
  s += PO('M22,82 L22,62 Q22,22 60,22 Q98,22 98,62 L98,82Z', '#1a1830', 3) + clipped('M22,82 L22,62 Q22,22 60,22 Q98,22 98,62 L98,82Z', EO(60, 74, 30, 7, '#2a2a30', 1) + EO(60, 66, 30, 7, '#3a3a40', 1) + EO(60, 58, 30, 7, '#2a2a30', 1) + EO(60, 58, 8, 2, PINK, 1) + FR(22, 22, 76, 30, '#ffffff', 0.12));
  s += neon('M16,100 L16,62 Q16,14 60,14 Q104,14 104,62 L104,100', PINK, 4) + neon('M30,84 L30,62 Q30,30 60,30 Q90,30 90,62 L90,84', TEAL, 3);
  s += RO(18, 90, 84, 16, CHROME, 2, 3); for (let i = 0; i < 6; i++) s += RO(24 + i * 13, 94, 9, 8, i % 2 ? PINK : CREAM, 1, 1.5);
  s += RO(18, 112, 84, 52, '#d0b070', 3, 3); for (let x = 26; x < 100; x += 10) s += BAR(`M${x},118 L${x},158`, 3, CHROME, 1.5);
  s += RO(4, B - 10, 112, 10, shade(wd, -0.2), 2, 3) + HI('M14,66 Q14,20 50,12', 2.5, 0.4);
  return s;
}
function bar_stool(W, H, r) {
  const B = H - 3;
  let s = EO(30, B - 4, 18, 4.5, CHROME, 3) + BAR(`M30,30 L30,${B - 6}`, 5, CHROME, 3) + D(`M28,34 L28,${B - 8}`, '#fff', 1.5, 0.7);
  s += circle(30, 72, 15, { fill: 'none', stroke: OUTLINE, strokeWidth: 8, transform: 'translate(30 72) scale(1 0.28) translate(-30 -72)' }) + circle(30, 72, 15, { fill: 'none', stroke: CHROME, strokeWidth: 3.5, transform: 'translate(30 72) scale(1 0.28) translate(-30 -72)' });
  s += RO(10, 26, 40, 8, CHROME, 2, 3) + PO('M4,26 Q4,10 30,8 Q56,10 56,26Z', '#d0302c') + F('M36,9 Q56,10 56,26 L40,26Z', '#000', 0.25) + HI('M12,20 Q16,13 28,12', 2.5, 0.5);
  return s;
}
function traffic_cone(W, H, r) {
  const B = H - 3, or = '#f07a2a';
  let s = RO(3, B - 7, 44, 7, '#2a2a30', 1.5, 2.5);
  const c = `M8,${B - 7} L20,6 Q25,3 30,6 L42,${B - 7}Z`;
  s += PO(c, or, 2.5) + clipped(c, FR(14, 24, 30, 12, '#f4efe4') + FR(10, 46, 34, 7, '#f4efe4') + F(`M27,4 L42,${B - 7} L32,${B - 7}Z`, '#000', 0.22)) + PO(c, 'none', 2.5) + HI('M18,20 L14,48', 2, 0.45);
  return s;
}
function crane(W, H, r) {
  const sw = 4, B = H - 3, y = '#e8b830', yd = shade(y, -0.25), conc = '#a8a59c';
  let s = '';
  s += BAR('M290,22 L586,112 M290,22 L22,132', 2.5, '#2a2a30', 1.5);
  // mast lattice
  const ml = 264, mr = 316; let lat = [[`M${ml},150 L${ml},${B - 30}`, 6], [`M${mr},150 L${mr},${B - 30}`, 6]];
  for (let yy = 160; yy < B - 40; yy += 52) lat.push([`M${ml},${yy} L${mr},${yy + 52}`, 3], [`M${ml},${yy + 52} L${mr},${yy + 52}`, 3]);
  s += BARS(lat, y, 2.5);
  // jib (right) and counter-jib (left)
  let jb = [['M316,112 L588,112', 5], ['M316,138 L588,138', 5], ['M588,112 L588,138', 4]];
  for (let x = 316; x < 580; x += 26) jb.push([`M${x},138 L${x + 13},112 L${x + 26},138`, 2.5]);
  let cj = [['M14,126 L264,126', 6], ['M14,146 L264,146', 6], ['M14,126 L14,146', 5]];
  for (let x = 14; x < 264; x += 25) cj.push([`M${x},146 L${x + 12.5},126 L${x + 25},146`, 2.5]);
  s += BARS(jb, y, 2.5) + BARS(cj, y, 2.5);
  s += BARS([['M290,22 L264,112', 6], ['M290,22 L316,112', 6], ['M272,80 L308,80', 3]], y, 2.5);
  for (const x of [26, 56, 86]) s += slab(x, 148, 28, 48, conc, 3, 2, { hi: false });
  s += RO(250, 106, 80, 46, y, 3, sw) + FR(300, 110, 26, 40, yd, 0.5);
  s += RO(318, 140, 52, 40, y, 3, 3) + RO(328, 146, 34, 18, '#ffe8a0', 2, 2.5) + glow(345, 155, 30, '#ffe080', 0.5) + FR(344, 146, 4, 18, OUTLINE, 0.5);
  s += CO(290, 18, 5, '#e84030', 2.5) + glow(290, 18, 22, '#ff4030', 0.8);
  // trolley, cable, hook and load
  s += RO(458, 136, 30, 12, '#4a4a54', 2, 2.5) + D('M466,148 L466,420 M480,148 L480,420', '#2a2a30', 2);
  s += RO(458, 418, 30, 22, y, 3, 3) + BAR('M473,440 L473,454 Q473,466 462,462', 4, '#4a4a54', 2.5);
  s += D('M466,456 L420,500 M480,456 L526,500', '#2a2a30', 2) + slab(400, 498, 146, 20, '#c8352c', 3, 1) + D('M410,508 L536,508', shade('#c8352c', -0.3), 2) + FC(412, 508, 2.5, OUTLINE) + FC(534, 508, 2.5, OUTLINE);
  s += slab(222, B - 30, 136, 30, conc, sw, 2) + D(`M260,${B - 30} L260,${B} M320,${B - 30} L320,${B}`, shade(conc, -0.3), 2);
  return s;
}
function dustbin(W, H, r) {
  const B = H - 3, m = '#9aa4ae';
  const body = `M10,32 L70,32 L66,${B} L14,${B}Z`;
  let s = PO(body, m) + clipped(body, FR(50, 30, 30, 80, '#000', 0.25) + FR(10, 50, 60, 5, shade(m, -0.3), 0.7) + FR(10, 82, 60, 5, shade(m, -0.3), 0.7) + D(`M22,36 L24,${B - 2} M34,36 L35,${B - 2} M46,36 L46,${B - 2} M58,36 L57,${B - 2}`, shade(m, -0.2), 2, 0.6)) + PO(body, 'none');
  s += BAR('M6,58 L10,58 M70,58 L74,58', 3, m, 2.5) + HI(`M17,38 L19,${B - 8}`, 3, 0.45);
  s += G(PO('M4,28 Q6,14 40,12 Q74,14 76,28Z', shade(m, 0.08)) + F('M48,13 Q74,14 76,28 L56,28Z', '#000', 0.2) + RO(32, 4, 16, 8, m, 3, 2.5) + HI('M12,24 Q16,18 30,16', 2.5, 0.5), 'rotate(-6 40 28)');
  return s;
}
function palm_pot(W, H, r) {
  const B = H - 3, g1 = '#5a9a6a', g2 = '#4a8058';
  let s = BAR('M50,150 Q46,120 52,92', 6, '#8a6a42', 2.5);
  for (const [bx, by, cx, cy, col] of [[6, 128, 20, 70, g2], [94, 124, 82, 66, g2], [12, 64, 28, 40, g1], [88, 60, 74, 38, g1], [36, 10, 40, 40, g1], [66, 12, 62, 42, g2], [50, 6, 50, 40, g1]]) s += frondO(52, 92, cx, cy, bx, by, 13, col, shade(col, -0.35), 2.5);
  const pot = `M22,150 L78,150 L70,${B} L30,${B}Z`;
  s += PO(pot, TEAL) + clipped(pot, FR(58, 148, 30, 60, '#000', 0.25) + FC(34, 170, 2.5, CREAM) + FC(46, 184, 2, CREAM) + FC(60, 166, 2.5, PINK) + FC(40, 160, 1.8, PINK) + FC(62, 186, 2, CREAM)) + PO(pot, 'none');
  s += RO(18, 144, 64, 10, shade(TEAL, 0.12), 2, 3) + HI('M28,160 L32,190', 2.5, 0.4);
  return s;
}

// ================================================================== future
function holo_sign(W, H, r) {
  const B = H - 3;
  let s = F(`M114,${B - 18} L146,${B - 18} L250,112 L10,112Z`, CYAN, 0.12);
  s += glowE(130, 60, 140, 70, CYAN, 0.35);
  const pn = 'M14,8 L246,8 L246,108 L14,108Z';
  s += F(pn, CYAN, 0.18) + clipped(pn, scan(14, 8, 232, 100, CYAN, 4, 0.35) + FR(14, 8, 232, 22, '#ffffff', 0.08));
  s += bloom(pathD(pn, { fill: 'none', stroke: CYAN, strokeWidth: 6 }), 4, 0.8) + pathD(pn, { fill: 'none', stroke: CYAN, strokeWidth: 2.5 }) + pathD('M14,8 L40,8 M14,8 L14,30 M246,108 L220,108 M246,108 L246,86', { fill: 'none', stroke: '#fff', strokeWidth: 3, strokeLinecap: 'round' });
  s += bloom(label(130, 62, 'OPEN 25 HRS', 26, CYAN, { font: SANS, ls: 1 }), 3, 0.9) + label(130, 62, 'OPEN 25 HRS', 26, '#e8fffc', { font: SANS, ls: 1 });
  s += label(130, 90, 'NOODLES · REPAIRS · REGRETS', 11, '#ff8ab8', { font: SANS, ls: 0.5 });
  s += emitter(130, B - 18, 44, B, CYAN);
  return s;
}
function antenna(W, H, r) {
  const B = H - 3, st = STEEL2;
  let s = BAR(`M10,${B - 4} L38,300 M70,${B - 4} L42,300`, 2, '#6a7c94', 1.5);
  s += PO(`M36,40 L44,40 L52,${B - 28} L28,${B - 28}Z`, st, 3) + D(`M38,60 L33,${B - 34}`, '#fff', 2, 0.3);
  let lt = ''; for (let y = 60; y < B - 40; y += 30) { const hw = 4 + (y - 40) / (B - 68) * 8; lt += `M${n(40 - hw)},${y} L${n(40 + hw + 1)},${y + 30} `; } s += pathD(lt, { fill: 'none', stroke: shade(st, -0.35), strokeWidth: 2 });
  s += slab(18, B - 30, 44, 30, STEEL, 3, 2);
  for (const [y, w] of [[80, 30], [116, 24], [150, 18]]) { s += BAR(`M${40 - w},${y} L${40 + w},${y}`, 3, st, 2); for (const x of [40 - w, 40 - w / 2, 40 + w / 2, 40 + w]) s += BAR(`M${x},${y} L${x},${y - 10}`, 2, st, 1.5); }
  s += G(BAR('M0,0 L20,0', 3, st, 2) + PO('M0,-28 Q22,0 0,28 Q-8,0 0,-28Z', '#c8d2dc', 2.5) + F('M2,-20 Q16,0 2,20 Q6,0 2,-20Z', '#8a9ab0', 0.6) + BAR('M4,0 L22,0', 2.5, st, 2) + CO(22, 0, 3.5, CYAN, 1.5), 'translate(12,220) rotate(-20)');
  s += G(PO('M0,-22 Q-18,0 0,22 Q6,0 0,-22Z', '#c8d2dc', 2.5) + BAR('M-2,0 L-16,0', 2.5, st, 2) + CO(-16, 0, 3, MAG, 1.5), 'translate(66,300) rotate(15)');
  for (const y of [190, 250, 330, 380]) s += FC(40, y, 2.5, CYAN) + glow(40, y, 7, CYAN, 0.7);
  s += BAR('M40,40 L40,22', 3, st, 2) + glow(40, 16, 22, '#ff3050', 0.9) + CO(40, 16, 6, '#ff4060', 2.5) + FC(38, 14, 2, '#fff');
  return s;
}
function vending_bot(W, H, r) {
  const B = H - 3;
  let s = RO(14, B - 10, 20, 10, '#1e2a3a', 2, 3) + RO(86, B - 10, 20, 10, '#1e2a3a', 2, 3);
  s += slab(6, 8, 108, B - 16, STEEL, 3, 10) + FR(9, 150, 102, 6, MAG);
  s += RO(16, 18, 88, 40, '#0e1a26', 6, 3) + glowE(60, 38, 40, 18, CYAN, 0.4);
  s += PO('M34,40 Q40,30 46,40', 'none', 0, { stroke: CYAN, strokeWidth: 4, strokeLinecap: 'round' }) + PO('M74,40 Q80,30 86,40', 'none', 0, { stroke: CYAN, strokeWidth: 4, strokeLinecap: 'round' }) + FE(30, 48, 5, 3, MAG, 0.6) + FE(90, 48, 5, 3, MAG, 0.6);
  const win = 'M16,66 L80,66 L80,140 L16,140Z';
  let inner = FR(16, 66, 64, 74, '#16243a');
  const cols = [CYAN, MAG, WARN, '#6af070', '#f08a30'];
  for (let row = 0; row < 3; row++) { inner += FR(16, 88 + row * 24, 64, 3, '#5a6a80'); for (let i = 0; i < 4; i++) inner += RO(19 + i * 15, 72 + row * 24, 11, 16, cols[(row * 4 + i) % 5], 2, 1.5); }
  inner += rect(16, 66, 64, 74, { fill: grad([[0, '#ffffff', 0.3], [0.5, '#ffffff', 0.05], [1, '#ffffff', 0]], 0, 0, 1, 1) });
  s += clipped(win, inner) + PO(win, 'none', 3);
  for (let i = 0; i < 3; i++) for (let j = 0; j < 2; j++) s += RO(86 + j * 11, 70 + i * 12, 8, 8, i === 2 && j === 1 ? MAG : '#8a9ab0', 1.5, 1.5);
  s += RO(88, 112, 16, 6, '#0e1a26', 1, 2) + FR(92, 114, 8, 2, CYAN);
  s += RO(22, 160, 76, 18, '#0e1a26', 3, 3) + FR(26, 164, 68, 3, '#5a6a80', 0.5);
  s += BAR('M60,8 L60,0', 2, STEEL2, 1.5);
  return s;
}
function pipe_cluster(W, H, r) {
  const B = H - 3, p1 = STEEL2, p2 = '#7a8aa0', p3 = '#4a5870';
  const flange = (x, y, w, h, c) => RO(x - w / 2, y - h / 2, w, h, shade(c, 0.12), 2, 3);
  let s = BAR(`M40,${B} L40,70 Q40,40 70,40 L200,40 Q230,40 230,70 L230,${B}`, 30, p3, 3, 'butt');
  s += D(`M32,${B - 4} L32,74 Q32,34 70,32 L190,32`, '#fff', 3, 0.25);
  s += flange(40, 150, 44, 12, p3) + flange(230, 120, 44, 12, p3) + flange(135, 40, 12, 44, p3);
  s += BAR(`M100,${B} L100,110 Q100,90 120,90 L276,90 Q290,90 290,110 L290,${B}`, 20, p1, 3, 'butt');
  s += flange(100, 140, 34, 10, p1) + flange(290, 150, 32, 10, p1) + flange(200, 90, 10, 34, p1);
  s += BAR(`M160,${B} L160,130`, 16, p2, 3, 'butt') + CO(160, 126, 12, p2, 3);
  s += RO(166, 140, 54, 16, '#0e1a26', 3, 3) + FR(170, 144, 46, 8, CYAN) + glowE(193, 148, 36, 14, CYAN, 0.6) + FR(170, 144, 46, 3, '#fff', 0.6);
  s += BAR('M148,126 L172,126 M160,114 L160,138', 3, '#c83a3a', 2) + circle(160, 126, 11, { fill: 'none', stroke: OUTLINE, strokeWidth: 7 }) + circle(160, 126, 11, { fill: 'none', stroke: '#e04848', strokeWidth: 3 });
  s += CO(254, 60, 16, '#d8dde6', 3) + D('M254,60 L262,50', OUTLINE, 2) + D('M244,62 A10,10 0 0 1 262,54', MAG, 2) + RO(250, 76, 8, 14, p1, 1, 2.5);
  for (const [x, y] of [[40, 130], [230, 180]]) s += FC(x + 10, y, 2.5, MAG) + glow(x + 10, y, 8, MAG, 0.7);
  return s;
}
function light_strip(W, H, r) {
  let s = RO(3, 6, 294, 18, STEEL, 9, 3);
  s += bloom(rect(14, 11, 272, 8, { fill: CYAN, rx: 4 }), 3, 0.9) + RO(14, 11, 272, 8, CYAN, 4, 2) + FR(18, 13, 264, 2.5, '#ffffff', 0.85);
  for (const x of [8, 292]) s += FC(x, 15, 2.2, '#8a9ab0');
  for (const x of [80, 150, 220]) s += FR(x, 11, 2, 8, '#2a3446', 0.6);
  return s;
}
function bonsai_dome(W, H, r) {
  const B = H - 3, lf = '#3ac89a';
  let s = PO(`M14,${B} L22,122 L118,122 L126,${B}Z`, STEEL) + FR(70, 124, 52, 30, '#000', 0.25) + FR(24, 136, 92, 5, CYAN) + glowE(70, 138, 54, 8, CYAN, 0.5) + PO(`M14,${B} L22,122 L118,122 L126,${B}Z`, 'none');
  s += EO(70, 120, 34, 6, '#5a3e2a', 3);
  s += BAR('M64,118 Q56,96 72,84 Q86,72 74,58', 7, '#6a4a2e', 2.5) + BAR('M70,90 Q92,90 98,76', 4, '#6a4a2e', 2);
  s += clump([[56, 54, 16], [76, 46, 18], [94, 56, 13], [100, 72, 12], [42, 66, 11]], lf, 2.5);
  const dome = 'M18,122 L18,70 Q18,12 70,12 Q122,12 122,70 L122,122Z';
  s += pathD(dome, { fill: grad([[0, '#d8fff8', 0.28], [1, '#d8fff8', 0.06]], 0, 0, 1, 1) }) + PO(dome, 'none') + D('M28,96 L28,70 Q28,26 60,22', '#ffffff', 4, 0.6) + D('M110,60 Q108,40 96,30', '#ffffff', 2.5, 0.35);
  s += RO(12, 118, 116, 8, STEEL2, 3, 3);
  return s;
}
function warning_holo(W, H, r) {
  const B = H - 3;
  let s = F(`M50,${B - 14} L70,${B - 14} L108,86 L12,86Z`, WARN, 0.12) + glow(60, 54, 58, WARN, 0.35);
  const tri = 'M60,8 L110,88 L10,88Z';
  s += F(tri, WARN, 0.2) + clipped(tri, scan(0, 0, 120, 100, WARN, 4, 0.4));
  s += bloom(pathD(tri, { fill: 'none', stroke: MAG, strokeWidth: 7, strokeLinejoin: 'round' }), 4, 0.8) + pathD(tri, { fill: 'none', stroke: WARN, strokeWidth: 4, strokeLinejoin: 'round' }) + pathD(tri, { fill: 'none', stroke: '#fff', strokeWidth: 1.2, strokeLinejoin: 'round', opacity: 0.8 });
  s += bloom(rect(55, 34, 10, 30, { fill: WARN, rx: 4 }) + circle(60, 74, 5.5, { fill: WARN }), 3, 0.9) + RO(55, 34, 10, 30, '#fff4c0', 4, 0) + FC(60, 74, 5.5, '#fff4c0');
  s += emitter(60, B - 14, 34, B, WARN);
  return s;
}
function cable_bundle(W, H, r) {
  const B = H - 3;
  let s = slab(176, 44, 58, B - 44, STEEL, 3, 4) + RO(186, 54, 38, 12, '#0e1a26', 2, 2) + FC(194, 60, 3, CYAN) + FC(206, 60, 3, MAG) + glow(194, 60, 8, CYAN, 0.8) + D(`M186,76 L224,76 M186,84 L224,84`, STEEL2, 2);
  const cables = [
    [`M182,${B - 34} Q120,${B - 40} 110,${B - 8} Q100,${B - 2} 70,${B - 6} Q20,${B - 10} 6,${B - 6}`, 10, '#2a2f38'],
    [`M182,${B - 22} Q150,${B - 22} 140,${B - 6} Q120,30 80,38 Q50,44 58,${B - 22} Q66,${B - 4} 30,${B - 4}`, 8, MAG],
    [`M182,${B - 12} Q160,${B - 10} 150,${B - 6} L90,${B - 6}`, 7, '#4a5870'],
  ];
  s += BARS(cables.map(c => [c[0], c[1], c[2]]), '#2a2f38', 3);
  s += pathD(cables[1][0], { fill: 'none', stroke: '#fff', strokeWidth: 1.6, opacity: 0.45, strokeDasharray: '6 8' });
  s += RO(80, B - 12, 16, 12, '#8a9ab0', 2, 2.5) + FR(92, B - 10, 4, 8, CYAN) + RO(2, B - 12, 14, 12, '#8a9ab0', 2, 2.5) + RO(24, B - 10, 12, 10, '#8a9ab0', 2, 2.5) + glow(14, B - 6, 10, CYAN, 0.6);
  return s;
}
function monitor_wall(W, H, r) {
  let s = RO(3, 3, 314, 194, PANEL, 6, 3) + FR(220, 6, 94, 188, '#000', 0.2);
  const scr = (x, y, w, h, content, col) => { const d = `M${x},${y} L${x + w},${y} L${x + w},${y + h} L${x},${y + h}Z`; return RO(x - 4, y - 4, w + 8, h + 8, STEEL, 3, 2.5) + PO(d, '#0c1626', 0) + clipped(d, content + scan(x, y, w, h, col, 3, 0.18) + FR(x, y, w, h * 0.3, '#fff', 0.05)) + glowE(x + w / 2, y + h / 2, w * 0.6, h * 0.6, col, 0.18); };
  const sx = [14, 118, 222], sy = [16, 106], w = 84, h = 76;
  const rr = L.rng('monitors');
  let graph = 'M' + Array.from({ length: 12 }, (_, i) => `${n(sx[0] + 4 + i * 7)},${n(sy[0] + 60 - rr.range(4, 46))}`).join(' L');
  s += scr(sx[0], sy[0], w, h, D(graph, CYAN, 2.5) + FR(sx[0], sy[0] + 64, w, 1.5, CYAN, 0.5), CYAN);
  let txt = ''; for (let i = 0; i < 7; i++) txt += FR(sx[1] + 6, sy[0] + 8 + i * 9, rr.range(30, 70), 4, i === 3 ? MAG : '#8ae8d8', 0.85);
  s += scr(sx[1], sy[0], w, h, txt, CYAN);
  s += scr(sx[2], sy[0], w, h, CO(sx[2] + 42, sy[0] + 38, 22, 'none', 0, { stroke: MAG, strokeWidth: 3 }) + D(`M${sx[2] + 42},${sy[0] + 38} L${sx[2] + 58},${sy[0] + 24}`, MAG, 3) + circle(sx[2] + 42, sy[0] + 38, 12, { fill: 'none', stroke: MAG, strokeWidth: 1.5, opacity: 0.6 }) + FC(sx[2] + 30, sy[0] + 46, 3, CYAN), MAG);
  let grid = ''; for (let i = 1; i < 6; i++) grid += `M${sx[0] + i * 14},${sy[1]} L${sx[0] + i * 14},${sy[1] + h} `; for (let i = 1; i < 5; i++) grid += `M${sx[0]},${sy[1] + i * 15} L${sx[0] + w},${sy[1] + i * 15} `;
  s += scr(sx[0], sy[1], w, h, pathD(grid, { stroke: CYAN, strokeWidth: 1, opacity: 0.4 }) + D(`M${sx[0] + 8},${sy[1] + 60} L${sx[0] + 30},${sy[1] + 40} L${sx[0] + 50},${sy[1] + 50} L${sx[0] + 74},${sy[1] + 16}`, WARN, 2.5) + FC(sx[0] + 74, sy[1] + 16, 4, WARN), CYAN);
  let wave = `M${sx[1]},${sy[1] + 38}`; for (let i = 0; i <= 28; i++) wave += ` L${n(sx[1] + i * 3)},${n(sy[1] + 38 + Math.sin(i * 0.9) * (i % 7 === 3 ? 26 : 8))}`;
  s += scr(sx[1], sy[1], w, h, D(wave, '#6af070', 2.5), '#6af070');
  s += scr(sx[2], sy[1], w, h, PO(`M${sx[2] + 42},${sy[1] + 12} L${sx[2] + 70},${sy[1] + 60} L${sx[2] + 14},${sy[1] + 60}Z`, 'none', 0, { stroke: WARN, strokeWidth: 3.5 }) + FR(sx[2] + 40, sy[1] + 28, 4, 18, WARN) + FC(sx[2] + 42, sy[1] + 52, 2.5, WARN), WARN);
  for (const x of [10, 310]) for (const y of [10, 190]) s += FC(x, y, 2, '#8a9ab0');
  return s;
}
function recycler(W, H, r) {
  const B = H - 3, gr = '#3ac89a';
  let s = RO(16, B - 12, 88, 12, '#1e2a3a', 5, 3) + CO(30, B - 6, 4, STEEL2, 2) + CO(60, B - 6, 4, STEEL2, 2) + CO(90, B - 6, 4, STEEL2, 2);
  const body = `M12,40 L108,40 L100,${B - 12} L20,${B - 12}Z`;
  s += PO(body, STEEL) + clipped(body, FR(78, 36, 40, 110, '#000', 0.25) + FR(12, 52, 96, 4, gr, 0.8)) + PO(body, 'none') + HI(`M20,48 L26,${B - 20}`, 3, 0.35);
  s += PO('M8,40 L112,40 L104,18 L16,18Z', STEEL2) + PO('M28,36 L92,36 L86,24 L34,24Z', '#0c1220', 2.5) + PO('M34,24 L86,24 L90,12 L38,10Z', shade(STEEL2, 0.15), 2.5);
  const arrow = a => G(PO('M-4,-14 L10,-14 L16,-4 L22,-8 L18,6 L4,4 L10,0 L6,-8 L-1,-8Z', gr, 1.8), `translate(60,92) rotate(${a}) translate(0,-6)`);
  s += glow(60, 92, 34, gr, 0.45) + arrow(0) + arrow(120) + arrow(240);
  s += RO(48, 60, 24, 12, '#0c1220', 4, 2.5) + FC(60, 66, 3.5, gr) + glow(60, 66, 9, gr, 0.8);
  return s;
}

module.exports = [
  { skin: 'street_lamp', era: 'sixties', w: 0.8, h: 4.6, draw: street_lamp },
  { skin: 'pillar_box', era: 'sixties', w: 0.8, h: 1.6, draw: pillar_box },
  { skin: 'scooter', era: 'sixties', w: 1.8, h: 1.2, draw: scooter },
  { skin: 'billboard', era: 'sixties', w: 5.0, h: 3.0, draw: billboard },
  { skin: 'jukebox', era: 'sixties', w: 1.2, h: 1.8, draw: jukebox },
  { skin: 'bar_stool', era: 'sixties', w: 0.6, h: 1.1, draw: bar_stool },
  { skin: 'traffic_cone', era: 'sixties', w: 0.5, h: 0.7, draw: traffic_cone },
  { skin: 'crane', era: 'sixties', w: 6.0, h: 9.0, draw: crane },
  { skin: 'dustbin', era: 'sixties', w: 0.8, h: 1.1, draw: dustbin },
  { skin: 'palm_pot', era: 'sixties', w: 1.0, h: 2.0, draw: palm_pot },
  { skin: 'holo_sign', era: 'future', w: 2.6, h: 1.6, draw: holo_sign },
  { skin: 'antenna', era: 'future', w: 0.8, h: 4.5, draw: antenna },
  { skin: 'vending_bot', era: 'future', w: 1.2, h: 2.0, draw: vending_bot },
  { skin: 'pipe_cluster', era: 'future', w: 3.0, h: 2.0, draw: pipe_cluster },
  { skin: 'light_strip', era: 'future', w: 3.0, h: 0.3, draw: light_strip },
  { skin: 'bonsai_dome', era: 'future', w: 1.4, h: 1.6, draw: bonsai_dome },
  { skin: 'warning_holo', era: 'future', w: 1.2, h: 1.2, draw: warning_holo },
  { skin: 'cable_bundle', era: 'future', w: 2.4, h: 1.0, draw: cable_bundle },
  { skin: 'monitor_wall', era: 'future', w: 3.2, h: 2.0, draw: monitor_wall },
  { skin: 'recycler', era: 'future', w: 1.2, h: 1.4, draw: recycler },
];
