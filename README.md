# LiteEmu

A light Android emulator app for Windows (personal use).
It uses QEMU as the engine. LiteEmu gives you the clean app on top.

## Get the EXE (no coding)

1. Make a new repository on GitHub.
2. Upload ALL the files from this folder (keep the `.github` folder too).
   - If `.github/workflows/build.yml` is missing after upload:
     Add file > Create new file > name it `.github/workflows/build.yml`
     and paste the content of that file.
3. Open the **Actions** tab. Wait for "Build LiteEmu EXE" to finish (about 3 minutes).
   If it does not start: click it, then **Run workflow**.
4. Open the finished run. At the bottom, download **LiteEmu-exe**.
5. Unzip it. You get `LiteEmu.exe`. Double click it.

## First time use

1. Open **Settings**:
   - Press **Install QEMU**, wait, then **Auto-detect**.
   - Press **Download ADB**.
   - Press **Enable Windows Hypervisor Platform**, then restart the PC.
   - Press **Get Android-x86 (light)** and download an ISO. Choose it with Browse.
2. Open **Instances**: pick **Low-end PC** if your PC is weak.
3. Press **1 Create disk**, then **2 Install Android (ISO)**. Follow the steps shown.
4. Force stop, then press **Start**.
5. In Android: Settings > About > tap Build number 7 times > turn on USB debugging.
6. Open **Apps and ADB**, press Refresh. Drag an APK into the window to install.

## Features

- Multiple instances, presets (Low-end / Balanced / High)
- Fast start with snapshot (press Stop to save it)
- APK install by drag and drop, app list, launch, uninstall, clear data
- ADB devices, connect, screenshot, push file, shell command
- Key mapping: keyboard key becomes a tap (pick the spot on a screenshot)
- CPU and RAM panel, speed tweaks

## Honest notes

- Some games block emulators.
- Heavy 3D games will be slow on weak PCs (Android runs without a real GPU here).
- Key mapping uses ADB taps, so there is a small delay. Fine for slow games, not for fast shooters.
- Fast start (snapshot) is experimental. If it fails, LiteEmu starts normally by itself.
