using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Friend_Gun : MonoBehaviour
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
    public float friendShooting = 1.5f;
    bool enemy = false;
    // Start is called before the first frame update
    void Start()
    {
        ad = this.GetComponent<AudioSource>();
        bullet = GameObject.Find("FriendBullet");
        bulletTemp = bulletNumber;
    }
    public void Gun()
    {
        if (enemy)
        {
            enemy = false;
            bullet = GameObject.Find("FriendBullet");
            Debug.Log("Friend Shoot");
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
        Debug.Log("Friend reload");
        Invoke("ReloadAnim", 3);
        anim.SetBool("Reload", true);
        Shoot();
    }
    void Shoot()
    {
        ad.clip = fireaudio;
        ad.Play();
        anim.SetBool("Shoot", true);
        Invoke("ShootAnim", 1);
        firePs.Play();
        Invoke("FirePS", 0.1f);
        for (int i = 0; i < shootNumber; i++)
        {
            (Instantiate(bullet.GetComponent<Rigidbody>(), firePlace.transform.position, Quaternion.identity)).AddRelativeForce(((Vector3.right * Time.deltaTime) + Vector3.right) * shootPower);
        }
        shoot = true;

        if (bulletNumber == 0)
        {
            Invoke("Reload", reloadTime);//this will happen after 2 seconds
            reload = false;
        }
        bulletNumber--;
        Debug.Log("Shoot Friend");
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
        if (other.tag == "Enemy")
        {
            InvokeRepeating("Gun", 1, friendShooting);
            enemy = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Enemy")
        {

            reload = false;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Enemy")
        {
            enemy = true;
        }
    }
}
