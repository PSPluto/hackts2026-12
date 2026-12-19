using System;
using System.Net.Mime;
using UnityEngine;

namespace Card
{
    [RequireComponent(typeof(BoxCollider), typeof(SpriteRenderer),typeof(Rigidbody))]
    public class Card : MonoBehaviour
    {
        [SerializeField] private Rigidbody rb;
        [SerializeField] private BoxCollider coxCol;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private CardData cardData;

        private void OnEnable()
        {
            throw new NotImplementedException();
        }
    }
}