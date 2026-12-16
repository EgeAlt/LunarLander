# Cave Lander

A 2D pixel-art lander game made in Unity. You fly a small rocket through a cave that is generated randomly every time, rotating the ship and firing the engine against gravity. Collect fuel cans and rare golden full tanks, avoid the purple crystals that drain your tank, and land softly and upright on the landing pad at the end of the cave.

Controls: W / Up / Space = engine, A D / Left Right = rotate, R = new cave.

## Roles

- **Main character** = `Ship` (Rigidbody2D lander, keyboard controlled, Inspector values in `[SerializeField]` private fields, start values set in `Start()`)
- **Protected value** = `Ship.Fuel` (setter guard keeps it between 0 and `MaxFuel`; calculated properties `IsEmpty`, `IsUpright`, `IsTooFast`)
- **Decreases it** = the engine (thrusting burns `BurnRate * Time.fixedDeltaTime` fuel per physics step) and `DrainCrystal` hazards (-25 fuel each). They spawn as a group of 4 (bottom, left, right, top) with an empty middle
- **Increases it** = `FuelCan` pickups placed along the cave tunnel (+10 fuel each)
- **Data class** = `ShipStats(name, thrustPower, rotationSpeed, maxFuel, burnRate)`, created with `new` in `Ship.Start()`

## Step 2: inheritance

- **Base class** = `Pickup : MonoBehaviour`, for everything in the cave that affects the ship when touched. It has `protected virtual void Apply(Ship ship)`.
- **Child classes** = `FuelCan : Pickup` (adds fuel), `DrainCrystal : Pickup` (removes fuel) and `FullTank : Pickup` (fills the tank to the top). Each one overrides `Apply`, calls `base.Apply(ship)` and then changes `ship.Fuel`.
- **Shared code only in the base class** = bobbing, `OnTriggerEnter2D`, `GetComponent<Ship>()` and `Destroy` are written once, in `Pickup`.
- **protected** = the `amount` field lives in `Pickup`, and both children use it.
- **Virtual method called through a list** = `Pickup` also has `public virtual void Animate()`. `CaveGenerator` stores every spawned pickup in a `List<Pickup>` and calls `pickup.Animate()` on each one in `Update()`. `FuelCan` and `FullTank` use the base version (bobbing), and `DrainCrystal` overrides it to pulse.
- `CaveGenerator` keeps a `Pickup[]` array of prefabs and spawns a random one along the tunnel. FuelCan and DrainCrystal are listed twice, so FullTank is the rare one.

Extra: `CaveGenerator` builds the cave with cellular automata + a random-walk tunnel, `LandingPad` checks for a safe landing, `ShipHud` draws fuel and speed, `CameraFollow` follows the ship, `PadArrow` points to the landing pad.
