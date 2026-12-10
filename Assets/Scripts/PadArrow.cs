using UnityEngine;

// Floats next to the ship and points at the landing pad. Hides when the pad is close.
public class PadArrow : MonoBehaviour
{
    [SerializeField] private Transform ship;
    [SerializeField] private Transform pad;
    [SerializeField] private float distanceFromShip = 2f;
    [SerializeField] private float hideDistance = 8f;

    private SpriteRenderer sprite;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
    }

    // LateUpdate: runs after the ship moved, so the arrow never lags one frame behind.
    private void LateUpdate()
    {
        Vector2 toPad = pad.position - ship.position;
        sprite.enabled = toPad.magnitude > hideDistance;

        Vector2 direction = toPad.normalized;  // same direction, length 1
        transform.position = ship.position + (Vector3)(direction * distanceFromShip);

        // Atan2 turns a direction into an angle. The arrow sprite points right (0 degrees).
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
