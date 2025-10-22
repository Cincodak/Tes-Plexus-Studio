using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Awake()
    {
        FrezzeGame();
    }
    
    public void FrezzeGame()
    {
        Time.timeScale = 0;
    }

    public void UnfreezeGame()
    {
        Time.timeScale = 1;
    }
}
