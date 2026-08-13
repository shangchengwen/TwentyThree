using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//  工厂方法   创建单一产品，重点在于将单个产品的创建延迟到子类。	
//  抽象工厂   创建产品族（多个相关产品），重点在于保证整族产品的一致性。

public class AbstractFactoryDemo : MonoBehaviour
{
    private IAbstractFactory currentFactory;
    // Start is called before the first frame update
    void Start()
    {
        // 只需改变这一行，即可切换整套风格
        currentFactory = new CartoonFactory();  // 卡通风格
        // currentFactory = new RealisticFactory(); // 写实风格

        // 统一创建整套产品
        ICubeProduct cubeProduct = currentFactory.CreateCube();
        GameObject cube = cubeProduct.CreateCube(new Vector3(-2, 0, 0));

        ISphereProduct sphereProduct = currentFactory.CreateSphere();
        GameObject sphere = sphereProduct.CreateSphere(new Vector3(2, 0, 0));
    }

}
