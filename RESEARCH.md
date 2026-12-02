# Research and assumptions

The repository has no validated astronomical method or reference results for the eight events. Their names and playback defaults are confirmed in [REQUIREMENTS.md](REQUIREMENTS.md). The open questions and approvals are tracked in [TASKS.md](TASKS.md).

For each investigation, record the question, source and date, applicable inputs, findings, assumptions and unresolved uncertainty here. For a calculation example, include the location, date, time zone and provenance of the expected result so another maintainer can reproduce it. Link an accepted conclusion to its entry in [DECISIONS.md](DECISIONS.md).

## Candidate calculation references reviewed on 2026-12-02

The following candidates give the owner a basis for choosing what each displayed time means. The PrayTimes documentation describes that software's presets. An original University of Tehran timetable with its calculation inputs is still needed to verify any claim of agreement with the university.

| Event | Candidate definition or calculation | Detail to settle before acceptance |
| --- | --- | --- |
| Fajr | Morning solar depression of 17.7° in the Tehran preset or 16° in the Jafari preset. | Select the reference timetable. |
| Sunrise | First appearance of the solar disc. The conventional calculation uses a solar centre 0.833° below a level horizon. | Specify the horizon and elevation used by the reference. |
| Dhuhr | Local solar transit. | Check whether the reference adds a precautionary offset. |
| Asr | A shadow-length rule yields a single time. A jurisprudential source distinguishes the prayer window from the preferred time. | Define which instant the user sees, then choose its calculation rule. |
| Sunset | Disappearance of the solar disc, using the evening horizon crossing. | Use the same horizon convention as sunrise. |
| Maghrib | Evening solar depression of 4.5° in the Tehran preset or 4° in the Jafari preset. | Verify against Maghrib timestamps separately from sunset. |
| Isha | PrayTimes uses 14° in its Tehran preset and says the Tehran method leaves the angle unspecified. | Choose a source that defines the intended Isha event. |
| Islamic Midnight | Both presets use the midpoint from sunset to the following dawn. | Confirm endpoints and calculate with dated instants before rounding. |

Sources reviewed include the [PrayTimes preset table](https://praytimes.org/docs/methods), its [calculation definitions](https://praytimes.org/docs/calculation) and the [Persian prayer-time Q&A from the office of Ayatollah Sistani](https://www.sistani.org/persian/qa/0826/). The latter distinguishes the shared prayer windows from preferred periods for Asr and Isha. Its examples in minutes are approximate.

### Dated comparison for Tehran

The Imam Mahdi Islamic Centre publishes the following results from its own engine for Tehran on 2026-07-07 (16 Tir 1405), alongside a comparison row attributed by the Centre to Bad-e Saba. Times are local to Tehran (Asia/Tehran). The comparison omits the precise coordinates, observer elevation and rounding convention. Use it for an initial check. Exact acceptance tolerances and independently verified reference data remain open. [Published comparison](https://imammahdi.ca/prayer-methods.html)

| Fajr | Sunrise | Dhuhr | Sunset | Maghrib |
| --- | --- | --- | --- | --- |
| 03:10 | 04:55 | 12:09 | 19:23 | 19:44 |

The published row provides no values for Asr, Isha or Islamic Midnight. For a separate, synthetic arithmetic check, use sunset at 19:00 and next-day dawn at 04:00 at the same UTC offset. The nine-hour interval has its midpoint at 23:30 on the sunset date. A reference case for the actual Tehran midnight requires the following morning's dawn.

Before promoting a row to a test fixture, capture the publisher, date, coordinates, time zone, rounding rule and tolerance. Add a winter case and a second city to check seasonal and longitude differences.
