using UnityEngine;
using TMPro;

public class player : MonoBehaviour
{
    public float speed = 5;
    private Rigidbody2D rg2d;
    private float move;

    public float jumpForce = 4;
    private bool isGrounded;
    public Transform grounCheck;
    public float groundRadius = 0.1f;
    public LayerMask groundLayer;
    private int coins;
    public TMP_Text textCoins;

    private Animator animator;
    void Start()
    {
        rg2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");
        rg2d.linearVelocity = new Vector2(move * speed, rg2d.linearVelocity.y);
        moveHorizontal(move);
        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            rg2d.linearVelocity = new Vector2(rg2d.linearVelocity.x, jumpForce);
        }
        animator.SetFloat("Speed",Mathf.Abs(move));
        animator.SetFloat("VerticalVelocity", rg2d.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(grounCheck.position, groundRadius, groundLayer);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            coins++;
            textCoins.text = coins.ToString();
        }
    }

    void moveHorizontal(float move){
        if (move != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(move), 1, 1);
        }
    }
}
