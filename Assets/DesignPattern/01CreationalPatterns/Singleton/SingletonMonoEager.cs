using UnityEngine;

/// <summary>
/// 【饿汉式】
/// Mono单例（不推荐用于MonoBehaviour，仅作学习）
/// 静态构造函数会在类第一次被引用时立刻创建实例
/// 风险时机：有可能在Unity引擎未就绪时执行，报错！
/// 当第一次代码里写 SingletonMonoEager （哪怕不访问.Instance），静态构造就跑，此时如果不在游戏主线生命周期，new GameObject直接报错。
/// 例如private static GameManager _temp = null;：赋值，会触发类型加载，触发静态构造！
/// </summary>
/// <typeparam name="T"></typeparam>
public class SingletonMonoEager<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    // 静态构造函数：CLR加载这个类的时候自动执行，饿汉核心
    static SingletonMonoEager()
    {
        // 警告！这里如果引擎还没初始化，new GameObject会报错
        GameObject go = new GameObject($"[{typeof(T).Name}]");
        _instance = go.AddComponent<T>();
    }

    public static T Instance
    {
        get
        {
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this as T;
        DontDestroyOnLoad(gameObject);
    }

    protected virtual void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public static bool HasInstance => _instance != null;
}