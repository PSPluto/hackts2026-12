using System;
using UnityEngine;

namespace Particle
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance;
        
        [SerializeField] private ParticleSystem particle;

        private void Awake()
        {
            if(Instance is not null) return;
            Instance = this;
        }

        //TODO : パーティクル生成
        public void PlayParticle(Vector3 transformPosition, ParticleSystem particlePrefab)
        {
            ParticleSystem instance = Instantiate(particlePrefab, transformPosition, Quaternion.identity);
            particle.Play();
        }
    }
}