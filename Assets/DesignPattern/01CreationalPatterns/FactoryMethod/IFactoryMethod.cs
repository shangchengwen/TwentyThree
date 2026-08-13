using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 抽象产品接口
public interface IFactoryMethodProduct
{
    GameObject InstantiateObject(Vector3 position);
    string ProductName { get; }
}

// 抽象工厂
public interface IFactoryMethodFactory
{
    IFactoryMethodProduct CreateProduct();
}


public class FactoryMethodFactoryCube : IFactoryMethodFactory
{
    public IFactoryMethodProduct CreateProduct()
    {
        return new FactoryMethodProductCube();
    }
}

public class FactoryMethodFactorySphere : IFactoryMethodFactory
{
    public IFactoryMethodProduct CreateProduct()
    {
        return new FactoryMethodProductSphere();
    }
}


