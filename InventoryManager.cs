using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
   public  List<Item> items = new List<Item>();
   void Start()
   {
    Item Sword =  new Item
    (
      "Knife","Sharp","mini-weapon",10,0,1
    );
    Item Potion = new Item(
    "Health Potion",
    "Restores health",
    "Potion",
    0,
    0,
    3
    );
   items.Add(Sword);
   items.Add(Potion);
   

   bool check = items.Contains(Sword);
   Debug.Log(check);
   Debug.Log(items.Count);

   foreach (Item item in items)
   {
    Debug.Log(item.itemName);
   }
      Debug.Log(items[0].itemName);
   Debug.Log(items[1].itemName);

      Item Bow = new Item("bow","long-range","Weapon",50,0,1);

   items.Insert(1,Bow);
   Debug.Log(items[1].itemName);

      items.RemoveAt(1);
   Debug.Log(items[1].itemName);

      List<Item> reward=  new List<Item>();

   Item GoldenSword = new Item("GoldenKnife","sharp and rare","weapon",60,0,2);
    Item GBow = new Item("bow","long-range","Weapon",50,0,1);

    reward.Add(GoldenSword);
    reward.Add(GBow);

    items.AddRange(reward);

    foreach(Item item in items)
    {
      Debug.Log(item.itemName);
    }

      Item result = items.Find(item=>item.itemName == "GoldenKnife");
      Debug.Log(result.itemName);

       List<Item> result = items.FindAll(item=>item.itemType == "weapon");
      foreach (Item r in result)
      {
        Debug.Log(r.itemName);
      }
   }
}
