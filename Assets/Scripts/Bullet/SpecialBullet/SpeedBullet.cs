using UnityEngine;

namespace Bullet
{
    public class SpeedBullet : BaseBullet
    {
        [SerializeField] private float startVelocity;
        [SerializeField] private float startSpeedMultiplier;

        protected override void StartDash()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity * startSpeedMultiplier, ForceMode.VelocityChange);
        }

        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.Acceleration);
        }
    }
}