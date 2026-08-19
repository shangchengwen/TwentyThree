using System.Collections;
using System.Collections.Generic;
using UnityEngine;


interface IProgramToInterfaceMove
{
    void Move(int distance);
}


public class ProgramToInterfaceDemo : MonoBehaviour
{
    public GameObject cube1;
    public GameObject cube2;
    IProgramToInterfaceMove _cube2Move;
    // Start is called before the first frame update
    void Start()
    {
        // 面向对象
        cube1.AddComponent<ProgramToInterfaceControlCub>(); 
        // 面向接口
        _cube2Move = cube2.AddComponent<ProgramToInterfaceControlCubInterface>(); 
        
        // 作为当前的类 只要知道接口的方法 就可以调用接口的方法
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            cube1.GetComponent<ProgramToInterfaceControlCub>().Move(10);
            _cube2Move.Move(10);
        }
    }
}
