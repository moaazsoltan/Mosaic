# Mosaic for Android: plan

**Status: trying a Pixa-style version on `feature/pixel-logs` (asked for 2027-01-01). `main` keeps the habit version up to step 11; step 12 is parked on `feature/tap-tiles`.**

## Pixa-style version

Built in one go so it can be judged as a working app. Nothing is merged into `main` until it has been looked at.

- [ ] P1. Logs with their own named colours. Up to four colours and a note per day.
- [ ] P2. Save all of it in SQLite.
- [ ] P3. Home: every log with today's colour. Add, edit and delete a log.
- [ ] P4. Log screen: year grid and month calendar, tap a day to colour it, highlight one colour.
- [ ] P5. Check on the emulator: taps, back button, light and dark, reopening.

Left out for now: reminders, widgets, photos, statistics, goals, sharing and export. Streaks and planned days do not fit this version.

The steps below describe the habit version.

Goal: the Mosaic habit tracker as a .NET MAUI app on one Android phone. Screens in C#, data in SQLite.
Design and rules come from `mosaic-reference/DESIGN.md`.

Not building: server, sync, login, backup, reminders, other platforms.

## Structure

| Project | What it holds | Why separate |
| --- | --- | --- |
| `src/Mosaic.Core` | Dates, streaks, habits, the SQLite store | No Android code, so its tests run on the PC in seconds |
| `src/Mosaic.App` | Screens, tile images, fonts, Android settings | Needs the Android tools to build |
| `tests/Mosaic.Core.Tests` | xUnit tests | |

- Days are `DateOnly` in code and `YYYY-MM-DD` text in the database. `DateOnly` has no time or time zone, so a day cannot shift.
- The store sits behind an interface (`IHabitStore`), because storage is the part most likely to change.
- "Today" comes from .NET's built-in `TimeProvider`, so tests can set the date.
- Package: `Microsoft.Data.Sqlite`. It lets the database itself enforce "one tick per habit per day" with a two-column key. The alternative, `sqlite-net-pcl`, needs less code but does not support such keys.

## Git

- `main` always builds and passes its tests.
- From step 3 on, each feature gets its own branch, such as `feature/streaks`. It is merged into `main` once checked.
- The signing key and its password never go into the repo.
- Claude commits and merges locally. Pushing is done from GitHub Desktop.

## Steps

Each logic step is test-first: failing test, code to pass it, tidy up, all tests green.

### A. Set up
- [x] 1. Install the tools: `maui-android` workload, Microsoft OpenJDK 21, Android SDK (in `C:\Android\Sdk`). Checked: an empty MAUI app built to an APK with 0 warnings and 0 errors.
- [x] 2. Create the solution and three projects, `git init`, `.gitignore`, and a private GitHub repo. Checked: the empty app built to an APK, the test project ran, and `main` is on GitHub.

### B. Rules (test-first)
- [x] 3. Dates: port the web test "dates cross months, years and clock changes". Also days to and from `YYYY-MM-DD` text, whatever calendar the phone uses.
- [x] 4. Streaks: port the web test "today can still be open, rest days are skipped, gaps end it". Also: an unplanned day counts if done, and no history counts as 0.
- [x] 5. Line under the date: "3 left today", "All done for today", "Nothing planned today", or blank with no habits.
- [x] 6. Habit checks: name needed, spaces trimmed, 60 characters at most, at least one day. New habits start on every day, with the colour and pattern after the newest habit's.

### C. Storage (test-first, against a real temporary SQLite file)
- [x] 7. Add, edit and list habits, oldest first. They are still there after reopening.
- [x] 8. Lay and remove a tile. One tick per habit per day.
- [x] 9. Delete a habit and its history together.

### D. Screens (checked by running the app against the screenshots)
- [x] 10. Colours for light and dark, Gabarito, app icon, the 36 tiles.
- [x] 11. Today screen: date, habit rows, streak line, and the "Start with one habit" state.
- [ ] 12. Tap to lay or remove a tile, with the 0.22 s settle. No animation if the phone has them turned off.
- [ ] 13. Add and edit sheet, with the delete question.
- [ ] 14. History sheet: month grid, arrows, correcting past days.
- [ ] 15. Year view in the History sheet, inspired by Pixa: 12 month columns by 31 day rows, one small square per day in the habit's colour. Arrows change year, but not past this one. Squares are too small to tap well, so tapping a month opens it in the month view, where days can be corrected.
- [ ] 16. Refresh when the app is reopened, and when midnight passes while it is open.

### E. Finish
- [ ] 17. Turn off Android's automatic cloud backup, which is on by default. Check the app asks for no internet permission.
- [ ] 18. Full check: all tests, light and dark, large text, TalkBack labels, a 60-character name, Turkish letters, late-evening taps.
- [ ] 19. Signed APK, installed on the phone. The signing key must be kept: without it, updates mean uninstalling, which deletes her history.
- [ ] 20. Short README: how to build, install and update.

## Needed from you
- Nothing for steps 11 to 18: an Android emulator is installed (a Pixel 7 called `Mosaic`).
- Step 19: you choose and type the signing key password yourself.

## Bugs

| Bug | Where | Severity | Status |
|-----|-------|----------|--------|
| The web history sheet says "1 in a row now", but DESIGN.md shows streaks only from 2 up. Proposed for the new app: show the streak sentence from 2 up, otherwise leave it out. This also drops "No streak right now", which reads as a small guilt note. | `mosaic-reference/web-source/app.js`, `renderDetail` | Low | open |
| If saving fails, the web app still shows the tile as laid. The new app will save first, then show it. | `mosaic-reference/web-source/app.js`, `save` | Medium | open |
| The web version picks the next colour by counting habits, so deleting one and adding another can repeat a colour and pattern. The new app continues from the newest habit. | `mosaic-reference/web-source/app.js`, `openEdit` | Low | fixed in step 6 |
