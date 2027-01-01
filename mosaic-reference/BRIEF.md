# Brief: Mosaic for Android

A simple habit tracker for one person on one Android phone, built with .NET MAUI.
Everything else in this folder is reference. Keep the design and the rules, and rewrite the code freely.

## Decided
- Android only, .NET MAUI.
- Data lives in a local database on the phone.
- No server, sync, login or backup.

## Ask me before writing code
Reuse the web screens inside MAUI, or write new screens in C# with SQLite?

## First step
Check that the MAUI workload and the Android SDK are installed.

## What's here
| Path | Use |
| --- | --- |
| `DESIGN.md` | Colours, type, layout and behaviour |
| `screens/` | What it should look like. Ignore the "Synced with home" line |
| `tiles/` | All 36 tiles as SVG, named for use as MAUI images |
| `fonts/` | Gabarito as TTF, the format MAUI needs |
| `appicon.svg` | App icon |
| `web-source/` | The working web version. `logic.js` holds the date and streak rules |

## Don't carry over from web-source
In `store.js`: `sync`, `dirty`, `since`, `serverId` and `shouldTake`.
In `app.js`: the sync section, the status line and the service worker.
In `tests/`: everything except the two tests on streaks and dates. Port those two first.
The tests are for reading only: some files they import are not in this folder.
