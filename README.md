# Cave Lander

A 2D pixel-art lander game made in Unity. You fly a small rocket through a cave that is generated randomly every time, rotating the ship and firing the engine against gravity. Collect fuel cans on the way and land softly and upright on the landing pad at the end of the cave.

Controls: W / Up / Space = engine, A D / Left Right = rotate, R = new cave.

## Roles

- **Main character** = `Ship` (Rigidbody2D lander, keyboard controlled, Inspector values in `[SerializeField]` private fields, start values set in `Start()`)
- **Protected value** = `Ship.Fuel` (setter guard keeps it between 0 and `MaxFuel`; calculated properties `IsEmpty`, `IsUpright`, `IsTooFast`)
- **Decreases it** = the engine: every physics step while thrusting burns `BurnRate * Time.fixedDeltaTime` fuel
- **Increases it** = `FuelCan` pickups placed along the cave tunnel (+30 fuel each)
- **Data class** = `ShipStats(name, thrustPower, rotationSpeed, maxFuel, burnRate)`, created with `new` in `Ship.Start()`

Extra: `CaveGenerator` builds the cave with cellular automata + a random-walk tunnel, `LandingPad` checks for a safe landing, `ShipHud` draws fuel and speed, `CameraFollow` follows the ship, `PadArrow` points to the landing pad.
