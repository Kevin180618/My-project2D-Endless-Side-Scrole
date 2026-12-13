using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CoinCounter : MonoBehaviour
{
    public Text amountText;
    public RectTransform icon;

    private int currentAmount;
    private Tween countTween;

    public void Show(int amount)
    {
        countTween?.Kill();
        SetAmount(amount);
    }

    public void CountTo(int amount, float duration, float delay = 0f)
    {
        countTween?.Kill();
        countTween = DOTween.To(() => currentAmount, SetAmount, amount, duration)
            .SetDelay(delay)
            .SetEase(Ease.OutQuad)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void PunchIcon()
    {
        icon.DOKill(true);
        icon.DOPunchScale(Vector3.one * 0.35f, 0.2f, 6, 0.5f).SetUpdate(true).SetLink(icon.gameObject);
    }

    void SetAmount(int amount)
    {
        currentAmount = amount;
        amountText.text = amount.ToString();
    }
}
