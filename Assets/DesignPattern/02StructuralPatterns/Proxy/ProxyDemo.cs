using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProxyDemo : MonoBehaviour
{
    void Start()
    {
        // 没有用代理模式，直接加载所有图片  内存占用大
        List<HighResImage> _images = new List<HighResImage>();
        for (int i = 0; i < 100; i++)
        {
            _images.Add(new HighResImage($"photo_{i}.jpg"));
        }

        ShowPhoto(_images, 0);
        ShowPhoto(_images, 5);
        ShowPhoto(_images, 0);


        // ✅ 创建100个图片代理（几乎不占内存）
        List<IImage> proxyImages = new List<IImage>();
        for (int i = 0; i < 100; i++)
        {
            proxyImages.Add(new ProxyImage($"photo_{i}.jpg"));
        }
        Debug.Log("✅ 100个图片代理创建完成，内存占用 ~100KB");
        
        // ✅ 只有用户点击时才加载
        ShowProxyPhoto(proxyImages, 0);   // 只加载第1张
        ShowProxyPhoto(proxyImages, 5);   // 只加载第6张
        ShowProxyPhoto(proxyImages, 0);   // 第1张已加载，直接显示
    }

    void ShowPhoto(List<HighResImage> images,int index)
    {
        Debug.Log($"\n--- 查看第 {index} 张图片 ---");
        images[index].Display();
    }

    void ShowProxyPhoto(List<IImage> images, int index)
    {
        Debug.Log($"\n--- 查看第 {index} 张图片 ---");
        images[index].Display();
    }


}

public class HighResImage
{
    private string _fileName;
    
    public HighResImage(string fileName)
    {
        _fileName = fileName;
        LoadImage();  // ❌ 创建时就加载，很慢！
    }
    
    private void LoadImage()
    {
        Debug.Log($"📥 正在加载高清图片: {_fileName} (10MB)...");
        // 模拟加载耗时
        System.Threading.Thread.Sleep(1000);
        Debug.Log($"✅ 加载完成: {_fileName}");
    }
    
    public void Display()
    {
        Debug.Log($"🖼️ 显示图片: {_fileName}");
    }
}
