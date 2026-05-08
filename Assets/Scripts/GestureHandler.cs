using UnityEngine;

/// <summary>
/// GestureHandler — two-finger pinch-to-scale and rotation gestures.
///
/// Pinch-to-scale:
///   Measures distance between finger 0 and finger 1 when the gesture starts.
///   Scale = initialScale × (currentDistance / initialDistance).
///   Clamped between MIN_SCALE and MAX_SCALE to prevent absurd results.
///
/// Two-finger rotate:
///   Measures the angle of the line between the two fingers each frame.
///   Applies the frame-to-frame angle delta as a rotation around Vector3.up.
///
/// Conflict prevention:
///   FurniturePlacer.Update() guards with touchCount == 1.
///   This script only runs when touchCount >= 2.
///   The two scripts are mutually exclusive by touch count.
/// </summary>
public class GestureHandler : MonoBehaviour
{
    // The furniture object to transform — set by FurniturePlacer
    public GameObject Target { get; set; }

    [Header("Scale Settings")]
    [SerializeField] private float _minScale     = 0.1f;
    [SerializeField] private float _maxScale     = 5.0f;

    [Header("Rotation Settings")]
    [Tooltip("Multiplier applied to the finger-angle delta. Lower = slower rotation.")]
    [SerializeField] private float _rotationSpeed = 0.5f;

    // Captured at gesture start
    private float _initialPinchDistance;
    private float _initialScale;

    private void Update()
    {
        // Only handle two-finger gestures; single finger goes to FurniturePlacer
        if (Input.touchCount < 2 || Target == null) return;

        Touch t0 = Input.GetTouch(0);
        Touch t1 = Input.GetTouch(1);

        float currentDistance = Vector2.Distance(t0.position, t1.position);

        // Capture baseline values the frame the second finger touches down
        bool gestureStarting = t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began;
        if (gestureStarting)
        {
            _initialPinchDistance = currentDistance;
            _initialScale         = Target.transform.localScale.x;
            return; // Skip transform changes on the first frame
        }

        // ── Pinch to scale ────────────────────────────────────────────
        float scaleMultiplier = currentDistance / _initialPinchDistance;
        float newScale        = Mathf.Clamp(_initialScale * scaleMultiplier,
                                             _minScale, _maxScale);
        Target.transform.localScale = Vector3.one * newScale;

        // ── Two-finger rotate ─────────────────────────────────────────
        // Previous positions (position - deltaPosition)
        Vector2 prevT0 = t0.position - t0.deltaPosition;
        Vector2 prevT1 = t1.position - t1.deltaPosition;

        // Angle of the inter-finger line, previous and current frame
        float prevAngle = Vector2.SignedAngle(prevT1 - prevT0, Vector2.right);
        float currAngle = Vector2.SignedAngle(t1.position - t0.position, Vector2.right);

        // Apply frame delta to the object's Y rotation
        float deltaAngle = currAngle - prevAngle;
        Target.transform.Rotate(Vector3.up, deltaAngle * _rotationSpeed,
                                 Space.World);
    }
}
