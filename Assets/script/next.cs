
using UnityEngine;
public class NextLevel : MonoBehaviour
{
    public BasketCatch basketCatch;
    public GameObject levelCompletePanel;
    public EggSpawner eggSpawner;
    public int level = 1;
    public void Next()
    {
        level++;
        basketCatch.eggsCaught = 0;
        eggSpawner.eggSpeed += 4f;
        eggSpawner.minSpawnTime = Mathf.Max(0.5f, eggSpawner.minSpawnTime - 0.1f);
        eggSpawner.maxSpawnTime = Mathf.Max(1f, eggSpawner.maxSpawnTime - 0.1f);
        levelCompletePanel.SetActive(false);
        Time.timeScale = 1;
    }
}
