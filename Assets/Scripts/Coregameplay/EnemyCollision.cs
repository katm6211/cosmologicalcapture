using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy collided with: " + collision.gameObject.name);
            GameOverManager.Instance.TriggerGameOver();
        }
    }
}