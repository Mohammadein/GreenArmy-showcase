using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class Player_Gun : MonoBehaviour
{
    [SerializeField] int shootNumber = 6;
    [SerializeField] ParticleSystem firePs;
    [SerializeField] Text text;
    [SerializeField] Button reloadbtn;
    Animator anim;
    Animator playerAnim;
    AudioSource ad;
    [SerializeField] AudioClip fireaudio;
    [SerializeField] AudioClip reloadAudio;
    GameObject bullet;
    GameObject player;
    [SerializeField] GameObject firePlace;
    GameObject movement;
    [SerializeField] float shootPower = 100;
    bool reload = true;
    int reloadTime = 5;
    int reloadAnimTime = 3;
    public int bulletNumber = 5;
    int bulletTemp;
    // Start is called before the first frame update
    public void Start()
    {
        text.text = bulletNumber.ToString();
        player = GameObject.Find("Player");
        ad = player.GetComponent<AudioSource>();
        bullet = GameObject.Find("Bullet");
        firePlace = GameObject.Find("PlayerFirePlace");
        anim = player.GetComponent<Animator>();
        movement = GameObject.Find("Control");
        bulletTemp = bulletNumber;
        playerAnim = player.GetComponent<Animator>();
    }
    public void Gun()
    {
       if (reload)
       {
            Shoot();
       }
    }
    public void Reload()
    {
        if (bulletNumber != bulletTemp)
        {
            reloadbtn.interactable = false;
            ad.clip = reloadAudio;
            ad.Play();
            Invoke("ReloadAnim" , reloadTime);
            anim.SetBool("Reload", true);
        }
    }
    public void Shoot()
    {
        ad.clip = fireaudio;
        ad.Play();
        anim.SetBool("Shoot", true);
        if (!playerAnim.GetBool("WalkingRight") && !playerAnim.GetBool("WalkingLeft"))
        {
            firePs.Play();
            Invoke("FirePS", 0.1f);
        }
        Invoke("ShootAnim", 1);

        for (int i = 0; i < shootNumber; i++)
        {
            (Instantiate(bullet.GetComponent<Rigidbody>(), firePlace.transform.position, Quaternion.identity)).AddRelativeForce(((Vector3.right * Time.deltaTime) + Vector3.right) * shootPower);
        }
        if (bulletNumber == 0)
        {
            reloadbtn.interactable = false;
            Reload();
            reload = false;
        }
        else
        {
            bulletNumber--;
            text.text = bulletNumber.ToString();
        }
    }
    void ReloadAnim()
    {
        ad.Stop();
        reload = true;
        bulletNumber = bulletTemp;
        anim.SetBool("Reload", false);
        text.text = bulletNumber.ToString();
        reloadbtn.interactable = true;
    }
    void ShootAnim()
    {
        
        anim.SetBool("Shoot", false);
    }
    void FirePS()
    {
        firePs.Stop();
    }
}
