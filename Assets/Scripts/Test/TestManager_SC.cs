using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.SceneManagement;

public class TestManager_SC : MonoBehaviour
{

    [Button(ButtonSizes.Large)]
    void ResetScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }
}