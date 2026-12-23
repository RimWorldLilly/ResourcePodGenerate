# AI_WORK_GUIDE.md

## Project overview

- Mod: Resource Pod Generate
- Package ID: `Lilly.ResourcePodGenerate`
- Target: RimWorld 1.7 only
- Dependency: Harmony 3.0
- Purpose: configure resource-pod market value budget, per-stack count and maximum separate stack entries per pod.

## Project layout

- `About/About.xml`: metadata, icon, supported version, dependency and version.
- `Source/ResourcePodGenerate.csproj`: .NET 10 project, preserves assembly name `ResourcePodGenerateLillyPatch`.
- `Source/ModPatch.cs`: Harmony bootstrap and replacement for `ThingSetMaker_ResourcePod.Generate`.
- `Source/Settings.cs`: persisted settings, normalization and defaults.
- `Source/ModUI.cs`: Mod Settings window.
- `Build.bat`: root Release build.
- `Assemblies/ResourcePodGeneratePatch.dll`: build output.

## Implementation notes

- The Harmony ID remains `Lilly.ResourcePodGeneratePatch`.
- The Generate Prefix reuses vanilla `RandomPodContentsDef(false)`, `GenStuff.RandomStuffByCommonalityFor`, `ThingMaker.MakeThing`, and market-value calculation.
- A fresh resource ThingDef is selected for each output entry to allow variety in one pod.
- `maxStacksPerPod` limits the number of individual item stacks added to the output list, not the number of incidents or pods spawned.
- The old Scribe key `resourcePodGeneratePodMax` is preserved for compatibility with previously saved settings, although its displayed meaning is clarified.
- Numeric values are clamped to finite positive ranges. Market value max is at least min, stack max is at least stack min.
- The replacement is direct C# code; it no longer assumes IL constant locations or a local variable index.

## Build

Target framework `net10.0`. References are game-root `Assembly-CSharp.dll`, game-root `UnityStubs.dll`, and Harmony 3.0. Output is `Assemblies/ResourcePodGeneratePatch.dll`. Run root `Build.bat`.

## GitHub Actions

`.github/workflows/build.yml` checks out `RimWorldModBase/dll`, installs .NET SDK 10, and builds `Source/ResourcePodGenerate.csproj` with `GameRoot` and `HarmonyPath` pointing to those reference files. The project assembly name matches the existing output `ResourcePodGeneratePatch.dll`. A changed Release DLL is committed to `Assemblies/ResourcePodGeneratePatch.dll`; unchanged output creates no commit. The build commit updates `About/About.xml` and `CHANGELOG.txt` and includes `[skip ci]`.
