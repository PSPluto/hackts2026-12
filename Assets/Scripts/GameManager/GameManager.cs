using UnityEngine;

public class SceneChanger : MonoBehaviour
{
    public void GoToMainGames()
    {
        SceneTransitionManager.LoadScene("MainGamescene");
    }
}
