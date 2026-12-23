# VR for teaching mechanical and marine engineering

> **Built from December 2023 to February 2024**, with a few tests added in May 2024. Uploaded to GitHub in December 2026. The scripts are unchanged; only the documentation is new. [Original file dates](docs/FILE_DATES.md)
>
> **I wrote the code by hand, without AI tools.** Borrowed pieces are credited in [THIRD_PARTY.md](THIRD_PARTY.md).

Two virtual reality lessons, built in Unity for my BSc thesis, that let students step inside concepts that are hard to picture from a blackboard: the **Coriolis effect** and **ship stability**.

![Ship hydrostatics scene and Coriolis effect scene](docs/images/overview.png)

**[Short demo](https://www.youtube.com/watch?v=VIXY0VZeS0k)** · **[Full Coriolis demo](https://www.youtube.com/watch?v=khXI6QVQ60U)** · **[Thesis (PDF, in Persian)](docs/OmidAmiri_BSc_Thesis.pdf)** · **[Portfolio](https://amiribros.com/omid)**

*Utilizing Virtual Reality in Teaching Mechanical and Marine Engineering Concepts*<br>
Omid Amiri, BSc thesis, Department of Mechanical Engineering, Sharif University of Technology, January 2024<br>
Advisors: Dr. Alireza Taheri and Dr. Mohammad Saeed Seif

## Coriolis effect

Two mannequins sit at either end of a rotating plank and fire projectiles at each other. The student can watch from outside or take a seat on the plank and try to shoot a ball into a basket while it spins.

![Vector components, control panel, robot teaching the formula, and first-person view](docs/images/coriolis.png)

- Four viewpoints: beside the experiment, raised, on the rotating plank, and directly above
- Live control of rotation speed, plank length, projectile speed, gravity and the flow of time
- Projectile paths drawn for both the rotating and the stationary observer
- An optional guided lesson from an avatar of the social robot Taban, which builds up the relative velocity equation step by step with live values

## Ship stability

The student loads weight onto a ship at different distances from its centreline and sees how it responds.

![Ship controls and the forces acting on the hull](docs/images/ship-stability.png)

- Adjustable load and distance, across or along the ship
- Live roll, pitch, draft, displacement and righting moment
- Weight and buoyancy shown as arrows on the ship

## Evaluation

Twelve bachelor's, master's and PhD students tried the Coriolis lesson and filled in a questionnaire based on the Technology Acceptance Model. Eleven of them had never seen the experiment before. Mean scores out of 5:

| Criterion | Score |
| --- | --- |
| Usefulness | 4.54 |
| Helps intuition | 4.42 |
| Motivation | 4.33 |
| Attitude to the technology | 4.28 |
| Lack of anxiety | 4.25 |
| Comfort | 4.04 |
| Makes things easier | 4.04 |
| Gain in theoretical knowledge | 3.92 |

Most students said the lesson helped their intuition a great deal. The thesis concludes that it works best alongside a course, not as a replacement for one.

## Timeline

| Date | Milestone |
| --- | --- |
| Dec 2023 | Coriolis lesson built |
| Late Dec 2023 – Jan 2024 | Ship stability lesson built |
| 6 Jan 2024 | Thesis defence |
| Feb 2024 | Robotics class scene, last edits to both lessons |

## Scenes and scripts

| Scene (`Assets/Scenes`) | What it is | Main scripts (`Assets/Scripts`) |
| --- | --- | --- |
| `SampleScene` | Coriolis effect | `BehaviourScript.cs`, `NewTabanBehaviour.cs`, `VectorsLive.cs`, `GunScript.cs` |
| `ShipScene` | Ship stability | `ShipScripts/BehaviourScriptShip.cs` |
| `SocialRobotics_1` | Scene with the Taban avatar for a robotics class | `Assets/Scenes/RoboticsClass` |
| `VR_ED_TEST`, `CADtest/New Scene` | Tests | |

`Assets/OldProjFiles` holds parts reused from the [Taban VR game](https://github.com/OmidAmiriE/taban-vr-dyslexia-game), the project this one grew out of.

## Opening the project

Made with **Unity 2022.3.11f1**, XR Interaction Toolkit 2.5.2, XR Hands 1.3.0 and OpenXR.

This repository holds the code, scenes, prefabs, animations and audio. **The Taban robot model, downloaded 3D models, Asset Store packs, fonts and textures are not included**, so scenes open with missing models and materials. [THIRD_PARTY.md](THIRD_PARTY.md) lists what was used.

The thesis PDF leaves out the two published papers reprinted in its appendix. They are available from Springer: [Taban VR game](https://doi.org/10.1007/978-981-99-8715-3_14) and [tablet lexicon game](https://doi.org/10.1007/978-981-99-8718-4_30).
