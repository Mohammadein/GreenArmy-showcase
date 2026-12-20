using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player_Camp : MonoBehaviour
{
    [SerializeField] GameObject lose;
    GameObject bullet;
    public float CampHealth = 100f;
    public float CampHit = 20;
    [SerializeField] Image healthBar;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "EnemyBullet")
        {
            bullet = other.gameObject;
            Destroy(bullet);
            Debug.Log("Enemy Bullet Destroyed");
            if (CampHealth == 0)
            {
                Debug.Log("Player Destroyed");
                Lose();
                Destroy(gameObject);
            }
            else
            {
                CampHealth -= CampHit;
                HealthBar(CampHealth);
            }
        }
    }
    public void HealthBar(float health)
    {
        healthBar.fillAmount = health / 100;
    }
    void Lose()
    {
        Time.timeScale = 0;
        lose.SetActive(true);
    }
}
