using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PowerCounter : MonoBehaviour
{
    public Text amountText;
    public RectTransform icon;

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        amountText.text = PlayerProfile.OwnedShields.ToString();
    }

    public void PunchIcon()
    {
        icon.DOKill(true);
        icon.DOPunchScale(Vector3.one * 0.35f, 0.25f, 6, 0.5f).SetUpdate(true).SetLink(icon.gameObject);
    }
}
