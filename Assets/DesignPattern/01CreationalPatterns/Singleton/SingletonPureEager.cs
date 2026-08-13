using System;

/// <summary>
/// 饿汉式纯C#单例，不依赖MonoBehaviour
/// 类被访问时就直接创建实例，天然线程安全
/// </summary>
/// <typeparam name="T">子类类型</typeparam>
public class SingletonPureEager<T> where T : class
{
    // 静态字段，类初始化时直接实例化
    private static readonly T _instance;

    public static T Instance => _instance;

    // 静态构造函数，CLR保证只执行一次
    static SingletonPureEager()
    {
        _instance = Activator.CreateInstance<T>();
    }

    // 保护构造，禁止外部直接new
    protected SingletonPureEager()
    {
    }
}




