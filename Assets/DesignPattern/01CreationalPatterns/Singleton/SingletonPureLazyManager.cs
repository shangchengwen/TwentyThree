using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingletonPureLazyManager : SingletonPureLazy<SingletonPureLazyManager>
{
    // 构造必须protected/private，禁止外部new
    protected SingletonPureLazyManager() { }

    public void Test()
    {
        UnityEngine.Debug.Log("懒汉单例");
    }
}

