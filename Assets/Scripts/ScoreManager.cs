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

    public void Update()
    {
        StartCoroutine(WinOrLose());
    }

    IEnumerator WinOrLose()
    {
        playerKillCounter.text = "" + kills; // 更新玩家击杀计数器的文本内容
        enemyKillCounter.text = "" + enemyKills; // 更新敌人击杀计数器的文本内容

        if(kills >= 10)
        {
            Maintext.text = "Blue Team Victory!"; // 玩家获胜时显示的文本内容
            PlayerPrefs.SetInt("kills", kills); // 将玩家击杀数量保存到PlayerPrefs中
            Time.timeScale = 0f; 
            yield return new WaitForSeconds(5f);
            SceneManager.LoadScene("TDMRoom");
        }
        else if(enemyKills >= 10)
        {
            Maintext.text = "Red Team Victory!";
            PlayerPrefs.SetInt("enemyKills", enemyKills);
            Time.timeScale = 0f;
            yield return new WaitForSeconds(5f);
            SceneManager.LoadScene("TDMRoom");
        }
    }
}
