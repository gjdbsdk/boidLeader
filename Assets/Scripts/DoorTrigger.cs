using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTrigger : MonoBehaviour
{
    [Header("UI & Next Scene")]
    [SerializeField] private GameObject EscapeText; // "Press [Space] to enter" UI 오브젝트
    [SerializeField] private string nextSceneName; // 이동할 씬 이름

    private bool isPlayerNear = false;

    private void Start()
    {
        if (EscapeText != null)
            EscapeText.SetActive(false);
    }

    private void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            if (EscapeText != null)
                EscapeText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (EscapeText != null)
                EscapeText.SetActive(false);
        }
    }
}