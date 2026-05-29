using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
    [SerializeField] private Image selectedColorPreview;
    [SerializeField] private Button startButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button exitButton;

    private void Awake()
    {
        startButton.onClick.AddListener(StartClicked);
        saveButton.onClick.AddListener(SaveColorClicked);
        loadButton.onClick.AddListener(LoadColorClicked);
        exitButton.onClick.AddListener(ExitClicked);
    }

    private void Start()
    {
        RefreshPreview();
    }

    private void OnDestroy()
    {
        startButton.onClick.RemoveListener(StartClicked);
        saveButton.onClick.RemoveListener(SaveColorClicked);
        loadButton.onClick.RemoveListener(LoadColorClicked);
        exitButton.onClick.RemoveListener(ExitClicked);
    }

    public void SelectColor(Color color)
    {
        MainManager.Instance.SetTeamColor(color);
        RefreshPreview();
    }

    public void SaveColorClicked()
    {
        MainManager.Instance.SaveColor();
    }

    public void LoadColorClicked()
    {
        MainManager.Instance.LoadColor();
        RefreshPreview();
    }

    private void StartClicked()
    {
        SceneManager.LoadScene("Warehouse");
    }

    private void ExitClicked()
    {
        MainManager.Instance.SaveColor();
        Application.Quit();
    }

    private void RefreshPreview()
    {
        selectedColorPreview.color = MainManager.Instance.TeamColor;
    }
}
