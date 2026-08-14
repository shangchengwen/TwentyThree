using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 1️⃣ 中介者接口
public interface IAirTrafficControl
{
    void RegisterAirplane(Airplane plane);
    void RequestLanding(string flightNumber);
    void RequestTakeoff(string flightNumber);
}

// 2️⃣ 具体中介者（塔台）
public class AirTrafficControl : IAirTrafficControl
{
    private List<string> _landingQueue = new List<string>();
    private List<string> _airplanes = new List<string>();
    
    public void RegisterAirplane(Airplane plane)
    {
        _airplanes.Add(plane.flightNumber);
        Debug.Log($"📋 {plane.flightNumber} 已注册到塔台");
    }
    
    public void RequestLanding(string flightNumber)
    {
        Debug.Log($"🛬 [{flightNumber}] 请求降落");
        
        // 检查跑道是否可用
        if (_landingQueue.Count == 0)
        {
            Debug.Log($"✅ 跑道空闲，{flightNumber} 允许降落");
            _landingQueue.Add(flightNumber);
        }
        else
        {
            Debug.Log($"⏳ 跑道繁忙，{flightNumber} 进入等待队列");
            _landingQueue.Add(flightNumber);
        }
        
        // 通知所有飞机
        NotifyAllAirplanes($"{flightNumber} 正在降落");
    }
    
    public void RequestTakeoff(string flightNumber)
    {
        Debug.Log($"🛫 [{flightNumber}] 请求起飞");
        NotifyAllAirplanes($"{flightNumber} 正在起飞");
    }
    
    private void NotifyAllAirplanes(string message)
    {
        Debug.Log($"📢 塔台广播: {message}");
        // 实际场景中，通过消息系统通知所有飞机
    }
}

// 3️⃣ 飞机（只认识塔台）
public class Airplane
{
    public string flightNumber;
    private IAirTrafficControl _tower;  // ✅ 只认识塔台
    
    public Airplane(string flightNumber, IAirTrafficControl tower)
    {
        this.flightNumber = flightNumber;
        _tower = tower;
        _tower.RegisterAirplane(this);  // 注册到塔台
    }
    
    public void RequestLanding()
    {
        _tower.RequestLanding(flightNumber);  // ✅ 只告诉塔台
    }
    
    public void RequestTakeoff()
    {
        _tower.RequestTakeoff(flightNumber);  // ✅ 只告诉塔台
    }
}



public class MediatorDemo : MonoBehaviour
{
    void Start()
    {

        // 中介者中包含了处理逻辑 这一点区别于观察者模式中的通知机制

        // 如果没有中介者，所有飞机都需要直接通信，每个飞机都要持有其他飞机的引用

        // 创建塔台（中介者）
        IAirTrafficControl tower = new AirTrafficControl();
        
        // 创建飞机（都通过塔台）
        Airplane ca101 = new Airplane("CA101", tower);
        Airplane mu202 = new Airplane("MU202", tower);
        Airplane cz303 = new Airplane("CZ303", tower);
        
        Debug.Log("\n--- 飞机开始操作 ---\n");
        
        ca101.RequestLanding();   // CA101 请求降落
        mu202.RequestLanding();   // MU202 请求降落（排队）
        cz303.RequestTakeoff();   // CZ303 请求起飞
    }
}
