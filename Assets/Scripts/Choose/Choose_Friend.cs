using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Choose_Friend : MonoBehaviour
{
    bool load = true;
    int i = 0;
    [SerializeField] float loadDelay = 1.5f;
    [SerializeField] GameObject choose;
    [SerializeField] GameObject[] locks;
    // Start is called before the first frame update
    private void Awake()
    {
        PlayerPrefs.SetInt("NextFriend", 2);
        int nextFriend = PlayerPrefs.GetInt("NextFriend");
        for (int n = 0; n < nextFriend; n++)
        {
            locks[n].SetActive(false);
        }
    }
    private void Update()
    {
        if (i == 4 && load)
        {
            LoadLevel();
        }
    }
    public void ChooseFriend(int friend)
    {
        PlayerPrefs.SetInt($"Friend{i}",friend);
        EventSystem.current.currentSelectedGameObject.GetComponent<Button>().interactable = false;
        i++;
    }
    void LoadLevel()
    {
        SceneManager.LoadScene(1);
        load = false;
    }
}
