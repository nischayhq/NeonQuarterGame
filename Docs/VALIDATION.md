# Validation report — 24 October 2026

Overall status: **Blocked for production release; static checks passed.**

## Executed evidence

- Offline validator parsed package/configuration/action/assembly JSON and IL2CPP preservation XML.
- All shipped Assets entries have metadata, each GUID is unique, and the bootstrap scene script GUID resolves.
- Enabled startup-scene GUID matches the scene metadata.
- All seven Drive actions and their binding targets resolve.
- Eight original PNG headers and three mono PCM audio files checked.
- All 20 C# files passed Pygments lexical token and delimiter checks; this is not C# compilation.
- Required script filenames exist; no TODO or NotImplementedException markers were found.
- Bash build-runner syntax passed `bash -n`.
- Original car body art was visually inspected as a contact sheet. No in-engine visual inspection occurred.
- ZIP integrity and source inventory are checked during packaging.

Exact executed source commands: `/usr/bin/python3 Tools/validate_source.py` and `bash -n Tools/unity-ci.sh`.
`Docs/static-validation.json` records the machine-readable result.

## Not executed

| Criterion | Status | Reason |
|---|---|---|
| Unity package import and C# compilation | Blocked | No Unity Editor or C# compiler |
| 17 EditMode tests | Not run | No Unity test runner |
| 2 PlayMode tests | Not run | No Unity runtime |
| URP generated asset import / shader compilation | Not run | Requires Editor |
| Gameplay, input and garage runtime smoke test | Not run | Requires Editor/player |
| Android ARM64 AAB build | Blocked | Editor/platform SDK unavailable |
| iOS Xcode export and signed device build | Blocked | Editor/macOS/Xcode/signing unavailable |
| Device performance, touch and visual correctness | Not run | No target devices |

The included NUnit/Unity tests are authored coverage, not passed tests. No successful build or runtime result is claimed.
No baseline repository was supplied and no pre-existing Unity failures could be observed.

## Next blocking validation

A licensed Unity 2022.3 Editor must import and compile this project, execute both test suites,
and build Android ARM64 / iOS artifacts before it can be considered a release candidate.
The batch entrypoints and release gate document are supplied; no Inspector wiring is required by design.

## API references consulted

- https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/api/UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.html
- https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/api/UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera.GridSnapping.html
- https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/api/UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset.html
- https://docs.unity.cn/Documentation/ScriptReference/PlayerSettings.Android-targetArchitectures.html
- https://docs.unity.cn/cn/2022.3/Manual/AssemblyDefinitionFileFormat.html
