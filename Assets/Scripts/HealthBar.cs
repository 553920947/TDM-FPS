using UnityEngine;
using System.Collections.Generic;
using System.Collections; 
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthbarSlider; // 定义一个Slider类型的变量healthbarSlider，用于表示血条的滑动条。

    public void GiveFullHealth(float health) // 给玩家提供完整的健康值
    {
        healthbarSlider.maxValue = health; // 设置血条的最大值为health
        healthbarSlider.value = health; // 设置血条的当前值为health
    }

    public void SetHealth(float health) // 设置玩家的当前健康值
    {
        healthbarSlider.value = health; // 设置血条的当前值为health
    }
}
