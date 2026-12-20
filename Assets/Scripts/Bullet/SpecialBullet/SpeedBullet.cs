using Particle;
using UnityEngine;

namespace Bullet
{
    public class SpeedBullet : BaseBullet
    {
        [SerializeField] private float startVelocity;
        [SerializeField] private float startSpeedMultiplier;
        [SerializeField] private GameObject particlePrefab ;

        protected override void StartDash()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity * startSpeedMultiplier, ForceMode.VelocityChange);
        }

        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.Acceleration);
        }

        protected override void OnCollisionEnter(Collision collision)
        {
            if(!collision.gameObject.CompareTag("Card"))return;

            ParticleManager.Instance.PlayParticle(  particlePrefab, gameObject.transform.position);
            base.OnCollisionEnter(collision);
        }
    }
}