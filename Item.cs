using UnityEngine;

public class Item : MonoBehaviour
{
   
   public string itemName;
   public string itemDescription;
   public string itemType;

   public int itemDamage;
   public int itemDefence;
   public int itemQuantity;

    public Item(string name, string type, int damage, int defence, int quantiy)
   {

       itemName        = name;
       itemType        = type;

       itemDamage      = damage;
       itemDefence     = defence;
       itemQuantity    = quantiy;


   }
   
}
