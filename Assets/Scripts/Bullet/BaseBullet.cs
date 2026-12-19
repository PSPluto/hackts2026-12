using System;
using UnityEngine;

namespace Bullet
{
    [RequireComponent(typeof(Rigidbody),typeof(SphereCollider))]
    public class BaseBullet : MonoBehaviour
    
    
    {
        [SerializeField] protected Rigidbody _rb = new Rigidbody();
        [SerializeField] protected SphereCollider _sphereCollider = new SphereCollider();
        
        // == Events
        private void Start()
        {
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
        }
    }
}