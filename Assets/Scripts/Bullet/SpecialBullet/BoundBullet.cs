using Particle;
using UnityEngine;

namespace Bullet
{
    public class BoundBullet : BaseBullet
    {
        [SerializeField] private float startVelocity;
        [SerializeField] private GameObject particlePrefab;

        [Header("*** bounce settings ***")]
        [SerializeField] private int boundLimit;
        [SerializeField] private float minSpeed;
        [SerializeField] private float maxSpeed;
        [SerializeField, Range(0f, 1f)] private float randomAngle = 0.5f;
        
        private int boundCount;

        protected override void StartDash()
        {
            boundCount = 0;
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }

        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.Acceleration);
        }

        protected override void OnCollisionEnter(Collision collision)
        {
            if (boundCount >= boundLimit)
                return;
            
            boundCount++;
            
            Vector3 normal = collision.contacts[0].normal;

            Vector3 randomDir = (normal + Random.insideUnitSphere * randomAngle).normalized;

            if (Vector3.Dot(randomDir, normal) < 0f)
            {
                randomDir = -randomDir;
            }

            float bounceSpeed = Random.Range(minSpeed, maxSpeed);
            
            _rb.AddForce(randomDir * bounceSpeed, ForceMode.VelocityChange);
            
            if(!collision.gameObject.CompareTag("Card"))return;
            ParticleManager.Instance.PlayParticle(  particlePrefab,gameObject.transform.position);
            base.OnCollisionEnter(collision);
        }
    }
}