using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTrigger : MonoBehaviour
{
    [Header("UI & Next Scene")]
    [SerializeField] private GameObject EscapeText; 
    [SerializeField] private string nextSceneName;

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