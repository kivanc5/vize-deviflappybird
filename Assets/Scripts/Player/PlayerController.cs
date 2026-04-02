using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Uçuş Ayarları")]
    public float ziplamаGucu = 5f;

    [Header("Ateş Ayarları")]
    public Transform atisNoktasi;

    [Header("Ekran Sınırları")]
    public float ekranAltSiniri = -5f;  
    public float ekranUstSiniri = 5f;   

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool oyunBasladi = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.enabled = false;
        rb.gravityScale = 0f;

        GameManager.Instance.OnGameStart += OyunBasladi;
        GameManager.Instance.OnGameOver  += OyunBitti;
    }

    void Update()
    {
        if (!oyunBasladi) return;
        
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Zipla();
        }
        
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.F))
        {
            AtesEt();
        }

        rb.rotation = 0f;
        
        if (transform.position.y < ekranAltSiniri || transform.position.y > ekranUstSiniri)
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    void Zipla()
    {
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(Vector2.up * ziplamаGucu, ForceMode2D.Impulse);
    }

    void AtesEt()
    {
        BulletPool.Instance.MermiFirlat(atisNoktasi.position);
    }

    void OyunBasladi()
    {
        oyunBasladi = true;
        spriteRenderer.enabled = true;
        rb.gravityScale = 2f;
    }

    void OyunBitti()
    {
        oyunBasladi = false;
        spriteRenderer.enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;
    }

    void OnCollisionEnter2D(Collision2D diger)
    {
        if (diger.gameObject.CompareTag("Obstacle") ||
            diger.gameObject.CompareTag("Enemy")    ||
            diger.gameObject.CompareTag("WoodBlock"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        if (diger.CompareTag("Obstacle") ||
            diger.CompareTag("Enemy")    ||
            diger.CompareTag("WoodBlock"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    void OnDestroy()
    {
        GameManager.Instance.OnGameStart -= OyunBasladi;
        GameManager.Instance.OnGameOver  -= OyunBitti;
    }
}