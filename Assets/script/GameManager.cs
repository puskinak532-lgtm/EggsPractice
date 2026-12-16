using UnityEngine;
public class GameManager : MonoBehaviour
{
    public int lives = 3;
    public GameObject life1;
    public GameObject life2;
    public GameObject life3;
    public GameObject gameOverPanel;
    public void LoseLife()
    {
        lives--;
        if (lives == 2)
            life3.SetActive(false);
        if (lives == 1)
            life2.SetActive(false);
        if (lives <= 0)
        {
            life1.SetActive(false);
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }
    public int eggsCaught = 0;
}