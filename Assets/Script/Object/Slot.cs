using UnityEngine;

public class Slot : MonoBehaviour
{
    public Transform anchor;
    public DragItem currentItem;

    public bool IsEmpty()
    {
        return currentItem == null;
    }

    public void SetItem(DragItem item)
    {
        currentItem = item;
    }
}
