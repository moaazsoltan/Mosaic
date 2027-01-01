# Mosaic

A year-in-pixels app for Android. Make a log (mood, sleep, reading), give each colour a meaning, and colour in one pixel a day.

Everything stays in a database on the phone. There is no account, server or backup, so **uninstalling the app or losing the phone loses the logs**.

## What you need

- .NET SDK 11 with the Android workload: `dotnet workload install maui-android`
- Microsoft OpenJDK 21, with the system variable `JAVA_HOME` pointing to it
- The Android SDK, with the user variable `ANDROID_HOME` pointing to it
- A 64-bit phone with Android 7 or newer

## Build

Run these in PowerShell, from the project folder.

Run the tests:

```powershell
dotnet test tests\Mosaic.Core.Tests
```

Build the signed app:

```powershell
powershell -ExecutionPolicy Bypass -File .\build-release.ps1
```

It asks for the signing key password, takes about two minutes, and makes `artifacts\Mosaic-<version>.apk`.

## The signing key

The key is `MosaicKey\mosaic.keystore` in your Windows user folder. It is not in this repository. Android only accepts an update signed with the same key as the installed app.

- **Keep a copy of the key and its password off this PC.** Without both, updating means uninstalling first, which deletes the logs.
- On a new PC, put the key back in that folder before building. If the script finds no key, it offers to make a new one, and that one cannot update the installed app.

## Install

Send the APK to the phone, open it there, and allow the install when Android asks.

Or, with USB debugging on and the phone connected:

```powershell
& "$env:ANDROID_HOME\platform-tools\adb.exe" -d install -r artifacts\Mosaic-1.0.apk
```

## Update

1. In `src\Mosaic.App\Mosaic.App.csproj`, raise `ApplicationVersion` by one (1, 2, 3) and change `ApplicationDisplayVersion` (1.0, 1.1). Android refuses a lower `ApplicationVersion` than the installed one.
2. Build the signed app again.
3. Install the new APK over the old one. **Do not uninstall first.** The logs stay.

Never change `ApplicationId`. Android would treat it as a different app, with no logs in it.

## Where things are

- `src\Mosaic.Core`: rules and storage, without any screens
- `src\Mosaic.App`: the screens
- `tests\Mosaic.Core.Tests`: tests for the rules and storage
- `tasks\todo.md`: the plan and the list of known bugs
