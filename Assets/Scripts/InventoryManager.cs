using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{

    public List<InventoryItem> Inventory = new List<InventoryItem>();

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("=== Inventory Manager Started ===");

        GenerateInventory();

        Debug.Log("=== INVENTORY BEFORE SORTING ===");
        PrintInventory();

        // Make sure it’s sorted by ID before searching
        Inventory.Sort((a, b) => a.ID.CompareTo(b.ID));

        // Pick an existing ID to test
        int searchID = Inventory[2].ID;

        Debug.Log($"Searching for ID {searchID}");
        InventoryItem foundByID = BinarySearchByID(searchID);

        if (foundByID != null)
        {
            Debug.Log($"Binary Search: Found {foundByID}");
        }
        else
        {
            Debug.Log($"Binary Search: ID {searchID} not found!");
        }

        // Test quicksort safely
        QuickSortByValue_Iterative(Inventory);
        Debug.Log("=== INVENTORY AFTER QUICKSORT BY VALUE ===");
        PrintInventory();

    }

    // Linear Search
    public InventoryItem LinearSearchByName(string itemName)
    {
        foreach (InventoryItem item in Inventory)
        {
            if (item.Name == itemName)
            {
                return item;
            }
        }
        return null;
    }

    // Binary Search
    public InventoryItem BinarySearchByID(int id)
    {
        int left = 0;
        int right = Inventory.Count - 1;
        int safety = 0;

        while (left <= right)
        {
            safety++;
            if (safety > 100)
            {
                Debug.LogError("Binary Search aborted — too many iterations (possible unsorted list or bad data).");
                return null;
            }

            int mid = (left + right) / 2;
            int currentID = Inventory[mid].ID;

            if (currentID == id)
            {
                return Inventory[mid];
            }
            else if (currentID < id)
            {
                left = mid + 1;
            }
            else
            {
                right = mid - 1;
            }
        }

        return null;
    }

    // Quick Sort
    public void QuickSortByValue_Iterative(List<InventoryItem> list)
    {
        if (list == null || list.Count <= 1)
        {
            Debug.LogWarning("QuickSort skipped — list is empty or null.");
            return;
        }

        Stack<(int left, int right)> stack = new Stack<(int, int)>();
        stack.Push((0, list.Count - 1));

        while (stack.Count > 0)
        {
            (int left, int right) = stack.Pop();
            if (left >= right)
            {
                continue;
            }

            int pivotIndex = Partition(list, left, right);

            // Push right side
            if (pivotIndex + 1 < right)
            {
                stack.Push((pivotIndex + 1, right));
            }

            // Push left side
            if (pivotIndex - 1 > left)
            {
                stack.Push((left, pivotIndex - 1));
            }
        }
    }

    private int Partition(List<InventoryItem> list, int left, int right)
    {
        int pivotValue = list[right].Value;
        int i = left - 1;

        for (int j = left; j < right; j++)
        {
            if (list[j].Value < pivotValue)
            {
                i++;
                Swap(list, i, j);
            }
        }
        Swap(list, i + 1, right);
        return i + 1;
    }

    private void Swap(List<InventoryItem> list, int a, int b)
    {
        InventoryItem temp = list[a];
        list[a] = list[b];
        list[b] = temp;
    }

    // Helper Methods
    private void GenerateInventory()
    {
        Inventory.Clear();
        for (int i = 0; i < 10; i++)
        {
            int id = Random.Range(100, 999);
            int value = Random.Range(10, 100);
            Inventory.Add(new InventoryItem(id, "Item" + i, value));
        }
    }

    private void PrintInventory()
    {
        foreach (var item in Inventory)
        {
            Debug.Log(item.ToString());
        }
    }

}
