using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using Fungus;

public class Verb : MonoBehaviour
{
    public string walkstring = "Walk to ";
    public string usestring = "Use ";

    public string currentclickable;
    public InventoryItem currentitem;
    public string hovereditemslot;
    public bool combinability;

    public Inventory inventory;
    
    public enum Action {Walk, Use};

    public Action verb = Action.Walk;

    private TextMeshProUGUI verbtextbox;

    private Flowchart[] flowCharts;

    [HideInInspector]public bool gotItem;
    
    public Texture2D wrongCursor;
    public Vector2 wrongCursorHotSpot;
    
    void Start()
    {
        verbtextbox = GetComponentInChildren<TextMeshProUGUI>();
        verbtextbox.text = "";
        flowCharts = FindObjectsOfType<Flowchart>();
        inventory = FindObjectOfType<Inventory>();
    }
    
    public void UpdateVerbTextBox(string currentclickable)
    {
        SetVerbInFlowChart();
        if (verb == Action.Walk)
        {
            combinability = false;
            verbtextbox.text = walkstring + currentclickable;
        }
        else if(verb == Action.Use)
        {
            //if (inventory.canvasgroup.interactable == true)
            if(gotItem == true)
            {
                combinability = true;
                verbtextbox.text = usestring + " " + currentitem.itemName + " con " + hovereditemslot;
                if (currentitem.itemName == hovereditemslot) { Cursor.SetCursor(currentitem.itemCursor, currentitem.hotspotCursor, CursorMode.ForceSoftware); }
                else { Cursor.SetCursor(currentitem.itemCursorInteractable, currentitem.hotspotCursor, CursorMode.ForceSoftware); }
                if (inventory.textbool)
                {
                    if (inventory.wrong == true)
                    {
                        verb = Action.Walk;
                        inventory.textbool = false;
                        Cursor.SetCursor(wrongCursor, wrongCursorHotSpot, CursorMode.ForceSoftware);
                    }
                    else
                    {
                        verb = Action.Walk;
                        inventory.textbool = false;
                        SetMouseCursor.ResetMouseCursor();
                    }
                }
            }
            else if (currentclickable == null)
            {
                verbtextbox.text = usestring + " " + currentitem.itemName + " con ";
                Cursor.SetCursor(currentitem.itemCursor, currentitem.hotspotCursor, CursorMode.ForceSoftware);
                if (inventory.textbool)
                {
                    verb = Action.Walk;
                    inventory.textbool = false;
                    SetMouseCursor.ResetMouseCursor();
                }
            }
            else
            {
                combinability = false;
                verbtextbox.text = usestring + " " + currentitem.itemName + " con " + currentclickable;
                Cursor.SetCursor(currentitem.itemCursorInteractable, currentitem.hotspotCursor, CursorMode.ForceSoftware);
            }
        }
    }

    private void SetVerbInFlowChart()
    {
        foreach (Flowchart flowchart in flowCharts)
        {
            if (flowchart.HasVariable("verb"))
            {
                flowchart.SetStringVariable("verb", verb.ToString());
            }

            if (currentitem == null)
            {
                 return;
            }

            if (flowchart.HasVariable("currentitem"))
            {
                flowchart.SetStringVariable("currentitem", currentitem.itemName);
            }
        }
    }
    private void Update()
    {
        if (verb == Action.Use)
        {
            if (hovereditemslot == null && Input.GetMouseButtonDown(0))
            {
                inventory.ToggleInventory(false);
            }
        }
    }
}

