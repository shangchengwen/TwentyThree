using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObserverComponentHpLogger : MonoBehaviour, IObserver
{
    public void OnHpChanged(int currentHp)
    {
        Debug.Log($"【日志记录】玩家血量变成 {currentHp}");
    }
}
