using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Item")]
public class Items : ScriptableObject
{
    public UIManager.ItemType type;
    public string itemName;
    public Color32 borderColor;
    public Sprite image;
    public int cost;
}
