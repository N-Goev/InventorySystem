# InventorySystem

## Overview

A simple inventory system with animations.

The player can move around to pick up items. Items then go to inventory and can be inspected to see their 3D model, stats, rarity and description.

Developed in ~16 hours.

## How to run

Open the Unity project. Open scene "Level1" located in "Assets/InventorySystem/Level/Scenes". Press the Play button.

## Controls

**Walk:** W/A/S/D  
**Open/Close inventory:** I  
**Inspect items in inventory:** Left mouse button

### Debug Keys

**Add random item to inventory:** R  
**Quit Game (if on build):** Esc

## Main decisions during development

### Inventory as data

Items and the inventory are scriptable objects. An item scriptable object contains name, a list of stats, rarity, description, 2D sprite and 3D prefab of the item. The inventory scriptable object contains a list of item scriptable objects and a funtion to add more.

### Inventory as UI

The inventory UI that the player can see contains a list of inventory slots. When an item is picked up the inventory tells the first available slot to add the item to itself. The inventory slot handles displaying the info.

When an item is selected the info is passed to the selected item container where all the information about the item is displayed. The 3D model of the item is instantiated, then rendered by a separate overlay camera in order to appear in front of the inventory (which is in worldspace).

### Animations

All object that are animated(ui slots, item acquired popup) use an animator. In the animator there are trigges to change between animation states. The triggers are called from scripts.

### Events and Event bus

Most of the information that gets passed around between components is handled through events. For example: When an item is added to the inventory an "ItemAddedToInventory" event is invoked and every subscriber of that event (invetory UI, item acquired popup) is informed and can act upon that information.

In order to avoid unnesessary references between components an Event bus is used. It is a programming pattern where one script (the event bus) routes all the events in the project between the publishers and subscribers of those events.

## What I'd improve with more time

I would add an option for the player to drop their items. As currently when the inventory is full, the player cannot add more items.

I would also spend more time improving the UI of the selected item in the inventory. The item information is not as organized and visually appealing as I would like it ideally.

## Third-party Assets

**2D sprites:** Kenney Food Kit, Kenney UI Pack Pixel Adventure, Kenney Voxel Pack, Quaternius Ultimate RPG Pack  
**3D models:** Quaternius Ultimate RPG Pack

## AI tools used

None
