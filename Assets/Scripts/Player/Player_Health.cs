using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player_Health : MonoBehaviour
{
    [SerializeField] ParticleSystem BloodPS;
    [SerializeField] Image healthBar;
    [SerializeField] GameObject lose;
    GameObject bullet;
    public float health = 100f;
    public float playerHit = 20;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "EnemyBullet")
        {
            bullet = other.gameObject;
            Destroy(bullet);
            if (health != 0)
            {
                this.GetComponent<Animator>().SetBool("Damage", true);
                BloodPS.Play();
                Invoke("Damage", 1);
                health -= playerHit;
                Debug.Log("1");
                HealthBar(health);
            }
            else
            {
                this.GetComponent<Animator>().SetBool("Death", true);
                Invoke("Death", 2f);
                Invoke("Lose", 1);
            }
        }
    }
    public void HealthBar(float health)
    {
        Debug.Log("2");
        healthBar.fillAmount = health / 100;
        Debug.Log("3");
    }
    void Damage()
    {
        this.GetComponent<Animator>().SetBool("Damage", false);
    }
    void Death()
    {
        this.GetComponent<Animator>().SetBool("Death", false);
        Destroy(gameObject);
    }
    void Lose()
    {
        Time.timeScale = 0;
        lose.SetActive(true);
    }
}
