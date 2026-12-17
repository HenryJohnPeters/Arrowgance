// Interface glyphs, 96×96: single-colour white shapes with round caps and joins, no outlines. The
// runtime tints them to sit on whatever they are drawn over (ink on a gold button, cream on glass,
// gold for the Crown), so they must never rely on a second colour. Three are drawn in colour and are
// never tinted: the coin, the star and the empty star (rewards keep their gold everywhere).
// Item art (arrow types, upgrades, the relic, the warranty, the focus hourglass) stays illustrated in
// ui_icons.cjs; these replace that file's versions of the same names.
const K = require('./ui_kit.cjs');
const { roundPoly, starPts, gearPath, pts2d } = K;
const { rr } = require('./ui_frames.cjs');

const SW = 7;
const r1 = v => Math.round(v * 100) / 100;
const s = (d, w = SW, op = 1) => `<path d="${d}" fill="none" stroke="#fff" stroke-width="${w}" stroke-linecap="round" stroke-linejoin="round"${op < 1 ? ` stroke-opacity="${op}"` : ''}/>`;
const f = (d, evenodd = false, op = 1) => `<path d="${d}" fill="#fff"${evenodd ? ' fill-rule="evenodd"' : ''}${op < 1 ? ` fill-opacity="${op}"` : ''}/>`;
const circ = (cx, cy, r) => `M${r1(cx - r)},${cy} a${r},${r} 0 1 0 ${r * 2},0 a${r},${r} 0 1 0 ${-r * 2},0 Z`;
const ell = (cx, cy, rx, ry, rot = 0) => `<ellipse cx="${cx}" cy="${cy}" rx="${rx}" ry="${ry}" fill="#fff"${rot ? ` transform="rotate(${rot} ${cx} ${cy})"` : ''}/>`;
const rot = (inner, deg) => `<g transform="rotate(${deg} 48 48)">${inner}</g>`;
const pol = (cx, cy, r, deg) => [cx + Math.cos(deg * Math.PI / 180) * r, cy + Math.sin(deg * Math.PI / 180) * r];

/** An open circular arrow from a0 to a1 degrees (screen angles, clockwise when a1 > a0), head at a1. */
function arcArrow(cx, cy, r, a0, a1, w = SW, head = 11) {
  const dir = Math.sign(a1 - a0), trim = (head * 0.55 / r) * 180 / Math.PI;
  const [x0, y0] = pol(cx, cy, r, a0), [x1, y1] = pol(cx, cy, r, a1 - dir * trim);
  const large = Math.abs(a1 - dir * trim - a0) > 180 ? 1 : 0;
  const t = [-Math.sin(a1 * Math.PI / 180) * dir, Math.cos(a1 * Math.PI / 180) * dir], nr = [Math.cos(a1 * Math.PI / 180), Math.sin(a1 * Math.PI / 180)];
  const [px, py] = pol(cx, cy, r, a1 - dir * trim * 0.6);
  const tip = [px + t[0] * head * 0.9, py + t[1] * head * 0.9], b1 = [px - t[0] * head * 0.35 + nr[0] * head, py - t[1] * head * 0.35 + nr[1] * head], b2 = [px - t[0] * head * 0.35 - nr[0] * head, py - t[1] * head * 0.35 - nr[1] * head];
  return s(`M${r1(x0)},${r1(y0)} A${r},${r} 0 ${large} ${dir > 0 ? 1 : 0} ${r1(x1)},${r1(y1)}`, w) + f(roundPoly([tip, b1, b2], 2));
}
/** A straight arrow from the nock (x1,y1) to the tip (x2,y2): shaft, filled head, two fletching strokes. */
function arrowGlyph(x1, y1, x2, y2, w = 5, head = 12) {
  const a = Math.atan2(y2 - y1, x2 - x1), c = Math.cos(a), sn = Math.sin(a), nx = -sn, ny = c;
  const bx = x2 - c * head, by = y2 - sn * head;
  const fl = 8;
  return s(`M${r1(x1)},${r1(y1)} L${r1(bx + c * 2)},${r1(by + sn * 2)}`, w) +
    f(roundPoly([[x2, y2], [bx + nx * head * 0.55, by + ny * head * 0.55], [bx + c * 3, by + sn * 3], [bx - nx * head * 0.55, by - ny * head * 0.55]], 1.5)) +
    s(`M${r1(x1 + c * 9)},${r1(y1 + sn * 9)} L${r1(x1 + c * 2 + nx * fl)},${r1(y1 + sn * 2 + ny * fl)} M${r1(x1 + c * 9)},${r1(y1 + sn * 9)} L${r1(x1 + c * 2 - nx * fl)},${r1(y1 + sn * 2 - ny * fl)}`, w * 0.8);
}

const G = {};
// ---------------------------------------------------------------- transport
G.play = () => f(roundPoly([[33, 21], [78, 48], [33, 75]], 7));
G.pause = () => f(rr(26, 22, 15, 52, 5)) + f(rr(55, 22, 15, 52, 5));
G.back = () => s('M74,48 H24', 8) + s('M44,27 L23,48 L44,69', 8);
G.next = () => s('M22,48 H72', 8) + s('M52,27 L73,48 L52,69', 8);
G.retry = () => arcArrow(48, 50, 26, -55, 235, 7, 11);
G.replay = () => arcArrow(48, 48, 30, 235, -55, 6.5, 10) + f(roundPoly([[42, 36], [62, 48], [42, 60]], 3));
G.home = () => s('M16,47 L48,19 L80,47') + s('M27,39 V75 Q27,79 31,79 H65 Q69,79 69,75 V39') + s('M41,79 V63 Q41,59 45,59 H51 Q55,59 55,63 V79', 6);
// ---------------------------------------------------------------- places and things
G.settings = () => s(gearPath(48, 48, 37, 28.5, 8, 0.52), 6) + s(circ(48, 48, 10), 6);
G.share = () => s('M48,16 V57') + s('M35,29 L48,16 L61,29') + s('M34,41 H30 Q24,41 24,47 V74 Q24,80 30,80 H66 Q72,80 72,74 V47 Q72,41 66,41 H62');
G.shop = () => s(rr(20, 36, 56, 44, 9), 6.5) + s('M36,45 V31 A12,12 0 0 1 60,31 V45', 6.5);
G.info = () => s(circ(48, 48, 35), 6) + f(circ(48, 30, 5)) + s('M48,44 V67', 8);
G.check = () => s('M23,50 L40,67 L73,31', 9);
G.cross = () => s('M29,29 L67,67 M67,29 L29,67', 9);
G.lock = () => s('M34,43 V33 A14,14 0 0 1 62,33 V43', 7) +
  f(rr(22, 41, 52, 40, 9) + ' M48,52 A6,6 0 0 1 51.3,63 L52.5,71 H43.5 L44.7,63 A6,6 0 0 1 48,52 Z', true);
G.music = () => s('M42,69 V28 L75,20 V61', 6) + s('M42,37 L75,29', 6) + ell(33, 70, 10, 8, -20) + ell(66, 62, 10, 8, -20);
G.sound = () => f(roundPoly([[16, 37], [31, 37], [50, 21], [50, 75], [31, 59], [16, 59]], 4)) + s('M62,35 Q71,48 62,61', 6) + s('M71,25 Q87,48 71,71', 6);
G.vibrate = () => s(rr(34, 16, 28, 64, 7), 6) + s('M47,70 H49', 5) + s('M22,32 L16,40 L22,48 L16,56 L22,64', 5) + s('M74,32 L80,40 L74,48 L80,56 L74,64', 5);
G.daily = () => s(rr(17, 24, 62, 54, 9), 6) + s('M17,40 H79', 6) + s('M34,16 V29 M62,16 V29', 6) + f(roundPoly(starPts(48, 60, 12, 5.2), 1.5));
G.trophy = () => s('M31,19 H65 V35 A17,17 0 0 1 31,35 Z', 6) + s('M31,26 H25 Q20,26 20,31 Q20,43 32,45', 5) + s('M65,26 H71 Q76,26 76,31 Q76,43 64,45', 5) +
  s('M48,53 V69', 6) + f(rr(33, 69, 30, 10, 4));
G.bow = () => rot(s('M36,12 Q76,48 36,84', 7) + s('M36,12 V84', 2.5, 0.9) + s('M18,48 H72', 5) + f(roundPoly([[87, 48], [70, 39], [74, 48], [70, 57]], 1.5)), -40);
G.outfit = () => s('M35,16 L18,25 L10,44 L23,50 L27,41 V79 Q27,83 31,83 H65 Q69,83 69,79 V41 L73,50 L86,44 L78,25 L61,16 C59,24 54,28 48,28 C42,28 37,24 35,16 Z', 6) + s('M27,60 H69', 5);
G.trail = () => s('M14,70 C34,70 52,48 82,30', 7) + s('M26,80 C46,80 62,64 82,54', 5, 0.7) + s('M14,54 C28,52 40,42 54,30', 4, 0.45);
G.ad = () => s(rr(15, 20, 66, 48, 9), 6) + f(roundPoly([[41, 33], [59, 44], [41, 55]], 3)) + s('M35,79 H61', 6);
G.quiver = () => arrowGlyph(16, 70, 62, 24, 5, 13) + arrowGlyph(30, 80, 76, 34, 5, 13);
G.timeline = () => s('M17,64 C33,64 33,32 48,32 C63,32 63,64 79,64', 6) + f(circ(17, 64, 9)) + f(circ(48, 32, 9)) + f(circ(79, 64, 9)) + s('M12,80 H84', 4, 0.5);
G.upgrade = () => s(circ(48, 48, 35), 6) + s('M48,65 V33', 7.5) + s('M34,46 L48,32 L62,46', 7.5);
G.crown = () => f(roundPoly([[16, 33], [33, 49], [48, 23], [63, 49], [80, 33], [72, 68], [24, 68]], 3)) + f(rr(24, 72, 48, 9, 3.5)) +
  f(circ(16, 29, 5)) + f(circ(48, 19, 5)) + f(circ(80, 29, 5));
// ---------------------------------------------------------------- contract types
G.type_assassination = () => rot(f(roundPoly([[48, 9], [56, 22], [55, 56], [41, 56], [40, 22]], 2.5)) + f(rr(29, 56, 38, 8, 4)) + f(rr(44, 64, 8, 15, 3)) + f(circ(48, 84, 5.5)), 45);
G.type_rescue = () => s(circ(33, 35, 14), 7) + s('M43,45 L77,79', 7) + s('M67,69 L75,61 M58,60 L65,53', 7);
G.type_ambush = () => s('M11,48 C24,26 72,26 85,48 C72,70 24,70 11,48 Z', 6) + f(circ(48, 48, 12));
G.type_siege = () => f('M26,82 V40 H22 V20 H33 V28 H43 V20 H53 V28 H63 V20 H74 V40 H70 V82 Z M42,82 V70 A6,6 0 0 1 54,70 V82 Z M45.5,46 H50.5 V57 H45.5 Z', true);
G.type_hunt = () => f('M48,51 C61,51 73,63 71,73 C69,82 58,80 48,80 C38,80 27,82 25,73 C23,63 35,51 48,51 Z') +
  ell(24, 46, 7.5, 10, -22) + ell(39, 30, 7.5, 10.5, -6) + ell(57, 30, 7.5, 10.5, 6) + ell(72, 46, 7.5, 10, 22);
G.type_sabotage = () => f(circ(42, 59, 25)) + `<g transform="rotate(45 58 34)">${f(rr(50, 26, 16, 14, 3))}</g>` + s('M62,29 Q67,17 78,17', 4.5) + f(roundPoly(starPts(82, 15, 10, 3.8, 4), 1));
G.type_boss = () => f('M48,13 C29,13 17,27 17,45 C17,55 22,62 30,66 V75 Q30,81 36,81 H60 Q66,81 66,75 V66 C74,62 79,55 79,45 C79,27 67,13 48,13 Z' +
  ' M27,47 a9,10 0 1 0 18,0 a9,10 0 1 0 -18,0 Z M51,47 a9,10 0 1 0 18,0 a9,10 0 1 0 -18,0 Z M48,56 L53,65 H43 Z' +
  ' M39,70 h4 v8 h-4 Z M46,70 h4 v8 h-4 Z M53,70 h4 v8 h-4 Z', true);

// ---------------------------------------------------------------- in colour (never tinted)
const GOLD = { hi: '#ffe08a', mid: '#f3c453', lo: '#e2a73b', rim: '#a8741d', stamp: '#b9831f' };
G.star = () => `<linearGradient id="sg" x1="0.2" y1="0" x2="0.8" y2="1"><stop offset="0" stop-color="${GOLD.hi}"/><stop offset="0.55" stop-color="${GOLD.mid}"/><stop offset="1" stop-color="${GOLD.lo}"/></linearGradient>` +
  `<path d="${roundPoly(starPts(48, 51, 42, 18.5), 4)}" fill="url(#sg)"/>`;
G.star_empty = () => `<path d="${roundPoly(starPts(48, 51, 40, 17.6), 4)}" fill="#000" fill-opacity="0.28" stroke="#fff" stroke-opacity="0.42" stroke-width="4" stroke-linejoin="round"/>`;
G.coin = () => {
  const R = 38, cx = 48, cy = 48;
  return `<linearGradient id="cg" x1="0.15" y1="0" x2="0.85" y2="1"><stop offset="0" stop-color="${GOLD.hi}"/><stop offset="0.5" stop-color="${GOLD.mid}"/><stop offset="1" stop-color="${GOLD.lo}"/></linearGradient>` +
    `<circle cx="${cx}" cy="${cy}" r="${R}" fill="url(#cg)" stroke="${GOLD.rim}" stroke-width="4"/>` +
    `<circle cx="${cx}" cy="${cy}" r="${R * 0.72}" fill="none" stroke="${GOLD.stamp}" stroke-opacity="0.55" stroke-width="3"/>` +
    `<path d="M${cx},${r1(cy - R * 0.5)} l${r1(R * 0.24)},${r1(R * 0.3)} h${r1(-R * 0.14)} v${r1(R * 0.4)} l${r1(R * 0.14)},${r1(R * 0.15)} v${r1(R * 0.14)} l${r1(-R * 0.24)},${r1(-R * 0.15)} l${r1(-R * 0.24)},${r1(R * 0.15)} v${r1(-R * 0.14)} l${r1(R * 0.14)},${r1(-R * 0.15)} v${r1(-R * 0.4)} h${r1(-R * 0.14)} Z" fill="${GOLD.stamp}" stroke="${GOLD.stamp}" stroke-width="1.5" stroke-linejoin="round"/>`;
};

/** Glyph names (without the icon_ prefix) the runtime tints; the rest of G keeps its own colours. */
const TINTED = Object.keys(G).filter(k => !['star', 'star_empty', 'coin'].includes(k));
module.exports = { G, TINTED };
