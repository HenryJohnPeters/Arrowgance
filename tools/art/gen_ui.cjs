// UI art: 9-slice frames, icons, logo, app icon, splash arrow, era medallions, time portal, portraits.
//   cd <repo> && node tools/art/gen_ui.cjs [--only frames,icons,brand,seals,portraits] [--names a,b] [--no-sheets] [--sheets DIR]
// Writes Resources/Art/UI/*.png, checks every file against the table in docs/ART_PIPELINE.md and
// writes review sheets to the scratch folder (K.SHEETS, or --sheets DIR). --names renders only the
// listed files (e.g. --names era_egypt,portrait_egypt,icon_warranty); the contract check still covers all.
const path = require('node:path');
const fs = require('node:fs');
const L = require('./lib.cjs');
const K = require('./ui_kit.cjs');
const { T } = K;

const SECTIONS = {
  frames: () => require('./ui_frames.cjs').FRAMES,
  icons: () => require('./ui_icons.cjs').ICONS,
  brand: () => require('./ui_brand.cjs').BRAND,
  seals: () => require('./ui_seals.cjs').SEALS,
  portraits: () => require('./ui_portraits.cjs').PORTRAITS,
};

// ---------------------------------------------------------------- the contract (mirrors docs/ART_PIPELINE.md, UI section)
const ERAS = ['medieval', 'prehistoric', 'roman', 'west', 'sixties', 'future', 'egypt'];
const ARROWS = ['standard', 'fire', 'split', 'pierce', 'explosive', 'frost', 'shock'];
const SLICE = { panel: 32, panel_dark: 32, button: 32, button_gold: 32, button_red: 32, button_dark: 32, chip: 28, bar_bg: 14, bar_fill: 14, tooltip: 20 };
const SPEC = {
  panel: [96, 96], panel_dark: [96, 96], button: [96, 96], button_gold: [96, 96], button_red: [96, 96], button_dark: [96, 96],
  chip: [64, 64], bar_bg: [64, 32], bar_fill: [64, 32], tooltip: [64, 64],
  logo: [1024, 512], icon: [1024, 1024], splash_arrow: [512, 128], portal: [512, 512],
  portrait_hero: [256, 256], portrait_narrator: [256, 256],
};
const ICON_NAMES = ['coin', 'star', 'star_empty', 'lock', 'pause', 'play', 'settings', 'replay', 'share', 'home', 'shop', 'relic', 'focus', 'quiver', 'check', 'cross', 'ad', 'daily', 'trophy', 'music', 'sound', 'vibrate', 'next', 'back', 'retry', 'info', 'bow', 'outfit', 'trail', 'crown', 'warranty',
  ...ARROWS.map(a => 'arrow_' + a),
  'up_quiver', 'up_power', 'up_penetration', 'up_steering', 'up_focus', 'up_regen', 'up_slots',
  'type_assassination', 'type_rescue', 'type_ambush', 'type_siege', 'type_hunt', 'type_sabotage', 'type_boss'];
for (const i of ICON_NAMES) SPEC['icon_' + i] = [96, 96];
for (const e of ERAS) { SPEC['era_' + e] = [256, 256]; SPEC['portrait_' + e] = [256, 256]; }

// ---------------------------------------------------------------- review sheets
const BG = { parch: T.parch, dark: T.ink, grey: 'repeating-conic-gradient(#7f8c98 0 25%,#6d7a86 0 50%) 0 0/24px 24px' };
const img = (name, w, h, extra = '') => `<img src="${K.dataUri('UI/' + name + '.png')}" style="width:${w}px;height:${h}px;${extra}">`;
const label = s => `<div style="font:11px sans-serif;color:#fff;background:#222c;padding:2px 5px;display:inline-block">${s}</div>`;

async function sheetFrames(has) {
  const cells = [];
  for (const name of Object.keys(SLICE)) {
    if (!has(name)) continue;
    const [w, h] = SPEC[name], b = SLICE[name], f = 'UI/' + name + '.png';
    const wide = h === 32 ? [[400, 32], [150, 32], [400, 56]] : [[400, 160], [160, 400]];
    cells.push(`<div style="position:relative;width:600px;height:${h === 32 ? 200 : 420}px;outline:1px solid #5a6672">
      <div style="position:absolute;left:8px;top:6px">${label(`${name} ${w}x${h} b${b}`)}</div>
      <div style="position:absolute;left:8px;top:30px">${img(name, w, h)}</div>
      <div style="position:absolute;left:120px;top:30px">${img(name, w * 2, h * 2, 'image-rendering:pixelated')}</div>
      <div style="position:absolute;left:8px;top:${h === 32 ? 110 : 240}px">${K.nineSlice(f, b, ...wide[0])}</div>
      ${h === 32 ? `<div style="position:absolute;left:420px;top:30px">${K.nineSlice(f, b, ...wide[1])}</div><div style="position:absolute;left:8px;top:150px">${K.nineSlice(f, b, 400, 44)}</div>`
        : `<div style="position:absolute;left:424px;top:10px">${K.nineSlice(f, b, ...wide[1])}</div>`}
    </div>`);
  }
  const half = Math.ceil(cells.length / 2), H = 420 * 5 + 20;
  await K.htmlShot(`<div style="background:${BG.grey};width:1200px;height:${H}px;display:grid;grid-template-columns:600px 600px;align-content:start">${cells.join('')}</div>`, 1200, H, path.join(K.SHEETS, 'frames.png'));
}

/** A mocked-up screen: the fastest way to see whether frames, icons and portraits belong together. */
async function sheetMock(has) {
  const need = ['panel', 'panel_dark', 'button', 'button_gold', 'button_red', 'button_dark', 'chip', 'bar_bg', 'bar_fill', 'tooltip'];
  if (!need.every(has)) return;
  const ns = (name, w, h, inner = '', extra = '') => `<div style="position:relative;width:${w}px;height:${h}px;${extra}"><div style="position:absolute;inset:0">${K.nineSlice('UI/' + name + '.png', SLICE[name], w, h)}</div><div style="position:absolute;inset:0;display:flex;align-items:center;justify-content:center;gap:8px;font:bold 22px Georgia,serif">${inner}</div></div>`;
  const ic = (n, s = 40) => has('icon_' + n) ? img('icon_' + n, s, s) : '';
  const btn = (kind, text, icon, w = 220, col = '#fff6dc') => ns(kind, w, 76, `${icon ? ic(icon, 40) : ''}<span style="color:${col};text-shadow:0 2px 0 #0006;margin-top:-8px">${text}</span>`);
  const bar = (frac, tint, w = 300) => `<div style="position:relative;width:${w}px;height:32px"><div style="position:absolute;inset:0">${K.nineSlice('UI/bar_bg.png', 14, w, 32)}</div><div style="position:absolute;left:0;top:0;width:${Math.round(w * frac)}px;height:32px;background:${tint};-webkit-mask:url(${K.dataUri('UI/bar_fill.png')});mix-blend-mode:normal"></div><div style="position:absolute;left:0;top:0;width:${Math.round(w * frac)}px;height:32px;mix-blend-mode:multiply;opacity:1">${''}</div></div>`;
  const fill = (frac, tint, w = 300) => `<div style="position:relative;width:${w}px;height:32px"><div style="position:absolute;inset:0">${K.nineSlice('UI/bar_bg.png', 14, w, 32)}</div><div style="position:absolute;left:0;top:0;isolation:isolate">${K.nineSlice('UI/bar_fill.png', 14, Math.max(30, Math.round(w * frac)), 32)}<div style="position:absolute;inset:0;background:${tint};mix-blend-mode:multiply;-webkit-mask:linear-gradient(#000,#000);clip-path:inset(5px 5px 5px 5px round 9px)"></div></div></div>`;
  const chipEl = (text, icon, tint = '') => ns('chip', 150, 56, `${ic(icon, 36)}<span style="color:#2a1b12;font-size:20px">${text}</span>`, tint);
  const left = `<div style="position:absolute;left:20px;top:20px">${ns('panel', 560, 520, '')}
    <div style="position:absolute;left:40px;top:34px;font:bold 30px Georgia,serif;color:#2a1b12">Contract the Fourth</div>
    <div style="position:absolute;left:40px;top:76px;font:italic 17px Georgia,serif;color:#4a3a2c;width:470px">Remove the Baron's tax collector from the battlements. Discretion is appreciated but not, apparently, expected.</div>
    <div style="position:absolute;left:40px;top:150px;display:flex;gap:10px">${['type_assassination', 'star', 'star', 'star_empty', 'coin', 'relic', 'lock'].map(i => ic(i, 56)).join('')}</div>
    <div style="position:absolute;left:40px;top:226px;display:flex;gap:8px">${ARROWS.map(a => ic('arrow_' + a, 60)).join('')}</div>
    <div style="position:absolute;left:40px;top:300px;display:flex;gap:6px">${['up_quiver', 'up_power', 'up_penetration', 'up_steering', 'up_focus', 'up_regen', 'up_slots'].map(i => ic(i, 40)).join('')}${['settings', 'home', 'shop', 'info'].map(i => ic(i, 40)).join('')}</div>
    <div style="position:absolute;left:40px;top:356px;display:flex;gap:14px">${btn('button_gold', 'Accept', 'check', 230, '#3a2408')}${btn('button', 'Loadout', 'quiver', 230)}</div>
    <div style="position:absolute;left:40px;top:434px;display:flex;gap:14px">${btn('button_red', 'Decline', 'cross', 230)}${btn('button_dark', 'Later', 'back', 230)}</div>
    ${has('portrait_medieval') ? `<div style="position:absolute;left:420px;top:120px">${img('portrait_medieval', 120, 120)}</div>` : ''}
  </div>`;
  const right = `<div style="position:absolute;left:610px;top:20px">${ns('panel_dark', 560, 520, '')}
    <div style="position:absolute;left:40px;top:34px;font:bold 30px Georgia,serif;color:#f6da7c">Paused</div>
    <div style="position:absolute;left:40px;top:84px;display:flex;gap:10px">${['pause', 'play', 'replay', 'retry', 'next', 'back', 'share', 'music', 'sound', 'vibrate'].map(i => ic(i, 44)).join('')}</div>
    <div style="position:absolute;left:40px;top:140px;display:flex;gap:8px">${ARROWS.map(a => ic('arrow_' + a, 56)).join('')}</div>
    <div style="position:absolute;left:40px;top:206px;display:flex;gap:8px">${['type_assassination', 'type_rescue', 'type_ambush', 'type_siege', 'type_hunt', 'type_sabotage', 'type_boss', 'trophy', 'daily', 'ad'].map(i => ic(i, 44)).join('')}</div>
    <div style="position:absolute;left:40px;top:262px;display:flex;flex-direction:column;gap:8px">${fill(0.72, '#58c8ff')}${fill(0.35, '#e0483a')}${fill(1, '#f0c040')}${fill(0.08, '#58c8ff')}</div>
    <div style="position:absolute;left:360px;top:262px;display:flex;flex-direction:column;gap:8px">${chipEl('1,250', 'coin')}${chipEl('3 / 5', 'quiver')}</div>
    <div style="position:absolute;left:40px;top:434px;display:flex;gap:14px">${btn('button_gold', 'Resume', 'play', 230, '#3a2408')}${btn('button_dark', 'Quit', 'home', 230)}</div>
    <div style="position:absolute;left:330px;top:390px">${ns('tooltip', 200, 44, '<span style="font:14px Georgia,serif;color:#f7edcf">Hold to focus</span>')}</div>
    ${has('portrait_hero') ? `<div style="position:absolute;left:420px;top:20px">${img('portrait_hero', 110, 110)}</div>` : ''}
  </div>`;
  await K.htmlShot(`<div style="position:relative;width:1190px;height:560px;background:linear-gradient(#86b8e0,#f3e2b8)">${left}${right}</div>`, 1190, 560, path.join(K.SHEETS, 'mock.png'));
}

async function sheetIcons(has) {
  const names = Object.keys(SPEC).filter(k => k.startsWith('icon_') && has(k));
  if (!names.length) return;
  const cols = 10, cw = 150, chh = 132, rows = Math.ceil(names.length / cols);
  for (const [bgName, bg] of [['parchment', BG.parch], ['dark', BG.dark]]) {
    const cells = names.map(nm => `<div style="width:${cw}px;height:${chh}px;display:flex;flex-direction:column;align-items:center;justify-content:space-between">
      <div style="display:flex;align-items:center;gap:8px;margin-top:6px">${img(nm, 96, 96)}${img(nm, 40, 40)}</div>
      <div style="font:10px sans-serif;color:${bgName === 'dark' ? '#cfd6e4' : '#4a3a2c'};margin-bottom:6px">${nm.replace('icon_', '')}</div></div>`).join('');
    await K.htmlShot(`<div style="background:${bg};width:${cols * cw}px;height:${rows * chh}px;display:grid;grid-template-columns:repeat(${cols},${cw}px)">${cells}</div>`, cols * cw, rows * chh, path.join(K.SHEETS, `icons_${bgName}.png`));
  }
}

async function sheetBrand(has) {
  if (has('logo')) {
    const row = bg => `<div style="background:${bg};display:flex;align-items:center;gap:16px;padding:12px;height:400px;box-sizing:border-box">${img('logo', 752, 376)}${img('logo', 320, 160)}<div style="display:flex;flex-direction:column;gap:10px">${img('logo', 160, 80)}${img('logo', 96, 48)}</div></div>`;
    await K.htmlShot(row(BG.dark) + row(BG.parch) + row('linear-gradient(#2e5c9e,#86b8e0 60%,#f3e2b8)'), 1300, 1200, path.join(K.SHEETS, 'logo.png'));
    await K.htmlShot(`<div style="background:${BG.grey}">${img('logo', 1024, 512)}</div>`, 1024, 512, path.join(K.SHEETS, 'logo_full.png'));
  }
  if (has('icon')) {
    const sq = (s, r) => img('icon', s, s, `border-radius:${r}px`), ci = s => img('icon', s, s, 'border-radius:50%');
    // safe-zone check: the central 80% (dashed square) and the 80% circle a round mask leaves
    const guide = s => `<div style="position:relative;width:${s}px;height:${s}px">${img('icon', s, s)}<div style="position:absolute;left:${s * 0.1}px;top:${s * 0.1}px;width:${s * 0.8}px;height:${s * 0.8}px;box-sizing:border-box;border:2px dashed #0f0"></div><div style="position:absolute;left:${s * 0.1}px;top:${s * 0.1}px;width:${s * 0.8}px;height:${s * 0.8}px;box-sizing:border-box;border:2px dashed #f0f;border-radius:50%"></div></div>`;
    await K.htmlShot(`<div style="background:#20242c;width:1000px;height:520px;display:flex;gap:20px;padding:10px;align-items:center">${guide(480)}${img('icon', 480, 480, 'border-radius:50%;clip-path:circle(40%)')}</div>`, 1000, 520, path.join(K.SHEETS, 'appicon_safe.png'));
    await K.htmlShot(`<div style="background:#20242c;width:1200px;height:560px;display:flex;align-items:center;gap:22px;padding:20px;box-sizing:border-box">${sq(512, 114)}<div style="display:flex;flex-direction:column;gap:18px">${sq(180, 40)}${sq(120, 27)}${sq(60, 13)}</div><div style="display:flex;flex-direction:column;gap:18px">${ci(180)}${ci(120)}${ci(60)}</div><div style="background:#f2f2f2;padding:20px;display:flex;flex-direction:column;gap:18px">${sq(120, 27)}${sq(60, 13)}${ci(60)}${sq(40, 9)}</div></div>`, 1200, 560, path.join(K.SHEETS, 'appicon.png'));
  }
  const bits = [];
  if (has('splash_arrow')) bits.push(`<div style="background:${BG.dark};padding:10px">${img('splash_arrow', 512, 128)}</div><div style="background:${BG.parch};padding:10px">${img('splash_arrow', 512, 128)}</div>`);
  if (has('portal')) bits.push(`<div style="background:#0b1020;padding:10px">${img('portal', 512, 512)}</div><div style="background:linear-gradient(#86b8e0,#5f8f3c);padding:10px">${img('portal', 512, 512)}</div><div style="background:#0b1020;padding:10px">${img('portal', 128, 128)}</div>`);
  if (bits.length) await K.htmlShot(`<div style="background:#444;width:1260px;height:700px;display:flex;flex-wrap:wrap;gap:8px;align-items:flex-start">${bits.join('')}</div>`, 1260, 700, path.join(K.SHEETS, 'splash_portal.png'));
}

async function sheetRound(has, prefix, file) {
  const names = Object.keys(SPEC).filter(k => k.startsWith(prefix) && has(k));
  if (!names.length) return;
  const cell = nm => `<div style="width:300px;height:300px;display:flex;flex-direction:column;align-items:center"><div style="display:flex;align-items:flex-end;gap:6px;margin-top:8px">${img(nm, 256, 256)}</div><div style="display:flex;gap:8px;align-items:center">${img(nm, 28, 28)}${label(nm)}</div></div>`;
  const small = nm => img(nm, 96, 96) + img(nm, 64, 64);
  const cols = 4, rows = Math.ceil(names.length / cols), W = cols * 300, H = rows * 300 + 120;
  await K.htmlShot(`<div style="width:${W}px;height:${H}px;background:linear-gradient(90deg,${T.parch} 0 50%,${T.ink} 50% 100%)"><div style="display:grid;grid-template-columns:repeat(${cols},300px)">${names.map(cell).join('')}</div><div style="display:flex;gap:6px;align-items:center;height:120px;padding-left:8px;background:${BG.grey}">${names.map(small).join('')}</div></div>`, W, H, path.join(K.SHEETS, file));
}

// ---------------------------------------------------------------- main
async function main() {
  const argv = process.argv.slice(2), onlyArg = argv.indexOf('--only');
  const only = onlyArg >= 0 ? argv[onlyArg + 1].split(',') : Object.keys(SECTIONS);
  const sheets = !argv.includes('--no-sheets'), namesArg = argv.indexOf('--names'), sheetsArg = argv.indexOf('--sheets');
  const names = namesArg >= 0 ? new Set(argv[namesArg + 1].split(',')) : null;
  if (sheetsArg >= 0) { K.SHEETS = path.resolve(argv[sheetsArg + 1]); fs.mkdirSync(K.SHEETS, { recursive: true }); }
  const written = new Set(); let problems = 0;
  for (const sec of only) {
    const items = SECTIONS[sec]();
    for (const [name, it] of Object.entries(items)) {
      if (names && !names.has(name)) continue;
      if (!(name in SPEC)) { console.log(`NOT IN SPEC: ${name}`); problems++; continue; }
      const s = it.svg();
      const m = s.match(/width="([\d.]+)" height="([\d.]+)"/);
      if (+m[1] !== SPEC[name][0] || +m[2] !== SPEC[name][1]) { console.log(`SVG SIZE MISMATCH ${name}: ${m[1]}x${m[2]} vs spec ${SPEC[name]}`); problems++; }
      await L.render(s, `UI/${name}.png`);
      written.add(name);
    }
  }
  const has = name => fs.existsSync(path.join(L.ROOT, 'UI', name + '.png'));

  // ---- checks
  // Contract check: every name in the UI section of ART_PIPELINE.md must exist at exactly its size.
  const chk = K.checkSpec('UI', SPEC);
  console.log('---- UI contract (name, required size, actual size)');
  const rows = Object.entries(SPEC).map(([nm, [w, h]]) => {
    const f = path.join(L.ROOT, 'UI', nm + '.png'), got = fs.existsSync(f) ? K.pngSize(f) : null;
    const ok = got && got[0] === w && got[1] === h;
    return `${ok ? 'OK ' : 'BAD'} ${(nm + (nm in SLICE ? ` [b${SLICE[nm]}]` : '')).padEnd(30)} ${(w + 'x' + h).padEnd(9)} ${got ? got.join('x') : 'missing'}`;
  });
  for (let i = 0; i < rows.length; i += 2) console.log(rows[i].padEnd(60) + (rows[i + 1] || ''));
  chk.lines.forEach(l => console.log(l)); problems += chk.bad;
  for (const [name, b] of Object.entries(SLICE)) if (has(name)) {
    const d = K.sliceDelta(path.join(L.ROOT, 'UI', name + '.png'), b);
    if (d > 4) { console.log(`9-SLICE NOT FLAT ${name}: stretch band varies by ${d}/255`); problems++; }
  }
  console.log(`9-slice stretch bands uniform: ${Object.keys(SLICE).filter(has).length}/${Object.keys(SLICE).length} frames`);
  if (has('icon')) {
    const a = K.alphaStats(path.join(L.ROOT, 'UI/icon.png'));
    console.log(`app icon opaque: min alpha ${a.min}`); if (a.min < 255) { console.log('APP ICON HAS TRANSPARENCY'); problems++; }
  }
  for (const nm of Object.keys(SPEC).filter(k => /^(icon_|era_|portrait_|logo|splash|portal)/.test(k) && has(k))) {
    // nothing may touch the canvas edge (clipped outlines), and nothing may be empty
    const { p, max } = K.alphaStats(path.join(L.ROOT, 'UI', nm + '.png')); let edge = 0;
    for (let x = 0; x < p.w; x++) edge = Math.max(edge, p.px(x, 0)[3], p.px(x, p.h - 1)[3]);
    for (let y = 0; y < p.h; y++) edge = Math.max(edge, p.px(0, y)[3], p.px(p.w - 1, y)[3]);
    if (max === 0) { console.log(`EMPTY ${nm}`); problems++; }
    if (edge > 8) { console.log(`TOUCHES EDGE ${nm}: alpha ${edge} on the canvas border`); problems++; }
  }
  console.log(`rendered this run: ${written.size}; problems: ${problems}`);

  if (sheets) {
    await sheetFrames(has); await sheetMock(has); await sheetIcons(has); await sheetBrand(has);
    await sheetRound(has, 'era_', 'seals.png'); await sheetRound(has, 'portrait_', 'portraits.png');
    console.log('sheets -> ' + K.SHEETS);
  }
  await L.close();
  if (problems) process.exitCode = 1;
}
main().catch(e => { console.error(e); process.exit(1); });
