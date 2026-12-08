# ZombiePhase

Zombie survival prototype on Unity 6: inventory, item pickup, resource gathering,
first-person movement, camera follow and scene transitions between locations.

> **Это портфолио-срез кода.** В репозитории только скрипты и служебная сцена;
> полные локации, префабы и ассеты не коммитятся, поэтому проект не собирается
> из клона. Играбельная Windows-сборка будет добавлена в Releases.

## Что реализовано

- **Инвентарь:** `Inventory`, `Slot`, `ShowSlotUI`
- **Предметы:** `ItemData`, `ItemObject`, `ItemPickUp`
- **Ресурсы:** `Resources_Data`
- **Движение и камера:** `Mover`, `CameraStalker`
- **Переходы между сценами:** `SceneButtonLoader`
- **Взаимодействие:** `IInteractable`

## Структура

```
Assets/ZombiePhase/Scripts/
├── Inventory.cs, Slot.cs, ShowSlotUI.cs
├── ItemData.cs, ItemObject.cs, ItemPickUp.cs
├── Resources_Data/
├── Mover.cs, CameraStalker.cs
├── SceneButtonLoader.cs
└── Generated_Scripts/   сгенерированный Input System
```

## Стек

Unity 6 (6000.0.68f1), C#, Input System, TextMeshPro, Git.

## Статус

Прототип. Локации (Town, Shelter, Junkyard, IndustrialZone, WorldMap) и
CoreLoop собраны локально, но не входят в репозиторий.

## Лицензия

MIT — см. [LICENSE](LICENSE).
