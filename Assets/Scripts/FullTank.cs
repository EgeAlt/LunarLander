// CHILD CLASS: a rare golden tank that fills the fuel all the way up.
public class FullTank : Pickup
{
    protected override void Apply(Ship ship)
    {
        ship.Fuel = ship.Stats.MaxFuel;  // fill to the top
    }
}
