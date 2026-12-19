using System.Collections;
using UnityEngine;
using TMPro;
using StarterAssets;

public class MainSubtitleController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private GameObject subtitleRoot;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip[] guardVoiceClips; 
    [SerializeField] [Range(0f, 1f)] private float guardVolume = 1.0f;

    [Header("Intro Subtitle")]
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
    private StarterAssetsInputs starterInputs;

    private void Awake()
    {
        if (subtitleRoot == null && subtitleText != null)
            subtitleRoot = subtitleText.gameObject;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();

        starterInputs = FindFirstObjectByType<StarterAssetsInputs>();

        SetVisible(false);
    }

    private void Start()
    {
        if (lockLookOnStart)
            ApplyGameplayLook(true);

        if (!string.IsNullOrEmpty(introMessage))
            ShowSubtitle(introMessage, introDuration);
    }

    private void Update()
    {
        if (!relockOnClickWhenUnlocked) return;

        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            ApplyGameplayLook(true);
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
}