using System.Collections;
using UnityEngine;

public class BlinkingAlert : MonoBehaviour
{
    [SerializeField] private GameObject greenAlert;
    [SerializeField] private GameObject blackAlert;
    [SerializeField] private float blinkInterval = 0.5f;

    private IEnumerator Start()
    {
        greenAlert.SetActive(true);
        blackAlert.SetActive(false);

        while (true)
        {
            yield return new WaitForSeconds(blinkInterval);

            greenAlert.SetActive(false);
            blackAlert.SetActive(true);

            yield return new WaitForSeconds(blinkInterval);

            blackAlert.SetActive(false);
            greenAlert.SetActive(true);
        }
    }
}