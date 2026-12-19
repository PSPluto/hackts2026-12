using Bullet;
using UnityEngine;

namespace Card
{
    [CreateAssetMenu(fileName = "newCardSO", menuName = "新しいカードを作成", order = 0)]
    public class CardData : ScriptableObject
    {
        [field:SerializeField] public Sprite CardSprite { get;private set;}
        [field:SerializeField] public string CardName { get;private set;}
        [field:SerializeField] public string CardDescription { get;private set;}
        [field:SerializeField] public BaseBullet BulletPrefab{ get;private set;}
        
        [Header("物理設定")]
        [field:SerializeField] public float Mass{ get;private set;}
        
    }
}