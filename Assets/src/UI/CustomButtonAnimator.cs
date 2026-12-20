using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class CustomButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private Animator animator;
    [SerializeField] private AudioClip btnSe;
    
    [Header("ボタンを押したときの処理")]
    public UnityEvent onClickAction;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (animator != null)
        {
            animator.SetBool("IsHover", true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (animator != null)
        {
            animator.SetBool("IsHover", false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (animator != null)
        {
            animator.SetTrigger("Push");
        }

        onClickAction?.Invoke();
    }
    public void ChangeScene(string sceneName)
    {
        AudioManager.Instance.PlayShotSE2D(btnSe);
        SceneTransitionManager.LoadScene(sceneName);
    }
}
