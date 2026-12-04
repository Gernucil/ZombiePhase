using UnityEngine;
using UnityEngine.UI;

public class Slot
{
    private Image _icon;
    private Button _dropButton;
    private Text _itemNameText;

    public ItemObject _item;

    public Image Icon { get => _icon; private set => _icon = value; }

    public void AddItem(ItemObject newItem)
    {
        _item = newItem;
        _icon = _item.icon;
        _icon.enabled = true;
        _dropButton.interactable = true;

        _itemNameText.text = _item.name;
    }
    
    public void ClearSlot()
    {
        _item = null;
        _icon.sprite = null;
        _icon.enabled = false;
        _dropButton.interactable = false;
        _itemNameText.text = "";
    }

    public ItemObject GetItem()
    {
        if (_item != null) return _item;
        else return null;        
    }

}
