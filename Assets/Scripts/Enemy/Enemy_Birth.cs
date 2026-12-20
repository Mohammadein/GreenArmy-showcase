using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Birth : MonoBehaviour
{
    [SerializeField] GameObject[] enemy;
    [SerializeField] float[] enemyDelay;
    [SerializeField] ParticleSystem enemyBirthPs;
    // Start is called before the first frame update
    void Start()
    {
        for (int i =0;i < enemy.Length; i++)
        {
            StartCoroutine(EnemyBirth(i));

        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator EnemyBirth(int i)
    {
        yield return new WaitForSeconds(enemyDelay[i]);

        enemy[i].SetActive(true);
        enemyBirthPs.Play();
    }
}
