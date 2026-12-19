using UnityEngine;

namespace Bullet
{
    public class NormalBullet : BaseBullet
    {
        [SerializeField] private float startVelocity = 1f;

        protected override void StartDash()
        {
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }
        protected override void OnMove()
        {
            _rb.AddForce(gameObject.transform.forward * Time.fixedDeltaTime, ForceMode.Acceleration);
        }
    }
}