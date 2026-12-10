using UnityEngine;

// Smoothly follows the ship. LateUpdate runs after the ship moved this frame.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothing = 5f;

    private void LateUpdate()
    {
        Vector3 goal = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, goal, smoothing * Time.deltaTime);
    }
}
