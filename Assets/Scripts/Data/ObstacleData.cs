using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleData", menuName = "Game/ObstacleData")]
public class ObstacleData : ScriptableObject
{
    [Header("Engel Hareketi")]
    public float moveSpeed = 3f;           
    public float spawnInterval = 2f;       

    [Header("Boru Aralığı")]
    public float minGapY = -1.5f;         
    public float maxGapY = 1.5f;          
    public float gapSize = 3f;            

    [Header("Zorluk Artışı")]
    public float speedIncreasePerScore = 0.1f;  
    public int   scoreThreshold = 5;             
    public float maxMoveSpeed = 8f;              
    [Header("Düşman")]
    public float enemySpawnChance = 0.3f;  
    public float enemyMoveSpeed = 2f;      
    public int   enemyHealth = 1;          
    [Header("Tahta Blok")]
    public float woodBlockSpawnChance = 0.4f; 
}