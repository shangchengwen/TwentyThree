using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 如果要新增一种武器（比如匕首），必须修改 Attack() 方法
public class StrategyLegacyPlayer : MonoBehaviour
{
    public enum WeaponType { Sword, Bow, Staff }
    public WeaponType currentWeapon;

    public void Attack()
    {
        switch (currentWeapon)
        {
            case WeaponType.Sword:
                Debug.Log("⚔️ 挥剑攻击！伤害 30，范围 2米");
                // 播放剑的动画
                // 生成剑的剑气特效
                // 检测近战范围内的敌人
                break;
                
            case WeaponType.Bow:
                Debug.Log("🏹 射箭攻击！伤害 20，射程 20米");
                // 播放拉弓动画
                // 生成箭矢预制体
                // 箭矢飞行逻辑
                break;
                
            case WeaponType.Staff:
                Debug.Log("🔮 释放魔法！伤害 40，爆炸半径 5米");
                // 播放施法动画
                // 生成魔法爆炸特效
                // 检测爆炸范围内所有敌人
                break;
        }
    }
}
