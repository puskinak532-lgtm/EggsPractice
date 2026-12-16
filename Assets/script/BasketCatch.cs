using UnityEngine;
public class BasketCatch : MonoBehaviour
{
    public int eggsCaught = 0;
    public GameObject levelCompletePanel;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Egg"))
        {
            eggsCaught++;
            Debug.Log("Поймано яиц: " + eggsCaught);

            if (eggsCaught == 5)
            {
                Debug.Log("Молодец! Уровень пройден!");
                levelCompletePanel.SetActive(true);
                Time.timeScale = 0;
            }
        }
    }
}
