# Aly's Study Notes

## Player Movement, Camera, Graphics Transformations, and Animation

### 1. How the game works

-   `TreasureHuntBuilder` creates the game scenes in the Unity Editor.
-   During Play mode, the player moves using WASD and the camera follows
    and rotates around the player.
-   The player must collect all five crystals. Each crystal can only be
    collected once.
-   After collecting all five crystals, the gate opens and the portal
    becomes active.
-   Touching the active portal completes the game. If the timer reaches
    zero before all crystals are collected, the player loses.
-   The game uses Unity's Model-View-Projection rendering pipeline and
    Blinn-Phong lighting for the gold material.

### 2. PlayerMovement.cs

**Purpose:** Controls the player's movement, rotation, jumping, and
gravity.

-   Reads horizontal and vertical input using `Input.GetAxisRaw`. These
    values represent left/right and forward/backward movement.
-   Normalizes the input direction so diagonal movement is not faster
    than straight movement.
-   Makes movement camera-relative. It calculates the input angle with
    `Mathf.Atan2`, then adds the camera's Y rotation. This means
    pressing W moves the player forward relative to the camera's
    direction.
-   Uses `Mathf.SmoothDampAngle` to rotate the player gradually instead
    of snapping instantly.
-   Applies gravity over time using
    `verticalVelocity += gravity * Time.deltaTime`. When grounded,
    vertical velocity is kept near `-2` to maintain contact with the
    floor.
-   Calculates jump speed using `sqrt(height * -2 * gravity)`. With a
    jump height of 1.6 and gravity of -20, the launch speed is
    approximately 8.
-   Uses `CharacterController.Move` to move while handling collisions,
    slopes, and steps. It does not require a Rigidbody.
-   Ignores player input when `GameManager.IsPlaying` is false.

**Important idea:** `Time.deltaTime` makes movement depend on elapsed
time rather than frame rate.

### 3. ThirdPersonCamera.cs

**Purpose:** Creates a third-person camera that orbits the player and
avoids obstacles.

-   Mouse movement changes the camera's yaw and pitch. Pitch is limited
    to the range from -5 to 65 degrees.
-   The camera position is calculated from a pivot above the player, a
    rotation, and a distance behind the player.
-   A `Physics.SphereCast` checks for walls between the player and
    camera. If an obstacle is found, the camera moves closer. A sphere
    cast helps prevent the camera from clipping around obstacle edges.
-   A downward ray checks that the camera does not go below the ground.
-   `Vector3.SmoothDamp` smooths camera position, while
    `Quaternion.LookRotation` keeps it looking toward the pivot.
-   `Mathf.SmoothStep` is used for the introductory camera movement.
-   The camera uses `LateUpdate`, so it follows after the player has
    moved during the frame. This helps avoid jitter.
-   Camera settings include a 60-degree field of view, near clipping
    plane of 0.3, and far clipping plane of 250.

**Important idea:** The view matrix represents the camera's position and
orientation. Moving or rotating the camera changes the view.

### 4. GraphicsTechniqueDemo.cs

**Purpose:** Demonstrates the Model, View, and Projection
transformations.

The graphics pipeline transforms a vertex using:

`clip = P * V * M * v`

After this calculation, the result is divided by its `w` coordinate
(perspective divide), producing normalized device coordinates (NDC).
These coordinates are then mapped to screen pixels.

-   **Model matrix (M):** Transforms an object from local space to world
    space. The order is `T × R × S`: scale, then rotate, then translate.
-   **View matrix (V):** Comes from `camera.worldToCameraMatrix`. It
    transforms the world so the camera is treated as being at the
    origin.
-   **Projection matrix (P):** Comes from `camera.projectionMatrix`.
    Perspective projection uses the camera's field of view, aspect
    ratio, and near/far planes. It makes distant objects appear smaller.
-   Pressing F1 toggles the information overlay drawn by `OnGUI`.
-   The cube animates its position, rotation, and scale.

**Questions to understand:** - Why is the order `T × R × S`? Matrix
operations apply from right to left, so scaling happens in local space,
then rotation, then translation. - Why divide by `w`? This perspective
divide creates the perspective effect. - What changes the view matrix?
Camera movement and rotation.

### 5. ExplorerAnimator.cs

**Purpose:** Animates the explorer character's arms and legs.

-   Limb pivot objects are placed at the shoulders and hips.
-   Rotating a pivot makes the limb swing from its joint instead of
    rotating around an incorrect point.
-   The swing angle uses a sine wave, based on time and animation speed.
-   `walkBlend` blends the walking motion in and out smoothly.
-   The arms move upward when the character is not grounded.

### 6. DecorAnimator.cs

**Purpose:** Adds simple movement and visual effects to decorative
objects.

-   `transform.Rotate` continuously rotates an object.
-   A sine function makes objects move up and down.
-   `Mathf.PerlinNoise` creates more natural-looking light flickering.
-   Scale pulsing makes objects appear to gently expand and shrink.

### 7. ParticleFX.cs

**Purpose:** Creates and configures a particle effect through code.

-   Builds a `ParticleSystem` at runtime.
-   Configures its main, emission, shape, and color-over-lifetime
    modules.
-   Uses an additive glow material to create a glowing visual effect.

### 8. General questions the TA may ask

-   **Why use `CharacterController` instead of `Rigidbody`?** It
    provides straightforward character collision and movement without
    requiring full Rigidbody physics setup.
-   **Why use `LateUpdate` for the camera?** It updates after the player
    movement, helping the camera follow smoothly.
-   **Why use `Time.deltaTime`?** It makes movement and animation
    time-based and less dependent on frame rate.
-   **Euler angles vs. quaternions?** Euler angles describe rotations in
    degrees. Quaternions represent rotations in a way that avoids
    gimbal-lock problems; `Quaternion.Euler` converts Euler angles into
    a quaternion.
-   **What does `Mathf.Sin` do in animation?** It produces a repeating
    smooth wave that can drive swinging, bobbing, or pulsing.
