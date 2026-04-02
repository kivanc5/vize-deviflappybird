using UnityEngine;

public class WoodBlock : MonoBehaviour
{
    public int can = 2;
    private int mevcutCan;
    
    [HideInInspector] public float hiz = 3f;

    void OnEnable()
    {
        mevcutCan = can;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        
        transform.Translate(Vector2.left * hiz * Time.deltaTime);
        
        if (transform.position.x < -15f)
        {
            gameObject.SetActive(false);
        }
    }

    public void HasarAl()
    {
        mevcutCan--;
        if (mevcutCan <= 0)
        {
            ScoreManager.Instance.AddScore(2);
            gameObject.SetActive(false);
        }
    }

    void OnCollisionEnter2D(Collision2D diger)
    {
        if (diger.gameObject.CompareTag("Player"))
        {
            GameManager.Instance.TriggerGameOver();
        }
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        if (diger.CompareTag("Player"))
        {
            GameManager.Instance.TriggerGameOver();
        }
        if (diger.CompareTag("Bullet"))
        {
            HasarAl();
        }
    }
}