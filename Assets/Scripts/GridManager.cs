using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HexGridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public GameObject hexPrefab;
    public int rows = 4;
    public int columns = 7;

    [Header("Spacing")]
    [Tooltip("Distance between hex centers horizontally")]
    public float xSpacing = 0.11f;
    [Tooltip("Distance between hex centers vertically")]
    public float zSpacing = 0.09f;
    [Header("Rotation")]
    public Vector3 hexRotation = new Vector3(0, 90, 0); // Try 90 first, or your 20

    void Start()
    {
        GenerateHexGrid();
    }

    void GenerateHexGrid()
    {
        for (int z = 0; z < rows; z++)
        {
            for (int x = 0; x < columns; x++)
            {
                // Offset every other row (Staggered/Pointy-top hex logic)
                float xOffset = (z % 2 == 0) ? 0 : xSpacing / 2;

                Vector3 pos = new Vector3(
                    (x * xSpacing) + xOffset,
                    0,
                    z * zSpacing
                ) + transform.position;

                // Apply the rotation here
                GameObject hex = Instantiate(hexPrefab, pos, Quaternion.Euler(hexRotation), transform);
                hex.name = $"Hex_{x}_{z}";

                SetupSocket(hex);
            }
        }
    }

    void SetupSocket(GameObject go)
    {
        // Add XRSocketInteractor if it doesn't exist
        XRSocketInteractor socket = go.GetComponent<XRSocketInteractor>();
        if (socket == null)
        {
            socket = go.AddComponent<XRSocketInteractor>();
        }

        // Configure the socket for V2.6.5
        socket.socketActive = true;
        socket.showInteractableHoverMeshes = true;

        // Optional: Set the interaction layer here if you have one named "Units"
        // socket.interactionLayerMask = InteractionLayerMask.GetMask("Units");
    }
}