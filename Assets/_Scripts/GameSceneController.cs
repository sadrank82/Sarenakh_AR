using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneController : MonoBehaviour
{
    public void LoadSceneBySceneIndex(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
