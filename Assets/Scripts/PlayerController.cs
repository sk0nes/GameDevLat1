using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Pergerakan")]
    public float moveSpeed = 6f;
    public float jumpForce = 13f;

    [Header("Skor")]
    public int score = 0;

    private Rigidbody2D rb;
    private float horizontal;
    private bool isGrounded;
    private Vector3 startPosition;
    private int totalCoins;
    private GUIStyle scoreStyle;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

        Debug.Log("Game dimulai. Jumlah koin: " + totalCoins);
    }

    void Update()
    {
        // Input kiri-kanan (A/D atau tombol panah)
        horizontal = Input.GetAxisRaw("Horizontal");

        // Lompat dengan Spasi
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
        }

        // Jika jatuh ke luar layar, kembali ke posisi awal
        if (transform.position.y < -10f)
        {
            transform.position = startPosition;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            horizontal * moveSpeed,
            rb.linearVelocity.y
        );
    }

    // Deteksi pijakan (Tag: Ground)
    void OnCollisionEnter2D(Collision2D collision)
    {
        CekPijakan(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        CekPijakan(collision);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void CekPijakan(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
            return;

        foreach (ContactPoint2D titik in collision.contacts)
        {
            // Pemain berdiri di atas permukaan
            if (titik.normal.y > 0.5f)
            {
                isGrounded = true;
                return;
            }
        }
    }

    // Pengumpulan koin (Tag: Coin, Is Trigger)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            score++;
            Destroy(other.gameObject);
            Debug.Log("Skor: " + score);

            if (score >= totalCoins)
            {
                Debug.Log("Selamat! Semua koin sudah terkumpul.");
            }
        }
    }

    // Tampilan skor di layar
    void OnGUI()
    {
        if (scoreStyle == null)
        {
            scoreStyle = new GUIStyle(GUI.skin.label);
            scoreStyle.fontSize = 30;
            scoreStyle.fontStyle = FontStyle.Bold;
            scoreStyle.normal.textColor = new Color(0.1f, 0.15f, 0.3f);
        }

        GUI.Label(
            new Rect(20, 10, 300, 50),
            "Skor: " + score,
            scoreStyle
        );
    }
}