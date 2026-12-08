using UnityEngine;

public class MasonAnimation : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private PlayerController player;

    public bool spriteFacesLeft = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponentInParent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        float moveX = rb.linearVelocity.x;

        // Animasi Idle dan Walk
        animator.SetFloat("Speed", Mathf.Abs(moveX));

        // Animasi Jump
        animator.SetBool("IsGrounded", player.IsGrounded);

        // Arah hadap Mason
        if (moveX > 0.1f)
        {
            spriteRenderer.flipX = spriteFacesLeft;
        }
        else if (moveX < -0.1f)
        {
            spriteRenderer.flipX = !spriteFacesLeft;
        }
    }
}