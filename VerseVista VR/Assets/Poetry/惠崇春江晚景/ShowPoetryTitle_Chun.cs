using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShowPoetryTitle_Chun : MonoBehaviour
{
    public TextMeshProUGUI m_TextMeshPro;
    public void showSubtitle()
    {
        StartCoroutine(delay_task());
    }
    private IEnumerator delay_task()
    {
        m_TextMeshPro.text = "惠崇春江晚景";
        yield return new WaitForSeconds(3.94f);
        m_TextMeshPro.text = "宋·苏轼";
        yield return new WaitForSeconds(4.53f);
        m_TextMeshPro.text = "竹外桃花三两枝";
        yield return new WaitForSeconds(5.35f);
        m_TextMeshPro.text = "春江水暖鸭先知";
        yield return new WaitForSeconds(5.01f);
        m_TextMeshPro.text = "蒌蒿满地芦芽短";
        yield return new WaitForSeconds(4.53f);
        m_TextMeshPro.text = "正是河豚欲上时";
        yield return new WaitForSeconds(5.14f);
    }
}
