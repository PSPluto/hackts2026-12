using System;
using Card;
using UnityEngine;

public class CardCollectArea : MonoBehaviour
{
    [SerializeField] private BoxCollider collectArea;
    [SerializeField] private CardInventory inventory;
    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Card"))return;
        var cardObj = other.GetComponent<Card.Card>();
        cardObj.GetCard(inventory);
        cardObj.CardDestroy();


    }
}
