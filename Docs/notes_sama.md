# Notes on my parts - Sama Mohamed (320240010)


## My area
Game logic and interface: `GameManager`, `UIManager`, `UIBuilder`, `MainMenuManager`, `CrystalCollectible`, `GateController`, `PortalController`, `PlayerInteractor`, `IInteractable`, `AudioManager`. I also set up Unity and the project, ran the scene builder, tested every feature, made the Windows build, recorded the demo video and set up the GitHub repository.

## How the game rules work
- `GameManager` is a state machine with five states: Intro, Playing, Paused, Won, Lost. The player can only move while the state is Playing.
- It is a singleton (`GameManager.Instance`), so other scripts such as the crystals and the portal can call it directly.
- A crystal calls `TryCollectCrystal()`. It refuses unless the game is Playing, otherwise it adds one to the counter, lights a gate socket and plays a sound. At 5/5 it unlocks the gate and activates the portal.
- The portal only calls `WinGame()` when it is active, and `WinGame()` checks again that all crystals are collected, so the game cannot be won early.
- The 5-minute timer counts down with `Time.deltaTime`. It stops once all crystals are collected, and the elapsed time becomes the score.
- Pause works with `Time.timeScale = 0`; the menus use unscaled time so they still animate.

## Objects I own
- **Crystal:** rotates every frame, floats with a sine wave, and is collected once (by touch or the E key).
- **Gate:** a coroutine moves the door down with `Lerp` and `SmoothStep` over 3 seconds. Five sockets light up, one per crystal.
- **Interaction:** crystals and the gate both implement `IInteractable`, so `PlayerInteractor` treats them the same way.
- **Interface:** the whole UI is built in code (canvas, panels, buttons, fades). The compass uses `Vector3.SignedAngle` to point at the nearest crystal.


## What I did and learned (testing)
I tested every feature one by one: movement, crystals, the gate, the portal, the timer, pause and restart. When the player wouldn't move, I checked the Console and the player's position, and found that Unity needed a full restart for the input setting to take effect.
##  Something I'd improve
If I had more time, I would add a pause-menu Exit button, a minimap, and a high-score table, so players can compare their completion times.