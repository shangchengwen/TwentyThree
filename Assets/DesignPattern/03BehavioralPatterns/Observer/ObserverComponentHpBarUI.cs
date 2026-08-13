using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObserverComponentHpBarUI : MonoBehaviour, IObserver
{
    public void OnHpChanged(int currentHp)
    {
        Debug.Log($"【血条UI更新】当前血量：{currentHp}");
    }
}
