using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// FurniturePlacer — handles tap-to-place AR furniture interaction.
///
/// Flow:
///   1. User taps the screen.
///   2. ARRaycastManager projects a ray from the 2D touch point into 3D AR world space.
///   3. If the ray hits a detected horizontal plane, we get the 3D world position + rotation.
///   4. We either Instantiate a new furniture prefab (first tap) or move the existing one.
///
/// Why SELECT FOR UPDATE equivalent in Unity:
///   Touch input is guarded by touchCount == 1 to prevent this script
///   from firing during pinch/rotate gestures (two-finger input goes to GestureHandler).
/// </summary>
public class FurniturePlacer : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARRaycastManager _raycastManager;

    [Header("Furniture Prefabs")]
    [Tooltip("Assign prefabs in Inspector: [0]=Sofa, [1]=Table, [2]=Lamp")]
    [SerializeField] private GameObject[] _furniturePrefabs;

    // Internal state
    private int        _selectedIndex = 0;
    private GameObject _placedObject;

    // Reused list — avoids per-frame allocation
    private static readonly List<ARRaycastHit> _hits = new List<ARRaycastHit>();

    // Public reference so GestureHandler can access the placed object
    public GameObject PlacedObject => _placedObject;

    // Event raised when placement happens — UIManager listens to hide the hint
    public static event System.Action OnFirstPlacement;

    private void Update()
    {
        // Guard: only handle single-finger input
        // Two-finger input is handled exclusively by GestureHandler
        if (Input.touchCount != 1) return;

        Touch touch = Input.GetTouch(0);

        // Only act on the frame the finger first touches down
        if (touch.phase != TouchPhase.Began) return;

        // Project screen touch into 3D AR world space
        // TrackableType.PlaneWithinPolygon: only hit planes that are fully mapped,
        // not estimated plane boundaries — prevents placement on uncertain surfaces
        if (!_raycastManager.Raycast(touch.position, _hits, TrackableType.PlaneWithinPolygon))
            return;

        // _hits[0] is the closest intersected plane; Pose gives position + rotation
        Pose hitPose = _hits[0].pose;

        bool isFirstPlacement = (_placedObject == null);

        if (isFirstPlacement)
        {
            // First tap: instantiate the selected furniture prefab at the hit position
            _placedObject = Instantiate(
                _furniturePrefabs[_selectedIndex],
                hitPose.position,
                hitPose.rotation
            );

            // Wire GestureHandler to this placed object
            var gestureHandler = GetComponent<GestureHandler>();
            if (gestureHandler != null)
                gestureHandler.Target = _placedObject;

            OnFirstPlacement?.Invoke();
        }
        else
        {
            // Subsequent taps: relocate the existing object
            _placedObject.transform.SetPositionAndRotation(
                hitPose.position,
                hitPose.rotation
            );
        }
    }

    /// <summary>
    /// Called by UIManager when the user selects a different furniture item.
    /// Destroys the current placement so the next tap creates the new type.
    /// </summary>
    public void SelectFurniture(int index)
    {
        if (index < 0 || index >= _furniturePrefabs.Length)
        {
            Debug.LogWarning($"[FurniturePlacer] Invalid furniture index: {index}");
            return;
        }

        if (_placedObject != null)
        {
            Destroy(_placedObject);
            _placedObject = null;

            var gestureHandler = GetComponent<GestureHandler>();
            if (gestureHandler != null)
                gestureHandler.Target = null;
        }

        _selectedIndex = index;
    }
}
