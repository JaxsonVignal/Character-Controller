// Anything the player can look at and press
public interface ISelectable
{
    // Called when the player starts looking at it
    void OnHoverEnter();
    // Called when the player stops looking at it
    void OnHoverExit();
    // Called when the player presses the Interact key while looking at it
    void OnSelect();
}