using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ColorChoiceButton : MonoBehaviour
{
    [SerializeField] private Color color = Color.white;
    [SerializeField] private MenuUIHandler menu;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(SelectColor);
    }

    private void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(SelectColor);
        }
    }

    private void SelectColor()
    {
        menu.SelectColor(color);
    }
}
