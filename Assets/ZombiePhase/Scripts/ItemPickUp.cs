using System;
using UnityEngine;

public class ItemPickUp : MonoBehaviour
{
    public ItemData item;
    public static event Action<ItemData> AddItemToInvetory;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("") ) 
        {
            PickUp();
        }
    }

    private void PickUp()
    {
        AddItemToInvetory?.Invoke(item);
    }
}
