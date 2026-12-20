using UnityEngine;
using System.Linq;
using Particle;

namespace Bullet
{
    public class BurstBullet : BaseBullet
    {
        [SerializeField] private float startVelocity;
        [SerializeField] private float ExproPower = 5000f;
        [SerializeField] private float ExproRadius = 5000f;
        [SerializeField] private GameObject particlePrefab;

        protected override void StartDash()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }

        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * Time.fixedDeltaTime, ForceMode.Acceleration);
        }

        protected override void OnCollisionEnter(Collision collision)
        {
            Collider[] Cards = Physics.OverlapSphere(gameObject.transform.position, 2f);
            var hitCard = Cards.Where(n => n.gameObject.CompareTag("Card"));
            foreach (var hit in hitCard)
            {
                var hitRb = hit.gameObject.GetComponent<Rigidbody>();
                hitRb.AddExplosionForce(ExproPower, collision.GetContact(0).point, ExproRadius);
            }
            if(!collision.gameObject.CompareTag("Card"))return;
            ParticleManager.Instance.PlayParticle(particlePrefab,gameObject.transform.position);
            base.OnCollisionEnter(collision);

        }
    }
}