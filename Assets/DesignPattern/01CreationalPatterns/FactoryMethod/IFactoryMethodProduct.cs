using UnityEngine;

// 抽象产品接口
public interface IFactoryMethodProduct
{
    GameObject InstantiateObject(Vector3 position);
    string ProductName { get; }
}
