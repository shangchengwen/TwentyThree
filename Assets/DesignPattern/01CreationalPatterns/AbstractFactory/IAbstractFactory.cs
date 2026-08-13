// 抽象工厂：定义创建整套产品族的接口
using UnityEngine;

public interface IAbstractFactory
{
    ICubeProduct CreateCube();
    ISphereProduct CreateSphere();
}

// 抽象产品：Cube
public interface ICubeProduct
{
    GameObject CreateCube(Vector3 pos);
}

// 抽象产品：Sphere
public interface ISphereProduct
{
    GameObject CreateSphere(Vector3 pos);
}