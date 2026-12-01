using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene_controler : MonoBehaviour
{
  public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
 public void ExitGame()
    {
        Application.Quit();
    }
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0);
    }
   


}
