using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverText : MonoBehaviour
{
    void Start()
    {
        var textField = GetComponent<Text>();
        if (GameManager.Instance)
        {
            textField.text = string.Format("Game Over.\r\nAliens Saved {0}\r\n", GameManager.Instance.Score);
        }
        else
        {
            textField.text = string.Format("Game Over.\r\nAliens Saved N\\A\r\n");
        }
    }
}
