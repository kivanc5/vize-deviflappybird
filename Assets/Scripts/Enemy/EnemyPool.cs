using UnityEngine;
using System.Collections.Generic;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance;

    public GameObject dusmanPrefab;
    public int havuzBoyutu = 5;

    private List<GameObject> havuz = new List<GameObject>();

    void Awake()
    {
        Instance = this;
        HavuzuDoldur();
    }

    void HavuzuDoldur()
    {
        for (int i = 0; i < havuzBoyutu; i++)
        {
            GameObject dusman = Instantiate(dusmanPrefab);
            dusman.SetActive(false);
            havuz.Add(dusman);
        }
    }

    public void DusmanYerlestir(Vector3 konum, ObstacleData veri)
    {
        foreach (GameObject dusman in havuz)
        {
            if (!dusman.activeInHierarchy)
            {
                dusman.transform.position = konum;
                Enemy e = dusman.GetComponent<Enemy>();
                e.veri = veri;
                e.hiz = veri.moveSpeed; 
                dusman.SetActive(true);
                return;
            }
        }

        GameObject yeni = Instantiate(dusmanPrefab, konum, Quaternion.identity);
        Enemy yeniE = yeni.GetComponent<Enemy>();
        yeniE.veri = veri;
        yeniE.hiz = veri.moveSpeed;
        havuz.Add(yeni);
    }

    public void DusmanGeriAl(GameObject dusman)
    {
        dusman.SetActive(false);
    }
}