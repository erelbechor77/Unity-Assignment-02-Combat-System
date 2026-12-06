using UnityEngine;

// Invisible walls (BoxCollider2D) that keep the player inside the screen.
// The walls are placed at the edges of the camera view when the game starts,
// so they fit every screen size (16:9, 4:3, ...).
public class ScreenBoundaries : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;          // the Main Camera (Orthographic)
    [SerializeField] private BoxCollider2D leftWall;
    [SerializeField] private BoxCollider2D rightWall;
    [SerializeField] private float edgePadding = 0.6f;     // how far inside the screen edge the walls start

    private void Start()
    {
        if (!ValidateReferences())
            return;

        edgePadding = UtilityFunctions.NotNegative(edgePadding, "Edge Padding", this);
        PlaceWalls();
    }

    // Null checks on the references, and the camera must be Orthographic (2D).
    private bool ValidateReferences()
    {
        if (targetCamera == null || leftWall == null || rightWall == null)
        {
            Debug.LogError("ScreenBoundaries: Target Camera, Left Wall or Right Wall is not assigned in the Inspector.", this);
            return false;
        }

        if (!targetCamera.orthographic)
        {
            Debug.LogError("ScreenBoundaries: the camera must be Orthographic.", this);
            return false;
        }

        return true;
    }

    // Half of the screen width in world units = orthographic size * screen aspect (width / height).
    private void PlaceWalls()
    {
        float halfScreenWidth = targetCamera.orthographicSize * targetCamera.aspect;
        float cameraX = targetCamera.transform.position.x;

        PlaceWall(leftWall, cameraX - halfScreenWidth + edgePadding, -1f);
        PlaceWall(rightWall, cameraX + halfScreenWidth - edgePadding, 1f);
    }

    // Puts the wall's inner edge on edgeX; the wall itself is outside of it (side -1 = left, 1 = right).
    private void PlaceWall(BoxCollider2D wall, float edgeX, float side)
    {
        float halfWallWidth = wall.size.x * wall.transform.lossyScale.x / 2f;
        Vector3 position = wall.transform.position;
        position.x = edgeX + side * halfWallWidth;
        wall.transform.position = position;
    }
}
