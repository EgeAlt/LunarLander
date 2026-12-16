// CHILD CLASS: DECREASES the protected value. A cave crystal that sucks fuel out of your tank.
public class DrainCrystal : Pickup
{
    protected override void Apply(Ship ship)
    {
        base.Apply(ship);     // keep the parent's behaviour (the log message)
        ship.Fuel -= amount;  // the setter's guard stops it from going below 0
    }
}
