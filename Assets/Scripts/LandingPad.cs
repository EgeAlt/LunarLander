using UnityEngine;

// The goal. The ship wins when it rests on the pad (almost stopped) and is upright.
public class LandingPad : MonoBehaviour
{
    private void OnCollisionStay2D(Collision2D collision)
    {
        Ship ship = collision.gameObject.GetComponent<Ship>();
        if (ship != null && ship.IsUpright && ship.Velocity.magnitude < 0.1f)
            ship.Land();
    }
}
