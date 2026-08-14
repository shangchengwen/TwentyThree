using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 如果不用桥接模式
// 3 种角色 × 3 种武器 = 9 个子类
// 10 种角色 × 10 种武器 = 100 个子类
// 新增一种武器 → 所有角色都要新增子类

// 1. 武器接口（实现）
interface IWeapon
{
    void Attack();
}

class Sword : IWeapon
{
    public void Attack() => Debug.Log("挥剑");
}

class Staff : IWeapon
{
    public void Attack() => Debug.Log("施法");
}

// 2. 角色抽象（抽象）
abstract class Character
{
    protected IWeapon weapon;  // ✅ 桥梁

    public Character(IWeapon w) { weapon = w; }
    public void Attack() { weapon.Attack(); }  // ✅ 委托给武器
}

class Warrior : Character
{
    public Warrior(IWeapon w) : base(w) { }
}

public class BridgeDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 3. 使用
        Character warrior = new Warrior(new Sword());
        warrior.Attack();  // 输出：挥剑

        warrior = new Warrior(new Staff());  // ✅ 轻松切换
        warrior.Attack();  // 输出：施法
    }

    // Update is called once per frame
    void Update()
    {

    }
}
