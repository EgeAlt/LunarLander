using UnityEngine;

// INCREASES the protected value: fly through it to get fuel.
public class FuelCan : MonoBehaviour
{
    [SerializeField] private float amount = 30f;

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

        ship.Fuel += amount;  // the setter's guard stops it from going over MaxFuel
        Destroy(gameObject);
    }
}
