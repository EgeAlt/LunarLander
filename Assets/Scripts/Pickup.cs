using UnityEngine;

// BASE CLASS for everything in the cave that does something to the ship when touched.
// The shared code (bobbing, touch detection, destroy) is written ONCE, here.
// Child classes only override Apply() to say WHAT happens.
public class Pickup : MonoBehaviour
{
    [SerializeField] protected float amount = 30f;  // protected: child classes can use it

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    // Bob up and down so the player notices it.
    private void Update()
    {
        transform.position = startPosition + Vector3.up * Mathf.Sin(Time.time * 3f) * 0.15f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ship ship = other.GetComponent<Ship>();
        if (ship == null) return;

        Apply(ship);  // runs the CHILD's version (FuelCan, DrainCrystal...)
        Destroy(gameObject);
    }

    // virtual: child classes may replace this with their own version (override).
    protected virtual void Apply(Ship ship)
    {
        Debug.Log(ship.Stats.Name + " touched " + name);
    }
}
