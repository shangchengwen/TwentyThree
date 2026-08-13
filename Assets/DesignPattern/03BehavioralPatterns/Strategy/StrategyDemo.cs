using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StrategyDemo : MonoBehaviour
{
    StrategyLegacyPlayer legacyPlayer;
    StrategyPlayer player;

    void Start()
    {
        legacyPlayer = new StrategyLegacyPlayer
        {
            currentWeapon = StrategyLegacyPlayer.WeaponType.Sword
        };

        // 初始装备：剑
        player.SetAttackStrategy(new SwordAttack());
    }

    void Update()
    {
        // 按数字键切换武器
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            player.SetAttackStrategy(new SwordAttack());
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            player.SetAttackStrategy(new BowAttack());
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            legacyPlayer.Attack();
        }
    }
}
