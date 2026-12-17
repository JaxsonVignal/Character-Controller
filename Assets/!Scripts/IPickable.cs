// Gives access to Transform
using UnityEngine;

// Anything the player can pick up and drop
public interface IPickable
{
    // Called when the player picks it up; attachPoint is where to hold it
    void OnPicked(Transform attachPoint);
    // Called when the player drops it
    void OnDropped();
}