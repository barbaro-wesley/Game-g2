using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenMessage : MonoBehaviour
{
    static ScreenMessage instance;
    Canvas canvas;
    Text text;

    public static void Show(string message, Color color, float duration = 2f)
    {
        if (instance == null)
        {
            GameObject go = new GameObject("ScreenMessageCanvas");
            instance = go.AddComponent<ScreenMessage>();
            instance.canvas = go.AddComponent<Canvas>();
            instance.canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
            GameObject tObj = new GameObject("Text");
            tObj.transform.SetParent(go.transform);
            instance.text = tObj.AddComponent<Text>();
            instance.text.alignment = TextAnchor.MiddleCenter;
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            instance.text.font = f;
            RectTransform rt = instance.text.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(600, 100);
            rt.anchoredPosition = Vector2.zero;
        }
        instance.StopAllCoroutines();
        instance.text.text = message;
        instance.text.color = color;
        instance.StartCoroutine(instance.HideAfter(duration));
    }

    IEnumerator HideAfter(float s)
    {
        yield return new WaitForSeconds(s);
        if (text != null) text.text = "";
    }
}