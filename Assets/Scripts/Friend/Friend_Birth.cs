using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Friend_Birth : MonoBehaviour
{
    public GameObject[] firstFriends = new GameObject[4];
    public GameObject[] friends = new GameObject[4];
    [SerializeField] ParticleSystem friendBirth;
    GameObject friend;
    public Text[] birthNumbers = new Text[4];
    [SerializeField] Button[] btn = new Button[4];
    public float birthRate = 20;
    public int[] friendsSoureNumber = new int[4];
    public Text[] friendsSoure = new Text[4];
    [SerializeField] Text source;
    public float sourceValue = 0;
    private void Awake()
    {
        for (int i =0; i < 4;i++)
        {
            int num = PlayerPrefs.GetInt($"Friend{i}");
            switch (num)
            {
                case 1:
                    friends[i] = firstFriends[0];
                    break;
                case 2:
                    friends[i] = firstFriends[1];
                    break;
                case 3:
                    friends[i] = firstFriends[2];
                    break;
                case 4:
                    friends[i] = firstFriends[3];
                    break;
            }
        }
    }
    private void Start()
    {
        InvokeRepeating("Source", 1, 1);
        for (int i = 0;i<4;i++)
        {
            birthNumbers[i].text = friends[i].name;
            friendsSoure[i].text = friendsSoureNumber[i] + "";
        }

    }
    private void Update()
    {
        
        for (int i = 0; i< 4;i++)
        {
            if (friendsSoureNumber[i] <= sourceValue)
            {
                ColorBlock colors = btn[i].colors;
                colors.normalColor = Color.white;
                btn[i].colors = colors;
            }
            else
            {
                ColorBlock colors = btn[i].colors;
                colors.normalColor = Color.red;
                btn[i].colors = colors;
            }
        }
    }
    public void Friend1()
    {
        CheckSource(0);
    }
    public void Friend2()
    {
        CheckSource(1);
    }
    public void Friend3()
    {
        CheckSource(2);
    }
    public void Friend4()
    {
        CheckSource(3);
    }
    public void Birth(GameObject target)
    {
            birthRate = 20;
            friend = GameObject.Instantiate(target) as GameObject;
            friend.SetActive(true);
            friendBirth.Play();
    }
    void Source()
    {
        if (sourceValue <= 100)
        {
            sourceValue += 1;
            source.text = sourceValue + "";
        }
    }
    void CheckSource(int i)
    {
        if (friendsSoureNumber[i] <= sourceValue)
        {
            Birth(friends[i]);
            StartCoroutine(CountUpTo0(i));
            sourceValue -= friendsSoureNumber[i];
        }

    }
     IEnumerator CountUpTo0(int i)
    {
        while (birthRate > 0)
        {
            btn[i].interactable = false;
            birthRate -= Time.deltaTime; // or whatever to get the speed you like
            birthRate = Mathf.Clamp(birthRate, 0f, 20);
            birthNumbers[i].text = birthRate + "";
            yield return null;
        }
        btn[i].interactable = true;
        birthNumbers[i].text = friends[i].name;
    }

}