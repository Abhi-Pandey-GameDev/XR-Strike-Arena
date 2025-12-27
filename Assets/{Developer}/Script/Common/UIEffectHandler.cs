using UnityEngine;
using DG.Tweening;

public class UIEffectHandler : MonoBehaviour
{
    public float duration = 0.25f;
    public Vector3 panelClosedScale = Vector3.one * 0.85f;

    CanvasGroup canvasGroup;
    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OpenPanel()
    {
        gameObject.SetActive(true);

        rect.localScale = panelClosedScale;
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;

        rect.DOKill();
        canvasGroup.DOKill();

        rect.DOScale(1f, duration).SetEase(Ease.OutBack);

        DOTween.To(() => canvasGroup.alpha,
                   x => canvasGroup.alpha = x,
                   1f,
                   duration);
    }

    public void ClosePanel()
    {
        rect.DOKill();
        canvasGroup.DOKill();

        rect.DOScale(panelClosedScale, duration).SetEase(Ease.InBack);

        DOTween.To(() => canvasGroup.alpha,
                   x => canvasGroup.alpha = x,
                   0f,
                   duration)
            .OnComplete(() =>
            {
                canvasGroup.blocksRaycasts = false;
                canvasGroup.interactable = false;
                gameObject.SetActive(false);
            });
    }
}
