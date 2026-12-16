// CHILD CLASS: INCREASES the protected value. Fly through it to get fuel.
public class FuelCan : Pickup
{
    protected override void Apply(Ship ship)
    {
        base.Apply(ship);     // keep the parent's behaviour (the log message)
        ship.Fuel += amount;  // the setter's guard stops it from going over MaxFuel
    }
}
