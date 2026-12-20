using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Choose_Gun : MonoBehaviour
{
    int i = 0;
    [SerializeField] GameObject choose;
    [SerializeField] GameObject[] locks;
    // Start is called before the first frame update
    private void Awake()
    {
        CheckGun();
    }
    void CheckGun()
    {
        int nextGun = PlayerPrefs.GetInt("NextGun");
        Debug.Log(nextGun);
        while (i < nextGun)
        {
            locks[i].SetActive(false);
            i++;
        }
    }
    void Choose(int i)
    {
        PlayerPrefs.SetInt("Gun", i);
        gameObject.SetActive(false);
    }
    public void Gun1()
    {
        Choose(1);
    }
    public void Gun2()
    {
        Choose(2);
    }
    public void Gun3()
    {
        Choose(3);
    }
    public void Gun4()
    {
        Choose(4);
    }
}
