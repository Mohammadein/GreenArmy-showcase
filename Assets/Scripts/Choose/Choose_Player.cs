using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Choose_Player : MonoBehaviour
{
    int playerNumber;
    [SerializeField] GameObject[] players = new GameObject[4];
    GameObject Chooseplayer;
    void Awake()
    {
        playerNumber = PlayerPrefs.GetInt("Gun");
        switch (playerNumber)
        {
            case 1:
                players[0].SetActive(true);
                players[0].name = "Player";
                players[0].tag = "Player";
                break;
            case 2:
                players[1].SetActive(true);
                players[1].name = "Player";
                players[1].tag = "Player";
                break;
            case 3:
                players[2].SetActive(true);
                players[2].name = "Player";
                players[2].tag = "Player";
                break;
            case 4:
                players[3].SetActive(true);
                players[3].name = "Player";
                players[3].tag = "Player";
                break;
        }

    }
}
