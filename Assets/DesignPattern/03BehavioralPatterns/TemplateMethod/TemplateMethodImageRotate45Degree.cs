using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TemplateMethodImageRotate45Degree : TemplateMethodImage
{
    protected override void OnClickExecute()
    {
        DoRotate45();
    }

    /// <summary>
    /// 累加旋转45度，每次点击多转45°
    /// </summary>
    private void DoRotate45()
    {
        transform.localRotation *= Quaternion.Euler(0,0,45);
    }
}
