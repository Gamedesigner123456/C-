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
   Debug.Log(items.Count);
   }
}
