# Pilot comparison

The Compare pilots page (`/statistics/performance`) puts two pilots side by side in one class. It is desktop only: phones get neither the menu item nor the profile link. Anyone can use it; signed-in users with a linked pilot start as the reference.

## Roles

- The **reference** is the baseline, usually yourself. Every number is measured from the reference.
- The **rival** is the pilot measured against it.

The reference is emerald and the rival amber everywhere on the page (`compare/roles.ts`). The same pilot can't be picked on both sides.

## What counts

- One class at a time (the cup picker). Pilot lists show only pilots who have finished a race in that class.
- Only closed competitions. The running competition is left out because its times still change, and cancelled ones were replaced by a track change or restart.
- A time frame of 1 month, 6 months (default), 1 year or all time, counted back from today (`ComparisonRange`).
- A **shared race** is a competition both pilots finished. Pilots are matched by id, so a renamed pilot keeps their history, and names are looked up case sensitively.

## Numbers

All of them come from `HeadToHeadCalculator`:

- **Gap** = (rival time − reference time) ÷ reference time × 100. Positive means the reference was ahead. Percent rather than seconds, so a 30 s track and a 300 s track weigh the same. Equal times are a tie and count for neither pilot.
- **Record**: races each pilot was ahead in, plus ties. The win share bar leaves ties out.
- **Typical gap**: the median gap over the range. Below 0.05% the page calls it dead even.
- **Last races**: who was ahead in each of the last 10 shared races, and the current run of wins when it is longer than one.
- **Trend**: for each race, the median gap of that race and the 9 before it (fewer at the start of the range). A median rather than an average, so one crash day doesn't move it.

## Gap chart

One bar per shared race, up when the reference was ahead, down when the rival was, with the trend as a line on top. Bars stop at ±25% with a notch, so one crash doesn't flatten the rest; the tooltip shows both real times and the true gap. The race log below lists the same races, newest first.

## Suggested rivals

`RivalFinder` ranks every pilot who flew at least 10 races with the reference in the range by how small their typical gap is, on either side, and suggests the closest 5. They appear as chips under the pilot cards.

## API

`ComparisonController`, all anonymous:

| Endpoint | Returns |
|---|---|
| `GET /api/comparison/Pilots?cupId=` | Pilots who have finished a race in the cup |
| `GET /api/comparison/HeadToHead?cupId=&pilot=&rival=&range=` | Both pilots' cards (country, league, pace rank, races flown), the record and the shared races with both times |
| `GET /api/comparison/Rivals?cupId=&pilot=&range=` | Up to 5 suggested rivals |

An unknown cup or pilot returns 404; the same pilot twice returns 400.

## Links

The page keeps its selection in the URL (`?cup=&pilot=&rival=&range=`), so every comparison can be shared. Links from before the rework (`?pilot1=&pilot2=`) still open with the first pilot as the reference. The pilot profile has a "Compare with me" link for signed-in users.
