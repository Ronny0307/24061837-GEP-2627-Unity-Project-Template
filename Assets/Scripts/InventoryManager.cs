using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
public class InventoryManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<InventoryItem> inventory = new List<InventoryItem>();
    public GameManger gameManager;
    [SerializeField]private int maxinventorysize = 10;
    public Transform Items;

    //private InventoryItem Test_item = new InventoryItem("test item", 1, 0);
    

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManger>();
    }

    // Update is called once per frame
    void Update()
    { /*
        if(gameManager.stateid==0)
        {
            if (Input.GetKeyDown(KeyCode.I))
            {
                Additemtoinventory(Test_item);
                Debug.Log("Added item to inventory: " + Test_item.itemname);
            }
            if (Input.GetKeyDown(KeyCode.O))
            {
                Removeitemfrominventory(Test_item);
                Debug.Log("Removed item from inventory: " + Test_item.itemname);
            }
        }
        */
    }
       

    public void Additemtoinventory(InventoryItem item)
    {
        inventory.Add(item);
    }

    /*
    public void Removeitemfrominventory(InventoryItem item)
    {
        inventory.Remove(item);
    }
    */
    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        InventoryItem item = hit.gameObject.GetComponent<InventoryItem>();
        if(item!=null)
        {
            if (item.itemquantity == 0)
            {
                Additemtoinventory(item);

            }
            if (item.itemquantity>0)
            {
                while (item.itemquantity > 0)
                {
                    Additemtoinventory(item);
                    item.itemquantity--;
                }
                   
            }
            

            Debug.Log("Added item to inventory: " + item.itemname);
            item.OnCollect();
        }
    }
     public void Removeitemfrominventory()
    {
        if(inventory.Count>0)
        {
            InventoryItem item = inventory[0];
            GameObject itemObject=item.gameObject;
            string temp = item.gameObject.name;
            inventory.Remove(item);

            Vector3 position =
                GetComponent<Transform>().position + GetComponent<Transform>().forward + Vector3.up;
            Quaternion rotation = Quaternion.Euler(0, 180, 0)* GetComponent<Transform>().rotation;
            GameObject newItem = Instantiate(itemObject, position, rotation, Items);

            newItem.SetActive(true);
            Destroy(itemObject);
            newItem.gameObject.name = temp;

            //updateitems();
        }
    }

    public void Removeitemfrominventory(int i)
    {
        if(inventory.Count>i)
        {
            InventoryItem item = inventory[i];
            GameObject itemObject = item.gameObject;
            inventory.Remove(item);

            Vector3 position =
                GetComponent<Transform>().position + GetComponent<Transform>().forward + Vector3.up;
            Quaternion rotation = Quaternion.Euler(0, 180, 0) * GetComponent<Transform>().rotation;
            GameObject newItem = Instantiate(itemObject, position, rotation, Items);
            newItem.GetComponent<InventoryItem>().itemquantity = 1;
            newItem.SetActive(true);
           

            Destroy(itemObject);
        }
    }
    /*
    public void updateitems()
    {
        int i=0;
        foreach (InventoryItem item in inventory)
        {

            if (inventory[i+1]!=null)
            {
                inventory[i].itemname = inventory[i + 1].itemname;
                inventory[i].itemquantity = inventory[i + 1].itemquantity;
                inventory[i].description = inventory[i + 1].description;
                inventory[i].flags = inventory[i + 1].flags;
            }
        }
    }*/
}
