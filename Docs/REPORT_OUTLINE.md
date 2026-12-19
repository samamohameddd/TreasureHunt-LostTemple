# Final Report Outline (8-10 pages PDF)

1. **Cover page** - "3D Treasure Hunt: The Lost Temple", Computer Graphics course, Sama Mohamed (320240010), Karim Hassan (320240020), Aly Deyab (320240059), date, GitHub link.
2. **Tools and frameworks** - Unity (Built-in RP), C#, Blender (optional/not used), GitHub, procedural asset generation via editor script.
3. **Game overview and story** - explorer, ancient temple, five golden crystals, gate, portal.
4. **Objective and mechanics** - collect 5/5, timer 5:00, gate unlock, portal win, lose on timer expiry, pause/restart. State machine in `GameManager` (Intro, Playing, Paused, Won, Lost).
5. **3D modelling and environment design** - primitives, custom hexagonal-bipyramid crystal mesh, prefabs (Crystal, Tree, Rock, Bush, Pillar), layout (spawn, paths, ruins, temple wall + gate, temple interior, portal).
6. **Model, View, Projection transformations** - explain `clip = P * V * M * v`; show `GraphicsTechniqueDemo` F1 overlay screenshot; T*R*S order; Unity's left-handed system; NDC and viewport mapping.
7. **Camera system** - orbit math (yaw/pitch to rotation, offset behind pivot), pitch clamp, SphereCast wall avoidance, ground clamp, SmoothDamp, intro fly-in, perspective FOV 60.
8. **Lighting and shading** - directional light + soft shadows, trilight ambient, fog, point lights; Blinn-Phong equation (diffuse N.L, specular (N.H)^shininess, ambient); gold shader code excerpt; compare rough stone vs shiny gold screenshot.
9. **Texture mapping and materials** - procedural tileable textures, UV mapping, tiling per object, material table (name, shader, texture, smoothness/metallic).
10. **Animation and interaction** - crystal rotate+float, gate sinking, portal ring, flicker, explorer limbs, particles; inputs: keyboard, mouse, buttons; E interaction via `IInteractable`.
11. **Screenshots** - take from the running game only: main menu, intro shot, environment, crystal close-up (specular), textured wall/ground, HUD, gate locked / open, portal active, pause, win, lose, F1 overlay.
12. **How to run** - copy from README.
13. **Team contribution division** - from `CONTRIBUTIONS.md` (actual).
14. **Conclusion** - what was learned, limitations, future work (minimap, normal maps, real models).
