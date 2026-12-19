using System;
using Card;
using Score;
using UnityEngine;

public class CardCollectArea : MonoBehaviour
{
    [SerializeField] private BoxCollider collectArea;
    [SerializeField] private CardInventory inventory;
    [SerializeField] private PointManager pointManager;
    
    [SerializeField] private AudioClip SoundLevel1;
    [SerializeField] private float level2Threshold = 200;
    [SerializeField] private AudioClip SoundLevel2;
    [SerializeField] private float level3Threshold = 300;
    [SerializeField] private AudioClip SoundLevel3;
    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Card"))return;
        var cardObj = other.GetComponent<Card.Card>();
        cardObj.GetCard(inventory);
        var cardPoint = cardObj.GetPoint();
        pointManager.AddPoint(cardPoint);

        if (cardPoint <= level2Threshold)
        {
            AudioManager.Instance.PlayShotSE(SoundLevel1, transform.position);
        }
        else
        {
            if (cardPoint <= level3Threshold)
            {
                AudioManager.Instance.PlayShotSE(SoundLevel2, transform.position);
            }
            else
            {
                AudioManager.Instance.PlayShotSE(SoundLevel3, transform.position);
            }
        }
        cardObj.CardDestroy();
    }
}
