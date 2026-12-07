using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 move;
    public float speed, horizontal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 2f;
        horizontal = 0;
    }

    // Update is called once per frame
    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    public void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * 5f, rb.linearVelocity.y);
    }
}

