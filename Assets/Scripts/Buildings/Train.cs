using UnityEngine;

public class Train : MonoBehaviour
{
    public float speed = 5f;

    public void MoveRight()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    public void MoveLeft()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }
}
