using System.Collections.Generic;
using UnityEngine;

namespace Card
{
    public class CardInventory : MonoBehaviour
    {
        [SerializeField] private CardInventoryUI ui;
        private List<CardData> _cardList = new List<CardData>();
        
        public void AddCard(CardData card)
        {
            _cardList.Add(card);
            ui.UpdateUI(_cardList);
        }

        public CardData UseCard()
        {
            var index = ui.selectedIndex;
            var ret = _cardList[index];
            RemoveCard(index);
            return ret;
        }

        public void RemoveCard(int index)
        {
            _cardList.RemoveAt(index);
            ui.UpdateUI(_cardList);
        }

        public int GetCountList()
        {
            return _cardList.Count;
        }
    }
}