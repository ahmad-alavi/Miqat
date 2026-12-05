# Research and assumptions

## Tehran TV scheduled Adhan starts

On 2026-12-05 we read the start column for the explicitly labelled Fajr, Dhuhr and Maghrib calls on four daily schedules. The local console reproduced all twelve published minutes. The second-precision values below came from the [IRIB prayer form](https://www.irib-news.ir/fa/prayer), using its dated POST route and Tehran city code 57. Times in each cell are ordered Fajr, Dhuhr, Maghrib.

| Tehran TV daily schedule | Scheduled local starts (HH:mm) | IRIB form (HH:mm:ss) |
| --- | --- | --- |
| [11 Azar 1405](https://tv5.ir/conductor?date=1405-09-11) | 05:27 / 11:54 / 17:11 | 05:27:30 / 11:53:54 / 17:11:07 |
| [12 Azar 1405](https://tv5.ir/conductor?date=1405-09-12) | 05:28 / 11:54 / 17:11 | 05:28:17 / 11:54:17 / 17:11:03 |
| [13 Azar 1405](https://tv5.ir/conductor?date=1405-09-13) | 05:29 / 11:54 / 17:11 | 05:29:04 / 11:54:41 / 17:11:00 |
| [14 Azar 1405](https://tv5.ir/conductor?date=1405-09-14) | 05:30 / 11:55 / 17:11 | 05:29:50 / 11:55:06 / 17:11:00 |

Nearest-minute rounding of the form (half up) matches ten of the twelve schedule entries. Fajr on 11 Azar and Dhuhr on 13 Azar round one minute later than the schedule. The schedules for 14 Esfand 1404, 14 Ordibehesht and 14 Mordad 1405 returned the requested date and column headings with no programme rows when checked. These four Azar schedules establish planned start times to the minute. Actual audio onset and other seasons remain unverified.

## Tehran city/date form across four seasons

On 2026-12-05 we archived the five displayed times for Tehran on the 14th of Esfand 1404 and Ordibehesht, Mordad and Azar 1405. The public form uses province 8 and city 57. Select Tehran and the Solar Hijri date or POST to the dated address recorded in the [offline fixture](research/tehran-prayer-form.json). The form ends at Maghrib. Actual on-air transmission times and midnight require separate evidence. [IRIB prayer form](https://www.irib-news.ir/fa/prayer)

After a Debug build, run `node research/compare-tehran-form.mjs`. It reads both display modes of the console. For the minute comparison, round each published clock reading to the nearest minute. The website itself publishes seconds. Of 20 values, 1 matched at second precision and 15 matched at rounded minute precision. The other five displayed a minute early: Fajr and sunrise in Esfand and Ordibehesht, and Dhuhr in Mordad. The largest absolute difference was 50 seconds for sunrise in Esfand. Coordinates and rounding used by the publisher are unverified. These form observations are separate from the 45 regional bulletin entries.

## Spring Mashhad validation

Two spring bulletins published six events to the minute. The regression fixture preserves all twelve values. Miqat matched nine. Both published midnights matched the next-day Fajr calculation when rounded to the minute. The published precision leaves the broadcaster's choice of endpoint and rounding unresolved.

| Bulletin | Published midnight | Miqat midnight | Next-dawn midnight | Other differences |
| --- | --- | --- | --- | --- |
| [30 Ordibehesht 1402](https://t.me/s/khriribnews?before=123174) | 22:37 | 22:38 | 22:37 | All five other events match |
| [12 Ordibehesht 1404](https://t.me/s/khriribnews?before=165607) | 22:41 | 22:42 | 22:41 | Sunrise displays 04:38, bulletin prints 04:37 |

The second archive also carries a TV schedule listing the noon Adhan at 11:28. The prayer bulletin for that date lists 11:29. The comparison uses the prayer bulletin consistently. Actual airtime requires separate verification.

Across 45 values the approved C# implementation matches 39. In the 16-night study its city-specific rule matches 10, uniform next-day Fajr matches 6 and uniform repeated-clock Fajr matches 9. The 16-night study includes six of the 45 entries.

## Investigating the 24-second Mashhad midnight discrepancy

On 2026-12-02 we compared the regional bulletins with the public IRIB News prayer form. Its city/date table publishes five events to seconds, ending at Maghrib. Midnight in the table below is transcribed from the regional bulletin. Both candidate midpoints are our calculations using the public form's sunset and Fajr. For the first candidate, carry the selected day's Fajr clock reading forward 24 hours. For the second, look up the following day's Fajr. All four nights keep the same UTC offset. [IRIB city/date form](https://www.irib-news.ir/fa/prayer)

| City and civil date | Form sunset | Form Fajr on date | Form Fajr next day | Midpoint using same clock time | Midpoint using next dawn | Regional midnight |
| --- | --- | --- | --- | --- | --- | --- |
| Mashhad, 27 Bahman 1403 | 17:12:58 | 04:54:04 | 04:53:02 | 23:03:31 | 23:03:00 | [23:03](https://t.me/khriribnews/160665) |
| Ahvaz, 10 Khordad 1404 | 19:14:11 | 03:37:33 | 03:37:04 | 23:25:52 | 23:25:37.5 | [23:26](https://t.me/iribnews_khouzestan/86442) |
| Mashhad, 11 Azar 1405 | 16:16:40 | 04:55:13 | 04:56:00 | 22:35:56.5 | 22:36:20 | [22:35:57](https://t.me/khriribnews/196856) |
| Ahvaz, 11 Azar 1405 | 17:12:18 | 05:32:40 | 05:33:23 | 23:22:29 | 23:22:50.5 | [23:23](https://ahwaz.irib-news.ir/fa/news/5982356) |

Using only numbers in the Mashhad 11 Azar regional bulletin, the interval from sunset at 16:16:36 to a repeated Fajr clock reading of 04:55:18 is 12:38:42. Half that interval after sunset is 22:35:57, exactly the printed midnight. The actual next day's Fajr in the web form is 47 seconds later than its Fajr on 11 Azar, moving its midpoint by 23.5 seconds. The web form and regional bulletin themselves differ by several seconds for the same events. These observations explain the size of the residual without establishing the broadcaster's internal algorithm.

Assuming nearest-unit publication, next-day dawn agrees with the regional minute in Mashhad in Bahman and Ahvaz in Azar, while the repeated clock time misses by a minute in both. Both conventions agree to the minute in Ahvaz in Khordad. Seconds from the web form and rounded regional minutes come from different publications, so the comparisons are sensitive to source and rounding. At this stage the engine still used next-day dawn everywhere. The next discriminating evidence would be paired regional bulletins at second precision for consecutive dates in Mashhad, ideally in a season when dawn moves earlier.

### Consecutive Mashhad regional bulletins

We located five consecutive posts for Mashhad, 7–11 Azar 1405 (28 November–2 December 2026), in the [Telemoon public archive of the regional channel](https://telemoon.app/channel/khriribnews/posts). Each date below is the date printed in the bulletin. The post IDs link to the original channel. Text for the earlier posts was inspected through the archive. All input times in this comparison come from the posts themselves.

| Azar 1405 | Published Fajr | Published sunset | Published midnight | Midpoint repeating that day's Fajr | Midpoint with next bulletin's Fajr |
| --- | --- | --- | --- | --- | --- |
| [7](https://t.me/khriribnews/196637) | 04:52:03 | 16:17:23 | 22:34:43 | 22:34:43 | 22:35:07.5 |
| [8](https://t.me/khriribnews/196694) | 04:52:52 | 16:17:08 | 22:35:00 | 22:35:00 | 22:35:24.5 |
| [9](https://t.me/khriribnews/196746) | 04:53:41 | 16:16:55 | 22:35:18 | 22:35:18 | 22:35:42.5 |
| [10](https://t.me/khriribnews/196798) | 04:54:30 | 16:16:55 | 22:35:37 | 22:35:42.5 | 22:36:06.5 |
| [11](https://t.me/khriribnews/196856) | 04:55:18 | 16:16:36 | 22:35:57 | 22:35:57 | Following bulletin unavailable in this series |

For either column, add 86,400 seconds to the chosen Fajr clock reading and average it with sunset. In all four complete pairs the same-date Fajr clock reading gives the closer midpoint. It reproduces four of the five printed midnights exactly. On 10 Azar it gives a result 5.5 seconds late. Using the following bulletin's Fajr gives results 24.5 to 29.5 seconds late. The 9 and 10 Azar bulletins print identical sunsets. The cause of the 10 Azar discrepancy is unknown.

The evidence supports a same-date Fajr approximation in this run of Mashhad bulletins. A series from a different season or station would test how broadly that finding applies. This diagnostic uses published inputs, while the application's engine calculates its own inputs and takes the midpoint to the following dawn.

### Mashhad when dawn moves earlier

Six consecutive Mashhad bulletins from the regional IRIB Eitaa channel, 3–8 Esfand 1404 (22–27 February 2026), announce midnight at 23:03. Their Fajr and sunset times have minute precision. The first three time columns below are transcriptions. The last two columns use a separate source of inputs: the second-precision [IRIB prayer form](https://www.irib-news.ir/fa/prayer) for Mashhad (Razavi Khorasan 11, city 82), queried for 3–9 Esfand. Each midpoint averages sunset with the chosen dawn clock reading plus 24 hours. Half seconds arise from the arithmetic.

| Bulletin | Regional Fajr | Regional sunset | Regional midnight | Form sunset | Form Fajr | Following form Fajr | Repeated-clock midpoint | Next-dawn midpoint |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| [3 Esfand](https://eitaa.com/khriribnews/36447) | 04:47 | 17:19 | 23:03 | 17:18:57 | 04:47:32 | 04:46:22 | 23:03:14.5 | 23:02:39.5 |
| [4 Esfand](https://eitaa.com/khriribnews/36500) | 04:46 | 17:20 | 23:03 | 17:19:56 | 04:46:22 | 04:45:11 | 23:03:09 | 23:02:33.5 |
| [5 Esfand](https://eitaa.com/khriribnews/36544) | 04:45 | 17:21 | 23:03 | 17:20:54 | 04:45:11 | 04:43:59 | 23:03:02.5 | 23:02:26.5 |
| [6 Esfand](https://eitaa.com/khriribnews/36598) | 04:43 | 17:22 | 23:03 | 17:21:52 | 04:43:59 | 04:42:46 | 23:02:55.5 | 23:02:19 |
| [7 Esfand](https://eitaa.com/khriribnews/36642) | 04:42 | 17:23 | 23:03 | 17:22:50 | 04:42:46 | 04:41:31 | 23:02:48 | 23:02:10.5 |
| [8 Esfand](https://eitaa.com/khriribnews/36695) | 04:41 | 17:24 | 23:03 | 17:23:48 | 04:41:31 | 04:40:16 | 23:02:39.5 | 23:02:02 |

With nearest-minute rounding, repeating the form's same-date Fajr agrees on six days and the following form Fajr on two. With Miqat's own inputs the same-date candidate agrees on all six. To reproduce the latter, run the console with Mashhad, dates sh:1404-12-03 through sh:1404-12-08, and --seconds, then average the printed Fajr and sunset as above. Before the Mashhad change, the console agreed only on 3 Esfand. It displayed 23:02 on each of the five following dates. These are six additional observations outside the original 33-value regression fixture.

The falling-dawn series supports the same-date hypothesis for these regional announcements at minute precision. Regional seconds for this series remain unavailable. For a production change, evaluate the candidate against the full corpus, including the 27 Bahman Mashhad case and other cities, to identify regressions before selecting a rule.

### Combined midnight comparison with Miqat coordinates

Run `node research/compare-bulletins.mjs` to print the signed difference for both endpoint rules on 16 distinct city/date pairs. The last table uses six published midnights from the fixtures and ten [additional regional observations](research/additional-midnights.json). The comparison uses the unrounded Tehran-profile model for both rules and rounds each result once to the bulletin's precision.

In the original 14 cases the uniform next-dawn baseline matches 4/14 exactly. The repeated-clock candidate matches 9/14. For the twelve Mashhad observations the exact counts are 2 and 8 respectively. On the other four Mashhad observations the candidate runs one second late. For the two Ahvaz observations the next-dawn rule matches both. The candidate matches the May bulletin but gives 23:22 on 11 Azar, one minute earlier than the published 23:23. A nationwide switch would introduce that regression. The sample contains no published midnight for Tehran or Qom.

The approved city-specific C# rule matches 10 of these 14 observations at their published precision. The four remaining differences are each one second late in Mashhad. This measures agreement with the sampled bulletins. The broadcaster's internal algorithm remains unverified.

## City data for offline selection




On 2026-12-02 the project collected a [four-city research sample](research/iranian-city-sample.json) for the places covered by the comparison material. Each record includes a GeoNames identifier, coordinates, a named time zone and Persian city and province labels. The bulletin comparison reads these coordinates locally. The source pages list Asia/Tehran for all four cities. The actual coordinates used by IRIB are still unknown. [Tehran](https://www.geonames.org/112931/tehran.html) · [Mashhad](https://www.geonames.org/124665/mashhad.html) · [Ahvaz](https://www.geonames.org/144448/ahvaz.html) · [Qom](https://www.geonames.org/119208/qom.html)

The sample carries its attribution and license alongside the records. GeoNames offers country downloads for expanding the sample. Production coverage and the source of the final coordinates await review. [GeoNames downloads and attribution](https://www.geonames.org/export/)

The repository has no validated astronomical method or reference results for the eight events. Their names and playback defaults are confirmed in [REQUIREMENTS.md](REQUIREMENTS.md). The open questions and approvals are tracked in [TASKS.md](TASKS.md).

For each investigation, record the question, source and date, applicable inputs, findings, assumptions and unresolved uncertainty here. For a calculation example, include the location, date, time zone and provenance of the expected result so another maintainer can reproduce it. Link an accepted conclusion to its entry in [DECISIONS.md](DECISIONS.md).

## Candidate calculation references reviewed on 2026-12-02

The following candidates are implementation leads for reproducing IRIB announcements. The PrayTimes documentation describes that software's presets. An original University of Tehran timetable with its calculation inputs is still needed to verify any claim of agreement with the university.

| Event | Candidate definition or calculation | Detail to settle before acceptance |
| --- | --- | --- |
| Fajr | Morning solar depression of 17.7° in the Tehran preset or 16° in the Jafari preset. | Compare the computed minute with dated IRIB announcements. |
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

### IRIB reference selected on 2026-12-02

The approved comparison uses the local clock value IRIB announces for the named city, date and event. For announcements in hours and minutes, compare the displayed minute exactly. Record station, bulletin, civil date, city, time zone, event and announced value. Record coordinates and rounding conventions when known to help diagnose discrepancies. The July Tehran example above remains a secondary comparison.

The IRIB Qom index lists a local timetable for 11 Azar 1405 (2026-12-02), article 5982291. The full article confirms four numerical values, now included in the offline reference data. [IRIB Qom](https://qom.irib-news.ir/) · [Dated bulletin](https://qom.irib-news.ir/fa/news/5982291/تقویم-و-اوقات-شرعی-چهارشنبه-11-آذر-1405-به-افق-قم)

A syndicated copy attributed to IRIB Qom for 15 Shahrivar 1405 (2026-09-06, Asia/Tehran) gives Fajr 04:18, sunrise 05:43, Dhuhr 12:05 and Maghrib 18:44. The copy supplies no sunset, Asr, Isha or midnight value. Verify the four figures against the original before using them in acceptance tests. Collect original bulletins for additional cities and seasons. [Syndicated bulletin](https://wona.ir/news/29f0w9dwtc/تقویم-و-اوقات-شرعی-یکشنبه-15-شهریور-1405-به-افق-قم)
## Offline reference cases from regional IRIB news channels

The [reference data](tests/Miqat.Tests/ReferenceData/irib-prayer-times.json) contains the local civil date printed in each bulletin. When a post says “tomorrow”, the fixture uses the announced date. Each expected value preserves the published precision. An absent key means the bulletin supplied no comparison value. Coordinates, horizon assumptions and rounding algorithms are unspecified in these posts.

| City | Persian calendar date | Published coverage | Original channel post |
| --- | --- | --- | --- |
| Mashhad | 27 Bahman 1403 | Six events to the minute | [Razavi Khorasan](https://t.me/khriribnews/160665) |
| Ahvaz | 10 Khordad 1404 | Six events to the minute | [Khuzestan](https://t.me/iribnews_khouzestan/86442) |
| Mashhad | 8 Shahrivar 1405 | Five events to the minute, ending with Maghrib | [Razavi Khorasan](https://t.me/khriribnews/191176) |
| Mashhad | 11 Azar 1405 | Six events to the second | [Razavi Khorasan](https://t.me/khriribnews/196856) |
| Ahvaz | 11 Azar 1405 | Six events to the minute | [IRIB Khuzestan](https://ahwaz.irib-news.ir/fa/news/5982356) |
| Qom | 11 Azar 1405 | Fajr, sunrise, Dhuhr and Maghrib to the minute | [IRIB Qom](https://qom.irib-news.ir/fa/news/5982291) |

The same-day set uses the Mashhad channel and two regional newsroom articles. The evidence establishes the times printed in each bulletin. The exact instant of audio playback on air was outside this review. All six bulletins omit separate Asr and Isha times. The May 2025 Ahvaz bulletin labels its last entry «نیمه شب», while the other six-event posts explicitly use «نیمه شب شرعی».

### Which convention best reproduces the bulletins?

Among four published conventions, the Tehran profile has the lowest mean absolute error across the sixteen Fajr and Maghrib observations and across all 45 values. Fajr and Maghrib distinguish the profiles directly. Sunrise, solar noon and sunset use identical calculations in this experiment.

| Profile | Fajr error (min) | Maghrib error (min) | Combined Fajr and Maghrib error (min) | All events error (min) | Exact at published precision |
| --- | ---: | ---: | ---: | ---: | ---: |
| Tehran | 0.21 | 0.23 | 0.22 | 0.22 | 40/45 |
| Jafari (Qom) | 9.38 | 2.59 | 5.99 | 2.87 | 21/45 |
| Muslim World League | 1.70 | 19.39 | 10.55 | 9.96 | 21/45 |
| ISNA | 14.87 | 19.39 | 17.13 | 12.31 | 21/45 |

Run `node research/compare-bulletins.mjs` from the repository root to reproduce both tables with no package installation. Each event has equal weight. The error columns compare unrounded estimates with the printed clock times. Exact matches round predictions to the nearest unit printed in that bulletin. The Tehran profile matched 38 of 39 minute-level entries. For the six Mashhad values on 2026-12-02 it matched Dhuhr and sunset to the second. Its signed errors on the other four were +1 s for Fajr, +2 s for sunrise, −10 s for Maghrib and +24 s for midnight.

The comparison uses solar coordinates evaluated at each event, UTC+03:30 and a level horizon with a sunrise/sunset depression of 0.833°. City coordinates are 36.29807° N, 59.60567° E for Mashhad, 31.31901° N, 48.68420° E for Ahvaz and 34.64010° N, 50.87640° E for Qom. All profiles use the same positions and solar model, with no fitted offsets. Profile-specific inputs are the Fajr and Maghrib depressions and the midnight endpoint. The Tehran candidate uses 17.7° at dawn, 4.5° at Maghrib and the following dawn for midnight. [Convention definitions](https://praytimes.org/docs/methods) · [Solar equations](https://praytimes.org/docs/calculation) · [Mashhad coordinates](https://www.geonames.org/124665/mashhad.html) · [Ahvaz coordinates](https://www.geonames.org/144448/ahvaz.html)

This comparison supports Tehran as the first candidate for further validation. The publisher's exact coordinates, rounding and internal algorithm remain unknown. Three of the six bulletins cover Mashhad. Replicate on additional cities before generalizing, and seek separate evidence for Asr and Isha.
