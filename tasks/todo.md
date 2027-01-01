# Mosaic for Android: plan

**Status: the year-in-pixels version replaced the habit tracker on `main` on 2027-01-01. Version 1.0 is installed and in use. Every step is done.**

Goal: a "year in pixels" app in .NET MAUI for one Android phone. You keep logs, name your own colours, and colour in one pixel a day. Screens in C#, data in SQLite.
It began as a habit tracker, based on an earlier web version. That version's files are in the Git history, in `mosaic-reference`.

Not building: server, sync, login, backup, other platforms. Left out for now: reminders, widgets, photos, statistics, goals, sharing and export.

## Structure

| Project | What it holds | Why separate |
| --- | --- | --- |
| `src/Mosaic.Core` | Dates, logs, days, where each pixel sits, the SQLite store | No Android code, so its tests run on the PC in seconds |
| `src/Mosaic.App` | Screens, fonts, Android settings | Needs the Android tools to build |
| `tests/Mosaic.Core.Tests` | xUnit tests | |

- Days are `DateOnly` in code and `YYYY-MM-DD` text in the database. `DateOnly` has no time or time zone, so a day cannot shift.
- The store sits behind an interface (`ILogStore`), because storage is the part most likely to change.
- "Today" comes from .NET's built-in `TimeProvider`, so tests can set the date.

## Git

- `main` always builds and passes its tests.
- Each feature gets its own branch. It is merged into `main` once checked.
- The signing key and its password never go into the repo.

## Done

- [x] Tools, solution, projects and GitHub repo.
- [x] Colours for light and dark, Gabarito, app icon.
- [x] Logs with their own named colours. Up to four colours and a note per day, saved in SQLite.
- [x] Home: every log with today's colour. Add, edit and delete a log.
- [x] Log screen: year grid and month calendar, tap a day to colour it, highlight one colour.
- [x] Checked on the emulator: taps, back button, light and dark, reopening.

## Left

- [x] 1. Private and up to date: turn off Android's automatic cloud backup, remove the internet permissions, and move to the new day when midnight passes while the app is open.
- [x] 2. Full check: all tests, large text, TalkBack labels, longest names, many colours, Turkish letters, late-evening taps.
- [x] 3. Signed APK, installed on the phone. The signing key must be kept: without it, updates mean uninstalling, which deletes the logs.
- [x] 4. Short README: how to build, install and update.
- [x] 5. Ready for GitHub: screenshots, licences, and the old reference folder removed.

## The habit version

It is in the history up to commit `c113bf9`. Its unfinished tile tapping is on `feature/tap-tiles`.

## Bugs

| Bug | Where | Severity | Status |
|-----|-------|----------|--------|
| The web history sheet says "1 in a row now", but its design notes show streaks only from 2 up. | Web version, `app.js`, `renderDetail` | Low | no longer applies: no streaks |
| If saving fails, the web app still shows the tile as laid. | Web version, `app.js`, `save` | Medium | avoided: the new app saves first, then shows it |
| The web version can repeat a colour and pattern after a delete. | Web version, `app.js`, `openEdit` | Low | no longer applies: colours are chosen by hand |
| With very large text, the day sheet hid its note and Done button. The colour picker was cut off too. | `DaySheet.xaml`, `ColourPicker.xaml` | High | fixed: the middle scrolls, the button always shows |
| With very large text, the year or month name was squeezed to one letter per line. | `LogPage.xaml` | Medium | fixed: the controls wrap, and the colour key moves below the grid |
| Day numbers were hard to read across several colours. | `LogPage.xaml.cs` | Medium | fixed: plain background, or the clearer of white and dark |
| TalkBack could not find a pixel by touch, and could wander to the page behind an open sheet. | `Ui.cs`, `Sheet.cs` | Medium | fixed |
| TalkBack did not say that a day has a note, which tab is selected, or what the ready colours are. | `LogPage.xaml.cs`, `HomePage.xaml.cs`, `ColourPicker.xaml.cs` | Low | fixed |
| TalkBack cannot pick single days in the year grid. | `YearGridView.cs` | Low | open: the month view does it |
| On a small screen with the largest text, the note box is partly cut off while the keyboard is open. | `DaySheet.xaml` | Low | open: it scrolls |
