using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunArea : MonoBehaviour
{
    GameObject player;
    [SerializeField] Vector3 gun;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position = player.transform.position + gun;
    }
}
