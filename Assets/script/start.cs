using UnityEngine;

public class StartGame : MonoBehaviour
{
    public GameObject mainMenuPanel;

    public void Play()
    {
        mainMenuPanel.SetActive(false);
        Time.timeScale = 1;
    }
}