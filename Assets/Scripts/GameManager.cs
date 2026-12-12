using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum Mode { Reality, Chat }
    public Mode currentMode = Mode.Reality;
    public GameObject chatPanel;

    [Header("Stats")]
    public float reputation = 50f;
    public bool HasShiftStarted {get; private set;}
    public bool IsGameOver {get {return isGameOver;} }
    public void MarkShiftStarted()
    {
        HasShiftStarted = true;
    }

    [Header("UI Game Over (TextMeshPro)")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverReasonText;

    [Header("Настройки текстов смерти")]
    [TextArea(2, 5)]
    public string dogGameOverText = "ВАС СЪЕЛА СОБАКА!\nВы слишком долго игнорировали потребности питомца.";
    [TextArea(2, 5)]
    public string reputationGameOverText = "ВАС УВОЛИЛИ!\nРепутация модератора упала до нуля.";
    [TextArea(2, 5)]
    public string winText = "СМЕНА ЗАВЕРШЕНА!\nВы успешно отработали день и получили повышение!";
    [TextArea(2, 5)]
    public string shiftEndText = "СМЕНА ЗАВЕРШЕНА!\nРабочий день подошёл к концу.";

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        if (gameOverReasonText == null && gameOverPanel != null)
        {
            gameOverReasonText = gameOverPanel.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        SetMode(Mode.Reality);
    }

    public void SetMode(Mode mode)
    {
        if (isGameOver) return;
        currentMode = mode;

        if (chatPanel != null)
        {
            bool isChat = mode == Mode.Chat;
            chatPanel.SetActive(isChat);

            Transform runtimeRoot = chatPanel.transform.Find("Deadcord_RuntimeUI");
            if (runtimeRoot != null)
            {
                CanvasGroup cg = runtimeRoot.GetComponent<CanvasGroup>();
                if (cg == null) cg = runtimeRoot.gameObject.AddComponent<CanvasGroup>();

                cg.alpha = isChat ? 1f : 0f;
                cg.interactable = isChat;
                cg.blocksRaycasts = isChat;
            }

            if (isChat)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
    }

    public void OnError()
    {
        if (isGameOver) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayError();
        reputation = Mathf.Clamp(reputation - 15f, 0f, 100f);
        CheckChanges();
    }

    public void OnSuccess()
    {
        if (isGameOver) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySuccess();
        reputation = Mathf.Clamp(reputation + 15f, 0f, 100f);
        CheckChanges();
    }

    void CheckChanges()
    {
        if (reputation <= 0 && !isGameOver) GameOver(reputationGameOverText);
        else if (reputation >= 100 && !isGameOver) GameOver(winText);
    }

    public void GameOver(string reason)
    {
        if (isGameOver) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOver();
        isGameOver = true;
        if (chatPanel != null) chatPanel.SetActive(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverReasonText != null) gameOverReasonText.text = reason;
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}