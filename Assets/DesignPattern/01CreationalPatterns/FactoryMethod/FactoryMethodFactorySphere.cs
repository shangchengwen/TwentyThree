using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FactoryMethodFactorySphere : IFactoryMethodFactory
{
    public IFactoryMethodProduct CreateProduct()
    {
        return new FactoryMethodProductSphere();
    }
}
