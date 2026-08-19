using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 访问者接口
interface IVisitor
{
    void Visit(Circle circle);
    void Visit(Rectangle rect);
}

// 2. 可访问元素接口
interface IShape
{
    void Accept(IVisitor visitor);
}

// 3. 具体元素
class Circle : IShape
{
    public float Radius;
    public void Accept(IVisitor visitor) => visitor.Visit(this);
}

class Rectangle : IShape
{
    public float Width, Height;
    public void Accept(IVisitor visitor) => visitor.Visit(this);
}

// 4. 具体访问者（计算面积）
class AreaVisitor : IVisitor
{
    public void Visit(Circle c) => Debug.Log($"圆的面积: {3.14 * c.Radius * c.Radius}");
    public void Visit(Rectangle r) => Debug.Log($"矩形的面积: {r.Width * r.Height}");
}

public class VisitorDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<IShape> shapes = new List<IShape> { new Circle { Radius = 5 }, new Rectangle { Width = 4, Height = 6 } };
        AreaVisitor visitor = new AreaVisitor();
        foreach (var shape in shapes)
            shape.Accept(visitor);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
