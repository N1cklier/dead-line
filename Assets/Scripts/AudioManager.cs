using UnityEngine;
using UnityEngine.InputSystem;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Звуки интерфейса и чата")]
    public AudioClip newMessageClip;       // Новое сообщение в Deadcord
    public AudioClip successActionClip;    // Верный бан/мут (+1 репутации)
    public AudioClip errorActionClip;      // Ошибка (-1 репутации)
    public AudioClip newWaveClip;          // Новая волна / обновление правил
    public AudioClip dialogueClickClip;    // Проклик диалоговых окон (Скуф)

    [Header("Звук печати (пишущая машинка)")]
    public AudioClip[] typingKeyClips;     // Массив клацаний клавиш (можно 1 или несколько)
    public AudioClip typingEnterClip;      // Звук Enter / отправки сообщения
    [Range(0f, 1f)] public float typingVolume = 0.6f;
    [Range(0f, 0.3f)] public float typingPitchVariance = 0.12f; // Разброс тона для живости

    [Header("Звуки быта и игрока")]
    public AudioClip eatFoodClip;          // Зацикленный звук поедания у холодильника
    public AudioClip takeMeatClip;         // Взятие мяса в руку
    public AudioClip feedDogClip;          // Кормление собаки
    public AudioClip gameOverClip;         // Экран проигрыша / победы

    [Header("Ходьба")]
    public AudioClip footstepClip;         // Звук шагов (цикл или одиночный шаг)
    public bool loopFootstepClip = true;   // true = файл с серией шагов; false = одиночный шаг по таймеру
    [Min(0.1f)] public float stepInterval = 0.45f;
    [Range(0f, 1f)] public float footstepVolume = 0.7f;

    [Header("Оповещение о голоде собаки")]
    public AudioClip dogCriticalAlertClip;
    public bool loopDogAlert = false;
    [Min(0.5f)] public float dogAlertRepeatInterval = 6f;

    [Header("Оповещение о голоде игрока")]
    public AudioClip playerCriticalAlertClip; // Звук урчания игрока
    public bool loopPlayerAlert = false;
    [Min(0.5f)] public float playerAlertRepeatInterval = 6f;

    private AudioSource _playerAlertSource;
    private bool _isPlayerAlertActive;
    private float _nextPlayerAlertTime;


    [Header("Фоновая музыка и случайный эмбиент")]
    public AudioClip backgroundMusicClip;
    [Range(0f, 1f)] public float musicVolume = 0.35f;
    [Space(5)]
    public AudioClip[] ambientClips;       // Разные звуки на фон
    [Range(0f, 1f)] public float ambientVolume = 0.5f;
    [Min(1f)] public float ambientCheckInterval = 10f; // Как часто проверять шанс
    [Range(0f, 1f)] public float ambientPlayChance = 0.4f; // Шанс срабатывания (0.4 = 40%)

    private AudioSource _sfxSource;
    private AudioSource _dogAlertSource;
    private AudioSource _eatingSource;
    private AudioSource _footstepSource;
    private AudioSource _musicSource;
    private AudioSource _ambientSource;
    private AudioSource _typingSource;

    private bool _isDogAlertActive;
    private float _nextDogAlertTime;

    private bool _isEatingActive;
    private bool _isWalkingActive;
    private float _nextStepTime;
    private float _nextAmbientCheckTime;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        AudioListener.volume = SaveSystem.GetVolume();

        _sfxSource = Create2DSource("SFX_Source");
        _dogAlertSource = Create2DSource("DogAlert_Source");
        _playerAlertSource = Create2DSource("PlayerAlert_Source");
        _eatingSource = Create2DSource("Eating_Source");
        _footstepSource = Create2DSource("Footstep_Source");
        _musicSource = Create2DSource("Music_Source");
        _ambientSource = Create2DSource("Ambient_Source");
        _typingSource = Create2DSource("Typing_Source");

        StartBackgroundMusic();
        _nextAmbientCheckTime = Time.time + ambientCheckInterval;
    }

    private AudioSource Create2DSource(string sourceName)
    {
        GameObject child = new GameObject(sourceName);
        child.transform.SetParent(transform);
        AudioSource src = child.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        return src;
    }

    void Update()
    { 
        if (_isDogAlertActive && !loopDogAlert && Time.unscaledTime >= _nextDogAlertTime)
        {
            if (dogCriticalAlertClip != null) _dogAlertSource.PlayOneShot(dogCriticalAlertClip);
            _nextDogAlertTime = Time.unscaledTime + dogAlertRepeatInterval;
        }

        if (_isPlayerAlertActive && !loopPlayerAlert && Time.unscaledTime >= _nextPlayerAlertTime)
        {
            if (playerCriticalAlertClip != null) _playerAlertSource.PlayOneShot(playerCriticalAlertClip);
            _nextPlayerAlertTime = Time.unscaledTime + playerAlertRepeatInterval;
        }

        if (_isWalkingActive && !loopFootstepClip && Time.time >= _nextStepTime)
        {
            PlaySingleStep();
            _nextStepTime = Time.time + stepInterval;
        }

        if (ambientClips != null && ambientClips.Length > 0 && Time.time >= _nextAmbientCheckTime)
        {
            _nextAmbientCheckTime = Time.time + ambientCheckInterval;
            if (!_ambientSource.isPlaying && Random.value <= ambientPlayChance)
            {
                AudioClip clip = ambientClips[Random.Range(0, ambientClips.Length)];
                if (clip != null)
                {
                    _ambientSource.PlayOneShot(clip, ambientVolume);
                }
            }
        }

        HandleTypingSound();
    }

    private void StartBackgroundMusic()
    {
        if (backgroundMusicClip == null) return;
        _musicSource.clip = backgroundMusicClip;
        _musicSource.volume = musicVolume;
        _musicSource.loop = true;
        _musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null || _sfxSource == null) return;
        _sfxSource.PlayOneShot(clip, volumeScale);
    }

    public void PlayNewMessage() => PlaySFX(newMessageClip);
    public void PlaySuccess() => PlaySFX(successActionClip);
    public void PlayError() => PlaySFX(errorActionClip);
    public void PlayNewWave() => PlaySFX(newWaveClip);
    public void PlayDialogueClick() => PlaySFX(dialogueClickClip);
    public void PlayTakeMeat() => PlaySFX(takeMeatClip);
    public void PlayFeedDog() => PlaySFX(feedDogClip);
    public void PlayGameOver()
    {
        SetEatingSound(false);
        SetWalking(false);
        SetDogCriticalAlert(false);
        SetPlayerCriticalAlert(false);
        PlaySFX(gameOverClip);
    }

    public void SetEatingSound(bool active)
    {
        if (_isEatingActive == active) return;
        _isEatingActive = active;

        if (active)
        {
            if (eatFoodClip == null) return;
            _eatingSource.clip = eatFoodClip;
            _eatingSource.loop = true;
            _eatingSource.Play();
        }
        else
        {
            _eatingSource.Stop();
            _eatingSource.loop = false;
        }
    }

    public void SetWalking(bool isWalking)
    {
        if (_isWalkingActive == isWalking) return;
        _isWalkingActive = isWalking;

        if (isWalking)
        {
            if (footstepClip == null) return;

            if (loopFootstepClip)
            {
                _footstepSource.clip = footstepClip;
                _footstepSource.volume = footstepVolume;
                _footstepSource.loop = true;
                _footstepSource.Play();
            }
            else
            {
                PlaySingleStep();
                _nextStepTime = Time.time + stepInterval;
            }
        }
        else
        {
            _footstepSource.Stop();
            _footstepSource.loop = false;
        }
    }

    private void PlaySingleStep()
    {
        if (footstepClip == null) return;
        _footstepSource.pitch = Random.Range(0.95f, 1.05f);
        _footstepSource.PlayOneShot(footstepClip, footstepVolume);
    }

    public void SetDogCriticalAlert(bool active)
    {
        if (_isDogAlertActive == active) return;
        _isDogAlertActive = active;

        if (active)
        {
            if (dogCriticalAlertClip == null) return;

            if (loopDogAlert)
            {
                _dogAlertSource.clip = dogCriticalAlertClip;
                _dogAlertSource.loop = true;
                _dogAlertSource.Play();
            }
            else
            {
                _dogAlertSource.PlayOneShot(dogCriticalAlertClip);
                _nextDogAlertTime = Time.unscaledTime + dogAlertRepeatInterval;
            }
        }
        else
        {
            _dogAlertSource.Stop();
            _dogAlertSource.loop = false;
        }
    }

    private void HandleTypingSound()
    {
        if (GameManager.Instance == null || GameManager.Instance.currentMode != GameManager.Mode.Chat)
            return;
        if (Keyboard.current == null || !Keyboard.current.anyKey.wasPressedThisFrame)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame ||
            Keyboard.current.tabKey.wasPressedThisFrame ||
            Keyboard.current.leftShiftKey.wasPressedThisFrame ||
            Keyboard.current.rightShiftKey.wasPressedThisFrame ||
            Keyboard.current.leftCtrlKey.wasPressedThisFrame ||
            Keyboard.current.leftAltKey.wasPressedThisFrame)
            return;

        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            if (typingEnterClip != null)
            {
                _typingSource.pitch = 1f;
                _typingSource.PlayOneShot(typingEnterClip, typingVolume);
            }
            return;
        }

        if (typingKeyClips != null && typingKeyClips.Length > 0)
        {
            AudioClip clip = typingKeyClips[Random.Range(0, typingKeyClips.Length)];
            if (clip != null)
            {
                _typingSource.pitch = 1f + Random.Range(-typingPitchVariance, typingPitchVariance);
                _typingSource.PlayOneShot(clip, typingVolume);
            }
        }
    }
    public void SetPlayerCriticalAlert(bool active)
    {
        if (_isPlayerAlertActive == active) return;
        _isPlayerAlertActive = active;

        if (active)
        {
            if (playerCriticalAlertClip == null) return;

            if (loopPlayerAlert)
            {
                _playerAlertSource.clip = playerCriticalAlertClip;
                _playerAlertSource.loop = true;
                _playerAlertSource.Play();
            }
            else
            {
                _playerAlertSource.PlayOneShot(playerCriticalAlertClip);
                _nextPlayerAlertTime = Time.unscaledTime + playerAlertRepeatInterval;
            }
        }
        else
        {
            _playerAlertSource.Stop();
            _playerAlertSource.loop = false;
        }
    }
}