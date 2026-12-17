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
// Frames are drawn at 2× (FRAME_SCALE): SLICE is the border in file pixels, so 64 here is the runtime's 32.
const FRAME_SCALE = 2;
const SLICE = { panel: 64, panel_dark: 64, button: 64, button_gold: 64, button_red: 64, button_dark: 64, chip: 56, bar_bg: 28, bar_fill: 28, tooltip: 40, keyline: 64 };
const SPEC = {
  panel: [192, 192], panel_dark: [192, 192], button: [192, 192], button_gold: [192, 192], button_red: [192, 192], button_dark: [192, 192],
  chip: [128, 128], bar_bg: [128, 64], bar_fill: [128, 64], tooltip: [128, 128], keyline: [192, 192],
  logo: [1024, 512], icon: [1024, 1024], splash_arrow: [512, 128], portal: [512, 512], seal: [256, 256], rule_arrow: [720, 48],
  portrait_hero: [256, 256], portrait_narrator: [256, 256],
};
const ICON_NAMES = ['coin', 'star', 'star_empty', 'lock', 'pause', 'play', 'settings', 'replay', 'share', 'home', 'shop', 'relic', 'focus', 'quiver', 'check', 'cross', 'ad', 'daily', 'trophy', 'music', 'sound', 'vibrate', 'next', 'back', 'retry', 'info', 'bow', 'outfit', 'trail', 'crown', 'warranty', 'upgrade', 'timeline',
  ...ARROWS.map(a => 'arrow_' + a),
  'up_quiver', 'up_power', 'up_penetration', 'up_steering', 'up_focus', 'up_regen', 'up_slots',
  'type_assassination', 'type_rescue', 'type_ambush', 'type_siege', 'type_hunt', 'type_sabotage', 'type_boss'];
for (const i of ICON_NAMES) SPEC['icon_' + i] = [96, 96];
for (const e of ERAS) { SPEC['era_' + e] = [256, 256]; SPEC['portrait_' + e] = [256, 256]; }

// ---------------------------------------------------------------- review sheets
const BG = { parch: T.parch, dark: T.ink, grey: 'repeating-conic-gradient(#7f8c98 0 25%,#6d7a86 0 50%) 0 0/24px 24px' };
const img = (name, w, h, extra = '') => `<img src="${K.dataUri('UI/' + name + '.png')}" style="width:${w}px;height:${h}px;${extra}">`;
const label = s => `<div style="font:11px sans-serif;color:#fff;background:#222c;padding:2px 5px;display:inline-block">${s}</div>`;

// Frames and the mock are shown at runtime size (half the 2× file), over a bright backdrop and over a
// raised panel, the two things every frame has to sit on.
const BACKDROP = 'linear-gradient(#2e5c9e,#86b8e0 55%,#c9d9a0 75%,#5f8f3c 76%,#4a7a30)';
const ns9 = (name, w, h, extra = '') => K.nineSlice('UI/' + name + '.png', SLICE[name] / FRAME_SCALE, w, h, extra, SLICE[name]);
const fontCss = () => ['Almendra-Bold', 'AlegreyaSans-ExtraBold', 'AlegreyaSans-Medium'].map(fnt =>
  `@font-face{font-family:'${fnt}';src:url(data:font/ttf;base64,${fs.readFileSync(path.join(path.dirname(L.ROOT), 'Fonts', fnt + '.ttf')).toString('base64')})}`).join('');
/** A white glyph tinted the way UiKit tints it. */
const glyph = (name, size, colour) => `<div style="width:${size}px;height:${size}px;flex:none;background:${colour};-webkit-mask:url(${K.dataUri('UI/icon_' + name + '.png')}) center/contain no-repeat"></div>`;

async function sheetFrames(has) {
  const names = Object.keys(SLICE).filter(has);
  const cell = name => {
    const bar = name.startsWith('bar_'), [w, h] = [SPEC[name][0] / FRAME_SCALE, SPEC[name][1] / FRAME_SCALE];
    const sizes = bar ? [[420, 30], [160, 26]] : [[420, 130], [130, 130], [260, 84]];
    const row = bg => `<div style="display:flex;gap:16px;align-items:center;padding:14px;background:${bg}">${img(name, w, h)}${sizes.map(([sw, sh]) => ns9(name, sw, sh, name === 'chip' ? 'filter:brightness(0.12) opacity(0.82)' : '')).join('')}</div>`;
    return `<div style="outline:1px solid #5a6672">${label(`${name} ${SPEC[name].join('x')} b${SLICE[name]} (runtime ${w}x${h} b${SLICE[name] / FRAME_SCALE})`)}${row(BACKDROP)}${row('#141a26')}</div>`;
  };
  const H = names.length * 330;
  await K.htmlShot(`<div style="background:#20242c;width:1200px;display:flex;flex-direction:column;gap:6px">${names.map(cell).join('')}</div>`, 1200, H, path.join(K.SHEETS, 'frames.png'));
}

/** A mocked-up dialog and a row of buttons: the fastest way to see whether frames, glyphs and type belong together. */
async function sheetMock(has) {
  const need = ['panel', 'panel_dark', 'button', 'button_gold', 'button_red', 'button_dark', 'chip', 'bar_bg', 'bar_fill', 'tooltip'];
  if (!need.every(has)) return;
  // frameCss styles the frame layer only (a chip is tinted at runtime; a CSS filter stands in for that here).
  const box = (name, w, h, inner = '', frameCss = '') => `<div style="position:relative;width:${w}px;height:${h}px;flex:none"><div style="position:absolute;inset:0;${frameCss}">${ns9(name, w, h)}</div><div style="position:absolute;inset:0;display:flex;align-items:center;justify-content:center;gap:12px;font:30px 'AlegreyaSans-ExtraBold'">${inner}</div></div>`;
  const btn = (kind, text, icon, w = 260, h = 84) => {
    const ink = kind === 'button_gold' ? '#2a1b12' : '#f4efe4';
    return box(kind, w, h, `${icon ? glyph(icon, 40, ink) : ''}<span style="color:${ink}">${text}</span>`);
  };
  const meter = (frac, tint, w = 360) => `<div style="position:relative;width:${w}px;height:28px">${ns9('bar_bg', w, 28)}<div style="position:absolute;left:3px;top:3px;width:${Math.round((w - 6) * frac)}px;height:22px;border-radius:11px;background:${tint}"></div></div>`;
  const body = `<div style="position:absolute;left:40px;top:40px">${box('panel', 1000, 560)}
    <div style="position:absolute;left:48px;top:40px;font:58px 'AlegreyaSans-ExtraBold';color:#e8c060">Contract Fulfilled</div>
    <div style="position:absolute;left:50px;top:112px;font:28px 'AlegreyaSans-Medium';color:#f4efe4b8">A Modest Proposal · Medieval Mayhem</div>
    <div style="position:absolute;left:48px;top:170px;display:flex;gap:16px">${img('icon_star', 110, 110)}${img('icon_star', 110, 110)}${img('icon_star_empty', 110, 110)}</div>
    <div style="position:absolute;left:470px;top:180px;display:flex;gap:14px;align-items:center">${img('icon_coin', 48, 48)}<span style="font:40px 'AlegreyaSans-ExtraBold';color:#f4efe4">+240</span></div>
    <div style="position:absolute;left:470px;top:250px;display:flex;flex-direction:column;gap:10px">${meter(0.72, '#e8c060')}${meter(0.3, '#73d0ff')}</div>
    <div style="position:absolute;left:48px;top:330px">${box('panel_dark', 904, 96, `<span style="font:26px 'AlegreyaSans-Medium';color:#f4efe4">Arrows used <b>3</b> · Eliminations <b>2</b> · Longest shot <b>41 m</b></span>`)}</div>
    <div style="position:absolute;left:48px;top:450px;display:flex;gap:16px">${btn('button', 'Replay', 'replay', 200)}${btn('button', 'Retry', 'retry', 200)}${btn('button_dark', '', 'home', 84)}${btn('button_red', '', 'cross', 84)}${btn('button_gold', 'Next contract', 'next', 290)}</div>
  </div>`;
  const side = `<div style="position:absolute;left:1080px;top:40px;display:flex;flex-direction:column;gap:16px">
    ${box('button_dark', 96, 96, glyph('settings', 52, '#f4efe4'))}
    ${box('chip', 300, 84, `${img('icon_coin', 52, 52)}<span style="color:#f4efe4">12,480</span>`, 'filter:brightness(0.07) opacity(0.8)')}
    ${box('tooltip', 300, 84, `<span style="font:26px 'AlegreyaSans-Medium';color:#2a1b12">Halt! Probably.</span>`)}
    <div style="display:flex;flex-wrap:wrap;gap:10px;width:300px">${['play', 'pause', 'back', 'next', 'home', 'retry', 'replay', 'settings', 'share', 'shop', 'info', 'check', 'cross', 'lock', 'music', 'sound', 'vibrate', 'daily', 'trophy', 'bow', 'outfit', 'trail', 'ad', 'quiver', 'upgrade', 'timeline', 'crown'].map(i => glyph(i, 40, '#f4efe4')).join('')}</div>
    <div style="display:flex;flex-wrap:wrap;gap:10px;width:300px">${['type_assassination', 'type_rescue', 'type_ambush', 'type_siege', 'type_hunt', 'type_sabotage', 'type_boss'].map(i => glyph(i, 40, '#e8c060')).join('')}</div>
  </div>`;
  await K.htmlShot(`<style>${fontCss()}</style><div style="position:relative;width:1420px;height:640px;background:${BACKDROP}">${body}${side}</div>`, 1420, 640, path.join(K.SHEETS, 'mock.png'));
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
  if (has('seal')) bits.push(`<div style="background:#141a26;padding:10px;display:flex;gap:10px;align-items:center">${img('seal', 256, 256)}${img('seal', 96, 96)}${img('seal', 48, 48)}</div><div style="background:${BG.parch};padding:10px">${img('seal', 128, 128)}</div>`);
  if (has('rule_arrow')) bits.push(`<div style="background:#141a26;padding:16px;display:flex;flex-direction:column;gap:14px"><div style="width:360px;height:24px;background:#edc265;-webkit-mask:url(${K.dataUri('UI/rule_arrow.png')}) center/contain no-repeat"></div><div style="width:240px;height:16px;background:#edc265;-webkit-mask:url(${K.dataUri('UI/rule_arrow.png')}) center/contain no-repeat"></div></div>`);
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
