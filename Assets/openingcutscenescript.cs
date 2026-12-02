using UnityEngine;
using UnityEngine.Video;

public class VideoCutsceneTrigger : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject playerController; // Optional: object or script to disable during cutscene
    public GameObject videoDisplayUI;   // Optional: assign your RawImage here if using Render Texture

    private bool hasPlayed = false;

    void Start()
    {
        // Subscribe to the event that fires when the video ends
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnTriggerEnter(Collider other) // Change to OnTriggerEnter2D(Collider2D other) for 2D games
    {
        if (!hasPlayed && other.CompareTag("Player"))
        {
            hasPlayed = true;

            if (videoDisplayUI != null)
                videoDisplayUI.SetActive(true);

            if (playerController != null)
                playerController.SetActive(false);

            videoPlayer.Play();
        }
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (videoDisplayUI != null)
            videoDisplayUI.SetActive(false);

        if (playerController != null)
            playerController.SetActive(true);

        // Unsubscribe and destroy the trigger so it doesn't fire again
        videoPlayer.loopPointReached -= OnVideoFinished;
        Destroy(gameObject);
    }
}