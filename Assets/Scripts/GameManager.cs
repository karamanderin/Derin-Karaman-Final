using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject exitDoor;

    int currentScore = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (exitDoor != null)
        {
            exitDoor.SetActive(false);
        }
    }

    public void AddScore()
    {
        currentScore++;

        if (currentScore >= 3)
        {
            if (exitDoor != null)
            {
                exitDoor.SetActive(true);
            }
        }
    }
}