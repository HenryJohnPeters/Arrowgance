// Main-menu mock-up from the real UI art, laid out with the coordinates in Game/UI/Menus.cs
// (MainMenuScreen, with WarrantUi.MenuCard and CoinPurse) on the 1920×1080 reference canvas.
// Not an engine screenshot: the browser sets the type, so best-fit sizes can differ slightly.
//   node tools/art/preview_menu.cjs <out.png> [eraId]
//
// Unity's At(ax, ay, x, y, w, h) puts the pivot at the anchor and measures y upwards, which is
// CSS left/bottom; Fill(l, b, r, t) is CSS inset; a 9-sliced frame is a border-image whose slice is
// in file pixels (frames are drawn at 2×) and whose width is the logical border.
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const W = 1920, H = 1080, era = process.argv[3] || 'medieval';
const SKY = { medieval: ['2E5C9E', '86B8E0', 'F3E2B8'], west: ['3A6AA8', 'F0A860', 'FFE0A0'], future: ['081428', '183C6C', '40C8D8'] }[era];

const file = rel => path.join(L.ROOT, rel + '.png');
const dims = rel => { const b = fs.readFileSync(file(rel)); return [b.readUInt32BE(16), b.readUInt32BE(20)]; };
const uris = {};
const uri = rel => (uris[rel] = uris[rel] || 'data:image/png;base64,' + fs.readFileSync(file(rel)).toString('base64'));
const fontFace = (name, f) => `@font-face{font-family:${name};src:url(data:font/ttf;base64,${fs.readFileSync(path.join(path.dirname(L.ROOT), 'Fonts', f)).toString('base64')})}`;

// Colours from UiKit.
const INK = '#1F170F', CREAM = '#F4EFE4', SOFT = 'rgba(244,239,228,0.66)', GOLD = '#EDC265', CORAL = '#F47C6C';
const ink = a => `rgba(31,23,15,${a})`, gold = a => `rgba(237,194,101,${a})`, cream = a => `rgba(244,239,228,${a})`;

const at = (ax, ay, x, y, w, h) => `position:absolute;left:calc(${ax * 100}% + ${x - ax * w}px);bottom:calc(${ay * 100}% + ${y - ay * h}px);width:${w}px;height:${h}px;`;
const fill = (l = 0, b = 0, r = 0, t = 0) => `position:absolute;left:${l}px;bottom:${b}px;right:${r}px;top:${t}px;`;
const box = (pos, inner = '', extra = '') => `<div style="${pos}${extra}">${inner}</div>`;

const LOGICAL = { chip: 64, tooltip: 64, bar_bg: 64, bar_fill: 64 };
const frame = (name, border, pos, inner = '') => {
  const scale = Math.max(1, Math.round(dims('UI/' + name)[0] / (LOGICAL[name] || 96)));
  return box(pos, box(fill(), '', `border:${border}px solid transparent;box-sizing:border-box;border-image:url(${uri('UI/' + name)}) ${border * scale} fill / ${border}px stretch;`) + inner);
};
const glyph = (name, colour, pos) => box(pos, '', `background:${colour};-webkit-mask:url(${uri('UI/' + name)}) center/contain no-repeat;mask:url(${uri('UI/' + name)}) center/contain no-repeat;`);
const picture = (name, pos) => `<img src="${uri('UI/' + name)}" style="${pos}object-fit:contain">`;
const disc = (colour, pos, inner = '') => box(pos, inner, `border-radius:50%;background:${colour};`);
const JUSTIFY = { left: 'flex-start', center: 'center', right: 'flex-end' };
const text = (s, size, colour, family, pos, align = 'center', valign = 'center') =>
  box(pos, s, `display:flex;align-items:${valign === 'top' ? 'flex-start' : 'center'};justify-content:${JUSTIFY[align]};text-align:${align};font:${size}px/${1.05} ${family};color:${colour};white-space:${valign === 'top' ? 'normal' : 'pre'};`);
const caps = s => [...s.toUpperCase()].join(' ');   // UiKit.Caps: a space between letters, so three between words

// ---------------------------------------------------------------- backdrop (Backdrop.Create, no dim)
let s = box(fill(), '', `background:linear-gradient(to top,#${SKY[2]},#${SKY[1]} 50%,#${SKY[0]});`);
[['far', 0.62], ['mid', 0.5], ['near', 0.36]].forEach(([k, hf], i) => {
  const rel = `Backgrounds/${era}_${k}`, [iw, ih] = dims(rel), h = H * hf, tw = iw * (h / ih);
  for (let x = -((i * 377) % tw); x < W; x += tw) s += `<img src="${uri(rel)}" style="position:absolute;left:${x}px;bottom:0;width:${tw}px;height:${h}px${i === 0 ? ';opacity:0.9' : ''}">`;
});
// Scrims (UiKit.Scrim): shade fading to nothing by smoothstep over the extent.
const ramp = (alpha, dir) => `linear-gradient(${dir},${Array.from({ length: 13 }, (_, i) => { const k = i / 12; return `rgba(5,8,14,${(alpha * (1 - k * k * (3 - 2 * k))).toFixed(3)}) ${(k * 100).toFixed(1)}%`; }).join(',')})`;
s += box(at(0, 0, 0, 0, 1180, H), '', `background:${ramp(0.85, 'to right')};`);
s += box(at(0, 0, 0, 0, W, 240), '', `background:${ramp(0.5, 'to top')};`);

// ---------------------------------------------------------------- MainMenuScreen.Build
const Left = 96, Measure = 656, ColumnBottom = 110, logoW = Measure * 1024 / 840;
s += picture('logo', at(0, 0, Left - (logoW - Measure) / 2, ColumnBottom + 398, logoW, logoW / 2));
s += frame('button_dark', 32, at(1, 1, -352, -32, 88, 88), glyph('icon_settings', CREAM, at(0.5, 0.5, 0, 0, 44, 44)));
s += frame('button_dark', 32, at(1, 1, -36, -32, 300, 88),                                       // CoinPurse
  picture('icon_coin', at(0, 0.5, 18, 0, 52, 52)) + text('12,480', 36, CREAM, 'AX', fill(84, 0, 28, 0), 'right'));

let col = '';
col += frame('button_gold', 32, at(0.5, 1, 0, 0, Measure, 132),                                    // ContinueButton
  disc(ink(0.12), at(0, 0.5, 28, 0, 76, 76)) + glyph('icon_play', INK, at(0, 0.5, 52, 0, 34, 34)) +
  text('Continue', 46, INK, 'AX', fill(128, 54, 24, 14), 'left') +
  text('Medieval Mayhem  ·  7. Fire Sale', 24, ink(0.72), 'AM', fill(130, 22, 24, 78), 'left'));
const gap = 16, tileW = (Measure - gap * 3) / 4;
[['Timeline', 'icon_timeline'], ['Armoury', 'icon_bow'], ['Daily', 'icon_daily'], ['Records', 'icon_trophy']].forEach(([label, icon], i) =>
  col += frame('button', 32, at(0, 1, (tileW + gap) * i, -148, tileW, 132),                       // UiKit.Tile
    glyph(icon, CREAM, at(0.5, 1, 0, -20, 50, 50)) + text(label, 28, CREAM, 'AX', 'position:absolute;left:8px;right:8px;bottom:14px;height:38px;') +
    (label === 'Daily' ? disc(CORAL, at(1, 1, -14, -14, 22, 22)) : '')));                         // MainMenuScreen.Badge
col += frame('button_dark', 32, at(0.5, 1, 0, -296, Measure, 84),
  glyph('icon_shop', CREAM, at(0, 0.5, 22, 0, 46, 46)) + text('Tailor &amp; Trader', 30, CREAM, 'AX', fill(74, 6, 20, 6)));
s += box(at(0, 0, Left, ColumnBottom, Measure, 380), col);

// WarrantUi.MenuCard, as a free player sees it.
s += frame('panel', 32, at(1, 0.5, -40, 60, 580, 300),
  box(fill(10, 10, 10, 10), '', `border:1.5px solid ${gold(0.22)};border-radius:16px;`) +            // UiKit.Keyline
  picture('seal', at(0, 1, 22, -22, 104, 104)) +
  text(caps('Royal Warrant'), 20, GOLD, 'AX', at(0, 1, 140, -34, 410, 30), 'left') +
  text('The full game', 42, CREAM, 'AL', at(0, 1, 138, -60, 420, 60), 'left') +
  text('All 7 eras, no adverts, double coins and a royal bow.', 24, SOFT, 'AM', at(0, 1, 32, -138, 516, 64), 'left', 'top') +
  frame('button_gold', 32, at(0.5, 0, 0, 26, 516, 84), glyph('icon_crown', INK, at(0, 0.5, 22, 0, 46, 46)) + text('Unlock  ·  $4.99', 32, INK, 'AX', fill(74, 6, 20, 6))));

// Progress: the glass stats pill (UiKit.Stats in a ContentSizeFitter), and the tagline above it.
const stat = (icon, t) => `<img src="${uri('UI/' + icon)}" style="width:36px;height:36px;object-fit:contain"><span style="font:28px AX;color:${CREAM}">${t}</span>`;
s += frame('button_dark', 32, 'position:absolute;right:36px;bottom:40px;height:64px;',
  `<div style="position:relative;height:64px;display:flex;align-items:center;gap:8px;padding:0 26px 0 22px;white-space:nowrap">${stat('icon_star', '17 / 360')}` +
  `<div style="width:22px;display:flex;justify-content:center"><div style="width:2px;height:31px;background:${cream(0.22)}"></div></div>${stat('icon_relic', '4 relics')}</div>`);
s += text(caps('Fire recklessly.  Steer responsibly.'), 22, cream(0.72), 'AX', at(1, 0, -44, 118, 1000, 36), 'right');

const html = `<div style="position:relative;width:${W}px;height:${H}px;overflow:hidden"><svg width="${W}" height="${H}" style="display:none"></svg>` +
  `<style>${fontFace('AX', 'AlegreyaSans-ExtraBold.ttf')}${fontFace('AM', 'AlegreyaSans-Medium.ttf')}${fontFace('AL', 'Almendra-Bold.ttf')}</style>${s}</div>`;
(async () => { await L.render(html, path.resolve(process.argv[2])); await L.close(); console.log(process.argv[2]); })();
