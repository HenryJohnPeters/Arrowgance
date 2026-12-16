// The two-legged cast: one config per ActorCatalog humanoid id plus the eight hero outfits.
// Each entry is a function returning a config for actors_humanoid.sheet().
const L = require('./lib.cjs');
const A = require('./actors_lib.cjs');
const H = require('./actors_humanoid.cjs');
const { ITEM, SHIELD, spark } = require('./actors_items.cjs');
const { PAL, ERA, OUTLINE, shade, mix } = L;
const { P, S, F, D, HL, dot, G, rot, tr, glow } = A;
const { HAIR, BEARD, GEAR, T, hood, feather, METAL, STEEL_D, BONE, DARK } = H;

const SK = PAL.skin;
const BROAD = { w: 23, limb: 1.28, leg: 1.2 };
const GOLDP = '#e2b648';

// ---------------------------------------------------------------- shared bits
const furCollar = (c = '#e8e2d4', spots = '#3a2a22') => g => S(`M${g.xl - 3},6Q${g.xl - 4},-7 ${g.xl + 8},-7L${g.xr - 8},-7Q${g.xr + 4},-7 ${g.xr + 3},6Q${g.cx},13 ${g.xl - 3},6Z`, c, { sw: 2.5, op: 0.15 }) + (spots ? [[g.xl + 6, 1], [g.cx - 4, 4], [g.cx + 6, 2], [g.xr - 5, -1]].map(q => dot(q[0], q[1], 1.6, spots)).join('') : '');
const necklace = (c = BONE, n = 5) => g => D(`M${g.xl + 2},0Q${g.cx},16 ${g.xr - 1},0`, OUTLINE, 2) + Array.from({ length: n }, (_, i) => { const t = (i + 0.5) / n, x = g.xl + 2 + (g.xr - g.xl - 3) * t, y = 16 * 2 * t * (1 - t) + 1; return S(`M${x - 2.5},${y}L${x},${y + 7}L${x + 2.5},${y}Z`, c, { sw: 2, op: 0 }); }).join('');
const scarf = (c, tail = true) => g => (tail ? S(`M${g.xl + 2},-2Q${g.xl - 16},-2 ${g.xl - 20},12L${g.xl - 12},10Q${g.xl - 8},4 ${g.xl + 4},5Z`, c, { sw: 2.5, op: 0.15 }) : '') + S(`M${g.xl - 1},-1Q${g.cx},-8 ${g.xr + 1},-1Q${g.xr + 1},6 ${g.cx},8Q${g.xl - 1},6 ${g.xl - 1},-1Z`, c, { sw: 2.5, op: 0.15 });
const cape = (c, len = 76, hem) => g => S(`M${g.xl + 4},-2Q${g.xl - 12},20 ${g.xl - 14},${len}Q${g.xl - 2},${len + 4} ${g.cx - 2},${len - 2}L${g.cx - 4},0Z`, c, { inner: hem ? `<path d="M${g.xl - 20},${len - 1}h50" stroke="${hem}" stroke-width="7"/>` : '' });
const rivets = (pts, c = '#3a4452') => pts.map(q => dot(q[0], q[1], 1.8, c)).join('');
const bandana = c => S('M-4,-21Q12,-17 29,-22L28,-12Q22,2 15,8Q8,0 -3,-10Z', c, { sw: 2.5, op: 0.18 }) + D('M2,-12q8,4 14,10', shade(c, -0.3), 2);
const shades = (c = '#1c1612') => S('M2,-29L28,-29L27,-22Q22,-19 18,-23Q14,-19 6,-20Q2,-22 2,-29Z', c, { sw: 2, op: 0 }) + HL('M6,-27h6', 1.5, 0.5) + D('M2,-28L-10,-25', OUTLINE, 2);
const monocle = () => D('M20.5,-18Q24,-6 14,2', PAL.gold, 1.5) + `<circle cx="20.5" cy="-25" r="6" fill="#bfeaf0" fill-opacity="0.45" stroke="${PAL.gold}" stroke-width="2.5"/>`;
const goggles = (y = -45) => S(P.rr(-22, y - 3, 48, 6, 2), '#4a3428', { sw: 2, op: 0 }) + S(P.ell(8, y, 7, 6), '#bfeaf0', { sw: 2.5, op: 0, hi: HL(`M4,${y - 2}q2,-2 5,-2`, 1.5, 0.8) }) + S(P.ell(22, y, 6, 5.5), '#bfeaf0', { sw: 2.5, op: 0 });
const leaf = (x, y, a, c = '#6e9a3c') => tr(rot(S('M0,0Q-6,-8 0,-16Q6,-8 0,0Z', c, { sw: 2, op: 0 }), a), x, y);

// ---------------------------------------------------------------- hero outfits
function hero(o) {
  return {
    head: { custom: (o.hoodBack || '') + hood(o.hood, { skin: SK[1], ...(o.hoodOpts || {}) }) + (o.hoodOver || '') },
    torso: { col: o.body, over: o.over, skirt: o.skirt, top: o.top, under: o.under },
    armU: { col: o.sleeve, ...(o.armU || {}) }, armL: { col: o.fore || o.sleeve, hand: o.glove || SK[1], bracer: o.bracer, cuff: o.cuff, ...(o.armL || {}) },
    legU: { col: o.legs, ...(o.legU || {}) }, legL: { col: o.shin || o.legs, foot: 'boot', footCol: o.boots, top: o.bootTop ?? 6, cuff: o.bootCuff, ...(o.legL || {}) },
  };
}
const HEROES = {
  hero_leathers: () => hero({
    hood: '#7a4e2c', body: '#96653a', over: [T.strap('#4a3222', 6), T.belt('#4a3222', 43, 6)], top: g => S(P.rr(g.xl + 2, 44, 9, 12, 2), '#5a3d28', { sw: 2.5, op: 0.1 }),
    skirt: { len: 66, col: '#96653a', over: [g => F(P.ell(g.xr + 2, 66, 9, 6), '#3a2a22', 0.55)] },
    sleeve: '#c9b78a', bracer: '#5a3d28', legs: '#5d5244', boots: '#4a3222', bootCuff: '#6a4a30',
  }),
  hero_forester: () => hero({
    hood: '#4f7d38', hoodOpts: { trim: '#8a6a34' }, hoodOver: leaf(-14, -42, -40, '#8ab84c') + leaf(-8, -46, -10, '#6e9a3c'),
    body: '#5f8f3c', over: [T.strap('#6a4a2c', 6), T.belt('#6a4a2c', 43, 6)], skirt: { len: 68, col: '#5f8f3c', hem: '#8ab84c' },
    sleeve: '#7d6a3a', bracer: '#6a4a2c', legs: '#6a5236', boots: '#4a3222', bootCuff: '#5f8f3c',
  }),
  hero_herald: () => hero({
    hood: '#2e5c9e', hoodOpts: { trim: PAL.gold }, hoodBack: feather(-10, -50, -40, 36, PAL.white, 9),
    body: PAL.red, over: [T.quarters(PAL.red, '#e8c040'), T.emblem('star', PAL.white, 8, 0.7), T.belt('#2e4a7e', 43, 5, PAL.gold)],
    skirt: { len: 70, col: PAL.red, over: [T.halves('#e8c040', PAL.red)], hem: PAL.gold, folds: false },
    sleeve: '#2e5c9e', cuff: PAL.gold, legs: PAL.red, shin: '#e8c040', boots: '#3a2a3a', bootTop: 16,
  }),
  hero_blackguard: () => hero({
    hood: '#34303c', hoodOpts: { glint: '#ff5a4a', lining: '#120c0e', noChin: true, brow: true, trim: '#8a1e24' },
    body: '#59606c', over: [T.mail('#4a505c'), T.panel('#26222c', -3, 13), T.emblem('diamond', '#b0222a', 16), T.belt('#1c1612', 43, 6, '#8d99a8')],
    skirt: { len: 68, col: '#26222c', hem: '#8a1e24' },
    sleeve: '#4a505c', armU: { pauldron: { col: '#4b4f57', trim: '#8a1e24', spike: true }, inner: T.mail('#4a505c')({}) }, bracer: '#3a3e46', glove: '#26222c',
    legs: '#2e2a34', boots: '#1c1a20', bootTop: 2, legL: { greave: '#4b4f57' },
  }),
  hero_motley: () => hero({
    hood: '#6a3a8a', hoodOpts: { inner: F(P.rr(2, -70, 60, 100), '#e8c040'), tail: false, trim: PAL.red },
    hoodBack: S('M-20,-44Q-40,-74 -56,-52Q-40,-52 -27,-30Z', '#6a3a8a') + S(P.ell(-57, -49, 4.5), PAL.gold, { sw: 2, op: 0 }) + S('M6,-54Q16,-86 38,-76Q24,-70 22,-50Z', '#e8c040') + S(P.ell(40, -75, 4.5), PAL.gold, { sw: 2, op: 0 }),
    body: '#6a3a8a', over: [T.harlequin('#6a3a8a', '#e8c040'), T.belt(PAL.red, 43, 5, PAL.gold)], top: g => [-12, -4, 4, 12, 20].map(x => S(`M${x - 5},-3L${x},7L${x + 5},-3Z`, x % 8 ? PAL.red : '#38a8a0', { sw: 2, op: 0 }) + dot(x, 8, 2, PAL.gold)).join(''),
    skirt: { len: 62, col: PAL.red, hem: PAL.gold },
    sleeve: '#e8c040', fore: '#6a3a8a', cuff: PAL.red, legs: '#6a3a8a', shin: '#e8c040',
    legL: { foot: 'pointed', footCol: PAL.red, bell: PAL.gold },
  }),
  hero_relic_hunter: () => hero({
    hood: '#d8c8a0', hoodOpts: { inner: D('M-34,-40L30,-52M-36,-26L-4,-34M-34,-10L-6,-16M-30,6L26,2M-28,14L24,10', '#a89468', 2), trim: '#38a8a0', lining: '#1a1420' },
    body: '#cdbb90', over: [T.wraps('#a08c60'), T.strap('#2e7a78', 6), T.belt('#5a4630', 43, 6, PAL.gold)],
    top: g => S(P.ell(g.cx + 3, 16, 6, 7), '#38c8b8', { sw: 2.5, hi: HL(`M${g.cx},13q2,-2 4,-2`, 1.5, 0.7) }) + D(`M${g.cx - 3},16h-5M${g.cx + 9},16h5`, PAL.gold, 3),
    skirt: { len: 78, col: '#cdbb90', tails: true, over: [T.wraps('#a08c60')] },
    sleeve: '#cdbb90', armU: { inner: D('M-12,6L12,12M-12,16L12,22M-12,26L12,31', '#a08c60', 2) }, armL: { inner: D('M-12,2L12,8M-12,12L12,18', '#a08c60', 2) }, glove: '#d8c8a0', cuff: PAL.gold,
    legs: '#2e5a5c', boots: '#5a4630', bootCuff: '#d8c8a0',
  }),
  hero_plague: () => hero({
    hood: '#2e2a30', hoodOpts: { noEyes: true, noChin: true, lining: '#141014' },
    hoodOver: S('M12,-21Q44,-24 66,-4Q42,-1 15,-3Z', '#d9c9a0', { sw: 2.5 }) + D('M30,-12h20', '#9a8a68', 2) + S(P.ell(11, -27, 7.5), '#24363a', { sw: 3, stroke: '#8a6a3a', op: 0, hi: HL('M6.5,-30.5q2,-2.5 5,-2.5', 2, 0.55) }) + S(P.ell(24.5, -27, 5.5), '#24363a', { sw: 3, stroke: '#8a6a3a', op: 0 }) + dot(11.5, -26, 3, '#fff3d0') + dot(24.5, -26, 2.6, '#fff3d0')
      + rot(S(P.rr(-15, -70, 34, 24, 4), '#2a2630') + F(P.rr(-15, -54, 34, 5), '#6a5a48') + S(P.ell(2, -46, 38, 6.5), '#2a2630', { hi: HL('M-26,-48q14,-3 28,-3', 2, 0.25) }), 4, 2, -44),
    body: '#34303a', over: [T.open('#221e26', { btn: '#8d99a8' }), T.belt('#5a4630', 43, 6)], top: g => S(P.rr(g.xr - 9, 42, 9, 13, 2.5), '#6a4a30', { sw: 2.5, op: 0.1 }),
    skirt: { len: 80, col: '#34303a', split: true },
    sleeve: '#34303a', glove: '#6a4a30', cuff: '#221e26', legs: '#2a2630', boots: '#1e1a20', bootTop: 4,
  }),
  hero_champion: () => hero({
    hood: '#b8262c', hoodOpts: { trim: PAL.gold }, hoodBack: H.plume(-4, -52, PAL.white, 0.9),
    hoodOver: S('M-25,-37Q2,-47 29,-37L29,-32Q2,-42 -25,-31Z', GOLDP, { sw: 2.5, op: 0 }) + dot(16, -40, 2.5, '#38c8b8'),
    body: GOLDP, over: [T.plate(GOLDP, '#b8262c'), T.emblem('sun', '#fff3c0', 18, 0.8)],
    skirt: { len: 66, col: '#b8262c', hem: PAL.gold, strips: true },
    sleeve: '#b8262c', armU: { pauldron: { col: GOLDP, trim: '#b8862c', big: true } }, bracer: GOLDP, glove: '#e8e2d4',
    legs: '#8a8f9c', legU: { knee: GOLDP }, boots: '#b8862c', bootTop: 0, legL: { greave: GOLDP },
  }),
};

// ---------------------------------------------------------------- robot heads (future)
const antenna = (x, y, h, c) => D(`M${x},${y}v${-h}`, OUTLINE, 5) + D(`M${x},${y}v${-h}`, '#8d99a8', 2) + dot(x, y - h, 4.5, OUTLINE) + dot(x, y - h, 3, c);
const eye = (x, y, r, c) => glow(x, y, r * 2.6, c, 0.55) + dot(x, y, r + 1.5, OUTLINE) + dot(x, y, r, c) + dot(x - r * 0.3, y - r * 0.3, r * 0.35, '#fff', 0.85);
const ROBO = {
  dome: (body, ec) => antenna(-12, -44, 16, ec) + S(P.rr(-12, -8, 28, 12, 4), '#3a4452', { sw: 2.5 }) + `<path d="M-23,-12Q-26,-52 2,-53Q30,-52 27,-12Z" fill="#9adcec" fill-opacity="0.55" stroke="${OUTLINE}" stroke-width="3" stroke-linejoin="round"/>` + S(P.rr(-8, -34, 32, 15, 7), '#232c3a', { sw: 2.5, op: 0 }) + eye(13, -26.5, 4.5, ec) + HL('M-16,-22Q-18,-42 -4,-47', 3.5, 0.55) + S(P.rr(-25, -15, 54, 8, 3), body, { sw: 2.5, op: 0.15 }),
  box: (body, ec) => antenna(-8, -48, 14, '#ff8a2a') + D('M2,-8v8', OUTLINE, 11) + D('M2,-8v8', '#5d6b7c', 6) + D('M-2,-5h8M-2,-1h8', OUTLINE, 1.5) + S(P.rr(-21, -49, 48, 41, 7), body, { hi: HL('M-15,-42q0,-3 12,-3', 3, 0.5), inner: F(P.rr(-30, -18, 70, 4), shade(body, -0.3)) }) + dot(15, -29, 12.5, OUTLINE) + dot(15, -29, 10, '#2a3444') + eye(15, -29, 6, ec) + S(P.rr(-24, -34, 6, 12, 2), '#5d6b7c', { sw: 2.5, op: 0 }) + D('M2,-14h20', OUTLINE, 2) + D('M6,-14v4M12,-14v4M18,-14v4', OUTLINE, 1.5),
  mech: (body, ec) => S('M-22,0L-27,-22Q-26,-42 -6,-44L16,-44Q32,-40 31,-22L27,0Z', body, { hi: HL('M-19,-30Q-16,-38 -4,-39', 3, 0.4), inner: F(P.rr(-30, -8, 70, 10), shade(body, -0.25)) + D('M-30,-8h70', OUTLINE, 2) }) + S('M-2,-31L31,-31L30,-21L0,-21Z', '#1a1e2a', { sw: 2.5, op: 0 }) + glow(18, -26, 14, ec, 0.5) + F(P.rr(6, -28.5, 22, 5, 2), ec) + S('M-27,-34L32,-34L31,-40Q16,-46 -6,-46Q-22,-45 -27,-34Z', shade(body, 0.12), { sw: 2.5, op: 0 }) + rivets([[-18, -16], [-18, -26], [8, -5], [18, -5]]) + S(P.rr(-33, -30, 8, 18, 3), '#3a4452', { sw: 2.5, op: 0 }) + antenna(-16, -45, 10, ec),
  monitor: (body, ec, trim) => D('M2,-10v10', OUTLINE, 13) + D('M2,-10v10', '#5d6b7c', 8) + antenna(-14, -62, 14, ec) + D('M-4,-62Q8,-76 24,-68', OUTLINE, 4.5) + D('M-4,-62Q8,-76 24,-68', trim, 2) + S(P.rr(-29, -63, 64, 55, 9), body, { hi: HL('M-22,-54q0,-4 16,-4', 3, 0.4) }) + S(P.rr(-20, -55, 48, 39, 5), '#101826', { sw: 2.5, op: 0 }) + D(P.rr(-25, -59, 56, 47, 7), trim, 1.5, 0.9) + eye(12, -33, 7.5, ec) + D('M-4,-47L28,-45', ec, 3.5) + D('M-12,-22h8M0,-22h4', '#38e8d0', 2, 0.8) + rivets([[-25, -12], [31, -12]], trim) + S(P.rr(-12, -10, 28, 5, 2), trim, { sw: 2, op: 0 }),
};
const roboLimb = (col, joint, r) => ({ col, joint, r, inner: D('M-14,10h28', OUTLINE, 1.5) });


// ---------------------------------------------------------------- egypt bits
const LINEN = '#f2ead6', LINEN_D = '#d6c9a8', WIGC = '#1c1a26', BRONZE = '#c9953a', TURQ = '#3aa8a0';
/** Egyptian bob wig: covers the ears, square fringe, strands down the back. */
const wig = (c = WIGC) => ({
  back: S(P.blob([[-20, -48], [-31, -30], [-31, -6], [-20, 3], [-7, -1], [-3, -24], [-6, -42]]), c, { inner: D('M-27,-30v22M-21,-36v34M-15,-38v34M-9,-38v30', shade(c, 0.35), 1.6, 0.7) }),
  front: S(H.arcShape(150, 338, [[25, -36], [14, -39], [3, -38], [-2, -30], [-3, -12], [-10, -2]], 28), c, { inner: D('M-14,-46l-6,14M-4,-52l-5,16M8,-54l-3,14M18,-50l-2,10', shade(c, 0.35), 1.6, 0.6) }) + HL('M-12,-48q8,-6 16,-5', 2.5, 0.25),
});
/** Linen khat headcloth gathered into a bag at the back of the neck. */
const khat = (c = LINEN) => ({
  back: S(P.blob([[-16, -42], [-30, -34], [-36, -16], [-30, -2], [-18, -6], [-12, -24]]), c, { inner: D('M-30,-12q6,-6 14,-4', shade(c, -0.3), 1.6) }),
  front: S(H.arcShape(158, 340, [[27, -36], [12, -39], [-2, -35], [-7, -24], [-13, -10]], 28.5), c, { inner: D('M-20,-30q10,-14 24,-20M-10,-24q8,-12 18,-18', shade(c, -0.25), 1.6) }) + D('M-3,-36Q12,-40 27,-36', shade(c, -0.35), 2),
});
/** Medjay: red headband with a single upright feather. */
const medjayBand = c => { const hb = GEAR.headband(c); return { back: feather(-12, -44, -18, 34, '#f4efe4', 8) + S(P.ell(-20, -62, 3, 4), '#3a2a22', { sw: 1.5, op: 0 }) + hb.back, front: hb.front }; };
/** Bronze helmet with a striped headcloth falling behind the neck. */
const bronzeHelm = () => { const h = GEAR.openHelm({ metal: BRONZE, trim: GOLDP, cheek: true, neck: false, nasal: false }); const cloth = 'M-20,-34L-34,-4L-22,4L-8,-18Z';
  return { back: S(cloth, LINEN, { inner: D('M-30,-16l14,8M-27,-23l14,8M-24,-30l14,8M-33,-9l14,8', ERA.egypt.accent, 3) }) + h.back, front: h.front + S(P.ell(2, -55, 5, 3.5), GOLDP, { sw: 2.5, op: 0 }) + D('M-16,-44q8,-4 14,-5M-20,-38q12,-4 22,-5', shade(BRONZE, -0.3), 1.6) }; };
/** The Vizier's tall flat-topped headdress: lapis with gold bands, two plumes, a sun disc. */
const vizierCrown = () => ({
  back: feather(-8, -86, -14, 36, '#f4efe4', 9) + feather(4, -87, 6, 38, '#f4efe4', 9),
  front: S('M-24,-38L-21,-86Q2,-94 25,-86L28,-38Q2,-46 -24,-38Z', ERA.egypt.accent, { inner: F('M-30,-58L40,-58L40,-51L-30,-51Z', GOLDP) + F('M-30,-76L40,-76L40,-70L-30,-70Z', GOLDP) + D('M-30,-58h70M-30,-51h70M-30,-76h70M-30,-70h70', OUTLINE, 1.5) + D('M-12,-88v50M2,-90v50M16,-88v50', shade(ERA.egypt.accent, -0.3), 1.5), hi: HL('M-17,-80L-18,-48', 3, 0.35) })
    + S('M-26,-36Q2,-46 30,-36L30,-30Q2,-40 -26,-30Z', GOLDP, { sw: 2.5, op: 0 }) + S(P.ell(12, -63, 6.5), '#c8402a', { sw: 2.5, op: 0, hi: HL('M8,-65q2,-3 5,-3', 1.5, 0.6) }),
});
/** Kohl wing behind the near eye (a dot-eye face, just made up). */
const kohl = D('M5.5,-25.5L-0.5,-23', OUTLINE, 2.2);
/** Broad collar (wesekh) on the shoulders: gold with turquoise and lapis rows and bead drops. */
const collar = (wide = 1) => g => { const dy = 18 * wide;
  return S(`M${g.xl - 2},-4Q${g.cx},${dy + 6} ${g.xr + 2},-4L${g.xr - 7},-4Q${g.cx},${dy - 8} ${g.xl + 7},-4Z`, GOLDP, { sw: 2.5, op: 0.15, inner: D(`M${g.xl},-1Q${g.cx},${dy + 2} ${g.xr},-1`, TURQ, 3) + D(`M${g.xl + 3},-3Q${g.cx},${dy - 3} ${g.xr - 3},-3`, ERA.egypt.accent, 3) }) + [0.2, 0.35, 0.5, 0.65, 0.8].map(t => { const x = g.xl - 2 + (g.xr - g.xl + 4) * t, y = -4 + (dy + 10) * 2 * t * (1 - t) * 1.6; return dot(x, y + 1, 2.2, ERA.egypt.accent); }).join(''); };
/** Shendyt kilt: linen with a pleated front apron. */
const kilt = (len = 64, o = {}) => ({ len, col: o.col || LINEN, folds: false, flare: o.flare ?? 3, hem: o.hem, over: [g => F(P.poly([[g.cx - 3, 46], [g.cx + 11, 46], [g.cx + 17, len + 4], [g.cx - 9, len + 4]]), o.apron || LINEN_D) + D(`M${g.cx - 3},46L${g.cx - 9},${len + 4}M${g.cx + 11},46L${g.cx + 17},${len + 4}`, OUTLINE, 1.6) + D(`M${g.cx + 1},50l-2,${len - 50}M${g.cx + 4},50l0,${len - 50}M${g.cx + 7},50l2,${len - 50}`, shade(o.apron || LINEN_D, -0.25), 1.4)] });
/** Bronze scale armour (clipped inside the torso). */
const scaleMail = (c = BRONZE, y1 = 44) => g => { let s = F(P.rr(-40, -10, 90, y1 + 10), c); for (let y = -6, k = 0; y < y1; y += 6.5, k++) for (let x = -38 + (k % 2) * 4; x < 46; x += 8) s += D(`M${x - 4},${y}Q${x - 4},${y + 6} ${x},${y + 7}Q${x + 4},${y + 6} ${x + 4},${y}`, shade(c, -0.42), 1.5) + dot(x - 1.5, y + 2, 1, '#fff3c0', 0.6); return s + D(`M-40,${y1}h90`, OUTLINE, 2); };
/** Priest's leopard-skin sash over the left shoulder. */
const leopard = g => F(P.poly([[g.xl - 6, -8], [g.xl + 13, -8], [g.xr + 8, 38], [g.xr + 8, 60], [g.xl - 6, 12]]), '#d8a848') + [[g.xl + 2, 4], [g.xl + 10, 12], [g.cx - 2, 18], [g.cx + 6, 28], [g.xr - 6, 38], [g.xr, 48], [g.xl + 4, 18], [g.cx + 10, 40]].map(q => dot(q[0], q[1], 2.6, '#6a4220') + dot(q[0] + 0.5, q[1] + 0.3, 1.1, '#e8c070')).join('') + D(`M${g.xl + 13},-8L${g.xr + 8},38M${g.xl - 6},12L${g.xr + 8},60`, OUTLINE, 2);

// ---------------------------------------------------------------- the cast
const med = ERA.medieval, pre = ERA.prehistoric, rom = ERA.roman, west = ERA.west, six = ERA.sixties, fut = ERA.future;
const CAST = {
  // ============================ medieval
  med_peasant: () => ({
    build: { w: 17 },
    head: { skin: SK[0], hair: HAIR.bowl('#8a5a2c'), gear: GEAR.straw(), face: { brow: 'worried', cheek: true } },
    torso: { col: '#b9a06a', over: [T.rope(42), T.lines('M2,-2L6,10L10,-2', '#8a7446', 2)], skirt: { len: 68, col: '#b9a06a' } },
    armU: { col: '#b9a06a' }, armL: { col: SK[0], hand: SK[0] },
    legU: { col: '#7d5f3c' }, legL: { col: '#7d5f3c', foot: 'shoe', footCol: '#5a3d28' },
    held: ITEM.hoe(), shield: SHIELD.barrelLid(),
  }),
  med_guard: () => ({
    head: { skin: SK[1], gear: GEAR.cap(med.a, med.b), face: { brow: 'angry' }, beard: BEARD.stubble('#3a2a1a') },
    torso: { col: med.a, over: [T.quilt('#1c3a6a'), T.panel(med.b, -40, -8, false), T.belt('#4a3222', 43, 6)], skirt: { len: 68, col: med.a, hem: med.b, over: [T.quilt('#1c3a6a')] } },
    armU: { col: med.a, stripe: med.b }, armL: { col: med.a, hand: '#6a4a2c', cuff: '#6a4a2c' },
    legU: { col: '#8a2a24' }, legL: { col: '#8a2a24', foot: 'boot', footCol: '#4a3222', top: 12 },
    held: ITEM.halberd(), shield: SHIELD.heater(med.a, med.b, S(P.ell(0, -4, 7), PAL.gold, { sw: 2.5, op: 0 })),
  }),
  med_archer: () => ({
    build: { w: 17 },
    head: { skin: SK[0], hair: HAIR.short('#c89a4a'), gear: GEAR.bycocket('#a82a24'), face: { brow: 'angry' } },
    torso: { col: '#5a4030', over: [T.open(med.b, { btn: PAL.gold }), T.belt('#3a2a1e', 43, 6)], skirt: { len: 64, col: med.b } },
    armU: { col: med.b }, armL: { col: med.b, hand: SK[0], bracer: '#5a4030' },
    legU: { col: '#4a443c' }, legL: { col: '#4a443c', foot: 'boot', footCol: '#5a3d28', top: 14, cuff: '#7a5a3a' },
    held: ITEM.crossbow(), shield: SHIELD.round({ col: PAL.wood, rim: med.b, inner: D('M-30,0h60M0,-30v60', PAL.woodDark, 2) }),
  }),
  med_knight: () => ({
    build: { w: 19, limb: 1.08, leg: 1.05 },
    head: { gear: GEAR.greathelm({ plume: med.b }) },
    torso: { col: med.a, over: [T.emblem('chevron', PAL.gold, 18), T.belt('#4a3222', 43, 6, PAL.gold)], under: g => S(P.rr(g.xl + 2, -5, g.w * 2 - 3, 10, 5), '#7d8794', { sw: 2.5, op: 0 }), skirt: { len: 70, col: med.a, hem: PAL.gold, split: true } },
    armU: { col: '#7d8794', inner: T.mail('#727c8a')({}), pauldron: { col: METAL, trim: PAL.brass } }, armL: { col: METAL, hand: METAL, bracer: METAL },
    legU: { col: METAL, knee: '#c3cfdb' }, legL: { col: METAL, foot: 'metal', footCol: METAL },
    held: ITEM.sword(), shield: SHIELD.heater(med.a, null, S('M-16,10L0,-12L16,10L16,20L0,-2L-16,20Z', PAL.gold, { sw: 2.5, op: 0 })),
  }),
  med_noble: () => ({
    build: { w: 17, belly: 3 },
    head: { skin: SK[0], hair: HAIR.bob('#8a4a2a'), gear: GEAR.floppy('#6a3a8a'), face: { brow: 'smug' }, beard: BEARD.goatee('#8a4a2a') + BEARD.stache('#8a4a2a') },
    torso: { col: '#6a3a8a', over: [T.open(GOLDP, { btn: '#6a3a8a' }), T.belt('#3a2a3a', 43, 5, PAL.gold)], top: furCollar(), skirt: { len: 63, col: '#6a3a8a', hem: PAL.gold } },
    armU: { col: '#6a3a8a', r: 9.5, stripe: GOLDP }, armL: { col: '#6a3a8a', hand: SK[0], cuff: '#e8e2d4' },
    legU: { col: '#e8dcc0' }, legL: { col: '#e8dcc0', foot: 'pointed', footCol: '#a82a24' },
    held: ITEM.goblet(), shield: SHIELD.heater('#6a3a8a', GOLDP, null),
  }),
  med_monk: () => ({
    build: { w: 19, belly: 9 },
    head: { skin: SK[0], hair: HAIR.tonsure('#6a4a2c'), face: { brow: 'worried', eyes: 'closed', cheek: true, mouth: 'grin' } },
    torso: { col: '#7d5a3a', over: [T.rope(42)], top: g => S(`M${g.xl - 2},6Q${g.xl - 4},-8 ${g.xl + 8},-7L${g.xr - 8},-7Q${g.xr + 4},-8 ${g.xr + 2},6Q${g.cx},15 ${g.xl - 2},6Z`, '#6a4a2e', { sw: 2.5 }), skirt: { len: 80, col: '#7d5a3a', flare: 5 } },
    armU: { col: '#7d5a3a', r: 9.5 }, armL: { col: '#7d5a3a', r: 8.3, hand: SK[0] },
    legU: { col: '#7d5a3a', r: 11.5 }, legL: { col: '#7d5a3a', r: 9.6, foot: 'sandal', skin: SK[0], footCol: '#5a3d28' },
    held: ITEM.tankard(), shield: SHIELD.barrelLid(),
  }),
  med_baron: () => ({
    build: { w: 23, belly: 4, limb: 1.28, leg: 1.2 },
    head: { skin: SK[0], gear: GEAR.openHelm({ metal: '#4a4a58', trim: PAL.gold, crown: GOLDP, plume: '#a81e24', plumeS: 1.35 }), face: { brow: 'angry', browW: 4, nose: 'big' }, beard: BEARD.bushy('#2a2228', 10) },
    torso: { col: '#3e3e4a', over: [T.plate('#3e3e4a', PAL.gold), T.emblem('thorn', PAL.gold, 20)], under: cape('#8a1e24', 78, '#e8e2d4'), top: furCollar('#e8e2d4'), skirt: { len: 70, col: '#8a1e24', hem: PAL.gold, split: true } },
    armU: { col: '#3e3e4a', pauldron: { col: '#4a4a58', trim: PAL.gold, big: true, spike: true } }, armL: { col: '#3e3e4a', hand: '#4a4a58', bracer: '#4a4a58', cuff: PAL.gold },
    legU: { col: '#3e3e4a', knee: GOLDP }, legL: { col: '#3e3e4a', foot: 'metal', footCol: '#4a4a58' },
    held: ITEM.mace(), shield: SHIELD.kite('#2e2a34', PAL.gold, S('M-9,12Q-2,2 -10,-10Q5,-7 1,2Q10,-4 10,-12Q15,8 -9,12Z', PAL.gold, { sw: 2, op: 0 })),
  }),

  // ============================ prehistoric
  pre_caveman: () => ({
    build: { w: 19, limb: 1.1 },
    head: { skin: SK[2], hair: HAIR.wild('#3a2a1e', 'caveman'), face: { brow: 'angry', browW: 4, nose: 'big' }, beard: BEARD.bushy('#3a2a1e', 2) },
    torso: { col: SK[2], over: [T.fur('#c8903c', '#5a3a22')], skirt: { len: 66, col: '#c8903c', over: [g => [[g.xl + 4, 56], [g.cx, 60], [g.xr - 2, 54]].map(q => dot(q[0], q[1], 2.8, '#5a3a22')).join('')], folds: false } },
    armU: { col: SK[2] }, armL: { col: SK[2], hand: SK[2] },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'bare', skin: SK[2] },
    held: ITEM.club(), shield: SHIELD.hide({ paint: pre.accent }),
  }),
  pre_spearman: () => ({
    build: { w: 16, limb: 0.95 },
    head: { skin: SK[3], hair: HAIR.topknot('#1e1612'), face: { brow: 'angry', paint: pre.accent } },
    torso: { col: SK[3], over: [T.strap('#6a4a30', 6)], top: necklace(BONE, 4), skirt: { len: 64, col: '#9a6a44', hem: pre.b, folds: false } },
    armU: { col: SK[3], stripe: pre.accent }, armL: { col: SK[3], hand: SK[3], cuff: '#6a4a30' },
    legU: { col: SK[3] }, legL: { col: SK[3], foot: 'bare', skin: SK[3], wrap: '#6a4a30' },
    held: ITEM.spear({ len: 140, stone: true, tip: '#8d8a82', bind: PAL.rope }), shield: SHIELD.hide({ col: '#a87a52', paint: pre.a }),
  }),
  pre_brute: () => ({
    build: { w: 24, limb: 1.35, leg: 1.22 },
    head: { skin: SK[2], hair: HAIR.ponytail('#2a1e18'), face: { brow: 'angry', browW: 4.5, nose: 'big', mouth: 'frown' }, beard: BEARD.stubble('#2a1e18') },
    torso: { col: SK[2], over: [T.ribs(), T.belt('#5a3d28', 44, 7, BONE)], skirt: { len: 68, col: '#6a4a34', folds: false, over: [g => D(`M${g.xl + 4},54l2,8M${g.cx},52l2,9M${g.xr - 4},54l2,8`, '#4a3222', 2)] } },
    armU: { col: SK[2], pauldron: { col: BONE, big: true, spike: true } }, armL: { col: SK[2], hand: SK[2], bracer: '#6a4a34' },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'bare', skin: SK[2], wrap: '#6a4a34' },
    held: ITEM.maul(), shield: SHIELD.bone(),
  }),
  pre_shaman: () => ({
    build: { w: 17 },
    head: { skin: SK[2], gear: GEAR.skullmask() },
    torso: { col: pre.a, over: [T.strap(pre.b, 6), g => D(`M${g.xl},30Q${g.cx},38 ${g.xr},28`, pre.accent, 3)], top: necklace(BONE, 5), skirt: { len: 80, col: pre.a, hem: pre.accent } },
    armU: { col: pre.a, stripe: pre.accent }, armL: { col: SK[2], hand: SK[2], cuff: BONE },
    legU: { col: pre.a, r: 10.8 }, legL: { col: SK[2], foot: 'bare', skin: SK[2], wrap: pre.accent },
    held: ITEM.staff(), shield: SHIELD.hide({ col: '#a87a52', paint: pre.accent }),
  }),
  pre_gatherer: () => ({
    build: { w: 16, limb: 0.92 },
    head: { skin: SK[1], hair: HAIR.bun('#8a4a2a'), face: { brow: 'worried', eyes: 'wide', cheek: true }, over: dot(-14, -52, 4, '#f0c040') + dot(-14, -52, 1.8, '#c8502a') + leaf(-20, -50, -60) },
    torso: { col: SK[1], over: [T.fur('#c8a070', null)], top: g => D(`M${g.xl + 2},1Q${g.cx},12 ${g.xr - 1},0`, pre.b, 3) + dot(g.cx + 2, 8, 3, pre.accent), skirt: { len: 72, col: '#c8a070', hem: pre.b } },
    armU: { col: SK[1] }, armL: { col: SK[1], hand: SK[1], cuff: pre.b },
    legU: { col: SK[1] }, legL: { col: SK[1], foot: 'bare', skin: SK[1] },
    held: ITEM.basket({ fill: '#a8325a' }), shield: SHIELD.shell(),
  }),
  pre_chief: () => ({
    build: { w: 24, belly: 6, limb: 1.35, leg: 1.22 },
    head: { skin: SK[2], gear: GEAR.chiefskull(), face: { brow: 'angry', browW: 4.5, nose: 'big' }, beard: BEARD.bushy('#c8502a', 12) },
    torso: { col: SK[2], over: [T.shell(BONE, '#8a7a5a'), T.belt('#5a3d28', 45, 7, pre.accent)], under: cape('#5a3a2a', 80), top: necklace('#f4efe4', 6), skirt: { len: 72, col: '#6a4a34', hem: '#3a2a22', folds: false, over: [g => D(`M${g.xl + 4},56l2,8M${g.cx},54l2,9M${g.xr - 4},56l2,8`, '#3a2a22', 2)] } },
    armU: { col: SK[2], stripe: pre.accent, pauldron: { col: BONE, big: true, spike: true } }, armL: { col: SK[2], hand: SK[2], bracer: BONE },
    legU: { col: SK[2], hem: '#6a4a34', hemY: 24 }, legL: { col: '#6a4a34', foot: 'bare', skin: SK[2], wrap: BONE },
    held: ITEM.torchclub(), shield: SHIELD.bone(),
  }),

  // ============================ roman
  rom_legionary: () => ({
    build: { w: 19 },
    head: { skin: SK[1], gear: GEAR.openHelm({ metal: METAL, trim: PAL.brass, crest: rom.accent, cheek: true, neck: true, nasal: false }), face: { brow: 'angry' } },
    torso: { col: rom.accent, over: [T.bands(METAL, 2, 42, 8), T.belt('#5a3d28', 43, 6, PAL.brass)], skirt: { len: 66, col: rom.accent, strips: true, folds: false, hem: '#8a1e1e' } },
    armU: { col: rom.accent, pauldron: { col: METAL, trim: '#5d6b7c' } }, armL: { col: SK[1], hand: SK[1], cuff: '#5a3d28' },
    legU: { col: SK[1] }, legL: { col: SK[1], foot: 'sandal', skin: SK[1], footCol: '#5a3d28', wrap: '#5a3d28' },
    held: ITEM.gladius(), shield: SHIELD.scutum(),
  }),
  rom_gladiator: () => ({
    build: { w: 20, limb: 1.15, leg: 1.08 },
    head: { skin: SK[2], gear: GEAR.gladiator({ metal: '#c9953a', crest: '#3a6aa8' }) },
    torso: { col: SK[2], over: [T.strap('#5a3d28', 7), T.belt(PAL.brass, 40, 10, '#e8d090'), g => D(`M${g.cx - 6},12q7,4 14,0`, shade(SK[2], -0.25), 2)], skirt: { len: 66, col: '#e8dcc0', hem: '#3a6aa8' } },
    armU: { col: SK[2], pauldron: { col: '#c9953a', trim: '#8a6424' } }, armL: { col: SK[2], hand: SK[2], bracer: '#8a6a4a', inner: D('M-12,8h24M-12,14h24M-12,20h24', '#5a3d28', 2) },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'sandal', skin: SK[2], footCol: '#5a3d28', greave: '#c9953a' },
    held: ITEM.trident(), shield: SHIELD.round({ r: 24, col: '#c9953a', rim: '#8a6424', boss: '#e8d090' }),
  }),
  rom_auxiliary: () => ({
    build: { w: 17 },
    head: { skin: SK[2], hair: HAIR.short('#1e1612'), gear: GEAR.headband('#6a8a48'), face: { brow: 'angry' }, beard: BEARD.stubble('#1e1612') },
    torso: { col: '#d8c8a0', over: [T.strap('#6a8a48', 7), T.belt('#5a3d28', 43, 6, PAL.brass)], top: g => S(P.rr(g.xl - 3, -8, 8, 30, 3), '#7a4e2c', { sw: 2.5 }) + D(`M${g.xl - 1},-8v-7M${g.xl + 2},-8v-9`, PAL.woodLight, 2) + dot(g.xl - 1, -16, 2, PAL.red) + dot(g.xl + 2, -18, 2, PAL.red), skirt: { len: 66, col: '#d8c8a0', hem: '#6a8a48' } },
    armU: { col: '#d8c8a0' }, armL: { col: SK[2], hand: SK[2], bracer: '#7a4e2c' },
    legU: { col: '#7d6c48' }, legL: { col: '#7d6c48', foot: 'boot', footCol: '#5a3d28', top: 18 },
    held: ITEM.bow(), shield: SHIELD.round({ r: 24, col: '#6a8a48', rim: PAL.brass, boss: PAL.brass }),
  }),
  rom_senator: () => ({
    build: { w: 19, belly: 8 },
    head: { skin: SK[0], hair: HAIR.tonsure('#e8e2d4'), gear: GEAR.laurel('#b8a030'), face: { brow: 'smug', nose: 'big' } },
    torso: { col: '#efe6d2', over: [T.toga('#efe6d2', '#6a3a8a')], skirt: { len: 80, col: '#efe6d2', hem: '#6a3a8a', flare: 5 } },
    armU: { col: '#efe6d2', r: 9.5 }, armL: { col: SK[0], hand: SK[0], cuff: PAL.gold },
    legU: { col: '#efe6d2', r: 11.5 }, legL: { col: '#efe6d2', r: 9.6, foot: 'sandal', skin: SK[0], footCol: '#8a6424' },
    held: ITEM.scroll(), shield: SHIELD.tray(),
  }),
  rom_citizen: () => ({
    build: { w: 17, belly: 2 },
    head: { skin: SK[1], hair: HAIR.curly('#3a2a1e'), face: { brow: 'worried', eyes: 'wide' } },
    torso: { col: '#c8703c', over: [T.belt('#5a3d28', 43, 5, null), g => D(`M${g.cx - 6},-3Q${g.cx + 2},8 ${g.cx + 10},-3`, '#8a4a24', 2.5)], skirt: { len: 70, col: '#c8703c', hem: '#e8dcc0' } },
    armU: { col: '#c8703c' }, armL: { col: SK[1], hand: SK[1] },
    legU: { col: SK[1] }, legL: { col: SK[1], foot: 'sandal', skin: SK[1], footCol: '#5a3d28' },
    held: ITEM.amphora(), shield: SHIELD.barrelLid(),
  }),
  rom_champion: () => ({
    build: { w: 24, limb: 1.35, leg: 1.22 },
    head: { skin: SK[2], gear: GEAR.gladiator({ metal: GOLDP, crest: '#b8262c', h: 1.3, gem: '#38c8b8' }) },
    torso: { col: GOLDP, over: [T.plate(GOLDP, '#b8262c'), T.emblem('eagle', '#fff3c0', 18), g => D(`M${g.xl + 4},26Q${g.cx},34 ${g.xr - 2},24`, '#a87a24', 2.5)], under: cape('#b8262c', 80, PAL.gold), top: g => S(P.ell(g.xl + 6, 0, 6), GOLDP, { sw: 2.5, op: 0 }), skirt: { len: 70, col: '#b8262c', hem: PAL.gold, strips: true, folds: false } },
    armU: { col: SK[2], pauldron: { col: GOLDP, trim: '#a87a24', big: true } }, armL: { col: SK[2], hand: SK[2], bracer: GOLDP },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'sandal', skin: SK[2], footCol: '#a87a24', greave: GOLDP },
    held: ITEM.sword({ len: 84, w: 6.5, guard: GOLDP, grip: '#b8262c' }), shield: SHIELD.round({ r: 28, col: '#b8262c', rim: GOLDP, boss: GOLDP, bossR: 9, inner: D('M-30,0h60M0,-30v60', '#8a1e1e', 3) }),
  }),

  // ============================ wild west
  west_outlaw: () => ({
    build: { w: 17 },
    head: { skin: SK[1], hair: HAIR.short('#2a1e18'), gear: GEAR.cowboy('#3a3038', { band: '#a82a24' }), face: { brow: 'angry' }, over: bandana('#b8322a') },
    torso: { col: '#4a3428', over: [T.open(west.b, { btn: '#e8dcc0' }), T.belt('#2a1e18', 43, 6, PAL.brass)], top: g => S(P.rr(g.xr - 8, 44, 8, 15, 2.5), '#3a2a1e', { sw: 2.5, op: 0.1 }) },
    armU: { col: west.b }, armL: { col: west.b, hand: SK[1], cuff: shade(west.b, -0.25) },
    legU: { col: '#6a4a34' }, legL: { col: '#6a4a34', foot: 'boot', footCol: '#3a2a1e', top: 12, spur: true },
    held: ITEM.revolver(), shield: SHIELD.barrelLid(),
  }),
  west_gunslinger: () => ({
    build: { w: 17, limb: 1.02 },
    head: { skin: SK[0], hair: HAIR.long('#5a5048'), gear: GEAR.cowboy('#c8a878', { band: '#5a3d28', h: 26, brim: 46, tilt: 9 }), face: { brow: 'flat', eyes: 'squint' }, beard: BEARD.stache('#5a5048') + BEARD.stubble('#5a5048') },
    torso: { col: '#8f6c48', over: [T.open('#e8dcc0', { btn: '#8a7a68' }), T.belt('#3a2a1e', 44, 6, PAL.gold)], top: scarf('#a82a24', false), skirt: { len: 80, col: '#8f6c48', tails: true } },
    armU: { col: '#8f6c48' }, armL: { col: '#8f6c48', hand: SK[0], cuff: '#6a4c30' },
    legU: { col: '#3d4f6e' }, legL: { col: '#3d4f6e', foot: 'boot', footCol: '#6a4428', top: 12, spur: true },
    held: ITEM.revolver({ long: true, metal: '#c3cfdb', grip: '#e8dfc4' }), shield: SHIELD.barrelLid(),
  }),
  west_bomber: () => ({
    build: { w: 18, belly: 3 },
    head: { skin: SK[0], hair: HAIR.short('#c8622c'), gear: GEAR.bowler('#6a5a4a', '#3a2a22'), face: { brow: 'worried', eyes: 'wide', mouth: 'o' }, beard: BEARD.chops('#c8622c'), over: F('M-10,-62q6,-8 14,-2q-4,4 -14,2Z', '#2a1e18', 0.6) },
    torso: { col: '#b8a078', over: [T.dynamite(), T.belt('#3a2a1e', 44, 6, PAL.brass)] },
    armU: { col: '#b8443a' }, armL: { col: '#b8443a', hand: SK[0], cuff: '#8a2a24' },
    legU: { col: '#6a5a48', inner: S(P.rr(-6, 14, 10, 10, 2), '#8a7a5a', { sw: 2, op: 0 }) }, legL: { col: '#6a5a48', foot: 'boot', footCol: '#4a3222', top: 14 },
    held: ITEM.dynamite(), shield: SHIELD.barrelLid(),
  }),
  west_heavy: () => ({
    build: BROAD,
    head: { skin: SK[1], hair: HAIR.short('#2a1e18'), gear: GEAR.bowler('#2e2a30', '#5a5048'), face: { brow: 'angry', browW: 4, nose: 'big' }, beard: BEARD.walrus('#2a1e18') },
    torso: { col: '#b06a40', over: [T.vstripes('#8a4a28', 7, 1.5), g => S(P.rr(g.xl + 3, 1, g.w * 2 - 5, 38, 5), '#5d6b7c', { sw: 2.5, hi: HL(`M${g.xl + 8},6v20`, 3, 0.4), inner: D(`M${g.xl},20h60`, '#3a4452', 2) }) + rivets([[g.xl + 7, 5], [g.xr - 6, 5], [g.xl + 7, 35], [g.xr - 6, 35], [g.cx + 1, 5], [g.cx + 1, 35]]) + D(`M${g.xl},-2L${g.xl + 8},2M${g.xr},-2L${g.xr - 8},2`, '#3a2a1e', 4), T.belt('#3a2a1e', 44, 7, PAL.brass)] },
    armU: { col: '#b06a40', cuffTop: '#8a4a28' }, armL: { col: SK[1], hand: SK[1], bracer: '#4a3222' },
    legU: { col: west.b }, legL: { col: west.b, foot: 'boot', footCol: '#3a2a1e', top: 14 },
    held: ITEM.rifle({ double: true, len: 44 }), shield: SHIELD.door(),
  }),
  west_miner: () => ({
    build: { w: 17, belly: 4 },
    head: { skin: SK[0], hair: HAIR.long('#b8b0a4'), gear: GEAR.slouch('#7a5a3a'), face: { brow: 'worried', cheek: true, nose: 'big' }, beard: BEARD.bushy('#c8c0b4', 12) },
    torso: { col: '#b8443a', over: [T.panel(west.b, -6, 18), g => F(P.rr(-40, 24, 90, 50), west.b) + D('M-40,24h90', OUTLINE, 2) + D(`M${g.xl + 3},-6L-4,24M${g.xr - 2},-6L16,24`, OUTLINE, 7) + D(`M${g.xl + 3},-6L-4,24M${g.xr - 2},-6L16,24`, west.b, 4) + dot(-4, 8, 2, PAL.brass) + dot(16, 8, 2, PAL.brass)] },
    armU: { col: '#b8443a' }, armL: { col: '#b8443a', hand: SK[0], cuff: '#8a2a24' },
    legU: { col: west.b, inner: S(P.rr(-7, 16, 11, 10, 2), '#6a8ac0', { sw: 2, op: 0 }) }, legL: { col: west.b, foot: 'boot', footCol: '#5a3d28', top: 12 },
    held: ITEM.pickaxe(), shield: SHIELD.tray({ col: '#9a9488' }),
  }),
  west_baron: () => ({
    build: { w: 22, belly: 10, limb: 1.2, leg: 1.12 },
    head: { skin: SK[0], hair: HAIR.short('#e8e2d4'), gear: GEAR.tophat('#2a2630', '#b8862c', 42), face: { brow: 'smug', nose: 'big' }, beard: BEARD.chops('#e8e2d4') + BEARD.walrus('#e8e2d4'), over: monocle() },
    torso: { col: '#7a2434', over: [T.panel('#9aa9ba', -6, 40), g => HL('M0,4v30', 3, 0.5) + D('M-6,14h50M-6,30h50', '#5d6b7c', 2) + rivets([[1, 6], [1, 22], [1, 38], [14, 6], [14, 22], [14, 38]], PAL.gold) + D(`M2,36Q12,48 ${g.xr + 6},38`, PAL.gold, 2.5), T.belt('#2a2228', 46, 5, PAL.gold)], top: g => S(`M${g.cx - 8},-5L${g.cx + 10},-5L${g.cx + 7},6L${g.cx + 1},3L${g.cx - 5},6Z`, '#f4efe4', { sw: 2.5, op: 0 }) + dot(g.cx + 1, 0, 2.2, PAL.red), skirt: { len: 80, col: '#7a2434', tails: true } },
    armU: { col: '#7a2434' }, armL: { col: '#7a2434', hand: '#f4efe4', cuff: '#f4efe4' },
    legU: { col: '#5a5a66', inner: D('M-4,0v60M3,0v60', '#7a7a86', 1.5) }, legL: { col: '#5a5a66', foot: 'shoe', footCol: '#1e1a20', spat: '#f4efe4' },
    held: ITEM.cane(), shield: SHIELD.door(),
  }),

  // ============================ sixties
  six_goon: () => ({
    build: { w: 19, limb: 1.05 },
    head: { skin: SK[0], hair: HAIR.short('#2a1e18'), gear: GEAR.trilby('#3a3a46', '#1c1840'), face: { brow: 'angry', nose: 'big' }, beard: BEARD.stubble('#2a1e18') },
    torso: { col: '#3a3a46', over: [T.suit(PAL.white, six.b)], skirt: { len: 62, col: '#3a3a46', folds: false, split: true } },
    armU: { col: '#3a3a46' }, armL: { col: '#3a3a46', hand: SK[0], cuff: PAL.white },
    legU: { col: '#32323e' }, legL: { col: '#32323e', foot: 'shoe', footCol: '#1c1612' },
    held: ITEM.cosh(), shield: SHIELD.lid(),
  }),
  six_enforcer: () => ({
    build: BROAD,
    head: { skin: SK[2], face: { eyes: 'none', brow: 'angry', browW: 4, nose: 'big' }, beard: BEARD.stache('#1e1612'), over: shades() },
    torso: { col: '#2c2860', over: [T.suit(PAL.white, six.accent), g => S(P.rr(g.xl + 2, 10, g.w * 2 - 3, 32, 5), '#4b4f57', { sw: 2.5, inner: D(`M${g.xl},26h60M${g.cx + 1},10v32`, '#2a2e36', 2) + [[g.xl + 6, 13, 12, 10], [g.cx + 4, 13, 12, 10], [g.xl + 6, 29, 12, 10], [g.cx + 4, 29, 12, 10]].map(q => S(P.rr(q[0], q[1], q[2], q[3], 2), '#8d99a8', { sw: 1.5, op: 0 })).join('') }) + D(`M${g.xl + 6},-3v13M${g.xr - 7},-3v13`, '#2a2e36', 5)], skirt: { len: 62, col: '#2c2860', folds: false, split: true } },
    armU: { col: '#2c2860' }, armL: { col: '#2c2860', hand: SK[2], cuff: PAL.white },
    legU: { col: '#242050' }, legL: { col: '#242050', foot: 'shoe', footCol: '#1c1612' },
    held: ITEM.crowbar(), shield: SHIELD.lid(),
  }),
  six_driver: () => ({
    build: { w: 17 },
    head: { skin: SK[1], hair: HAIR.short('#5a3a22'), gear: GEAR.flatcap('#8a7a5a'), face: { brow: 'flat' }, over: goggles(-46) },
    torso: { col: '#9a6a3a', over: [T.lines('M7,-3v62', OUTLINE, 2), T.lines('M9,-3v62', '#c3cfdb', 1.5), g => F(P.rr(-40, 50, 90, 14), '#7a4e2c') + D('M-40,50h90', OUTLINE, 2)], top: scarf(six.b, true) },
    armU: { col: '#9a6a3a' }, armL: { col: '#9a6a3a', hand: '#3a2a1e', cuff: '#7a4e2c' },
    legU: { col: '#4a4a56' }, legL: { col: '#4a4a56', foot: 'boot', footCol: '#1c1612', top: 18 },
    held: ITEM.wrench(), shield: SHIELD.tray({ col: '#c8ccd4' }),
  }),
  six_hardhat: () => ({
    build: { w: 19, belly: 4, limb: 1.05 },
    head: { skin: SK[1], hair: HAIR.short('#5a3a22'), gear: GEAR.hardhat(), face: { brow: 'angry' }, beard: BEARD.walrus('#5a3a22') },
    torso: { col: '#f08a2a', over: [T.hivis(), g => F(P.poly([[g.cx - 6, -6], [g.cx + 10, -6], [g.cx + 2, 12]]), '#b8443a') + D(`M${g.cx - 6},-6L${g.cx + 2},12L${g.cx + 10},-6`, OUTLINE, 2), T.belt('#4a3222', 46, 6, '#8d99a8')] },
    armU: { col: '#b8443a', inner: D('M-12,8h24M-12,18h24M-3,-10v50M4,-10v50', '#8a2a24', 1.5), cuffTop: '#8a2a24' }, armL: { col: SK[1], hand: '#c8a868' },
    legU: { col: '#3a5a8a' }, legL: { col: '#3a5a8a', foot: 'boot', footCol: '#b8863a', top: 16, sole: '#3a2a1e' },
    held: ITEM.sledge(), shield: SHIELD.lid(),
  }),
  six_civilian: () => ({
    build: { w: 15, limb: 0.88, leg: 0.92 },
    head: { skin: SK[0], hair: HAIR.beehive('#e8b84a'), face: { brow: 'worried', eyes: 'wide', cheek: true, mouth: 'o' } },
    torso: { col: six.accent, over: [T.rings(PAL.white, six.b)], skirt: { len: 66, col: six.accent, flare: 7, folds: false, over: [T.rings(PAL.white, six.b), g => `<circle cx="${g.cx + 8}" cy="58" r="8" fill="${PAL.white}"/><circle cx="${g.cx + 8}" cy="58" r="4" fill="${six.b}"/>`] } },
    armU: { col: SK[0] }, armL: { col: SK[0], hand: SK[0], cuff: six.b },
    legU: { col: SK[0] }, legL: { col: SK[0], foot: 'boot', footCol: '#f4efe4', top: 4 },
    held: ITEM.cocktail(), shield: SHIELD.tray(),
  }),
  six_boss: () => ({
    build: { w: 23, belly: 9, limb: 1.25, leg: 1.15 },
    head: { skin: SK[0], hair: HAIR.short('#8a4a24'), gear: GEAR.trilby('#2a2638', six.accent, { up: true, tilt: 3 }), face: { brow: 'angry', browW: 4.5, nose: 'big' }, beard: BEARD.walrus('#a85a28') },
    torso: { col: '#c89a5a', over: [T.panel('#8d99a8', -4, 40), g => HL('M1,4v32', 3, 0.5) + rivets([[1, 2], [1, 42]], '#3a4452') + S(P.ell(15, 18, 9), '#c3cfdb', { sw: 2.5, hi: HL('M9,14q3,-4 7,-4', 2, 0.6) }) + D('M15,11v4M15,21v4M8,18h4M18,18h4', OUTLINE, 1.5) + dot(15, 18, 2.5, '#3a4452') + D('M8,34h14', OUTLINE, 6) + D('M8,34h14', '#c3cfdb', 3)], top: furCollar('#5a3a28', '#3a2418'), skirt: { len: 80, col: '#c89a5a', split: true } },
    armU: { col: '#c89a5a' }, armL: { col: '#c89a5a', hand: '#2a2228', cuff: '#5a3a28' },
    legU: { col: '#1c1840', inner: D('M-4,0v60M3,0v60', '#5a5890', 1.5) }, legL: { col: '#1c1840', foot: 'shoe', footCol: '#1c1612', spat: '#f4efe4' },
    held: ITEM.ledger(), shield: SHIELD.door(),
  }),


  // ============================ egypt
  egy_labourer: () => ({
    build: { w: 17, limb: 1.06, leg: 1.02 },
    head: { skin: SK[2], gear: khat(), face: { brow: 'worried', mouth: 'line' }, beard: BEARD.stubble('#1e1612') },
    torso: { col: SK[2], over: [g => D(`M${g.cx - 6},12q7,4 14,0M${g.cx - 2},24v8`, shade(SK[2], -0.28), 2), T.rope(42)], skirt: kilt(62) },
    armU: { col: SK[2] }, armL: { col: SK[2], hand: SK[2], cuff: '#c8a868' },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'bare', skin: SK[2] },
    held: ITEM.mallet(), shield: SHIELD.wicker(),
  }),
  egy_medjay: () => ({
    build: { w: 18, limb: 1.1, leg: 1.04 },
    head: { skin: SK[3], hair: HAIR.short('#141010'), gear: medjayBand('#c8402a'), face: { brow: 'angry' } },
    torso: { col: SK[3], over: [T.strap('#7a4e2c', 6), T.belt('#c8402a', 43, 6, BRONZE)], top: necklace('#e8d8a8', 5), skirt: kilt(64, { hem: '#c8402a' }) },
    armU: { col: SK[3], stripe: '#e8d8a8' }, armL: { col: SK[3], hand: SK[3], bracer: '#7a4e2c' },
    legU: { col: SK[3] }, legL: { col: SK[3], foot: 'sandal', skin: SK[3], footCol: '#7a4e2c' },
    held: ITEM.spear({ len: 150, tip: '#d8a858', bind: '#c8402a' }), shield: SHIELD.cowhide({ boss: BRONZE }),
  }),
  egy_archer: () => ({
    build: { w: 17 },
    head: { skin: SK[2], hair: wig(), gear: GEAR.headband(ERA.egypt.accent), face: { brow: 'smug' }, over: kohl },
    torso: { col: SK[2], over: [T.strap('#7a4e2c', 7), T.belt(ERA.egypt.accent, 43, 5, GOLDP)], top: g => S(P.rr(g.xl - 5, -10, 10, 34, 3), '#7a4e2c', { sw: 2.5, inner: D(`M${g.xl - 6},0h12M${g.xl - 6},14h12`, GOLDP, 2) }) + D(`M${g.xl - 2},-10v-8M${g.xl + 2},-10v-10`, PAL.woodLight, 2) + S(`M${g.xl - 5},-18l3,-5l3,5Z`, '#e8e2d4', { sw: 1.5, op: 0 }) + S(`M${g.xl - 1},-20l3,-5l3,5Z`, '#c8402a', { sw: 1.5, op: 0 }), skirt: kilt(64) },
    armU: { col: SK[2] }, armL: { col: SK[2], hand: SK[2], bracer: '#7a4e2c' },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'sandal', skin: SK[2], footCol: '#7a4e2c' },
    held: ITEM.composite(), shield: SHIELD.wicker({ col: '#b89860', r: 22 }),
  }),
  egy_overseer: () => ({
    build: { w: 19, belly: 5, limb: 1.08 },
    head: { skin: SK[1], hair: wig(), face: { brow: 'angry', mouth: 'frown' }, over: kohl },
    torso: { col: SK[1], over: [T.belt(GOLDP, 43, 5, null)], top: collar(0.8), skirt: kilt(72, { apron: '#e8dcc0', hem: GOLDP }) },
    armU: { col: SK[1], stripe: GOLDP }, armL: { col: SK[1], hand: SK[1], cuff: GOLDP },
    legU: { col: SK[1] }, legL: { col: SK[1], foot: 'sandal', skin: SK[1], footCol: '#8a6424' },
    held: ITEM.whip(), shield: SHIELD.wicker({ col: '#a8885a', boss: BRONZE }),
  }),
  egy_priest: () => ({
    build: { w: 17, belly: 2 },
    head: { skin: SK[1], face: { brow: 'worried', mouth: 'o' }, over: kohl },
    torso: { col: SK[1], over: [leopard], skirt: { len: 86, col: LINEN, flare: 6, hem: LINEN_D } },
    armU: { col: SK[1] }, armL: { col: SK[1], hand: SK[1], cuff: GOLDP },
    legU: { col: LINEN, r: 11.5 }, legL: { col: LINEN, r: 9.6, foot: 'sandal', skin: SK[1], footCol: '#c8a868' },
    held: ITEM.ankhStaff(), shield: SHIELD.tray({ col: BRONZE }),
  }),
  egy_scribe: () => ({
    build: { w: 17, belly: 6, limb: 0.92 },
    head: { skin: SK[1], hair: wig(), face: { brow: 'worried', eyes: 'wide' }, over: kohl + D('M-20,-46L-4,-18', OUTLINE, 4.5) + D('M-20,-46L-4,-18', '#d8c080', 2) + dot(-4, -18, 1.8, '#1c1612') },
    torso: { col: SK[1], over: [g => F(P.rr(-40, 30, 90, 40), LINEN) + D('M-40,30h90', OUTLINE, 2) + D(`M${g.cx + 4},30l2,30`, LINEN_D, 1.5)], skirt: kilt(76) },
    armU: { col: SK[1] }, armL: { col: SK[1], hand: SK[1] },
    legU: { col: SK[1] }, legL: { col: SK[1], foot: 'sandal', skin: SK[1], footCol: '#c8a868' },
    held: ITEM.palette(), shield: SHIELD.board(),
  }),
  egy_bodyguard: () => ({
    build: { w: 21, limb: 1.22, leg: 1.12 },
    head: { skin: SK[2], gear: bronzeHelm(), face: { brow: 'angry', mouth: 'line' }, over: kohl },
    torso: { col: BRONZE, over: [scaleMail(BRONZE), T.belt('#5a3a24', 43, 6, GOLDP)], top: collar(0.6), skirt: kilt(66, { apron: '#c8b890' }) },
    armU: { col: BRONZE, pauldron: { col: BRONZE, trim: GOLDP }, inner: scaleMail(BRONZE, 40)({ xl: -10, xr: 10, cx: 0 }) }, armL: { col: SK[2], hand: SK[2], bracer: BRONZE },
    legU: { col: SK[2] }, legL: { col: SK[2], foot: 'sandal', skin: SK[2], footCol: '#5a3a24', greave: BRONZE },
    held: ITEM.khopesh(), shield: SHIELD.cowhide({ col: '#8a5a3a', spots: '#f0e6d0', rim: BRONZE, boss: BRONZE }),
  }),
  egy_vizier: () => ({
    build: { w: 22, belly: 6, limb: 1.25, leg: 1.15 },
    head: { skin: SK[1], hair: wig(), gear: vizierCrown(), face: { brow: 'smug', mouth: 'line', nose: 'big' }, over: kohl },
    torso: { col: BRONZE, over: [scaleMail(BRONZE, 40), T.belt(ERA.egypt.accent, 40, 7, GOLDP)], top: collar(1.15), skirt: { len: 86, col: LINEN, flare: 6, hem: GOLDP, folds: false, over: [g => F(P.poly([[g.cx - 4, 46], [g.cx + 12, 46], [g.cx + 18, 92], [g.cx - 10, 92]]), GOLDP) + D(`M${g.cx - 4},46L${g.cx - 10},92M${g.cx + 12},46L${g.cx + 18},92`, OUTLINE, 1.6) + [56, 66, 76].map(y => F(P.rr(-40, y, 90, 4), ERA.egypt.accent)).join('')] } },
    armU: { col: SK[1], stripe: GOLDP }, armL: { col: SK[1], hand: SK[1], bracer: GOLDP },
    legU: { col: LINEN, r: 11.5 }, legL: { col: LINEN, r: 9.6, foot: 'sandal', skin: SK[1], footCol: GOLDP },
    held: ITEM.was(), shield: SHIELD.gilded(),
  }),

  // ============================ future
  fut_bot: () => ({
    build: { w: 19, limb: 1.05 },
    head: { custom: ROBO.dome('#3d4d66', fut.b) },
    torso: { col: '#3d4d66', over: [g => S(P.rr(g.xl + 3, 2, g.w * 2 - 5, 34, 6), '#8d9db4', { sw: 2.5, hi: HL(`M${g.xl + 8},7v16`, 3, 0.5), inner: F(P.rr(-40, 22, 90, 5), fut.accent) + D('M-40,22h90M-40,27h90', OUTLINE, 1.5) }), T.light(12, 12, 3.5, fut.b), g => D('M-40,44h90', OUTLINE, 2) + F(P.rr(-40, 44, 90, 30), '#2a3444')] },
    armU: { ...roboLimb('#3d4d66', '#8d9db4'), pauldron: { col: '#8d9db4', trim: fut.accent } }, armL: { ...roboLimb('#8d9db4', '#3d4d66'), hand: '#3a4452' },
    legU: roboLimb('#3d4d66', null), legL: { ...roboLimb('#8d9db4', '#3d4d66'), foot: 'robot', footCol: '#3d4d66' },
    held: ITEM.baton({ col: fut.accent }), shield: SHIELD.riot(),
  }),
  fut_worker: () => ({
    build: { w: 15, limb: 0.8, leg: 0.82 },
    head: { custom: ROBO.box('#e8b030', fut.accent) },
    torso: { col: '#e8b030', over: [g => S(P.rr(g.xl + 4, 6, g.w * 2 - 7, 20, 3), '#2a3444', { sw: 2, op: 0, inner: D(`M${g.xl + 6},12h8M${g.xl + 6},18h14M${g.cx + 4},12h6`, fut.accent, 2) }), g => [-36, -24, -12, 0, 12, 24].map(x => F(P.poly([[x, 46], [x + 6, 34], [x + 12, 34], [x + 6, 46]]), '#2a3444')).join('') + D('M-40,34h90M-40,46h90', OUTLINE, 1.5)] },
    armU: { col: '#4a5868', joint: '#e8b030', r: 7 }, armL: { col: '#e8b030', joint: '#4a5868', claw: '#5d6b7c' },
    legU: { col: '#4a5868' }, legL: { col: '#e8b030', joint: '#4a5868', foot: 'robot', footCol: '#4a5868' },
    held: ITEM.welder(), shield: SHIELD.riot({ col: '#e8b030', stripe: '#2a3444' }),
  }),
  fut_mech: () => ({
    build: { w: 27, limb: 1.5, leg: 1.38 },
    head: { custom: ROBO.mech('#55657a', fut.b) },
    torso: { col: '#55657a', over: [g => S(P.rr(g.xl + 3, 0, g.w * 2 - 5, 28, 6), '#7a8ba2', { sw: 2.5, hi: HL(`M${g.xl + 8},5v14`, 3.5, 0.45), inner: D(`M${g.cx + 2},0v30`, '#3a4452', 2) }), T.light(-12, 12, 4, fut.b), T.light(18, 12, 4, fut.b), g => [-36, -22, -8, 6, 20, 34].map(x => F(P.poly([[x, 44], [x + 7, 32], [x + 14, 32], [x + 7, 44]]), '#e8b030')).join('') + D('M-40,32h90M-40,44h90', OUTLINE, 2) + F(P.rr(-40, 44, 90, 30), '#3a4452') + rivets([[g.xl + 6, 52], [g.xr - 6, 52]], '#8d99a8')] },
    armU: { col: '#3a4452', r: 8.4, pauldron: { col: '#7a8ba2', trim: '#e8b030', big: true } }, armL: { col: '#55657a', r: 7.8, hand: '#3a4452', bracer: '#7a8ba2' },
    legU: { col: '#3a4452', r: 9.8, knee: '#7a8ba2' }, legL: { col: '#55657a', r: 8.6, foot: 'robot', footCol: '#3a4452', greave: '#7a8ba2' },
    held: ITEM.stamp({ col: fut.b }), shield: SHIELD.riot({ col: fut.b }),
  }),
  fut_clerk: () => ({
    build: { w: 16, limb: 0.92 },
    head: { skin: SK[2], hair: HAIR.sweep(fut.b), face: { brow: 'worried', eyes: 'wide' }, over: `<path d="M0,-31L29,-31L28,-21Q14,-18 0,-22Z" fill="${fut.accent}" fill-opacity="0.4" stroke="${OUTLINE}" stroke-width="2"/>` + D('M0,-28L-12,-25', OUTLINE, 2) },
    torso: { col: '#e4ebf0', over: [T.panel(fut.accent, 2, 10, true), g => D(`M${g.xl},40h60`, '#9ab0c0', 2)], top: g => S(P.rr(g.xl + 5, -7, g.w * 2 - 9, 8, 3), '#e4ebf0', { sw: 2.5, op: 0.1 }) + S(P.rr(g.xr - 9, 12, 7, 9, 1.5), fut.b, { sw: 2, op: 0 }) },
    armU: { col: '#e4ebf0', stripe: fut.accent }, armL: { col: '#e4ebf0', hand: SK[2], cuff: fut.accent },
    legU: { col: '#b4c2ce' }, legL: { col: '#b4c2ce', foot: 'boot', footCol: '#2a8a8a', top: 16, sole: '#e4ebf0' },
    held: ITEM.tablet(), shield: SHIELD.tray({ col: '#e4ebf0' }),
  }),
  fut_overseer: () => ({
    build: { w: 23, belly: 3, limb: 1.2, leg: 1.15 },
    head: { custom: ROBO.monitor('#28487a', '#ff3a3a', GOLDP) },
    torso: { col: '#28487a', over: [T.suit('#c8d4e0', fut.b, GOLDP), g => D(`M${g.xl + 2},40h60`, GOLDP, 2.5) + rivets([[g.xl + 6, 48], [g.xl + 6, 55]], GOLDP), T.light(-10, 20, 3, fut.accent)], top: g => S(P.rr(g.xl + 3, 8, 12, 5, 1.5), GOLDP, { sw: 1.5, op: 0 }), skirt: { len: 64, col: '#1e3a64', folds: false, split: true, hem: GOLDP } },
    armU: { col: '#28487a', pauldron: { col: '#28487a', trim: GOLDP, big: true } }, armL: { col: '#28487a', hand: '#c8d4e0', cuff: GOLDP, joint: GOLDP },
    legU: { col: '#1e2c44', knee: GOLDP }, legL: { col: '#1e2c44', joint: null, foot: 'robot', footCol: '#28487a', greave: '#28487a' },
    held: ITEM.pointer(), shield: SHIELD.riot({ col: '#ff5a5a', stripe: GOLDP }),
  }),
};

module.exports = { CAST, HEROES };
