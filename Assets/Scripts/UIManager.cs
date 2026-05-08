using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// UIManager — furniture selector buttons and toast feedback messages.
///
/// Furniture selection: clicking a button calls FurniturePlacer.SelectFurniture(index).
/// Toast messages: brief on-screen notifications (e.g. "No surface detected here").
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("Furniture Selector")]
    [SerializeField] private Button[]        _furnitureButtons;   // Sofa, Table, Lamp
    [SerializeField] private FurniturePlacer _furniturePlacer;

    [Header("Toast Notification")]
    [SerializeField] private GameObject  _toastPanel;
    [SerializeField] private TMP_Text    _toastText;
    [SerializeField] private float       _toastDuration = 2.5f;

    private Coroutine _toastCoroutine;

    private void Start()
    {
        // Wire each button to call SelectFurniture with its index
        for (int i = 0; i < _furnitureButtons.Length; i++)
        {
            int index = i; // capture loop variable for the closure
            _furnitureButtons[i].onClick.AddListener(() =>
            {
                _furniturePlacer.SelectFurniture(index);
                HighlightSelectedButton(index);
            });
        }

        // Start with the first button highlighted
        HighlightSelectedButton(0);
        _toastPanel.SetActive(false);
    }

    private void HighlightSelectedButton(int selectedIndex)
    {
        for (int i = 0; i < _furnitureButtons.Length; i++)
        {
            // Visual feedback: selected button gets a highlighted colour
            var image = _furnitureButtons[i].GetComponent<Image>();
            if (image != null)
                image.color = (i == selectedIndex)
                    ? new Color(0.2f, 0.6f, 1.0f)   // highlight blue
                    : new Color(1.0f, 1.0f, 1.0f);  // default white
        }
    }

    /// <summary>
    /// Display a brief toast message. Call from other scripts when user
    /// taps outside a detected plane (no surface feedback — v3.0 fix).
    /// </summary>
    public void ShowToast(string message)
    {
        if (_toastCoroutine != null)
            StopCoroutine(_toastCoroutine);

        _toastCoroutine = StartCoroutine(ToastRoutine(message));
    }

    private IEnumerator ToastRoutine(string message)
    {
        _toastText.text = message;
        _toastPanel.SetActive(true);

        yield return new WaitForSeconds(_toastDuration);

        _toastPanel.SetActive(false);
        _toastCoroutine = null;
    }
}
