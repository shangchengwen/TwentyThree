using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 挂载到Image上，鼠标拖拽移动
/// </summary>

public abstract class TemplateMethodImageDrag : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private RectTransform _rect;
    private Vector2 _offset;

    void Awake()
    {
        _rect = GetComponent<RectTransform>();
        Image img = GetComponent<Image>();
        if(img != null)
        {
            img.raycastTarget = true;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 把屏幕鼠标坐标转成Canvas本地坐标，计算偏移
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _rect.parent as RectTransform, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector2 localMousePos);

        _offset = localMousePos - _rect.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _rect.parent as RectTransform, 
            eventData.position, 
            eventData.pressEventCamera, 
            out Vector2 localMousePos);

        _rect.anchoredPosition = localMousePos - _offset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        
    }
}
