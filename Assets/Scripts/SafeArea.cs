using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private RectTransform _rectTransform;
    private Rect _lastSavedRect = new Rect(0, 0, 0, 0);

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        Rect safeArea = Screen.safeArea;
        Redraw(safeArea);
    }
    private void Update()
    {
        Rect safeArea = Screen.safeArea;

        if (_lastSavedRect != safeArea
            || Screen.width != _lastSavedRect.x
            || Screen.height != _lastSavedRect.y)
        {
            Redraw(safeArea);
            _lastSavedRect = safeArea;
        }
    }

    private void Redraw(Rect safeArea)
    {
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;

        Debug.Log(safeArea);

        anchorMin.x /= Screen.width;
        anchorMax.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.y /= Screen.height;

        _rectTransform.anchorMin = anchorMin;
        _rectTransform.anchorMax = anchorMax;

        _rectTransform.offsetMin = Vector2.zero;
        _rectTransform.offsetMax = Vector2.zero;
    }
}
