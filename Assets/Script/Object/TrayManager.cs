using UnityEngine;

public class TrayManager : MonoBehaviour
{
    public float spacing = 1.2f;   // khoảng cách giữa các tray
    public bool alignOnStart = true;

    void Start()
    {
        if (alignOnStart)
            AlignTrays();
    }

    public void AlignTrays()
    {
        int count = transform.childCount;

        // lấy chiều cao tray từ sprite đầu
        SpriteRenderer sr = transform.GetChild(0).GetComponent<SpriteRenderer>();
        float trayHeight = sr.bounds.size.y;

        float step = trayHeight + spacing;

        // tray trên cùng
        float startY = (count - 1) * step * 0.5f;

        for (int i = 0; i < count; i++)
        {
            Transform tray = transform.GetChild(i);
            Vector3 pos = tray.position;
            pos.y = startY - i * step;
            tray.position = pos;
        }
    }
}
