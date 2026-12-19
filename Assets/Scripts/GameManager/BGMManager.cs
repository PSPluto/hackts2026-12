using System;
using UnityEngine;

namespace GameManager
{
    public class BGMManager : MonoBehaviour
    {
        [SerializeField] private AudioClip bgmClip;
        private void Start()
        {
            AudioManager.Instance.PlayGameBGM(bgmClip);
        }
    }
}