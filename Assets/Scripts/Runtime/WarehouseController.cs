using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WarehouseController : MonoBehaviour
{
    [SerializeField] private Renderer[] forklifts;
    [SerializeField] private Button menuButton;
    [SerializeField] private Text statusText;

    private void Awake()
    {
        menuButton.onClick.AddListener(ReturnToMenu);
    }

    private void Start()
    {
        ApplyTeamColor();
    }

    private void OnDestroy()
    {
        menuButton.onClick.RemoveListener(ReturnToMenu);
    }

    private void ApplyTeamColor()
    {
        Color teamColor = MainManager.Instance.TeamColor;
        foreach (var forklift in forklifts)
        {
            forklift.material.color = teamColor;
        }

        statusText.text = "Warehouse loaded with selected team color.";
    }

    private void ReturnToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
