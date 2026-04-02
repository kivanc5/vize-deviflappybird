using UnityEngine;
using System.Collections.Generic;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance;

    public GameObject mermiPrefab;  
    public int havuzBoyutu = 10;    
    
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
            GameObject mermi = Instantiate(mermiPrefab);
            mermi.SetActive(false); 
            havuz.Add(mermi);
        }
    }
    
    public void MermiFirlat(Vector3 konum)
    {
        foreach (GameObject mermi in havuz)
        {
            if (!mermi.activeInHierarchy) 
            {
                mermi.transform.position = konum;
                mermi.SetActive(true);
                return; 
            }
        }
        GameObject yeniMermi = Instantiate(mermiPrefab, konum, Quaternion.identity);
        havuz.Add(yeniMermi);
    }
    
    public void MermiGeriAl(GameObject mermi)
    {
        mermi.SetActive(false); 
    }
}