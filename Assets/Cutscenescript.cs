using UnityEngine;
using UnityEngine.Playables;

public class CutsceneTrigger : MonoBehaviour
{
    public PlayableDirector timelineDirector;
    private bool hasPlayed = false;

    private void OnTriggerEnter(Collider other)
    {
        // For 2D games, change OnTriggerEnter(Collider other) to OnTriggerEnter2D(Collider2D other)
        if (!hasPlayed && other.CompareTag("Player"))
        {
            hasPlayed = true;
            timelineDirector.Play();

            // Optional: Disable the trigger collider so it never fires again
            GetComponent<Collider>().enabled = false;
        }
    }
}