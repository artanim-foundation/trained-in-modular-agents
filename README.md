<p align="center"><img src="img/artanim_banner.jpg" alt="Artanim Playground banner" width="100%"></p>

# Trained in Modular Agents



Physics-based character animation controllers trained in Unity3D, using [Modular Agents](https://github.com/Balint-H/modular-agents). This is used as a baseline to compare with training in MJX, as can be found in [Artanim Playground](https://github.com/artanim-foundation/artanim-playground). Paper, code and further details can be found in the [project web page](https://artanim-playground.github.io/).


Developed by the [Artanim Foundation](https://artanim.ch).
<a href="https://artanim.ch"><img src="img/artanim_logo2.png" alt="Artanim"></a>


## Quick start

Open the Unity project (latest tested version: 6000.3.3) found in [unity_modular_agents/](unity_modular_agents/), open the scene in 
[unity_modular_agents/Assets/scene4LLrelaxed_DM/](unity_modular_agents/Assets/scene4LLrelaxed_DM/) and press play.

To test another DeepMimic policy, change both the controller and the animation file (used to calculate the phase).

To test DReCon policies, open scene [unity_modular_agents/Assets/scene4LLrelaxed_DReCo](unity_modular_agents/Assets/scene4LLrelaxed_DReCon), and press play, or change both the controller and the animation file in the same way.

For training, the [Modular Agents](https://github.com/Balint-H/modular-agents). project has detailed information and guidelines.


## Licences

- Code: Apache-2.0 ([LICENSE](LICENSE)), as the Modular Agents project
- The [Artanim motion capture data]("https://github.com/artanim-foundation/artanim-playground-animations.git") used , the data derived from it and the demo checkpoints: CC BY-NC 4.0.
- Details, third-party code and credits: [LICENSES.md](LICENSES.md) and
  [NOTICE](NOTICE).

## Funding

This work was funded by the European Union's Horizon Europe programme
under grant agreement No 101135025 ([PRESENCE](https://artanim.ch/project/presence/)), by the Swiss State Secretariat
for Education, Research and Innovation (SERI, ref. 1131-52104), and by the
Swiss National Science Foundation (SNSF) through the [ABC-Space project](https://artanim.ch/project/abc-space/)  (grant
10000279).  Views and opinions expressed are however those
of the author(s) only and do not necessarily reflect those of the European
Union or the granting authority. Neither the European Union nor the granting
authority can be held responsible for them.

<img src="img/logos_white.png" alt="funding logos">


