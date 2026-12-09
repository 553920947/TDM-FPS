using UnityEngine;
using System.Collections.Generic; // 引入泛型集合类
using System.Collections; // 引入非泛型集合类

public class Footsteps : MonoBehaviour
{
    public AudioSource audioSource;

    [Header("Footstep Sources")] // 定义脚步声源
    public AudioClip[] footstepSound; // 定义脚步声数组

    private AudioClip GetRandomFootStep()
    {
        return footstepSound[Random.Range(0, footstepSound.Length)]; // 随机返回脚步声数组中的一个音频片段
    }

    private void Step()
    {
        AudioClip clip = GetRandomFootStep(); // 获取随机脚步声
        audioSource.PlayOneShot(clip); // 播放获取到的脚步声
    }
}
