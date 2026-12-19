# Demo Video Plan (target 3-4 minutes, real gameplay, screen recording)

| Time | Show | Say |
|---|---|---|
| 0:00 | Main menu (rotating crystal), click Instructions then Back | Title, team, controls |
| 0:20 | Start Game - fade, cinematic intro camera, mission text | Camera view transformation |
| 0:40 | Walk with WASD, orbit with mouse, jump | Third-person camera, gravity, CharacterController |
| 1:05 | Pause (Esc) then Resume | Pause menu |
| 1:15 | Look at stone ground/walls/wood door; orbit around a crystal in sun vs shade | Textures, diffuse + specular highlights, shadows |
| 1:40 | Collect crystal 1 (E), then more by walking in; counter, messages, particles, sound | Collectible mechanic |
| 2:10 | Press F1 near the demo cube | Model/View/Projection matrices |
| 2:25 | Try the gate before 5/5 (E) - sealed message; sockets lit | Interaction, locked gate |
| 2:40 | Collect the last crystal: gate sinks, portal activates | Animation |
| 3:00 | Walk through the temple into the portal, win screen with time | Win condition |
| 3:20 | (Optional) Show game-over by letting the timer expire in a quick test | Lose condition |
Tip: reduce the timer (`GameManager.timeLimit`) to 20 s for a quick lose-screen recording, then set it back to 300.
