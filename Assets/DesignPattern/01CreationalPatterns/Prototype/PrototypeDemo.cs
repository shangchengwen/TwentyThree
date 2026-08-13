using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrototypeDemo : MonoBehaviour
{
    public PrototypeEnemy goblinPrototype;  // 从 Inspector 拖入配置好的原型
    public PrototyLegacyEnemy legacyGoblin;  // 从 Inspector 拖入配置好的原型

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 目前来说 原型模式就是把clone方法放在类中

            // 不用原型模式，直接克隆
            PrototyLegacyEnemy newlegacyGoblin= CloneEnemy(legacyGoblin);

            // 🎯 核心：直接克隆原型，无需重复配置
            PrototypeEnemy newGoblin = goblinPrototype.Clone();
            // 如果需要，可以单独修改克隆体的属性（不影响原型）
            newGoblin.hp += 20f;  // 这只哥布林血量多一些
            // 随机位置生成
            newGoblin.transform.position = Random.insideUnitSphere * 10f;
            newGoblin.ShowInfo();
        }
    }

    public PrototyLegacyEnemy CloneEnemy(PrototyLegacyEnemy source)
    {
        GameObject newGO = Instantiate(source.gameObject);   // Object.Instantiate() 底层思想就是原型模式
        PrototyLegacyEnemy newEnemy = newGO.GetComponent<PrototyLegacyEnemy>();

        // 手动复制每个字段（非常痛苦）
        newEnemy.enemyName = source.enemyName;
        newEnemy.hp = source.hp;
        newEnemy.speed = source.speed;
        newEnemy.attack = source.attack;
        newEnemy.skinColor = source.skinColor;
        newEnemy.weapon = source.weapon;

        return newEnemy;
    }
}
