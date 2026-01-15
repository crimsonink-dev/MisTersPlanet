using UnityEngine;
using UnityEngine.Video;
using System.Collections.Generic;
using System.Collections;

public class EndingManager : MonoBehaviour
{
    [Header("Settings")]
    public string questIDToCheck = "Story";
    public int targetValue = 6;
    public float timeUntilQuit = 5f;

    [Header("References")]
    public VideoPlayer finalVideoPlayer;
    public List<GameObject> objectsToHide;

    private bool hasTriggered = false;

    private void Start()
    {
        if (finalVideoPlayer != null)
        {
            finalVideoPlayer.Stop();
            finalVideoPlayer.renderMode = VideoRenderMode.CameraNearPlane;
        }
    }

    private void Update()
    {
        if (!hasTriggered && StoryManager.Instance != null)
        {
            if (StoryManager.Instance.GetQuestStatus(questIDToCheck) == targetValue)
            {
                TriggerEnding();
            }
        }
    }

    void TriggerEnding()
    {
        hasTriggered = true;
        Debug.Log("Quest complete! Waking up...");

        foreach (GameObject obj in objectsToHide)
        {
            if (obj != null) obj.SetActive(false);
        }

        if (finalVideoPlayer != null)
        {
            finalVideoPlayer.enabled = true;
            finalVideoPlayer.Play();
        }

        StartCoroutine(QuitAfterDelay());
    }

    IEnumerator QuitAfterDelay()
    {
        yield return new WaitForSeconds(timeUntilQuit);

        Debug.Log("Time is up. wake up!!!."); //from the matrix! also ggs amazing project -amir :D

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}