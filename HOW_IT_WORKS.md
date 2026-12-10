# How Cave Lander works

This guide explains every script, so you can answer questions about any line in class.

The scene (`Assets/Scenes/SampleScene`) already holds every object:

| Object | Components | Job |
|---|---|---|
| Ship | SpriteRenderer, Rigidbody2D, PolygonCollider2D, **Ship**, child Flame, child Light | the player |
| Cave (Grid) | **CaveGenerator**; children Background + Rock Tilemaps | builds the cave |
| Rock | Tilemap, TilemapCollider2D, Rigidbody2D (Static), CompositeCollider2D | the walls you hit |
| LandingPad | SpriteRenderer, BoxCollider2D, **LandingPad** | the goal |
| Prefabs/FuelCan | SpriteRenderer, CircleCollider2D (Is Trigger), **FuelCan** | the pickup, spawned in code |
| Main Camera | **CameraFollow** | follows the ship |
| HUD | **ShipHud** | fuel bar, speed, messages |
| PadArrow | SpriteRenderer, **PadArrow** | arrow next to the ship that points at the pad |

The values you set in the Inspector live on the Ship: Rigidbody2D `Gravity Scale = 0.25` (moon gravity), `Interpolate` (smooth movement), `Never Sleep`, and `Continuous` collision detection (so a fast ship cannot pass through a wall).

---

## 1. ShipStats: the data class

```csharp
public class ShipStats          // no ": MonoBehaviour"
{
    private float maxFuel;      // private field: nobody outside can touch it
    public ShipStats(string name, float thrustPower, ...)  // constructor with parameters
    {
        this.maxFuel = maxFuel; // "this.maxFuel" = the field, "maxFuel" = the parameter
    }
    public float MaxFuel { get { return maxFuel; } }       // read-only property
}
```

- It is a **plain C# class**, so you create it with `new`. You cannot `new` a MonoBehaviour; Unity creates those when you add them to a GameObject.
- The properties have **only `get`**. After the constructor runs, nobody can change the stats. This is called encapsulation.
- The object is created in `Ship.Start()`: `stats = new ShipStats(shipName, thrustPower, ...);`

**Possible question:** *Why use a data class when the numbers are already fields in Ship?*
The `[SerializeField]` fields are the Inspector input. `ShipStats` bundles them into one read-only object, so other code (for example the HUD) reads `ship.Stats.MaxFuel` and cannot change it.

## 2. Ship: main character + protected value

### Inspector fields
```csharp
[SerializeField] private float thrustPower = 6f;
```
`private` means other scripts cannot touch it. `[SerializeField]` means Unity still shows it in the Inspector and saves it. You get Inspector editing without a public field.

### The protected value (guard in the setter)
```csharp
public float Fuel
{
    get { return fuel; }
    set
    {
        if (value < 0f) value = 0f;
        if (value > stats.MaxFuel) value = stats.MaxFuel;
        fuel = value;
    }
}
```
Every change to fuel goes through `set`. The keyword `value` is the number someone tries to assign. If it is too low or too high, the guard corrects it before storing it. So `ship.Fuel += 999` gives exactly `MaxFuel`, and burning never gives negative fuel.

### Calculated properties (get only)
```csharp
public bool IsEmpty   { get { return fuel <= 0f; } }
public bool IsUpright { get { return Vector2.Angle(transform.up, Vector2.up) < 15f; } }
public bool IsTooFast { get { return body.linearVelocity.magnitude > crashSpeed; } }
```
These have no field behind them. The value is computed each time someone reads the property.
- `IsUpright`: `transform.up` is the direction the nose points. `Vector2.Angle` gives the angle between nose and "straight up". Below 15° counts as upright.
- `IsTooFast` makes the HUD speed turn red.

### Start(): start values
A MonoBehaviour has no constructor, because Unity creates it. `Start()` runs once before the first frame. It gets the Rigidbody2D, creates the `ShipStats` object, and sets `Fuel` to full.

### FixedUpdate(): flying
Physics code goes in `FixedUpdate`, which runs at a fixed 50 times per second. `Update` runs once per drawn frame, and that rate changes with the PC.
- **Rotate**: A gives `turn = +1`, D gives `-1`. `body.angularVelocity = turn * RotationSpeed`. With no key pressed, the turn speed is 0, so the ship stops rotating at once (classic lander control).
- **Thrust**: `body.AddForce(transform.up * ThrustPower)` pushes the ship **where the nose points**. Tilt the ship and the engine pushes it sideways. That is the whole lunar-lander mechanic.
- **Fuel burn** (*decreases the value*): `Fuel -= BurnRate * Time.fixedDeltaTime`. `fixedDeltaTime` is 0.02 s, so the ship burns `BurnRate` fuel per second.
- `&& !IsEmpty`: with no fuel, the engine does not work.

Keyboard: this project uses Unity's **new Input System** (Project Settings > Player > Active Input Handling = Input System). The old `Input.GetKey` would throw an error here. `Keyboard.current.wKey.isPressed` is the new-system version of `Input.GetKey(KeyCode.W)`.

### Crashing and landing
```csharp
private void OnCollisionEnter2D(Collision2D collision)
{
    if (collision.relativeVelocity.magnitude > crashSpeed) Crash();
}
```
Unity calls this when the ship's collider hits another collider. `relativeVelocity` is how fast the two objects hit each other. If the hit is too hard, the ship crashes: it hides its sprite and sets `body.simulated = false` (the ship freezes).

`R` reloads the scene. The CaveGenerator runs again, so you get a new random cave.

## 3. FuelCan: increases the value

```csharp
private void OnTriggerEnter2D(Collider2D other)
{
    Ship ship = other.GetComponent<Ship>();
    if (ship == null) return;   // something else touched it, so ignore
    ship.Fuel += amount;        // the setter guard clamps to MaxFuel
    Destroy(gameObject);
}
```
The collider is a **trigger** (`Is Trigger` is on), so the ship flies through it and nothing bounces. `GetComponent<Ship>()` asks "does this object have a Ship script?". `Update` makes the can bob up and down with `Mathf.Sin(Time.time)`, a smooth wave between -1 and 1.

## 4. LandingPad: the goal

`OnCollisionStay2D` runs every physics step while the ship touches the pad. If the ship is upright and almost stopped (`speed < 0.1`), the pad calls `ship.Land()`. Touching the pad too hard still crashes, because the Ship checks crashes itself.

## 5. CameraFollow and ShipHud

- `CameraFollow.LateUpdate` runs after all `Update`s, when the ship has already moved. `Vector3.Lerp(a, b, t)` moves the camera part of the way toward the ship each frame. That gives a smooth follow. The `z` stays the camera's own, because a 2D camera must stay behind the scene.
- `ShipHud.OnGUI` uses Unity's code-only UI. It draws a dark bar, then a coloured bar of width `220 * fuel / maxFuel` on top. `Texture2D.whiteTexture` tinted by `GUI.color` gives a coloured rectangle.

### PadArrow: the pointer to the goal
```csharp
Vector2 toPad = pad.position - ship.position;   // vector from ship to pad
Vector2 direction = toPad.normalized;           // same direction, length 1
transform.position = ship.position + (Vector3)(direction * distanceFromShip);
float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
transform.rotation = Quaternion.Euler(0f, 0f, angle);
```
- **Subtracting two positions** gives the arrow (vector) from the first to the second.
- `.normalized` keeps the direction but makes the length 1. Multiplied by `distanceFromShip`, the arrow always floats 2 units from the ship, on the side facing the pad.
- `Mathf.Atan2(y, x)` turns a direction into an angle in radians. `Rad2Deg` converts it to degrees. The arrow sprite is drawn pointing right (0°), so rotating it by that angle aims it at the pad.
- `toPad.magnitude` is the distance. When the pad is closer than `hideDistance` (8 units, so already on screen), the sprite is hidden.
- The arrow is **not** a child of the ship. If it were, it would rotate along with the ship.

---

## 6. The procedural cave (CaveGenerator)

The cave is a 2D array of booleans: `bool[,] rock`. `rock[x, y] == true` means that cell is solid. All the generation is plain logic on this array. Only at the end is it copied into the Tilemap, where 1 cell = 1 Unity unit = 16 pixels.

### Step 1: random noise (`FillRandom`)
Each cell gets a 52% chance to be rock. The outer frame is always rock, so nobody can fly out of the map.
```
#.##..#.#
.##.#...#      looks like TV static, not a cave yet
#..###.#.
```

### Step 2: cellular automaton (`Smooth`, run 4 times)
For every cell, count the rock among its **8 neighbours**:
- more than 4 rock neighbours: the cell becomes rock ("I'm surrounded by rock")
- fewer than 4: the cell becomes air
- exactly 4: no change

Each pass removes lone pixels and fills small holes. After 4 passes the static becomes smooth round blobs that look like caves. This is the same idea as Conway's Game of Life.

**Important detail:** the results go into a **new** array `next`, and `rock = next` happens only at the end. If you changed `rock` while you were still reading it, cells you already changed would affect their neighbours in the same pass. The result would smear in one direction.

### Step 3: the worm (`CarveTunnel`)
Random blobs alone can leave the start and goal in **separate, closed caves**. To guarantee a path, a "worm" digs a tunnel from left to right:
1. Start at the left, near the top. Carve a room of radius 5 there and place the ship.
2. Each step: change the direction angle by a random amount (±30°), then multiply by 0.95. This pulls the angle a little back toward "right", so the tunnel winds but keeps going. The angle is clamped to ±70° so the worm never turns back.
3. Move 1 cell in that direction with `cos` and `sin` of the angle (angle to direction vector, the unit circle).
4. Carve a circle of random radius 3–5 there. Random radius means the tunnel width changes, with narrow passages and wide rooms.
5. Every 40 steps, spawn a fuel can at the worm's position. The worm's centre is always air, so cans are never inside rock.

`CarveCircle` uses Pythagoras: a cell is inside the circle if `dx*dx + dy*dy <= r*r`. This avoids a slow square root.

Then `Smooth()` runs **once more** so the round worm holes blend into the natural cave.

I tested a Python copy of this algorithm on 200 different seeds. Start, every fuel can and the pad were connected every time.

### Step 4: landing spot (`BuildLandingSpot`)
At the worm's end: carve a big room (radius 7), then fill a 7-wide **pillar** of rock from the floor up to just below the room centre. The pad goes on top. `CellToWorld` turns a grid cell into a world position (the bottom-left corner of the cell). The pad sprite's pivot is at its bottom edge, so it stands exactly on the pillar.

### Step 5: drawing (`Draw`)
Loop over all cells and choose a tile:
- air: background tile (dark back wall, no collider)
- rock with air directly above: **top** tile (the mossy floor)
- rock with any air neighbour: **edge** tile (lighter rim)
- rock fully inside: dark **rock** tile

This "choose the tile by looking at neighbours" trick is the simplest form of **auto-tiling**. It is why the cave looks shaded instead of flat.

`MakeTile` creates a `Tile` (a small asset that says "draw this sprite in this cell") in code from a sprite, so no Tile assets need to be made by hand.

The Rock tilemap has a **TilemapCollider2D** (one box per tile) merged by a **CompositeCollider2D** into one smooth outline. This is faster, and the ship does not catch on the seams between tiles.

### Knobs to try in the Inspector (Cave object)
- `Seed`: 0 gives a new cave each time. Any other number always gives the same cave (useful for testing). `Random.InitState(seed)` makes Unity's random numbers repeatable.
- `Fill Percent`: higher makes a tighter cave. Above about 56 almost everything is rock.
- `Smooth Passes`: 0 gives raw noise, 8 gives very round blobs.
- `Width`: a longer level.
- `Fuel Can Every`: a lower number gives more fuel cans.

## 7. Art and lighting
- Sprites are 16×16 pixel art in `Assets/Art`, imported with **Pixels Per Unit 16** (1 tile = 1 unit), **Filter Mode Point** (sharp pixels, no blur) and **Compression None**.
- The project uses URP 2D, so sprites react to **2D lights**. The Global Light is dimmed to 0.35. The ship, pad and fuel cans each carry a small Point Light 2D, so you see the cave lit by your ship. No code is needed for this.
