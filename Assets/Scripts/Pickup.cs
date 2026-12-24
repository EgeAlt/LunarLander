using UnityEngine;

// ABSTRACT BASE CLASS for everything in the cave that does something to the ship when touched.
// abstract: a plain "Pickup" can't exist in the game, only its children (FuelCan, DrainCrystal, FullTank).
// The shared code (touch detection, destroy) is written ONCE, here.
// Child classes MUST override Apply() to say WHAT happens, and MAY override Animate() to move differently.
public abstract class Pickup : MonoBehaviour
{
    [SerializeField] protected float amount = 30f;  // protected: child classes can use it

    private Vector3 startPosition;

    private void Awake()
    {
        startPosition = transform.position;
    }

    // Called every frame by CaveGenerator, through its List<Pickup>.
    // Default animation: bob up and down so the player notices it.
    public virtual void Animate()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * 3f) * 0.15f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ship ship = other.GetComponent<Ship>();
        if (ship == null) return;

        Debug.Log(ship.Stats.Name + " touched " + name);
        Apply(ship);  // runs the CHILD's version (FuelCan, DrainCrystal, FullTank)
        Destroy(gameObject);
    }

    // abstract: no body here. Every child class has to write its own version (override).
    protected abstract void Apply(Ship ship);
}
