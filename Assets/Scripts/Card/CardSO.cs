using Bullet;
using UnityEngine;

namespace Card
{
    [CreateAssetMenu(fileName = "newCardSO", menuName = "新しいカードを作成", order = 0)]
    public class CardSO : ScriptableObject
    {
        [field:SerializeField] public BaseBullet bulletPrefab{get ;private set;}
    }
}