
using System.Collections;
using UnityEngine;

public class Collectibles : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private AudioSource collectionAudio;

    private bool isCollected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            isCollected = true;

            // Increase the score
            scoreManager.AddScore(100);

            // Hide the collectible immediately
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            // Play the collection sound
            collectionAudio.Play();

            StartCoroutine(DestroyAfterSound());
        }
    }

    private IEnumerator DestroyAfterSound()
    {
        // Wait until the collection sound finishes
        yield return new WaitWhile(() => collectionAudio.isPlaying);

        Destroy(gameObject);
    }
}
