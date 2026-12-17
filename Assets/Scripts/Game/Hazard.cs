
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Hazard : MonoBehaviour
{
    [SerializeField] private GameObject failureMessage;
    [SerializeField] private GameObject restartMessage;
    [SerializeField] private AudioSource failureAudio;
    [SerializeField] private float restartDelay = 2f;

    private bool isRestarting;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isRestarting)
        {
            StartCoroutine(RestartLevel(other.gameObject));
        }
    }

    private IEnumerator RestartLevel(GameObject player)
    {
        isRestarting = true;

        // Stop player movement and physics
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        movement.enabled = false;

        // Display failure messages and play the alarm
        failureMessage.SetActive(true);
        restartMessage.SetActive(true);
        failureAudio.Play();

        // Wait before restarting the level
        yield return new WaitForSeconds(restartDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
