using UnityEditor.Callbacks;
using UnityEngine;

public class Apple_Movement : MonoBehaviour
{
    public float fallSpeed = 2f;

    public LayerMask groundlayer;

    Rigidbody2D rb;

    private Animator animator;

    private GameObject playerCount;

    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.linearVelocityY = -fallSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            if (gameObject.CompareTag("Rotten_Apple"))
            {
                Debug.Log("Rotten apple hit the ground");
                animator.SetBool("Explodesion", true);
                Destroy(gameObject, 5f);
            }
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        else if (gameObject.CompareTag("Apple") && collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        else if (gameObject.CompareTag("Unripe") && collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        else if (gameObject.CompareTag("Golden") && collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        else if (gameObject.CompareTag("Rotten_Apple") && collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Collided with: " + collision.gameObject.name);
            Destroy(collision.gameObject);
            //Add the function that checks for number of baskets and ends the game if 0
            playerCount.GetComponent<PlayerMovement>().DecreaseBasket();
        }

    }
    
}
