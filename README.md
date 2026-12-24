# Cave Lander

A 2D pixel-art lander game made in Unity. You fly a small rocket through a cave that is generated randomly every time, rotating the ship and firing the engine against gravity. Collect fuel cans and rare golden full tanks, avoid the purple crystals that drain your tank, and land softly and upright on the landing pad at the end of the cave.

**Controls:** W / Up / Space = engine, A D / Left Right = rotate, R = new cave.

## OOP MAP

All files are in `Assets/Scripts`.

| # | Checklist item | File and class | Where / how | Concept |
|---|---|---|---|---|
| 1 | All fields private or protected | Every class, for example `Ship.cs` / `Ship` | Inspector values are `[SerializeField] private`. `amount` in `Pickup.cs` is `protected`, so the children can use it. | Encapsulation, access modifiers |
| 1 | 2 properties with a guard in the setter | `Ship.cs` / `Ship` and `ShipStats.cs` / `ShipStats` | `Ship.Fuel` stays between 0 and `MaxFuel`. `ShipStats.MaxFuel` is never below 1. | Encapsulation, properties |
| 2 | Normal C# class with a constructor | `ShipStats.cs` / `ShipStats` | `Ship.Start()` creates it: `new ShipStats(shipName, thrustPower, rotationSpeed, maxFuel, burnRate)` | Classes and objects, constructor |
| 3 | 1 base class and 3 child classes | `Pickup.cs` / `Pickup`; children in `FuelCan.cs`, `DrainCrystal.cs`, `FullTank.cs` | `FuelCan` adds fuel, `DrainCrystal` removes fuel, `FullTank` fills the tank. Shared code is written once in `Pickup`. | Inheritance |
| 4 | Virtual / override method called through a list | `Pickup.cs` / `Pickup`, `DrainCrystal.cs` / `DrainCrystal`, `CaveGenerator.cs` / `CaveGenerator` | `Animate()` is virtual. `DrainCrystal` overrides it to pulse, the others bob. `CaveGenerator.Update()` calls it on every item of a `List<Pickup>`. | Polymorphism |
| 5 | Abstract base class with an abstract method | `Pickup.cs` / `Pickup` | `public abstract class Pickup` has `protected abstract void Apply(Ship ship)`. Every child must write its own version. | Abstraction |
| 5 | 1 interface used in 2 classes | `IInteractable.cs` / `IInteractable`, used by `Pickup` and `LandingPad` | `Ship.InteractWith()` calls `Interact(this)` on anything it touches, without knowing which class it is. | Interface |
| 6 | At least 6 own classes | 11 classes, listed below | Each class has one job. | Single responsibility |

## Classes

- `Ship`: player controls, fuel, crashing and landing
- `ShipStats`: the numbers that describe a ship
- `Pickup` (abstract): shared code of all pickups
- `FuelCan`, `DrainCrystal`, `FullTank`: what each pickup does to the ship
- `LandingPad`: checks for a safe landing
- `CaveGenerator`: builds the random cave, then spawns and animates the pickups
- `ShipHud`: draws fuel, speed and messages
- `CameraFollow`: follows the ship
- `PadArrow`: points to the landing pad

Plus the interface `IInteractable`: things the ship can touch.
