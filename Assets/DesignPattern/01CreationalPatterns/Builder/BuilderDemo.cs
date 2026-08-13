using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuilderDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 不用建造者模式   参数过多，容易搞混顺序
        BuilderSkillUnit heal = new BuilderSkillUnit("治疗术", -30f, 5f, 10f, null, null);
        BuilderSkillUnit lightning = new BuilderSkillUnit("闪电链", 80f, 4f, 30f, null, null);
        BuilderSkillUnit fireball = new BuilderSkillUnit();
        fireball.Name = "火球术";
        fireball.Damage = 100f;
        fireball.Cooldown = 3f;
        fireball.Range = 20f;
        fireball.Effect = null;
        fireball.Sound = null;

        // 用建造者
        BuilderSkillUnit fireball1 = new SkillBuilder()
            .SetName("火球术")
            .SetDamage(100f)
            .SetCooldown(3f)
            .SetRange(20f)
            .SetEffect(null)
            .SetSound(null)
            .Build();

        // 顺序可以随意调整
        BuilderSkillUnit heal1 = new SkillBuilder()
            .SetName("治疗术")
            .SetCooldown(5f)        // 注意：顺序乱了也没关系
            .SetDamage(-30f)
            .SetRange(10f)
            .SetEffect(null)
            .SetSound(null)
            .Build();

        // 如果以后增加新属性（比如 ManaCost），只需在 Builder 中添加一个方法
        // 原有代码只需要在需要的地方加一行 .SetManaCost(20)，不会破坏旧代码

        fireball.Use();
        heal.Use();
    }
}
