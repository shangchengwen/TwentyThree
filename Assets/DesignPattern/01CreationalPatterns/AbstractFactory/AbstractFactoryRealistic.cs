using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 写实风格的具体产品
public class RealisticCube : ICubeProduct
{
    public GameObject CreateCube(Vector3 pos)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = pos;
        cube.GetComponent<Renderer>().material.color = Color.gray; // 灰色
        cube.name = "RealisticCube";
        return cube;
    }
}

public class RealisticSphere : ISphereProduct
{
    public GameObject CreateSphere(Vector3 pos)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = pos;
        sphere.GetComponent<Renderer>().material.color = Color.yellow; // 金色
        sphere.name = "RealisticSphere";
        return sphere;
    }
}


// 写实风格的具体工厂
public class RealisticFactory : IAbstractFactory
{
    public ICubeProduct CreateCube() => new RealisticCube();
    public ISphereProduct CreateSphere() => new RealisticSphere();
}
