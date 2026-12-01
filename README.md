# Just Walk Always On

Independent VB.NET remake inspired by the behaviour/configuration of the user's Just Walk installation. It does not reuse the original DLL or source code.

## Features
- Always enabled; no toggle key or button handler.
- Keeps the supplied settings: multiplier 2.0, speed cap 5, events disabled.
- Restores tracked NPC speeds while an event is active when `ApplyDuringEvents` is false.

## Build
Open `JustWalkAlwaysOn/JustWalkAlwaysOn.vbproj` in GitHub Codespaces and build with the Stardew ModBuildConfig package. The output mod folder should contain `JustWalkAlwaysOn.dll`, `manifest.json`, and `config.json`.

This is an initial reconstruction and must be tested in-game on the target Android SMAPI setup. The original mod's DLL/PDB were inspected for metadata and symbols only; their code is not included.
