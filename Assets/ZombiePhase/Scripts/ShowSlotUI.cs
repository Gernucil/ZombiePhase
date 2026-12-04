using UnityEngine;
using UnityEngine.UI;

public class ShowSlotUI : MonoBehaviour
{
    [SerializeField] private GameObject _slotPrefabs;
    private Inventory _inventory;
    private Image _image;
    private void Start()
    {
        if (_inventory == null)
        {
            _inventory = GetComponentInParent<Inventory>();
        }

        for (int i = 0; i < _inventory.InventoryCapacity(); i++)
        {
            Instantiate(_slotPrefabs, transform);
        }
        _inventory.ItemAdded += ShowItem;
    }

    private void ShowItem(Slot slot)
    {
        _image = slot.Icon;        
    }
}
