using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//  接口定义 可以接收哪些通知
//  观察者实现接口 当发生通知了要做什么
//  被观察者 Subject（主题）  要有注册和取消注册观察者的方法 
//  List<IObserver> _observers = new List<IObserver>(); 要有一个List保存所有观察者，在事件发生时触发调用所有观察者的OnHpChanged方法


// ---------------------- 1. 观察者接口 IObserver ----------------------
/// <summary>观察者：接收通知</summary>
public interface IObserver
{
    /// <summary>收到更新通知</summary>
    void OnHpChanged(int currentHp);
}

// ---------------------- 2.被观察者 Subject（主题） ----------------------
/// <summary>玩家血量，被观察对象</summary>
public class PlayerSubject
{
    //保存所有观察者
    private List<IObserver> _observers = new List<IObserver>();
    private int _hp;

    public int Hp
    {
        get => _hp;
        set
        {
            _hp = value;
            // 状态发生变化，通知所有观察者
            NotifyObservers();
        }
    }

    // 订阅：添加观察者
    public void AddObserver(IObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    // 取消订阅：移除观察者
    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
    }

    // 广播通知所有观察者
    private void NotifyObservers()
    {
        foreach (var obs in _observers)
        {
            obs.OnHpChanged(_hp);
        }
    }
}


public class ObserverDemo : MonoBehaviour
{
    private PlayerSubject _player;

    void Start()
    {
        _player = new PlayerSubject();

        //拿到两个观察者组件
        ObserverComponentHpBarUI hpBar = GetComponent<ObserverComponentHpBarUI>();
        ObserverComponentHpLogger logger = GetComponent<ObserverComponentHpLogger>();

        // 订阅（注册观察者）
        _player.AddObserver(hpBar);
        _player.AddObserver(logger);

        // 修改血量 → 自动通知所有观察者，不需要手动调用UI、日志
        _player.Hp = 100;
        _player.Hp = 50;
        _player.Hp = 20;

        //取消其中一个观察者
        _player.RemoveObserver(logger);
        _player.Hp = 10;
    }
}
