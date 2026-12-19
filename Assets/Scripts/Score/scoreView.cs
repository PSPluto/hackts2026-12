using System;
using Score;
using TMPro;
using UnityEngine;

public class scoreView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tmp;
    private void Start()
    {
        tmp.text = PointManager.Score.ToString();
    }
}
