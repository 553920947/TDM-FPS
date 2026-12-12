using UnityEngine;
using UnityEngine.UI; // 导入Unity的UI命名空间
using System.Collections; // 导入System.Collections命名空间，用于使用IEnumerator协程
using System.Collections.Generic; // 导入System.Collections.Generic命名空间，用于使用List<T>泛型集合

public class AmmoCount : MonoBehaviour
{
    public Text ammunitionText; // 弹药量文本UI组件，用于显示当前弹药量
    public Text magText; // 弹匣量文本UI组件，用于显示当前弹匣量

    public static AmmoCount occurrence; // 静态引用当前AmmoCount实例，便于其他脚本访问

    private void Awake()
    {
        occurrence = this; // 在Awake方法中将当前AmmoCount实例赋值给静态引用occurrence
    }

    public void UpdateAmmoText(int presentAmmunition)
    {
        ammunitionText.text = "剩余子弹." + presentAmmunition; // 更新UI显示当前弹药量
    }

    public void UpdateMagText(int mag)
    {
        magText.text = "剩余弹匣." + mag; // 更新UI显示当前弹匣量
    }

}
