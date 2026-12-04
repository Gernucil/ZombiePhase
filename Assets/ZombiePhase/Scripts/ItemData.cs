using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewResource", menuName = "Game/Resource")]
public class ItemData : ScriptableObject
{
    public string resourceName;
    public Image icon;
    public int maxStack = 99;
    public ResourceType type; // Еда, Материалы, Оружие и т.д.
}

public enum ResourceType
{
    Food,
    Water,
    Material,
    Weapon,
    Ammo,
    Medicine
}
