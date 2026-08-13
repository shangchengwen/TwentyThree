using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FactoryMethodFactoryCube : IFactoryMethodFactory
{
    public IFactoryMethodProduct CreateProduct()
    {
        return new FactoryMethodProductCube();
    }
}
