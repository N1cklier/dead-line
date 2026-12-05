using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

public class DesktopMenuController : MonoBehaviour
{
    public static DesktopMenuController Instance { get; private set; }

    [Header("Сцена игры")]
    [SerializeField] private string gameSceneName = "MainScene";

    [Header("Текст на рабочем столе")]
    [SerializeField] private TMP_Text gameTitleText;
    [SerializeField] private TMP_Text dayCounterText;

    [Header("Окно корзины (удаление сохранения)")]
    [SerializeField] private GameObject deleteSaveModal;
    [SerializeField] private TMP_Text deleteSaveMessageText;

    [Header("Панель звука")]
    [SerializeField] private GameObject volumePopupPanel;
    [SerializeField] private GameObject volumeButtonObject; // Icon Sound
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TMP_Text volumePercentText;

    [Header("Кастомный курсор и звук клика")]
    [SerializeField] private Texture2D cursorTexture;
    [SerializeField] private Vector2 cursorHotspot = Vector2.zero;
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip clickClip;

    private DesktopIcon currentSelectedIcon;
    private bool skipCloseThisFrame;
    private readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (cursorTexture != null)
            Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto);
    }

    private void Start()
    {
        float savedVolume = SaveSystem.GetVolume();
        AudioListener.volume = savedVolume;

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.RemoveAllListeners();
            volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
        }
        UpdateVolumeText(savedVolume);

        if (deleteSaveModal != null) deleteSaveModal.SetActive(false);
        CloseVolumePopup();

        RefreshDesktopUI();
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            PlayClickSound();
            HandleLeftClick();
        }

        skipCloseThisFrame = false;
    }

    private void HandleLeftClick()
    {
        Vector2 pointerPos = Mouse.current.position.ReadValue();
        GameObject topHit = GetTopUIHit(pointerPos);

        bool hitPopup = IsSameOrChild(topHit, volumePopupPanel);
        bool hitSoundButton = IsSameOrChild(topHit, volumeButtonObject);
        bool hitIcon = topHit != null && topHit.GetComponentInParent<DesktopIcon>() != null;

        // 1. Панель звука: закрываем только при клике вне панели и вне кнопки звука
        if (!skipCloseThisFrame && volumePopupPanel != null && volumePopupPanel.activeSelf)
        {
            if (!hitPopup && !hitSoundButton)
            {
                CloseVolumePopup();
            }
        }

        // 2. Выделение иконок: снимаем только при клике в пустое место (не по иконке и не по панели звука)
        if (currentSelectedIcon != null && !hitIcon && !hitPopup)
        {
            DeselectAllIcons();
        }
    }

    private bool IsSameOrChild(GameObject target, GameObject root)
    {
        if (target == null || root == null) return false;
        return target.transform == root.transform || target.transform.IsChildOf(root.transform);
    }

    private GameObject GetTopUIHit(Vector2 screenPos)
    {
        if (EventSystem.current == null) return null;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = screenPos
        };

        raycastResults.Clear();
        EventSystem.current.RaycastAll(eventData, raycastResults);

        return raycastResults.Count > 0 ? raycastResults[0].gameObject : null;
    }

    public void RefreshDesktopUI()
    {
        if (gameTitleText != null)
            gameTitleText.text = "DEAD LINE";

        int day = SaveSystem.GetCurrentDay();
        if (dayCounterText != null)
            dayCounterText.text = $"ДЕНЬ {day}";
    }

    public void SelectIcon(DesktopIcon icon)
    {
        if (currentSelectedIcon != null && currentSelectedIcon != icon)
            currentSelectedIcon.SetSelected(false);

        currentSelectedIcon = icon;
        if (currentSelectedIcon != null)
            currentSelectedIcon.SetSelected(true);
    }

    public void DeselectAllIcons()
    {
        if (currentSelectedIcon != null)
        {
            currentSelectedIcon.SetSelected(false);
            currentSelectedIcon = null;
        }
    }

    public void OnPlayIconDoubleClicked()
    {
        if (!SaveSystem.HasSave())
            SaveSystem.SaveDay(1);

        SceneManager.LoadScene(gameSceneName);
    }

    public void OnTrashIconDoubleClicked()
    {
        DeselectAllIcons();
        if (deleteSaveModal == null) return;

        if (deleteSaveMessageText != null)
        {
            deleteSaveMessageText.text = SaveSystem.HasSave()
                ? "Вы действительно хотите безвозвратно удалить текущее сохранение?"
                : "Корзина пуста. Сохранений для удаления не найдено.";
        }

        deleteSaveModal.SetActive(true);
    }

    public void ConfirmDeleteSave()
    {
        SaveSystem.DeleteSave();
        RefreshDesktopUI();
        if (deleteSaveModal != null)
            deleteSaveModal.SetActive(false);
    }

    public void CancelDeleteSave()
    {
        if (deleteSaveModal != null)
            deleteSaveModal.SetActive(false);
    }

    public void ToggleVolumePopup()
    {
        if (volumePopupPanel == null) return;

        bool nextState = !volumePopupPanel.activeSelf;
        volumePopupPanel.SetActive(nextState);
        if (nextState)
            skipCloseThisFrame = true;
    }

    public void CloseVolumePopup()
    {
        if (volumePopupPanel != null)
            volumePopupPanel.SetActive(false);
    }

    private void OnVolumeSliderChanged(float value)
    {
        SaveSystem.SetVolume(value);
        UpdateVolumeText(value);
    }

    private void UpdateVolumeText(float value)
    {
        if (volumePercentText != null)
            volumePercentText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    public void PlayClickSound()
    {
        if (uiAudioSource != null && clickClip != null)
            uiAudioSource.PlayOneShot(clickClip);
    }
}