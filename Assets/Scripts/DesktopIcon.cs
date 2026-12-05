using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class DesktopIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Визуал выделения")]
    [SerializeField] private Image selectionBackground;
    [SerializeField] private Color normalColor = new Color(0.5f, 0.5f, 0.5f, 0f);
    [SerializeField] private Color hoverColor = new Color(0.75f, 0.75f, 0.75f, 0.2f);
    [SerializeField] private Color selectedColor = new Color(0.75f, 0.75f, 0.75f, 0.45f);

    [Header("Действие по двойному клику")]
    public UnityEvent onDoubleClick;

    private bool isHovered;
    private bool isSelected;
    private float lastClickTime;
    private const float DoubleClickThreshold = 0.35f;

    private void Awake()
    {
        UpdateVisual();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        UpdateVisual();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        UpdateVisual();
        Debug.Log($"[ENTER] {gameObject.name} | selectionBg={(selectionBackground ? selectionBackground.name : "NULL")}");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        Debug.Log($"[CLICK ICON] {gameObject.name} | pointerEnter={eventData.pointerEnter?.name} | press={eventData.pointerPress?.name}");

        DesktopMenuController.Instance?.SelectIcon(this);

        float timeSinceLastClick = Time.unscaledTime - lastClickTime;
        lastClickTime = Time.unscaledTime;

        if (timeSinceLastClick <= DoubleClickThreshold)
        {
            Debug.Log($"[DOUBLE CLICK ICON] {gameObject.name}");
            onDoubleClick?.Invoke();
        }
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (selectionBackground == null) return;

        if (isSelected)
            selectionBackground.color = selectedColor;
        else if (isHovered)
            selectionBackground.color = hoverColor;
        else
            selectionBackground.color = normalColor;
    }
}