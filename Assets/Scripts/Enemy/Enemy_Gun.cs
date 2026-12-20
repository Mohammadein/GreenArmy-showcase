using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Gun : MonoBehaviour
{
    [SerializeField] int shootNumber;
    [SerializeField] ParticleSystem firePs;
    AudioSource ad;
    [SerializeField] AudioClip fireaudio;
    [SerializeField] AudioClip reloadaudio;
    [SerializeField] Animator anim;
    GameObject bullet;
    [SerializeField] GameObject firePlace;
    [SerializeField] float shootPower = 100;
    bool shoot = false;
    bool reload = true;
    int reloadTime = 5;
    public int bulletNumber = 5;
    int bulletTemp;
    public float enemyShooting = 5f;
    bool friend = false;
    // Start is called before the first frame update
    void Start()
    {
        ad = this.GetComponent<AudioSource>();
        bullet = GameObject.Find("EnemyBullet");
        bulletTemp = bulletNumber;
    }
    public void Gun()
    {
        if (friend)
        {
            friend = false;
            bullet = GameObject.Find("EnemyBullet");
            if (reload)
            {
                Shoot();
            }
            else
            {
                Reload();
            }
        }

    }
    void Reload()
    {
        ad.clip = reloadaudio;
        ad.Play();
        Debug.Log("Enemy reload");
        Invoke("ReloadAnim", reloadTime);
        anim.SetBool("Reload", true);
        reload = true;
        bulletNumber = bulletTemp;
        Shoot();
    }
    void Shoot()
    {
        Debug.Log("Eneemy");
        ad.clip = fireaudio;
        ad.Play();
        anim.SetBool("Shoot", true);
        Invoke("ShootAnim", 1);
        firePs.Play();
        Invoke("FirePS", 0.1f);
        for (int i = 0; i < shootNumber; i++)
        {
            (Instantiate(bullet.GetComponent<Rigidbody>(), firePlace.transform.position, Quaternion.identity)).AddRelativeForce(((Vector3.left * Time.deltaTime) + Vector3.left) * shootPower);
        }
        shoot = true;

        if (bulletNumber == 0)
        {
            Invoke("Reload", reloadTime);//this will happen after 2 seconds
            reload = false;
        }
        bulletNumber--;
    }
    void ReloadAnim()
    {
        reload = true;
        bulletNumber = bulletTemp;
        anim.SetBool("Reload", false);
    }
    void ShootAnim()
    {
        anim.SetBool("Shoot", false);
    }
    void FirePS()
    {
        firePs.Stop();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Friend")
        {
            InvokeRepeating("Gun", 1, enemyShooting);
            friend = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player" || other.tag == "Friend")
        {
            reload = false;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Friend" || other.tag == "Player")
        {
            friend = true;
        }
    }
}
