using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeImageUI : MonoBehaviour
{
    public Image OriginalImage;
    public Sprite sprite1;
    public Sprite sprite2;
    
    private Inventory inventory;

    private void Start()
    {
        inventory = FindObjectOfType<Inventory>();
    }

    private void Update()
    {
        if (inventory.canvasgroup.interactable == true)
        {
            OriginalImage.sprite = sprite2;    
        }
        else if (inventory.canvasgroup.interactable == false)
        {
            OriginalImage.sprite = sprite1;
        }
        
    }
}
