using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 备忘录（保存状态）
class Memento
{
    public int Health { get; private set; }
    public int Gold { get; private set; }

    public Memento(int health, int gold)
    {
        Health = health;
        Gold = gold;
    }
}

// 2. 发起者（玩家）
class Player
{
    public int Health = 100;
    public int Gold = 0;

    public Memento Save() => new Memento(Health, Gold);

    public void Restore(Memento m)
    {
        Health = m.Health;
        Gold = m.Gold;
        Debug.Log($"恢复：HP={Health} 金币={Gold}");
    }
}

// 3. 管理者
class Game
{
    private Player _player = new Player();
    private Stack<Memento> _history = new Stack<Memento>();

    public void Save() => _history.Push(_player.Save());
    public void Load() => _player.Restore(_history.Pop());
}

public class MementoDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 4. 使用
        Game game = new Game();
        game.Save();  // 存档

        // 玩家玩游戏...
        // 受伤、捡金币...

        game.Load();  // 读档回到之前状态
    }

    // Update is called once per frame
    void Update()
    {

    }
}
