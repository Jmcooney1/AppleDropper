using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float movement;

    void OnMouseMovement(InputValue value)
    {
        movement = Camera.main.ScreenToWorldPoint(value.Get<Vector2>()).x;
    }

    void FixedUpdate()
    {
        transform.position = new Vector2(movement, transform.position.y);
    }
    public void DecreaseBasket()
    {
        if (gameObject != null)
        {
            Transform childTransform =gameObject.transform.GetChild(0);
            GameObject childObject = childTransform.gameObject;
            if (gameObject.transform.childCount == 1)
            {
                Debug.Log("Game Over");
                Time.timeScale = 0f;
            }
            Destroy(childObject);
        }

        else
        {
            Debug.LogWarning("Basket GameObject not found!");
            Time.timeScale = 0f;
            Debug.Log("Game Over");
        }
    }
}

