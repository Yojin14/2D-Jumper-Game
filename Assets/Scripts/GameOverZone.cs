using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Place below the play area with a trigger collider. When the player falls into it, shows game over UI and offers restart.
/// Assign the TMP text for in-game score and game over score in the Inspector. Player is destroyed on game over.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class GameOverZone : MonoBehaviour
{
    [Header("Score (assign TMP text in Inspector)")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text gameOverScoreText;

    [Header("Game Over UI – leave empty to create at runtime")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;

    private bool _triggered;
    private JumperCharacterController _playerRef;
    private int _finalScore;
    private TMP_Text _runtimeGameOverScoreText;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        if (gameOverPanel != null){

            gameOverPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (_triggered) return;
        if (_playerRef == null) _playerRef = FindFirstObjectByType<JumperCharacterController>();
        if (_playerRef != null && scoreText != null)
            scoreText.text = _playerRef.ScoreMeters + " m";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_triggered) return;
        var controller = other.GetComponentInParent<JumperCharacterController>();
        if (controller == null) return;

        _triggered = true;
        _finalScore = controller.ScoreMeters;

        if (gameOverPanel == null)
            CreateGameOverUI();
        else
        {
            if (restartButton != null)
                restartButton.onClick.AddListener(Restart);
        }

        gameOverPanel.SetActive(true);
        if (gameOverScoreText != null)
            gameOverScoreText.text = "Height: " + _finalScore + " m";
        else if (_runtimeGameOverScoreText != null)
            _runtimeGameOverScoreText.text = "Height: " + _finalScore + " m";

        if (scoreText != null)
            scoreText.gameObject.SetActive(false);

        Destroy(controller.gameObject);
    }

    private void CreateGameOverUI()
    {
        var canvasGo = new GameObject("GameOverCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();

        var panel = new GameObject("Panel");
        panel.transform.SetParent(canvasGo.transform, false);
        var panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

        var titleGo = new GameObject("GameOverTitle");
        titleGo.transform.SetParent(panel.transform, false);
        var titleRect = titleGo.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.6f);
        titleRect.anchorMax = new Vector2(0.5f, 0.6f);
        titleRect.sizeDelta = new Vector2(400f, 80f);
        titleRect.anchoredPosition = Vector2.zero;
        var titleTmp = titleGo.AddComponent<TextMeshProUGUI>();
        titleTmp.text = "Game Over";
        titleTmp.fontSize = 56;
        titleTmp.alignment = TextAlignmentOptions.Center;

        var scoreGo = new GameObject("ScoreText");
        scoreGo.transform.SetParent(panel.transform, false);
        var scoreRect = scoreGo.AddComponent<RectTransform>();
        scoreRect.anchorMin = new Vector2(0.5f, 0.48f);
        scoreRect.anchorMax = new Vector2(0.5f, 0.48f);
        scoreRect.sizeDelta = new Vector2(400f, 50f);
        scoreRect.anchoredPosition = Vector2.zero;
        _runtimeGameOverScoreText = scoreGo.AddComponent<TextMeshProUGUI>();
        _runtimeGameOverScoreText.text = "Height: " + _finalScore + " m";
        _runtimeGameOverScoreText.fontSize = 32;
        _runtimeGameOverScoreText.alignment = TextAlignmentOptions.Center;

        var buttonGo = new GameObject("RestartButton");
        buttonGo.transform.SetParent(panel.transform, false);
        var buttonRect = buttonGo.AddComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.28f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.28f);
        buttonRect.sizeDelta = new Vector2(200f, 50f);
        buttonRect.anchoredPosition = Vector2.zero;
        buttonGo.AddComponent<Image>().color = new Color(0.2f, 0.5f, 0.9f);
        var button = buttonGo.AddComponent<Button>();

        var labelGo = new GameObject("Text");
        labelGo.transform.SetParent(buttonGo.transform, false);
        var labelRect = labelGo.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        var labelTmp = labelGo.AddComponent<TextMeshProUGUI>();
        labelTmp.text = "Restart";
        labelTmp.fontSize = 28;
        labelTmp.alignment = TextAlignmentOptions.Center;

        gameOverPanel = panel;
        restartButton = button;
        restartButton.onClick.AddListener(Restart);
    }

    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
