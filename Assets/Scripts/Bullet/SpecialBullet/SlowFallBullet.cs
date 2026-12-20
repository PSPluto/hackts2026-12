using Particle;
using UnityEngine;

namespace Bullet
{
    public class SlowFallBullet : BaseBullet
    {
        [SerializeField]  private float startVelocity;
        [SerializeField] private float GravityScale = 0.5f;
        [SerializeField] private GameObject particlePrefab;

        protected override void StartDash()
        {
            _rb.mass = 0.5f;
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }

        protected override void OnMove()
        {
            _rb.useGravity = false;
            Vector3 gravity = Physics.gravity * GravityScale;
            _rb.AddForce(Vector3.forward * (startVelocity * Time.fixedDeltaTime) + gravity, ForceMode.Acceleration);
        }

        protected override void OnCollisionEnter(Collision collision)
        {
            if(!collision.gameObject.CompareTag("Card"))return;

            ParticleManager.Instance.PlayParticle(  particlePrefab,gameObject.transform.position);
            base.OnCollisionEnter(collision);

        }
    }
}