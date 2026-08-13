using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 攻击策略接口
public interface IAttackStrategy
{
    void Execute(StrategyPlayer player);  // 传入玩家上下文
    string GetDescription();
}


public class SwordAttack : IAttackStrategy
{
    public void Execute(StrategyPlayer player)
    {
        Debug.Log("⚔️ 挥剑攻击！伤害 30，范围 2米");
        
        // 播放剑的动画
        player.PlayAnimation("SwordSlash");
        
        // 生成剑气特效
        player.SpawnEffect("SwordSlashEffect", player.transform.position);
        
        // 检测近战范围内的敌人
        Collider[] enemies = Physics.OverlapSphere(player.transform.position, 2f);
        foreach (var enemy in enemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                // enemy.GetComponent<Enemy>().TakeDamage(30);
            }
        }
    }

    public string GetDescription() => "挥剑攻击（近战，伤害30）";
}

public class BowAttack : IAttackStrategy
{
    public void Execute(StrategyPlayer player)
    {
        Debug.Log("🏹 射箭攻击！伤害 20，射程 20米");
        
        player.PlayAnimation("BowShoot");
        
        // 生成箭矢
        GameObject arrow = player.SpawnProjectile("Arrow", player.transform.position);
        // arrow.GetComponent<Arrow>().Initialize(player.transform.forward, 20f, 20f);
    }

    public string GetDescription() => "射箭攻击（远程，伤害20）";
}



public class StrategyPlayer : MonoBehaviour
{
    private IAttackStrategy _attackStrategy;  // 当前持有的策略

    // 外部设置策略（切换武器时调用）
    public void SetAttackStrategy(IAttackStrategy strategy)
    {
        _attackStrategy = strategy;
        Debug.Log($"🔄 切换武器：{_attackStrategy.GetDescription()}");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    void Attack()
    {
        if (_attackStrategy == null)
        {
            Debug.LogWarning("⚠️ 没有装备武器！");
            return;
        }
        
        // 委托给策略执行
        _attackStrategy.Execute(this);
    }

    // 辅助方法（策略中会调用）
    public void PlayAnimation(string name)
    {
        GetComponent<Animator>().Play(name);
    }

    public void SpawnEffect(string prefabName, Vector3 position)
    {
        // 实例化特效
    }

    public GameObject SpawnProjectile(string prefabName, Vector3 position)
    {
        // 实例化投射物并返回
        return new GameObject();
    }
}
