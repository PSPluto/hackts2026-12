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
        public void PlayParticle(GameObject particlePrefab, Vector3 position, float DestroyTime = 0)
        {
            GameObject particle = Instantiate(particlePrefab ,position,  Quaternion.identity);
            if(DestroyTime == 0) return;
            Destroy(particle, DestroyTime);
        }
    }
}