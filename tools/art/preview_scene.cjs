// Scene preview: composites one frame of a mission from its exported data and the game's real art,
// following the runtime's camera framing, sky, parallax, terrain tiling, sort order, character rig
// and HUD. A faithful mock-up for reviewing levels and making store art; NOT an engine screenshot.
//
//   tools/level.sh all export <jsonDir>
//   node tools/art/preview_scene.cjs <mission.json> <out.png> [--mode aim|flight] [--cx X] [--cy Y]
//        [--arrow X,Y,DEG] [--aim DEG] [--draw 0..1] [--no-hud] [--title]
//        [--pull X,Y]          aim mode: the touch indicator, with the finger first down at screen X,Y
//        [--steer X,Y,DX,DY]   flight mode: the steering stick, held at X,Y and pushed by DX,DY px
//        [--cinema bars|chapter|cast|boss|verdict|failed] [--kicker S] [--caption S] [--line S] [--tilt DEG] [--low]
//                              a directed moment (Director + Hud): letterbox bars, the title card of
//                              that kind, gauges hidden, vignette closed in, camera tilted by DEG
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const { humanoid, quadruped, HUM } = require('./preview_actors.cjs');

const ART = L.ROOT;
const W = 1920, H = 1080, PPM = 60; // camera orthographic size 9 → 18 m tall at 1080 px
const args = process.argv.slice(2);
const opt = (k, d) => { const i = args.indexOf('--' + k); return i >= 0 ? args[i + 1] : d; };
const flag = k => args.includes('--' + k);

const doc = JSON.parse(fs.readFileSync(args[0], 'utf8'));
const m = doc.mission, era = doc.era;
const mode = opt('mode', 'aim');
const cinema = opt('cinema');

// ------------------------------------------------------------------ images
const cache = new Map(); const defs = [];
function img(rel) {
  if (cache.has(rel)) return cache.get(rel);
  const file = path.join(ART, rel + '.png');
  const id = 'i' + cache.size;
  const ok = fs.existsSync(file);
  const size = ok ? pngSize(file) : [64, 64];
  if (ok) defs.push(`<image id="${id}" width="${size[0]}" height="${size[1]}" href="data:image/png;base64,${fs.readFileSync(file).toString('base64')}"/>`);
  const r = { id, w: size[0], h: size[1], ok };
  cache.set(rel, r); return r;
}
function pngSize(f) { const b = fs.readFileSync(f); return [b.readUInt32BE(16), b.readUInt32BE(20)]; }
const hex = (h, a = 1) => { const [r, g, b] = L.hexToRgb('#' + h.replace('#', '')); return `rgba(${r},${g},${b},${a})`; };
const lerpHex = (a, b, t) => L.mix('#' + a.replace('#', ''), '#' + b.replace('#', ''), t);

// ------------------------------------------------------------------ camera (MissionSession framing)
const archer = m.archer;
let aim = parseFloat(opt('aim', 28)), draw = parseFloat(opt('draw', 0.6));
let arrowAt = null;
if (opt('arrow')) { const [x, y, d] = opt('arrow').split(',').map(Number); arrowAt = { x, y, d }; }
let size = opt('size') ? parseFloat(opt('size')) : 9 + (mode === 'aim' ? draw * 2.2 : 1.5);
const scale = 9 / size; // zoom out a touch while drawing/flying
const ppm = PPM * scale;
const hw = W / 2 / ppm, hh = H / 2 / ppm;
let cx, cy;
if (mode === 'flight' && arrowAt) { const v = [Math.cos(arrowAt.d * Math.PI / 180), Math.sin(arrowAt.d * Math.PI / 180)]; cx = arrowAt.x + v[0] * 6; cy = arrowAt.y + v[1] * 3; }
else { cx = archer.x + hw * 0.55 + Math.cos(aim * Math.PI / 180) * (2 + draw * 5); cy = archer.y + 3.2 + Math.sin(aim * Math.PI / 180) * (2 + draw * 5); }
if (opt('cx')) cx = parseFloat(opt('cx'));
if (opt('cy')) cy = parseFloat(opt('cy'));
// CameraRig.Clamp
cx = Math.min(Math.max(cx, -3 + hw), m.size.x + 3 - hw);
cy = Math.min(Math.max(cy, -1.5 + hh), m.size.y + 14 - hh);
const camL = cx - hw, camT = cy + hh;
const X = x => (x - camL) * ppm, Y = y => (camT - y) * ppm, S = v => v * ppm;

// ------------------------------------------------------------------ time of day (Scenery.Build)
let top = era.skyTop, mid = era.skyMid, low = era.skyLow, layerTint = 'ffffff', overlay = null, sunY = 0.72, sunCol = 'fff5cc', glow = 1;
const L2 = (a, b, t) => lerpHex(a, b, t).replace('#', '');
switch (doc.time) {
  case 'Dawn': top = L2(top, '594d8c', .5); mid = L2(mid, 'ffb399', .5); low = L2(low, 'ffd999', .5); layerTint = 'e6d1e6'; overlay = ['ff9980', .08]; sunY = .3; sunCol = 'ffcc99'; glow = 1.3; break;
  case 'Dusk': top = L2(top, '332466', .65); mid = L2(mid, 'f2734d', .6); low = L2(low, 'ffb84d', .6); layerTint = 'b899b3'; overlay = ['591f4d', .2]; sunY = .22; sunCol = 'ff8c4d'; glow = 1.8; break;
  case 'Night': top = L2(top, '05081a', .85); mid = L2(mid, '121a40', .8); low = L2(low, '293366', .75); layerTint = '66739e'; overlay = ['0a0f33', .4]; sunY = .78; sunCol = 'd9e6ff'; glow = 2.6; break;
  case 'Interior': top = L2(top, '0d0a0d', .8); mid = L2(mid, '1a1414', .75); low = L2(low, '2e211a', .7); layerTint = '4d474d'; overlay = ['140d05', .3]; sunY = -1; glow = 2.4; break;
}
if (['Rain', 'Fog', 'Ash'].includes(doc.weather)) { top = L2(top, '595e66', .45); mid = L2(mid, '80858c', .45); layerTint = L2(layerTint, '999ea8', .4); sunY = -1; }
const tintMatrix = (h, k = 1) => { const [r, g, b] = L.hexToRgb('#' + h); return `${r / 255 * k} 0 0 0 0  0 ${g / 255 * k} 0 0 0  0 0 ${b / 255 * k} 0 0  0 0 0 1 0`; };

const out = [];
const filters = [`<filter id="far"><feColorMatrix type="matrix" values="0.62 0 0 0 0  0 0.6 0 0 0  0 0 0.64 0 0  0 0 0 1 0"/></filter>`];
let fid = 0;
const tintFilter = (h, k = 1) => { const id = 'tf' + (fid++); filters.push(`<filter id="${id}" color-interpolation-filters="sRGB"><feColorMatrix type="matrix" values="${tintMatrix(h, k)}"/></filter>`); return id; };

// Sky.
filters.push(L.linearGradient('sky', [[0, '#' + top], [0.5, '#' + mid], [1, '#' + low]]));
out.push(`<rect width="${W}" height="${H}" fill="url(#sky)"/>`);
if (sunY > 0) {
  filters.push(L.radialGradient('sun', [[0, '#' + sunCol, 0.95], [0.18, '#' + sunCol, 0.8], [0.22, '#' + sunCol, 0.35], [1, '#' + sunCol, 0]]));
  out.push(`<circle cx="${W * 0.72}" cy="${H * (1 - sunY) * 0.9}" r="${S(3.4) * 1.28}" fill="url(#sun)"/>`);
}
// Clouds.
if (doc.time !== 'Interior') {
  const r = L.rng(m.id);
  for (let i = 0; i < (doc.weather === 'Clear' ? 4 : 7); i++) {
    const c = img('Fx/cloud_' + (1 + i % 2)), s = r.range(1.2, 2.6);
    const wx = r.range(-20, m.size.x + 20), wy = r.range(m.size.y * 0.45, m.size.y * 0.95);
    const px = X(cx + (wx - cx) * 0.3), py = Y(cy + (wy - cy) * 0.3) - H * 0.15;
    out.push(`<use href="#${c.id}" transform="translate(${px - S(c.w / 100 * s) / 2} ${py}) scale(${S(s / 100)})" opacity="${doc.time === 'Night' ? 0.35 : 0.75}"${doc.time === 'Night' ? ` filter="url(#${tintFilter('4d5780')})"` : ''}/>`);
  }
}
// Parallax silhouettes (Scenery: heights 30/24/16 m, factors .93/.82/.62).
['far', 'mid', 'near'].forEach((n, i) => {
  const im = img(`Backgrounds/${era.id}_${n}`); if (!im.ok) return;
  const p = [0.93, 0.82, 0.62][i], hgt = [30, 24, 16][i];
  const sc = hgt / (im.h / 100), tileW = im.w / 100 * sc;
  const lx = cx * p + m.size.x * 0.5 * (1 - p), by = -2 + (cy - 9) * p * 0.85;
  const camAt = cx; // the layer's own world position is offset from the camera by parallax
  const worldX = camAt + (lx - camAt) - (cx - camAt); // centre of the tiled strip in world units
  const tintHex = i === 0 ? L2(layerTint, era.haze, 0.35) : L2(layerTint, '000000', i * 0.06);
  const f = tintFilter(tintHex);
  const start = Math.floor((camL - worldX) / tileW) - 1;
  for (let k = start; k < start + Math.ceil(2 * hw / tileW) + 3; k++) {
    const x0 = worldX + k * tileW;
    out.push(`<use href="#${im.id}" transform="translate(${X(x0)} ${Y(by + hgt)}) scale(${S(sc / 100)})" filter="url(#${f})"/>`);
  }
});

// ------------------------------------------------------------------ terrain
const tilePx = S(2.56);
function pattern(rel, wM, hM, offX = 0, offY = 0) {
  const key = 'pat:' + rel + wM + hM + offX + offY; if (cache.has(key)) return cache.get(key);
  const im = img(rel), id = 'p' + cache.size;
  filters.push(`<pattern id="${id}" patternUnits="userSpaceOnUse" width="${S(wM)}" height="${S(hM)}" patternTransform="translate(${offX} ${offY})"><use href="#${im.id}" transform="scale(${S(wM) / im.w} ${S(hM) / im.h})"/></pattern>`);
  cache.set(key, id); return id;
}
const terrainTex = mat => mat === 'Dirt' ? `Tiles/terrain_${era.id}` : mat === 'Stone' ? `Tiles/rock_${era.id}` : `Tiles/${mat.toLowerCase()}`;
const polyPts = pts => pts.map(p => `${X(p.x).toFixed(1)},${Y(p.y).toFixed(1)}`).join(' ');
const back = [], body = [], strips = [];
for (const t of m.terrain) {
  const pat = pattern(terrainTex(t.mat), 2.56, 2.56, -camL * ppm, camT * ppm);
  const el = `<polygon points="${polyPts(t.pts)}" fill="url(#${pat})" stroke="#2a1b12" stroke-width="${S(0.09)}" stroke-linejoin="round"${t.backdrop ? ` filter="url(#${tintFilter('80808f')})"` : ''}/>`;
  (t.backdrop ? back : body).push(el);
  if (t.backdrop || t.mat !== 'Dirt') continue;
  // Surface strip on upward-facing edges (LevelBuild.BuildSurfaceStrip).
  const area = t.pts.reduce((a, p, i) => { const q = t.pts[(i + 1) % t.pts.length]; return a + p.x * q.y - q.x * p.y; }, 0);
  const ccw = area > 0, topPat = pattern(`Tiles/terrain_${era.id}_top`, 2.56, 0.64, 0, -S(0.14));
  for (let i = 0; i < t.pts.length; i++) {
    let a = t.pts[i], b = t.pts[(i + 1) % t.pts.length];
    const ex = b.x - a.x, ey = b.y - a.y, len = Math.hypot(ex, ey); if (len < 0.05) continue;
    const ny = ccw ? -ex / len : ex / len; if (ny < 0.4) continue;
    if (b.x < a.x) [a, b] = [b, a];
    const ang = Math.atan2(-(b.y - a.y), b.x - a.x) * 180 / Math.PI;
    strips.push(`<g transform="translate(${X(a.x)} ${Y(a.y)}) rotate(${ang})"><rect x="0" y="${-S(0.14)}" width="${S(len)}" height="${S(0.64)}" fill="url(#${topPat})"/></g>`);
  }
}

// ------------------------------------------------------------------ world objects
const decor = { far: [], back: [], front: [] };
for (const d of m.decor) {
  const im = img('Decor/' + d.skin); if (!im.ok) continue;
  const w = im.w / 100 * d.scale, h = im.h / 100 * d.scale;
  if (d.pos.x + w < camL - 2 || d.pos.x - w > camL + 2 * hw + 2) continue;
  const el = `<g transform="translate(${X(d.pos.x)} ${Y(d.pos.y)}) rotate(${-d.rot}) scale(${d.flip ? -1 : 1} 1)"><use href="#${im.id}" transform="translate(${-S(w) / 2} ${-S(h) / 2}) scale(${S(d.scale / 100)})"${d.layer <= -2 ? ` filter="url(#${tintFilter(L2('ffffff', era.haze, 0.35))})"` : ''}/></g>`;
  (d.layer <= -2 ? decor.far : d.layer < 0 ? decor.back : decor.front).push(el);
}
const glows = [];
filters.push(L.radialGradient('glow', [[0, '#ffffff', 1], [0.25, '#ffffff', 0.5], [1, '#ffffff', 0]]));
const addGlow = (x, y, sizeM, col, a) => glows.push(`<circle cx="${X(x)}" cy="${Y(y)}" r="${S(sizeM / 2)}" fill="url(#glow)" style="mix-blend-mode:screen" opacity="${Math.min(1, a * glow)}" filter="url(#${tintFilter(col)})"/>`);

const piecesBack = [], piecesMid = [], piecesFront = [];
const flame = img('Fx/flame');
for (const p of m.pieces) {
  const hx = p.shape === 'Circle' ? p.radius : p.size.x / 2, hy = p.shape === 'Circle' ? p.radius : p.size.y / 2;
  let el;
  if (p.skin) {
    const im = img('Props/' + p.skin);
    el = `<g transform="translate(${X(p.pos.x)} ${Y(p.pos.y)}) rotate(${-p.rot})"><use href="#${im.id}" transform="translate(${-S(hx)} ${-S(hy)}) scale(${S(2 * hx) / im.w} ${S(2 * hy) / im.h})"/></g>`;
  } else {
    const pat = pattern(`Tiles/${p.mat.toLowerCase()}`, 2.56, 2.56, 0, 0);
    const shape = p.shape === 'Circle' ? `<circle r="${S(p.radius)}"` : p.shape === 'Poly' && p.pts ? `<polygon points="${p.pts.map(q => `${S(q.x)},${-S(q.y)}`).join(' ')}"` : `<rect x="${-S(hx)}" y="${-S(hy)}" width="${S(2 * hx)}" height="${S(2 * hy)}"`;
    el = `<g transform="translate(${X(p.pos.x)} ${Y(p.pos.y)}) rotate(${-p.rot})">${shape} fill="url(#${pat})" stroke="#2a1b12" stroke-width="${S(0.06)}" ${p.mat === 'Glass' ? 'opacity="0.7"' : ''}/></g>`;
  }
  (p.layer < 0 ? piecesBack : p.layer > 0 ? piecesFront : piecesMid).push(el);
  const flags = String(p.flags || '');
  if (flags.includes('Igniter')) {
    const fw = Math.min(0.7, Math.max(0.5, 2 * hx * 0.9)); // Piece.AddFlame: permanent flames are capped
    piecesFront.push(`<g transform="translate(${X(p.pos.x)} ${Y(p.pos.y + hy * 0.7)})"><svg x="${-S(fw) / 2}" y="${-S(fw) * 1.4}" width="${S(fw)}" height="${S(fw) * 1.5}" viewBox="0 0 64 96"><use href="#${flame.id}"/></svg></g>`);
    addGlow(p.pos.x, p.pos.y + hy, 4.5, 'ff9933', 0.4);
  }
  if (flags.includes('Explosive')) addGlow(p.pos.x, p.pos.y, Math.max(hx, hy) * 3.6, 'ff5a26', 0.16);
}
const ropes = m.ropes.map(r => {
  const col = r.chain ? '#9aa6b4' : '#c8a868', w = r.chain ? 0.2 : 0.13;
  const sag = Math.hypot(r.a.x - r.b.x, r.a.y - r.b.y) * r.slack * 0.35;
  const mx = (r.a.x + r.b.x) / 2, my = (r.a.y + r.b.y) / 2 - sag;
  const d = `M${X(r.a.x)},${Y(r.a.y)} Q${X(mx)},${Y(my)} ${X(r.b.x)},${Y(r.b.y)}`;
  return `<path d="${d}" fill="none" stroke="#2a1b12" stroke-width="${S(w + 0.07)}" stroke-linecap="round"/><path d="${d}" fill="none" stroke="${col}" stroke-width="${S(w)}" stroke-linecap="round"${r.chain ? ` stroke-dasharray="${S(0.12)} ${S(0.06)}"` : ''}/>`;
});
const zonesBack = [], zonesFront = [];
for (const z of m.zones) {
  const x0 = X(z.pos.x - z.size.x / 2), y0 = Y(z.pos.y + z.size.y / 2), w = S(z.size.x), h = S(z.size.y);
  const on = z.active || flag('zones-on'); // --zones-on: show a boss's later phase
  switch (z.kind) {
    case 'Water': zonesFront.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(46,128,217,0.5)"/>` + stripUse('Fx/water_top', x0, y0, w, 'cceaff')); break;
    case 'Lava': zonesFront.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(255,97,20,0.95)"/>` + stripUse('Fx/lava_top', x0, y0, w, 'ffd966')); addGlow(z.pos.x, z.pos.y + z.size.y / 2, Math.max(z.size.x, 4) * 1.3, 'ff7319', 0.45); break;
    case 'Laser': if (on) { zonesFront.push(`<rect x="${x0 - S(0.45)}" y="${y0}" width="${w + S(0.9)}" height="${h}" fill="rgba(255,50,90,0.25)"/><rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(255,60,100,0.85)"/><rect x="${x0 + w * 0.35}" y="${y0}" width="${w * 0.3}" height="${h}" fill="#fff"/>`); } break;
    case 'Barrier': if (on) zonesFront.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(80,230,255,0.35)"/>`); break;
    case 'Tar': zonesFront.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(18,13,10,0.94)"/>`); break;
    case 'Fire': zonesBack.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(255,128,26,0.18)"/>`); break;
    case 'Gravity': zonesBack.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="${z.strength < 0 ? 'rgba(230,128,255,0.12)' : 'rgba(115,255,190,0.1)'}"/>`); break;
    case 'Electric': if (on) zonesFront.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(150,230,255,0.16)"/>`); break;
    case 'Conveyor': zonesBack.push(`<rect x="${x0}" y="${y0}" width="${w}" height="${h}" fill="rgba(64,69,77,0.9)"/>`); break;
    case 'Portal': { const im = img('Fx/portal'); zonesFront.push(`<use href="#${im.id}" transform="translate(${x0 + w / 2 - S(z.size.y * 0.55) / 2} ${y0}) scale(${S(z.size.y * 0.55) / 256} ${S(z.size.y) / 256})" filter="url(#${tintFilter('bf99ff')})"/>`); addGlow(z.pos.x, z.pos.y, z.size.y * 1.6, '9966ff', 0.4); break; }
  }
}
function stripUse(rel, x0, y0, w, tint) {
  const im = img(rel), h = S(0.32), n = Math.ceil(w / S(2.56)) + 1, f = tintFilter(tint);
  let s = `<svg x="${x0}" y="${y0 - h * 0.2}" width="${w}" height="${h}" overflow="hidden">`;
  for (let i = 0; i < n; i++) s += `<use href="#${im.id}" transform="translate(${i * S(2.56)} 0) scale(${S(2.56) / im.w} ${h / im.h})" filter="url(#${f})"/>`;
  return s + '</svg>';
}
// Switches.
const swSprites = { Lever: ['sw_lever_base', 80, 40, 0], Button: ['sw_button', 50, 50, 0.5], PressurePlate: ['sw_plate', 160, 24, 0], Gong: ['sw_gong', 110, 130, 0.5], Tripwire: ['sw_tripwire', 30, 200, 0] };
for (const sw of m.switches) {
  const [n, w, h, piv] = swSprites[sw.kind]; const im = img('Props/' + n);
  piecesMid.push(`<use href="#${im.id}" transform="translate(${X(sw.pos.x) - S(w / 200)} ${Y(sw.pos.y) - S(h / 100) * (1 - piv)}) scale(${S(0.01)})"/>`);
  if (sw.kind === 'Lever') { const arm = img('Props/sw_lever_arm'); piecesMid.push(`<g transform="translate(${X(sw.pos.x)} ${Y(sw.pos.y + 0.2)}) rotate(-30)"><use href="#${arm.id}" transform="translate(${-S(0.12)} ${-S(0.9)}) scale(${S(0.01)})"/></g>`); }
  if (sw.objective) addGlow(sw.pos.x, sw.pos.y + 0.5, 2.4, 'ff4dcc', 0.3);
}
// Pickups.
const pickups = m.pickups.map(p => {
  const im = img('Fx/pickup_' + p.kind.toLowerCase()), s = p.kind === 'Relic' ? 1.5 : p.kind === 'Coin' ? 0.9 : 1.2;
  addGlow(p.pos.x, p.pos.y, p.kind === 'Relic' ? 3.2 : 2, p.kind === 'Focus' ? '66ccff' : p.kind === 'Relic' ? 'd973ff' : p.kind === 'Boost' ? '73ff80' : 'ffd94d', 0.4);
  return `<use href="#${im.id}" transform="translate(${X(p.pos.x) - S(0.32 * s)} ${Y(p.pos.y) - S(0.32 * s)}) scale(${S(0.01 * s)})"/>`;
});

// ------------------------------------------------------------------ characters
const actorsSvg = [];
const pose = (u) => ({ head: -(u.head || 0), aU: -u.aU, aL: -u.aL, faU: -u.bU, faL: -u.bL, lU: -(u.lU || 0), lL: -(u.lL || 0), flU: -(u.mU || 0), flL: -(u.mL || 0), shield: !!u.shield });
const POSES = {
  Idle: pose({ aU: 5, aL: 8, bU: -3, bL: 8 }), Patrol: pose({ aU: -18, aL: 20, bU: 18, bL: 20, lU: 22.6, lL: -21.4, mU: -22.6 }),
  March: pose({ aU: -18, aL: 20, bU: 18, bL: 20, lU: 22.6, lL: -21.4, mU: -22.6 }), Sentry: pose({ aU: 70, aL: 30, bU: 60, bL: 70 }),
  Busy: pose({ aU: 90, aL: 40, bU: 20, bL: 40 }),
};
for (const a of doc.actors) {
  if (a.x < camL - 4 || a.x > camL + 2 * hw + 4) continue;
  const file = path.join(ART, 'Actors', a.kind + '.png'); if (!fs.existsSync(file)) continue;
  const flip = a.faceLeft ? -1 : 1;
  if (a.rig === 'Humanoid') {
    const ps = { ...(POSES[a.behaviour] || POSES.Idle), shield: a.shield };
    const { def, body } = humanoid(file, ps); defs.push(def);
    const s = S(a.scale / 100);
    actorsSvg.push(`<g transform="translate(${X(a.x)} ${Y(a.y)}) scale(${flip * s} ${s})">${body}</g>`);
  } else if (a.rig === 'Quadruped') {
    const { def, body } = quadruped(file, a.behaviour === 'Patrol' ? { f: -18, r: 16, ff: 16, fr: -14 } : {}); defs.push(def);
    const s = S(a.scale / 169);
    actorsSvg.push(`<g transform="translate(${X(a.x)} ${Y(a.y)}) scale(${flip * s} ${s}) translate(-140 0)">${body}</g>`);
  } else {
    const im = img('Actors/' + a.kind), s = S(a.scale / 160);
    actorsSvg.push(`<g transform="translate(${X(a.x)} ${Y(a.y)}) scale(${flip * s} ${s})"><use href="#${im.id}" transform="translate(-128 -64)"/></g>`);
  }
  if (['Target', 'Boss', 'Hostage'].includes(a.role)) {
    const mk = img('Fx/target_marker'), col = a.role === 'Hostage' ? '66d9ff' : a.role === 'Boss' ? 'ff4dbf' : 'ff4d40';
    const top = (a.rig === 'Quadruped' ? 1.9 : 1.82) * a.scale + 0.7;
    actorsSvg.push(`<use href="#${mk.id}" transform="translate(${X(a.x) - S(0.32)} ${Y(a.y + top) - S(0.32)}) scale(${S(0.01)})" filter="url(#${tintFilter(col)})"/>`);
  }
}

// The archer: hero sheet in the Aim pose (ActorRig.Animate, Pose.Aim) with the bow in the far hand.
const heroFile = path.join(ART, 'Actors', 'hero_leathers.png');
const heroSvg = [];
{
  const d = mode === 'aim' ? draw : 0, lean = Math.max(-8, Math.min(8, -aim * 0.12)) + d * 3;
  const u = { bU: 90 + aim - lean, bL: 0, aU: 90 + aim - 18 - d * 20 - lean, aL: 30 + d * 105, lU: -10, mU: 14, head: aim * 0.25 };
  const ps = { ...pose(u), held: false };
  const { def, body } = humanoid(heroFile, ps); defs.push(def);
  const rad = v => v * Math.PI / 180, rot = (v, t) => [-v[1] * Math.sin(rad(t)), v[1] * Math.cos(rad(t))];
  const sh = HUM.armFar, e = rot([0, 30], ps.faU), elbow = [sh[0] + e[0], sh[1] + e[1]], hnd = rot([0, 30], ps.faU + ps.faL), hand = [elbow[0] + hnd[0], elbow[1] + hnd[1]];
  const feet = HUM.hip[1] + HUM.legLen + HUM.sole;
  const bow = img('Gear/bow_yew'), arrowImg = img('Gear/arrow_standard');
  const bowAng = ps.faU + ps.faL + 90;
  const pull = 20 + d * 50;
  const nocked = mode === 'aim' ? `<g transform="translate(${hand[0]} ${hand[1]}) rotate(${-aim})"><use href="#${arrowImg.id}" transform="translate(${-pull} -16)"/></g>` : '';
  const string = `<g transform="translate(${hand[0]} ${hand[1]}) rotate(${bowAng})"><polyline points="-20,-88 ${-20 - (mode === 'aim' ? d * 50 : 0)},0 -20,88" fill="none" stroke="#f2ebd9" stroke-width="2.5"/></g>`;
  const bowEl = `<g transform="translate(${hand[0]} ${hand[1]}) rotate(${bowAng})"><use href="#${bow.id}" transform="translate(-36 -96)"/></g>`;
  const s = S(0.01);
  heroSvg.push(`<g transform="translate(${X(archer.x)} ${Y(archer.y)}) scale(${s})"><g transform="translate(0 ${-feet})">${bowEl}${string}</g>${body}<g transform="translate(0 ${-feet})">${nocked}</g></g>`);

  // Trajectory guide (Archer.UpdateGuide): 16 dots from ArrowFlight.Predict.
  if (mode === 'aim' && !flag('no-guide')) {
    const speed = 14 + (34 - 14) * (1 - (1 - d) * (1 - d));
    let px = archer.x + 0.15 + Math.cos(rad(aim)) * 0.9, py = archer.y + 1.3 + Math.sin(rad(aim)) * 0.9, vx = Math.cos(rad(aim)) * speed, vy = Math.sin(rad(aim)) * speed;
    const dot = img('Fx/dot');
    for (let i = 0; i < 17; i++) {
      vy -= 13.5 * 0.06; vx += (m.wind ? m.wind.x : 0) * 0.06; vy += (m.wind ? m.wind.y : 0) * 0.06;
      const sp = Math.hypot(vx, vy), ns = Math.max(0, sp - 0.003 * sp * sp * 0.06); vx *= ns / sp; vy *= ns / sp;
      px += vx * 0.06; py += vy * 0.06;
      if (i === 0) continue;
      const t = (i - 1) / 15, sz = 0.34 + (0.12 - 0.34) * t;
      heroSvg.push(`<use href="#${dot.id}" transform="translate(${X(px) - S(sz / 2)} ${Y(py) - S(sz / 2)}) scale(${S(sz) / 64})" opacity="${0.9 + (0.05 - 0.9) * t}"/>`);
    }
  }
}
// A flying arrow with its trail and focus aura.
const arrowSvg = [];
if (mode === 'flight' && arrowAt) {
  const a = img('Gear/arrow_' + (opt('type', 'standard'))), rad = arrowAt.d * Math.PI / 180;
  filters.push(L.linearGradient('trail', [[0, '#c8e6ff', 0], [1, '#ffffff', 0.85]], 0, 0, 1, 0));
  const tl = 7;
  arrowSvg.push(`<g transform="translate(${X(arrowAt.x)} ${Y(arrowAt.y)}) rotate(${-arrowAt.d})"><rect x="${-S(tl)}" y="${-S(0.11)}" width="${S(tl)}" height="${S(0.22)}" rx="${S(0.11)}" fill="url(#trail)"/></g>`);
  if (flag('focus')) addGlow(arrowAt.x - Math.cos(rad) * 0.3, arrowAt.y - Math.sin(rad) * 0.3, 3, '80ccff', 0.55);
  arrowSvg.push(`<g transform="translate(${X(arrowAt.x)} ${Y(arrowAt.y)}) rotate(${-arrowAt.d})"><use href="#${a.id}" transform="translate(${-S(1.24)} ${-S(0.16)}) scale(${S(0.01)})"/></g>`);
}

// ------------------------------------------------------------------ overlays and HUD
const overlays = [];
if (overlay) overlays.push(`<rect width="${W}" height="${H}" fill="${hex(overlay[0], overlay[1])}"/>`);
if (mode === 'flight' && flag('focus')) overlays.push(`<rect width="${W}" height="${H}" fill="rgba(20,51,115,0.16)"/>`);
const vig = img('Fx/vignette');
// Focus closes the vignette in (Scenery.LateUpdate).
overlays.push(`<use href="#${vig.id}" transform="scale(${W / 512} ${H / 512})" opacity="${Math.min(0.85, (doc.time === 'Day' ? 0.35 : 0.6) + (mode === 'flight' && flag('focus') ? 0.28 : 0) + (cinema ? 0.12 : 0))}"/>`);

const font = f => fs.readFileSync(path.join(path.dirname(ART), 'Fonts', f)).toString('base64');
const css = `<style>@font-face{font-family:Almendra;src:url(data:font/ttf;base64,${font('Almendra-Bold.ttf')})}@font-face{font-family:AlegreyaX;src:url(data:font/ttf;base64,${font('AlegreyaSans-ExtraBold.ttf')})}
.t{font-family:Almendra;fill:#e8c060;stroke:#2a1b12;stroke-width:6px;paint-order:stroke}.b{font-family:AlegreyaX;fill:#f4efe4}</style>`;
const hud = [];
if (!flag('no-hud') && !cinema) {
  const k = H / 1080, ui = n => img('UI/' + n);
  const nine = (n, x, y, w, h, b = 32) => { const im = ui(n); const sw = im.w, sh = im.h; let s = '';
    const xs = [0, b, sw - b, sw], ys = [0, b, sh - b, sh], dx = [x, x + b * k, x + w - b * k, x + w], dy = [y, y + b * k, y + h - b * k, y + h];
    for (let i = 0; i < 3; i++) for (let j = 0; j < 3; j++) s += `<svg x="${dx[i]}" y="${dy[j]}" width="${dx[i + 1] - dx[i]}" height="${dy[j + 1] - dy[j]}" viewBox="${xs[i]} ${ys[j]} ${xs[i + 1] - xs[i]} ${ys[j + 1] - ys[j]}" preserveAspectRatio="none"><use href="#${im.id}"/></svg>`;
    return s; };
  const icon = (n, x, y, s) => { const im = ui(n); return `<use href="#${im.id}" transform="translate(${x} ${y}) scale(${s / im.w})"/>`; };
  hud.push(nine('button_dark', 24, 20, 104, 104) + icon('icon_pause', 40, 36, 72));
  const tc = doc.actors.filter(a => a.role === 'Target' || a.role === 'Boss').length, hc = doc.actors.filter(a => a.role === 'Hostage').length;
  const objCount = m.pieces.filter(p => String(p.flags).includes('Objective')).length + m.switches.filter(s => s.objective).length;
  const parts = []; if (tc) parts.push(`0/${tc} ${doc.actors.some(a => a.role === 'Boss') && tc === 1 ? 'boss' : 'targets'}`); if (hc) parts.push(`0/${hc} freed`); if (objCount) parts.push(`0/${objCount} objectives`);
  hud.push(`<rect x="${W / 2 - 380}" y="20" width="760" height="84" rx="42" fill="rgba(20,18,15,0.75)" stroke="#2a1b12" stroke-width="3"/><text class="b" x="${W / 2}" y="74" font-size="34" text-anchor="middle">${parts.join('   ·   ')}</text>`);
  hud.push(`<text class="b" x="${W - 34}" y="86" font-size="58" text-anchor="end" style="fill:#f4efe4;stroke:#2a1b12;stroke-width:6px;paint-order:stroke">${opt('score', '0')}</text>`);
  if (m.wind && Math.hypot(m.wind.x, m.wind.y) > 0.5) { const wv = Math.hypot(m.wind.x, m.wind.y); hud.push(`<rect x="${W - 264}" y="110" width="230" height="70" rx="35" fill="rgba(20,18,15,0.7)"/><g transform="translate(${W - 204} 145) rotate(${-Math.atan2(m.wind.y, m.wind.x) * 180 / Math.PI})"><use href="#${img('Gear/arrow_standard').id}" transform="translate(-48 -12) scale(0.75)"/></g><text class="b" x="${W - 54}" y="156" font-size="28" text-anchor="end">${wv < 3 ? 'Breeze' : wv < 6 ? 'Wind' : 'Gale'}</text>`); }
  if (mode === 'aim') {
    const q = parseInt(opt('quiver', m.quiver)), sp = opt('special');
    hud.push(nine('button_gold', 24, H - 154, 130, 130) + icon('icon_arrow_standard', 46, H - 140, 86) + `<text class="b" x="142" y="${H - 34}" font-size="30" text-anchor="end" style="fill:#2a1b12">×${q}</text>`);
    if (sp) hud.push(nine('button_dark', 168, H - 145, 112, 112) + icon('icon_arrow_' + sp, 188, H - 132, 72) + `<text class="b" x="268" y="${H - 42}" font-size="30" text-anchor="end">×1</text>`);
    hud.push(nine('button_dark', W - 244, H - 124, 220, 100) + icon('icon_info', W - 232, H - 106, 64) + `<text class="b" x="${W - 60}" y="${H - 62}" font-size="32" text-anchor="end">Look</text>`);
    // Touch indicator (Hud.UpdateGestures): the full-draw reach ring and anchor where the finger went
    // down, the band back to the finger, and the draw read-out on the far side of the anchor.
    if (opt('pull')) {
      const [ax, ay] = opt('pull').split(',').map(Number), a = aim * Math.PI / 180, reach = 0.28 * H;
      const fx = ax - Math.cos(a) * draw * reach, fy = ay + Math.sin(a) * draw * reach;
      const full = draw >= 0.999, drawn = draw >= 0.12, tone = !drawn ? '#8a7a62' : full ? '#e8c060' : '#f4efe4';
      const ring = img('Fx/ring'), dot = img('Fx/dot');
      const ringAt = (x, y, d, o) => `<use href="#${ring.id}" transform="translate(${x - d / 2} ${y - d / 2}) scale(${d / ring.w})" opacity="${o}"/>`;
      const len = Math.hypot(fx - ax, fy - ay), ang = Math.atan2(fy - ay, fx - ax) * 180 / Math.PI;
      hud.push(ringAt(ax, ay, reach * 2, full ? 0.35 : 0.14));
      hud.push(`<rect x="${ax}" y="${ay - 2.5}" width="${len}" height="5" fill="${tone}" opacity="${drawn ? 0.45 : 0.25}" transform="rotate(${ang} ${ax} ${ay})"/>`);
      hud.push(ringAt(ax, ay, 96, 0.6));
      hud.push(`<use href="#${dot.id}" transform="translate(${fx - 32} ${fy - 32})" opacity="0.9"/>`);
      const lx = ax + Math.cos(a) * 90, ly = ay - Math.sin(a) * 90 - 10;
      hud.push(`<text class="b" x="${lx}" y="${ly + 10}" font-size="30" text-anchor="middle" style="fill:${tone};stroke:#000;stroke-opacity:0.55;stroke-width:4px;paint-order:stroke">${!drawn ? 'Release to cancel' : full ? 'Full draw' : Math.round(draw * 100) + '%'}</text>`);
    }
  } else {
    const f = parseFloat(opt('focus-level', 0.62));
    hud.push(icon('icon_focus', W / 2 - 330, H - 106, 70) + nine('bar_bg', W / 2 - 250, H - 88, 570, 34, 14) + `<rect x="${W / 2 - 246}" y="${H - 84}" width="${562 * f}" height="26" rx="13" fill="#73d9ff"/>`);
    // Steering stick (Hud.UpdateGestures): a ring the size of full deflection and the thumb within it.
    if (opt('steer')) {
      const [sx, sy, dx, dy] = opt('steer').split(',').map(Number), r = 0.11 * H, l = Math.hypot(dx, dy), c = l > r ? r / l : 1;
      const ring = img('Fx/ring'), dot = img('Fx/dot');
      hud.push(`<g opacity="0.3" filter="url(#${tintFilter('73d9ff')})"><use href="#${ring.id}" transform="translate(${sx - r} ${sy - r}) scale(${2 * r / ring.w})"/></g>`);
      hud.push(`<g opacity="0.85" filter="url(#${tintFilter('73d9ff')})"><use href="#${dot.id}" transform="translate(${sx + dx * c - 42} ${sy + dy * c - 42}) scale(${84 / dot.w})"/></g>`);
    }
  }
  if (flag('title')) hud.push(`<text class="t" x="${W / 2}" y="${H * 0.34}" font-size="96" text-anchor="middle">${m.title}</text><text class="b" x="${W / 2}" y="${H * 0.34 + 70}" font-size="42" text-anchor="middle" style="stroke:#000;stroke-width:5px;paint-order:stroke">${doc.primary || ''}</text>`);
}

// ------------------------------------------------------------------ cinema (Director + Hud.ShowCaption)
const cine = [];
if (cinema) {
  const bar = 0.105 * H, esc = t => String(t || '').replace(/&/g, '&amp;').replace(/</g, '&lt;');
  // Hud.Spaced puts a space between letters; SVG would collapse those, so letter-spacing stands in.
  const spaced = t => `<tspan style="letter-spacing:0.32em">${esc(t)}</tspan>`;
  const cream = '#f4efe4', gold = '#e8c060', red = '#ff6a5a';
  const title = (x, y, size, fill, text, anchor = 'middle') => `<text class="t" x="${x}" y="${y + size * 0.34}" font-size="${size}" text-anchor="${anchor}" style="fill:${fill}">${esc(text)}</text>`;
  const body = (x, y, size, fill, text, anchor = 'middle', extra = '') => `<text class="b" xml:space="preserve" x="${x}" y="${y + size * 0.36}" font-size="${size}" text-anchor="${anchor}" style="fill:${fill};stroke:#000;stroke-opacity:0.5;stroke-width:${extra ? 3 : 4}px;paint-order:stroke${extra}">${text}</text>`;
  const rules = (y, text, size, colour, len) => { const half = text.length * size * 0.47 + 28; return `<rect x="${W / 2 - half - len}" y="${y - 1.5}" width="${len}" height="3" fill="${colour}"/><rect x="${W / 2 + half}" y="${y - 1.5}" width="${len}" height="3" fill="${colour}"/>`; };
  const kicker = opt('kicker', ''), caption = opt('caption', m.title), line = opt('line');
  cine.push(`<rect width="${W}" height="${bar}" fill="#000"/><rect y="${H - bar}" width="${W}" height="${bar}" fill="#000"/>`);
  if (cinema === 'chapter') {
    const top = flag('low') ? H - 400 : 170; // --low: under a raised close-up instead of in the sky
    cine.push(body(W / 2, top + 20, 28, gold, spaced(kicker)) + rules(top + 20, kicker, 28, gold, 170));
    cine.push(title(W / 2, top + 108, 96, cream, caption));
    if (line) cine.push(body(W / 2, top + 202, 36, cream, esc(line)));
  } else if (cinema === 'cast') {
    const top = H - 360;
    cine.push(`<rect x="100" y="${H - 340}" width="7" height="180" fill="${gold}"/>`);
    cine.push(body(134, top + 18, 26, gold, spaced(kicker), 'start'));
    cine.push(title(130, top + 84, 70, cream, caption, 'start'));
    if (line) cine.push(body(134, top + 161, 32, 'rgba(244,239,228,0.85)', esc(line), 'start', ';font-family:AlegreyaM;font-style:italic'));
  } else if (cinema === 'boss') {
    const top = H - 460;
    cine.push(body(W / 2, top + 23, 34, red, spaced(kicker || 'BOSS')) + rules(top + 23, kicker || 'BOSS', 34, red, 240));
    cine.push(title(W / 2, top + 131, 124, cream, caption));
    if (line) cine.push(body(W / 2, top + 246, 40, gold, esc(line)));
  } else if (cinema === 'verdict' || cinema === 'failed') {
    const top = H / 2 - 30 - 150, tone = cinema === 'verdict' ? gold : red;
    cine.push(body(W / 2, top + 20, 28, cream, spaced(kicker || m.title.toUpperCase())) + rules(top + 20, kicker || m.title, 28, tone, 200));
    cine.push(title(W / 2, top + 127, 128, tone, opt('caption', cinema === 'verdict' ? 'Contract fulfilled' : 'Contract failed')));
    if (line) cine.push(body(W / 2, top + 244, 40, cream, esc(line), 'middle', ';font-family:AlegreyaM'));
  }
}
// A Dutch angle (CameraRig.Tilt: the camera rolled by DEG, so the world turns the other way on screen).
// Scaled a touch so the turned corners stay covered.
const tilt = parseFloat(opt('tilt', 0));
const world = out.join('') + decor.far.join('') + back.join('') + body.join('') + decor.back.join('') + piecesBack.join('') + zonesBack.join('') + ropes.join('') +
  piecesMid.join('') + actorsSvg.join('') + heroSvg.join('') + arrowSvg.join('') + strips.join('') + piecesFront.join('') + decor.front.join('') + pickups.join('') + zonesFront.join('') +
  glows.join('');
const css2 = `<style>@font-face{font-family:AlegreyaM;src:url(data:font/ttf;base64,${font('AlegreyaSans-Medium.ttf')})}</style>`;
const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="0 0 ${W} ${H}"><defs>${css}${cinema ? css2 : ''}${filters.join('')}${defs.join('')}</defs>` +
  (tilt ? `<g transform="translate(${W / 2} ${H / 2}) rotate(${tilt}) scale(${1 + Math.abs(tilt) * 0.022}) translate(${-W / 2} ${-H / 2})">${world}</g>` : world) +
  overlays.join('') + hud.join('') + cine.join('') + `</svg>`;

(async () => {
  const file = path.resolve(args[1]);
  await L.render(svg, file);
  await L.close();
  console.log(file);
})();
