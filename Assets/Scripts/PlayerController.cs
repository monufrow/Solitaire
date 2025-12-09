using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [HideInInspector] //hides public variables from the inspector
    public float movement;
    [SerializeField] //makes private variables show up in the inspector
    private float speed;
    bool isJumping;
    Rigidbody2D rb;
    [SerializeField]
    private float jumpHeight;
    public LayerMask groundLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocity.y);
        if (isJumping)
        {
            //rb.AddForce(new Vector2(0f, 5f), ForceMode2D.Impulse);
            rb.AddForce(Vector2.up * jumpHeight);
            isJumping = false;
        }
    }

    void OnMove(InputValue value)
    {
        //Debug.Log("Move: " + value.Get<Vector2>());
        movement = value.Get<float>();
    }
    void OnJump(InputValue value)
    {
        if (!isJumping && value.isPressed && IsGrounded())
        {
            isJumping = true;
            Debug.Log("Jump");
        }
    }
    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1.1f, groundLayer);
        if (hit.collider != null)
        {
            isJumping = false;
            Debug.Log("Grounded");
            return true;
        }
        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        
    }
}
