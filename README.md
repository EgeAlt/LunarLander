# Cave Lander

A 2D pixel-art lander game made in Unity. You fly a small rocket through a cave that is generated randomly every time, rotating the ship and firing the engine against gravity. Collect fuel cans, avoid the purple crystals that drain your tank, and land softly and upright on the landing pad at the end of the cave.

Controls: W / Up / Space = engine, A D / Left Right = rotate, R = new cave.

## Roles

- **Main character** = `Ship` (Rigidbody2D lander, keyboard controlled, Inspector values in `[SerializeField]` private fields, start values set in `Start()`)
- **Protected value** = `Ship.Fuel` (setter guard keeps it between 0 and `MaxFuel`; calculated properties `IsEmpty`, `IsUpright`, `IsTooFast`)
- **Decreases it** = the engine (thrusting burns `BurnRate * Time.fixedDeltaTime` fuel per physics step) and `DrainCrystal` hazards (-25 fuel)
- **Increases it** = `FuelCan` pickups placed along the cave tunnel (+30 fuel each)
- **Data class** = `ShipStats(name, thrustPower, rotationSpeed, maxFuel, burnRate)`, created with `new` in `Ship.Start()`

## Step 2: inheritance

- **Base class** = `Pickup : MonoBehaviour`, for everything in the cave that affects the ship when touched. It has `protected virtual void Apply(Ship ship)`.
- **Child classes** = `FuelCan : Pickup` (adds fuel) and `DrainCrystal : Pickup` (removes fuel). Each one overrides `Apply`, calls `base.Apply(ship)` and then changes `ship.Fuel`.
- **Shared code only in the base class** = bobbing, `OnTriggerEnter2D`, `GetComponent<Ship>()` and `Destroy` are written once, in `Pickup`.
- **protected** = the `amount` field lives in `Pickup`, and both children use it.
- `CaveGenerator` keeps a `Pickup[]` array of prefabs and spawns a random one along the tunnel.

Extra: `CaveGenerator` builds the cave with cellular automata + a random-walk tunnel, `LandingPad` checks for a safe landing, `ShipHud` draws fuel and speed, `CameraFollow` follows the ship, `PadArrow` points to the landing pad.
