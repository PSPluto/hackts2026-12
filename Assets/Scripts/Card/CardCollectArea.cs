using System;
using Card;
using Score;
using UnityEngine;

public class CardCollectArea : MonoBehaviour
{
    [SerializeField] private BoxCollider collectArea;
    [SerializeField] private CardInventory inventory;
    [SerializeField] private PointManager pointManager;
    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Card"))return;
        var cardObj = other.GetComponent<Card.Card>();
        cardObj.GetCard(inventory);
        var cardPoint = cardObj.GetPoint();
        pointManager.AddPoint(cardPoint);
        if(cardPoint < )
        
        
        cardObj.CardDestroy();
    }
}
