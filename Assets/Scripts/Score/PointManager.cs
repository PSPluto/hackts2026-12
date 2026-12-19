using System;
using UnityEngine;

namespace Score
{
    public class PointManager : MonoBehaviour
    {
        public static float Score;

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