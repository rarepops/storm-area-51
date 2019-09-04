using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreAndTime : MonoBehaviour
{
    Text m_Text;

    void Start()
    {
        m_Text = GetComponent<Text>();
    }

    void Update()
    {
        if (GameManager.Instance)
            m_Text.text = string.Format("Time Left: {0}\r\nAliens Saved: {1}", (int)GameManager.Instance.TimeLeft, GameManager.Instance.Score);
    }
}
