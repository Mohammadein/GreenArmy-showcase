using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] GameObject menu;
    [SerializeField] GameObject cam;
    GameObject[] canvases;
    [SerializeField] int mainMenuNum = 0;
    [SerializeField] int nextLevel = 0;
    private void Start()
    {
        canvases = GameObject.FindGameObjectsWithTag("Canvas");
        pause();
    }
    public void pause()
    {
        cam.GetComponent<AudioSource>().enabled = false;
        Time.timeScale = 0;
        foreach (GameObject canvas in canvases)
        {
            canvas.SetActive(false);
        }
    }
    public void pause2()
    {
        cam.GetComponent<AudioSource>().enabled = false;
        Time.timeScale = 0;
        foreach (GameObject canvas in canvases)
        {
            canvas.SetActive(false);
        }
        menu.SetActive(true);
        this.gameObject.SetActive(true);
    }
    public void Reseum()
    {
        cam.GetComponent<AudioSource>().enabled = true;
        Time.timeScale = 1;
        
        foreach (GameObject canvas in canvases)
        {
            canvas.SetActive(true);
        }
        menu.SetActive(false);
        gameObject.SetActive(true);
    }
    public void Replay()
    {
        Time.timeScale = 1;
        int sceneNum = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneNum);
    }
    public void MainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(mainMenuNum);
    }
    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevel);
    }
    public void Story()
    {
        this.GetComponent<AudioSource>().enabled = false;
        Reseum();
        GameObject story = GameObject.Find("Story");
        story.SetActive(false);
    }
}
