using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum ClickActionMode
{
    None,
    ChangeColor,     // 点击切换颜色
    Rotate45Degree   // 点击旋转45度
}

public class TemplateMethodLegacyImage : TemplateMethodImageDrag, IPointerClickHandler
{
    public ClickActionMode ClickActionMode;

    private Color[] _colorList = new Color[]
    {
        Color.white, Color.red, Color.green, Color.blue, Color.yellow
    };

    private int _colorIndex = 0;


    // 点击事件接口
    public void OnPointerClick(PointerEventData eventData)
    {
        OnClickExecute();
    }

    // 模板方法：点击后执行，由配置决定行为
    protected virtual void OnClickExecute()
    {
        switch (ClickActionMode)
        {
            case ClickActionMode.ChangeColor:
                DoChangeColor();
                break;
            case ClickActionMode.Rotate45Degree:
                DoRotate45();
                break;
            case ClickActionMode.None:
            default:
                break;
        }
    }

    /// <summary>
    /// 切换颜色
    /// </summary>
    private void DoChangeColor()
    {
        if (GetComponent<Image>() == null || _colorList == null || _colorList.Length == 0) return;
        _colorIndex = (_colorIndex + 1) % _colorList.Length;
        GetComponent<Image>().color = _colorList[_colorIndex];
    }

    /// <summary>
    /// 累加旋转45度，每次点击多转45°
    /// </summary>
    private void DoRotate45()
    {
        transform.localRotation *= Quaternion.Euler(0,0,45);
    }
}