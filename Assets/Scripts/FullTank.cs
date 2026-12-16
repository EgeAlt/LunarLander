using UnityEngine;

// CHILD CLASS: a rare golden tank that fills the fuel all the way up.
public class FullTank : Pickup
{
    protected override void Apply(Ship ship)
    {
        base.Apply(ship);                 // keep the parent's behaviour (the log message)
        ship.Fuel = ship.Stats.MaxFuel;   // fill to the top
    }

    // Bob like every pickup (base), and also spin so it stands out.
    public override void Animate()
    {
        base.Animate();
        transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }
}
