using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fungus;
using System.Linq;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class Inventory : MonoBehaviour
{
    private MenuDialog[] menuDialogs;
    private SayDialog[] sayDialogs;
    [HideInInspector]public CanvasGroup canvasgroup;
    private Target target;
    private Controller controller;
    private CarachterAnimation carachteranimation;
    private Clickable2D clickable2D;

    public InventoryItem[] inventoryItems;
    public ItemSlot[] itemSlots;
    //public GameObject clickableObjects;

    private Flowchart[] flowCharts;
    [HideInInspector]public bool textbool = false;
    [HideInInspector]public bool wrong = false;
    
    private Verb verbscript;
    //public GameObject setClickableObjects;
    void Start()
    {
        menuDialogs = FindObjectsOfType<MenuDialog>();
        sayDialogs = FindObjectsOfType<SayDialog>();
        canvasgroup = GetComponent<CanvasGroup>();
        target = FindObjectOfType<Target>();
        controller = FindObjectOfType<Controller>();
        carachteranimation = FindObjectOfType<CarachterAnimation>();
        flowCharts = FindObjectsOfType<Flowchart>();
        verbscript = FindObjectOfType<Verb>();
        clickable2D = FindObjectOfType<Clickable2D>();
    }
    void Update()
    {
        if (controller.followspotX == Math.Round(carachteranimation.transform.position.x, 1) && controller.followspotY == Math.Round(carachteranimation.transform.position.y, 1)) { carachteranimation.UpdateAnimation(); }
        
        //if (Input.GetButtonDown("Inventory")) { ToggleInventory(!canvasgroup.interactable); }
        //if (target.followspotX == target.actualposX && target.followspotY == target.actualposY) { target.UpdateAnimation(); } FUNCIONA CON NAVMESH
    }

    public void ToggleInventory(bool setting)
    {
        ToggleCanvasGroup(canvasgroup, setting);
        InitializeItemSlots();
        //if (!target.cutsceneinprogress) FUNCIONA CON NAVMESH
        if(!controller.cutsceneinprogress)
        {
            //target.indialog = setting; FUNCIONA CON NAVMESH
            controller.indialog = setting;
        }

        foreach (MenuDialog menuDialog in menuDialogs)
        {
            ToggleCanvasGroup(menuDialog.GetComponent<CanvasGroup>(), !setting);
        }

        foreach (SayDialog sayDialog in sayDialogs)
        {
            /*sayDialog.dialogEnabled = !setting;
            if (setting) { Time.timeScale = 1f; } else { Time.timeScale = 1f; }*/
            ToggleCanvasGroup(sayDialog.GetComponent<CanvasGroup>(), !setting);
        }
    }

    public void InitializeItemSlots()
    {
        List<InventoryItem> ownedItems = GetOwnedItems(inventoryItems.ToList());
        for (int i = 0; i < itemSlots.Length; i++)
        {
            if (i < ownedItems.Count)
            {
                itemSlots[i].DisplayItem(ownedItems[i]);
            }
            else
            {
                itemSlots[i].ClearItem();
            }
        }
    }

    public List<InventoryItem> GetOwnedItems(List<InventoryItem> inventoryItems)
    {
        List<InventoryItem> ownedItems = new List<InventoryItem>();
        foreach (InventoryItem item in inventoryItems)
        {
            if (item.itemOwned)
            {
               ownedItems.Add(item); 
            }
        }
        return ownedItems;
    }

    

    public void CombineItems(InventoryItem item1, InventoryItem item2)
    {
        if (item1.combinable == true && item2.combinable == true)
        {
            for (int i = 0; i < item1.combinableItems.Length; i++)
            {
                if (item1.combinableItems[i] == item2)
                {
                    foreach (Flowchart flowchart in flowCharts)
                    {
                        if (flowchart.HasBlock(item1.successBlockNames[i]))
                        {
                            controller.transform.position = carachteranimation.transform.position;
                            controller.followspot = controller.transform.position;
                            carachteranimation.anim.SetFloat("distance",0f);
                            textbool = true;
                            //ToggleInventory(false);
                            //target.EnterDialog(); FUNCIONA CON NAVMESH
                            controller.EnterDialog();
                            flowchart.ExecuteBlock(item1.successBlockNames[i]);
                            return;
                        }
                    }
                }
            }
        }
        foreach (Flowchart flowchart in flowCharts)
        {
            if (flowchart.HasBlock(item1.failBlockName))
            {
                wrong = true;
                textbool = true;
                controller.transform.position = carachteranimation.transform.position;
                controller.followspot = controller.transform.position;
                carachteranimation.anim.SetFloat("distance",0f);
                StartCoroutine(WrongCursorSet());
                //ToggleInventory(false);
                //target.EnterDialog(); FUNCIONA CON NAVMESH
                //flowchart.ExecuteBlock(item1.failBlockName);
                //controller.EnterDialog();
            }
        }
    }

    IEnumerator WrongCursorSet()
    {
        yield return new WaitForSecondsRealtime(1);
        verbscript.UpdateVerbTextBox(null);
        wrong = false;
        yield return new WaitForSecondsRealtime(0.1f);
        if (verbscript.verb == Verb.Action.Use)
        {
            Debug.Log("Tienes Item");
        }
        else
        {
            SetMouseCursor.ResetMouseCursor();   
        }
    }

    private void ToggleCanvasGroup(CanvasGroup canvasGroup, bool setting)
    {
        //canvasGroup.alpha = setting ? 1f : 0f;
        canvasGroup.interactable = setting;
        canvasGroup.blocksRaycasts = setting;
    }
    
}
    
