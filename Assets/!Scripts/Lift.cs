// Gives access to MonoBehaviour, Mathf, Vector3 and Time
using UnityEngine;

// Moves smoothly between its starting height and a raised height
public class Lift : MonoBehaviour
{
    // The height the lift goes up to, in world units
    [SerializeField] private float raisedHeight = 4f;
    // How quickly it moves toward its target; higher is faster
    [SerializeField] private float speed = 1f;

    // The height it started at
    private float loweredHeight;
    // The height it's moving toward right now
    private float targetHeight;

    // Runs once when the game starts
    private void Start()
    {
        // Remember where it started, and stay there for now
        loweredHeight = transform.position.y;
        targetHeight = loweredHeight;
    }

    // Sends the lift up if it's going down, or down if it's going up
    public void Toggle()
    {
        if (targetHeight == loweredHeight)
        {
            targetHeight = raisedHeight;
        }
        else
        {
            targetHeight = loweredHeight;
        }
    }

    // Runs every frame, the same loop the player moves in
    private void Update()
    {
        // Copy the position, change its height, then put it back
        Vector3 position = transform.position;
        // Move part of the way from where we are toward the target
        position.y = Mathf.Lerp(position.y, targetHeight, speed * Time.deltaTime);
        transform.position = position;
    }
}