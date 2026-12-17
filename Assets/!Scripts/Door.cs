// Gives access to MonoBehaviour, Animator, Renderer, Color, Collider and Time
using UnityEngine;

// Opens the door after the player waits by it, and closes it when they leave
public class Door : MonoBehaviour
{
    // The Animator on the door cube
    [SerializeField] private Animator doorAnimator;
    // The Renderer on the door cube, for changing its colour
    [SerializeField] private Renderer doorRenderer;
    // The colour the door turns while the player is near
    [SerializeField] private Color activeColour = Color.green;
    // How long the player has to wait before it opens, in seconds
    [SerializeField] private float openDelay = 1f;

    // The door's starting colour, to put back later
    private Color defaultColour;
    // How long the player has been inside the trigger
    private float timer;

    // Runs once when the game starts
    private void Start()
    {
        // Remember the colour the door starts with
        defaultColour = doorRenderer.material.color;
    }

    // Runs once when something enters the trigger
    private void OnTriggerEnter(Collider other)
    {
        // Only care about the player
        if (other.CompareTag("Player"))
        {
            // Show the door has noticed the player
            doorRenderer.material.color = activeColour;
            // Start counting from zero
            timer = 0f;
        }
    }

    // Runs every physics step while something is inside the trigger
    private void OnTriggerStay(Collider other)
    {
        // Only care about the player
        if (other.CompareTag("Player"))
        {
            // Count how long they've been here
            timer += Time.deltaTime;

            // Waited long enough: open the door
            if (timer >= openDelay)
            {
                doorAnimator.SetBool("Door", true);
            }
        }
    }

    // Runs once when something leaves the trigger
    private void OnTriggerExit(Collider other)
    {
        // Only care about the player
        if (other.CompareTag("Player"))
        {
            // Close the door
            doorAnimator.SetBool("Door", false);
            // Back to the normal colour
            doorRenderer.material.color = defaultColour;
        }
    }
}