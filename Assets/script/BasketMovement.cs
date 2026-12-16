using UnityEngine;
public class BasketMovement : MonoBehaviour
{
    public float leftPosition = -2.5f;
    public float rightPosition = 2.5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            transform.position = new Vector3(leftPosition, transform.position.y, transform.position.z);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            transform.position = new Vector3(rightPosition, transform.position.y, transform.position.z);
        }
    }
}