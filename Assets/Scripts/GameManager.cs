using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int Score = 0;
    public float TimeLeft = 181;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (TimeLeft > 0)
            TimeLeft -= Time.deltaTime;

        if (TimeLeft < 0 && SceneManager.GetActiveScene().name == "Main")
        {
            SceneManager.LoadScene("EndGame");
        }
    }
}
