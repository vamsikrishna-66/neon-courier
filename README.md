# Neon Courier

I wanted to make a fast arcade game where the player has to read the road ahead and react instead of just holding a movement key. Neon Courier is a three-lane delivery run through a neon city, viewed from a chase camera behind the bike.

The challenge builds as the traffic gets faster. You can steer around vans, jump low barriers and pick up parcels. Every fifth delivery gives you a short boost, and a run ends when you collect 20 parcels or lose all three lives.

## Controls

- A / D or left / right arrow to change lanes
- Space to jump
- P to pause or resume
- R to restart

## Development

I used Unity and C# to handle the lane movement, scrolling city, traffic generation, collision checks and scoring. The road and scenery are generated at runtime, and the camera follows the courier's movement. The best score is saved locally so the player can come back and try to beat it.

## Getting started

Open the project in Unity 2022.3 LTS using Unity Hub, open `Assets/Scenes/Game.unity` and press Play. The game uses Unity's built-in input manager and render pipeline. No additional art or packages are needed.
