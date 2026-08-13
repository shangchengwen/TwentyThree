

using UnityEngine;

public class SingletonPureEagerManager : SingletonPureEager<SingletonPureEagerManager>
{
    // 必须protected/private构造，不能public
    protected SingletonPureEagerManager() { }

    public void Print()
    {
        UnityEngine.Debug.Log("饿汉单例");
    }
}
