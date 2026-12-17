// Brand pieces: logo (a typeset wordmark), app icon, splash arrow, time portal.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { OUTLINE, shade, mix, rect, circle, ellipse, line, pathD, g, svg, n, rng, linearGradient, radialGradient } = L;
const { T, P, oline, hi, flat, pts2d, starPts, tf } = K;

// ---------------------------------------------------------------- geometry helpers
const dedupe = pts => pts.filter((p, i) => !i || Math.hypot(p[0] - pts[i - 1][0], p[1] - pts[i - 1][1]) > 1e-6);
/** Closed outline of a stroke of varying width along a sampled centreline. wf(t) = full width at t in 0..1 (by arc length). */
function ribbon(pts, wf) {
  pts = dedupe(pts);
  const N = pts.length, len = [0];
  for (let i = 1; i < N; i++) len.push(len[i - 1] + Math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]));
  const Lr = [], Rr = [];
  for (let i = 0; i < N; i++) {
    const a = pts[Math.max(0, i - 1)], b = pts[Math.min(N - 1, i + 1)], dx = b[0] - a[0], dy = b[1] - a[1], d = Math.hypot(dx, dy) || 1;
    const w = wf(len[i] / len[N - 1]) / 2, nx = -dy / d, ny = dx / d;
    Lr.push([pts[i][0] + nx * w, pts[i][1] + ny * w]); Rr.push([pts[i][0] - nx * w, pts[i][1] - ny * w]);
  }
  return pts2d(Lr.concat(Rr.reverse()));
}

// ---------------------------------------------------------------- a big, properly drawn arrow (splash)
/** Arrow pointing +x with its tip at (0,0); length len. Returns svg in local space. */
function bigArrow(len, { shaftW = 9, sw = 4, fletch = T.wax, head = T.steelLight, scale = 1 } = {}) {
  const out = [], s = scale, hl = 54 * s, hw = 21 * s, fl = 76 * s, fw = 24 * s, x0 = -len;
  out.push(oline(`M${n(x0 + 6 * s)},0 H${n(-hl * 0.75)}`, T.wood, shaftW, sw, { strokeLinecap: 'butt' }));
  out.push(pathD(`M${n(x0 + 10 * s)},${n(-shaftW * 0.18)} H${n(-hl)}`, { stroke: '#fff', strokeWidth: shaftW * 0.22, opacity: 0.35, fill: 'none' }));
  // fletching: two vanes, the far one darker; a cut notch at the back
  const vane = dir => `M${n(x0 + fl)},0 L${n(x0 + fl * 0.78)},${n(dir * fw)} L${n(x0 + 2 * s)},${n(dir * fw)} L${n(x0 + 14 * s)},${n(dir * fw * 0.5)} L${n(x0 + 4 * s)},0 Z`;
  out.push(pathD(vane(1), P(shade(fletch, -0.22), sw)), pathD(vane(-1), P(fletch, sw)));
  for (const f of [0.3, 0.5, 0.7]) out.push(pathD(`M${n(x0 + fl * f)},${n(-fw + 2 * s)} L${n(x0 + fl * (f + 0.16))},${n(-3 * s)}`, { stroke: shade(fletch, -0.3), strokeWidth: 2 * s + 0.5, strokeLinecap: 'round', fill: 'none' }));
  out.push(pathD(`M${n(x0 + 8 * s)},${n(-fw + 4 * s)} H${n(x0 + fl * 0.6)}`, { stroke: '#fff', strokeWidth: 2.5 * s, strokeLinecap: 'round', opacity: 0.35, fill: 'none' }));
  out.push(line(x0 + 4 * s, 0, x0 + fl, 0, { strokeWidth: sw * 0.75 }));
  // nock and bindings
  out.push(rect(x0 - 2 * s, -shaftW / 2 - 1, 8 * s, shaftW + 2, P(T.gold, sw * 0.75), 2));
  out.push(rect(x0 + fl + 2 * s, -shaftW / 2 - 1.5, 9 * s, shaftW + 3, P(T.gold, sw * 0.75), 2), rect(-hl * 0.92, -shaftW / 2 - 2, 12 * s, shaftW + 4, P(T.gold, sw * 0.75), 2));
  // broadhead
  out.push(pathD(`M0,0 L${n(-hl)},${n(-hw)} L${n(-hl * 0.74)},0 L${n(-hl)},${n(hw)} Z`, P(head, sw)));
  out.push(flat(`M${n(-6 * s)},0 L${n(-hl + 3 * s)},${n(hw - 3 * s)} L${n(-hl * 0.74 + 2 * s)},0 Z`, T.steelDark, 0.65));
  out.push(pathD(`M${n(-hl + 8 * s)},${n(-hw + 7 * s)} L${n(-16 * s)},${n(-3.500 * s)}`, { stroke: '#fff', strokeWidth: 3 * s, strokeLinecap: 'round', opacity: 0.85, fill: 'none' }));
  return out.join('');
}

// ---------------------------------------------------------------- logo, 1024×512
// A typeset wordmark in the interface's own face (Alegreya Sans, embedded so the render never depends
// on installed fonts): ARROW over DYNAMICS, both set to one measure, a gold arrow in flight between
// them, and HOOD BEHAVIOUR in tracked small capitals between hairlines. Flat colour, no outline, and a
// soft shadow so it holds over any era's sky.
const FONTS = path.join(path.dirname(L.ROOT), 'Fonts');
const fontFace = (family, file) => `@font-face{font-family:'${family}';src:url(data:font/ttf;base64,${fs.readFileSync(path.join(FONTS, file)).toString('base64')})}`;
function logo() {
  const W = 1024, cx = W / 2, measure = 840, x0 = cx - measure / 2, x1 = cx + measure / 2;
  const defs = [
    `<style>${fontFace('AD', 'AlegreyaSans-ExtraBold.ttf')}${fontFace('ADM', 'AlegreyaSans-Medium.ttf')}</style>`,
    linearGradient('ink', [[0, '#fffaf0'], [1, '#eadcc2']]),
    linearGradient('gold', [[0, '#ffdf8a'], [1, '#e2a63c']]),
    `<linearGradient id="streak" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#f3c453" stop-opacity="0"/><stop offset="0.55" stop-color="#f3c453" stop-opacity="0.85"/><stop offset="1" stop-color="#f3c453"/></linearGradient>`,
    `<filter id="shadow" x="-10%" y="-20%" width="120%" height="140%"><feDropShadow dx="0" dy="6" stdDeviation="9" flood-color="#05080f" flood-opacity="0.5"/></filter>`,
  ];
  const word = (text, size, y) => `<text x="${x0}" y="${y}" font-family="AD" font-size="${size}" textLength="${measure}" lengthAdjust="spacing" fill="url(#ink)">${text}</text>`;
  // The arrow: a fading streak, a slim shaft, a clean leaf head and two swept vanes, rising a few degrees.
  const ay = 236, ang = -3.2, len = measure + 40, ax0 = x0 - 20;
  const arrow = `<g transform="rotate(${ang} ${cx} ${ay})">` +
    `<rect x="${ax0}" y="${ay - 3}" width="${len - 46}" height="6" rx="3" fill="url(#streak)"/>` +
    `<path d="M${ax0 + len},${ay} L${ax0 + len - 54},${ay - 17} Q${ax0 + len - 44},${ay} ${ax0 + len - 54},${ay + 17} Z" fill="url(#gold)"/>` +
    `<path d="M${ax0 + 150},${ay} L${ax0 + 108},${ay - 20} H${ax0 + 84} L${ax0 + 112},${ay} Z M${ax0 + 150},${ay} L${ax0 + 108},${ay + 20} H${ax0 + 84} L${ax0 + 112},${ay} Z" fill="#f3c453" fill-opacity="0.9"/>` +
    '</g>';
  const sub = 'HOOD BEHAVIOUR', subY = 446, rule = 118;
  const body = `<g filter="url(#shadow)">${word('ARROW', 226, 204)}${word('DYNAMICS', 160, 394)}${arrow}` +
    `<text x="${cx}" y="${subY}" font-family="ADM" font-size="38" letter-spacing="9" text-anchor="middle" fill="#f3c453">${sub}</text>` +
    `<rect x="${x0}" y="${subY - 14}" width="${rule}" height="3" rx="1.5" fill="#f3c453" fill-opacity="0.7"/><rect x="${x1 - rule}" y="${subY - 14}" width="${rule}" height="3" rx="1.5" fill="#f3c453" fill-opacity="0.7"/></g>`;
  return svg(W, 512, body, defs.join(''));
}

// ---------------------------------------------------------------- splash arrow, 512×128
function splashArrow() {
  return svg(512, 128, tf(bigArrow(488, { shaftW: 12, sw: 4, scale: 1.55 }), 'translate(502 64)'));
}

// ---------------------------------------------------------------- app icon, 1024×1024, opaque
function appIcon() {
  const out = [], OW = 15, r = rng('appicon');
  const defs = [
    linearGradient('bg', [[0, '#0c1638'], [0.42, '#22408a'], [0.72, '#c4703a'], [1, '#f7b84a']]),
    radialGradient('sun', [[0, '#fff3c4', 1], [0.45, '#ffd070', 0.9], [0.8, '#f79a3c', 0.35], [1, '#f79a3c', 0]]),
    radialGradient('vig', [[0.6, '#000', 0], [1, '#050818', 0.45]]),
  ].join('');
  out.push(rect(0, 0, 1024, 1024, { fill: 'url(#bg)' }));
  out.push(circle(512, 560, 470, { fill: 'url(#sun)' }));
  // clock ticks round the glow: this bow bends time
  for (let i = 0; i < 12; i++) { const a = i * 30 * Math.PI / 180, r0 = i % 3 ? 418 : 400, r1 = 446; out.push(line(512 + Math.cos(a) * r0, 560 + Math.sin(a) * r0, 512 + Math.cos(a) * r1, 560 + Math.sin(a) * r1, { stroke: '#fff3c4', strokeWidth: i % 3 ? 9 : 14, opacity: 0.55 })); }
  out.push(rect(0, 0, 1024, 1024, { fill: 'url(#vig)' }));

  // the arrow's orbit: a tilted ellipse, far half behind the hood, near half in front
  const C = [512, 590], RX = 352, RY = 140, TILT = -16 * Math.PI / 180;
  const orb = a => { const x = Math.cos(a) * RX, y = Math.sin(a) * RY; return [C[0] + x * Math.cos(TILT) - y * Math.sin(TILT), C[1] + x * Math.sin(TILT) + y * Math.cos(TILT)]; };
  const seg = (a0, a1, k = 60) => Array.from({ length: k + 1 }, (_, i) => orb((a0 + (a1 - a0) * i / k) * Math.PI / 180));
  // parameter runs clockwise on screen: starts top-right behind the hood (-25°), goes over the back to the left (-180°), round the front (-360° = right).
  const A0 = -62, A1 = -326, wAt = a => 4 + 40 * Math.pow((a - A0) / (A1 - A0), 1.15);
  const part = (a0, a1) => ribbon(seg(a0, a1), t => wAt(a0 + (a1 - a0) * t));
  const back = part(A0, -180), front = part(-180, A1);
  const trailPaint = d => pathD(d, { fill: OUTLINE, stroke: OUTLINE, strokeWidth: OW * 1.5, strokeLinejoin: 'round' }) + pathD(d, { fill: '#ffe9a8' });
  out.push(trailPaint(back));

  // shoulders and hood
  const cloak = 'M352,690 C250,720 150,800 96,1040 L928,1040 C874,800 774,720 672,690 Z';
  out.push(pathD(cloak, P('#6b4326', OW)));
  out.push(flat('M620,700 C760,740 850,840 890,1040 L700,1040 C690,900 670,800 620,700 Z', '#4a2c18', 0.6));
  out.push(pathD('M330,760 C400,820 470,850 512,850 C554,850 624,820 694,760', { fill: 'none', stroke: '#4a2c18', strokeWidth: 12, strokeLinecap: 'round' }));
  const hood = 'M548,128 C590,96 640,104 664,120 C628,128 610,150 606,168 C700,230 762,350 764,480 C766,590 724,660 676,712 C620,760 404,760 348,712 C300,660 258,590 260,480 C262,330 372,170 548,128 Z';
  out.push(pathD(hood, P(L.PAL.leather, OW)));
  out.push(flat('M606,168 C700,230 762,350 764,480 C766,590 724,660 676,712 C650,734 600,746 560,750 C650,660 690,560 680,440 C672,330 640,240 606,168 Z', '#55351d', 0.65));
  out.push(pathD('M330,420 C340,330 400,240 480,190', { fill: 'none', stroke: '#a5713f', strokeWidth: 16, strokeLinecap: 'round', opacity: 0.9 }));
  // the opening: rolled rim, then the dark
  const rim = 'M514,262 C410,268 340,370 344,490 C348,610 426,704 514,708 C602,704 680,610 684,490 C688,370 618,268 514,262 Z';
  const face = 'M514,300 C434,306 380,390 383,490 C386,594 446,672 514,676 C582,672 642,594 645,490 C648,390 594,306 514,300 Z';
  out.push(pathD(rim, P('#8f5d36', OW * 0.8)));
  // A man in a hood, not a pair of lamps in a sack: the hood shadows the upper face, the jaw is lit.
  out.push(`<clipPath id="fc"><path d="${face}"/></clipPath>`);
  const skin = '#c98d64', fo = [];
  fo.push(rect(360, 280, 310, 420, { fill: skin }));
  fo.push(flat('M560,470 C600,520 620,600 600,690 L680,690 L680,440 Z', '#8a5a3c', 0.55));                                   // shade, right of face
  fo.push(flat('M400,548 C420,640 470,680 514,682 C558,680 608,640 628,548 C600,590 560,612 514,612 C468,612 428,590 400,548 Z', '#7a5038', 0.85));   // stubble band
  for (let i = 0; i < 34; i++) { const a = r.range(0.1, Math.PI - 0.1), rr = r.range(0.8, 1.02); fo.push(circle(514 + Math.cos(a) * 98 * rr, 560 + Math.sin(a) * 96 * rr, 3.4, { fill: '#3a2618', opacity: 0.85 })); }
  fo.push(pathD('M476,596 Q514,588 552,598', { fill: 'none', stroke: '#3a2618', strokeWidth: 9, strokeLinecap: 'round' }));   // a dry, flat mouth
  fo.push(pathD('M500,520 Q498,548 510,554 Q524,558 532,548', { fill: 'none', stroke: '#7a4e34', strokeWidth: 8, strokeLinecap: 'round' }));   // nose
  // the hood's shadow: everything above the cheekbones
  fo.push(pathD('M360,280 H670 V496 Q514,548 360,496 Z', { fill: '#1d1410' }));
  fo.push(flat('M360,496 Q514,548 670,496 V528 Q514,584 360,528 Z', '#1d1410', 0.38));
  out.push(g(fo, { 'clip-path': 'url(#fc)' }), pathD(face, { fill: 'none', stroke: OUTLINE, strokeWidth: OW * 0.6 }));
  // two eye glints in the dark, with a brow cut for attitude
  for (const sx of [-1, 1]) {
    const ex = 514 + sx * 58, ey = 452;
    out.push(ellipse(ex, ey, 21, 12, { fill: '#fffbe8', transform: `rotate(${-sx * 14} ${ex} ${ey})` }));
    out.push(pathD(`M${ex - sx * 30},${ey - 4} L${ex + sx * 26},${ey - 24}`, { stroke: '#1d1410', strokeWidth: 14, strokeLinecap: 'round', fill: 'none' }));
  }
  // clasp
  out.push(pathD(pts2d(starPts(512, 792, 46, 30, 4)), P(T.gold, OW * 0.7)), circle(512, 792, 12, { fill: T.wax, stroke: OUTLINE, strokeWidth: 6 }));

  // near half of the orbit, then the arrowhead leading it
  out.push(trailPaint(front));
  const tipA = A1 * Math.PI / 180, [hx, hy] = orb(tipA), [h2x, h2y] = orb(tipA + 0.02), ang = Math.atan2(hy - h2y, hx - h2x) * 180 / Math.PI;
  // a proper broadhead on a short length of shaft, riding the front of the trail (not a cursor)
  const sc = 2.5, hl = 54 * sc, hw = 21 * sc, shaft = 24;
  const ah = [];
  ah.push(pathD(`M${-shaft - hl * 0.6},0 H${-hl * 0.7}`, { stroke: OUTLINE, strokeWidth: 30, strokeLinecap: 'round', fill: 'none' }));
  ah.push(pathD(`M${-shaft - hl * 0.6},0 H${-hl * 0.7}`, { stroke: T.wood, strokeWidth: 16, strokeLinecap: 'round', fill: 'none' }));
  ah.push(pathD(`M${-shaft - hl * 0.6},-3 H${-hl * 0.8}`, { stroke: '#fff', strokeWidth: 4, strokeLinecap: 'round', opacity: 0.35, fill: 'none' }));
  ah.push(rect(-hl * 0.98, -14, 28, 28, P(T.gold, OW * 0.6), 5));
  ah.push(pathD(`M0,0 L${-hl},${-hw} L${-hl * 0.74},0 L${-hl},${hw} Z`, P(T.steelLight, OW * 0.8)));
  ah.push(flat(`M${-12},0 L${-hl + 8},${hw - 8} L${-hl * 0.74 + 4},0 Z`, T.steelDark, 0.65));
  ah.push(pathD(`M${-hl + 20},${-hw + 16} L${-34},${-7}`, { stroke: '#fff', strokeWidth: 10, strokeLinecap: 'round', opacity: 0.9, fill: 'none' }));
  const ar = ang * Math.PI / 180, lead = hl * 0.55;
  out.push(tf(ah.join(''), `translate(${n(hx + Math.cos(ar) * lead)} ${n(hy + Math.sin(ar) * lead)}) rotate(${n(ang)})`));
  return svg(1024, 1024, out, defs);
}

// ---------------------------------------------------------------- time portal, 512×512
function portal(size = 512, seed = 'portal', { ticks = true } = {}) {
  const r = rng(seed), c = size / 2, k = size / 512, out = [];
  const defs = [
    radialGradient('pg', [[0, '#bfe9ff', 0], [0.3, '#8fd4ff', 0.04], [0.56, '#6fc0ff', 0.3], [0.72, '#bfeaff', 0.75], [0.8, '#e8f8ff', 0.6], [0.9, '#4f9cf0', 0.28], [1, '#2a60d0', 0]]),
    `<filter id="pb" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="${n(2.2 * k)}"/></filter>`,
    `<filter id="ps" x="-20%" y="-20%" width="140%" height="140%"><feGaussianBlur stdDeviation="${n(0.7 * k)}"/></filter>`,
  ].join('');
  out.push(circle(c, c, 252 * k, { fill: 'url(#pg)' }));
  // swirl: spiral wisps, each a tapered ribbon winding inwards
  const wisp = (a0, sweep, r0, r1, w, col, op, blur) => {
    const pts = Array.from({ length: 41 }, (_, i) => { const t = i / 40, a = (a0 + sweep * t) * Math.PI / 180, rr = (r0 + (r1 - r0) * t * t) * k; return [c + Math.cos(a) * rr, c + Math.sin(a) * rr]; });
    return pathD(ribbon(pts, t => w * k * Math.sin(Math.PI * Math.pow(t, 0.7)) + 0.3), { fill: col, opacity: op, filter: blur ? `url(#${blur})` : undefined });
  };
  const cols = ['#ffffff', '#d8f3ff', '#9fdcff', '#6fb8ff', '#4f8cf0'];
  for (let i = 0; i < 26; i++) out.push(wisp(r.range(0, 360), r.range(70, 170), r.range(178, 238), r.range(120, 196), r.range(8, 22), r.pick(cols), r.range(0.25, 0.6), 'pb'));
  for (let i = 0; i < 22; i++) out.push(wisp(r.range(0, 360), r.range(50, 130), r.range(176, 232), r.range(150, 205), r.range(3, 8), r.pick(cols.slice(0, 3)), r.range(0.6, 0.95), 'ps'));
  if (ticks) {
    // clock face: a dial hairline and sixty ticks, bold on the hours
    out.push(circle(c, c, 213 * k, { fill: 'none', stroke: '#fff', strokeWidth: 2 * k, opacity: 0.55 }));
    for (let i = 0; i < 60; i++) { const a = i * 6 * Math.PI / 180, big = i % 5 === 0, r0 = (big ? 190 : 203) * k, r1 = 213 * k; out.push(line(c + Math.cos(a) * r0, c + Math.sin(a) * r0, c + Math.cos(a) * r1, c + Math.sin(a) * r1, { stroke: '#fff', strokeWidth: (big ? 6 : 2.2) * k, opacity: big ? 0.95 : 0.6 })); }
  }
  for (let i = 0; i < 9; i++) { const a = r.range(0, Math.PI * 2), rr = r.range(150, 240) * k; out.push(pathD(pts2d(starPts(c + Math.cos(a) * rr, c + Math.sin(a) * rr, r.range(5, 12) * k, 1.6 * k, 4)), { fill: '#fff', opacity: r.range(0.7, 1) })); }
  return svg(size, size, out, defs);
}

// ---------------------------------------------------------------- the Royal Warrant's wax seal, 256×256
/**
 * A pressed blob of crimson wax: an uneven rim, a stamped disc ringed with beads, and the Crown in
 * gold leaf. Drawn flat-and-soft like the menus (no house outline), never tinted. It stands for the
 * Royal Warrant wherever the warrant is offered or held; the copy already says "Seal it".
 */
function waxSeal() {
  const C = 128, r = rng('royal-wax'), ph = [r.range(0, 6.3), r.range(0, 6.3), r.range(0, 6.3)];
  const rim = [];
  for (let i = 0; i < 200; i++) {
    const a = i / 200 * Math.PI * 2, rad = 106 + 4.2 * Math.sin(5 * a + ph[0]) + 2.6 * Math.sin(9 * a + ph[1]) + 1.3 * Math.sin(19 * a + ph[2]);
    rim.push(`${n(C + Math.cos(a) * rad)},${n(C - 2 + Math.sin(a) * rad)}`);
  }
  const defs = [
    radialGradient('wax', [[0, '#d9503f'], [0.5, '#b42b22'], [1, '#7e1813']], 0.4, 0.34, 0.75),
    radialGradient('stamp', [[0, '#a8271f'], [1, '#8c1c16']], 0.42, 0.38, 0.7),
    linearGradient('leaf', [[0, '#ffe39a'], [0.55, '#efc463'], [1, '#c98f2e']]),
    `<filter id="drop" x="-10%" y="-10%" width="120%" height="125%"><feDropShadow dx="0" dy="3" stdDeviation="3" flood-color="#05080f" flood-opacity="0.45"/></filter>`,
  ];
  const out = [];
  out.push(pathD(`M${rim.join(' L')} Z`, { fill: 'url(#wax)', filter: 'url(#drop)' }));
  // light on the raised wax, shadow in the dip round the stamp
  out.push(pathD(`M${C - 90},${C - 40} A98,98 0 0 1 ${C - 38},${C - 92}`, { fill: 'none', stroke: '#ffffff', strokeWidth: 6, strokeLinecap: 'round', opacity: 0.2 }));
  out.push(circle(C, C - 2, 79, { fill: 'url(#stamp)' }));
  out.push(pathD(`M${C - 76},${C - 14} A78,78 0 0 1 ${C + 14},${C - 78}`, { fill: 'none', stroke: '#4d0b08', strokeWidth: 5, strokeLinecap: 'round', opacity: 0.5 }));
  out.push(pathD(`M${C + 76},${C + 10} A78,78 0 0 1 ${C - 10},${C + 74}`, { fill: 'none', stroke: '#f08a75', strokeWidth: 3.5, strokeLinecap: 'round', opacity: 0.45 }));
  // beaded border of the stamp
  for (let i = 0; i < 36; i++) {
    const a = i / 36 * Math.PI * 2;
    out.push(circle(C + Math.cos(a) * 68, C - 2 + Math.sin(a) * 68, 2.3, { fill: '#d4503f', opacity: 0.75 }));
  }
  // the Crown, struck in gold leaf with a pressed shadow beneath
  const G = require('./ui_glyphs.cjs').G;
  const crown = fill => G.crown().replace(/fill="#fff"/g, `fill="${fill}"`);
  const place = (dx, dy) => `translate(${n(C - 48 * 1.12 + dx)} ${n(C - 2 - 50 * 1.12 + dy)}) scale(1.12)`;
  out.push(g(crown('#4d0b08'), { transform: place(1.5, 3), opacity: 0.55 }));
  out.push(g(crown('url(#leaf)'), { transform: place(0, 0) }));
  return svg(256, 256, out, defs.join(''));
}

// ---------------------------------------------------------------- divider, 720×48 (360×24 at runtime)
/**
 * The logo's arrow in miniature, for setting under a heading: a streak that fades in from the tail, a
 * slim shaft, two swept vanes and a leaf head. White, tinted at runtime (gold, as a rule).
 */
function ruleArrow() {
  const W = 720, y = 24, x0 = 24, x1 = W - 24;
  const defs = `<linearGradient id="streak" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fff" stop-opacity="0"/><stop offset="0.5" stop-color="#fff" stop-opacity="0.85"/><stop offset="1" stop-color="#fff"/></linearGradient>`;
  const body = [
    `<rect x="${x0}" y="${y - 1.75}" width="${x1 - x0 - 24}" height="3.5" rx="1.75" fill="url(#streak)"/>`,
    `<path d="M${x1},${y} L${x1 - 34},${y - 12} Q${x1 - 27},${y} ${x1 - 34},${y + 12} Z" fill="#fff"/>`,
    `<path d="M${x0 + 100},${y} L${x0 + 72},${y - 13} H${x0 + 56} L${x0 + 75},${y} Z M${x0 + 100},${y} L${x0 + 72},${y + 13} H${x0 + 56} L${x0 + 75},${y} Z" fill="#fff" fill-opacity="0.85"/>`,
  ];
  return svg(W, 48, body, defs);
}

const BRAND = {
  seal: { svg: waxSeal, size: [256, 256] },
  rule_arrow: { svg: ruleArrow, size: [720, 48] },
  logo: { svg: logo, size: [1024, 512] },
  icon: { svg: appIcon, size: [1024, 1024] },
  splash_arrow: { svg: splashArrow, size: [512, 128] },
  portal: { svg: () => portal(512, 'portal'), size: [512, 512] },
};
module.exports = { BRAND, portal, ribbon, dedupe, bigArrow };
