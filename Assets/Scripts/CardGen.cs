using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class CardGen : MonoBehaviour
{
    [SerializeField] private Card.Card[] cardPrefabs;
    [SerializeField] private Transform[] spawnPoints;

    private void Start()
    {
        Initialize();
        
    }
    
    private void Initialize(){
        foreach (var point in spawnPoints)
        {
            var randNum = Random.Range(0, cardPrefabs.Length);
            var obj = Instantiate(cardPrefabs[randNum], point.position, Quaternion.identity);
            obj.transform.SetParent(spawnPoints[randNum]);
        }
    }
}
