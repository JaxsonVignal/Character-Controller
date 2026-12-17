// Gives access to MonoBehaviour, Physics, Collider, LayerMask, Renderer, Color and Vector3
using UnityEngine;

// Turns a cube green when a PickCube is on the pad's middle, and red when it isn't
public class PressurePad : MonoBehaviour
{
    // Size of the check sphere; smaller means the cube must be nearer the middle
    [SerializeField] private float checkRadius = 0.2f;
    // Which layers the pad looks for
    [SerializeField] private LayerMask pickableMask;
    // The Renderer of the cube behind the pad that changes colour
    [SerializeField] private Renderer indicator;
    // Colour when nothing is on the pad
    [SerializeField] private Color offColour = Color.red;
    // Colour when the cube is on the pad
    [SerializeField] private Color onColour = Color.green;

    // True while a cube is on the pad
    private bool cubeOnPad;

    // Runs once when the game starts
    private void Start()
    {
        // Start with the off colour
        indicator.material.color = offColour;
    }

    // Runs every physics step
    private void FixedUpdate()
    {
        // Assume no cube until we find one
        bool cubeFound = false;

        // Every Pickable collider in a small sphere just above the pad's middle
        Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 0.25f, checkRadius, pickableMask);
        foreach (Collider hit in hits)
        {
            // Only count things tagged PickCube
            if (hit.CompareTag("PickCube"))
            {
                cubeFound = true;
            }
        }

        // A cube just arrived: turn the indicator on
        if (cubeFound && !cubeOnPad)
        {
            cubeOnPad = true;
            indicator.material.color = onColour;
        }
        // The cube just left: turn the indicator off
        else if (!cubeFound && cubeOnPad)
        {
            cubeOnPad = false;
            indicator.material.color = offColour;
        }
    }
}