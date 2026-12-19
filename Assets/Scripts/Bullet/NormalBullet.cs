using Particle;
using UnityEngine;

namespace Bullet
{
    public class NormalBullet : BaseBullet
    {
        [SerializeField] private float startVelocity = 1f;
        [SerializeField] private ParticleSystem particlePrefab;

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
            ParticleManager.Instance.PlayDestroyParticle(gameObject.transform.position,  particlePrefab);
        }
    }
}