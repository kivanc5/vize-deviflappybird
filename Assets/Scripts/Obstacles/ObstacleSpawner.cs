using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ObstacleSpawner : MonoBehaviour
{
    public static ObstacleSpawner Instance;

    [Header("Bağlantılar")]
    public ObstacleData veri;
    public GameObject engelPrefab;
    public GameObject tahtaBlokPrefab;
    public float spawnX = 10f;

    private List<GameObject> engelHavuzu = new List<GameObject>();
    private Coroutine spawnCoroutine;
    private int gecenEngelSayisi = 0;

    void Awake()
    {
        Instance = this;
        EngelHavuzunuDoldur();
    }

    void Start()
    {
        GameManager.Instance.OnGameStart += SpawnBaslat;
        GameManager.Instance.OnGameOver  += SpawnDurdur;
    }

    void OnDisable()
    {
        GameManager.Instance.OnGameStart -= SpawnBaslat;
        GameManager.Instance.OnGameOver  -= SpawnDurdur;
    }

    void EngelHavuzunuDoldur()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject engel = Instantiate(engelPrefab);
            engel.SetActive(false);
            engelHavuzu.Add(engel);
        }
    }

    GameObject HavuzdanEngelAl()
    {
        foreach (GameObject engel in engelHavuzu)
        {
            if (!engel.activeInHierarchy) return engel;
        }
        GameObject yeni = Instantiate(engelPrefab);
        engelHavuzu.Add(yeni);
        return yeni;
    }

    public void EngelGeriAl(GameObject engel)
    {
        engel.SetActive(false);
        gecenEngelSayisi++;
        ZorlukArttir();
    }

    void SpawnBaslat()
    {
        gecenEngelSayisi = 0;
        spawnCoroutine = StartCoroutine(EngelUretDongusu());
    }

    void SpawnDurdur()
    {
        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);
    }

    IEnumerator EngelUretDongusu()
    {
        yield return new WaitForSeconds(1.5f);
        while (true)
        {
            EngelUret();
            yield return new WaitForSeconds(veri.spawnInterval);
        }
    }

    void EngelUret()
    {
        float boslukY = Random.Range(veri.minGapY, veri.maxGapY);
        
        GameObject engel = HavuzdanEngelAl();
        engel.GetComponent<ObstacleController>().veri = veri;
        engel.GetComponent<ObstacleController>().Sifirla(new Vector3(spawnX, boslukY, 0));
        
        if (Random.value < 0.7f)
        {
            if (Random.value < 0.5f)
            {
                GameObject tahta = Instantiate(
                    tahtaBlokPrefab,
                    new Vector3(spawnX, boslukY, 0),
                    Quaternion.identity
                );
                tahta.GetComponent<WoodBlock>().hiz = veri.moveSpeed;
            }
            else
            {
                EnemyPool.Instance.DusmanYerlestir(
                    new Vector3(spawnX, boslukY, 0),
                    veri
                );
            }
        }
        
    }

    void ZorlukArttir()
    {
        if (gecenEngelSayisi == 0) return;
        if (gecenEngelSayisi % veri.scoreThreshold == 0)
        {
            veri.moveSpeed = Mathf.Min(
                veri.moveSpeed + veri.speedIncreasePerScore,
                veri.maxMoveSpeed
            );
        }
    }
}