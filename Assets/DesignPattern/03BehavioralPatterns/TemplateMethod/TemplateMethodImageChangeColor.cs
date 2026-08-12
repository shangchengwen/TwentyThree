using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TemplateMethodImageChangeColor : TemplateMethodImage
{
    private Color[] _colorList = new Color[]
    {
        Color.white, Color.red, Color.green, Color.blue, Color.yellow
    };

    private int _colorIndex = 0;

    protected override void OnClickExecute()
    {
        DoChangeColor();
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
}
