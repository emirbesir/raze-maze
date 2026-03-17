<div align="center">

# Raze Maze

Navigate a dark labyrinth as a rat using a custom shader-based vision system in this 3D puzzle-platformer.

![Last Commit](https://img.shields.io/github/last-commit/emirbesir/raze-maze?style=flat&logo=git&logoColor=white&color=0080ff)
![Top Language](https://img.shields.io/github/languages/top/emirbesir/raze-maze?style=flat&color=0080ff)
![Unity](https://img.shields.io/badge/Unity-FFFFFF.svg?style=flat&logo=Unity&logoColor=black)

_Result: **Top 20 out of 255 teams** — StartGate Jam 2025_

_Made and tested with **Unity 2022.3.62f3**_

</div>

## Gameplay

You play as a rat in a nearly pitch-black maze. You can see your immediate surroundings passively, but to reveal the rest of the layout you need to use your "sniff" ability — a sonar-like expanding wave that temporarily illuminates the environment. Collect cheese to progress and upgrade your vision capabilities.

## Screenshots

<!-- Add screenshots to docs/img/ and update the paths here -->
_Coming soon_

## Technical Highlights

- **Custom Post-Processing Shader:** Three-layered vision system simulating rat sight:
  - **Passive Proximity:** Constant-radius view with falloff around the rat
  - **Active Pulse (Sniff):** Player-triggered expanding sonar wave
  - **Memory System:** Revealed areas stay visible for 2-10 seconds (upgradeable)
- **Dual RenderTexture Buffer:** Decay shader passes on two RenderTextures for memory visualization
- **Edge Detection:** Depth and normal sampling to highlight environment boundaries
- **Upgrade Progression:** Six vision presets (Very Poor → Excellent) — proximity radius, pulse range, and memory duration scale up

## Links

- [Play (itch.io)](https://calippooo.itch.io/raze-maze)
- [Video (YouTube)](https://www.youtube.com/watch?v=SFIbsuxqi8E)
