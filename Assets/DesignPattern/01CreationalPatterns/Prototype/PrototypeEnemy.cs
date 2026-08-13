using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPrototype<T>
{
    T Clone(CloneType type);  // 克隆自己
}

public enum CloneType
{
    Shallow,  // 浅拷贝：共享引用
    Deep      // 深拷贝：完全独立
}

public class PrototypeEnemy : MonoBehaviour, IPrototype<PrototypeEnemy>
{
    public string enemyName;
    public float hp;
    public float speed;
    public float attack;
    public Color skinColor;
    public GameObject weapon;

    // 实现克隆方法
    public PrototypeEnemy Clone(CloneType type = CloneType.Deep)
    {
        // 1. 实例化 GameObject（Unity 标准方式）
        GameObject newGO = Instantiate(this.gameObject);
        PrototypeEnemy newEnemy = newGO.GetComponent<PrototypeEnemy>();

        // 2. 复制所有字段（深拷贝引用类型）
        newEnemy.enemyName = this.enemyName;
        newEnemy.hp = this.hp;
        newEnemy.speed = this.speed;
        newEnemy.attack = this.attack;
        newEnemy.skinColor = this.skinColor;

        // 3. 处理引用类型：深拷贝武器（如果需要独立实例）
        if (this.weapon != null)
            newEnemy.weapon = Instantiate(this.weapon);
        else
            newEnemy.weapon = null;

        // 根据类型处理引用
        if (type == CloneType.Deep)
        {
            newEnemy.weapon = Instantiate(this.weapon);  // 深拷贝
        }
        else
        {
            newEnemy.weapon = this.weapon;  // 浅拷贝：共享同一个武器
        }

        return newEnemy;
    }

    // 添加一个展示方法
    public void ShowInfo()
    {
        Debug.Log($"👾 {enemyName} | HP:{hp} | 速度:{speed} | 攻击:{attack} | 颜色:{skinColor}");
    }
}
