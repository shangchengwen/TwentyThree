using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 卡通风格的具体产品
public class CartoonCube : ICubeProduct
{
    public GameObject CreateCube(Vector3 pos)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = pos;
        cube.GetComponent<Renderer>().material.color = Color.red; // 红色
        cube.name = "CartoonCube";
        return cube;
    }
}

public class CartoonSphere : ISphereProduct
{
    public GameObject CreateSphere(Vector3 pos)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = pos;
        sphere.GetComponent<Renderer>().material.color = Color.blue; // 蓝色
        sphere.name = "CartoonSphere";
        return sphere;
    }
}



// 卡通风格的具体工厂
public class CartoonFactory : IAbstractFactory
{
    public ICubeProduct CreateCube() => new CartoonCube();
    public ISphereProduct CreateSphere() => new CartoonSphere();
}
