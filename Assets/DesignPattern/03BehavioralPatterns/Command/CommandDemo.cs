using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 1. 命令接口
interface ICommand
{
    void Execute();
    void Undo();
}

// 2. 具体命令
class LightOnCommand : ICommand
{
    private Light _light;
    public LightOnCommand(Light light) => _light = light;
    public void Execute() => _light.On();
    public void Undo() => _light.Off();
}

class LightOffCommand : ICommand
{
    private Light _light;
    public LightOffCommand(Light light) => _light = light;
    public void Execute() => _light.Off();
    public void Undo() => _light.On();
}

// 3. 接收者
class Light
{
    public void On() => Debug.Log("💡 灯亮了");
    public void Off() => Debug.Log("💡 灯灭了");
}

// 4. 命令管理器
class RemoteControl
{
    private ICommand _command;

    public void SetCommand(ICommand cmd) => _command = cmd;
    public void PressButton() => _command.Execute();
    public void PressUndo() => _command.Undo();
}

public class CommandDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 5. 使用
        Light light = new Light();
        RemoteControl remote = new RemoteControl();

        remote.SetCommand(new LightOnCommand(light));
        remote.PressButton();  // 灯亮了

        remote.SetCommand(new LightOffCommand(light));
        remote.PressButton();  // 灯灭了

        remote.PressUndo();    // 灯亮了（撤销了关灯命令）
    }

    // Update is called once per frame
    void Update()
    {

    }
}
