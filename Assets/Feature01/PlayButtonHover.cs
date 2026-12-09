using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public sealed class PlayButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Texture2D handCursor;
    [SerializeField] private Vector2 fingertip = new Vector2(8f, 2f);
    [SerializeField] private Color colorHover = new Color32(54, 147, 213, 255);

    private Button button;
    private Image image;
    private Color normalColor;
    private bool activeHover;

    private void Awake()
    {
        button = GetComponent<Button>();
        image = GetComponent<Image>();
        normalColor = image.color;
    }

    public void OnPointerEnter(PointerEventData ped)
    {
        if (!button.IsInteractable())
            return;

        activeHover = true;
        image.color = colorHover;
        Cursor.SetCursor(handCursor, fingertip, CursorMode.Auto);
    }

    public void OnPointerExit(PointerEventData ped)
    {
        Restore();
    }

    private void OnDisable()
    {
        Restore();
    }

    private void Restore()
    {
        if (!activeHover)
            return;

        activeHover = false;
        image.color = normalColor;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
}