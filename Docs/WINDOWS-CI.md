# Windows Unity validation

The runner must run as the Windows user with an activated Unity license. The workflow reads ProjectSettings/ProjectVersion.txt and uses that exact Hub Editor version at C:\Program Files\Unity\Hub\Editor\<version>\Editor\Unity.exe. Custom installations can set UNITY_EDITOR_PATH to Unity.exe, then restart the runner.

Tools/unity-ci.ps1 accepts -TestPlatform EditMode or -TestPlatform PlayMode. The workflow runs both sequentially in the runner checkout, outside the user's working project. Graphics stay enabled. Each suite has a 25-minute timeout. A nonzero exit, missing/invalid NUnit XML, zero executed tests, failed tests, or non-passing result fails CI. Skipped counts are reported for review. XML, Editor logs and commit/version metadata are uploaded as unity-results-<run>-<attempt>, including on failure.

This validates Editor tests, not Android/iOS builds, device performance, or visual quality. Boot tests read the user's existing game save without saving progress. Save tests must use temporary directories; never add tests writing to the real persistentDataPath.

Runs are triggered on repository pushes and manual dispatch, not fork PR events. Keep the runner terminal open, laptop awake and connected. Avoid concurrent Unity work on this 8GB machine.
