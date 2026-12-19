using UnityEngine;

namespace Bullet
{
    public class PhysicsBullet : BaseBullet
    {
        [SerializeField] private float startVelocity = 1f;
        [SerializeField] private float bulletMass = 1f;

        protected override void StartDash()
        {
            _rb.mass = bulletMass;
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }
        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * Time.fixedDeltaTime, ForceMode.Acceleration);
        }
    }
}