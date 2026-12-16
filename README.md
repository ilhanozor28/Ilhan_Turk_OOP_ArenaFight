# Arena Fight

A small top-down arena game made in Unity 6 with simple placeholder shapes. You are the blue capsule and red cubes chase you and hit you when they get close. Fight them with your sword (Space), pick up the green potions to heal and stay away from the purple spikes before your health runs out.

## Controls
- Move: WASD or arrow keys
- Attack: Space

## Roles
- Main character = `Player` (the blue capsule, moved with the keyboard)
- Protected value = health (`Player.Health`, it never goes below 0 or above maxHealth, `IsAlive` is the calculated property)
- Decreases it = `Enemy` (red cubes that walk to the player and deal damage) and `Spike` (purple traps on the floor)
- Increases it = `Potion` (green spheres that heal the player)
- Data class = `Weapon(name, damage)` (created with `new Weapon(...)` in `Player.Start()`)

## Step 2: Inheritance
- Base class = `Pickup : MonoBehaviour`
  - has the touch code only once: `OnTriggerEnter`, `GetComponent<Player>()`, `Destroy`
  - `protected int amount` is shared with the children
  - `protected virtual void Apply(Player player)` writes a log message
- Child classes:
  - `Potion : Pickup` overrides `Apply`, calls `base.Apply(player)` and adds `amount` to health
  - `Spike : Pickup` overrides `Apply`, calls `base.Apply(player)` and removes `amount` from health

## How to open
Open the project with Unity 6000.6.12f1 and play the scene `Assets/Scenes/Arena.unity`.
