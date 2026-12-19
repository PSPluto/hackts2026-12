using System;
using UnityEngine;

public class CardCollectArea : MonoBehaviour
{
    [SerializeField] private BoxCollider collectArea;

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Card"))return;
        var cardObj = other.GetComponent<Card.Card>();
        
    }
}
