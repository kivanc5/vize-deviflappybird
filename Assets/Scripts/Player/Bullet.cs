using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float hiz = 10f;

    void Update()
    {
        transform.position = new Vector3(
            transform.position.x + hiz * Time.deltaTime,
            transform.position.y,
            transform.position.z
        );

        if (transform.position.x > 15f)
        {
            HavuzaGeriDon();
        }
    }

    void OnTriggerEnter2D(Collider2D diger)
    {
        if (diger.CompareTag("Enemy"))
        {
            diger.GetComponent<Enemy>().HasarAl();
            HavuzaGeriDon();
        }
        
        if (diger.CompareTag("WoodBlock"))
        {
            diger.GetComponent<WoodBlock>().HasarAl();
            HavuzaGeriDon();
        }
        
        if (diger.CompareTag("Obstacle"))
        {
            HavuzaGeriDon();
        }
    }
    
    void OnCollisionEnter2D(Collision2D diger)
    {
        if (diger.gameObject.CompareTag("Obstacle"))
        {
            HavuzaGeriDon();
        }
    }

    void HavuzaGeriDon()
    {
        BulletPool.Instance.MermiGeriAl(gameObject);
    }
}