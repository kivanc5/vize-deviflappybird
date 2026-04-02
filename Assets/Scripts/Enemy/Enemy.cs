using UnityEngine;

public class Enemy : MonoBehaviour
{
    [HideInInspector] public ObstacleData veri;
    [HideInInspector] public float hiz = 3f;

    private int mevcutCan;

    void OnEnable()
    {
        if (veri != null)
            mevcutCan = veri.enemyHealth;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        
        transform.position = new Vector3(
            transform.position.x - hiz * Time.deltaTime,
            transform.position.y,
            transform.position.z
        );

        if (transform.position.x < -15f)
        {
            EnemyPool.Instance.DusmanGeriAl(gameObject);
        }
    }

    public void HasarAl()
    {
        mevcutCan--;
        if (mevcutCan <= 0)
        {
            ScoreManager.Instance.AddScore(3);
            EnemyPool.Instance.DusmanGeriAl(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D diger)
    {
        if (diger.gameObject.CompareTag("Player"))
            GameManager.Instance.TriggerGameOver();
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        if (diger.CompareTag("Player"))
            GameManager.Instance.TriggerGameOver();
        if (diger.CompareTag("Bullet"))
            HasarAl();
    }
}