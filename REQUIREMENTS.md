# Product requirements

Miqat is an offline Persian Windows application that displays prayer-related times and plays the Adhan. Its core functions must work without an internet connection.

## Confirmed product requirements

| Area | Requirement |
| --- | --- |
| Display | Show all eight prayer-related times, including those with automatic playback disabled. |
| City selection | The user can select a supported city while offline. Display the eight local times for the selected city and date. Changing the city updates the timetable and the schedule for upcoming enabled Adhan events. |
| Reference times | For each event announced by Islamic Republic of Iran Broadcasting (IRIB), match the announced local time for the same city and date at the precision IRIB publishes. |
| Automatic Adhan | With default settings, play the Adhan at Fajr, Dhuhr and Maghrib only. |
| Playback settings | Allow the user to configure playback for each of the eight times. |
| Language and platform | Provide a Persian-language application for Windows. |
| Design authority | The product owner decides the UI and visual design. |
| Islamic midnight in Mashhad | Use the midpoint from local sunset to the same date's Fajr clock reading on the following local date. Use the actual following dawn for other cities. |

## Confirmed display events and playback defaults

| Event | Persian name | Automatic Adhan by default |
| --- | --- | --- |
| Fajr | صبح | Enabled |
| Sunrise | طلوع آفتاب | Disabled |
| Dhuhr | ظهر | Enabled |
| Asr | عصر | Disabled |
| Sunset | غروب آفتاب | Disabled |
| Maghrib | مغرب | Enabled |
| Isha | عشا | Disabled |
| Islamic Midnight | نیمه‌شب شرعی | Disabled |

Users can change automatic playback for each event independently. All eight events remain visible.

## Details awaiting confirmation

The exact astronomical definition and calculation method for each event still require validation. Supported locations, rounding rules and time-zone behavior also remain open. See [TASKS.md](TASKS.md) for the outstanding decisions.

Contributor and project portability requirements are recorded in [DECISIONS.md](DECISIONS.md).
