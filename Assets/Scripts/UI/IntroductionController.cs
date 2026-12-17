
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroductionController : MonoBehaviour
{
    public void BeginTest()
    {
        // Load the first level
        SceneManager.LoadScene("Level01_TestingRoom");
    }
}
