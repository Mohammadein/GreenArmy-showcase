using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Friend_MoveMent : MonoBehaviour
{
    [SerializeField] ParticleSystem BloodPS;
    AudioSource ad;
    [SerializeField] AudioClip walkingaudio;
    Animator friendAnim;
    bool move = true;
    public float friendSpead = 1;
    int heath = 100;
    public int hit = 20;
    GameObject bullet;
    // Start is called before the first frame update
    void Start()
    {
        ad = this.GetComponent<AudioSource>();
        ad.clip = walkingaudio;
        ad.Play();
        friendAnim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (move)
        {
            transform.Translate(Vector3.forward * Time.deltaTime * friendSpead);
            friendAnim.SetBool("WalkingRight", true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "EnemyBullet")
        {
            bullet = other.gameObject;
            Destroy(bullet);
            Debug.Log("Bullet Destroyed");
            if (heath == 0)
            {
                BloodPS.Stop();
                friendAnim.SetBool("Death", true);
                Invoke("Death", 1f);
            }
            else
            {
                BloodPS.Play();
                friendAnim.SetBool("Damage", true);
                Invoke("Damage", 1);
                heath -= hit;
            }
        }
        if (other.gameObject.tag == "Enemy")
        {
            ad.Stop();
            friendAnim.SetBool("WalkingRight", false);
            move = false;
        }
        else
        {
            ad.Play();
            friendAnim.SetBool("WalkingRight", true);
            move = true;
        }
    }
    void Death()
    {
        friendAnim.SetBool("Death", false);
        Destroy(this.gameObject);
    }
    void Damage()
    {
        friendAnim.SetBool("Damage", false);
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            ad.Stop();
            friendAnim.SetBool("WalkingRight", false);
            move = false;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        ad.Play();
        friendAnim.SetBool("WalkingRight", true);
        move = true;
    }
    //public IEnumerator friendCover(float friendCoverTime)
    //{
    //    Debug.Log("Friend Cover");
    //    friendAnim.SetBool("FriendCover", true);
    //    this.GetComponent<BoxCollider>().enabled = false;
    //    yield return new WaitForSeconds(friendCoverTime);
    //    friendAnim.SetBool("FriendCover", false);
    //    this.GetComponent<BoxCollider>().enabled = true;
    //    Debug.Log("Friend Cover Finished");
    //}
}
