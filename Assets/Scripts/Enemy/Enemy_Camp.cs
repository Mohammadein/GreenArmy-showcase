using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Camp : MonoBehaviour
{
    [SerializeField] GameObject win;
    int heathCamp = 100;
    public int hitCamp = 20;
    GameObject bullet;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PlayerBullet" || other.gameObject.tag == "FriendBullet")
        {
            bullet = other.gameObject;
            Destroy(bullet);
            if (heathCamp == 0)
            {
                Win();
                Destroy(this.gameObject);
            }
            else
            {
                heathCamp -= hitCamp;
            }
        }
    }
    void Win()
    {
        Time.timeScale = 0;
        win.SetActive(true);
    }
}
