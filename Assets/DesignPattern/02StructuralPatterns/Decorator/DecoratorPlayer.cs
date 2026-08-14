using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IDecoratorPlayer
{
    int GetHp();
    int GetAttack();
    int GetDefense();
    string GetDescription();  // 显示当前穿戴
}

public class BasePlayer : IDecoratorPlayer
{
    public int GetHp() => 100;
    public int GetAttack() => 10;
    public int GetDefense() => 5;
    
    public string GetDescription() => "基础角色";
}

// 这里不是模板方法 模板方法强调的是"算法的骨架固定，细节可变"
public abstract class PlayerDecorator : IDecoratorPlayer
{
    protected IDecoratorPlayer _player;  // 被装饰的角色
    
    public PlayerDecorator(IDecoratorPlayer player)
    {
        _player = player;
    }
    
    // 默认调用内层的方法
    public virtual int GetHp() => _player.GetHp();
    public virtual int GetAttack() => _player.GetAttack();
    public virtual int GetDefense() => _player.GetDefense();
    public virtual string GetDescription() => _player.GetDescription();
}

public class HelmetDecorator : PlayerDecorator
{
    public HelmetDecorator(IDecoratorPlayer player) : base(player) { }
    
    public override int GetHp()
    {
        return base.GetHp() + 20;  // 头盔 +20 生命
    }
    
    public override int GetDefense()
    {
        return base.GetDefense() + 5;  // 头盔 +5 防御
    }
    
    public override string GetDescription()
    {
        return base.GetDescription() + " + 头盔";
    }
}

public class ArmorDecorator : PlayerDecorator
{
    public ArmorDecorator(IDecoratorPlayer player) : base(player) { }
    
    public override int GetHp()
    {
        return base.GetHp() + 50;  // 铠甲 +50 生命
    }
    
    public override int GetDefense()
    {
        return base.GetDefense() + 20;  // 铠甲 +20 防御
    }
    
    public override string GetDescription()
    {
        return base.GetDescription() + " + 铠甲";
    }
}


