using UnityEngine;

namespace Bullet
{
    public class HeavyBullet : BaseBullet
    {
        [SerializeField] private float startVelocity = 25f;
        [SerializeField] private float GravityScale = 2f;
        
        protected override void StartDash()
        {
            
            _rb.AddForce(gameObject.transform.forward * startVelocity, ForceMode.VelocityChange);
        }

        protected override void OnMove()
        {
            _rb.useGravity = false;
            Vector3 gravity = Physics.gravity * GravityScale;
            _rb.AddForce(Vector3.forward * (startVelocity * Time.fixedDeltaTime) + gravity, ForceMode.Acceleration);
        }
    }
}