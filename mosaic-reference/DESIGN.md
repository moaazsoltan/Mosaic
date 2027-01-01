# Mosaic design

**The idea:** each day a habit is kept, a patterned tile is laid. Over a month the tiles form a mosaic.
The tiles are the only decoration. Everything around them stays plain.

## Colours
| Role | Light | Dark |
| --- | --- | --- |
| Background | `#E6EEF2` | `#142033` |
| Empty tile, quiet button | `#D3DFE6` | `#26354C` |
| Sheet | `#F7FAFB` | `#1C2A40` |
| Text | `#15284A` | `#E8F0F8` |
| Quiet text | `#4D6079` | `#A5B6CA` |
| Main button | `#2447A8` | `#A9C3FF` |
| Text on main button | `#FFFFFF` | `#12234A` |
| Delete, errors | `#A52A1C` | `#FFA694` |

Tile colours are the same in both themes:

| Name | Base | Light | Second |
| --- | --- | --- | --- |
| Cobalt | `#2447A8` | `#DFE9FF` | `#6F9BF0` |
| Turquoise | `#0B7F86` | `#D5F5EF` | `#4FC4BD` |
| Tomato | `#C43D2C` | `#FFE7DC` | `#F39477` |
| Mustard | `#B87A0A` | `#FFF3CF` | `#F2C34F` |
| Leaf | `#3A7443` | `#E6F5D5` | `#93C96F` |
| Plum | `#7B3A73` | `#FBE3F4` | `#CF8CC2` |

Patterns: Star, Petals, Pinwheel, Diamond, Arches, Waves.

## Type
Gabarito throughout. Sizes are approximate.

| Use | Size | Weight |
| --- | --- | --- |
| Date at the top | 30 | Bold |
| Sheet title | 24 | Bold |
| Habit name | 19 | SemiBold |
| Body, buttons | 17 | Regular, SemiBold on buttons |
| Weekdays, streak | 14 | Regular |

## Today screen
```
Friday 1 January
3 left today

Sa  Su  Mo  Tu  We  Th   Today
Read for 10 minutes     +-------+
3 in a row              |       |
[ ] [ ] [ ] [ ] [ ] [ ] |       |
                        +-------+
[        Add a habit          ]
```
- Each habit is a 7-column grid: six equal columns, then one twice as wide for today.
- Today's tile is as tall as the whole row. It is the main thing to tap.
- Gap between tiles 5, side margin 16, between habits 24.
- Corners: 4 on small tiles, 6 on today's tile and buttons, 2 in the month grid.
- Touch targets at least 44 high, except the six small past tiles (about 39).

## Behaviour
- Tap a tile to lay it, tap again to remove it. Past days can be corrected. Future days can't be tapped.
- A new tile settles in over 0.22 s from slightly large and turned. Skip this if animations are turned off on the phone.
- Days a habit isn't planned for show as an outline, and can still be tapped.
- Under the date: "3 left today", "All done for today" or "Nothing planned today".
- The screen must refresh when the app is reopened on a new day.

**Streaks**
- Count planned days done in a row, backwards from today.
- Today doesn't break a streak until it is over.
- Unplanned days never break a streak, but count if done.
- Shown from 2 up as "3 in a row". Below that the line says "History".

**History** (tap the habit name): a sheet with the month as a 7-column grid, Monday first, gap 3.
Empty days show their number. Arrows change month, but not past the current one.

**Add or edit:** name (up to 60 characters), days of the week, colour and tile. Needs a name and at least one day.
New habits start on every day, with the next colour and pattern in the list.
Deleting asks first and removes the history too.

**No habits yet:** "Start with one habit", then "Each day you keep it, you lay a tile. The tiles build up into a picture of your month."

## Data
- **Habit:** id, name, days (0 = Monday to 6 = Sunday), colour (0-5), pattern (0-5), created
- **Tick:** habit id, day, done. One per habit per day.
- Store a day as `YYYY-MM-DD` in the phone's own time zone, never as a UTC time, or late evening taps land on the wrong day.

## Wording
Plain, short and in sentence case. No guilt about missed days.
