using UnityEngine;

public class Egg : MonoBehaviour
{
    public float speed = 3f;
    public float rotateSpeed = 500f;
    public bool leftLane = true;

    void Update()
    {
        if (leftLane == true)
        {
            transform.Translate(-2 * speed * Time.deltaTime, -1 * speed * Time.deltaTime, 0, Space.World);
            transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
        }
        else
        {
            transform.Translate(2 * speed * Time.deltaTime, -1 * speed * Time.deltaTime, 0, Space.World);
            transform.Rotate(0, 0, -rotateSpeed * Time.deltaTime);
        }

        if (transform.position.y < -2)
        {
            FindAnyObjectByType<GameManager>().LoseLife();
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Basket")
        {
            Destroy(gameObject);
        }
    }
}