using UnityEngine;

// The goal. The ship wins when it rests on the pad (almost stopped) and is upright.
public class LandingPad : MonoBehaviour, IInteractable
{
    // Called by Ship every physics step while it touches the pad.
    public void Interact(Ship ship)
    {
        if (ship.IsUpright && ship.Velocity.magnitude < 0.1f)
            ship.Land();
    }
}
