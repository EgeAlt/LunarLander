// DATA CLASS: a normal C# class (NOT a MonoBehaviour).
// It only holds the numbers that describe one ship model.
// Ship.Start() creates one with: new ShipStats(...)
public class ShipStats
{
    private string name;
    private float thrustPower;
    private float rotationSpeed;
    private float maxFuel;
    private float burnRate;

    public ShipStats(string name, float thrustPower, float rotationSpeed, float maxFuel, float burnRate)
    {
        this.name = name;
        this.thrustPower = thrustPower;
        this.rotationSpeed = rotationSpeed;
        MaxFuel = maxFuel;  // goes through the setter, so the guard checks it
        this.burnRate = burnRate;
    }

    // GUARDED PROPERTY: the tank can never be smaller than 1.
    // The HUD divides by MaxFuel, so 0 would break the fuel bar.
    // private set: only this class can change it.
    public float MaxFuel
    {
        get { return maxFuel; }
        private set
        {
            if (value < 1f) value = 1f;
            maxFuel = value;
        }
    }

    // Read-only properties: other classes can read the values but never change them.
    public string Name { get { return name; } }
    public float ThrustPower { get { return thrustPower; } }      // push force of the engine
    public float RotationSpeed { get { return rotationSpeed; } }  // degrees per second
    public float BurnRate { get { return burnRate; } }            // fuel used per second of thrust
}
