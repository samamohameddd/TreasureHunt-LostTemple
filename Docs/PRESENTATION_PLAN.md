# Presentation Plan (5-7 minutes) + simple explanations for the professor's questions

## Timing
1. Introduction + concept (0:30) - Sama
2. Team + tools (0:30) - Sama
3. Live gameplay demo (2:00) - Aly plays, others comment
4. 3D modelling + textures + materials (0:45) - Karim
5. Transformations + camera + projection (1:15) - Aly
6. Lighting + shading (1:00) - Karim
7. Animation + interaction + objective + conclusion (1:00) - Sama
(Adjust to the real contributions.)

## Simple explanations everyone should be able to give
- **Model matrix**: moves an object from its own local coordinates into the world. Built as Translate x Rotate x Scale (scale first). Unity: `transform.localToWorldMatrix`.
- **View matrix**: moves the whole world so the camera sits at the origin looking down its forward axis. It is the inverse of the camera's own transform. Unity: `camera.worldToCameraMatrix`. Our third-person camera changes this matrix every frame.
- **Projection matrix**: squashes the camera's viewing volume (frustum) into a cube so far things look smaller (perspective). Controlled by field of view (60), near and far planes. Unity: `camera.projectionMatrix`.
- **Pipeline**: vertex -> M -> world -> V -> camera space -> P -> clip space -> divide by w -> NDC -> viewport -> pixel; then rasterisation, lighting per pixel, depth test.
- **Diffuse lighting**: brightness = max(0, N . L) - surfaces facing the light are brighter (matte look).
- **Specular (Blinn-Phong)**: highlight = (N . H)^shininess with H = halfway vector between light and view direction. Higher shininess = smaller, sharper highlight (gold).
- **Phong vs Gouraud**: Gouraud lights per vertex and interpolates colours; Phong interpolates normals and lights per pixel. Our shader lights per pixel.
- **Texture mapping**: each vertex has UV coordinates; the GPU samples the image at the interpolated UV for each pixel. We tile textures by scaling UVs.
- **Shadows**: Unity renders a depth map from the sun's point of view and compares depths per pixel.
- **Animation**: values change over time each frame using `Time.deltaTime` (rotation speed, sine for floating, interpolation for the gate).
- **Why CharacterController**: simple capsule collision with walls, slopes and steps, no physics tuning needed.
