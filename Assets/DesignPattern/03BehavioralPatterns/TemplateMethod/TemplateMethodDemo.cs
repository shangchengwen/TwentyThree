using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 通过点击按钮，创建不同的图片，展示模板方法模式
// 不同的图片类，实现了不同的点击行为
// 模版方法模式 方便扩展创建新的点击行为的图片

// 使用设计模式主要在于判断分析哪些是变化的，哪些是不变的

public class TemplateMethodDemo : MonoBehaviour
{
    [SerializeField] private Canvas _canvas;
    [SerializeField] private GameObject _image;

    private Transform _panel;

    void Awake()
    {
        Dictionary<string, ClickActionMode> _btnModeMap = new Dictionary<string, ClickActionMode>()
        {
            { "CreateLegacyImageChangeColor", ClickActionMode.ChangeColor },
            { "CreateLegacyImageRotate45Degree", ClickActionMode.Rotate45Degree },
        };

        // 采用了模板方法模式，点击后执行不同的行为
        Dictionary<string, System.Action> _btnCreateMap = new Dictionary<string, System.Action>()
        {
            { "CreateImageChangeColor", () => CreateImage<TemplateMethodImageChangeColor>() },
            { "CreateImageRotate45Degree", () => CreateImage<TemplateMethodImageRotate45Degree>() },
        };

        _panel = _canvas.transform.Find("Panel");
        if (_panel == null)
        {
            Debug.LogError("找不到Panel！检查Canvas下节点名称");
            return;
        }

        Button[] allBtns = _canvas.GetComponentsInChildren<Button>(includeInactive: true);
        foreach (var btn in allBtns)
        {
            string btnName = btn.gameObject.name;
            if (_btnModeMap.TryGetValue(btnName, out var mode))
            {
                btn.onClick.AddListener(() => CreateLegacyImage(mode));
                Debug.Log($"绑定按钮:{btnName} -> {mode}");
            }
            if (_btnCreateMap.TryGetValue(btnName, out var action))
            {
                btn.onClick.AddListener(() => action());
            }
        }
    }

    private void CreateImage<T>() where T : MonoBehaviour
    {
        GameObject obj = Instantiate(_image);
        obj.AddComponent<T>();
        obj.transform.SetParent(_panel, false);
        obj.transform.localPosition = Vector3.zero;
    }

    private void CreateLegacyImage(ClickActionMode actionMode)
    {
        GameObject legacyImage = Instantiate(_image);
        TemplateMethodLegacyImage comp = legacyImage.AddComponent<TemplateMethodLegacyImage>();
        comp.ClickActionMode = actionMode;
        legacyImage.transform.SetParent(_panel, false);
        legacyImage.transform.localPosition = Vector3.zero;
    }
}
