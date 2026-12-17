
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class KeyFragment : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private ExitDoor exitDoor;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private AudioSource collectionAudio;

    private bool isCollected;

    private void Start()
    {
        string levelName = SceneManager.GetActiveScene().name;

        // Check whether this level's key was already collected
        if (ZunoProgress.HasCollectedKey(levelName))
        {
            isCollected = true;

            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            // Keep the exit door unlocked after restarting the level
            doorAnimator.SetTrigger("OpenDoor");
            exitDoor.UnlockDoor();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            isCollected = true;

            // Register the key and award its permanent points
            scoreManager.AddKeyFragment();

            // Open and unlock the exit door
            doorAnimator.SetTrigger("OpenDoor");
            exitDoor.UnlockDoor();

            // Hide the key and play the collection sound
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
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
