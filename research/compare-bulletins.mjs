// Offline comparison for the archived Iranian bulletins (UTC+03:30 on the sampled dates).
// Sources and conventions are documented in RESEARCH.md.
import { readFileSync } from 'node:fs';

const cases = JSON.parse(readFileSync(new URL('../tests/Miqat.Tests/ReferenceData/irib-prayer-times.json', import.meta.url), 'utf8'));
const { cities } = JSON.parse(readFileSync(new URL('./iranian-city-sample.json', import.meta.url), 'utf8'));
const profiles = [
  { name: 'Tehran', fajr: 17.7, maghrib: 4.5, nightEndsAtDawn: true },
  { name: 'Jafari', fajr: 16, maghrib: 4, nightEndsAtDawn: true },
  { name: 'MWL', fajr: 18, maghrib: 0.833, nightEndsAtDawn: false },
  { name: 'ISNA', fajr: 15, maghrib: 0.833, nightEndsAtDawn: false },
];
const rad = Math.PI / 180;
const offsetMinutes = 210;

function solarPosition(daysSinceJ2000) {
  const anomaly = (357.529 + 0.98560028 * daysSinceJ2000) * rad;
  const meanLongitude = (280.459 + 0.98564736 * daysSinceJ2000) % 360;
  const longitude = (meanLongitude + 1.915 * Math.sin(anomaly) + 0.020 * Math.sin(2 * anomaly)) * rad;
  const tilt = (23.439 - 0.00000036 * daysSinceJ2000) * rad;
  const ascension = Math.atan2(Math.cos(tilt) * Math.sin(longitude), Math.cos(longitude)) / rad;
  const equationMinutes = 4 * ((meanLongitude - ascension + 540) % 360 - 180);
  return { equationMinutes, declination: Math.asin(Math.sin(tilt) * Math.sin(longitude)) };
}

function dayEvents(utcDay, latitude, longitude, profile) {
  const phi = latitude * rad;
  function solve(depression, direction) {
    let minutes = 720;
    for (let iteration = 0; iteration < 4; iteration++) {
      const { equationMinutes, declination } = solarPosition(utcDay + (minutes - offsetMinutes) / 1440);
      const noon = 720 + offsetMinutes - 4 * longitude - equationMinutes;
      if (direction === 0) {
        minutes = noon;
      } else {
        const cosine = (-Math.sin(depression * rad) - Math.sin(phi) * Math.sin(declination))
          / (Math.cos(phi) * Math.cos(declination));
        minutes = noon + direction * 4 * Math.acos(cosine) / rad;
      }
    }
    return minutes;
  }
  return {
    fajr: solve(profile.fajr, -1), sunrise: solve(0.833, -1), dhuhr: solve(0, 0),
    sunset: solve(0.833, 1), maghrib: solve(profile.maghrib, 1),
  };
}

function clockMinutes(time) {
  const [hours, minutes, seconds = 0] = time.split(':').map(Number);
  return hours * 60 + minutes + seconds / 60;
}

const mean = values => values.reduce((sum, value) => sum + value, 0) / values.length;
const results = [];
const tehranMismatches = [];
for (const profile of profiles) {
  const errors = [];
  const dawnErrors = [];
  const eveningErrors = [];
  let exactAtPublishedPrecision = 0;
  for (const row of cases) {
    const city = cities.find(candidate => candidate.name === row.city && candidate.timeZone === row.timeZone);
    if (!city) throw new Error('Missing reference city for ' + row.city + ' in ' + row.timeZone);
    const day = (Date.parse(row.date + 'T00:00:00Z') - Date.UTC(2000, 0, 1, 12)) / 86400000;
    const events = dayEvents(day, city.latitude, city.longitude, profile);
    const tomorrow = dayEvents(day + 1, city.latitude, city.longitude, profile);
    const end = profile.nightEndsAtDawn ? tomorrow.fajr : tomorrow.sunrise;
    events.islamicMidnight = ((events.sunset + 1440 + end) / 2) % 1440;
    for (const [event, time] of Object.entries(row.expected)) {
      const delta = Math.abs(events[event] - clockMinutes(time));
      const error = Math.min(delta, 1440 - delta);
      if (!Number.isFinite(error)) throw new Error('Invalid result for ' + row.date + ' ' + event);
      const unitsPerMinute = time.length === 8 ? 60 : 1;
      const difference = Math.round(events[event] * unitsPerMinute) - Math.round(clockMinutes(time) * unitsPerMinute);
      if (difference === 0) {
        exactAtPublishedPrecision++;
      } else if (profile.name === 'Tehran') {
        tehranMismatches.push({ city: row.city, date: row.date, event, announced: time, difference,
          unit: unitsPerMinute === 60 ? 'seconds' : 'minutes' });
      }
      errors.push(error);
      if (event === 'fajr') dawnErrors.push(error);
      if (event === 'maghrib') eveningErrors.push(error);
    }
  }
  results.push({
    profile: profile.name, values: errors.length, fajr: mean(dawnErrors).toFixed(2),
    maghrib: mean(eveningErrors).toFixed(2), fajrAndMaghrib: mean([...dawnErrors, ...eveningErrors]).toFixed(2),
    allEvents: mean(errors).toFixed(2), exactAtPublishedPrecision,
  });
}
console.table(results);
console.table(tehranMismatches);

// Keep the original multi-event benchmark separate from the targeted midnight study.
const additional = JSON.parse(readFileSync(new URL('./additional-midnights.json', import.meta.url), 'utf8'));
const midnightCases = cases.filter(row => row.expected.islamicMidnight).map(row => ({
  city: row.city, date: row.date, midnight: row.expected.islamicMidnight,
})).concat(additional);
const midnightResults = midnightCases.map(row => {
  const city = cities.find(candidate => candidate.name === row.city);
  const day = (Date.parse(row.date + 'T00:00:00Z') - Date.UTC(2000, 0, 1, 12)) / 86400000;
  const profile = profiles.find(candidate => candidate.name === 'Tehran');
  const today = dayEvents(day, city.latitude, city.longitude, profile);
  const tomorrow = dayEvents(day + 1, city.latitude, city.longitude, profile);
  const scale = row.midnight.length === 5 ? 1 : 60;
  function residual(dawn) {
    const midpoint = ((today.sunset + 1440 + dawn) / 2) % 1440;
    return Math.round(midpoint * scale) - Math.round(clockMinutes(row.midnight) * scale);
  }
  return { city: row.city, date: row.date, announced: row.midnight, unit: scale === 1 ? 'min' : 's',
    nextDawn: residual(tomorrow.fajr), repeatedClock: residual(today.fajr) };
});
console.table(midnightResults);
