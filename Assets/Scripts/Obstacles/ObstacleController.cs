using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    [HideInInspector] public ObstacleData veri;

    private bool skorVerildi = false; 

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        transform.position = new Vector3(
            transform.position.x - veri.moveSpeed * Time.deltaTime,
            transform.position.y,
            transform.position.z
        );
        
        if (!skorVerildi && transform.position.x < 0f)
        {
            skorVerildi = true;
            ScoreManager.Instance.AddScore(1);
        }
        
        if (transform.position.x < -15f)
        {
            ObstacleSpawner.Instance.EngelGeriAl(gameObject);
        }
    }

    public void Sifirla(Vector3 yeniKonum)
    {
        transform.position = yeniKonum;
        skorVerildi = false; 
        gameObject.SetActive(true);
    }
}