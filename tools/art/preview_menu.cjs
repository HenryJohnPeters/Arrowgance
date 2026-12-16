// Main-menu mock-up from the real UI art, laid out with the coordinates in Game/UI/Menus.cs
// (MainMenuScreen) on a 1920×1080 reference canvas. Not an engine screenshot.
//   node tools/art/preview_menu.cjs <out.png> [eraId]
const fs = require('node:fs');
const path = require('node:path');
const L = require('./lib.cjs');
const W = 1920, H = 1080, era = process.argv[3] || 'medieval';
const ERA = { medieval: ['2E5C9E', '86B8E0', 'F3E2B8', 'D7E4EC'], west: ['3A6AA8', 'F0A860', 'FFE0A0', 'F8D8B0'], future: ['081428', '183C6C', '40C8D8', '2C6A90'] }[era];
const defs = []; let n = 0;
const img = rel => { const f = path.join(L.ROOT, rel + '.png'); const b = fs.readFileSync(f); const id = 'm' + (n++); const w = b.readUInt32BE(16), h = b.readUInt32BE(20); defs.push(`<image id="${id}" width="${w}" height="${h}" href="data:image/png;base64,${b.toString('base64')}"/>`); return { id, w, h }; };
const nine = (name, x, y, w, h, b = 32) => { const im = img('UI/' + name); let s = ''; const xs = [0, b, im.w - b, im.w], ys = [0, b, im.h - b, im.h], dx = [x, x + b, x + w - b, x + w], dy = [y, y + b, y + h - b, y + h];
  for (let i = 0; i < 3; i++) for (let j = 0; j < 3; j++) s += `<svg x="${dx[i]}" y="${dy[j]}" width="${dx[i + 1] - dx[i]}" height="${dy[j + 1] - dy[j]}" viewBox="${xs[i]} ${ys[j]} ${xs[i + 1] - xs[i]} ${ys[j + 1] - ys[j]}" preserveAspectRatio="none"><use href="#${im.id}"/></svg>`; return s; };
const icon = (name, x, y, s) => { const im = img('UI/' + name); return `<use href="#${im.id}" transform="translate(${x} ${y}) scale(${s / im.w})"/>`; };
const font = f => fs.readFileSync(path.join(path.dirname(L.ROOT), 'Fonts', f)).toString('base64');
const css = `<style>@font-face{font-family:Almendra;src:url(data:font/ttf;base64,${font('Almendra-Bold.ttf')})}@font-face{font-family:AX;src:url(data:font/ttf;base64,${font('AlegreyaSans-ExtraBold.ttf')})}@font-face{font-family:AM;src:url(data:font/ttf;base64,${font('AlegreyaSans-Medium.ttf')})}</style>`;
let s = `<rect width="${W}" height="${H}" fill="url(#sky)"/>`;
defs.push(L.linearGradient('sky', [[0, '#' + ERA[0]], [0.5, '#' + ERA[1]], [1, '#' + ERA[2]]]));
// Backdrop: three parallax layers anchored to the bottom (Backdrop.Create: 62% / 50% / 36% of the height).
[['far', 0.62], ['mid', 0.5], ['near', 0.36]].forEach(([k, hf], i) => { const im = img(`Backgrounds/${era}_${k}`); const h = H * hf, sc = h / im.h, tw = im.w * sc;
  for (let x = -((i * 377) % tw); x < W; x += tw) s += `<use href="#${im.id}" transform="translate(${x} ${H - h}) scale(${sc})"${i === 0 ? ' opacity="0.9"' : ''}/>`; });
const logo = img('UI/logo'); s += `<use href="#${logo.id}" transform="translate(70 30) scale(${860 / 1024})"/>`;
// Coin purse and settings (top right).
s += `<rect x="${W - 350}" y="30" width="320" height="96" rx="48" fill="rgba(26,20,15,0.85)" stroke="#2a1b12" stroke-width="3"/>` + icon('icon_coin', W - 336, 43, 70) + `<text x="${W - 56}" y="96" font-family="AX" font-size="40" fill="#e8c060" text-anchor="end">12,480</text>`;
s += nine('button_dark', W - 474, 26, 104, 104) + icon('icon_settings', W - 456, 44, 68);
// Button column (bottom left, 620 × 560 at (90, 70)).
const bx = 90, by = H - 70 - 560;
const label = (t, x, y, sz, col) => `<text x="${x}" y="${y}" font-family="AX" font-size="${sz}" fill="${col}" text-anchor="middle">${t}</text>`;
s += nine('button_gold', bx, by, 620, 150) + icon('icon_play', bx + 22, by + 44, 64) + label('Continue', bx + 330, by + 82, 54, '#2a1b12') + `<text x="${bx + 330}" y="${by + 124}" font-family="AM" font-size="26" fill="rgba(42,27,18,0.75)" text-anchor="middle">Medieval Mayhem · 7. Fire Sale</text>`;
const btn = (t, ic, x, y, w, style = 'button') => nine(style, x, y, w, style === 'button_dark' ? 110 : 120) + icon(ic, x + 18, y + (style === 'button_dark' ? 26 : 32), 56) + label(t, x + w / 2 + 28, y + (style === 'button_dark' ? 70 : 76), 40, '#f4efe4');
s += btn('Timeline', 'icon_trophy', bx, by + 170, 300) + btn('Armoury', 'icon_bow', bx + 320, by + 170, 300);
s += btn('Daily', 'icon_daily', bx, by + 310, 300) + btn('Records', 'icon_star', bx + 320, by + 310, 300);
s += `<circle cx="${bx + 296}" cy="${by + 314}" r="20" fill="#c8352c" stroke="#2a1b12" stroke-width="3"/>`;
s += btn('Tailor & Trader', 'icon_shop', bx, by + 450, 620, 'button_dark');
s += `<text x="${W - 40}" y="${H - 104}" font-family="Almendra" font-size="40" fill="#f4efe4" text-anchor="end" style="paint-order:stroke;stroke:rgba(0,0,0,0.45);stroke-width:5px">Fire recklessly. Steer responsibly.</text>`;
s += `<text x="${W - 40}" y="${H - 44}" font-family="AX" font-size="34" fill="#f4efe4" text-anchor="end" style="paint-order:stroke;stroke:rgba(0,0,0,0.45);stroke-width:5px">17 / 360 ★     4 relics</text>`;
(async () => { await L.render(`<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}"><defs>${css}${defs.join('')}</defs>${s}</svg>`, path.resolve(process.argv[2])); await L.close(); console.log(process.argv[2]); })();
