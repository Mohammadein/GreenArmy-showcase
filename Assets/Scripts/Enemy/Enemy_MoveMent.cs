using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy_MoveMent : MonoBehaviour
{
    bool death = true;
    [SerializeField] Text textEnemyNum;
    int enemyNum;
    [SerializeField] ParticleSystem BloodPS;
    AudioSource ad;
    [SerializeField] AudioClip walkingaudio;
    Animator enemyAnim;
    bool move = true;
    public float enemySpead = 1;
    int heath = 100;
    [SerializeField] int hit = 10;
    GameObject bullet;
    // Start is called before the first frame update
    void Start()
    {
        ad = this.GetComponent<AudioSource>();
        ad.clip = walkingaudio;
        ad.Play();
        enemyAnim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (move)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * enemySpead);
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("WalkingRight", true);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PlayerBullet" || other.gameObject.tag == "FriendBullet")
        {
            bullet = other.gameObject;
            Destroy(bullet);
            if (heath == 0)
            {
                if (death)
                {
                    BloodPS.Stop();
                    if (enemyAnim != null)
                    {
                        enemyAnim.SetBool("Death", true);
                    }
                    enemyNum = int.Parse(textEnemyNum.text);
                    textEnemyNum.text = (enemyNum + 1).ToString();
                    Invoke("Death", 1f);
                    death = false;
                }
            }
            else
            {
                if (enemyAnim != null)
                {
                    enemyAnim.SetBool("Damage", true);
                }
                BloodPS.Play();
                Invoke( "Damage" , 1 );
                heath -= hit;
            }
        }
        if (other.gameObject.tag == "Player" || other.gameObject.tag == "Friend")
        {
            if (ad != null)
            {
                ad.Play();
            }
            ad.Stop();
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("WalkingRight", false);
            }
            move = false;
        }
        else
        {
            if (ad != null)
            {
                ad.Play();
            }
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("WalkingRight", true);
            }
            move = true;
        }
    }
    void Death()
    {
        enemyAnim.SetBool("Death", false);
        Destroy(this.gameObject);
    }
    void Damage()
    {
        enemyAnim.SetBool("Damage", false);
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player" || other.gameObject.tag == "Friend")
        {
            if (ad != null)
            {
                ad.Play();
            }
            ad.Stop();
            enemyAnim.SetBool("WalkingRight", false);
            move = false;
        }

    }
    private void OnTriggerExit(Collider other)
    {
        if (ad != null)
        {
            ad.Play();
        }
        ad.Play();
        enemyAnim.SetBool("WalkingRight", true);
        move = true;
    }
    //public IEnumerator enemyCover(float enemyCoverTime)
    //{
    //    Debug.Log("Enemy Cover");
    //    enemyAnim.SetBool("EnemyCover" , true);
    //    this.GetComponent<BoxCollider>().enabled = false;
    //    yield return new WaitForSeconds(enemyCoverTime);
    //    enemyAnim.SetBool("EnemyCover", false);
    //    this.GetComponent<BoxCollider>().enabled = true;
    //    Debug.Log("Enemy Cover Finished");
    //}
}

