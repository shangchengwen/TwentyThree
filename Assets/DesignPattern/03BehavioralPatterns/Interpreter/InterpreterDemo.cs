using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 表达式接口
interface IExpr
{
    int Interpret(Dictionary<string, int> context);
}

// 2. 数字
class Number : IExpr
{
    int value;
    public Number(int v) => value = v;
    public int Interpret(Dictionary<string, int> context) => value;
}

// 3. 变量
class Variable : IExpr
{
    string name;
    public Variable(string n) => name = n;
    public int Interpret(Dictionary<string, int> context) => context[name];
}

// 4. 加法
class Add : IExpr
{
    IExpr left, right;
    public Add(IExpr l, IExpr r) { left = l; right = r; }
    public int Interpret(Dictionary<string, int> context)
        => left.Interpret(context) + right.Interpret(context);
}

public class InterpreterDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 5. 使用
        var context = new Dictionary<string, int> { { "x", 10 }, { "y", 20 } };
        IExpr expr = new Add(new Variable("x"), new Number(5));
        int result = expr.Interpret(context);  // 10 + 5 = 15
        Debug.Log(result);  // 15

        // ✅ 复杂表达式组合
        IExpr expr2 = new Add(new Variable("x"), new Add(new Variable("y"), new Number(3)));
        int result2 = expr2.Interpret(context);  // 10 + (20 + 3) = 33
        Debug.Log(result2);  // 33
    }

    // Update is called once per frame
    void Update()
    {

    }
}
