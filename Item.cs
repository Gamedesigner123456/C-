using UnityEngine;

public class Item 
{
   
   public string itemName;
   public string itemDescription;
   public string itemType;

   public int itemDamage;
   public int itemDefence;
   public int itemQuantity;

     public Item(string name, string description , string type, int damage, int defence, int quantiy)
   {

       itemName        = name;
       itemDescription = description;
       itemType        = type;

       itemDamage      = damage;
       itemDefence     = defence;
       itemQuantity    = quantiy;

       
   }
   
}

public class  Test : MonoBehaviour
{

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
    

  }
}
