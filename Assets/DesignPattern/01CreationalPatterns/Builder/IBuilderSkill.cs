using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuilderSkillUnit
{
    public string Name;          // 技能名
    public float Damage;         // 伤害
    public float Cooldown;       // 冷却时间（秒）
    public float Range;          // 施法范围
    public GameObject Effect;    // 特效预制体
    public AudioClip Sound;      // 音效
    public BuilderSkillUnit()
    {
    }

     public BuilderSkillUnit(string name, float damage, float cooldown, float range, GameObject effect, AudioClip sound)
    {
        Name = name;
        Damage = damage;
        Cooldown = cooldown;
        Range = range;
        Effect = effect;
        Sound = sound;
    }

    // 为了方便展示，加一个打印方法
    public void Use()
    {
        Debug.Log($"✨ 释放 {Name} | 伤害:{Damage} | 冷却:{Cooldown}s | 范围:{Range}m");
    }
}

public interface IBuilderSkill
{
    IBuilderSkill SetName(string name);
    IBuilderSkill SetDamage(float damage);
    IBuilderSkill SetCooldown(float cooldown);
    IBuilderSkill SetRange(float range);
    IBuilderSkill SetEffect(GameObject effect);
    IBuilderSkill SetSound(AudioClip sound);
    BuilderSkillUnit Build();  // 最终构建
}


public class SkillBuilder : IBuilderSkill
{
    private BuilderSkillUnit _skill = new BuilderSkillUnit();

    public IBuilderSkill SetName(string name)
    {
        _skill.Name = name;
        return this;  // 返回自身，支持链式
    }

    public IBuilderSkill SetDamage(float damage)
    {
        _skill.Damage = damage;
        return this;
    }

    public IBuilderSkill SetCooldown(float cooldown)
    {
        _skill.Cooldown = cooldown;
        return this;
    }

    public IBuilderSkill SetRange(float range)
    {
        _skill.Range = range;
        return this;
    }

    public IBuilderSkill SetEffect(GameObject effect)
    {
        _skill.Effect = effect;
        return this;
    }

    public IBuilderSkill SetSound(AudioClip sound)
    {
        _skill.Sound = sound;
        return this;
    }

    public BuilderSkillUnit Build()
    {
        // 在这里可以加入校验逻辑，比如必须设置 Name 和 Damage
        if (string.IsNullOrEmpty(_skill.Name))
            Debug.LogWarning("⚠️ 技能没有设置名称！");

        return _skill;
    }
}