using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class UiHandler : MonoBehaviour
{
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Slider Timer;
    [SerializeField] private GameObject PauseMenu;
    
    
    void Awake()
    {
        playerMovement = PlayerMovement.Instance;
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update(){
        if(playerMovement == null) return;
        Timer.value = playerMovement.SlideTimer;
    }


    public void PauseGame()
    {
        PauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }
    public void ResumeGame()
    {
        PauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
    public void restartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
    public void Exit()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }


}
public enum GameState
{
playing,
pause
}
