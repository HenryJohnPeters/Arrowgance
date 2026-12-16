// Dialogue portraits, 256×256: busts on a round parchment backing. Big heads, dot eyes, a brow
// line for attitude. Original characters: no likeness to any real person or existing character.
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const B = require('./ui_brand.cjs');
const { OUTLINE, PAL, ERA, shade, mix, rect, circle, ellipse, line, pathD, g, svg, n, rng } = L;
const { T, P, oline, hi, flat, pts2d, starPts, tf, rot, hourglass } = K;

const SW = 3.5, Pp = (fill, o = {}) => P(fill, SW, o);
const ink = (d, w = 3, o = {}) => pathD(d, { fill: 'none', stroke: OUTLINE, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', ...o });
const stroke = (d, col, w = 3, o = {}) => pathD(d, { fill: 'none', stroke: col, strokeWidth: w, strokeLinecap: 'round', strokeLinejoin: 'round', ...o });
const eye = (x, y, r = 4.6) => circle(x, y, r, { fill: OUTLINE }) + circle(x - r * 0.3, y - r * 0.35, r * 0.3, { fill: '#fff', opacity: 0.85 });

/**
 * Round ledger-page backing. `body` is clipped to the inner field (shoulders run off the bottom);
 * `over` is drawn unclipped on top (heads, hats, plumes).
 */
function portrait(tint, body, over, { fieldCol = null, extra = '' } = {}) {
  const out = [], field = fieldCol || mix(T.parch, tint, 0.34);
  out.push(circle(128, 128, 122, Pp(T.parchDeep, { strokeWidth: 4 })), circle(128, 126, 119.5, { fill: T.parch }));
  out.push(circle(128, 128, 108, { fill: field }), circle(128, 128, 108, { fill: 'none', stroke: OUTLINE, strokeWidth: 2.5 }));
  out.push(circle(128, 128, 114.5, { fill: 'none', stroke: mix(tint, OUTLINE, 0.25), strokeWidth: 2, opacity: 0.8 }));
  // a lighter wedge of field, like a wash that pooled: the only "paper" texture
  out.push('<clipPath id="pf"><circle cx="128" cy="128" r="106.700"/></clipPath>');
  out.push(g(flat('M0,0 H150 L70,256 H0 Z', '#fff', 0.16) + extra + body, { 'clip-path': 'url(#pf)' }));
  out.push(over);
  out.push(circle(128, 128, 108, { fill: 'none', stroke: OUTLINE, strokeWidth: 2.5, opacity: 0 }));
  out.push(pathD('M22,96 A110,110 0 0 1 80,30', { fill: 'none', stroke: '#fff', strokeWidth: 3, strokeLinecap: 'round', opacity: 0.6 }));
  return svg(256, 256, out);
}

// ---------------------------------------------------------------- hero
function hero() {
  const r = rng('hero'), leather = PAL.leather, body = [], over = [];
  // quiver over the right shoulder
  for (const [x, y, c] of [[190, 118, T.wax], [202, 126, T.parchLight], [180, 128, T.wax]]) body.push(tf(oline('M0,6 V44', T.wood, 3.5, 2.5) + pathD('M0,-8 l8,8 v15 l-8,-7 l-8,7 v-15 Z', Pp(c, { strokeWidth: 3 })), `translate(${x} ${y}) rotate(18)`));
  body.push(pathD('M170,160 L212,150 L214,220 L176,222 Z', Pp(shade(leather, -0.2))));
  body.push(pathD('M34,262 C36,214 62,188 100,180 H156 C194,188 220,214 222,262 Z', Pp('#6b4326')), flat('M150,182 C194,190 218,216 222,262 H176 C176,226 168,200 150,182 Z', '#3f2614', 0.55));
  body.push(oline('M78,262 L170,190', shade(leather, -0.32), 13, 3), circle(124, 226, 7, Pp(T.gold, { strokeWidth: 3 })));
  body.push(stroke('M70,214 C96,230 160,230 186,214', '#4a2c18', 3.5));
  // hood
  const hood = 'M134,34 C150,26 166,30 174,38 C162,40 156,46 154,52 C180,70 192,98 190,128 C188,156 174,180 158,192 C140,204 116,204 98,192 C82,180 68,156 66,128 C64,84 92,44 134,34 Z';
  over.push(pathD(hood, Pp(leather, { strokeWidth: 4 })));
  over.push(flat('M154,52 C180,70 192,98 190,128 C188,156 174,180 158,192 C150,197 140,200 132,201 C160,176 172,146 170,116 C168,90 162,70 154,52 Z', '#55351d', 0.65));
  over.push(stroke('M78,112 C80,86 96,62 120,50', '#a5713f', 5, { opacity: 0.9 }));
  const rim = 'M128,62 C100,64 82,92 84,126 C86,160 106,184 128,186 C150,184 170,160 172,126 C174,92 156,64 128,62 Z';
  const face = 'M128,72 C106,74 92,98 94,126 C96,156 110,176 128,178 C146,176 160,156 162,126 C164,98 150,74 128,72 Z';
  over.push(pathD(rim, Pp('#8f5d36', { strokeWidth: 3 })), `<clipPath id="hf"><path d="${face}"/></clipPath>`);
  const fo = [rect(80, 60, 100, 130, { fill: '#c98d64' })];
  fo.push(flat('M140,120 C152,136 156,156 150,182 H170 V110 Z', '#8a5a3c', 0.55));
  fo.push(flat('M98,144 C104,168 116,178 128,179 C140,178 152,168 158,144 C150,156 140,160 128,160 C116,160 106,156 98,144 Z', '#7a5038', 0.85));
  for (let i = 0; i < 26; i++) { const a = r.range(0.1, Math.PI - 0.1), rr = r.range(0.8, 1.02); fo.push(circle(128 + Math.cos(a) * 26 * rr, 147 + Math.sin(a) * 26 * rr, 1.1, { fill: '#3a2618', opacity: 0.85 })); }
  fo.push(stroke('M118,157 Q128,155 139,158', '#3a2618', 2.8), stroke('M124,134 Q123,144 127,146 Q131,147 133,144', '#7a4e34', 2.6));
  fo.push(pathD('M80,60 H180 V128 Q128,142 80,128 Z', { fill: '#1d1410' }), flat('M80,128 Q128,142 180,128 V136 Q128,152 80,136 Z', '#1d1410', 0.38));
  over.push(g(fo, { 'clip-path': 'url(#hf)' }), pathD(face, { fill: 'none', stroke: OUTLINE, strokeWidth: 2.5 }));
  for (const sx of [-1, 1]) {
    const ex = 128 + sx * 15, ey = 116;
    over.push(ellipse(ex, ey, 5.6, 3.4, { fill: '#fffbe8', transform: `rotate(${-sx * 14} ${ex} ${ey})` }));
    over.push(stroke(`M${ex - sx * 8},${ey - 2} L${ex + sx * 8},${ey - 7.500}`, '#1d1410', 3.6));
  }
  return portrait(ERA.medieval.leaf, body.join(''), over.join(''));
}

// ---------------------------------------------------------------- narrator: an hourglass crossed with an arrow
function narrator() {
  const r = rng('narrator'), extra = [], over = [];
  for (let i = 0; i < 12; i++) { const a = i * 30 * Math.PI / 180, r0 = i % 3 ? 96 : 90; extra.push(line(128 + Math.cos(a) * r0, 128 + Math.sin(a) * r0, 128 + Math.cos(a) * 104, 128 + Math.sin(a) * 104, { stroke: T.gold, strokeWidth: i % 3 ? 3 : 5, opacity: 0.8 })); }
  for (let i = 0; i < 9; i++) { const a = r.range(0, 6.28), rr = r.range(40, 84); extra.push(pathD(pts2d(starPts(128 + Math.cos(a) * rr, 128 + Math.sin(a) * rr, r.range(4, 8), 1.4, 4)), { fill: T.goldLight, opacity: 0.8 })); }
  // the arrow crosses behind the glass, nock low-left, tip high-right, both ends well inside the rim
  over.push(tf(B.bigArrow(176, { shaftW: 7, sw: 3.5, scale: 0.66 }), 'translate(190 66) rotate(-45)'));
  over.push(hourglass(128, 130, 88, 136, { sw: 4, sand: T.blueLight, frame: T.gold, glass: '#fbf4dc' }));
  // arrowhead passes in front of the lower bulb's edge so the two read as crossed
  return portrait(T.ink, '', over.join(''), { fieldCol: '#2b3654', extra: extra.join('') });
}

// ---------------------------------------------------------------- medieval: Lord Pemberton
function pemberton() {
  const skin = '#f2d0ac', blue = ERA.medieval.a, body = [], over = [];
  body.push(pathD('M36,262 C40,214 70,190 104,184 H152 C186,190 216,214 220,262 Z', Pp(blue)), flat('M152,186 C186,192 214,216 220,262 H180 C180,230 170,204 152,186 Z', '#1c3c6c', 0.6));
  // ermine collar and chain of office
  body.push(pathD('M84,196 C96,180 160,180 172,196 C176,214 160,226 128,228 C96,226 80,214 84,196 Z', Pp('#f4efe4')));
  for (const [x, y] of [[98, 206], [116, 214], [140, 214], [158, 206], [128, 200]]) body.push(pathD(`M${x},${y - 4} l2.5,7 h-5 Z`, { fill: OUTLINE }));
  body.push(stroke('M92,226 Q128,252 164,226', T.gold, 5), stroke('M92,226 Q128,252 164,226', T.goldDeep, 1.5, { strokeDasharray: '1 7' }), pathD(pts2d(starPts(128, 244, 9, 6, 4)), Pp(T.gold, { strokeWidth: 2.5 })));
  // the ledger, held close
  body.push(tf(rect(0, 0, 58, 44, Pp('#7a2e2e'), 3) + rect(5, 4, 50, 36, Pp(T.parchLight, { strokeWidth: 2.5 }), 2) + stroke('M12,14 H46 M12,22 H46 M12,30 H36', T.inkLine, 2, { opacity: 0.7 }) + rect(24, -3, 7, 50, { fill: T.wax, stroke: OUTLINE, strokeWidth: 2 }), 'translate(152 196) rotate(-12)'));
  // neck, pageboy hair, long face
  over.push(rect(116, 164, 24, 26, Pp(shade(skin, -0.12))));
  over.push(pathD('M88,100 C80,120 82,150 92,160 L104,150 L100,104 Z', Pp('#6a4428')), pathD('M168,100 C176,120 174,150 164,160 L152,150 L156,104 Z', Pp('#55351d')));
  const head = 'M94,112 C92,82 164,82 162,112 C162,140 148,174 128,176 C108,174 94,140 94,112 Z';
  over.push(pathD(head, Pp(skin)), flat('M150,96 C160,104 162,112 162,116 C161,140 148,172 130,176 C146,156 154,128 150,96 Z', '#c99a76', 0.6));
  // pinched features: eyes close together, brows climbing in the middle, a long nose, a mouth like a coin slot
  over.push(eye(116, 122, 4.2), eye(140, 122, 4.2));
  over.push(ink('M104,112 L120,106', 3.2), ink('M152,112 L136,106', 3.2));
  over.push(stroke('M128,116 C126,130 122,142 126,146 C130,148 133,146 134,143', '#b8825c', 3));
  over.push(ink('M121,157 H135', 2.6), stroke('M112,152 Q120,148 127,152 M129,152 Q136,148 144,152', '#55351d', 3));
  over.push(pathD('M124,166 L128,180 L132,166 Z', Pp('#55351d', { strokeWidth: 2.5 })));
  over.push(circle(102, 138, 6, { fill: '#e89a8a', opacity: 0.35 }), circle(154, 138, 6, { fill: '#e89a8a', opacity: 0.35 }));
  // floppy cap with a feather that cost more than the cap
  const feather = 'M160,84 C170,56 188,34 214,26 C214,50 198,76 170,92 Z';
  over.push(pathD(feather, Pp('#f4efe4')), stroke('M164,86 C180,62 196,42 212,28', '#b8b0a0', 2.5), stroke('M178,72 l12,2 M186,60 l12,0 M194,48 l10,-2 M176,62 l-2,-10 M186,50 l-2,-10', '#b8b0a0', 2));
  over.push(pathD('M80,104 C58,84 70,48 108,42 C150,34 190,52 182,90 C180,100 174,104 168,106 C140,94 108,94 80,104 Z', Pp(ERA.medieval.b)));
  over.push(flat('M150,44 C180,52 188,70 182,90 C180,100 174,104 168,106 C160,102 152,100 144,98 C164,84 166,62 150,44 Z', '#8a2019', 0.6), hi('M82,76 C88,60 100,52 114,50', 4, 0.35));
  over.push(pathD('M78,104 C108,90 142,90 170,104 L168,114 C140,102 108,102 82,114 Z', Pp('#8a2019')));
  over.push(circle(162, 92, 8, Pp(T.gold, { strokeWidth: 3 })), circle(162, 92, 3, { fill: blue }));
  return portrait(ERA.medieval.a, body.join(''), over.join(''));
}

// ---------------------------------------------------------------- prehistoric: Oona
function oona() {
  const skin = '#b97a56', lo = '#8a5a3c', hair = '#dcd8ce', hide = '#8a6a48', body = [], over = [];
  body.push(pathD('M30,262 C36,214 66,192 100,184 H156 C190,192 220,214 226,262 Z', Pp(hide)), flat('M156,186 C190,194 220,216 226,262 H186 C184,230 174,206 156,186 Z', '#5e4630', 0.6));
  body.push(pathD('M60,208 l10,10 l10,-12 l10,14 l10,-12 l10,14 l10,-12 l8,12 l10,-14 l10,12 l10,-14 l10,12 l10,-12 l10,10', { fill: 'none', stroke: '#5e4630', strokeWidth: 3, strokeLinejoin: 'round', strokeLinecap: 'round' }));
  for (const [x, y] of [[66, 232], [92, 244], [170, 240], [196, 230], [128, 250]]) body.push(ellipse(x, y, 6, 4, { fill: '#5e4630', opacity: 0.6 }));
  // tooth necklace
  body.push(stroke('M94,192 Q128,224 162,192', '#3a2618', 2.5));
  for (let i = 0; i < 5; i++) { const t = (i + 0.5) / 5, x = 94 + 68 * t, y = 192 + 32 * 4 * t * (1 - t) * 0.5 + 0; body.push(pathD(`M${n(x - 4)},${n(y)} L${n(x)},${n(y + 13)} L${n(x + 4)},${n(y)} Z`, Pp(PAL.bone, { strokeWidth: 2.5 }))); }
  over.push(rect(114, 166, 28, 24, Pp(lo)));
  // hair swept up into a bun, pinned with two bones
  const pin = a => tf(oline('M-34,0 H34', PAL.bone, 5, 2.5) + circle(-36, -3.5, 4.5, Pp(PAL.bone, { strokeWidth: 2.5 })) + circle(-36, 3.5, 4.5, Pp(PAL.bone, { strokeWidth: 2.5 })) + circle(-35, 0, 3.5, { fill: PAL.bone }) + pathD('M34,-3.500 L44,0 L34,3.500 Z', Pp(PAL.bone, { strokeWidth: 2.5 })), `translate(128 52) rotate(${a})`);
  over.push(pin(-28));
  over.push(circle(128, 54, 24, Pp(hair)), stroke('M112,50 Q128,38 144,50 M114,62 Q128,52 142,62', '#aaa69c', 2.5));
  over.push(pin(24));
  over.push(pathD('M80,128 C72,84 100,66 128,66 C156,66 184,84 176,128 L166,150 H90 Z', Pp(hair)));
  const head = 'M86,120 C86,92 170,92 170,120 C170,150 152,176 128,176 C104,176 86,150 86,120 Z';
  over.push(pathD(head, Pp(skin)), flat('M156,100 C168,110 170,118 170,122 C169,150 152,174 130,176 C150,160 160,134 156,100 Z', lo, 0.55));
  over.push(pathD('M86,116 C92,88 116,84 128,96 C140,84 164,88 170,116 C160,100 140,98 128,104 C116,98 96,100 86,116 Z', Pp(hair)), stroke('M100,98 Q112,92 122,98 M134,98 Q146,92 158,98', '#aaa69c', 2.5));
  // sharp-eyed and unimpressed: flat lids sitting on the eyes, one brow a notch higher
  over.push(eye(110, 128, 4.8), eye(146, 128, 4.8));
  over.push(pathD('M100,122 H121 V126.500 H100 Z M136,122 H157 V126.500 H136 Z', { fill: skin }), ink('M99,125 L122,126', 3.4), ink('M134,126 L158,124', 3.4));
  over.push(ink('M100,115 L120,117', 3), ink('M136,113 L158,110', 3));
  over.push(stroke('M94,132 l5,3 M94,138 l5,0 M162,132 l-5,3 M162,138 l-5,0', lo, 2), stroke('M108,106 H148 M114,100 H142', lo, 2, { opacity: 0.7 }));
  over.push(stroke('M122,136 C120,142 122,147 128,147 C134,147 136,142 134,136', lo, 3));
  over.push(ink('M114,160 Q128,155 143,160', 2.8), stroke('M110,150 Q112,156 108,162 M146,150 Q144,156 148,162', lo, 2));
  for (const sx of [-1, 1]) for (const k of [0, 1, 2]) over.push(circle(128 + sx * (22 + k * 7), 144 + k * 1.5, 2.4, { fill: PAL.lava }));
  over.push(circle(84, 138, 6.5, { fill: 'none', stroke: OUTLINE, strokeWidth: 6 }), circle(84, 138, 6.5, { fill: 'none', stroke: PAL.bone, strokeWidth: 3 }), circle(172, 138, 6.5, { fill: 'none', stroke: OUTLINE, strokeWidth: 6 }), circle(172, 138, 6.5, { fill: 'none', stroke: PAL.bone, strokeWidth: 3 }));
  return portrait(ERA.prehistoric.accent, body.join(''), over.join(''));
}

// ---------------------------------------------------------------- roman: Senator Flavius Cautus
function cautus() {
  const skin = '#dba27c', lo = '#b07850', toga = '#f2ecda', body = [], over = [];
  body.push(pathD('M28,262 C34,214 66,192 100,184 H156 C192,192 222,214 228,262 Z', Pp(toga)), flat('M156,186 C192,194 222,216 228,262 H190 C188,230 176,206 156,186 Z', '#c4b896', 0.6));
  body.push(pathD('M96,186 C120,214 160,236 214,244 L222,262 H150 C120,246 96,222 84,196 Z', Pp('#7a2a4a')));
  body.push(stroke('M60,216 C80,232 104,246 130,256 M76,204 C88,214 100,222 112,228 M170,198 C182,206 196,220 204,238', '#c4b896', 3));
  body.push(circle(166, 198, 9, Pp(T.gold, { strokeWidth: 3 })), circle(166, 198, 3.5, { fill: T.wax }));
  over.push(pathD('M110,160 H146 V192 Q128,202 110,192 Z', Pp(lo)));
  // jowly head, wider at the bottom
  const head = 'M88,108 C88,74 168,74 168,108 C168,124 176,138 172,154 C168,172 148,180 128,180 C108,180 88,172 84,154 C80,138 88,124 88,108 Z';
  over.push(pathD(head, Pp(skin)), flat('M154,86 C166,96 168,104 168,110 C168,124 176,138 172,154 C168,170 152,178 134,180 C154,164 160,132 154,86 Z', lo, 0.5));
  over.push(pathD('M84,118 C78,108 82,92 92,90 L94,116 Z', Pp('#c8c4b8', { strokeWidth: 3 })), pathD('M172,118 C178,108 174,92 164,90 L162,116 Z', Pp('#a8a498', { strokeWidth: 3 })));
  // sidelong glance: whites with the pupils parked hard right; one brow up
  for (const x of [110, 146]) over.push(ellipse(x, 120, 9.5, 7, { fill: '#fbf6ea', stroke: OUTLINE, strokeWidth: 2.5 }), circle(x + 5, 120.5, 4, { fill: OUTLINE }));
  over.push(pathD('M99,113 H121 V117 H99 Z M135,113 H157 V117 H135 Z', { fill: skin }), ink('M99,116 Q110,113 121,116', 2.8), ink('M135,116 Q146,113 157,116', 2.8));
  over.push(ink('M98,108 L122,108', 3.4), ink('M134,102 Q146,94 160,100', 3.4));
  over.push(pathD('M126,112 C124,126 114,140 120,146 C126,151 136,150 138,142 C138,134 132,124 132,112 Z', { fill: shade(skin, -0.1), stroke: lo, strokeWidth: 2.5, strokeLinejoin: 'round' }));
  over.push(ink('M116,160 Q128,160 138,157 Q142,156 144,152', 2.8), stroke('M104,166 Q128,178 152,166', lo, 2.5), stroke('M98,140 Q96,150 102,156 M160,140 Q162,150 156,156', lo, 2.2));
  // laurel wreath on a balding crown
  const leaf = (x, y, a, c) => tf(pathD('M0,0 C6,-8 18,-8 25,0 C18,6 6,6 0,0 Z', Pp(c, { strokeWidth: 2.5 })), `translate(${n(x)} ${n(y)}) rotate(${n(a)})`);
  const green = '#6f9248', green2 = '#8cae5a';
  for (let i = 0; i < 6; i++) {
    const t = i / 5, xl = 84 + t * 36, yl = 104 - Math.sin(t * Math.PI / 2) * 22;
    over.push(leaf(xl, yl, -78 + t * 62, i % 2 ? green : green2), leaf(256 - xl, yl, -102 - t * 62, i % 2 ? green2 : green));
  }
  over.push(circle(128, 80, 5, Pp(T.gold, { strokeWidth: 2.5 })));
  return portrait(ERA.roman.accent, body.join(''), over.join(''));
}

// ---------------------------------------------------------------- west: Mrs Abigail Thorne
function thorne() {
  const skin = '#f2d0ac', lo = '#cfa07c', hair = '#8a4a2c', dress = '#3a4a56', body = [], over = [];
  body.push(pathD('M36,262 C42,216 70,194 102,186 H154 C186,194 214,216 220,262 Z', Pp(dress)), flat('M154,188 C186,196 214,218 220,262 H182 C182,232 172,208 154,188 Z', '#232e38', 0.6));
  body.push(stroke('M128,214 V262', '#232e38', 3), [228, 244].map(y => circle(128, y, 3.2, { fill: T.gold, stroke: OUTLINE, strokeWidth: 1.5 })).join(''));
  body.push(stroke('M70,214 C84,206 94,204 104,206 M186,214 C172,206 162,204 152,206', '#55687a', 3));
  // high lace collar and the cameo
  over.push(pathD('M106,166 H150 L154,196 C146,206 110,206 102,196 Z', Pp('#f6f1e6')), stroke('M106,180 H150 M104,190 H152', '#c9c2b0', 2));
  over.push(pathD('M102,196 q4.500,8 9,0 q4.500,8 9,0 q4,8 8,0 q4,8 8,0 q4.500,8 9,0 q4.500,8 9,0', { fill: '#f6f1e6', stroke: OUTLINE, strokeWidth: 2.5, strokeLinejoin: 'round' }));
  over.push(ellipse(128, 196, 11, 13.5, Pp(T.gold, { strokeWidth: 3 })), ellipse(128, 196, 7.5, 10, { fill: '#e89a86', stroke: T.goldDeep, strokeWidth: 1.5 }), pathD('M126,189 C131,189 132,194 130,196 L132,199 L129,200 C129,203 127,204 124,204 C125,199 123,193 126,189 Z', { fill: '#fbf6ea' }));
  // hair: centre parting, drawn back hard into a bun
  over.push(circle(128, 56, 20, Pp(hair)), stroke('M116,52 Q128,44 140,52', '#5e2e18', 2.5), rect(118, 70, 20, 8, Pp('#232e38', { strokeWidth: 2.5 }), 3));
  over.push(pathD('M82,128 C76,90 100,70 128,70 C156,70 180,90 174,128 L166,140 H90 Z', Pp(hair)));
  const head = 'M88,118 C88,90 168,90 168,118 C168,148 150,176 128,176 C106,176 88,148 88,118 Z';
  over.push(pathD(head, Pp(skin)), flat('M154,98 C166,108 168,116 168,120 C167,148 150,174 130,176 C150,160 158,132 154,98 Z', lo, 0.5));
  over.push(pathD('M88,116 C90,92 112,82 128,92 C144,82 166,92 168,116 C158,100 142,98 128,100 C114,98 98,100 88,116 Z', Pp(hair)), stroke('M128,74 V98', '#5e2e18', 2.5), hi('M98,96 Q108,88 118,90', 3, 0.3));
  over.push(circle(84, 134, 3.5, Pp(T.goldLight, { strokeWidth: 2 })), circle(172, 134, 3.5, Pp(T.goldLight, { strokeWidth: 2 })));
  over.push(circle(104, 142, 7, { fill: '#e8907c', opacity: 0.3 }), circle(152, 142, 7, { fill: '#e8907c', opacity: 0.3 }));
  // brisk: level brows, one a fraction raised; small round spectacles
  over.push(eye(111, 126, 4.4), eye(145, 126, 4.4));
  over.push(ink('M100,112 L120,113', 3), ink('M136,111 L157,108', 3));
  for (const x of [111, 145]) over.push(circle(x, 126, 12.5, { fill: '#fff', opacity: 0.16 }), circle(x, 126, 12.5, { fill: 'none', stroke: OUTLINE, strokeWidth: 5 }), circle(x, 126, 12.5, { fill: 'none', stroke: T.gold, strokeWidth: 2.4 }));
  over.push(stroke('M123.500,125 Q128,121 132.500,125', OUTLINE, 5), stroke('M123.500,125 Q128,121 132.500,125', T.gold, 2.4), stroke('M98.500,125 L88,121 M157.500,125 L168,121', T.goldDark, 2.2));
  over.push(stroke('M126,136 C125,142 126,146 130,146', lo, 2.8));
  over.push(ink('M117,158 Q128,160 138,157 L141,155', 2.8));
  return portrait(ERA.west.accent, body.join(''), over.join(''));
}

// ---------------------------------------------------------------- sixties: Detective Inspector Hale
function hale() {
  const r = rng('hale'), skin = '#e4b690', lo = '#b8875f', coat = '#b89a6a', coatLo = '#8a7048', body = [], over = [];
  body.push(pathD('M26,262 C32,212 64,192 100,184 H156 C192,192 224,212 230,262 Z', Pp(coat)), flat('M156,186 C192,194 224,214 230,262 H190 C188,230 176,206 156,186 Z', coatLo, 0.6));
  body.push(pathD('M110,186 H146 L138,262 H118 Z', Pp('#f2eee2')));
  body.push(pathD('M122,206 L134,204 L138,216 L132,262 H122 L120,218 Z', Pp('#7a2430')), pathD('M119,198 L135,196 L138,210 L122,212 Z', Pp('#8f2c38')));
  body.push(pathD('M104,184 L84,206 L112,228 L120,262 H60 C60,230 76,200 104,184 Z', Pp(coat)), pathD('M152,184 L172,206 L144,228 L136,262 H196 C196,230 180,200 152,184 Z', Pp(shade(coat, -0.1))));
  body.push(stroke('M84,206 L112,228 M172,206 L144,228', coatLo, 3), stroke('M48,238 H74 M182,238 H208', coatLo, 3));
  // turned-up collar behind the jaw
  over.push(pathD('M92,150 L82,196 L112,186 Z', Pp(coat)), pathD('M164,150 L174,196 L144,186 Z', Pp(shade(coat, -0.12))));
  over.push(rect(114, 164, 28, 26, Pp(lo)));
  const head = 'M88,110 C88,84 168,84 168,110 V146 C168,164 150,178 128,178 C106,178 88,164 88,146 Z';
  over.push(pathD(head, Pp(skin)), flat('M156,96 C166,104 168,110 168,112 V146 C168,164 152,176 132,178 C150,166 158,138 156,96 Z', lo, 0.5));
  // five o'clock shadow
  over.push(`<clipPath id="hh"><path d="${head}"/></clipPath>`, g(flat('M84,140 C100,150 112,152 128,152 C144,152 156,150 172,140 V182 H84 Z', '#8a7462', 0.45) + Array.from({ length: 30 }, () => circle(r.range(94, 162), r.range(150, 174), 1, { fill: '#4a3a30', opacity: 0.7 })).join(''), { 'clip-path': 'url(#hh)' }));
  over.push(pathD('M88,116 L84,138 L92,150 L94,118 Z', Pp('#3a3030', { strokeWidth: 3 })), pathD('M168,116 L172,138 L164,150 L162,118 Z', Pp('#2a2222', { strokeWidth: 3 })));
  // tired eyes: lids at half mast, bags underneath, brows sagging outwards
  over.push(eye(110, 128, 4.6), eye(146, 128, 4.6));
  over.push(pathD('M100,120 H121 V126.500 H100 Z M136,120 H157 V126.500 H136 Z', { fill: skin }), ink('M100,125 Q110,128 121,126', 3), ink('M135,126 Q146,128 157,125', 3));
  over.push(stroke('M101,136 Q110,141 120,137 M136,137 Q146,141 156,136', lo, 2.5), stroke('M103,141 Q110,144 117,142 M139,142 Q146,144 153,141', lo, 1.8, { opacity: 0.7 }));
  over.push(ink('M98,119 L121,114', 3.4), ink('M158,119 L135,114', 3.4));
  over.push(stroke('M128,124 C127,136 122,144 126,148 C130,150 134,148 135,145', lo, 3));
  over.push(ink('M116,161 H140', 2.8), stroke('M110,154 Q112,160 110,166', lo, 2));
  // trilby, brim low, casting a shadow across the brow
  over.push(`<clipPath id="hh2"><path d="${head}"/></clipPath>`, g(flat('M80,84 H176 V108 Q128,116 80,108 Z', '#3a2c24', 0.3), { 'clip-path': 'url(#hh2)' }));
  const hat = '#6e665e', hatLo = '#4e4842';
  over.push(pathD('M92,96 C88,62 100,38 118,40 C124,41 126,45 128,46 C130,45 132,41 138,40 C156,38 168,62 164,96 Z', Pp(hat)), flat('M146,42 C160,48 168,66 164,96 H144 C154,80 154,58 146,42 Z', hatLo, 0.6), stroke('M128,48 V62', hatLo, 3), hi('M100,74 C100,60 106,50 114,46', 3.5, 0.3));
  over.push(pathD('M91,80 C110,86 146,86 165,80 L166,96 C146,102 110,102 90,96 Z', Pp('#24222c')));
  over.push(pathD('M58,102 C80,88 176,88 198,102 C202,106 198,110 192,108 C160,98 96,98 64,108 C58,110 54,106 58,102 Z', Pp(hat)), flat('M128,92 C160,92 186,98 198,102 C202,106 198,110 192,108 C170,101 148,99 128,99 Z', hatLo, 0.6));
  return portrait(ERA.sixties.accent, body.join(''), over.join(''), { fieldCol: mix(T.parch, '#5a3a78', 0.4) });
}

// ---------------------------------------------------------------- future: MABEL
function mabel() {
  const steel = PAL.metal, lo = PAL.metalDark, cyan = ERA.future.accent, mag = ERA.future.b, body = [], over = [];
  // chassis below the head, with a hazard stripe and a service arm holding a spanner
  body.push(pathD('M84,262 L94,196 H162 L172,262 Z', Pp(lo)), `<clipPath id="hz"><rect x="92" y="212" width="72" height="16"/></clipPath>`);
  body.push(rect(92, 212, 72, 16, { fill: PAL.yellow }), g([0, 1, 2, 3, 4, 5].map(i => pathD(`M${88 + i * 16},228 l10,-16 h8 l-10,16 Z`, { fill: OUTLINE })).join(''), { 'clip-path': 'url(#hz)' }), rect(92, 212, 72, 16, { fill: 'none', stroke: OUTLINE, strokeWidth: 3 }));
  body.push(circle(104, 244, 3, { fill: OUTLINE }), circle(152, 244, 3, { fill: OUTLINE }));
  over.push(rect(116, 176, 24, 24, Pp(lo), 2), stroke('M118,184 H138 M118,191 H138', OUTLINE, 2));
  over.push(oline('M186,196 C204,204 212,214 208,232', steel, 7, 3), tf(pathD('M-7,-30 V-20 Q-7,-16 -4,-14 V16 Q-4,20 0,20 Q4,20 4,16 V-14 Q7,-16 7,-20 V-30 H3 V-23 H-3 V-30 Z', Pp(T.gold, { strokeWidth: 3 })), 'translate(206 224) rotate(24)'), circle(207, 234, 6, Pp(lo, { strokeWidth: 3 })));
  // antenna and rotor pods
  over.push(oline('M128,60 V40', steel, 4, 3), circle(128, 34, 14, { fill: mag, opacity: 0.25 }), circle(128, 34, 8, Pp(mag, { strokeWidth: 3 })), circle(125.500, 31.500, 2.4, { fill: '#fff', opacity: 0.9 }));
  for (const sx of [-1, 1]) {
    const x = 128 + sx * 86;
    over.push(rect(Math.min(x, x - sx * 16), 108, 16, 14, Pp(lo, { strokeWidth: 3 })));
    over.push(rect(x - 13, 92, 26, 46, Pp(sx < 0 ? steel : shade(steel, -0.12)), 9), circle(x, 104, 5, { fill: cyan, stroke: OUTLINE, strokeWidth: 2 }), stroke(`M${x - 6},120 H${x + 6} M${x - 6},127 H${x + 6}`, lo, 2.5));
    over.push(ellipse(x, 86, 24, 5, { fill: '#fff', opacity: 0.35, stroke: OUTLINE, strokeWidth: 2 }), line(x, 86, x, 92, { strokeWidth: 3 }));
  }
  // head unit and screen
  over.push(rect(60, 60, 136, 122, Pp(steel, { strokeWidth: 4 }), 26), flat('M168,62 Q196,64 196,90 V152 Q196,180 168,182 H150 Q176,172 176,150 V94 Q176,70 150,62 Z', lo, 0.6), hi('M74,104 V86 Q74,74 88,72 H108', 4, 0.5));
  over.push(rect(74, 76, 108, 90, Pp('#0c1a2e', { strokeWidth: 3.5 }), 16), flat('M82,84 H128 L98,160 H82 Z', '#fff', 0.05));
  for (const [x, y] of [[67, 68], [189, 68], [67, 174], [189, 174]]) over.push(circle(x, y, 0, {}));
  // pixel face: square eyes, a stepped smile, on an 8 px grid
  const px = (cx, cy, col = cyan) => rect(cx, cy, 8, 8, { fill: col });
  const pix = [];
  for (const ex of [96, 144]) for (let i = 0; i < 2; i++) for (let j = 0; j < 3; j++) pix.push(px(ex + i * 8, 96 + j * 8));
  for (let i = 0; i < 6; i++) pix.push(px(104 + i * 8, 144));
  pix.push(px(96, 136), px(152, 136), px(88, 128), px(160, 128));
  over.push(g(pix, { opacity: 0.3, transform: 'translate(128 124) scale(1.12) translate(-128 -124)' }), g(pix), px(96, 96, '#d8fff8'), px(144, 96, '#d8fff8'));
  over.push(px(84, 112, mag) + px(164, 112, mag));
  over.push(stroke('M80,100 H176 M80,116 H176 M80,132 H176 M80,148 H176', '#0c1a2e', 1.2, { opacity: 0.35 }));
  return portrait(ERA.future.accent, body.join(''), over.join(''), { fieldCol: mix(T.parch, ERA.future.a, 0.45) });
}

// ---------------------------------------------------------------- egypt: Khentet, Overseer of Royal Works
function khentet() {
  const skin = '#b27650', lo = '#8a5638', linen = '#f1ead8', linenLo = '#cbbf9e', wig = '#221c24', wigLine = '#4a4458', E = ERA.egypt, body = [], over = [];
  body.push(pathD('M32,262 C38,214 68,192 102,186 H154 C188,192 218,214 224,262 Z', Pp(linen)), flat('M154,188 C188,196 218,216 224,262 H184 C184,230 174,206 154,188 Z', linenLo, 0.6));
  body.push(stroke('M62,226 L80,262 M84,214 L104,262 M172,214 L156,262 M194,226 L178,262', linenLo, 2.5));
  // the cubit rod over her shoulder: dark wood, gold-leaf divisions
  const rod = [rect(-6, -80, 12, 170, Pp('#5a3c26', { strokeWidth: 3 }), 2)];
  for (let k = 0; k < 9; k++) rod.push(line(-6, -70 + k * 16, k % 2 ? -1 : 2, -70 + k * 16, { stroke: T.goldLight, strokeWidth: 2 }));
  rod.push(rect(-7, -86, 14, 10, Pp(T.gold, { strokeWidth: 3 }), 2), hi('M-3,-72 V40', 2, 0.3));
  body.push(tf(rod.join(''), 'translate(192 196) rotate(16)'));
  // broad collar of faience beads, lapis and carnelian
  const collar = 'M72,198 C80,246 176,246 184,198 L158,184 C150,212 106,212 98,184 Z';
  body.push(`<clipPath id="kc"><path d="${collar}"/></clipPath>`, pathD(collar, Pp('#3f9a8c')));
  body.push(g([[18, '#3f9a8c', 9], [27, E.accent, 7], [35, '#f1ead8', 4], [42, '#b8503a', 7], [51, T.gold, 6]].map(([d, c, w]) => pathD(`M${70 - d * 0.1},${184} C${82 - d * 0.2},${206 + d * 0.9} ${174 + d * 0.2},${206 + d * 0.9} ${186 + d * 0.1},184`, { fill: 'none', stroke: c, strokeWidth: w, transform: `translate(0 ${d - 22})` })).join(''), { 'clip-path': 'url(#kc)' }));
  body.push(pathD(collar, { fill: 'none', stroke: OUTLINE, strokeWidth: SW }));
  over.push(rect(115, 164, 26, 24, Pp(lo)));
  // the reed pen she keeps tucked behind an ear (the wig hides its lower end)
  over.push(oline('M156,118 L198,62', '#c9a86a', 4, 2.5), pathD('M196,64 L202,56 L200,66 Z', { fill: OUTLINE }));
  // a chin-length wig, blunt fringe, behind the face
  over.push(pathD('M76,156 C66,104 92,66 128,66 C164,66 190,104 180,156 Q176,164 166,162 H90 Q80,164 76,156 Z', Pp(wig)));
  over.push(stroke('M84,104 L80,150 M92,96 L88,156 M172,104 L176,150 M164,96 L168,156', wigLine, 2));
  const head = 'M90,118 C90,90 166,90 166,118 C166,146 152,172 128,172 C104,172 90,146 90,118 Z';
  over.push(pathD(head, Pp(skin)), flat('M152,98 C164,108 166,116 166,120 C165,148 150,172 130,174 C148,158 156,132 152,98 Z', lo, 0.5));
  // fringe and a lapis fillet
  over.push(pathD('M86,110 C84,80 104,70 128,70 C152,70 172,80 170,110 Q128,104 86,110 Z', Pp(wig)), stroke('M98,84 L98,104 M110,78 L110,103 M122,76 V102 M134,76 V102 M146,78 V103 M158,84 V104', wigLine, 2));
  over.push(pathD('M84,94 C110,84 146,84 172,94', { fill: 'none', stroke: OUTLINE, strokeWidth: 8, strokeLinecap: 'round' }), pathD('M84,94 C110,84 146,84 172,94', { fill: 'none', stroke: E.accent, strokeWidth: 3.5, strokeLinecap: 'round' }));
  over.push(pathD('M128,88 C122,80 120,72 124,68 C126,74 128,76 128,76 C128,76 130,74 132,68 C136,72 134,80 128,88 Z', Pp('#f1ead8', { strokeWidth: 2.5 })), circle(128, 88, 3, { fill: T.gold, stroke: OUTLINE, strokeWidth: 1.5 }));
  over.push(circle(84, 156, 5, Pp(T.gold, { strokeWidth: 2.5 })), circle(172, 156, 5, Pp(T.gold, { strokeWidth: 2.5 })));
  // exasperated, not unkind: eyes rolled up at yet another delay, one brow hoisted, mouth pressed flat
  for (const x of [111, 145]) over.push(ellipse(x, 126, 9.5, 6.5, { fill: '#fbf6ea', stroke: OUTLINE, strokeWidth: 2.5 }), circle(x + 2, 122.5, 4.2, { fill: OUTLINE }), circle(x + 0.8, 121.3, 1.3, { fill: '#fff', opacity: 0.85 }));
  over.push(ink('M101,124 Q96,123 92,119', 3), ink('M155,124 Q160,123 164,119', 3), ink('M102,130 Q111,134 120,130', 1.8, { opacity: 0.8 }), ink('M136,130 Q145,134 154,130', 1.8, { opacity: 0.8 }));
  over.push(ink('M99,112 Q110,109 121,112', 3.2), ink('M135,108 Q146,98 158,104', 3.2));
  over.push(stroke('M93,128 l-4,2 M163,128 l4,2', lo, 1.8, { opacity: 0.7 }));
  over.push(stroke('M127,128 C126,138 122,143 126,146 C129,148 133,147 134,144', lo, 2.8));
  over.push(pathD('M117,157 Q128,155 140,156 Q132,163 123,162 Q118,161 117,157 Z', { fill: '#8e4a3c' }), ink('M116,157 Q128,155 141,156', 2.6));
  over.push(circle(103, 143, 6.5, { fill: '#d8705a', opacity: 0.22 }), circle(153, 143, 6.5, { fill: '#d8705a', opacity: 0.22 }));
  return portrait(E.accent, body.join(''), over.join(''), { fieldCol: '#b8cde6' });
}

const PORTRAITS = {
  portrait_hero: { svg: hero, size: [256, 256] }, portrait_narrator: { svg: narrator, size: [256, 256] },
  portrait_medieval: { svg: pemberton, size: [256, 256] }, portrait_prehistoric: { svg: oona, size: [256, 256] }, portrait_roman: { svg: cautus, size: [256, 256] },
  portrait_west: { svg: thorne, size: [256, 256] }, portrait_sixties: { svg: hale, size: [256, 256] }, portrait_future: { svg: mabel, size: [256, 256] },
  portrait_egypt: { svg: khentet, size: [256, 256] },
};
module.exports = { PORTRAITS };
