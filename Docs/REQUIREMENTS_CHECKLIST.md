# Requirements checklist - HONEST STATUS

Legend: **Written** = implemented in source code. **Verified** = confirmed by running in Unity.
The source was written without access to Unity, so NOTHING is marked Verified yet. Run the test list below, then tick the boxes yourselves.

| # | Requirement | Written | Verified in Unity |
|---|---|---|---|
| 1 | Fully interactive 3D environment | Yes (builder) | [ ] |
| 2 | Geometric 3D objects | Yes | [ ] |
| 3 | Dynamic third-person camera | Yes | [ ] |
| 4 | Mouse camera movement | Yes | [ ] |
| 5 | At least one light source | Yes (sun + point lights) | [ ] |
| 6 | Diffuse / specular / Blinn-Phong | Yes (shader + Standard) | [ ] |
| 7 | At least two textured objects | Yes (stone, tiles, grass, wood) | [ ] |
| 8 | At least three input types | Yes (keyboard, mouse, buttons) | [ ] |
| 9 | At least one animation | Yes (many) | [ ] |
| 10 | Collectible mechanic | Yes | [ ] |
| 11 | Clear objective | Yes | [ ] |
| 12 | Translation / rotation / scaling | Yes | [ ] |
| 13 | View transformation | Yes | [ ] |
| 14 | Projection transformation | Yes | [ ] |
| 15 | Real-time rendering | Yes | [ ] |
| 16 | Organised, commented code | Yes | n/a |
| 17 | Main menu | Yes | [ ] |
| 18 | HUD | Yes | [ ] |
| 19 | Pause and restart | Yes | [ ] |
| 20 | Winning condition + lose condition | Yes | [ ] |
| 21 | GitHub-ready (.gitignore, README) | Yes | [ ] |
| 22 | Contribution sheet | Yes (needs real names/dates) | n/a |
| 23 | Gameplay screenshots | **No - you must take them** | [ ] |
| 24 | Report outline | Yes | n/a |
| 25 | Demo video plan | Yes | n/a |
| 26 | Presentation plan | Yes | n/a |

## Not included / limitations
- Not compiled or run here: expect to fix small compile errors or tune values (speeds, positions) on first run.
- No minimap (a compass arrow pointing to the nearest crystal is included instead).
- Audio is synthesised (chimes, simple ambient pad), not professional recordings.
- Screenshots, the 8-10 page PDF and the demo video must be produced by the team from the running game.

## Test list (tick each in Unity)
Game starts - main menu buttons work - Instructions/Back - Start fades into the game - intro camera flies in - player moves relative to camera - mouse look works, no extreme pitch - jump + gravity - cannot walk through walls/trees/pillars - camera does not go under ground or through walls - each of 5 crystals collects once only - counter 0/5..5/5 - sockets on gate light up - timer counts down - gate stays closed before 5/5 - E at gate before 5/5 shows "sealed" message - gate sinks at 5/5 - portal lights up - walking into portal before 5/5 does nothing - portal at 5/5 shows win screen with time - timer expiry shows game over - Esc pause/resume - Restart - Main Menu - F1 matrix overlay - no red errors in Console - no pink (missing) materials - FPS 30-60.
