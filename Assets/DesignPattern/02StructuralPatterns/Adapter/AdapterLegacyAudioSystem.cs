using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class AdapterLegacyAudioSystem
{
    public void PlaySound(string filePath, float volume)
    {
        Debug.Log($"🎵 播放旧音频: {filePath}，音量: {volume}");
    }
}
