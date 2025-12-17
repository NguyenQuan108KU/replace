using UnityEngine;
using DG.Tweening;
using System.Linq;
using System.Collections.Generic;

public class Tray : MonoBehaviour
{
    public float spacing = 0.2f;      // khoảng cách giữa item
    public float moveTime = 0.2f;
    public GameObject diskPrefab;
    public Transform diskTransform;
    public float shrinkTime = 0.3f;
    public float itemToDiskTime = 0.5f;

    public void CheckMatch()
    {
        // lấy tất cả item trong tray
        DragItem[] items = GetComponentsInChildren<DragItem>();

        // nhóm theo NAME
        var groups = items.GroupBy(i => i.gameObject.name);

        foreach (var g in groups)
        {
            if (g.Count() >= 5)
            {
                MoveToCenter(g.Take(5).ToList());
                return;
            }
        }
    }

    void MoveToCenter(List<DragItem> items)
    {
        DragItem center = items[2];
        Vector3 centerPos = center.transform.position;

        float startX = -(items.Count - 1) * spacing * 0.5f;

        Sequence seq = DOTween.Sequence();

        for (int i = 0; i < items.Count; i++)
        {
            Vector3 target =
                centerPos + new Vector3(startX + i * spacing, 0, 0);

            seq.Join(
                items[i].transform.DOMove(target, moveTime)
                    .SetEase(Ease.OutBack)
            );
        }

        // 🔥 sau khi tụ xong → spawn disk
        seq.OnComplete(() =>
        {
            SpawnDisk(items, centerPos);
        });
    }
    void SpawnDisk(List<DragItem> items, Vector3 pos)
    {
        GameObject diskObj =
            Instantiate(diskPrefab, diskTransform.position, Quaternion.identity);

        Disk disk = diskObj.GetComponent<Disk>();

        int finished = 0;

        foreach (var item in items)
        {
            item.transform.DOMove(disk.transform.position, itemToDiskTime)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    disk.AddItem(item.transform);

                    finished++;

                    // khi item cuối cùng vào disk
                    if (finished >= items.Count)
                    {
                        Disappear();
                    }
                });
        }
    }

    public void Disappear()
    {
        transform.DOKill();

        transform.DOScale(Vector3.zero, shrinkTime)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                Destroy(gameObject);
            });
    }
}
