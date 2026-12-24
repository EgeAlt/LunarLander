// INTERFACE: a promise. Every class that uses it must have an Interact(Ship) method.
// Pickup and LandingPad have nothing else in common, but the ship can treat both the same way.
public interface IInteractable
{
    void Interact(Ship ship);
}
