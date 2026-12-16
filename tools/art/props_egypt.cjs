// Egyptian props (Pyramid Schemes, the Nile, 1250 BC): limestone and sandstone, mudbrick, rose
// granite, bronze, palm timber, lapis blue and gold leaf. The glyph and nemes helpers at the bottom
// are shared with the egypt decor (env_decor_d.cjs).
const K = require('./props_kit.cjs');
const { box, ball, PAL, ERA, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, wobble, blob, n,
  P, F, S, D, DZ, tube, tubes, ringTube, hangRing, hl, hlLine, rivets, studs, grain, timber, strap, stoneBox, crack, sphere, glass, sheen,
  flame, flameGlyph, lashing } = K;
const E = ERA.egypt;

// ---------------------------------------------------------------- palette
const EG = {
  lime: '#ece2c8', limeSh: '#c4b48e',            // fine Tura limestone
  sand: '#d8b878', sandSh: '#b08a52',            // sandstone
  mud: '#9a6e48', mudLt: '#b88a5e', mudDk: '#6e4a2e', straw: '#d8bc72',
  granite: '#b8806c', graniteDk: '#7e4e42', grey: '#6a6670', greyLt: '#8e8a94',
  lapis: E.accent, lapisDk: '#2a3f9a', turq: '#3aa8a0', ochre: '#b8442e',
  gold: '#e6b844', goldDk: '#a87a22', goldLt: '#f8de86',
  bronze: '#b8843a', bronzeLt: '#dcae62', bronzeDk: '#7e5426',
  palm: '#8a6a44', palmDk: '#5e462c', linen: '#f2ead6', reed: '#d0b46a', reedDk: '#9a8040',
  leaf: E.leaf, nile: '#3f8f8a',
};

// ---------------------------------------------------------------- shared motifs
/**
 * One hieroglyph, about s px tall, centred on (x, y), in a single colour (incised = a dark shade,
 * painted = lapis / ochre). Kinds: ankh, eye, bird, water, reed, sun, snake, loaf, feather, owl, arm.
 */
function glyph(kind, x, y, s, col, w = 2) {
  const k = s / 20, tf = `translate(${n(x)} ${n(y)}) scale(${n(k)})`;
  const T = d => `<path d="${d}" transform="${tf}" fill="none" stroke="${col}" stroke-width="${n(w / k)}" stroke-linecap="round" stroke-linejoin="round"/>`;
  const Fi = d => `<path d="${d}" transform="${tf}" fill="${col}"/>`;
  switch (kind) {
    case 'ankh': return T('M0,-2 C-6,-4 -5,-10 0,-10 C5,-10 6,-4 0,-2 Z M-7,-1 H7 M0,-1 V10');
    case 'eye': return T('M-8,-1 Q0,-7 8,-1 Q0,4 -8,-1 Z M-9,-6 Q0,-11 9,-6 M-1,3 L-3,9 M2,3 Q6,9 10,6') + Fi('M-2.5,-1 a2.5,2.5 0 1 0 5,0 a2.5,2.5 0 1 0 -5,0 Z');
    case 'bird': return Fi('M-7,10 L-4,2 Q-8,-3 -3,-6 Q0,-10 4,-8 L9,-8 L5,-5 Q8,3 1,6 L3,10 Z');
    case 'owl': return Fi('M-5,10 L-6,0 Q-7,-8 -2,-9 L-2,-10 L1,-8 L4,-10 L4,-7 Q8,-3 6,4 L3,10 Z');
    case 'water': return T('M-10,-3 l3.3,-3 l3.3,3 l3.3,-3 l3.3,3 l3.3,-3 l3.3,3 M-10,4 l3.3,-3 l3.3,3 l3.3,-3 l3.3,3 l3.3,-3 l3.3,3');
    case 'reed': return T('M0,10 V-6 M0,-6 Q-5,-9 -2,-10 Q4,-8 0,-6 M0,2 Q4,0 5,-3');
    case 'sun': return T('M-6,0 a6,6 0 1 0 12,0 a6,6 0 1 0 -12,0 Z') + Fi('M-2,0 a2,2 0 1 0 4,0 a2,2 0 1 0 -4,0 Z');
    case 'snake': return T('M-10,8 Q-7,1 -4,8 T2,8 Q7,8 8,1 L10,-2 M8,1 L6,-2');
    case 'loaf': return Fi('M-8,6 Q0,-6 8,6 Z');
    case 'feather': return T('M-1,10 V-9 Q5,-10 4,-3 Q3,3 -1,5');
    case 'arm': return T('M-10,4 H4 Q8,4 8,0 L10,-3 M-10,4 Q-10,0 -6,0') ;
    default: return '';
  }
}
const GLYPHS = ['ankh', 'eye', 'bird', 'water', 'reed', 'sun', 'snake', 'loaf', 'feather', 'owl'];
/** A column of glyphs from y0 down to y1 (seeded), each s tall. */
function glyphColumn(r, x, y0, y1, s, col, w = 2) {
  let out = '', y = y0 + s / 2;
  while (y + s / 2 <= y1) { out += glyph(r.pick(GLYPHS), x, y, s, col, w); y += s * 1.35; }
  return out;
}
/** Cartouche: rounded frame with a tie bar at the bottom, glyphs inside. */
function cartouche(r, x, y, w, h, col, frame, sw = 2.5) {
  const s = Math.min(w * 0.62, 14);
  return rect(x, y, w, h, { fill: 'none', stroke: frame, strokeWidth: sw }, w / 2) + line(x - 2, y + h + 2, x + w + 2, y + h + 2, { stroke: frame, strokeWidth: sw }) +
    glyphColumn(r, x + w / 2, y + 4, y + h - 3, s, col, 1.8);
}
/** Nemes stripes: alternating bands across a region (call inside a clip). */
function stripes(x0, y0, x1, y1, a, b, step = 8, vertical = false) {
  let s = '';
  if (vertical) for (let x = x0, i = 0; x < x1; x += step, i++) s += rect(x, y0, step + 0.5, y1 - y0, { fill: i % 2 ? b : a });
  else for (let y = y0, i = 0; y < y1; y += step, i++) s += rect(x0, y, x1 - x0, step + 0.5, { fill: i % 2 ? b : a });
  return s;
}
/** Kohl-lined Egyptian eye facing right (profile) at (x, y), length L. */
function kohlEye(x, y, L, col = O) {
  return pathD(`M${n(x - L / 2)},${n(y)} Q${n(x)},${n(y - L * 0.42)} ${n(x + L / 2)},${n(y)} Q${n(x)},${n(y + L * 0.28)} ${n(x - L / 2)},${n(y)} Z`, { fill: '#fbf6e8', stroke: col, strokeWidth: 2.5, strokeLinejoin: 'round' }) +
    circle(x + L * 0.08, y - L * 0.02, L * 0.16, { fill: col }) + line(x - L / 2, y, x - L * 0.95, y + L * 0.06, { stroke: col, strokeWidth: 3 });
}

/** Ovoid storage jar, 60 x 90. deco(c) paints the belly (clipped). */
function jar(c, W, H, body, deco, o = {}) {
  const dark = shade(body, -0.3), out = [];
  const d = 'M23,20 C8,24 3,40 5,54 C7,70 18,82 30,86 C42,82 53,70 55,54 C57,40 52,24 37,20 Z', clip = c.clip(pathD(d));
  out.push(tube('M17,28 Q9,30 11,38', 3.5, shade(body, -0.1), 2.5), tube('M43,28 Q51,30 49,38', 3.5, shade(body, -0.22), 2.5));
  out.push(rect(22, 9, 16, 14, P(body, 2.5), 2));
  out.push(pathD(d, F(body)));
  out.push(g([pathD('M40,18 C56,30 58,56 48,74 C42,82 36,86 30,88 L62,88 L62,18 Z', F(dark, 0.38)), deco(c)], { clipPath: clip }));
  out.push(pathD(d, P('none', 2.5)));
  out.push(rect(19, 5, 22, 7, P(shade(body, o.rim ?? 0.1), 2.5), 3));
  out.push(hl('M13,34 C8,44 10,58 16,68', 2.5, 0.4));
  return out;
}
/** Bronze-tipped spear, vertical, tip up at (x, top). */
function spear(x, top, len, shaftCol = EG.palm) {
  return rect(x - 2.5, top + 22, 5, len - 22, P(shaftCol, 2.5), 2) +
    pathD(`M${x},${top} Q${x + 7},${top + 12} ${x + 4},${top + 22} L${x - 4},${top + 22} Q${x - 7},${top + 12} ${x},${top} Z`, P(EG.bronzeLt, 2.5)) +
    pathD(`M${x},${top + 3} Q${x + 5},${top + 12} ${x + 3},${top + 21} L${x},${top + 21} Z`, F(EG.bronzeDk, 0.45)) +
    rect(x - 3.5, top + 22, 7, 6, P(EG.bronze, 2), 1.5);
}
/** Round-topped cowhide shield (Egyptian infantry), centred at (cx, cy), w x h. */
function cowhide(cx, cy, w, h, o = {}) {
  const x0 = cx - w / 2, x1 = cx + w / 2, y0 = cy - h / 2, y1 = cy + h / 2;
  const d = `M${n(x0)},${n(y1 - 4)} L${n(x0)},${n(y0 + w * 0.45)} Q${n(x0)},${n(y0)} ${n(cx)},${n(y0)} Q${n(x1)},${n(y0)} ${n(x1)},${n(y0 + w * 0.45)} L${n(x1)},${n(y1 - 4)} Q${n(x1)},${n(y1)} ${n(x1 - 4)},${n(y1)} L${n(x0 + 4)},${n(y1)} Q${n(x0)},${n(y1)} ${n(x0)},${n(y1 - 4)} Z`;
  const spots = (o.spots || [[0.3, 0.3, 0.22], [0.66, 0.55, 0.26], [0.28, 0.74, 0.18]]).map(([u, v, r]) => pathD(blob([[x0 + w * (u - r), y0 + h * v], [x0 + w * u, y0 + h * (v - r * 0.7)], [x0 + w * (u + r * 0.9), y0 + h * (v - r * 0.2)], [x0 + w * (u + r * 0.6), y0 + h * (v + r * 0.5)], [x0 + w * (u - r * 0.3), y0 + h * (v + r * 0.6)]]), F('#3a2a22')));
  return pathD(d, P(o.col || '#f0e6d0', o.sw || 3)) + g(spots, { clipPath: o.clip }) + pathD(d, { fill: 'none', stroke: o.rim || EG.bronze, strokeWidth: 3.5, transform: `translate(${n(cx)} ${n(cy)}) scale(0.88) translate(${n(-cx)} ${n(-cy)})` }) +
    pathD(d, P('none', o.sw || 3)) + circle(cx, y0 + h * 0.3, 4, P(EG.bronzeLt, 2));
}

// ================================================================== the props
module.exports = [
  box('casing_block', 2.0, 1.2, (c, W, H) => {
    const out = [], L0 = EG.lime, sh = EG.limeSh;
    out.push(stoneBox(c, 3, 3, W - 6, H - 6, L0, { r: 3, chips: 5 }));
    // the polished outer face: a bright bevel on the right, the bit that shows on the finished pyramid
    out.push(pathD(`M${W - 62},4.5 L${W - 4.5},4.5 L${W - 4.5},${H - 4.5} L${W - 34},${H - 4.5} Z`, F('#fffaf0', 0.55)), line(W - 62, 5, W - 34, H - 5, { stroke: sh, strokeWidth: 2.5 }));
    out.push(line(W - 54, 14, W - 40, 70, { stroke: '#fff', strokeWidth: 3, opacity: 0.7 }));
    // quarry gang's mark and levelling line in red ochre
    out.push(line(10, 40, W - 70, 40, { stroke: EG.ochre, strokeWidth: 2, opacity: 0.55, strokeDasharray: '10 6' }));
    out.push(g([glyph('ankh', 46, 72, 22, EG.ochre, 2.5), glyph('bird', 72, 72, 20, EG.ochre), glyph('water', 100, 74, 16, EG.ochre, 2.2)], { opacity: 0.75 }));
    out.push(rect(32, 56, 84, 32, { fill: 'none', stroke: EG.ochre, strokeWidth: 2, opacity: 0.6 }, 4));
    out.push(crack(c, 130, H - 4, -6, -34, sh, 3, 2));
    return out;
  }),

  ball('log_roller', 0.3, (c, W, H) => {
    const cx = 30, cy = 30, bark = EG.palmDk, wood = '#d8b07a', dk = shade(wood, -0.28), clip = c.clip(circle(cx, cy, 27));
    return [
      circle(cx, cy, 28, P(bark)),
      g([circle(cx + 4, cy + 4, 27, F(shade(bark, -0.3), 0.6))], { clipPath: clip }),
      circle(cx - 1, cy - 1, 20.5, P(wood, 2.5)),
      circle(cx, cy, 20, { fill: dk, opacity: 0.25, clipPath: c.clip(pathD(`M${cx + 20},${cy - 20} L${cx + 20},${cy + 22} L${cx - 22},${cy + 22} Z`)) }),
      circle(cx - 1, cy - 1, 14, S(dk, 2)), circle(cx - 0.5, cy - 0.5, 8, S(dk, 2)), circle(cx, cy, 2.6, F(dk)),
      polyline([[cx + 2, cy - 1], [cx + 9, cy - 5], [cx + 17, cy - 4]], S(shade(wood, -0.45), 2)),
      pathD(`M${cx - 23},${cy - 8} A24,24 0 0 1 ${cx - 9},${cy - 23}`, S('#fff', 2.5, 0.35)),
      line(cx - 26, cy + 6, cx - 22, cy + 10, { stroke: shade(bark, 0.25), strokeWidth: 2 }), line(cx + 14, cy + 22, cx + 19, cy + 18, { stroke: shade(bark, 0.25), strokeWidth: 2 }),
    ];
  }),

  box('obelisk', 1.0, 6.0, (c, W, H) => {
    const out = [], gr = EG.granite, dk = EG.graniteDk, r = c.r, top = 92;
    const shaft = `M12,${H - 4} L25,${top} L75,${top} L88,${H - 4} Z`, clip = c.clip(pathD(shaft));
    out.push(pathD(shaft, P(gr, 4)));
    const speck = [];
    for (let i = 0; i < 80; i++) speck.push(circle(r.range(14, 86), r.range(top, H - 6), r.range(1, 2.2), F(r.chance(0.6) ? dk : '#e8c4b0', 0.55)));
    out.push(g([...speck, pathD(`M58,${top} L75,${top} L88,${H} L64,${H} Z`, F(dk, 0.35)),
      rect(36, top + 30, 28, H - top - 90, F(shade(gr, -0.08), 0.6), 3),
      glyphColumn(r, 50, top + 36, H - 70, 18, dk, 2.5), rect(38, top + 30, 24, 62, { fill: 'none', stroke: dk, strokeWidth: 2 }, 12)], { clipPath: clip }));
    out.push(pathD(shaft, P('none', 4)));
    out.push(hl(`M22,${top + 14} L16,${H - 60}`, 3, 0.35));
    out.push(rect(8, H - 22, 84, 18, P(shade(gr, -0.06), 3), 2), rect(10, H - 12, 80, 6, F(dk, 0.4)));
    // gilded pyramidion
    out.push(pathD(`M24,${top + 1} L50,4 L76,${top + 1} Z`, P(EG.gold, 3)), pathD(`M50,6 L58,${top} L76,${top} Z`, F(EG.goldDk, 0.55)), pathD(`M46,16 L31,${top - 4}`, S('#fff', 3, 0.55)));
    out.push(K.sparkle(40, 30, 7), crack(c, 70, 300, -10, 60, dk, 4, 2));
    return out;
  }),

  box('sphinx_head', 1.4, 1.4, (c, W, H) => {
    const out = [], st = EG.sand, sh = EG.sandSh, r = c.r;
    // broken neck stump
    out.push(pathD('M52,98 L98,96 L104,137 L46,137 Z', P(st)), pathD('M46,128 L58,124 L70,131 L84,124 L96,130 L104,127 L104,137 L46,137 Z', F(sh, 0.7)));
    // nemes: back mass with faded painted stripes
    const nem = 'M26,134 L18,86 Q14,32 56,16 Q90,6 110,28 L112,44 L84,46 L78,134 Z', nclip = c.clip(pathD(nem));
    out.push(pathD(nem, P(st)));
    out.push(g([stripes(0, 0, W, H, shade(EG.lapis, 0.45), st, 9), pathD(nem, F(st, 0.45)), pathD('M60,10 L120,10 L120,140 L70,140 Z', F(sh, 0.4))], { clipPath: nclip }));
    out.push(pathD(nem, P('none')));
    // face
    const face = 'M80,44 L111,42 Q113,52 115,58 L124,70 Q125,76 117,78 L118,84 L115,88 L114,95 Q108,104 92,104 L80,100 Z', fclip = c.clip(pathD(face));
    out.push(pathD(face, F(st)), g([pathD('M98,40 L130,40 L130,110 L96,110 Q110,80 98,40 Z', F(sh, 0.4))], { clipPath: fclip }), pathD(face, P('none')));
    // the nose went missing some centuries ago
    out.push(pathD('M115,58 L120,63 L117,70 L113,66 Z', F(sh)), polyline([[114, 58], [120, 64], [117, 71]], S(O, 2)));
    out.push(kohlEye(101, 56, 15), line(92, 47, 108, 46, { stroke: O, strokeWidth: 3 }));
    out.push(polyline([[110, 88], [117, 87]], S(shade(sh, -0.3), 2.5)), pathD('M98,98 Q104,100 110,96', S(sh, 2)));
    // front lappet over the shoulder, striped
    const lap = 'M66,48 L86,46 L96,132 L72,134 Z', lclip = c.clip(pathD(lap));
    out.push(pathD(lap, F(st)), g([stripes(0, 40, W, 140, shade(EG.lapis, 0.45), st, 9), pathD(lap, F(st, 0.45)), pathD('M84,40 L100,40 L100,140 L86,140 Z', F(sh, 0.45))], { clipPath: lclip }), pathD(lap, P('none')));
    // headband and uraeus
    out.push(pathD('M50,30 Q80,30 111,32 L112,42 Q80,40 54,42 Z', P(shade(st, 0.08), 2.5)));
    out.push(pathD('M104,30 Q100,18 106,14 Q112,14 110,22 Q108,26 110,30 Z', P(EG.gold, 2.5)));
    out.push(hl('M28,80 Q26,44 52,26', 3, 0.4), crack(c, 40, 20, 8, 36, sh, 4, 2), crack(c, 88, 104, 4, 20, shade(sh, -0.2), 3, 2));
    return out;
  }),

  box('colossus_head', 2.4, 2.6, (c, W, H) => {
    const out = [], st = EG.sand, sh = EG.sandSh, deep = shade(sh, -0.2), r = c.r, cx = 120;
    // neck and broken base
    out.push(pathD('M84,200 L156,200 L164,256 L76,256 Z', P(st, 4)), pathD('M76,240 L92,234 L108,242 L126,232 L142,242 L164,236 L164,256 L76,256 Z', F(sh, 0.6)));
    // nemes: wide flaring headcloth with lappets, painted stripes mostly weathered away
    const nem = 'M120,8 Q182,8 196,60 L204,96 Q232,124 228,190 L222,248 L176,248 L170,150 L70,150 L64,248 L18,248 L12,190 Q8,124 36,96 L44,60 Q58,8 120,8 Z', nclip = c.clip(pathD(nem));
    out.push(pathD(nem, P(st, 4)));
    out.push(g([stripes(0, 0, W, H, shade(EG.lapis, 0.5), st, 11, true), pathD(nem, F(st, 0.55)), pathD('M150,0 L240,0 L240,260 L176,260 Q190,130 150,0 Z', F(sh, 0.5))], { clipPath: nclip }));
    out.push(pathD(nem, P('none', 4)));
    // false beard
    out.push(rect(106, 190, 28, 54, P(shade(st, -0.04), 3.5), 5));
    for (let y = 198; y < 240; y += 8) out.push(line(109, y, 131, y + 2, { stroke: sh, strokeWidth: 2 }));
    // face
    const face = 'M78,70 L162,70 Q170,120 160,160 Q150,198 120,202 Q90,198 80,160 Q70,120 78,70 Z', fclip = c.clip(pathD(face));
    out.push(pathD(face, F(st)), g([pathD('M140,60 L200,60 L200,210 L128,210 Q160,140 140,60 Z', F(sh, 0.4)), circle(98, 142, 9, F('#e89a7a', 0.2))], { clipPath: fclip }), pathD(face, P('none', 3.5)));
    // headband across the brow and the uraeus
    out.push(pathD('M60,60 Q120,50 180,60 L182,74 Q120,64 58,74 Z', P(shade(st, 0.1), 3)));
    out.push(pathD('M114,58 Q108,38 120,32 Q132,36 126,46 Q122,52 126,58 Z', P(EG.gold, 3)), circle(120, 42, 3, F(EG.lapis)));
    // serene, slightly disappointed in you
    for (const x of [100, 140]) out.push(pathD(`M${x - 13},104 Q${x},94 ${x + 13},104 Q${x},110 ${x - 13},104 Z`, { fill: '#f8efd8', stroke: O, strokeWidth: 3 }), circle(x + 1, 103, 4.2, F(O)), line(x + (x < cx ? -13 : 13), 104, x + (x < cx ? -21 : 21), 107, { stroke: O, strokeWidth: 3 }));
    out.push(pathD('M84,90 Q100,84 114,90 M126,90 Q140,84 156,90', S(O, 3.2)));
    out.push(pathD('M120,104 L116,138 Q120,144 128,140', S(deep, 3)), pathD('M106,162 Q120,168 134,162 M110,160 Q120,156 130,160', S(deep, 2.5)));
    out.push(hl('M28,184 Q22,126 46,98', 4, 0.35), hl('M86,80 Q82,110 86,140', 3, 0.35));
    out.push(crack(c, 160, 70, 22, 60, deep, 5, 2.5), crack(c, 34, 200, 20, 40, deep, 4, 2));
    return out;
  }),

  box('bronze_mirror', 0.3, 2.4, (c, W, H) => {
    const out = [], br = EG.bronze, lt = EG.bronzeLt, dk = EG.bronzeDk;
    // stand: a papyrus-stem foot
    out.push(pathD(`M4,${H - 3} L26,${H - 3} L22,${H - 14} L8,${H - 14} Z`, P(dk, 2.5)));
    out.push(pathD(`M3,38 Q3,20 15,8 Q27,20 27,38 L27,${H - 20} Q27,${H - 14} 21,${H - 14} L9,${H - 14} Q3,${H - 14} 3,${H - 20} Z`, P(br, 3)));
    const face = `M7,40 Q7,24 15,14 Q23,24 23,40 L23,${H - 24} L7,${H - 24} Z`;
    out.push(pathD(face, P(c.lin([[0, '#fff4c8', 0.95], [0.45, lt, 1], [1, br, 1]], 0, 0, 1, 0.25), 2)));
    out.push(g([line(9, 120, 22, 70, { stroke: '#fff', strokeWidth: 3, opacity: 0.85 }), line(10, 150, 22, 104, { stroke: '#fff', strokeWidth: 2, opacity: 0.6 }), line(9, 200, 21, 160, { stroke: '#fff', strokeWidth: 3, opacity: 0.5 })], { clipPath: c.clip(pathD(face)) }));
    out.push(circle(15, 28, 6, P(EG.gold, 2)), circle(15, 28, 2.2, F(EG.goldDk)));
    for (const y of [60, 140, H - 40]) out.push(rect(3.5, y - 2.5, 23, 5, P(EG.lapis, 1.5), 1.5));
    return out;
  }),

  box('shaduf_arm', 6.0, 0.3, (c, W, H) => {
    const out = [], wood = EG.palm, dk = EG.palmDk;
    // the pole, thick at the weighted end
    out.push(pathD(`M60,4 L${W - 10},10.5 Q${W - 4},11 ${W - 4},15 Q${W - 4},19 ${W - 10},19.5 L60,26 Z`, P(wood, 3)));
    out.push(pathD(`M60,17 L${W - 10},16.5 L${W - 10},19.5 L60,26 Z`, F(dk, 0.4)), grain(c, 70, 13, W - 90, false, dk, 1, 0));
    out.push(hlLine(80, 8.5, 260, 11, 2, 0.35));
    // counterweight: a mud and stone lump lashed to the end
    out.push(pathD(blob([[6, 15], [12, 5], [34, 3], [64, 5], [70, 15], [62, 26], [30, 27], [10, 25]]), P(EG.mud, 3)));
    out.push(pathD(blob([[38, 18], [60, 14], [66, 20], [56, 26], [36, 25]]), F(EG.mudDk, 0.5)), circle(24, 12, 4, F(EG.mudLt, 0.8)), circle(48, 9, 3, F(EG.mudLt, 0.8)));
    out.push(lashing(28, 2.5, 8, 25, PAL.rope, 2), lashing(52, 3, 8, 24, PAL.rope, 2));
    // pivot near the weighted end
    out.push(lashing(118, 3.5, 16, 23, PAL.rope, 2.5), circle(126, 15, 4, P(PAL.iron, 2)));
    // rope eye at the long end
    out.push(lashing(W - 34, 8, 12, 14, PAL.rope, 2), ringTube(W - 14, 15, 5, 3, PAL.rope, 2));
    return out;
  }),

  box('oil_jar', 0.6, 0.9, (c, W, H) => [
    pathD('M24,8 L22,3 L28,5 L30,1.5 L33,5 L38,3 L36,8 Z', P('#e8dcc0', 2)), circle(34, 3, 2.2, F(PAL.fire)),
    ...jar(c, W, H, '#8a4a2e', () => g([rect(0, 30, 60, 28, F(PAL.black)), rect(0, 28, 60, 3, F(EG.gold)), rect(0, 57, 60, 3, F(EG.gold)),
      pathD('M0,72 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6 l5,-6 l5,6', S(EG.gold, 2.5)),
      flameGlyph(30, 44, 22, PAL.fire), flameGlyph(30, 47, 12, PAL.fireCore)]), { rim: -0.1 }),
    pathD('M41,12 q1,8 -1,12 q-3,-4 -2,-12 Z', F(PAL.black)),
  ]),

  box('grain_jar', 0.6, 0.9, (c, W, H) => [
    ...jar(c, W, H, '#d2a872', () => g([rect(0, 34, 60, 3, F(EG.ochre)), rect(0, 50, 60, 3, F(EG.ochre)),
      ...[10, 22, 34, 46, 58].map(x => pathD(`M${x - 5},50 Q${x - 5},40 ${x},37 Q${x + 5},40 ${x + 5},50 Z`, F(EG.lapis))),
      ...[16, 28, 40, 52].map(x => pathD(`M${x},50 L${x},41`, S(EG.leaf, 2)))]), { rim: 0.05 }),
    // mud seal over the mouth, stamped
    pathD('M18,10 Q30,-1 42,10 L42,12 L18,12 Z', P(EG.mud, 2.5)), circle(30, 7, 2.5, F(EG.mudDk)),
    ...[[26, 86], [33, 87], [38, 85]].map(([x, y]) => ellipse(x, y, 2, 1.3, F(EG.straw))),
  ]),

  box('papyrus_shelf', 1.6, 1.8, (c, W, H) => {
    const out = [], wood = '#a8784a', dk = shade(wood, -0.3), pap = '#f0e2b6', papDk = '#c8b07a';
    out.push(rect(10, 8, W - 20, H - 14, P(shade(wood, -0.45), 3), 2));
    const shelves = [52, 100, 148];
    // rolls lying on each shelf, ties in red and lapis
    const roll = (x, y, l, d, tie) => rect(x, y - d, l, d, P(pap, 2.5), d / 2) + ellipse(x + l - d / 2, y - d / 2, d / 2 - 1.5, d / 2 - 1.5, S(papDk, 1.5)) + rect(x + l * 0.4, y - d - 0.5, 4, d + 1, F(tie));
    const r = c.r;
    for (const [k, y] of shelves.entries()) {
      let x = 18;
      while (x < W - 40) { const l = r.range(30, 46), d = r.range(10, 13); if (x + l > W - 18) break; out.push(roll(x, y - 1, l, d, r.pick([EG.ochre, EG.lapis]))); if (r.chance(0.5)) out.push(roll(x + 4, y - d - 1, l - 8, d - 1, r.pick([EG.ochre, EG.lapis]))); x += l + r.range(3, 8); }
    }
    // a stack of end-on rolls in the top cubby
    for (const [x, y] of [[26, 30], [40, 30], [33, 18], [54, 30]]) out.push(circle(x, y + 10, 6.5, P(pap, 2)), circle(x, y + 10, 2.5, S(papDk, 1.5)));
    out.push(pathD('M92,40 l10,-24 l22,6 l-6,22 Z', P(pap, 2.5)), glyph('eye', 108, 29, 10, EG.lapisDk, 1.5));
    for (const y of shelves) out.push(timber(c, 6, y, W - 12, 10, wood, { grain: 0 }));
    out.push(timber(c, 3, 3, 12, H - 6, wood), timber(c, W - 15, 3, 12, H - 6, wood), timber(c, 6, 3, W - 12, 9, wood, { grain: 0 }), timber(c, 6, H - 14, W - 12, 11, wood, { grain: 0 }));
    // a label tag, because this is a filing system
    out.push(line(W / 2, 12, W / 2, 20, { strokeWidth: 2 }), rect(W / 2 - 10, 20, 20, 12, P('#e8dcc0', 2), 2), glyph('owl', W / 2, 26, 9, EG.ochre));
    return out;
  }),

  box('granary', 2.4, 3.0, (c, W, H) => {
    const out = [], mud = EG.mud, lt = EG.mudLt, dk = EG.mudDk, r = c.r;
    const dome = `M10,${H - 4} L16,150 Q22,44 120,30 Q218,44 224,150 L230,${H - 4} Z`, clip = c.clip(pathD(dome));
    out.push(pathD(dome, P(mud, 4)));
    const courses = [];
    for (let y = 60; y < H; y += 18) { const half = Math.min(110, 20 + (y - 30) * 1.4); courses.push(pathD(`M${120 - half - 10},${y} Q120,${y + 6} ${120 + half + 10},${y}`, S(dk, 2, 0.5))); }
    for (let i = 0; i < 30; i++) { const x = r.range(30, 210), y = r.range(70, H - 20); courses.push(line(x, y, x, y + 14, { stroke: dk, strokeWidth: 2, opacity: 0.45 })); }
    out.push(g([...courses, pathD(`M150,20 Q230,50 232,${H} L160,${H} Q190,120 150,20 Z`, F(dk, 0.38)),
      pathD(blob([[40, 120], [70, 108], [86, 130], [60, 150], [36, 142]]), F(lt, 0.55)), pathD(blob([[150, 210], [190, 200], [198, 230], [160, 236]]), F(lt, 0.45)),
      rect(0, H - 36, W, 32, F('#e8dcc0', 0.75)), line(0, H - 36, W, H - 36, { stroke: O, strokeWidth: 2 })], { clipPath: clip }));
    out.push(pathD(dome, P('none', 4)));
    // filling hatch at the top and the grain door at the bottom
    out.push(pathD('M94,40 Q94,22 120,20 Q146,22 146,40 Z', P(dk, 3)), pathD('M100,40 Q100,28 120,27 Q140,28 140,40 Z', F('#2a1b12')));
    out.push(pathD(`M98,${H - 4} L98,${H - 62} Q120,${H - 80} 142,${H - 62} L142,${H - 4} Z`, P('#3a2618', 3.5)), rect(94, H - 66, 52, 9, P(EG.lime, 3), 2));
    out.push(timber(c, 104, H - 52, 32, 10, EG.palm, { grain: 0 }), timber(c, 104, H - 36, 32, 10, EG.palm, { grain: 0 }));
    // overseer's tally in ochre, and a sealing stamp
    out.push(g([glyph('loaf', 60, 190, 14, EG.ochre), glyph('loaf', 78, 190, 14, EG.ochre), glyph('loaf', 96, 190, 14, EG.ochre), line(54, 202, 104, 202, { stroke: EG.ochre, strokeWidth: 2 }), line(60, 208, 60, 220, { stroke: EG.ochre, strokeWidth: 2 }), line(68, 208, 68, 220, { stroke: EG.ochre, strokeWidth: 2 }), line(76, 208, 76, 220, { stroke: EG.ochre, strokeWidth: 2 })], { opacity: 0.85 }));
    out.push(hl('M34,240 Q30,150 60,90', 4, 0.3));
    out.push(crack(c, 196, 120, -10, 50, dk, 4, 2.5));
    return out;
  }),

  box('fire_bowl', 0.9, 1.1, (c, W, H) => {
    const out = [], br = EG.bronze, dk = EG.bronzeDk;
    out.push(flame(c, 28, 44, 26, 32, { lean: -0.2 }), flame(c, 64, 44, 26, 34, { lean: 0.2 }), flame(c, 45, 46, 42, 46));
    // tripod with lion feet
    out.push(tubes([['M45,72 L16,100', 5, dk], ['M45,72 L74,100', 5, br], ['M45,72 L45,101', 5, br]]));
    for (const [x, col] of [[14, dk], [76, br], [45, br]]) out.push(pathD(`M${x - 7},${H - 3} Q${x - 7},${H - 11} ${x},${H - 11} Q${x + 8},${H - 11} ${x + 8},${H - 3} Z`, P(col, 2.5)), line(x - 2, H - 7, x - 2, H - 3, { strokeWidth: 1.5 }), line(x + 3, H - 7, x + 3, H - 3, { strokeWidth: 1.5 }));
    // the bowl, lotus petals round the outside
    out.push(pathD('M7,42 L83,42 Q82,68 45,72 Q8,68 7,42 Z', P(br)));
    out.push(g([...[14, 26, 38, 50, 62, 74].map(x => pathD(`M${x - 6},44 Q${x - 6},60 ${x},66 Q${x + 6},60 ${x + 6},44`, S(dk, 2))), pathD('M56,44 L84,44 Q82,66 50,71 Q62,64 56,44 Z', F(dk, 0.45))], { clipPath: c.clip(pathD('M7,42 L83,42 Q82,68 45,72 Q8,68 7,42 Z')) }));
    for (const [x, r2] of [[22, 6], [34, 7], [47, 7.5], [60, 7], [71, 6]]) out.push(circle(x, 42, r2, P('#3a2a22', 2.5)), circle(x - 1, 41, r2 * 0.4, F(PAL.ember)));
    out.push(rect(3.5, 38, W - 7, 8, P(EG.bronzeLt), 4), hlLine(10, 41, 40, 41, 2, 0.55));
    out.push(rect(39, 70, 12, 8, P(EG.lapis, 2.5), 2));
    return out;
  }),

  box('war_chariot', 2.8, 1.5, (c, W, H) => {
    const out = [], wood = '#b07a44', red = '#a8382a', gold = EG.gold;
    // pole sweeping forward and up to the yoke
    out.push(tube('M70,118 Q170,124 226,88 Q250,72 266,66', 6.5, wood));
    out.push(tube('M250,58 Q266,48 276,60', 6, gold), circle(256, 52, 5, P(gold, 2.5)), circle(274, 64, 4, P(gold, 2.5)));
    // reins back to the rail
    out.push(pathD('M136,34 Q190,90 262,56', S(O, 5)), pathD('M136,34 Q190,90 262,56', S(PAL.leather, 2)));
    // the car: a light D-shaped frame, open at the back, leather-panelled, gilded rim
    const car = 'M30,104 L30,52 Q30,32 50,28 Q110,22 140,30 Q156,36 150,68 L140,104 Z', clip = c.clip(pathD(car));
    out.push(pathD(car, F(red)));
    out.push(g([rect(0, 86, 200, 30, F(shade(red, -0.35), 0.5)), pathD('M120,0 Q160,60 130,120 L200,120 L200,0 Z', F(shade(red, -0.35), 0.35)),
      pathD('M40,40 L130,40 M40,56 L134,56 M40,72 L132,72', S(gold, 2.5, 0.8)), ...[[56, 48], [84, 48], [112, 48], [70, 64], [98, 64], [124, 64]].map(([x, y]) => circle(x, y, 3, F(gold)))], { clipPath: clip }));
    out.push(pathD(car, P('none')));
    out.push(pathD('M30,52 Q30,32 50,28 Q110,22 140,30 Q156,36 150,68 L140,104', S(O, 9)), pathD('M30,52 Q30,32 50,28 Q110,22 140,30 Q156,36 150,68 L140,104', S(gold, 4)));
    // bow case slung diagonally on the side
    out.push(pathD('M66,30 L120,92 L128,86 L78,24 Z', P('#5a3a24', 2.5)), pathD('M72,32 L118,86', S(gold, 2)), circle(76, 30, 4, P(gold, 2)));
    out.push(hl('M38,48 Q38,38 50,35', 2.5, 0.4));
    // floor and a six-spoked wheel set right at the back of the car
    out.push(rect(22, 100, 128, 9, P(shade(wood, -0.15), 2.5), 2));
    out.push(K.spokedWheel(58, 104, 43, { col: '#c89458', spokes: 6, rim: 8, hubCol: gold, hub: 9, tyre: '#5a3a24', rot: 0 }));
    return out;
  }),

  box('nile_barge', 7.0, 1.2, (c, W, H) => {
    const out = [], reed = EG.reed, dk = EG.reedDk, wood = '#b88a58', r = c.r;
    // steering oar trailing off the stern
    out.push(tube('M70,24 L24,112', 5, EG.palm), pathD('M20,92 L36,96 L28,118 L14,116 Z', P(EG.palm, 2.5)));
    // papyriform hull: lashed reed bundles sweeping up at both ends into umbel finials
    const hull = `M40,8 L${W - 40},8 Q${W - 20},12 ${W - 12},4 L${W - 8},14 Q${W - 30},60 ${W - 110},98 Q${W / 2},116 110,98 Q30,60 8,14 L12,4 Q20,12 40,8 Z`, clip = c.clip(pathD(hull));
    out.push(pathD(hull, F(reed)));
    const bands = [];
    for (let y = 24; y < 120; y += 14) bands.push(pathD(`M0,${y} Q${W / 2},${y + 22} ${W},${y}`, S(dk, 2, 0.6)));
    for (let x = 70; x < W - 60; x += 58) bands.push(rect(x, 0, 7, H, F(PAL.rope)), line(x, 0, x, H, { stroke: O, strokeWidth: 1.5, opacity: 0.6 }), line(x + 7, 0, x + 7, H, { stroke: O, strokeWidth: 1.5, opacity: 0.6 }));
    bands.push(pathD(`M0,70 Q${W / 2},110 ${W},70 L${W},130 L0,130 Z`, F(shade(reed, -0.35), 0.4)));
    bands.push(pathD(`M0,40 Q${W / 2},62 ${W},40 L${W},46 Q${W / 2},68 0,46 Z`, F(EG.lapis, 0.85)), pathD(`M0,48 Q${W / 2},70 ${W},48`, S(EG.gold, 2.5)));
    for (let x = 120; x < W - 110; x += 90) bands.push(glyph('eye', x + 20, 82 + Math.sin((x / W) * Math.PI) * 4, 16, '#3a2a22', 2));
    out.push(g(bands, { clipPath: clip }), pathD(hull, P('none', 4)));
    // the deck: one flat run of planks along the top, where people stand
    out.push(rect(36, 3, W - 72, 10, P(wood, 3), 2), rect(38, 9, W - 76, 3, F(shade(wood, -0.3), 0.5)));
    for (let x = 96; x < W - 60; x += 64) out.push(line(x, 5, x, 11, { stroke: shade(wood, -0.35), strokeWidth: 2 }));
    // umbel finials
    for (const [x, dir] of [[12, -1], [W - 12, 1]]) {
      out.push(pathD(`M${x - dir * 6},6 L${x + dir * 10},2 L${x + dir * 12},16 L${x - dir * 4},18 Z`, P(PAL.rope, 2.5)));
      out.push(pathD(`M${x},6 Q${x + dir * 18},-2 ${x + dir * 20},10 Q${x + dir * 14},6 ${x},14 Z`, P(EG.leaf, 2.5)));
    }
    out.push(hl(`M120,20 Q${W / 2},36 ${W - 120},20`, 3, 0.3));
    return out;
  }),

  box('sand_hopper', 1.8, 1.8, (c, W, H) => {
    const out = [], wood = '#a87a48', dk = shade(wood, -0.3), sand = '#e2c47e';
    // bridle up to the hanging eye
    out.push(pathD(`M24,62 L${W / 2},20 L${W - 24},62`, S(O, 5.5)), pathD(`M24,62 L${W / 2},20 L${W - 24},62`, S(PAL.rope, 2.5)));
    out.push(hangRing(W / 2, PAL.iron, 6.5, 4, 2.5));
    // the heap
    out.push(pathD(`M18,62 Q46,30 ${W / 2},26 Q${W - 46},30 ${W - 18},62 Z`, P(sand, 3)), pathD(`M${W / 2},28 Q${W - 46},32 ${W - 20},60 L${W / 2 + 10},60 Q${W / 2 + 20},44 ${W / 2},28 Z`, F(shade(sand, -0.2), 0.6)));
    out.push(...[[60, 44], [84, 38], [120, 46], [100, 52]].map(([x, y]) => circle(x, y, 1.6, F(shade(sand, -0.35)))));
    // the bin: wide at the top, narrowing to a gate
    const bin = `M10,60 L${W - 10},60 L${W - 46},${H - 34} L46,${H - 34} Z`, clip = c.clip(pathD(bin));
    out.push(pathD(bin, F(wood)));
    out.push(g([...[78, 100, 122].map(y => line(0, y, W, y, { stroke: dk, strokeWidth: 2 })), pathD(`M${W - 60},60 L${W},60 L${W},${H} L${W - 60},${H} Z`, F(dk, 0.35)), grain(c, 20, 89, W - 40, false, dk, 1, 0)], { clipPath: clip }));
    out.push(pathD(bin, P('none')));
    out.push(strap(8, 58, W - 16, 9, EG.bronze, { studs: 5, sr: 2.2, stud: EG.goldLt }));
    out.push(tube(`M14,64 L48,${H - 36}`, 6, EG.palm), tube(`M${W - 14},64 L${W - 48},${H - 36}`, 6, EG.palm));
    // gate and the trickle that says it is full
    out.push(rect(70, H - 38, 40, 14, P(EG.palmDk, 2.5), 2), rect(78, H - 26, 24, 8, P(EG.bronze, 2.5), 2));
    out.push(pathD(`M86,${H - 18} L94,${H - 18} L98,${H - 3} L82,${H - 3} Z`, P(sand, 2)));
    out.push(hl('M22,66 L52,128', 2.5, 0.35));
    return out;
  }),

  box('capstone', 2.0, 1.4, (c, W, H) => {
    const out = [], gold = EG.gold, dk = EG.goldDk, lt = EG.goldLt, base = H - 4;
    // the collider is the box; the pyramidion sits inside it
    const pyr = `M4,${base} L100,4 L196,${base} Z`;
    out.push(pathD(pyr, P(gold, 4)));
    out.push(pathD(`M100,6 L128,${base - 1} L194,${base - 1} Z`, F(dk, 0.55)), line(100, 6, 128, base - 1, { stroke: dk, strokeWidth: 2.5 }));
    // winged sun disc and the watching eye on the lit face
    out.push(circle(70, 82, 9, P(lt, 2.5)), pathD('M60,82 Q44,74 30,84 Q46,82 60,88 Z M80,82 Q96,74 110,84 Q94,82 80,88 Z', P(lt, 2)));
    out.push(g([kohlEye(72, 108, 22, dk)], { opacity: 0.9 }));
    // band of glyphs along the base
    out.push(rect(12, base - 16, 176, 12, F(dk, 0.35)));
    const r = c.r; for (let x = 22; x < 180; x += 16) out.push(glyph(r.pick(GLYPHS), x, base - 10, 10, shade(dk, -0.2), 1.5));
    out.push(pathD(pyr, P('none', 4)));
    out.push(pathD(`M94,16 L20,${base - 20}`, S('#fff', 4, 0.5)), K.sparkle(86, 36, 9), K.sparkle(150, 96, 6, '#fff', 0.8));
    return out;
  }),

  box('sarcophagus', 2.2, 1.0, (c, W, H) => {
    const out = [], gr = EG.grey, lt = EG.greyLt, dk = shade(gr, -0.3), r = c.r;
    // box
    out.push(stoneBox(c, 4, 48, W - 8, H - 51, gr, { r: 3, chips: 3 }));
    out.push(rect(14, 54, W - 28, 10, F(shade(gr, 0.18), 0.8)));
    for (let x = 22; x < W - 20; x += 14) out.push(glyph(r.pick(GLYPHS), x, 59, 8, dk, 1.4));
    // palace-facade panelling
    for (let x = 18; x < W - 70; x += 22) out.push(rect(x, 68, 14, 22, { fill: 'none', stroke: dk, strokeWidth: 2 }, 1), line(x + 7, 70, x + 7, 88, { stroke: dk, strokeWidth: 1.5 }));
    // the two eyes at the head end, so the occupant can see out
    out.push(rect(W - 70, 67, 56, 24, F(shade(gr, 0.1), 0.7), 3));
    out.push(kohlEye(W - 54, 79, 18, EG.lapis), kohlEye(W - 28, 79, 18, EG.lapis));
    // the vaulted lid with raised end-boards
    out.push(pathD(`M10,36 Q${W / 2},18 ${W - 10},36 Z`, P(lt, 3)));
    out.push(pathD(`M2,50 L2,40 Q4,34 12,34 L${W - 12},34 Q${W - 4},34 ${W - 2},40 L${W - 2},50 Z`, P(lt, 3)));
    out.push(rect(2, 26, 16, 24, P(lt, 3), 3), rect(W - 18, 26, 16, 24, P(lt, 3), 3));
    out.push(rect(4, 44, W - 8, 5, F(dk, 0.35)), hlLine(24, 38, 120, 38, 2.5, 0.4));
    // a recumbent jackal guarding the lid: long body, forelegs out, tall ears
    const jx = W / 2 - 14, jb = 29, blk = '#2e2a30', j = [];
    j.push(pathD(`M${jx - 34},${jb - 2} Q${jx - 46},${jb - 1} ${jx - 44},${jb - 9}`, S(O, 5)), pathD(`M${jx - 34},${jb - 2} Q${jx - 46},${jb - 1} ${jx - 44},${jb - 9}`, S(blk, 2.2)));
    j.push(pathD(`M${jx - 34},${jb} Q${jx - 38},${jb - 4} ${jx - 30},${jb - 8} Q${jx - 10},${jb - 13} ${jx + 18},${jb - 10} L${jx + 24},${jb - 22} L${jx + 26},${jb - 32} L${jx + 30},${jb - 24} L${jx + 33},${jb - 33} L${jx + 35},${jb - 22} L${jx + 46},${jb - 16} L${jx + 46},${jb - 12} L${jx + 34},${jb - 12} L${jx + 32},${jb - 4} L${jx + 52},${jb - 3} L${jx + 52},${jb + 1} L${jx - 34},${jb + 1} Z`, P(blk, 3)));
    j.push(line(jx + 26, jb - 14, jx + 29, jb - 4, { stroke: EG.gold, strokeWidth: 3 }), circle(jx + 36, jb - 18, 2, F(EG.goldLt)), line(jx - 22, jb - 8, jx + 8, jb - 8, { stroke: '#4a4450', strokeWidth: 2.5 }));
    out.push(g(j, { transform: `translate(${jx} ${jb}) scale(0.78) translate(${-jx} ${-jb})` }));
    out.push(crack(c, 60, H - 4, 4, -20, dk, 3, 2));
    return out;
  }),

  box('spear_rack', 1.8, 1.6, (c, W, H) => {
    const out = [], wood = EG.palm, post = shade(EG.palm, -0.1);
    out.push(timber(c, 10, 50, 13, H - 53, post), timber(c, W - 23, 50, 13, H - 53, post));
    out.push(rect(3, H - 13, 30, 10, P(post), 2), rect(W - 33, H - 13, 30, 10, P(post), 2));
    out.push(timber(c, 5, 124, W - 10, 11, wood));
    const xs = [44, 70, 96, 122];
    xs.forEach((x, i) => out.push(spear(x, 4 + (i % 2) * 8, H - 10 - (i % 2) * 8)));
    // painted top rail: lapis and gold
    out.push(rect(5, 64, W - 10, 12, P(EG.lapis), 2), rect(7, 71, W - 14, 3.5, F(EG.lapisDk, 0.6)));
    for (let x = 14; x < W - 10; x += 12) out.push(rect(x, 66, 5, 8, F(EG.gold)));
    out.push(rect(3, 62, 14, 16, P(EG.gold, 2.5), 2), rect(W - 17, 62, 14, 16, P(EG.gold, 2.5), 2));
    for (const x of xs) out.push(pathD(`M${x - 6},64 v12 M${x + 6},64 v12`, S(O, 2)));
    // a cowhide shield leaning on the lower rail
    out.push(cowhide(148, 118, 34, 56, { clip: c.clip(rect(131, 90, 34, 56)) }));
    return out;
  }),

  box('dyke_sluice', 0.5, 3.0, (c, W, H) => {
    const out = [], wood = '#8a6440', dk = shade(wood, -0.35), earth = '#8a6a44';
    // the earth dyke the board sits in: a packed-mud cap, a few reeds
    out.push(...[[10, 30, -1], [18, 24, 1], [32, 26, -1], [40, 32, 1]].map(([x, y, d]) => pathD(`M${x},${y + 6} Q${x + d * 3},${y - 6} ${x + d * 5},${y - 16}`, S(O, 5.5)) + pathD(`M${x},${y + 6} Q${x + d * 3},${y - 6} ${x + d * 5},${y - 16}`, S(EG.leaf, 2.5))));
    out.push(pathD(`M3,44 Q4,28 25,26 Q46,28 47,44 Z`, P(earth, 3)), pathD(`M30,28 Q46,30 47,44 L30,44 Z`, F(shade(earth, -0.3), 0.5)), circle(14, 36, 2, F(shade(earth, 0.25))), circle(22, 32, 1.6, F(shade(earth, 0.25))));
    out.push(timber(c, 3, 42, W - 6, H - 45, wood, { grain: 0 }));
    // boards slotted between two posts
    for (let y = 58; y < H - 10; y += 26) out.push(line(5, y, W - 5, y, { stroke: dk, strokeWidth: 2 }));
    out.push(rect(3, 42, 7, H - 45, P(shade(wood, -0.15), 2.5)), rect(W - 10, 42, 7, H - 45, P(shade(wood, -0.15), 2.5)));
    // wet below the waterline, with leaks
    out.push(rect(10, 150, W - 20, H - 154, F('#1e3a5a', 0.35)));
    out.push(pathD('M10,150 q5,-5 10,0 t10,0 t10,0', S(EG.nile, 3)), pathD('M10,150 q5,-5 10,0 t10,0 t10,0', S('#fff', 1.2, 0.7)));
    for (const [x, y, l] of [[20, 166, 28], [30, 210, 40], [18, 252, 24]]) out.push(pathD(`M${x},${y} q2.5,${l / 2} 0,${l}`, S('#9ad8d0', 3)), circle(x, y + l + 5, 2.2, F('#9ad8d0')));
    out.push(ellipse(34, H - 12, 9, 6, F(E.leaf, 0.7)), ellipse(14, H - 8, 7, 4, F(E.leaf, 0.7)));
    for (const y of [70, 190]) out.push(lashing(3, y, W - 6, 10, PAL.rope, 2.5));
    // water plaque: this holds the Nile back
    out.push(rect(11, 96, 28, 28, P(EG.lime, 2.5), 3), glyph('water', 25, 110, 16, EG.lapis, 2.5));
    return out;
  }),

  box('pharaoh_statue', 1.2, 3.2, (c, W, H) => {
    const out = [], st = EG.sand, sh = EG.sandSh, deep = shade(sh, -0.2), r = c.r, cx = 60;
    // plinth with a cartouche
    out.push(rect(4, H - 36, W - 8, 33, P(st), 2), rect(6, H - 16, W - 12, 11, F(sh, 0.6)), rect(10, H - 46, W - 20, 12, P(st), 2));
    out.push(cartouche(r, 50, H - 33, 20, 16, deep, deep, 2));
    // feet
    out.push(rect(42, H - 56, 15, 12, P(st, 2.5), 4), rect(63, H - 56, 15, 12, P(st, 2.5), 4));
    // mummiform body: broad at the shoulders, narrowing to the feet (top-heavy on purpose)
    const body = `M16,96 Q20,84 34,82 L86,82 Q100,84 104,96 L96,170 Q88,230 82,${H - 54} L38,${H - 54} Q32,230 24,170 Z`, clip = c.clip(pathD(body));
    out.push(pathD(body, F(st)));
    out.push(g([pathD(`M70,80 L110,80 L110,${H} L74,${H} Q86,170 70,80 Z`, F(sh, 0.55)),
      ...[200, 222, 244].map(y => pathD(`M20,${y} Q60,${y + 8} 100,${y}`, S(deep, 2))),
      line(cx, 190, cx, H - 56, { stroke: deep, strokeWidth: 2.5 }),
      glyphColumn(r, cx, 196, H - 64, 11, EG.lapisDk, 1.8)], { clipPath: clip }));
    out.push(pathD(body, P('none')));
    // broad collar
    out.push(pathD('M28,86 Q60,124 92,86 L92,96 Q60,136 28,96 Z', P(EG.turq, 2.5)), pathD('M32,94 Q60,124 88,94', S(EG.gold, 2.5)));
    // arms crossed, holding the crook and flail
    out.push(tube('M24,110 Q34,148 64,140', 11, st), tube('M96,110 Q86,148 56,140', 11, st));
    out.push(tube('M52,148 L78,92 Q82,82 74,80', 4.5, EG.lapis), pathD('M78,92 L76,88', S(EG.gold, 3)));
    out.push(tube('M68,148 L42,96', 4.5, EG.gold), ...[[40, 92], [36, 100], [44, 88]].map(([x, y], i) => pathD(`M${x},${y} L${x - 10 + i * 2},${y - 4} L${x - 9 + i * 2},${y + 2} Z`, P(EG.lapis, 2))));
    out.push(circle(48, 142, 7, P(st, 2.5)), circle(72, 142, 7, P(st, 2.5)));
    // head: nemes with stripes, uraeus, false beard
    const nem = 'M60,8 Q92,8 96,40 L100,58 Q108,70 104,100 L86,100 L84,58 L36,58 L34,100 L16,100 Q12,70 20,58 L24,40 Q28,8 60,8 Z', nclip = c.clip(pathD(nem));
    out.push(pathD(nem, F(st)), g([stripes(0, 0, W, 110, EG.lapis, EG.gold, 7, true), pathD(nem, F(st, 0.25)), pathD('M76,0 L120,0 L120,110 L86,110 Q96,50 76,0 Z', F(sh, 0.45))], { clipPath: nclip }), pathD(nem, P('none')));
    out.push(rect(54, 76, 12, 18, P(shade(st, -0.06), 2.5), 3));
    const face = 'M38,34 L82,34 Q84,56 78,70 Q70,80 60,80 Q50,80 42,70 Q36,56 38,34 Z';
    out.push(pathD(face, P(st, 2.5)), pathD('M66,34 L82,34 Q84,56 78,70 Q72,78 62,80 Q74,62 66,34 Z', F(sh, 0.45)));
    out.push(pathD('M30,30 Q60,22 90,30 L90,38 Q60,30 30,38 Z', P(EG.gold, 2.5)), pathD('M56,30 Q54,18 60,16 Q66,18 64,30 Z', P(EG.gold, 2)));
    for (const x of [50, 70]) out.push(pathD(`M${x - 6},50 Q${x},45 ${x + 6},50 Q${x},53 ${x - 6},50 Z`, { fill: '#f8efd8', stroke: O, strokeWidth: 2 }), circle(x, 50, 2, F(O)));
    out.push(pathD('M43,44 Q50,41 56,44 M64,44 Q70,41 77,44', S(O, 2.2)), pathD('M60,52 L58,62 Q60,64 63,63', S(deep, 2)), pathD('M54,70 Q60,72 66,70', S(deep, 2)));
    out.push(hl('M22,104 L28,170', 3, 0.4), crack(c, 92, 120, -14, 40, deep, 4, 2));
    return out;
  }),

  box('reed_bundle', 1.4, 0.8, (c, W, H) => {
    const out = [], reed = EG.reed, dk = EG.reedDk, r = c.r;
    const bundle = (x, y, w, h) => {
      const d = `M${x},${y + h * 0.2} Q${x},${y} ${x + 10},${y} L${x + w - 8},${y + h * 0.12} Q${x + w + 6},${y - 4} ${x + w + 4},${y + h * 0.4} Q${x + w + 6},${y + h + 4} ${x + w - 8},${y + h * 0.88} L${x + 10},${y + h} Q${x},${y + h} ${x},${y + h * 0.8} Z`;
      const lines = [];
      for (let k = 1; k < 5; k++) lines.push(pathD(`M${x + 4},${y + h * k / 5} L${x + w - 6},${y + h * k / 5 + r.range(-2, 2)}`, S(dk, 1.6, 0.8)));
      return pathD(d, P(reed, 3)) + g(lines, { clipPath: c.clip(pathD(d)) }) + pathD(d, P('none')) +
        [x + w * 0.22, x + w * 0.62].map(bx => rect(bx, y - 2, 7, h + 4, P(PAL.rope, 2.5), 2)).join('') +
        [0.2, 0.42, 0.64].map(v => circle(x + 5, y + h * v, 2, F(dk))).join('');
    };
    out.push(bundle(4, 40, 116, 34), bundle(18, 8, 100, 30));
    // feathery heads poking out of the far end
    for (const [x, y] of [[124, 42], [130, 54], [126, 66], [120, 12], [126, 24]]) out.push(pathD(`M${x - 6},${y} Q${x + 4},${y - 6} ${x + 10},${y - 2} Q${x + 4},${y + 4} ${x - 6},${y + 2} Z`, P('#b8a050', 2)));
    out.push(hl('M14,48 L60,46', 2.5, 0.4), hl('M28,15 L70,14', 2.5, 0.4));
    return out;
  }),

  box('mudbrick_pier', 0.6, 3.0, (c, W, H) => {
    const out = [], mud = EG.mud, dk = EG.mudDk, lt = EG.mudLt, r = c.r;
    out.push(rect(4, 18, W - 8, H - 34, P(mud), 2));
    const bricks = [];
    let row = 0;
    for (let y = 20; y < H - 18; y += 13, row++) {
      bricks.push(line(4, y, W - 4, y, { stroke: dk, strokeWidth: 2 }));
      const off = row % 2 ? 0 : 13;
      for (let x = 4 + off; x < W - 4; x += 26) if (x > 6) bricks.push(line(x, y, x, y + 13, { stroke: dk, strokeWidth: 2 }));
      if (r.chance(0.25)) bricks.push(rect(r.range(8, W - 26), y + 2, r.range(10, 18), 9, F(lt, 0.6), 2));
    }
    bricks.push(rect(W - 18, 18, 14, H - 34, F(dk, 0.3)));
    bricks.push(pathD(blob([[8, 196], [24, 188], [40, 196], [34, 222], [12, 218]]), F('#c8a478', 0.6)));
    for (let i = 0; i < 26; i++) { const x = r.range(8, 50), y = r.range(24, H - 24), a = r.range(-0.6, 0.6); bricks.push(line(x, y, x + Math.cos(a) * 6, y + Math.sin(a) * 6, { stroke: EG.straw, strokeWidth: 1.5, opacity: 0.7 })); }
    out.push(g(bricks, { clipPath: c.clip(rect(5.5, 19.5, W - 11, H - 37)) }));
    out.push(rect(4, 18, W - 8, H - 34, P('none'), 2));
    // limestone cap and footing
    out.push(stoneBox(c, 3, 3, W - 6, 18, EG.lime, { chips: 0 }), stoneBox(c, 3, H - 19, W - 6, 16, EG.lime, { chips: 0 }));
    out.push(hlLine(9, 26, 9, 120, 2.5, 0.3));
    out.push(crack(c, 40, 140, -12, 60, shade(dk, -0.3), 5, 2.5));
    return out;
  }),
];

Object.assign(module.exports, { EG, glyph, GLYPHS, glyphColumn, cartouche, stripes, kohlEye, cowhide, spear, jar });
