using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Player_MoveMent : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    GameObject player;
    AudioSource ad;
    [SerializeField] Button CoverBTN;
    [SerializeField] ParticleSystem coverPS;
    [SerializeField] AudioClip walkingAudio;
    [SerializeField] AudioClip coveringAudio;
    [SerializeField] GameObject gun;
    bool left = false;
    bool right = false;
    [SerializeField] float rightSpead = 1;
    [SerializeField] float leftSpead = 1;
    public Animator playerAnim;
    // Start is called before the first frame update
    public void Start()
    {
        // find player 
        player = GameObject.Find("Player");
        playerAnim = player.GetComponent<Animator>();
        ad = gun.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (left)
        {
            //move to left 
            player.transform.Translate(Vector3.back* rightSpead * Time.deltaTime);
        }
        if (right)
        {
            //move to right 
            player.transform.Translate(Vector3.forward* leftSpead * Time.deltaTime);
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (this.gameObject.tag == "Left")
        {
            //play walking audio
            ad.clip = walkingAudio;
            ad.Play();
            left = true;
            right = false;
            playerAnim.SetBool("WalkingRight", false);
            playerAnim.SetBool("WalkingLeft", true);
        }
        else if (this.gameObject.tag == "Right")
        {
            ad.clip = walkingAudio;
            ad.Play();
            right = true;
            left = false;
            playerAnim.SetBool("WalkingLeft", false);
            playerAnim.SetBool("WalkingRight", true);
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        right = false;
        left = false;
        ad.Stop();
        playerAnim.SetBool("WalkingLeft", false);
        playerAnim.SetBool("WalkingRight", false);
    }
    void CoverUp()
    {
        coverPS.Stop();
        CoverBTN.interactable = false;
        playerAnim.SetBool("Cover", false);
        player.GetComponent<BoxCollider>().enabled = true;
    }
    public void Cover()
    {
        coverPS.Play();
        playerAnim.SetBool("Cover", true);
        CoverBTN.interactable = false;
        player.GetComponent<BoxCollider>().enabled = false;
        Invoke("CoverUp", 5);
    }
}
