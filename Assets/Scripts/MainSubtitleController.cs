using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using StarterAssets;

public class MainSubtitleController : MonoBehaviour
{
    [Header("UI - Bottom Subtitle")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private GameObject subtitleRoot;

    [Header("UI - Intro Guide Overlay")]
    [SerializeField] private GameObject introGuidePanel;   // 어두운 배경 + 안내문구 + Start버튼 루트
    [SerializeField] private Button startButton;            // Start 버튼
    [SerializeField] private GameObject minimapHighlight;   // 미니맵 테두리 네모
    [SerializeField] private bool pauseTimeWhileGuideOpen = true;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip[] guardVoiceClips;
    [SerializeField] [Range(0f, 1f)] private float guardVolume = 1.0f;

    [Header("Intro Subtitle (After Start)")]
    [SerializeField] private string introMessage = "Kid: I actually made it in...";
    [SerializeField] private float introDuration = 3.0f;

    [Header("Guard Detection Subtitle")]
    [SerializeField] private string[] guardLines = { "Guard: Hey! Over there!", "Guard: Stop right there!" };
    [SerializeField] private float guardDuration = 2.0f;
    [SerializeField] private float guardCooldown = 3.0f;

    [Header("Look / Cursor")]
    [SerializeField] private bool lockLookOnStart = true;
    [SerializeField] private bool relockOnClickWhenUnlocked = true;

    private Coroutine activeRoutine;
    private float nextGuardAllowedTime = 0f;
    private int guardLineIndex = 0;
    private int guardClipIndex = 0;
    private bool isGuideOpen = false;
    private StarterAssetsInputs starterInputs;

    private void Awake()
    {
        if (subtitleRoot == null && subtitleText != null)
            subtitleRoot = subtitleText.gameObject;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();

        starterInputs = FindFirstObjectByType<StarterAssetsInputs>();

        SetVisible(false);

        if (startButton != null)
            startButton.onClick.AddListener(OnClickStartGuide);
    }

    private void Start()
    {
        if (introGuidePanel != null)
        {
            OpenIntroGuide();
        }
        else
        {
            BeginGameplayAfterGuide();
        }
    }

    private void Update()
    {
        if (isGuideOpen) return;
        if (!relockOnClickWhenUnlocked) return;

        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            ApplyGameplayLook(true);
    }

    public void OpenIntroGuide()
    {
        isGuideOpen = true;

        if (introGuidePanel != null)
            introGuidePanel.SetActive(true);

        if (minimapHighlight != null)
            minimapHighlight.SetActive(true);

        if (pauseTimeWhileGuideOpen)
            Time.timeScale = 0f;

        ApplyGameplayLook(false); // 버튼 누르기 쉽게 커서 해제
    }

    public void OnClickStartGuide()
    {
        if (!isGuideOpen) return;
        isGuideOpen = false;

        if (introGuidePanel != null)
            introGuidePanel.SetActive(false);

        if (minimapHighlight != null)
            minimapHighlight.SetActive(false);

        if (pauseTimeWhileGuideOpen)
            Time.timeScale = 1f;

        BeginGameplayAfterGuide();
    }

    private void BeginGameplayAfterGuide()
    {
        if (lockLookOnStart)
            ApplyGameplayLook(true);

        if (!string.IsNullOrEmpty(introMessage))
            ShowSubtitle(introMessage, introDuration);
    }

    public void ApplyGameplayLook(bool enabled)
    {
        Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !enabled;

        if (starterInputs == null)
            starterInputs = FindFirstObjectByType<StarterAssetsInputs>();

        if (starterInputs != null)
        {
            starterInputs.cursorLocked = enabled;
            starterInputs.cursorInputForLook = enabled;
            if (!enabled) starterInputs.LookInput(Vector2.zero);
        }
    }

    public void ShowGuardDetected(AudioClip overrideClip = null)
    {
        if (Time.time < nextGuardAllowedTime) return;
        if (guardLines == null || guardLines.Length == 0) return;

        nextGuardAllowedTime = Time.time + guardCooldown;
        string line = guardLines[guardLineIndex % guardLines.Length];
        guardLineIndex++;

        PlayGuardVoice(overrideClip);
        ShowSubtitle(line, guardDuration);
    }

    private void PlayGuardVoice(AudioClip overrideClip)
    {
        if (sfxSource == null) return;

        AudioClip clipToPlay = overrideClip;
        if (clipToPlay == null && guardVoiceClips != null && guardVoiceClips.Length > 0)
        {
            clipToPlay = guardVoiceClips[guardClipIndex % guardVoiceClips.Length];
            guardClipIndex++;
        }

        if (clipToPlay != null)
            sfxSource.PlayOneShot(clipToPlay, guardVolume);
    }

    public void ShowSubtitle(string message, float duration)
    {
        if (subtitleText == null) return;

        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(CoShowSubtitle(message, duration));
    }

    private IEnumerator CoShowSubtitle(string message, float duration)
    {
        subtitleText.text = message;
        SetVisible(true);

        yield return new WaitForSeconds(duration);

        subtitleText.text = string.Empty;
        SetVisible(false);
        activeRoutine = null;
    }

    private void SetVisible(bool visible)
    {
        if (subtitleRoot != null)
            subtitleRoot.SetActive(visible);
    }

    private void OnDestroy()
    {
        if (startButton != null)
            startButton.onClick.RemoveListener(OnClickStartGuide);

        if (pauseTimeWhileGuideOpen && Time.timeScale == 0f)
            Time.timeScale = 1f;
    }
}