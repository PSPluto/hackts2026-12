using System;
using System.Net.Mime;
using UnityEngine;
using UnityEngine.Serialization;
using Particle;

namespace Card
{
    public class Card : MonoBehaviour
    {
        [SerializeField] private Rigidbody rb;
        [SerializeField] private BoxCollider boxCol;
        [SerializeField] private CardData cardData;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private ParticleSystem particlePrefab;
        [Header("ポイント")] [SerializeField] private float pointMultiply;
        public float Point;
        
        private void OnEnable()
        {
            if (cardData is null) throw new NullReferenceException("CardData が nullです");
            
            _spriteRenderer.sprite = cardData.CardSprite;
            rb.mass = cardData.Mass;
        }

        public void CardDestroy()
        {
            ParticleManager.Instance.PlayParticle(this.gameObject.transform.position, particlePrefab);
            Destroy(gameObject);
        }

        public void GetCard(CardInventory inventory)
        {
            inventory.AddCard(cardData);
        }

        public void Setpoint(float bulletPoint)
        {
            Point = bulletPoint * pointMultiply;
        }

        public float GetPoint()
        {
            return Point;
        }
    }
}