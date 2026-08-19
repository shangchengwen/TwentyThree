using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 1. 状态接口
interface IState
{
    void Handle();
}

// 2. 具体状态
class HappyState : IState
{
    public void Handle() => Debug.Log("😊 开心，唱歌");
}

class SadState : IState
{
    public void Handle() => Debug.Log("😢 难过，发呆");
}

// 3. 上下文
class Person
{
    private IState _state;

    public void SetState(IState state)
    {
        _state = state;
        Debug.Log($"切换状态: {state.GetType().Name}");
    }

    public void Act() => _state?.Handle();
}

public class StateDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Person person = new Person();
        person.SetState(new HappyState());
        person.Act();  // 输出：😊 开心，唱歌

        person.SetState(new SadState());
        person.Act();  // 输出：😢 难过，发呆
    }

    // Update is called once per frame
    void Update()
    {

    }
}
