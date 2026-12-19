using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void GoToMainGames()
    {
        Invoke("LoadMainGames", 0.3f);
    }

    private void LoadMainGames()
    {
        SceneManager.LoadScene("MainGames");
    }

    private void LoadResult()
    {
        SceneManager.LoadScene("Result");
    }
}
