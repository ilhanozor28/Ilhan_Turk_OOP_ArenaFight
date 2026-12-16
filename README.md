# Arena Fight

A small top-down arena game made in Unity 6 with simple placeholder shapes. You are the blue capsule and red cubes chase you and hit you when they get close. Fight them with your sword (Space) and pick up the green potions to heal before your health runs out.

## Controls
- Move: WASD or arrow keys
- Attack: Space

## Roles
- Main character = `Player` (the blue capsule, moved with the keyboard)
- Protected value = health (`Player.Health`, it never goes below 0 or above maxHealth, `IsAlive` is the calculated property)
- Decreases it = `Enemy` (red cubes that walk to the player and deal damage)
- Increases it = `Potion` (green spheres that heal the player)
- Data class = `Weapon(name, damage)` (created with `new Weapon(...)` in `Player.Start()`)

## How to open
Open the project with Unity 6000.6.12f1 and play the scene `Assets/Scenes/Arena.unity`.
