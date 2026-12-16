using UnityEngine;

// CHILD CLASS: DECREASES the protected value. A cave crystal that sucks fuel out of your tank.
public class DrainCrystal : Pickup
{
    protected override void Apply(Ship ship)
    {
        base.Apply(ship);     // keep the parent's behaviour (the log message)
        ship.Fuel -= amount;  // the setter's guard stops it from going below 0
    }

    // A crystal doesn't bob. It stays still and pulses, so it looks dangerous.
    public override void Animate()
    {
        float size = 1f + Mathf.Sin(Time.time * 5f) * 0.1f;
        transform.localScale = new Vector3(size, size, 1f);
    }
}
