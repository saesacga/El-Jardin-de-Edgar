using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Anim : MonoBehaviour
{
    public Inventory inventory;
    
    void Start()
    {
        inventory = FindObjectOfType<Inventory>();
    }
    
    void 
        Update()
    {
        GetComponent<Animator>().SetBool("open", inventory.canvasgroup.interactable);
    }
}
