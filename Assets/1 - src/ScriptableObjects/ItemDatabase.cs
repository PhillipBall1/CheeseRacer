using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[CreateAssetMenu(fileName = "database", menuName = "DB")]
public class ItemDatabase : ScriptableObject
{
    public List<Items> items;

    public Items GetItemByName(string name)
    {
        foreach (Items item in items)
        {
            if (item.itemName == name) return item;
        }

        return null;
    }

    public void SortByPriceAscending()
    {
        items = items.OrderBy(item => item.cost).ToList();
    }

    public void SortByPriceDescending()
    {
        items = items.OrderByDescending(item => item.cost).ToList();
    }
}
