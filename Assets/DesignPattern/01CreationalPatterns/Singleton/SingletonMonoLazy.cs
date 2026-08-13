using UnityEngine;

/// <summary>
/// 【懒汉式】
/// Mono单例基类
/// 1.优先找场景已存在组件；没有则自动生成GameObject
/// 2.切换场景不销毁；自动剔除重复实例
/// 3.对象销毁时清空静态引用，防止内存泄漏
/// </summary>
/// <typeparam name="T">子类，必须继承MonoBehaviour</typeparam>
public class SingletonMonoLazy<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T _instance;

    // 锁对象，仅做防护；注意：Mono组件不能子线程创建，锁只防止多线程重复判断
    private static readonly object _lockObj = new object();

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lockObj)
                {
                    if (_instance == null)
                    {
                        // 场景查找
                        _instance = Object.FindObjectOfType<T>(includeInactive:true);

                        if (_instance == null)
                        {
                            GameObject go = new GameObject($"[{typeof(T).Name}]");
                            _instance = go.AddComponent<T>();
                        }
                    }
                }
            }
            return _instance;
        }
    }

    protected virtual void Awake()
    {
        // 场景已经摆了这个脚本组件，会走到这里
        lock (_lockObj)
        {
            if (_instance != null && _instance != this)
            {
                // 已经有实例，销毁重复物体
                Destroy(gameObject);
                return;
            }

            _instance = this as T;
            DontDestroyOnLoad(gameObject);
        }
    }

    protected virtual void OnDestroy()
    {
        lock (_lockObj)
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }

    /// <summary>
    /// 判断实例是否存在，不要通过 Instance!=null（会触发创建）
    /// </summary>
    public static bool HasInstance
    {
        get
        {
            lock (_lockObj)
            {
                return _instance != null;
            }
        }
    }
}