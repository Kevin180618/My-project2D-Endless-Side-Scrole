using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CoinFlyEffect : MonoBehaviour
{
    public CoinCounter counter;
    public Sprite coinSprite;

    [Header("Coin burst")]
    public float coinSize = 64f;
    public float burstRadius = 170f;
    public float burstTime = 0.3f;
    public float flyTime = 0.55f;
    public float stagger = 0.04f;

    [Header("Single coin")]
    public float popTime = 0.12f;
    public float singleFlyTime = 0.4f;

    private Stack<Image> freeCoins = new Stack<Image>();

    public void PlayBurst(Vector3 startPosition, int coinCount, int newAmount)
    {
        for (int i = 0; i < coinCount; i++)
            BurstCoin(startPosition, i * stagger);

        float countTime = Mathf.Max(0.3f, (coinCount - 1) * stagger);
        counter.CountTo(newAmount, countTime, burstTime + flyTime);
    }

    public void PlaySingle(Vector3 startPosition, int newAmount)
    {
        Image coin = GetCoin(startPosition);
        Transform coinTransform = coin.transform;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(coinTransform.DOScale(1.2f, popTime).SetEase(Ease.OutBack));
        sequence.Append(coinTransform.DOMove(counter.icon.position, singleFlyTime).SetEase(Ease.InQuad));
        sequence.Join(coinTransform.DOScale(0.8f, singleFlyTime).SetEase(Ease.InQuad));
        sequence.SetLink(coin.gameObject);
        sequence.OnComplete(() =>
        {
            CoinReachedCounter(coin);
            counter.Show(newAmount);
        });
    }

    void BurstCoin(Vector3 startPosition, float waitTime)
    {
        Image coin = GetCoin(startPosition);
        Transform coinTransform = coin.transform;

        float canvasScale = transform.lossyScale.x;
        Vector3 randomOffset = Random.insideUnitCircle * burstRadius * canvasScale;

        Sequence sequence = DOTween.Sequence();
        sequence.Append(coinTransform.DOMove(startPosition + randomOffset, burstTime).SetEase(Ease.OutCubic));
        sequence.Join(coinTransform.DOScale(1f, burstTime).SetEase(Ease.OutBack));
        sequence.AppendInterval(waitTime);
        sequence.Append(coinTransform.DOMove(counter.icon.position, flyTime).SetEase(Ease.InBack));
        sequence.Join(coinTransform.DOScale(0.7f, flyTime).SetEase(Ease.InQuad));
        sequence.SetUpdate(true);
        sequence.SetLink(coin.gameObject);
        sequence.OnComplete(() => CoinReachedCounter(coin));
    }

    void CoinReachedCounter(Image coin)
    {
        coin.gameObject.SetActive(false);
        freeCoins.Push(coin);
        counter.PunchIcon();
    }

    Image GetCoin(Vector3 position)
    {
        Image coin = freeCoins.Count > 0 ? freeCoins.Pop() : CreateCoin();
        coin.transform.position = position;
        coin.transform.localScale = Vector3.zero;
        coin.gameObject.SetActive(true);
        return coin;
    }

    Image CreateCoin()
    {
        GameObject coinObject = new GameObject("FlyingCoin", typeof(RectTransform));
        coinObject.layer = gameObject.layer;
        coinObject.transform.SetParent(transform, false);

        Image coin = coinObject.AddComponent<Image>();
        coin.sprite = coinSprite;
        coin.preserveAspect = true;
        coin.raycastTarget = false;
        coin.rectTransform.sizeDelta = new Vector2(coinSize, coinSize);
        return coin;
    }
}
