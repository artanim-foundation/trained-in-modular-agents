# Licences

This repository is a fork of
[google-deepmind/mujoco_playground](https://github.com/google-deepmind/mujoco_playground).

## Artanim contributions

| What | Licence |
|---|---|
| Source code: Python, C#, shell scripts, YAML configs, MJCF generators, Unity scripts | Apache-2.0 ([LICENSE](LICENSE)), as upstream |
| Artanim motion capture (`animations/` submodule) | CC BY-NC 4.0, Artanim Foundation |


CC BY-NC 4.0 legal code: <https://creativecommons.org/licenses/by-nc/4.0/legalcode>.


## Third-party code and data in Artanim files

| Path | Origin | Licence |
|---|---|---|
| `modular_agents_envs/Runtime/Scripts/Utils.cs` | [modular-agents](https://github.com/Balint-H/modular-agents), Bálint Hodossy | Apache-2.0 |
| `modular_agents_envs/Runtime/Plugins/DebugGUI/` | [DebugGUIGraph](https://github.com/WeaverDev/DebugGUIGraph), Isar Arason (WeaverDev) | MIT ([LICENSE.md](modular_agents_envs/Runtime/Plugins/DebugGUI/LICENSE.md)) |
| `modular_agents_envs/Runtime/Scripts/SmoothFollow.cs` | Derived from the Unity Standard Assets `SmoothFollow` script | Unity Companion License |
| `modular_agents_envs/Runtime/RecordingScriptsAnimControllers/35_18_CMU_jogging.fbx` | CMU Graphics Lab Motion Capture Database | Free use and inclusion with credit, see below |

The data used in this project was obtained from mocap.cs.cmu.edu. The
database was created with funding from NSF EIA-0196217.

## Dependencies not stored here

Python packages (`pyproject.toml`, `uv.lock`) and Unity packages
(`Packages/manifest.json`: `org.mujoco` and `bin.mujoco` Apache-2.0,
`com.github.modular-agents.*` Apache-2.0, `com.github.asus4.onnxruntime` MIT,
`com.unity.*` Unity Companion License) are fetched by their package managers
and keep their own licences.
