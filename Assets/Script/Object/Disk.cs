using UnityEngine;
using DG.Tweening;

public class Disk : MonoBehaviour
{
    public int requiredCount = 5;
    public float moveDistance = 2f;
    public float moveTime = 0.4f;

    private bool moved = false;
    Tween moveTween;
    void MoveAndDisappear()
    {
        moveTween?.Kill();

        moveTween = transform.DOMoveX(
            transform.position.x + moveDistance,
            moveTime
        )
        .SetEase(Ease.InOutQuad)
        .OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    public void AddItem(Transform item)
    {
        item.SetParent(transform);

        if (transform.childCount >= requiredCount && !moved)
        {
            moved = true;
            MoveAndDisappear();
        }
    }

}
