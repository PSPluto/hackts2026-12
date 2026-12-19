using Card;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    private int _index;
    [SerializeField]private Image uiImage;
    [SerializeField]private TextMeshProUGUI nameText;
    [SerializeField]private TextMeshProUGUI descText;

    public void SetView(CardData card)
    {
        uiImage.sprite = card.CardSprite;
        nameText.text = card.CardName;
        descText.text = card.CardDescription;
    }
}
