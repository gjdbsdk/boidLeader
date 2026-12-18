using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StoryEndingController : MonoBehaviour
{
    [Header("Subtitle")]
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private CanvasGroup subtitleGroup;
    [TextArea(2, 3)]
    [SerializeField] private string[] lines;
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private float holdDuration = 1.0f;
    [SerializeField] private float gapDuration = 0.2f;

    [Header("Ending Panel")]
    [SerializeField] private CanvasGroup endingUIGroup; // 타이틀 + Restart/Title 버튼 묶음
    [SerializeField] private float uiFadeDuration = 1.0f;

    [Header("Scenes")]
    [SerializeField] private string restartSceneName = "Aquarium";
    [SerializeField] private string titleSceneName = "Title";

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (subtitleGroup != null) subtitleGroup.alpha = 0f;
        if (endingUIGroup != null)
        {
            endingUIGroup.alpha = 0f;
            endingUIGroup.interactable = false;
            endingUIGroup.blocksRaycasts = false;
        }

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        if (subtitleText != null && subtitleGroup != null && lines != null)
        {
            foreach (string line in lines)
            {
                subtitleText.text = line;
                yield return Fade(subtitleGroup, 0f, 1f, fadeDuration);
                yield return new WaitForSeconds(holdDuration);
                yield return Fade(subtitleGroup, 1f, 0f, fadeDuration);
                yield return new WaitForSeconds(gapDuration);
            }
        }

        if (endingUIGroup != null)
        {
            yield return Fade(endingUIGroup, 0f, 1f, uiFadeDuration);
            endingUIGroup.interactable = true;
            endingUIGroup.blocksRaycasts = true;
        }
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
    {
        float t = 0f;
        group.alpha = from;
        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        group.alpha = to;
    }

    public void OnClickRestart()
    {
        if (!string.IsNullOrEmpty(restartSceneName))
            SceneManager.LoadScene(restartSceneName);
    }

    public void OnClickTitle()
    {
        if (!string.IsNullOrEmpty(titleSceneName))
            SceneManager.LoadScene(titleSceneName);
    }
}