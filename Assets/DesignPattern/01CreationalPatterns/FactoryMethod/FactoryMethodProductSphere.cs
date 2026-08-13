using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FactoryMethodProductSphere : MonoBehaviour, IFactoryMethodProduct
{
    public string ProductName => "FactorySphere";

    public GameObject InstantiateObject(Vector3 position)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;
        sphere.name = ProductName;
        // 可以在这里添加Sphere特有的逻辑
        return sphere;
    }
}
