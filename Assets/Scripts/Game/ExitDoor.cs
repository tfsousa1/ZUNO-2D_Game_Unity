
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    [SerializeField] private AudioSource levelCompleteAudio;
    [SerializeField] private ScoreManager scoreManager;

    private Animator animator;
    private bool isUnlocked;
    private bool isCompletingLevel;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void UnlockDoor()
    {
        isUnlocked = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isUnlocked && !isCompletingLevel && other.CompareTag("Player"))
        {
            StartCoroutine(CompleteLevel(other.gameObject));
        }
    }

    private IEnumerator CompleteLevel(GameObject player)
    {
        isCompletingLevel = true;

        // Close the exit door
        animator.SetTrigger("CloseDoor");

        // Stop player movement
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
        {
            movement.enabled = false;
        }

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // Save collectible points before loading the next level
        if (scoreManager != null)
        {
            scoreManager.CommitLevelScore();
        }
        else
        {
            Debug.LogError("ScoreManager reference is missing on ExitDoor.");
        }

        // Play the level completion sound
        levelCompleteAudio.Play();

        // Wait until the sound finishes
        yield return new WaitWhile(() => levelCompleteAudio.isPlaying);

        // Load the next level
        SceneManager.LoadScene(nextSceneName);
    }
}
