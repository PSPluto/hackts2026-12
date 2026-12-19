using System.Collections.Generic;
using UnityEngine;

namespace Card
{
    public class CardInventoryUI : MonoBehaviour
    {
        private int selectedIndex = 0;

        public void UpdateUI(List<CardData> cardList)
        {
            foreach (var card in cardList)
            {
                Debug.Log(card.name);
            }
        }
    }
}