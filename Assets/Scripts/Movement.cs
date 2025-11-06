using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5f;
    public float jump = 3f;
    public bool canJump;
    static public bool moving;

    private Animator animator;

    private Rigidbody2D rg;
    private SpriteRenderer sprite;

    public Sprite norm;
    public Sprite norm2;
    public Sprite water;
    public Sprite air;

    private bool onWater;
    private bool onGround;

    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        sprite.sprite = norm;

        Physics2D.IgnoreLayerCollision(3, 4);
    }

    // Update is called once per frame
    void Update()
    {
        if (!Pause.paused)
        {
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                transform.Translate(Vector2.left * speed * Time.deltaTime);
                sprite.flipX = true;
                moving = true;
            }

            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                transform.Translate(Vector2.right * speed * Time.deltaTime);
                sprite.flipX = false;
                moving = true;
            }

            if (!Input.GetKey(KeyCode.RightArrow) || !Input.GetKey(KeyCode.D) || !Input.GetKey(KeyCode.LeftArrow) || !Input.GetKey(KeyCode.A) || onWater)
            {
                animator.SetBool("isRunning", false);
                moving = false;
            }

            if ((!Input.GetKey(KeyCode.RightArrow) || !Input.GetKey(KeyCode.D) || !Input.GetKey(KeyCode.LeftArrow) || !Input.GetKey(KeyCode.A)) && onWater)
            {
                animator.SetBool("isBoat", false);
                animator.SetBool("isRunning", false);
                animator.SetBool("boatIdle", true);
                moving = false;
            }

            if ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) && !onWater)
            {
                animator.SetBool("isRunning", true);
                moving = true;
            }
            if ((Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) && onWater)
            {
                animator.SetBool("boatIdle", false);
                animator.SetBool("isRunning", false);
                animator.SetBool("isBoat", true);
                moving = true;
            }

            if (canJump == true && (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)))
            {
                rg.velocity = Vector2.up * jump;
                animator.SetBool("isJumping", true);
                moving = true;
            }

            if (!onGround && !onWater)
            {
                animator.SetBool("isRunning", false);
                animator.SetBool("isJumping", true);
                animator.SetBool("isBoat", false);
                animator.SetBool("boatIdle", false);
                moving = true;
            }
            else if (onGround)
            {
                animator.SetBool("isJumping", false);
                animator.SetBool("isBoat", false);
                animator.SetBool("boatIdle", false);
            }
            else if (onWater)
            {
                animator.SetBool("isRunning", false);
                animator.SetBool("isJumping", false);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"COLLIDE with {collision.collider.name} (layer {LayerMask.LayerToName(collision.collider.gameObject.layer)})");
        if (collision.gameObject.CompareTag("Ground"))
        {
            speed = 5f;
            canJump = true;
            onGround = true;
        }
        if (collision.gameObject.CompareTag("Water"))
        {
            speed = 3f;
            onWater = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            canJump = false;
            onGround = false;
            moving = true;
        }
        if (collision.gameObject.CompareTag("Water"))
        {
            onWater = false;
            moving = true;
        }
    }

    void OnTriggerEnter2D(Collider2D c)
    {
        Debug.Log($"TRIGGER with {c.name} (layer {LayerMask.LayerToName(c.gameObject.layer)})");
    }

}
