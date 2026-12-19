using System.Collections.Generic;
using UnityEngine;

namespace Card
{
    public class CardInventory : MonoBehaviour
    {
        private List<CardData> _cardList = new List<CardData>();
        
        public void AddCard(CardData card)
        {
            _cardList.Add(card);
        }

        public CardData UseCard(int index)
        {
            var ret = _cardList[index];
            _cardList.RemoveAt(index);
            
            return ret;
        }
    }
}