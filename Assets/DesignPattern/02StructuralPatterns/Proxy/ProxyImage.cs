using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 图片的统一接口
public interface IImage
{
    void Display();
}

// 真实高清图片（加载很慢，占用内存大）
public class RealImage : IImage
{
    private string _fileName;
    
    public RealImage(string fileName)
    {
        _fileName = fileName;
    }
    
    // 加载图片（重操作）
    private void LoadImage()
    {
        Debug.Log($"📥 正在加载高清图片: {_fileName} (10MB)...");
        System.Threading.Thread.Sleep(1000);  // 模拟加载
        Debug.Log($"✅ 加载完成: {_fileName}");
    }
    
    public void Display()
    {
        LoadImage();  // 显示时加载
        Debug.Log($"🖼️ 显示图片: {_fileName}");
    }
}

public class ProxyImage : IImage
{
    private string _fileName;
    private RealImage _realImage;  // 真正的图片（延迟加载）
    
    public ProxyImage(string fileName)
    {
        _fileName = fileName;
        Debug.Log($"📌 创建图片代理: {_fileName} (占用 1KB)");
    }
    
    public void Display()
    {
        // ✅ 只有真正需要显示时才加载
        if (_realImage == null)
        {
            Debug.Log($"🔄 代理触发加载真实图片...");
            _realImage = new RealImage(_fileName);
        }
        
        _realImage.Display();
    }
}
