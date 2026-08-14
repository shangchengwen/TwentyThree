using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 期望的新接口
public interface IAudioPlayer
{
    void PlayAudio(string fileName);
}

public class AdapterLegacyAudioAdapter : IAudioPlayer
{
    private AdapterLegacyAudioSystem _oldSystem;

    public AdapterLegacyAudioAdapter(AdapterLegacyAudioSystem oldSystem)
    {
        _oldSystem = oldSystem;
    }

    public void PlayAudio(string fileName)
    {
        // 把新接口调用转换成旧接口调用
        _oldSystem.PlaySound(fileName, 1.0f);
    }
}
