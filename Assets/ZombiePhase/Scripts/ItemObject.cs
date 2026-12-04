using UnityEngine;
using UnityEngine.UI;

public class ItemObject : MonoBehaviour, IInteractable
{
    public ItemData ItemData;
    public string resourceName;
    public Image icon;
    public int maxStack;
    public ResourceType type;

    public void Interact(GameObject interacting)
    {

    }

    private void Awake()
    {
        resourceName = ItemData.resourceName;
        icon = ItemData.icon;
        type = ItemData.type;
        maxStack = ItemData.maxStack;
    }
}
