using UnityEngine;
[System.Serializable]  // it allows to store the information of the object 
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


