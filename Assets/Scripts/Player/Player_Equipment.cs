using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Equipment : MonoBehaviour
{
    public GameObject throwEqueip;
    public GameObject useEqueip;
    public void Throw()
    {
        Debug.Log("Throw Animation");
        throwEqueip.SetActive(true);
    }
    public void Use()
    {
        Debug.Log("Use Animation");
        useEqueip.SetActive(true);
    }
}
