# Gear and setup

What the studio PC has and how it's wired, as recorded in past chats. Install steps live in the [main runbook](../../README.md#2-focusrite-scarlett-solo-and-daws). [Back to index](README.md)

## Hardware

- **Interface:** Focusrite **Scarlett Solo 3rd Gen**, driver **Focusrite USB ASIO**, 44.1 kHz, 256-sample buffer (128 or lower when playing through amp sims). Guitar/bass go into **Input 2** (Inst/Hi-Z, 48V off). Speakers on the rear outputs; headphones and rear outs share one signal and one analogue knob, which can't be MIDI-mapped.
- **Controller:** Akai **MPK mini 3** on program 1 "MPC" (pad 1 = note 36). Knob **K1 sends CC70** and is mapped to Live's Main volume. Its knobs are one-way (no LED feedback). Remote is on for it in Live.
- **Also seen:** a USB digital piano (model unknown), Blue Yeti USB mic (on Dec 15, 2026, replugging it made **USB Advanced Audio Device** reconnect, so that appears to be its Windows name for both mic and headphone out), **Blue Matrix** Bluetooth headphones (paired to the motherboard's built-in Bluetooth; earlier notes mistook them for the Yeti's headphone out), a TONEX pedal (line-level), monitor speakers, guitar, a bass guitar (bought Nov 2026) and an acoustic drum kit.
- **Onboard audio:** MSI PRO B650M-A WIFI, Realtek, on the MSI Realtek HD Universal Driver 6.0.10007.1. Back jacks: pink mic, blue line in, green out.
- **Display:** LG 4K TV at 3840×2160 with Just Scan on.

### Gear suggested but not bought

- **Two-way controller:** Behringer **X-Touch Mini** (~$60; Control Surface = MackieControl). Others: Icon Platform M+, FaderPort 8, X-Touch / X-Touch One, Launch Control XL Mk3, Push 3. Avoid for two-way: Akai MIDImix, Korg nanoKONTROL.
- **Monitor controller** to mute speakers separately: Mackie Big Knob Passive.
- **Lit pad grid:** Push 2 (used), Push 3, Akai APC64, Launchpad Pro MK3.
- **E-drum conversion of the acoustic kit:** mesh heads (Remo Silentstroke, Evans dB One), Roland RT-30 triggers, Roland TM-6 Pro module → SSD5; low-volume cymbals (Zildjian L80, Sabian Quiet Tone). Cheapest good start: TM-6 Pro + triggers on kick and snare.
- **Bass setup for beginners:** action at the 12th fret E 2.4–2.8 mm, A ~2.4, D ~2.2, G 2.0–2.4. Set relief first (~0.3 mm at the 8th fret, quarter-turn truss adjustments), then saddles, then nut. Intonation: fretted 12th sharp → saddle back; flat → forward.

## DAW history

1. **Cubase** with HALion Sonic and the digital piano (Oct 2026).
2. **Pro Tools Ultimate** 30-day trial via Avid Link (Oct 2026).
3. Both uninstalled **Nov 4, 2026**, keeping HALion, TONEX and SSD.
4. **Ableton Live 12 Suite** (12.4.16), bought under a new email after an earlier trial.

## Plug-ins in use

| Plug-in | Notes |
| --- | --- |
| IK **TONEX** (VST3 + standalone "TONEX 2") | TONEX CS 2.2.0 authorized. **MESA/Boogie Reference** collection registered Nov 7, 2026 (see Troubleshooting for the Purchased issue). |
| **Steven Slate Drums 5** (Free) | `SSDSampler5`, kit Deluxe 2 Free. Managed with Steven Slate Audio Center. Used with the **SSD5 (Drumverter)** rack for drum names. User Library preset "SSD Metal Starter - Dry and Tight". |
| **TSE B.O.D.** 3.0.0 (VST2) | Free bass amp. In `Documents\VST2` (Live's VST2 folder) and `C:\Program Files\VstPlugins\TSE AUDIO`. |
| **iZotope Ozone 12 Advanced** 12.2.0 | 10-day trial from Dec 6, 2026; on Main with the Punk Rock target. |
| **Ample Bass P** | 7-day demo plus the 4.6 GB library. |
| HALion Sonic 7, Melodyne 5, Groove Agent SE | From the Cubase days. |
| Audio Assault **Amp Locker** 1.6.0 | Not installed; beat3 still references it. |

## Projects

- **beat3** (`beat3.als`): GUITARS group (5 R / 6 L), 3 INT BRK, 7 BASS, DRUMS; TONEX on guitars and bass. Crashes on Ctrl+Alt+M and has TONEX noise (see Troubleshooting).
- **beat3 Dry**: `Documents\Codex\2026-11-12\if-i\outputs\beat3 Dry Project\beat3 Dry.als`, a copy without effects (SSD5 kept), plus `withBell.als` and `withBell rebuilt.als`. The withBell song became **Mango Chili** (cover art: `Documents\Codex\2026-12-06\x20-mango-and-chili\outputs\mango-chili-covers.zip`).
- **Moon Marauder** (`moon.als`, same folder): guitar `Moon Marauder.mp3`, 95 BPM, 3:27, two guitar tracks (the second is the same file two bars later), Drums with SSD5 + Drum Buss. Sections: A 1, B 9, C 17, D 25, Break 41, C 42, D 50, A 67, B 75 (A vs B least certain).
- Older: Pro Tools sessions "Punk Rock Guitar" and "Guitar Preset"; a guitar MP3 at `Documents\Codex\2026-10-25\cont\outputs\Untitled.mp3`; TONEX guitar-track instructions at `Documents\Codex\2026-11-05\make\outputs\Ableton_Guitar_TONEX_Instructions.md`.

## Custom tools

### MPK Pad Editor

- Remaps the MPK mini 3 pads by writing programs to the device (SysEx), so recordings store the notes you mean. Source and installer: [`snapshot/desktop/MpkPadEditor`](../../snapshot/desktop/MpkPadEditor).
- **Open:** Vicinae (Win+D) → `mpk`, or Start → MPK Pad Editor. It takes you to desktop 1 and appears in front of Live. Closing the window is enough.
- Draws the whole MPK (knobs, joystick, buttons, display, 25 keys, pad banks A/B) and lights it live as you play. Click a pad to pick a drum; drag pad to pad to swap; **Punk** and **Default** layouts; **Send** with **Apply now** works while Live is open.
- Drum names come from `moon.als`'s Drumverter, so they don't follow other sets. Clicking pads on screen makes no sound.
- Backups of all programs before the first write: `%LOCALAPPDATA%\MpkPadEditor\backups`. Manual fallback: Akai's MPK mini 3 Program Editor (with Live closed). Don't swap pads inside a Drum Rack, or old clips play the wrong drums.

### RetryTake Remote Script

- A Python Remote Script triggered by an MPK pad (learned on first press). In Arrangement it removes the previous take, arms the selected guitar track with Monitor In, and records from 0:00.
- Lives in `User Library\Remote Scripts\RetryTake`; select it in Live's MIDI settings. Restart Live after editing it. The last version was never tested with a real take.

### Ableton Last Set launcher

- Opens the most recently saved `.als`, or loads it into an empty Untitled set if Live is already open. Vicinae → "last set".

### DAW Sync (prototype)

- For swapping tracks with a friend on Cubase: shared tracks go as WAV stems from bar 1 plus a manifest (tempo, time signature, sample rate). Rust server + Python agent `dawsync.py` (push, pull, log, resolve). Incoming tracks arrive read-only as `incoming/<owner>/[LOCKED] Name.wav`; only a track's owner can change it.
- Flags plug-in conflicts (e.g. `--requires ToneX` → use printed audio or ask for a dry stem) and blocks sample-rate mismatches.
- Never tested with real bounces or across two PCs. The project folder was deleted with its session.

## Desktop workflow for music

- AutoHotkey `NativeDesktops.ahk` keeps **Ableton (maximized) and the MPK Pad Editor on desktop 1**, TONEX standalone on 2, Firefox/Chrome on 3, Claude/ChatGPT on 4, sound settings on 10. Win+1…0 switch desktops; Win+A goes to 4; Ctrl+Q closes the focused app.
- Taskbar at the bottom with auto-hide, so Live gets the full screen.
- When an assistant needs to click inside Live, Live has to be on screen: Live's number boxes ignore background clicks.
