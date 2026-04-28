using UnityEngine;

/// <summary>
/// Click and drag this object with the left mouse button to move it
/// in the camera's view plane. Requires a Collider on the object so
/// the click can hit it.
/// </summary>
[RequireComponent(typeof(Collider))]
public class DraggableBox : MonoBehaviour
{
  [Tooltip("Camera used to convert mouse position to world space. Defaults to Camera.main.")]
  public Camera cam;

  bool _dragging;
  float _depth;        // Distance from camera at moment of grab — keeps motion in a plane.
  Vector3 _grabOffset; // World-space offset between hit point and pivot, so it doesn't snap.

  void Awake()
  {
    if (cam == null) cam = Camera.main;
  }

  void OnMouseDown()
  {
    if (cam == null) return;
    _dragging = true;
    _depth = cam.WorldToScreenPoint(transform.position).z;

    Vector3 mouseWorld = ScreenToWorld(Input.mousePosition, _depth);
    _grabOffset = transform.position - mouseWorld;
  }

  void OnMouseDrag()
  {
    if (!_dragging || cam == null) return;
    Vector3 mouseWorld = ScreenToWorld(Input.mousePosition, _depth);
    transform.position = mouseWorld + _grabOffset;
  }

  void OnMouseUp()
  {
    _dragging = false;
  }

  Vector3 ScreenToWorld(Vector3 screenPos, float depth)
  {
    screenPos.z = depth;
    return cam.ScreenToWorldPoint(screenPos);
  }
}
