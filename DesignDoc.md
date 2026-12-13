# Design Document

## Game concept and objectives

A simple 2D endless runner. The player keeps running forward and has to avoid obstacles and pits.

The objective is to run as far as possible, collect coins and beat your best distance.

## Core gameplay mechanics

- **Run:** the player runs automatically.
- **Jump:** to get over obstacles and pits.
- **Slide:** to go under hanging obstacles.
- **Shield:** protects from obstacles for 6 seconds, but not from pits.
- **Game over:** when the player hits an obstacle or falls into a pit.

## Main systems and architecture

The game has two scenes: `Dashboard` (main menu) and `Play` (gameplay).

The scripts are split into small parts:

- **Player:** running, jumping, sliding and animation
- **Level:** creates the ground and obstacles
- **Pickups:** coins and shields
- **Game:** pause, game over and saving
- **UI:** menus, shop and score display

## Player progression

There are no levels to finish. The player progresses by beating their best distance, collecting more coins and saving up shields for later runs.

## Difficulty and balancing

- The game starts slow and gets faster with distance, up to a maximum speed.
- The start of each run has no obstacles.
- Some harder parts, like wide pits, only appear after running further.

## Economy and rewards

- Coins are collected while running.
- A shield costs 100 coins in the shop.
- Shields can also be found during a run.
- The coin packs in the shop are only for testing. No real payment is added.

## Technical implementation

- Made with Unity and C#.
- The level is made from ready-made parts (prefabs) that are picked randomly.
- Old parts are reused instead of being created again (object pooling).
- Balance values for the level, pickups and shield are kept in ScriptableObjects.
- Progress is saved on the device using PlayerPrefs.
- DOTween is used for UI animation, and a haptics plugin is used for vibration.
