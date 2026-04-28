using UnityEngine;
using TMPro;

/// <summary>
/// Fires a ray from this box toward a target box and reports the distance
/// from this box's surface to the point where the ray hits the target.
/// Visualizes the result with a LineRenderer and an optional world-space label.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class BoxDistanceRaycaster : MonoBehaviour
{
  [Header("Targets")]
  [Tooltip("The other box we want to measure the distance to.")]
  public Transform target;

  [Header("Raycast settings")]
  [Tooltip("Max ray distance. Anything further away than this is ignored.")]
  public float maxDistance = 100f;

  [Tooltip("Layers the ray is allowed to hit. Use the same layer your boxes are on.")]
  public LayerMask hitMask = ~0; // Everything by default.

  [Header("Display")]
  [Tooltip("Optional: a TextMeshPro label that floats between the two boxes.")]
  public TextMeshPro label;

  [Tooltip("Color when the ray successfully hits the target.")]
  public Color hitColor = Color.cyan;

  [Tooltip("Color when nothing is hit (e.g. target is occluded or out of range).")]
  public Color missColor = Color.red;

  LineRenderer _line;

  void Awake()
  {
    _line = GetComponent<LineRenderer>();
    // A reasonable default look — feel free to tweak in the inspector.
    _line.positionCount = 2;
    _line.startWidth = 0.05f;
    _line.endWidth = 0.05f;
    _line.useWorldSpace = true;
  }

  void Update()
  {
    if (target == null) return;

    Vector3 origin = transform.position;
    Vector3 toTarget = target.position - origin;
    float fullDistance = toTarget.magnitude;
    if (fullDistance < 0.0001f) return; // Boxes are on top of each other.

    Vector3 direction = toTarget / fullDistance;

    // Cast against EVERYTHING in the mask, then pick the first hit that
    // actually belongs to the target. This way other objects in between
    // are reported as "blocking" (the line goes red and stops short).
    Vector3 endPoint;
    bool hitTarget = false;
    float reportedDistance = fullDistance;

    if (Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance, hitMask))
    {
      endPoint = hit.point;
      reportedDistance = hit.distance;
      hitTarget = hit.transform == target || hit.transform.IsChildOf(target);
    }
    else
    {
      // Nothing in range — draw the line to where the target *would* be.
      endPoint = target.position;
      reportedDistance = fullDistance;
    }

    // Draw the visible line in-game.
    _line.SetPosition(0, origin);
    _line.SetPosition(1, endPoint);
    Color c = hitTarget ? hitColor : missColor;
    _line.startColor = c;
    _line.endColor = c;

    // Draw a debug line for the Scene view too — handy while tweaking.
    Debug.DrawLine(origin, endPoint, c);

    // Update the floating label.
    if (label != null)
    {
      label.transform.position = (origin + endPoint) * 0.5f + Vector3.up * 0.5f;
      label.text = hitTarget
          ? $"{reportedDistance:F2} m"
          : $"blocked ({reportedDistance:F2} m)";
      label.color = c;
    }
  }
}