using System;

/// <summary>
/// 懒汉式纯C#单例，不依赖MonoBehaviour
/// 首次访问才创建实例，双重锁实现线程安全
/// </summary>
/// <typeparam name="T">子类类型</typeparam>
public class SingletonPureLazy<T> where T : class
{
    private static T _instance;
    private static readonly object _lockObj = new object();

    public static T Instance
    {
        get
        {
            // 第一层判断，避免每次进锁
            if (_instance == null)
            {
                lock (_lockObj)
                {
                    // 第二层判断，防止多线程等待锁后重复创建
                    if (_instance == null)
                    {
                        // Activator 是.NET 系统反射工具类，可运行时调用私有 / 保护构造动态创建对象，用来避开泛型 new () 约束。
                        _instance = Activator.CreateInstance<T>();
                    }
                }
            }
            return _instance;
        }
    }

    // 保护构造函数，禁止外部new
    protected SingletonPureLazy()
    {
    }
}



