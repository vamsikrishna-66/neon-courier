# Neon Courier

A three-lane arcade delivery game. Collect 20 gold parcels without losing all three lives. Traffic and road stripes speed up as the run progresses.

## Launch

1. Install Unity 2022.3 LTS using Unity Hub.
2. In Hub, choose Add > Add project from disk and select this directory.
3. Open `Assets/Scenes/Game.unity` and click Play. The board, camera, lighting, objects and HUD are created at runtime using built-in primitives, so external art assets are unnecessary.
4. Use the Game tab, preferably at 16:9. If Unity prompts to regenerate missing project settings, accept its defaults. The scripts use the built-in Input class, so use Input Manager (Old) or Both under Project Settings > Player > Active Input Handling.

## Controls

A / D or Left / Right: switch lanes. P: pause/resume. R: restart.

## Objective

Win at 20 parcels. A collision removes a life, with a short invulnerability period. Red traffic is dangerous. Each parcel earns 100 points and each avoided traffic block earns 10. The best completed-run score persists locally.

## Project layout

- `Assets/Scenes/Game.unity` - entry scene
- `Assets/Scripts/` - gameplay, controls, rendering and UI
- `ProjectSettings/` - editor version and build scene
- `Packages/manifest.json` - built-in dependencies

The gameplay uses simple procedural geometry and the Built-in Render Pipeline.

## Validation

The project source and structure were checked outside Unity. Editor play-mode and builds require a local Unity installation.
