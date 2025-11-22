using UnityEngine;
using UnityEngine.UI;

public class WorldHealthBar : MonoBehaviour
{
    [SerializeField] Vector3 offset = new Vector3(0, 1f, 0);
    [SerializeField] Vector2 size = new Vector2(1.5f, 0.2f);
    [SerializeField] Color fillColor = new Color(0.2f, 0.8f, 0.2f);
    [SerializeField] Color bgColor = new Color(0.6f, 0f, 0f);

    Health health;
    Canvas canvas;
    Image bg;
    Image fill;
    Camera cam;

    void Awake()
    {
        health = GetComponent<Health>();
        cam = Camera.main;

        GameObject cObj = new GameObject("HealthBarCanvas");
        cObj.transform.SetParent(transform);
        canvas = cObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        CanvasScaler scaler = cObj.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;

        RectTransform cRect = cObj.GetComponent<RectTransform>();
        cRect.sizeDelta = size;
        cRect.localPosition = offset;

        GameObject bgObj = new GameObject("BG");
        bgObj.transform.SetParent(cObj.transform);
        bg = bgObj.AddComponent<Image>();
        bg.color = bgColor;
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0);
        bgRect.anchorMax = new Vector2(1, 1);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(cObj.transform);
        fill = fillObj.AddComponent<Image>();
        fill.color = fillColor;
        RectTransform fRect = fillObj.GetComponent<RectTransform>();
        fRect.anchorMin = new Vector2(0, 0);
        fRect.anchorMax = new Vector2(0, 1);
        fRect.offsetMin = Vector2.zero;
        fRect.offsetMax = new Vector2(size.x, 0);
    }

    void LateUpdate()
    {
        if (health == null || canvas == null) return;
        float ratio = Mathf.Clamp01((float)health.Current / Mathf.Max(1, health.Max));
        RectTransform fRect = fill.rectTransform;
        fRect.anchorMax = new Vector2(ratio, 1);
        if (cam == null) cam = Camera.main;
        if (cam != null) canvas.transform.rotation = cam.transform.rotation;
    }
}