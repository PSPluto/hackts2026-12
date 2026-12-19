using System;
using UnityEngine;

namespace Particle
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance;

        private void Awake()
        {
            if(Instance is not null) return;
            Instance = this;
        }

        //TODO : パーティクル生成
        public void PlayDestroyParticle(Vector3 transformPosition)
        {
            throw new NotImplementedException();
        }
    }
}