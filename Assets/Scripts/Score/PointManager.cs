using System;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace Score
{
    public class PointManager : MonoBehaviour
    {
        
        [SerializeField] private TextMeshProUGUI pointText;
        public static float Score;

        void Update()
        {
            pointText.text = ($"スコア:{Score}");
        }
        public void Start()
        {
            Score = 0;
        }

        public void AddPoint(float cardPoint)
        {
            Score += cardPoint;
            Debug.Log(cardPoint);
        }
    }
}