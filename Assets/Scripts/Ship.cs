using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// MAIN CHARACTER: the lander the player flies.
// W / Up / Space = engine, A D / Left Right = rotate, R = new cave.
public class Ship : MonoBehaviour
{
    [SerializeField] private string shipName = "Moth";
    [SerializeField] private float thrustPower = 6f;
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float burnRate = 6f;
    [SerializeField] private float crashSpeed = 3f;   // hitting anything faster than this = crash
    [SerializeField] private GameObject flame;        // child sprite shown while the engine burns

    private Rigidbody2D body;
    private ShipStats stats;
    private float fuel;
    private bool crashed;
    private bool landed;

    // PROTECTED VALUE: the setter is a guard. Fuel can never go below 0 or above MaxFuel.
    public float Fuel
    {
        get { return fuel; }
        set
        {
            if (value < 0f) value = 0f;
            if (value > stats.MaxFuel) value = stats.MaxFuel;
            fuel = value;
        }
    }

    // Calculated properties (get only): no field behind them, computed every time they are read.
    public bool IsEmpty { get { return fuel <= 0f; } }
    public bool IsUpright { get { return Vector2.Angle(transform.up, Vector2.up) < 15f; } }
    public bool IsTooFast { get { return body.linearVelocity.magnitude > crashSpeed; } }

    public ShipStats Stats { get { return stats; } }
    public Vector2 Velocity { get { return body.linearVelocity; } }
    public bool IsCrashed { get { return crashed; } }
    public bool IsLanded { get { return landed; } }

    // Start values are set here (a MonoBehaviour has no constructor).
    private void Start()
    {
        body = GetComponent<Rigidbody2D>();
        stats = new ShipStats(shipName, thrustPower, rotationSpeed, maxFuel, burnRate);
        Fuel = stats.MaxFuel;
        crashed = false;
        landed = false;
        flame.SetActive(false);
    }

    private void Update()
    {
        // Reloading the scene runs the cave generator again, so you get a new cave.
        if (Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // Flicker the flame a little so it looks alive.
        if (flame.activeSelf)
            flame.transform.localScale = new Vector3(1f, Random.Range(0.7f, 1.3f), 1f);
    }

    // Physics code goes in FixedUpdate (runs at a fixed rate, 50 times per second).
    private void FixedUpdate()
    {
        if (crashed || landed) return;

        Keyboard keys = Keyboard.current;

        float turn = 0f;
        if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) turn += 1f;
        if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) turn -= 1f;
        body.angularVelocity = turn * stats.RotationSpeed;

        bool thrusting = (keys.wKey.isPressed || keys.upArrowKey.isPressed || keys.spaceKey.isPressed) && !IsEmpty;
        if (thrusting)
        {
            body.AddForce(transform.up * stats.ThrustPower);  // push in the direction the nose points
            Fuel -= stats.BurnRate * Time.fixedDeltaTime;     // DECREASES the protected value
        }
        flame.SetActive(thrusting);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (landed) return;
        if (collision.relativeVelocity.magnitude > crashSpeed) Crash();
    }

    // Flying INTO something (pickups are triggers).
    private void OnTriggerEnter2D(Collider2D other)
    {
        InteractWith(other.gameObject);
    }

    // RESTING on something (the landing pad is solid).
    private void OnCollisionStay2D(Collision2D collision)
    {
        InteractWith(collision.gameObject);
    }

    // The ship doesn't know if it touched a Pickup or the LandingPad. It only needs the interface.
    private void InteractWith(GameObject other)
    {
        IInteractable thing = other.GetComponent<IInteractable>();
        if (thing != null) thing.Interact(this);  // rock walls have no IInteractable
    }

    // Called by LandingPad when the ship rests on it, upright.
    public void Land()
    {
        if (crashed) return;
        landed = true;
        flame.SetActive(false);
    }

    private void Crash()
    {
        crashed = true;
        flame.SetActive(false);
        GetComponent<SpriteRenderer>().enabled = false;  // ship disappears
        body.simulated = false;                          // and stops moving
    }
}
