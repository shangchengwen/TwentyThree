using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public abstract class TemplateMethodImage : TemplateMethodImageDrag, IPointerClickHandler
{
    // 模板方法：点击后执行，由配置决定行为
    public void OnPointerClick(PointerEventData e) => OnClickExecute();
    protected abstract void OnClickExecute();

    private float _rotateDuration = 1f;

    void Start()
    {
        StartCoroutine(RotateOneCircleCoroutine(_rotateDuration));
    }

    private IEnumerator RotateOneCircleCoroutine(float duration)
    {
        RectTransform rt = transform as RectTransform;
        if (rt == null) yield break;

        float elapsed = 0f;
        float startZ = rt.localEulerAngles.z;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float currentZ = startZ + 360f * t;
            rt.localEulerAngles = new Vector3(0, 0, currentZ);
            yield return null;
        }
        rt.localEulerAngles = new Vector3(0, 0, startZ + 360f);
    }
}