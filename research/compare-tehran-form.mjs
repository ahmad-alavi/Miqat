import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const reference = JSON.parse(readFileSync(new URL('./tehran-prayer-form.json', import.meta.url), 'utf8'));
const project = fileURLToPath(new URL('../src/Miqat.Console', import.meta.url));

function readConsole(date, options) {
  const output = execFileSync('dotnet', ['run', '--no-build', '--project', project, '--',
    reference.city, 'sh:' + date, ...options], { encoding: 'utf8' });
  return new Map([...output.matchAll(/^(Fajr|Sunrise|Dhuhr|Sunset|Maghrib)\s+(\d\d:\d\d(?::\d\d)?)\s*$/gm)]
    .map(match => [match[1], match[2]]));
}

function seconds(clock) {
  if (!clock) throw new Error('Missing clock value in reference or console output');
  const [h, m, s = 0] = clock.split(':').map(Number);
  return h * 3600 + m * 60 + s;
}

const comparisons = [];
for (const { persianDate, ...events } of reference.rows) {
  const precise = readConsole(persianDate, ['--seconds']);
  const displayed = readConsole(persianDate, []);
  for (const [event, official] of Object.entries(events)) {
    const formSeconds = seconds(official);
    comparisons.push({
      persianDate, event, official, console: precise.get(event),
      secondsDelta: seconds(precise.get(event)) - formSeconds,
      minutesDelta: seconds(displayed.get(event)) / 60 - Math.round(formSeconds / 60),
    });
  }
}
console.table(comparisons);
console.log('Exact at seconds:', comparisons.filter(r => r.secondsDelta === 0).length, '/', comparisons.length);
console.log('Exact at rounded minutes:', comparisons.filter(r => r.minutesDelta === 0).length, '/', comparisons.length);
