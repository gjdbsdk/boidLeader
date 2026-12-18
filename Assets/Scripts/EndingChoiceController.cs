using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class EndingChoiceController : MonoBehaviour
{
    [Header("Timelines")]
    [SerializeField] private PlayableDirector mainTimeline;
    [SerializeField] private PlayableDirector escapeTimeline;
    [SerializeField] private PlayableDirector releaseTimeline;

    [Header("Characters")]
    [SerializeField] private GameObject mainAj;

    [Header("UI")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private CanvasGroup fadeGroup; // 검은 화면 덮는 Image의 CanvasGroup (시작 alpha 0)

    [Header("Choice Loop Settings (Seconds)")]
    [SerializeField] private bool useLoop = false;
    [SerializeField] private double loopStartTime = 12.0;
    [SerializeField] private double loopEndTime = 15.0;

    [Header("Drain")]
    [SerializeField] private Transform drainRoot;

    [Header("Ending Scenes")]
    [SerializeField] private string escapeEndingScene = "EndingEscape";
    [SerializeField] private string releaseEndingScene = "EndingRelease";
    [SerializeField] private float fadeDuration = 1.0f;

    private bool isWaitingForChoice = false;

    private void Start()
    {
        if (choicePanel != null)
            choicePanel.SetActive(false);

        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (useLoop && isWaitingForChoice && mainTimeline != null && mainTimeline.time >= loopEndTime)
            mainTimeline.time = loopStartTime;
    }

    public void ShowChoices()
    {
        isWaitingForChoice = true;
        if (!useLoop && mainTimeline != null) mainTimeline.Pause();
        if (choicePanel != null) choicePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnClickRunAway()
    {
        StopLoopAndHideUI();
        if (escapeTimeline != null)
        {
            escapeTimeline.time = 0;
            escapeTimeline.Play();
        }
    }

    public void OnClickReleaseFish()
    {
        StopLoopAndHideUI();
        ClearSpawnedFish();
        if (releaseTimeline != null)
        {
            releaseTimeline.time = 0;
            releaseTimeline.Play();
        }
    }

    private void StopLoopAndHideUI()
    {
        isWaitingForChoice = false;
        if (choicePanel != null) choicePanel.SetActive(false);
        if (mainTimeline != null) mainTimeline.Stop();
        if (mainAj != null) mainAj.SetActive(false);
    }

    public void ClearSpawnedFish()
    {
        GameObject[] rootObjects = FindObjectsByType<GameObject>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );

        foreach (GameObject obj in rootObjects)
        {
            if (obj.transform.parent != null) continue;
            if (drainRoot != null && (obj.transform == drainRoot || obj.transform.IsChildOf(drainRoot))) continue;

            if (obj.name.StartsWith("SardineSkinWithDemoScript") ||
                obj.name.StartsWith("freshWater_guppy") ||
                obj.name.StartsWith("EmperorAngelfish"))
            {
                obj.SetActive(false);
            }
        }
    }

    // 현재 씬의 Escape 타임라인 끝 Signal에 연결
    public void GoToEscapeEnding()
    {
        StartCoroutine(FadeAndLoad(escapeEndingScene));
    }

    // 현재 씬의 Release 타임라인 끝 Signal에 연결
    public void GoToReleaseEnding()
    {
        StartCoroutine(FadeAndLoad(releaseEndingScene));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (fadeGroup != null)
        {
            fadeGroup.gameObject.SetActive(true);
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                fadeGroup.alpha = Mathf.Clamp01(t / fadeDuration);
                yield return null;
            }
            fadeGroup.alpha = 1f;
        }

        if (!string.IsNullOrEmpty(sceneName))
            SceneManager.LoadScene(sceneName);
    }
}