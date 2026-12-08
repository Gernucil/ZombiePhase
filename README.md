# ZombiePhase

Zombie survival prototype on Unity 6: third-person click-to-move movement, inventory,
item pickup, resource gathering, camera follow and scene flow between locations.

> **Р­С‚Рѕ РїРѕСЂС‚С„РѕР»РёРѕ-СЃСЂРµР· РєРѕРґР°.** Р’ СЂРµРїРѕР·РёС‚РѕСЂРёРё С‚РѕР»СЊРєРѕ СЃРєСЂРёРїС‚С‹ Рё СЃР»СѓР¶РµР±РЅР°СЏ СЃС†РµРЅР°;
> РїРѕР»РЅС‹Рµ Р»РѕРєР°С†РёРё, РїСЂРµС„Р°Р±С‹ Рё Р°СЃСЃРµС‚С‹ РЅРµ РєРѕРјРјРёС‚СЏС‚СЃСЏ, РїРѕСЌС‚РѕРјСѓ РїСЂРѕРµРєС‚ РЅРµ СЃРѕР±РёСЂР°РµС‚СЃСЏ
> РёР· РєР»РѕРЅР°. РРіСЂР°Р±РµР»СЊРЅР°СЏ Windows-СЃР±РѕСЂРєР° Р±СѓРґРµС‚ РґРѕР±Р°РІР»РµРЅР° РІ Releases.

## Р§С‚Рѕ СЂРµР°Р»РёР·РѕРІР°РЅРѕ

- **РЈРїСЂР°РІР»РµРЅРёРµ:** `MoverPC` вЂ” РєР»РёРє РїРѕ Р·РµРјР»Рµ, `NavMeshAgent.SetDestination`, raycast РёР· РєР°РјРµСЂС‹
- **РљР°РјРµСЂР°:** `CameraStalker` вЂ” СЃРіР»Р°Р¶РµРЅРЅРѕРµ СЃР»РµРґРѕРІР°РЅРёРµ СЃ С„РёРєСЃРёСЂРѕРІР°РЅРЅС‹Рј РЅР°РєР»РѕРЅРѕРј
- **РРЅРІРµРЅС‚Р°СЂСЊ:** `Inventory`, `Slot`, `ShowSlotUI` вЂ” СЃР»РѕС‚С‹, РґРѕР±Р°РІР»РµРЅРёРµ/СѓРґР°Р»РµРЅРёРµ, СЃРѕР±С‹С‚РёРµ `ItemAdded`
- **РџСЂРµРґРјРµС‚С‹:** `ItemData`, `ItemObject`, `ItemPickUp` вЂ” РґР°РЅРЅС‹Рµ РѕС‚РґРµР»СЊРЅРѕ РѕС‚ РѕР±СЉРµРєС‚Р° РІ РјРёСЂРµ
- **Р РµСЃСѓСЂСЃС‹:** `Resources_Data`
- **РџРµСЂРµС…РѕРґС‹ РјРµР¶РґСѓ СЃС†РµРЅР°РјРё:** `SceneButtonLoader`
- **Р’Р·Р°РёРјРѕРґРµР№СЃС‚РІРёРµ:** `IInteractable`

## РЎС‚СЂСѓРєС‚СѓСЂР°

```
Assets/ZombiePhase/Scripts/
в”њв”Ђв”Ђ Inventory.cs, Slot.cs, ShowSlotUI.cs
в”њв”Ђв”Ђ ItemData.cs, ItemObject.cs, ItemPickUp.cs
в”њв”Ђв”Ђ Resources_Data/
в”њв”Ђв”Ђ Mover.cs, CameraStalker.cs
в”њв”Ђв”Ђ SceneButtonLoader.cs
в””в”Ђв”Ђ Generated_Scripts/   СЃРіРµРЅРµСЂРёСЂРѕРІР°РЅРЅС‹Р№ Input System
```

## РЎС‚РµРє

Unity 6 (6000.0.68f1), C#, NavMesh, Input System, TextMeshPro.

## РЎС‚Р°С‚СѓСЃ

РџСЂРѕС‚РѕС‚РёРї. Р›РѕРєР°С†РёРё (Town, Shelter, Junkyard, IndustrialZone, WorldMap) Рё
CoreLoop СЃРѕР±СЂР°РЅС‹ Р»РѕРєР°Р»СЊРЅРѕ, РЅРѕ РЅРµ РІС…РѕРґСЏС‚ РІ СЂРµРїРѕР·РёС‚РѕСЂРёР№.

## Р›РёС†РµРЅР·РёСЏ

MIT вЂ” СЃРј. [LICENSE](LICENSE).