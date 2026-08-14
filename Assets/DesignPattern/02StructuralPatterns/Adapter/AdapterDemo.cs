using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 新的系统调用 期望的接口 或者是新系统的接口
// 适配器实现新系统接口 并传入老系统进行处理
// 新老系统的接口不一致 适配器模式可以将它们转换为一致的接口

public class AdapterDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 老的播放系统
        AdapterLegacyAudioSystem _oldSystem = new AdapterLegacyAudioSystem();
        _oldSystem.PlaySound("audio.mp3", 0.5f);

        // 新的播放系统

        IAudioPlayer player = new AdapterLegacyAudioAdapter(_oldSystem);

        // 游戏代码只调用统一接口
        player.PlayAudio("bgm_01.mp3");
    }
}
