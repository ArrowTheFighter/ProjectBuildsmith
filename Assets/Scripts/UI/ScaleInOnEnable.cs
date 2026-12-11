using UnityEngine;
using DG.Tweening;

public class ScaleInOnEnable : MonoBehaviour
{
    [SerializeField] float duration = 0.3f;
    [SerializeField] Ease tweenEase = Ease.OutBack;
    Vector2 startScale;
    void Awake()
    {
        if (TryGetComponent(out RectTransform rectTransform))
        {
            startScale = rectTransform.localScale;
        }
    }

    void OnEnable()
    {
        if(TryGetComponent(out RectTransform rectTransform))
        {
            
            rectTransform.localScale = Vector2.zero;
            rectTransform.DOScale(startScale,duration).SetEase(tweenEase);
        }
    }
}
