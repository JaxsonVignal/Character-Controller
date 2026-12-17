// Gives access to MonoBehaviour, Rigidbody and Transform
using UnityEngine;

// A cube the player can pick up and drop
public class PickCube : MonoBehaviour, IPickable
{
    // The Rigidbody on this cube
    private Rigidbody body;

    // Runs once when the game starts
    private void Start()
    {
        // Find the Rigidbody on this cube
        body = GetComponent<Rigidbody>();
    }

    // From IPickable: the player picked us up
    public void OnPicked(Transform attachPoint)
    {
        // Snap to the attach point
        transform.position = attachPoint.position;
        transform.rotation = attachPoint.rotation;
        // Become its child, so we move with it
        transform.SetParent(attachPoint);
        // Physics stops moving us while we're held
        body.isKinematic = true;
        body.useGravity = false;
    }

    // From IPickable: the player dropped us
    public void OnDropped()
    {
        // Physics takes back over
        body.isKinematic = false;
        body.useGravity = true;
        // Stop following the attach point
        transform.SetParent(null);
    }
}