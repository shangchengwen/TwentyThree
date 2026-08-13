using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FactoryMethodDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 直接调用Unity API创建Cube
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = new Vector3(-2, 0, 0);
        cube.name = "DirectCube";

        // 直接调用Unity API创建Sphere
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = new Vector3(2, 0, 0);
        sphere.name = "DirectSphere";

        // 当需要修改创建的Cube或Sphere的逻辑时，只需要修改工厂类，而不需要修改客户端代码

         // 使用Cube工厂创建
        IFactoryMethodFactory cubeFactory = new FactoryMethodFactoryCube();
        IFactoryMethodProduct cubeProduct = cubeFactory.CreateProduct();
        GameObject cubeProductInstance = cubeProduct.InstantiateObject(new Vector3(-2, 0, 0));

        // 使用Sphere工厂创建
        IFactoryMethodFactory sphereFactory = new FactoryMethodFactorySphere();
        IFactoryMethodProduct sphereProduct = sphereFactory.CreateProduct();
        GameObject sphereProductInstance = sphereProduct.InstantiateObject(new Vector3(2, 0, 0));
    }
}
