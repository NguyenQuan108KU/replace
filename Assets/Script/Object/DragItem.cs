using UnityEngine;
using DG.Tweening;

public class DragItem : MonoBehaviour
{
    private static DragItem currentDrag;

    private Vector3 offset;
    private Vector3 startPos;
    private Transform startParent;
    private Camera cam;
    private Tween tween;
    private SpriteRenderer sr;

    private void Awake()
    {
        cam = Camera.main;
        sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TryPick();
        }

        if (Input.GetMouseButton(0) && currentDrag == this)
        {
            Drag();
        }

        if (Input.GetMouseButtonUp(0) && currentDrag == this)
        {
            Drop();
        }
    }

    void TryPick()
    {
        Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);

        Collider2D[] hits = Physics2D.OverlapPointAll(mouseWorld);

        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject)
            {
                currentDrag = this;

                tween?.Kill();
                startPos = transform.position;
                startParent = transform.parent;

                offset = transform.position - (Vector3)mouseWorld;
                sr.sortingOrder = 10;
                return;
            }
        }
        
    }


    void Drag()
    {
        Vector3 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        transform.position = mouseWorld + offset;
    }

    void Drop()
    {
        sr.sortingOrder = 0;
        currentDrag = null;

        Slot slot = FindNearestSlot();
        if (slot != null && slot.IsEmpty())
            Snap(slot);
        else
            Return();
    }

    void Snap(Slot slot)
    {
        // xoá item khỏi slot cũ
        Slot oldSlot = startParent ? startParent.GetComponent<Slot>() : null;
        if (oldSlot != null)
            oldSlot.SetItem(null);

        transform.SetParent(slot.transform);

        tween = transform.DOMove(slot.anchor.position, 0.25f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                slot.SetItem(this);

                // 🔥 báo tray kiểm tra
                Tray tray = slot.GetComponentInParent<Tray>();
                if (tray != null)
                    tray.CheckMatch();
            });
    }



    void Return()
    {
        transform.SetParent(startParent);
        tween = transform.DOMove(startPos, 0.2f);
    }


    Slot FindNearestSlot()
    {
        Slot[] slots = FindObjectsOfType<Slot>();
        float min = 1f;
        Slot best = null;

        foreach (var s in slots)
        {
            if (s.anchor == null) continue;

            float d = Vector2.Distance(transform.position, s.anchor.position);
            if (d < min)
            {
                min = d;
                best = s;
            }
        }
        return best;
    }
}
