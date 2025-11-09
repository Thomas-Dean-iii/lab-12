using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class InventoryItem
{
    public int ID;
    public string Name;
    public int Value;

    public InventoryItem(int id, string name, int value)
    {
        ID = id;
        Name = name;
        Value = value;
    }

    public override string ToString()
    {
        return $"ID: {ID}, Name: {Name}, Value: {Value}";
    }

}
