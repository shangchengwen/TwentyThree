using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 享元对象（共享资源）
class BulletStyle
{
    public string color;  // 共享属性
    public BulletStyle(string c) { color = c; }
}

// 2. 享元工厂（创建和缓存）
class StyleFactory
{
    public Dictionary<string, BulletStyle> cache = new Dictionary<string, BulletStyle>();

    public BulletStyle GetStyle(string color)
    {
        if (!cache.ContainsKey(color))
        {
            cache[color] = new BulletStyle(color);
            Debug.Log($"创建 {color} 风格");
        }
        return cache[color];
    }
}

// 3. 轻量级对象（只存外部状态）
class Bullet
{
    BulletStyle style;  // 引用享元
    public int x, y;    // 外部状态（独立）

    public Bullet(BulletStyle s, int x, int y)
    {
        style = s;
        this.x = x;
        this.y = y;
    }

    public void Display()
    {
        Debug.Log($"子弹在 ({x},{y}) 颜色: {style.color}");
    }
}

public class FlyweightDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 4. 使用
        StyleFactory factory = new StyleFactory();

        List<Bullet> bullets = new List<Bullet>();
        for (int i = 0; i < 1000; i++)
        {
            string color = i % 3 == 0 ? "红" : "蓝";
            BulletStyle style = factory.GetStyle(color);  // ✅ 共享风格
            bullets.Add(new Bullet(style, i, i * 2));
        }

        // ✅ 1000颗子弹只使用了2种风格
        Debug.Log($"缓存风格数: {factory.cache.Count}");  // 输出: 2
    }

    // Update is called once per frame
    void Update()
    {

    }
}
