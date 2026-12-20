using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Birth2 : MonoBehaviour
{
    [SerializeField] GameObject enemy;
    [SerializeField] int enemyNumber;
    [SerializeField] float enemyDelay;
    int i = 0;
    [SerializeField] ParticleSystem enemyBirthPs;
    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("EnemyBirth",1, enemyDelay);
    }

    // Update is called once per frame
    void Update()
    {

    }
    void EnemyBirth()
    {
        if (i < enemyNumber)
        {
            GameObject enemyClone = GameObject.Instantiate(enemy) as GameObject;
            enemyClone.SetActive(true);
            enemyBirthPs.Play();
        }
        i++;
    }
}
