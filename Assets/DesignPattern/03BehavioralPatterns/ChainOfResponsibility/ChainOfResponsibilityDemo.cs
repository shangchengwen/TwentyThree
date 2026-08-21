using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 1. 处理器接口
interface IHandler
{
    void SetNext(IHandler next);
    int Handle(int request);
}

// 2. 基类
abstract class BaseHandler : IHandler
{
    private IHandler _next;
    public void SetNext(IHandler next) => _next = next;

    public virtual int Handle(int request)
    {
        int result = Process(request);
        return _next != null ? _next.Handle(result) : result;
    }

    protected abstract int Process(int request);
}

// 3. 具体处理器
class AddHandler : BaseHandler
{
    protected override int Process(int request) => request + 5;
}

class MultiplyHandler : BaseHandler
{
    protected override int Process(int request) => request * 2;
}

class SubHandler : BaseHandler
{
    protected override int Process(int request) => request - 3;
}

public class ChainOfResponsibilityDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        var add = new AddHandler();
        var mul = new MultiplyHandler();
        var sub = new SubHandler();

        add.SetNext(mul);
        mul.SetNext(sub);

        int result = add.Handle(10);  // 10 → +5 → *2 → -3 = 27
        Debug.Log(result);  // 输出: 27
    }

    // Update is called once per frame
    void Update()
    {

    }
}
