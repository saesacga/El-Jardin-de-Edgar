using Fungus;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
public class ItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public InventoryItem item;
    private Inventory inventory;

    public Image itemicon;
    private TextMeshProUGUI itemnametexbox;

    private Verb verb;
    //private Target target; FUNCIONA CON NAVMESH
    private Controller controller;
    private CarachterAnimation carachter;
    void Start()
    {
        inventory = FindObjectOfType<Inventory>();
        itemnametexbox = GetComponentInChildren<TextMeshProUGUI>();
        verb = FindObjectOfType<Verb>();
        //target = FindObjectOfType<Target>(); FUNCIONA CON NAVMESH
        controller = FindObjectOfType<Controller>();
        carachter = FindObjectOfType<CarachterAnimation>();
        itemnametexbox.enabled = false;
    }

    public void DisplayItem(InventoryItem thisItem)
    {
        item = thisItem;
        itemnametexbox.text = item.itemName;
        itemicon.sprite = item.itemIcon;
        gameObject.SetActive(true);
    }

    public void ClearItem()
    {
        item = null;
        itemicon.sprite = null;
        gameObject.SetActive(false);
    }

    public void OnItemClick()
    {
        //if (target.cutsceneinprogress) FUNCIONA CON NAVMESH
        if(controller.cutsceneinprogress)
        {
            return;
        }

        if (verb.verb == Verb.Action.Use && verb.currentitem != null)
        {
            inventory.CombineItems(verb.currentitem, item);
        }
        verb.verb = Verb.Action.Use;
        verb.currentitem = item;
        verb.UpdateVerbTextBox(null);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        verb.gotItem = true;
        verb.hovereditemslot = item.itemName;
        itemnametexbox.enabled = true;
        verb.UpdateVerbTextBox(null);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        verb.gotItem = false;
        verb.hovereditemslot = null;
        itemnametexbox.enabled = false;
        verb.UpdateVerbTextBox(null);
    }
}
