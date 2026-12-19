using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Bullet
{
    [RequireComponent(typeof(Rigidbody),typeof(SphereCollider))]
    public class BaseBullet : MonoBehaviour
    
    
    {
        [SerializeField] protected Rigidbody _rb = new Rigidbody();
        [SerializeField] protected SphereCollider _sphereCollider = new SphereCollider();
        [FormerlySerializedAs("_score")]
        [Header("Score")]
        [SerializeField,Tooltip("当たった時のスコア")] protected float score = 1000f;
        [SerializeField,Tooltip("2つ以上の標的に当たった時のスコア倍率")] protected float scoreMultiplier = 1.25f;
        
        // == Events
        private void Start()
        {
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            StartDash();
        }
        private void FixedUpdate()
        {
            OnMove();
        }

        // == Method
        protected virtual void StartDash()
        {
        }
        protected virtual void OnMove()
        {
        }
        protected virtual void OnCollisionEnter(Collision collision)
        {
            AddPoint(collision);
        }

        private void AddPoint(Collision col)
        {
            if (col.gameObject.CompareTag("Card"))
            {
                var n = col.gameObject.GetComponent<Card.Card>();
                n.Setpoint(score);
                score += score * scoreMultiplier;
            }
            else
            {
                score = score * scoreMultiplier;
            }
        }
        
    }
}