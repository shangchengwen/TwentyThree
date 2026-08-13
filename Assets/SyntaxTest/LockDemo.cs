using UnityEngine;
using System.Threading;

public class LockDemo : MonoBehaviour
{
    private static int _count = 0;
    private static readonly object _lockObj = new object();

    private Thread t1;
    private Thread t2;

    void Start()
    {
        _count = 0;

        t1 = new Thread(Work);
        t2 = new Thread(Work);

        t1.Start();
        t2.Start();

        // ❌删掉Join！不能主线程等待
        // t1.Join();
        // t2.Join();
    }

    void Update()
    {
        // Update主线程轮询，判断线程是否结束
        if (t1 != null && t2 != null && !t1.IsAlive && !t2.IsAlive)
        {
            Debug.Log($"最终结果：{_count}，预期应该是2000");
            // 置空，避免反复打印
            t1 = null;
            t2 = null;
        }
    }

    void Work()
    {
        for (int i = 0; i < 1000; i++)
        {
            //lock (_lockObj)
            {
                _count++;
            }
            Thread.Sleep(10);
        }
    }
}