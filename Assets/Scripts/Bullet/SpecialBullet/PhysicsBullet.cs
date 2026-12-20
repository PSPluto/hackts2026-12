using Particle;
using UnityEngine;

namespace Bullet
{
    public class PhysicsBullet : BaseBullet
    {
        [SerializeField] private float startVelocity = 1f;
        [SerializeField] private float bulletMass = 1f;
        [SerializeField] private GameObject particlePrefab;

        protected override void StartDash()
        {
            _rb.mass = bulletMass;
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }
        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * Time.fixedDeltaTime, ForceMode.Acceleration);
        }

        protected override void OnCollisionEnter(Collision collision)
        {
            if(!collision.gameObject.CompareTag("Card"))return;

            ParticleManager.Instance.PlayParticle(  particlePrefab,gameObject.transform.position);
            
            base.OnCollisionEnter(collision);

        }
    }
}