using UnityEngine;

public class GetPrize :  MonoBehaviour
{
    [SerializeField] private GameObject Prizes;
    [SerializeField] private GameObject GetArea;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == Prizes)
        {
            Debug.Log(collision.gameObject.name);
        }
    }
}
