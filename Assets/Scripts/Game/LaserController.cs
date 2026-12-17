
using System.Collections;
using UnityEngine;

public class LaserController : MonoBehaviour
{
    [SerializeField] private GameObject laserBeam;
    [SerializeField] private float offDuration = 1.5f;
    [SerializeField] private float onDuration = 1.5f;

    private SpriteRenderer beamRenderer;
    private Collider2D beamCollider;

    private void Awake()
    {
        beamRenderer = laserBeam.transform
            .Find("hazard_laser_beam")
            .GetComponent<SpriteRenderer>();

        beamCollider = laserBeam.GetComponent<Collider2D>();
    }

    private void Start()
    {
        StartCoroutine(LaserCycle());
    }

    private IEnumerator LaserCycle()
    {
        while (true)
        {
            // Turn off the laser
            beamRenderer.enabled = false;
            beamCollider.enabled = false;

            yield return new WaitForSeconds(offDuration);

            // Turn on the laser
            beamRenderer.enabled = true;
            beamCollider.enabled = true;

            yield return new WaitForSeconds(onDuration);
        }
    }
}
