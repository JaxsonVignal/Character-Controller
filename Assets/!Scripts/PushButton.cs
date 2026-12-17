// Gives access to MonoBehaviour, Renderer and Color
using UnityEngine;
// Gives access to UnityEvent
using UnityEngine.Events;

// A button the player can look at and press
public class PushButton : MonoBehaviour, ISelectable
{
    // The colour it turns while the player is looking at it
    [SerializeField] private Color hoverColour = Color.yellow;
    // What happens when it's pressed; set up in the Inspector
    [SerializeField] private UnityEvent onPush;

    // The button's Renderer, for changing its colour
    private Renderer buttonRenderer;
    // The colour it starts with, to put back later
    private Color defaultColour;

    // Runs once when the game starts
    private void Start()
    {
        // Find the Renderer and remember its colour
        buttonRenderer = GetComponent<Renderer>();
        defaultColour = buttonRenderer.material.color;
    }

    // From ISelectable: the player started looking at us
    public void OnHoverEnter()
    {
        buttonRenderer.material.color = hoverColour;
    }

    // From ISelectable: the player stopped looking at us
    public void OnHoverExit()
    {
        buttonRenderer.material.color = defaultColour;
    }

    // From ISelectable: the player pressed us
    public void OnSelect()
    {
        // Run every method listed in On Push
        onPush.Invoke();
    }
}