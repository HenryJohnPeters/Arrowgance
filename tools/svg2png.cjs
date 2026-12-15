// Rasterises SVG files to PNG with headless Chromium (Playwright).
//   node tools/svg2png.cjs out/medieval_07.svg [more.svg ...]   -> writes .png next to each
const { chromium } = require('playwright');
const { readFileSync } = require('node:fs');
(async () => {
const files = process.argv.slice(2);
const browser = await chromium.launch();
const page = await browser.newPage();
for (const f of files) {
  const svg = readFileSync(f, 'utf8');
  const m = svg.match(/width='([\d.]+)' height='([\d.]+)'/) || svg.match(/width="([\d.]+)" height="([\d.]+)"/);
  const w = Math.ceil(parseFloat(m[1])), h = Math.ceil(parseFloat(m[2]));
  await page.setViewportSize({ width: w, height: h });
  await page.setContent(`<html><body style="margin:0;background:transparent">${svg}</body></html>`);
  await page.screenshot({ path: f.replace(/\.svg$/, '.png'), omitBackground: true, clip: { x: 0, y: 0, width: w, height: h } });
  console.log(f.replace(/\.svg$/, '.png'));
}
await browser.close();
})();
