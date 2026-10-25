# Release gates — outstanding

- Import with Unity 2022.3.62f1 and resolve packages; require zero compiler/import/Console errors.
- Execute all EditMode tests and archive XML results. Include PlayMode integration coverage for boot, replay,
  scene reload, garage purchases, exactly-once reward, false start and focus loss.
- Build Android ARM64 IL2CPP AAB and iOS IL2CPP Xcode output; verify native architecture and stripping.
- Validate modern Android page-size requirements against the selected Editor patch and built libraries.
- Validate iOS with current Xcode, provisioning and physical devices.
- Test three concurrent touches (clutch/throttle/shift), touch cancellation, phone interruptions, safe areas and aspect ratios.
- Profile sustained 60 FPS, thermal behaviour, audio, memory and allocations on low/mid-range Android and iOS devices.
- Exercise storage denial, full disk, interrupted save writes, corrupted primary/backup and app upgrade.
- Replace or expand art/audio/content to the intended commercial quality bar; test economy and difficulty with users.
- Complete signing, store metadata, privacy declarations and release policy checks.

These checks cannot be marked passed from static source inspection.
