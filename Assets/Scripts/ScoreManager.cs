using UnityEngine;
using UnityEngine.UI; // 引入UI命名空间
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement; // 引入SceneManager命名空间

public class ScoreManager : MonoBehaviour
{
    [Header("Score Manager")]
    public int kills; // 玩家击杀的敌人数量
    public int enemyKills; // 玩家击杀的敌人数量
    public Text playerKillCounter; // 玩家击杀计数器的UI文本组件
    public Text enemyKillCounter; // 敌人击杀计数器的UI文本组件
    public Text Maintext; // 主文本的UI文本组件

    private void Awake()
    {
        if (PlayerPrefs.HasKey("kills")) // 检查PlayerPrefs中是否存在"kills"键
        {
            kills = PlayerPrefs.GetInt("0"); // 从PlayerPrefs中获取玩家击杀数量
        }
        else if (PlayerPrefs.HasKey("enemyKills")) // 检查PlayerPrefs中是否存在"enemyKills"键
        {
            enemyKills = PlayerPrefs.GetInt("0"); // 从PlayerPrefs中获取敌人击杀数量
        }
    }

    public void Update() // 每帧调用
    {
        StartCoroutine(WinOrLose()); // 启动WinOrLose协程
    }

    IEnumerator WinOrLose() // 检查玩家是否获胜或失败的协程
    {
        playerKillCounter.text = "" + kills; // 更新玩家击杀计数器的文本内容
        enemyKillCounter.text = "" + enemyKills; // 更新敌人击杀计数器的文本内容

        if(kills >= 10)
        {
            Maintext.text = "Blue Team Victory!"; // 玩家获胜时显示的文本内容
            PlayerPrefs.SetInt("kills", kills); // 将玩家击杀数量保存到PlayerPrefs中
            Time.timeScale = 0f;  // 暂停游戏时间
            yield return new WaitForSeconds(5f); // 等待5秒
            SceneManager.LoadScene("TDMRoom"); // 加载游戏场景
        }
        else if(enemyKills >= 10) // 敌人击杀数量超过10时
        {
            Maintext.text = "Red Team Victory!"; // 敌人获胜时显示的文本内容
            PlayerPrefs.SetInt("enemyKills", enemyKills); // 将敌人击杀数量保存到PlayerPrefs中
            Time.timeScale = 0f;  // 暂停游戏时间
            yield return new WaitForSeconds(5f); // 等待5秒
            SceneManager.LoadScene("TDMRoom"); // 加载游戏场景
        }
    }
}
