// Switch sprites (not catalogue props; fixed pixel sizes from docs/ART_PIPELINE.md). Era-neutral:
// iron, brass and timber with a red "shoot me" accent, so they read as targets in every era.
const K = require('./props_kit.cjs');
const { sprite, PAL, O, C, shade, mix, rect, circle, ellipse, line, poly, polyline, pathD, g, n,
  P, F, S, tube, tubes, ringTube, hl, hlLine, rivets, studs, timber, lashing } = K;
const RED = '#d03a2c';

module.exports = [
  // Lever housing. The arm's pivot (bottom centre of sw_lever_arm) sits on the brass boss at the centre.
  sprite('sw_lever_base', 80, 40, (c, W, H) => [
    pathD('M12,32 Q12,5 40,5 Q68,5 68,32 Z', P(PAL.iron)), pathD('M44,7 Q66,10 66,31 L52,31 Q56,16 44,7 Z', F(PAL.black, 0.3)),
    rect(34, 3, 12, 14, P(C.ironDark, 2.5), 3),
    circle(40, 20, 7.5, P(PAL.brass, 2.5)), circle(40, 20, 2.5, { fill: O }),
    hl('M18,26 Q19,12 32,9', 2.5, 0.3),
    rect(3, 28, W - 6, 9, P(PAL.woodDark), 3), rect(5, 33, W - 10, 3, F(PAL.black, 0.25)),
    studs([[11, 32.5], [W - 11, 32.5]], 2.4, PAL.metalLight),
  ]),

  // Lever arm, upright. Pivot at the bottom centre of the canvas.
  sprite('sw_lever_arm', 24, 90, (c, W, H) => [
    rect(8.5, 20, 7, 62, P(C.steel, 2.5), 2), rect(12.5, 22, 2.5, 58, F(PAL.black, 0.25)),
    rect(6.5, 26, 11, 6, P(PAL.brass, 2), 2),
    circle(12, 80, 7.5, P(PAL.iron, 2.5)), circle(12, 80, 2.6, F(PAL.brass)),
    circle(12, 12.5, 10, P(RED, 2.5)), pathD('M16,6 A10,10 0 0 1 16,19 A12,12 0 0 0 16,6 Z', F(PAL.black, 0.25)), ellipse(8.5, 8.5, 3.2, 2.2, { fill: '#fff', opacity: 0.7, transform: 'rotate(-40 8.5 8.5)' }),
  ]),

  // Button: a red dome in a riveted bezel, seen face-on.
  sprite('sw_button', 50, 50, (c, W, H) => [
    rect(3, 3, W - 6, H - 6, P(PAL.iron, 2.5), 9), rect(5, 31, W - 10, 14, F(PAL.black, 0.28), 7),
    studs([[9.5, 9.5], [W - 9.5, 9.5], [9.5, H - 9.5], [W - 9.5, H - 9.5]], 2, PAL.metalLight),
    circle(25, 25, 18, P(PAL.brass, 2.5)),
    circle(25, 25, 13.5, P(RED, 2.5)),
    pathD('M33,15 A13,13 0 0 1 17,35.5 A16,16 0 0 0 33,15 Z', F(PAL.black, 0.28)),
    ellipse(20.5, 19.5, 4.5, 3, { fill: '#fff', opacity: 0.75, transform: 'rotate(-40 20.5 19.5)' }),
  ]),

  // Pressure plate: sprung brass tread over an iron base.
  sprite('sw_plate', 160, 24, (c, W, H) => {
    const out = [];
    for (const x of [30, 80, 130]) out.push(polyline([[x - 8, 13], [x - 4, 16], [x, 13], [x + 4, 16], [x + 8, 13]], S(O, 2)));
    out.push(rect(3, 14, W - 6, 7.5, P(PAL.iron, 2.5), 2));
    out.push(rect(7, 3, W - 14, 10, P(PAL.brass, 2.5), 3), rect(9, 9, W - 18, 3, F(PAL.black, 0.25), 1), hlLine(13, 6, 70, 6, 2, 0.5));
    for (const x of [52, 80, 108]) out.push(polyline([[x - 6, 5.5], [x, 10.5], [x + 6, 5.5]], S(RED, 2.5)));
    out.push(studs([[13, 8], [W - 13, 8]], 1.8, PAL.metalLight));
    return out;
  }),

  // Gong on a stand.
  sprite('sw_gong', 110, 130, (c, W, H) => {
    const out = [], wood = '#8a3a2c', brass = PAL.brass, dark = shade(brass, -0.35);
    out.push(timber(c, 9, 14, 10, H - 17, wood), timber(c, W - 19, 14, 10, H - 17, wood));
    out.push(rect(3, H - 11, 24, 8, P(shade(wood, -0.2)), 2), rect(W - 27, H - 11, 24, 8, P(shade(wood, -0.2)), 2));
    out.push(pathD('M42,14 L40,42 M68,14 L70,42', S(O, 5)), pathD('M42,14 L40,42 M68,14 L70,42', S(PAL.rope, 2)));
    out.push(timber(c, 3, 5, W - 6, 11, wood), rect(3, 5, 9, 11, P(PAL.gold, 2.5), 2), rect(W - 12, 5, 9, 11, P(PAL.gold, 2.5), 2));
    const cx = 55, cy = 76, R = 35, clip = c.clip(circle(cx, cy, R));
    out.push(circle(cx, cy, R, F(brass)));
    out.push(g([circle(cx, cy, R, F(dark, 0.55)), circle(cx - 6, cy - 7, R - 1, F(brass))], { clipPath: clip }));
    out.push(circle(cx, cy, R - 6, S(dark, 2.5, 0.8)), circle(cx, cy, 19, S(dark, 2, 0.6)));
    out.push(circle(cx, cy, 10, P(shade(brass, 0.3), 2.5)), circle(cx - 3, cy - 3, 3, F('#fff', 0.6)));
    out.push(pathD(`M${cx - 26},${cy - 12} A28,28 0 0 1 ${cx - 8},${cy - 27}`, S('#fff', 3.5, 0.45)));
    out.push(circle(cx, cy, R, P('none')));
    return out;
  }),

  // Tripwire across a 0.3 x 2 m gap: a peg at the top and bottom with a taut cord and red rag tells.
  sprite('sw_tripwire', 30, 200, (c, W, H) => {
    const out = [];
    out.push(pathD('M15,24 L15,176', S(O, 4.5)), pathD('M15,24 L15,176', S(PAL.rope, 1.8)));
    for (const [y, f] of [[70, 1], [126, -1]]) out.push(poly([[15, y - 4], [15 + f * 11, y + 1], [15 + f * 5, y + 4], [15 + f * 10, y + 10], [15, y + 6]], P(RED, 2)));
    out.push(poly([[9, 3], [21, 3], [21, 20], [15, 28], [9, 20]], P(PAL.wood, 2.5)), rect(6, 3, 18, 6, P(PAL.woodDark, 2.5), 2));
    out.push(poly([[9, H - 3], [21, H - 3], [21, H - 20], [15, H - 28], [9, H - 20]], P(PAL.wood, 2.5)), rect(6, H - 9, 18, 6, P(PAL.woodDark, 2.5), 2));
    out.push(ringTube(15, 24, 4, 2, PAL.iron, 2), ringTube(15, H - 24, 4, 2, PAL.iron, 2));
    return out;
  }),
];
