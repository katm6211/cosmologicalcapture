using UnityEngine;
using UnityEngine.Video;

public class VideoCutsceneTrigger : MonoBehaviour
{
    [Header("References")]
    public VideoPlayer videoPlayer;
    public GameObject videoUI; // Optional: Assign RawImage if using Render Texture
    public MonoBehaviour playerMovementScript; // Drag your player controller script here

    private bool hasPlayed = false;

    private void Start()
    {
        // Subscribe to the event that fires when the video finishes
        videoPlayer.loopPointReached += OnVideoFinished;

        // Preload the video to prevent a stutter when triggered
        videoPlayer.Prepare();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!hasPlayed && other.CompareTag("Player"))
        {
            hasPlayed = true;
            StartCutscene();
        }
    }

    private void StartCutscene()
    {
        // 1. Freeze player movement
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        // 2. Enable UI if using a RawImage
        if (videoUI != null)
            videoUI.SetActive(true);

        // 3. Play the video
        videoPlayer.Play();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        // 1. Hide UI
        if (videoUI != null)
            videoUI.SetActive(false);

        // 2. Restore player movement
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        // 3. Clean up the event and disable trigger
        videoPlayer.loopPointReached -= OnVideoFinished;
        gameObject.SetActive(false);
    }
}