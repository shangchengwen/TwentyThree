using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DecoratorDemo : MonoBehaviour
{
    void Start()
    {
        // 1. 基础角色
        IDecoratorPlayer player = new BasePlayer();
        Debug.Log($"基础: {player.GetDescription()}");
        Debug.Log($"  HP: {player.GetHp()}, 攻击: {player.GetAttack()}, 防御: {player.GetDefense()}");
        // 输出：基础角色
        // HP: 100, 攻击: 10, 防御: 5
        
        // 2. 穿头盔
        player = new HelmetDecorator(player);
        Debug.Log($"\n穿头盔: {player.GetDescription()}");
        Debug.Log($"  HP: {player.GetHp()}, 攻击: {player.GetAttack()}, 防御: {player.GetDefense()}");
        // 输出：基础角色 + 头盔
        // HP: 120, 攻击: 10, 防御: 10
        
        // 3. 再穿铠甲
        player = new ArmorDecorator(player);
        Debug.Log($"\n再穿铠甲: {player.GetDescription()}");
        Debug.Log($"  HP: {player.GetHp()}, 攻击: {player.GetAttack()}, 防御: {player.GetDefense()}");
        // 输出：基础角色 + 头盔 + 铠甲
        // HP: 170, 攻击: 10, 防御: 30
        
    }
}
