using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enviornment : MonoBehaviour
{
    [SerializeField] GameObject move;
    [SerializeField] Vector3 camp;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            move.transform.position = camp;
        }
    }
    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.tag == "Player")
    //    {
    //        move.GetComponent<BoxCollider>().isTrigger = true;
    //    }
    //}
}
