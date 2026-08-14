using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 复杂子系统（一堆类）
class CPU { public void Start() { } }
class Memory { public void Load() { } }
class HardDrive { public void Read() { } }

// 2. 外观（简化一切）
class ComputerFacade
{
    CPU cpu = new CPU();
    Memory memory = new Memory();
    HardDrive drive = new HardDrive();

    public void StartComputer()
    {
        cpu.Start();
        memory.Load();
        drive.Read();
        Debug.Log("电脑启动完成！");
    }
}

public class FacadeDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 使用外观模式，无需了解内部细节
        ComputerFacade computer = new ComputerFacade();
        computer.StartComputer();  // ✅ 一键启动！
    }

    // Update is called once per frame
    void Update()
    {

    }
}
