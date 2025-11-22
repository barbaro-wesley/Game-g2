using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamagePopup : MonoBehaviour
{
    public static void Show(Transform target, int amount)
    {
        if (target == null) return;
        GameObject go = new GameObject("DamagePopup");
        go.transform.SetParent(target);
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1.5f, 0.5f);
        rt.localPosition = new Vector3(0, 1.2f, 0);

        GameObject tObj = new GameObject("Text");
        tObj.transform.SetParent(go.transform);
        Text text = tObj.AddComponent<Text>();
        RectTransform tr = text.rectTransform;
        tr.anchorMin = new Vector2(0.5f, 0.5f);
        tr.anchorMax = new Vector2(0.5f, 0.5f);
        tr.sizeDelta = new Vector2(150, 40);
        tr.anchoredPosition = Vector2.zero;
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.font = f;
        text.text = "-" + amount.ToString();
        text.color = Color.red;
        text.alignment = TextAnchor.MiddleCenter;

        DamagePopup dp = go.AddComponent<DamagePopup>();
        dp.StartCoroutine(dp.AnimateAndDestroy(go));
    }

    IEnumerator AnimateAndDestroy(GameObject go)
    {
        float t = 0f;
        Transform tr = go.transform;
        Vector3 start = tr.localPosition;
        while (t < 0.6f)
        {
            t += Time.deltaTime;
            tr.localPosition = start + new Vector3(0, t * 0.5f, 0);
            yield return null;
        }
        Destroy(go);
    }
}