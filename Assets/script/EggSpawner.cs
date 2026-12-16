using UnityEngine;
public class EggSpawner : MonoBehaviour
{
    public GameObject leftEggPrefab;
    public GameObject rightEggPrefab;
    public float minSpawnTime = 1.5f;
    public float maxSpawnTime = 3f;
    public float eggSpeed = 3f;
    private float timer;
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            SpawnEgg();
            timer = Random.Range(minSpawnTime, maxSpawnTime);
        }
    }
    void SpawnEgg()
    {
        bool leftLane = Random.Range(0, 2) == 0;
        GameObject prefab;
        Vector3 position;
        if (leftLane == true)
        {
            prefab = leftEggPrefab;
            position = new Vector3(9.5f, 3f, 0);
        }
        else
        {
            prefab = rightEggPrefab;
            position = new Vector3(-9.5f, 3f, 0);
        }
        GameObject newEgg = Instantiate(prefab, position, Quaternion.identity);
        newEgg.GetComponent<Egg>().speed = eggSpeed;
    }
}
