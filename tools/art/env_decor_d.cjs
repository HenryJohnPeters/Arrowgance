// Decor drawings, part D: egypt (Pyramid Schemes, the Nile, 1250 BC). See gen_decor.cjs.
// The glyph, stripe and eye helpers come from props_egypt.cjs so props and decor share one hand.
const K = require('./env_decor_kit.cjs');
const { L, PAL, ERA, OUTLINE, shade, mix, n, O, PO, RO, CO, EO, F, FR, FC, FE, D, HI, BAR, BARS, G, glow, glowE, grad, clipped, wheel, leaf, frondO, pts2d, clump, slab, label, bloom, MD } = K;
const { rect, circle, ellipse, pathD, blob } = L;
const X = require('./props_egypt.cjs');
const { EG, glyph, GLYPHS, glyphColumn, cartouche, stripes, kohlEye } = X;

const SAND = EG.sand, SSH = EG.sandSh, LIME = EG.lime, LSH = EG.limeSh, LAPIS = EG.lapis, GOLD = EG.gold, TURQ = EG.turq, OCHRE = EG.ochre;
const PALM = '#5f8a3c', PALMDK = '#456c2c', TRUNK = '#9a7448';

/** Point and unit normal on a quadratic bezier. */
function qpt(a, c, b, t) {
  const u = 1 - t, x = u * u * a[0] + 2 * u * t * c[0] + t * t * b[0], y = u * u * a[1] + 2 * u * t * c[1] + t * t * b[1];
  const dx = 2 * u * (c[0] - a[0]) + 2 * t * (b[0] - c[0]), dy = 2 * u * (c[1] - a[1]) + 2 * t * (b[1] - c[1]), l = Math.hypot(dx, dy) || 1;
  return { x, y, nx: -dy / l, ny: dx / l };
}

/** A pharaoh's head in profile, facing right, about 100 x 120 at k = 1 (top of the headcloth at 0,0). */
function profileHead(stone, sh, painted = true) {
  const nem = 'M-40,112 L-48,62 Q-50,8 -4,0 Q30,-4 44,18 L46,34 L24,36 L18,114 Z';
  const face = 'M20,30 L46,30 Q48,40 50,46 L58,56 Q59,61 52,63 L53,68 L50,72 L49,78 Q44,86 30,86 L20,84 Z';
  const lap = 'M6,36 L24,34 L30,120 L12,122 Z';
  const bands = painted ? stripes(-60, -10, 70, 130, mix(LAPIS, stone, 0.35), stone, 9) : stripes(-60, -10, 70, 130, shade(stone, -0.06), stone, 9);
  let s = PO(nem, stone) + clipped(nem, bands + F('M10,-10 L70,-10 L70,130 L18,130 Z', sh, 0.45)) + PO(nem, 'none');
  s += PO(face, stone, 3) + clipped(face, F('M34,24 L70,24 L70,96 L30,96 Q48,64 34,24 Z', sh, 0.4));
  s += RO(36, 84, 10, 22, shade(stone, -0.04), 3, 2.5) + D('M38,92 L44,92 M38,99 L44,99', sh, 1.5);
  s += kohlEye(36, 46, 13) + D('M28,38 Q36,35 44,38', OUTLINE, 2.5) + D('M48,74 Q44,76 41,75', shade(sh, -0.3), 2);
  s += PO(lap, stone, 3) + clipped(lap, bands + F('M18,30 L34,30 L34,130 L22,130 Z', sh, 0.45)) + PO(lap, 'none', 3);
  s += PO('M-22,18 Q10,16 46,20 L46,30 Q10,26 -18,30 Z', shade(stone, 0.1), 2.5);
  s += PO('M40,20 Q36,8 42,4 Q48,4 47,12 Q45,16 46,20 Z', GOLD, 2.5);
  return s + HI('M-42,84 Q-44,40 -20,14', 3, 0.35);
}

// ---------------------------------------------------------------- palm_tree 3.0 x 6.5
function palm_tree(W, H, r) {
  const B = H - 3, a = [150, B], c = [132, 380], b = [168, 150];
  const left = [], right = [];
  for (let i = 0; i <= 20; i++) { const t = i / 20, p = qpt(a, c, b, t), w = 17 - t * 6; left.push([p.x + p.nx * w, p.y + p.ny * w]); right.push([p.x - p.nx * w, p.y - p.ny * w]); }
  const trunk = pts2d([...left, ...right.reverse()]);
  let tx = '';
  for (let i = 1; i < 34; i++) { const t = i / 34, p = qpt(a, c, b, t), w = 17 - t * 6; tx += D(`M${n(p.x + p.nx * w)},${n(p.y + p.ny * w + 6)} L${n(p.x)},${n(p.y)} L${n(p.x - p.nx * w)},${n(p.y - p.ny * w + 6)}`, shade(TRUNK, -0.35), 2.5, 0.8); }
  tx += F(MD(right.slice().reverse().map(([x, y], i) => [x, y])) + ` L${n(right[0][0] + 40)},${n(right[0][1])} L${n(right[right.length - 1][0] + 40)},${B} Z`, shade(TRUNK, -0.35), 0.4);
  const crown = [168, 136], fr = (bx, by, cx, cy, wd, col) => frondO(crown[0], crown[1], cx, cy, bx, by, wd, col, shade(col, -0.32), 3);
  let s = '';
  // back fronds
  s += fr(40, 40, 92, 44, 20, PALMDK) + fr(280, 34, 236, 42, 20, PALMDK) + fr(150, 6, 140, 50, 18, PALMDK) + fr(206, 10, 196, 54, 17, PALMDK);
  s += pathD(trunk, O(TRUNK, 4)) + clipped(trunk, tx) + pathD(trunk, O('none', 4));
  s += pathD(blob([[118, B], [128, B - 22], [150, B - 30], [174, B - 20], [184, B]]), O(shade(TRUNK, -0.1), 3)) + D(`M136,${B - 2} L140,${B - 16} M164,${B - 2} L160,${B - 16}`, shade(TRUNK, -0.4), 2);
  s += HI(`M136,${B - 60} Q126,380 152,190`, 3.5, 0.25);
  // dates hanging under the crown
  for (const [x, y] of [[148, 160], [190, 156]]) { s += D(`M${x + 8},${y - 18} Q${x},${y - 8} ${x},${y}`, '#c89848', 3); s += clump([[x - 8, y + 4, 8], [x + 6, y + 6, 8], [x - 2, y + 16, 8], [x - 12, y + 16, 6], [x + 10, y + 16, 6], [x, y + 26, 6]], '#c0602a', 2.5); }
  // front fronds, drooping
  s += fr(10, 160, 66, 76, 23, PALM) + fr(292, 156, 248, 74, 23, PALM);
  s += fr(30, 262, 72, 150, 20, PALM) + fr(276, 270, 254, 160, 20, PALM);
  s += fr(96, 50, 124, 70, 19, shade(PALM, 0.08)) + fr(238, 58, 210, 72, 19, shade(PALM, 0.08));
  s += fr(112, 232, 126, 170, 17, PALM) + fr(238, 236, 222, 170, 17, PALM);
  s += CO(crown[0], crown[1], 12, shade(TRUNK, -0.1), 3) + FC(crown[0] - 3, crown[1] - 4, 4, '#fff', 0.3);
  return s;
}

// ---------------------------------------------------------------- papyrus_reeds 2.0 x 1.8
function papyrus_reeds(W, H, r) {
  const B = H - 3, stem = '#6a9a40', head = '#9cc054', hdk = shade(head, -0.3);
  const stems = [[100, 8, 0], [64, 26, -0.25], [136, 22, 0.22], [34, 58, -0.45], [168, 54, 0.4], [82, 52, -0.1], [120, 46, 0.12]];
  let back = '', front = '';
  stems.forEach(([tx, ty, lean], i) => {
    const bx = 100 + (tx - 100) * 0.18, d = `M${n(bx)},${B - 10} Q${n(bx + (tx - bx) * 0.2)},${n((ty + B) / 2)} ${n(tx)},${n(ty + 16)}`;
    const R = 20 - (i > 4 ? 4 : 0), a0 = -Math.PI / 2 + lean;
    // umbel: a fan of fine rays, drawn as a scalloped half-disc around the stem tip
    const pts = [];
    for (let k = 0; k <= 12; k++) { const a = a0 - 1.3 + 2.6 * k / 12, rr = R * (k % 2 ? 0.86 : 1); pts.push([tx + Math.cos(a) * rr, ty + 16 + Math.sin(a) * rr]); }
    const fan = `M${n(tx)},${ty + 18} L` + pts.map(p => n(p[0]) + ',' + n(p[1])).join(' L') + 'Z';
    let rays = ''; for (let k = 1; k < 12; k += 2) { const a = a0 - 1.3 + 2.6 * k / 12; rays += `M${n(tx)},${ty + 17} L${n(tx + Math.cos(a) * R * 0.8)},${n(ty + 16 + Math.sin(a) * R * 0.8)} `; }
    const part = BAR(d, 3.5, stem, 2.5) + PO(fan, i > 4 ? hdk : head, 2.5) + clipped(fan, D(rays, shade(head, -0.38), 1.6, 0.8) + F(`M${tx},${ty + 18} L${n(tx + R)},${n(ty + 16)} L${n(tx + R)},${ty + 40} Z`, hdk, 0.35)) + PO(`M${tx - 4},${ty + 20} L${tx},${ty + 13} L${tx + 4},${ty + 20} Z`, stem, 2);
    if (i > 4) back += part; else front += part;
  });
  let s = back + front;
  // sheaths and mud at the foot
  for (const [x, h, sd] of [[86, 30, -1], [100, 36, 0], [114, 28, 1], [76, 20, -1], [124, 22, 1]]) s += PO(`M${x - 6},${B} Q${x - 4},${B - h * 0.6} ${x + sd * 6},${B - h} Q${x + 4},${B - h * 0.5} ${x + 6},${B} Z`, shade(stem, -0.1), 2.5);
  s += PO(`M40,${B} Q60,${B - 10} 100,${B - 10} Q140,${B - 10} 160,${B} Z`, '#7a5a3a', 2.5) + FE(130, B - 4, 18, 3, '#4f8a8a', 0.8) + D(`M120,${B - 4} L140,${B - 4}`, '#fff', 1.5, 0.6);
  return s;
}

// ---------------------------------------------------------------- hieroglyphs 2.4 x 1.8 (wall panel)
function hieroglyphs(W, H, r) {
  const wall = LIME, sh = LSH, cols = [LAPIS, OCHRE, '#3a8a5a', '#2a2a30'];
  const slab0 = 'M3,3 L237,3 L237,177 L3,177 Z';
  let p = FR(0, 0, W, H, wall);
  // winged sun across the top
  p += FR(3, 3, 234, 34, shade(wall, -0.04));
  p += PO('M120,8 Q86,6 30,22 Q70,16 104,22 Q70,22 44,30 Q80,28 110,28 Z', LAPIS, 2) + PO('M120,8 Q154,6 210,22 Q170,16 136,22 Q170,22 196,30 Q160,28 130,28 Z', LAPIS, 2);
  p += D('M60,18 Q90,12 112,16 M180,18 Q150,12 128,16', TURQ, 2) + CO(120, 19, 10, '#c8402a', 2.5) + PO('M108,26 Q104,16 110,12 Q112,20 112,28 Z M132,26 Q136,16 130,12 Q128,20 128,28 Z', GOLD, 1.8);
  p += D('M3,38 L237,38', OUTLINE, 2.5);
  // columns of text on the left
  for (let i = 0; i < 6; i++) {
    const x = 20 + i * 22;
    p += D(`M${x + 11},40 L${x + 11},150`, shade(sh, -0.05), 1.5, 0.7);
    let y = 50; while (y < 142) { p += glyph(r.pick(GLYPHS), x, y, 15, r.pick(cols), 2); y += 19; }
  }
  // a falcon on a perch on the right, with a cartouche before it
  const fx = 192;
  p += cartouche(r, 146, 46, 22, 70, LAPIS, OUTLINE, 2);
  p += PO(`M${fx - 22},56 Q${fx - 8},40 ${fx + 6},46 L${fx + 18},52 L${fx + 8},58 Q${fx + 18},78 ${fx + 12},104 L${fx + 22},132 L${fx - 10},132 L${fx - 18},108 Q${fx - 30},84 ${fx - 22},56 Z`, '#3a5a8a', 2.5);
  p += PO(`M${fx - 18},62 Q${fx},60 ${fx + 8},76 Q${fx + 10},102 ${fx - 2},124 Q${fx - 20},104 ${fx - 18},62 Z`, LAPIS, 2) + D(`M${fx - 12},76 Q${fx},82 ${fx + 4},96 M${fx - 14},90 Q${fx - 4},98 ${fx},112`, TURQ, 2);
  p += CO(fx - 6, 54, 3.5, '#fff', 1.5) + FC(fx - 5, 54, 1.8, OUTLINE) + D(`M${fx - 6},58 Q${fx - 8},66 ${fx - 14},68`, OUTLINE, 2) + PO(`M${fx - 10},44 a12,8 0 1 1 20,0 Z`, '#c8402a', 2);
  p += PO(`M${fx - 4},132 L${fx + 4},132 L${fx + 6},146 L${fx - 6},146 Z`, '#2a2a30', 2) + D(`M${fx - 24},134 L${fx + 28},134`, OUTLINE, 3);
  // chequered block border along the bottom
  p += D('M3,150 L237,150', OUTLINE, 2.5);
  const bc = [LAPIS, '#c8402a', '#3a8a5a', GOLD];
  for (let x = 6, i = 0; x < 234; x += 14, i++) p += FR(x, 154, 10, 18, bc[i % 4]) + FR(x, 154, 10, 18, '#000', 0.08);
  // weathering: right-hand shade, chips and a crack
  p += F('M180,3 L237,3 L237,177 L196,177 Z', '#000', 0.08) + F('M3,140 L22,150 L14,177 L3,177 Z', sh, 0.9) + F('M210,3 L237,3 L237,24 L224,16 Z', sh, 0.9);
  p += D('M70,177 L76,160 L72,148 L82,130', shade(sh, -0.3), 2);
  return clipped(slab0, p) + PO(slab0, 'none', 3) + HI('M10,44 L10,140', 3, 0.35);
}

// ---------------------------------------------------------------- sphinx_statue 4.2 x 2.6
function sphinx_statue(W, H, r) {
  const B = H - 3, st = SAND, sh = SSH, deep = shade(SSH, -0.2);
  let s = '';
  // plinth with cornice and a glyph band
  const pl = `M8,${B} L8,212 L412,212 L412,${B} Z`;
  s += PO(pl, st) + clipped(pl, FR(320, 212, 100, 50, sh, 0.5) + FR(8, 222, 404, 14, shade(st, -0.06)) + D(`M8,222 L412,222 M8,236 L412,236`, sh, 2)) + PO(pl, 'none');
  for (let x = 28; x < 400; x += 22) s += glyph(r.pick(GLYPHS), x, 229, 10, deep, 1.6);
  s += RO(4, 204, 412, 10, shade(st, 0.08), 2, 3);
  // far foreleg
  s += PO('M262,168 L366,170 Q380,172 380,184 L380,196 L262,196 Z', shade(st, -0.12), 3);
  // body: long recumbent lion, haunch at the back
  const body = 'M30,204 Q20,168 48,150 Q84,128 140,134 L240,124 Q258,110 268,100 L318,100 Q330,140 324,176 L314,204 Z';
  s += PO(body, st) + clipped(body, F('M30,186 Q160,196 330,182 L330,210 L20,210 Z', sh, 0.55) + F('M296,96 Q330,140 320,210 L340,210 L340,96 Z', sh, 0.45) +
    D('M64,202 Q56,160 108,152 Q150,154 154,202', deep, 3) + D('M180,150 Q200,160 214,150 M190,166 Q206,174 222,166', sh, 2.5));
  s += PO(body, 'none');
  // tail curling over the haunch
  s += BAR('M34,190 Q50,176 74,182 Q96,188 104,176', 6, st, 3) + CO(106, 174, 6, st, 2.5);
  // near foreleg with paw
  s += PO('M270,180 L388,184 Q404,186 404,198 L404,206 L270,206 Z', st, 3) + D('M384,190 L384,205 M394,191 L394,205', deep, 2) + F('M300,198 L404,198 L404,206 L300,206 Z', sh, 0.5);
  // the head
  s += G(profileHead(st, sh), 'translate(294 30) scale(0.82)');
  s += HI('M44,166 Q70,144 120,142', 3.5, 0.35) + HI('M150,140 L240,130', 3, 0.3);
  s += D('M200,204 L206,186 L200,174', deep, 2) + D('M360,212 L364,224', deep, 2);
  return s;
}

// ---------------------------------------------------------------- lotus_column 1.4 x 6.0
function lotus_column(W, H, r) {
  const B = H - 3, st = LIME, sh = LSH, cx = 70;
  let s = '';
  // shaft: a bundle of stems, slightly tapering, with painted bands under the capital
  const shaft = `M28,${B - 24} L34,168 L106,168 L112,${B - 24} Z`;
  let tx = F(`M84,160 L120,160 L120,${B} L92,${B} Z`, sh, 0.55);
  for (const x of [46, 58, 70, 82, 94]) tx += D(`M${x - (x - cx) * 0.08},170 L${x + (x - cx) * 0.1},${B - 26}`, sh, 2, 0.8);
  tx += FR(54, 250, 32, 220, shade(st, -0.04), 0.9) + glyphColumn(r, cx, 258, 462, 18, LAPIS, 2.2) + rect(54, 250, 32, 220, { fill: 'none', stroke: OCHRE, strokeWidth: 2 }, 14);
  s += PO(shaft, st, 4) + clipped(shaft, tx) + PO(shaft, 'none', 4);
  // lashing bands
  const bc = [LAPIS, GOLD, '#c8402a', GOLD, LAPIS];
  bc.forEach((col, i) => { s += RO(30, 140 + i * 6, 80, 7, col, 1, 2); });
  // bud capital: closed lotus, sepals painted
  const cap = 'M34,140 Q8,118 14,82 Q22,44 46,30 L94,30 Q118,44 126,82 Q132,118 106,140 Z';
  let ct = F('M88,24 Q130,50 128,100 Q124,130 100,146 L140,146 L140,24 Z', sh, 0.55);
  for (const [x0, col] of [[40, '#3a8a5a'], [70, LAPIS], [100, '#3a8a5a']]) ct += F(`M${x0 - 16},142 Q${x0 - 18},84 ${x0},40 Q${x0 + 18},84 ${x0 + 16},142 Z`, col, 0.85) + D(`M${x0},48 L${x0},136`, shade(col, -0.35), 2, 0.7);
  ct += D('M14,92 Q70,104 126,92', OUTLINE, 2, 0.5);
  s += PO(cap, st, 4) + clipped(cap, ct) + PO(cap, 'none', 4);
  // abacus and base drum
  s += slab(36, 6, 68, 26, st, 4, 2);
  s += PO(`M14,${B} L14,${B - 22} Q16,${B - 30} 26,${B - 30} L114,${B - 30} Q124,${B - 30} 126,${B - 22} L126,${B} Z`, st, 4) + F(`M92,${B - 28} L124,${B - 28} L124,${B - 2} L96,${B - 2} Z`, sh, 0.55);
  s += HI(`M40,180 L38,${B - 40}`, 4, 0.3) + HI('M30,60 Q24,90 28,120', 3, 0.35);
  return s;
}

// ---------------------------------------------------------------- pottery 1.4 x 1.0
function pottery(W, H, r) {
  const B = H - 3, terra = '#b8603a', buff = '#d6ae78', blue = '#5a8ad0';
  let s = '';
  // tall storage jar on a ring stand
  const jar = `M22,14 L38,14 L40,22 Q58,34 56,58 Q52,78 30,88 Q8,78 4,58 Q2,34 20,22 Z`;
  s += RO(14, B - 10, 32, 10, shade(buff, -0.1), 3, 2.5);
  s += PO(jar, buff) + clipped(jar, F('M36,20 Q62,40 50,74 Q42,86 30,90 L60,90 L60,20 Z', shade(buff, -0.3), 0.45) + FR(0, 36, 60, 6, blue) + FR(0, 44, 60, 2.5, '#c8402a') + FR(0, 58, 60, 5, blue) +
    [8, 18, 28, 38, 48].map(x => F(`M${x},42 Q${x + 5},50 ${x + 10},42 Z`, '#3a8a5a', 0.9)).join(''));
  s += RO(18, 8, 24, 8, shade(buff, 0.05), 3, 2.5) + HI('M10,40 Q8,56 14,68', 2.5, 0.4);
  // round-bellied pot
  const pot = `M64,48 L92,48 Q112,58 110,76 Q106,${B} 78,${B} Q50,${B} 46,76 Q44,58 64,48 Z`;
  s += PO(pot, terra) + clipped(pot, F(`M86,46 Q118,66 104,90 Q96,${B} 78,${B} L120,${B} L120,46 Z`, shade(terra, -0.3), 0.5) + D('M48,70 Q78,78 108,70', '#2a1b12', 2.5, 0.8) + D('M50,80 L56,74 L62,80 L68,74 L74,80 L80,74 L86,80 L92,74 L98,80 L104,74', '#e8d8b0', 2));
  s += RO(60, 42, 36, 8, shade(terra, 0.12), 3, 2.5) + HI('M54,62 Q50,72 54,84', 2.5, 0.4);
  // little jug, leaning on it
  const jug = `M112,64 L124,64 L126,70 Q138,78 136,${B - 6} Q132,${B} 118,${B} Q104,${B} 102,${B - 6} Q100,78 110,70 Z`;
  s += BAR('M126,72 Q140,70 134,86', 3, buff, 2.5);
  s += PO(jug, buff, 2.5) + clipped(jug, F(`M122,66 Q140,80 132,${B} L140,${B} L140,64 Z`, shade(buff, -0.3), 0.45) + FR(100, 80, 40, 4, '#c8402a'));
  s += RO(109, 60, 18, 6, shade(buff, 0.05), 2, 2.5);
  return s;
}

// ---------------------------------------------------------------- canopic_jars 1.0 x 0.8
function canopic_jars(W, H, r) {
  const B = H - 3, alab = '#efe6d2', ash = '#c8bca0', jars = [];
  const heads = {
    human: (x, y) => PO(`M${x - 10},${y + 4} Q${x - 11},${y - 14} ${x},${y - 15} Q${x + 11},${y - 14} ${x + 10},${y + 4} Z`, LAPIS, 2.5) + clipped(`M${x - 10},${y + 4} Q${x - 11},${y - 14} ${x},${y - 15} Q${x + 11},${y - 14} ${x + 10},${y + 4} Z`, stripes(x - 12, y - 16, x + 12, y + 6, LAPIS, GOLD, 3.5)) + PO(`M${x - 5},${y + 2} Q${x - 6},${y - 10} ${x},${y - 10} Q${x + 6},${y - 10} ${x + 5},${y + 2} Z`, '#d8a070', 2) + FC(x - 2, y - 5, 1.2, OUTLINE) + FC(x + 2, y - 5, 1.2, OUTLINE),
    baboon: (x, y) => PO(`M${x - 9},${y + 4} Q${x - 11},${y - 10} ${x - 2},${y - 13} Q${x + 8},${y - 13} ${x + 9},${y - 4} Q${x + 10},${y + 4} ${x + 4},${y + 4} Z`, '#9a8a6a', 2.5) + PO(`M${x - 1},${y - 6} Q${x + 8},${y - 8} ${x + 9},${y} Q${x + 4},${y + 3} ${x - 1},${y} Z`, '#c8a888', 2) + FC(x + 1, y - 7, 1.3, OUTLINE),
    jackal: (x, y) => PO(`M${x - 8},${y + 4} L${x - 8},${y - 8} L${x - 7},${y - 20} L${x - 3},${y - 11} L${x + 1},${y - 20} L${x + 3},${y - 10} L${x + 11},${y - 4} L${x + 11},${y} L${x + 3},${y} L${x + 3},${y + 4} Z`, '#2e2a30', 2.5) + FC(x + 3, y - 7, 1.3, GOLD),
    falcon: (x, y) => PO(`M${x - 9},${y + 4} Q${x - 10},${y - 12} ${x},${y - 13} Q${x + 8},${y - 12} ${x + 9},${y - 5} L${x + 6},${y - 1} L${x + 8},${y + 4} Z`, '#8a6a4a', 2.5) + PO(`M${x + 6},${y - 7} Q${x + 12},${y - 6} ${x + 9},${y} Z`, GOLD, 1.8) + FC(x + 1, y - 7, 1.6, '#fff') + FC(x + 1.5, y - 7, 0.9, OUTLINE) + D(`M${x},${y - 4} L${x - 2},${y + 1}`, OUTLINE, 1.5),
  };
  const xs = [14, 38, 62, 86], kinds = ['human', 'baboon', 'jackal', 'falcon'];
  let s = '';
  xs.forEach((x, i) => {
    const top = 34 + (i % 2) * 2, body = `M${x - 9},${top} L${x + 9},${top} Q${x + 12},${top + 16} ${x + 10},${B - 4} L${x + 7},${B} L${x - 7},${B} L${x - 10},${B - 4} Q${x - 12},${top + 16} ${x - 9},${top} Z`;
    s += PO(body, alab, 2.5) + clipped(body, F(`M${x + 2},${top} L${x + 14},${top} L${x + 14},${B} L${x + 4},${B} Z`, ash, 0.6) + FR(x - 4, top + 12, 8, 22, '#fff', 0.9) + D(`M${x - 2},${top + 15} L${x + 2},${top + 15} M${x - 2},${top + 21} L${x + 2},${top + 21} M${x - 2},${top + 27} L${x + 2},${top + 27}`, LAPIS, 1.6));
    s += RO(x - 10, top - 4, 20, 5, shade(alab, -0.05), 2, 2) + heads[kinds[i]](x, top - 6);
  });
  return s;
}

// ---------------------------------------------------------------- obelisk_small 0.9 x 4.0
function obelisk_small(W, H, r) {
  const B = H - 3, st = '#c88a74', dk = '#8a5446', top = 70;
  const shaft = `M14,${B - 26} L24,${top} L66,${top} L76,${B - 26} Z`;
  let tx = F(`M50,${top} L66,${top} L80,${B} L56,${B} Z`, dk, 0.4);
  for (let i = 0; i < 50; i++) tx += FC(r.range(16, 74), r.range(top, B - 26), r.range(0.8, 1.8), r.chance(0.6) ? dk : '#ecc8b8', 0.5);
  tx += glyphColumn(r, 45, top + 24, B - 50, 15, dk, 2.2);
  let s = PO(shaft, st, 4) + clipped(shaft, tx) + PO(shaft, 'none', 4);
  s += PO(`M23,${top + 1} L45,6 L67,${top + 1} Z`, GOLD, 3) + F(`M45,8 L51,${top} L66,${top} Z`, EG.goldDk, 0.55) + HI(`M41,18 L28,${top - 4}`, 3, 0.55);
  s += slab(6, B - 28, 78, 25, SAND, 3, 2) + HI(`M20,${top + 10} L16,${B - 40}`, 3, 0.3);
  return s;
}

// ---------------------------------------------------------------- sun_banner 1.0 x 3.0 (hangs)
function sun_banner(W, H, r) {
  const linen = '#f2ead6', lsh = '#cfc4a8';
  const cloth = 'M16,24 L84,24 L84,262 L16,262 Z';
  let s = D('M50,6 L18,20 M50,6 L82,20', OUTLINE, 3) + D('M50,6 L18,20 M50,6 L82,20', '#c89848', 1.5);
  s += PO(cloth, linen) + clipped(cloth, FR(62, 24, 30, 240, lsh, 0.5) + D('M32,30 Q30,140 34,258 M68,30 Q71,140 66,258', lsh, 2, 0.8) +
    FR(16, 24, 9, 240, LAPIS) + FR(75, 24, 9, 240, LAPIS) + FR(25, 24, 2.5, 240, GOLD) + FR(72.5, 24, 2.5, 240, GOLD) +
    FR(16, 236, 68, 10, LAPIS) + FR(16, 233, 68, 3, GOLD));
  s += PO(cloth, 'none');
  // winged sun disc with twin cobras
  s += PO('M50,72 Q38,64 26,70 Q36,74 44,78 Q36,80 28,86 Q40,86 50,82 Z', LAPIS, 2) + PO('M50,72 Q62,64 74,70 Q64,74 56,78 Q64,80 72,86 Q60,86 50,82 Z', LAPIS, 2);
  s += CO(50, 74, 10, '#c8402a', 2.5) + FC(47, 71, 3, '#fff', 0.5);
  s += PO('M38,84 Q34,76 39,74 Q42,78 41,86 Z M62,84 Q66,76 61,74 Q58,78 59,86 Z', GOLD, 1.8);
  // the ankh and a column of glyphs below
  s += glyph('ankh', 50, 124, 34, GOLD, 5) + glyph('ankh', 50, 124, 34, shade(GOLD, -0.35), 2);
  s += glyphColumn(r, 50, 148, 228, 16, '#2a3f9a', 2);
  // fringe
  for (let x = 18; x < 84; x += 8) s += PO(`M${x},262 L${x + 6},262 L${x + 5},284 L${x + 1},284 Z`, (x / 8) % 2 < 1 ? GOLD : LAPIS, 2);
  s += RO(4, 18, 92, 9, GOLD, 4, 2.5) + CO(6, 22.5, 5, EG.goldDk, 2.5) + CO(94, 22.5, 5, EG.goldDk, 2.5) + CO(50, 6, 3.5, '#5a5a62', 2);
  s += HI('M22,30 L22,220', 3, 0.25);
  return s;
}

// ---------------------------------------------------------------- mud_hut 3.4 x 2.8
function mud_hut(W, H, r) {
  const B = H - 3, mud = EG.mud, lt = EG.mudLt, dk = EG.mudDk, wash = '#e8dcc0';
  let s = '';
  // rooftop shade: palm-rib awning on poles over the left half
  s += BARS([['M40,102 L40,40', 5], ['M150,102 L150,40', 5]], EG.palm, 2.5);
  s += PO('M24,46 L166,36 L170,48 L28,58 Z', '#c8ac64', 3) + D('M40,44 L42,54 M60,42 L62,53 M80,41 L82,52 M100,40 L102,50 M120,38 L122,49 M140,37 L142,48', EG.reedDk, 2);
  // walls: a flat-roofed block, slightly battered, with a lower room on the right
  const main = `M20,${B} L26,96 L232,96 L236,${B} Z`, side = `M232,${B} L232,150 L322,150 L326,${B} Z`;
  for (const [d, x0] of [[side, 232], [main, 20]]) {
    let t = FR(x0 - 10, 90, 360, 200, mud);
    for (let y = 104; y < B; y += 14) t += D(`M0,${y} L${W},${y}`, dk, 1.6, 0.45);
    for (let y = 104, k = 0; y < B; y += 14, k++) for (let x = (k % 2 ? 12 : 30); x < W; x += 36) t += D(`M${x},${y} L${x},${y + 14}`, dk, 1.6, 0.4);
    for (let i = 0; i < 10; i++) t += F(blob([[0, 0], [14, -4], [24, 4], [12, 10]].map(([a, b]) => [a + r.range(30, W - 30), b + r.range(110, B - 20)])), lt, 0.5);
    t += FR(x0 - 10, B - 30, 360, 32, wash, 0.85) + D(`M0,${B - 30} L${W},${B - 30}`, OUTLINE, 2, 0.6);
    s += PO(d, mud) + clipped(d, t + (x0 === 20 ? F(`M196,96 L236,96 L240,${B} L206,${B} Z`, dk, 0.35) : F(`M296,150 L326,150 L330,${B} L300,${B} Z`, dk, 0.35))) + PO(d, 'none');
  }
  // roof parapets with beam ends poking through
  s += RO(18, 88, 220, 12, lt, 2, 3) + RO(228, 142, 98, 11, lt, 2, 3);
  for (const x of [44, 84, 124, 164, 204]) s += CO(x, 106, 5, EG.palm, 2.5) + FC(x - 1, 105, 1.8, shade(EG.palm, -0.4));
  for (const x of [252, 290]) s += CO(x, 160, 5, EG.palm, 2.5);
  // doorway with a limestone lintel, a high window with a grille, an outside stair to the roof
  s += PO(`M108,${B} L108,176 L150,176 L150,${B} Z`, '#2a1b12', 3) + RO(100, 166, 58, 12, LIME, 2, 3) + D('M112,171 L146,171', LSH, 2);
  s += RO(176, 122, 26, 22, '#2a1b12', 2, 3) + D('M184,124 L184,142 M194,124 L194,142', EG.palm, 3);
  s += RO(62, 122, 22, 18, '#2a1b12', 2, 3) + D('M73,124 L73,138', EG.palm, 3);
  s += PO(`M326,${B} L326,${B - 10} L310,${B - 10} L310,${B - 22} L296,${B - 22} L296,${B - 34} L282,${B - 34} L282,${B - 46} L268,${B - 46} L268,${B - 58} L254,${B - 58} L254,${B - 70} L240,${B - 70} L240,${B - 82} L240,${B} Z`, lt, 3) + F(`M300,${B - 10} L326,${B - 10} L326,${B} L300,${B} Z`, dk, 0.3);
  // pots on the roof and a water jar by the door
  s += PO('M60,88 Q52,74 62,66 L72,66 Q82,74 74,88 Z', '#b8603a', 2.5) + PO('M180,88 Q174,78 182,72 L190,72 Q198,78 192,88 Z', '#d6ae78', 2.5);
  s += PO(`M164,${B} Q156,${B - 16} 162,${B - 26} L174,${B - 26} Q182,${B - 16} 174,${B} Z`, '#b8603a', 2.5) + RO(160, B - 30, 16, 5, '#c8784a', 2, 2);
  s += HI(`M30,110 L32,${B - 40}`, 3.5, 0.3);
  return s;
}

// ---------------------------------------------------------------- brick_stack 1.6 x 0.8
function brick_stack(W, H, r) {
  const B = H - 3, mud = EG.mud, lt = EG.mudLt, dk = EG.mudDk;
  const brick = (x, y, w, h, c) => RO(x, y, w, h, c, 2, 2.5) + FR(x + w * 0.65, y + 2, w * 0.35 - 2, h - 4, dk, 0.35) + FC(x + w * 0.3, y + h * 0.5, 1.2, EG.straw) + D(`M${x + w * 0.5},${y + 3} l4,1`, EG.straw, 1.2);
  let s = '';
  // a wooden brick mould leaning on the right
  s += PO(`M132,${B} L120,${B - 50} L142,${B - 56} L156,${B} Z`, 'none', 3, { stroke: OUTLINE, strokeWidth: 9 }) + PO(`M132,${B} L120,${B - 50} L142,${B - 56} L156,${B} Z`, 'none', 0, { stroke: EG.palm, strokeWidth: 4 }) + BAR(`M131,${B - 53} L128,${B - 66}`, 3, EG.palm, 2.5);
  // the stack: rows laid crosswise (long faces then ends), staggered inwards as it rises
  const rows = [[6, 0, 4, 30], [12, 1, 6, 16], [20, 0, 3, 30], [26, 1, 5, 16], [36, 0, 2, 30]];
  rows.forEach(([x0, end, cnt, w], k) => {
    const y = B - 13 * (k + 1);
    for (let i = 0; i < cnt; i++) s += brick(x0 + i * (w + 1), y, w, 13, r.chance(0.3) ? lt : mud);
  });
  s += brick(70, B - 13, 30, 13, mud) + brick(76, B - 26, 16, 13, lt);
  for (let i = 0; i < 8; i++) { const x = r.range(8, 150); s += D(`M${n(x)},${B - 1} l${n(r.range(-5, 5))},-2`, EG.straw, 1.5, 0.9); }
  return s;
}

module.exports = [
  { skin: 'palm_tree', era: 'egypt', w: 3.0, h: 6.5, draw: palm_tree },
  { skin: 'papyrus_reeds', era: 'egypt', w: 2.0, h: 1.8, draw: papyrus_reeds },
  { skin: 'hieroglyphs', era: 'egypt', w: 2.4, h: 1.8, draw: hieroglyphs },
  { skin: 'sphinx_statue', era: 'egypt', w: 4.2, h: 2.6, draw: sphinx_statue },
  { skin: 'lotus_column', era: 'egypt', w: 1.4, h: 6.0, draw: lotus_column },
  { skin: 'pottery', era: 'egypt', w: 1.4, h: 1.0, draw: pottery },
  { skin: 'canopic_jars', era: 'egypt', w: 1.0, h: 0.8, draw: canopic_jars },
  { skin: 'obelisk_small', era: 'egypt', w: 0.9, h: 4.0, draw: obelisk_small },
  { skin: 'sun_banner', era: 'egypt', w: 1.0, h: 3.0, draw: sun_banner },
  { skin: 'mud_hut', era: 'egypt', w: 3.4, h: 2.8, draw: mud_hut },
  { skin: 'brick_stack', era: 'egypt', w: 1.6, h: 0.8, draw: brick_stack },
];
