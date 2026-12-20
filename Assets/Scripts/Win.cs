using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Win : MonoBehaviour
{
    bool wined = true;
    [SerializeField] GameObject menu;
    [SerializeField] GameObject cam;
    GameObject[] canvases;
    [SerializeField] int enemyNum;
    [SerializeField] Text textEnemynum;
    [SerializeField] GameObject win;

    [SerializeField] int level;
    [SerializeField] int gun;
    [SerializeField] int friend;
    private void Awake()
    {
        canvases = GameObject.FindGameObjectsWithTag("Canvas");
    }
    public void Update()
    { 
        if (int.Parse(textEnemynum.text) >= enemyNum && wined)
        {
            Invoke("Wined", 3);
            wined = false;
        }
    }
    void Wined()
    {
        win.SetActive(true);
        PlayerPrefs.SetInt("NextLevel", level);
        PlayerPrefs.SetInt($"NextGun", gun);
        PlayerPrefs.SetInt("NextFriend", friend);
        pause();
    }
    public void pause()
    {
        cam.GetComponent<AudioSource>().enabled = false;
        Time.timeScale = 0;
        menu.SetActive(true);
        foreach (GameObject canvas in canvases)
        {
            canvas.SetActive(false);
        }
    }
}
