using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FactoryMethodProductCube : MonoBehaviour, IFactoryMethodProduct
{
    public string ProductName => "FactoryCube";

    public GameObject InstantiateObject(Vector3 position)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = position;
        cube.name = ProductName;
        // 可以在这里添加Cube特有的逻辑，比如增加刚体
        // cube.AddComponent<Rigidbody>();
        return cube;
    }

}
