using System.Collections.Generic;
using UnityEngine;

namespace Card
{
    public class CardInventoryUI : MonoBehaviour
    {
        private int selectedIndex = 0;
        [SerializeField] private CardView cardView;
        [SerializeField] private Canvas canvas;
        
        

        public void UpdateUI(List<CardData> cardList)
        {
            foreach (var card in cardList)
            {
                CardView view = Instantiate(cardView, canvas.transform);
                view.SetView(card);
            }
        }
    }
}