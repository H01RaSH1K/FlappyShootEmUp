# FlappyShootEmUp

A 2D Unity arcade game that crosses *Flappy Bird* with a shoot 'em up. You pilot a
spaceship that constantly drifts to the right and falls under gravity: tap to burn the
engine and stay airborne, shoot down the ships that spawn ahead of you, and survive as
long as you can.

Built with Unity **2022.3.32f1** (built-in render pipeline, 2D feature set).

![Gameplay](Docs~/gameplay.gif)

▶️ **[Gameplay and the editor side by side](https://www.youtube.com/watch?v=pjPH6ojQabk&list=PL2pTpzrUdHoECmH1ny7eRyRMMwIuI0B4W)**

---

## Gameplay

* The ship moves right at a constant speed and is pulled down by gravity. Every jump
  gives it an upward impulse, snaps its nose up, and flashes the engine flame.
* Enemies spawn off-screen ahead at random heights. Each one turns to face you and opens
  fire with its own firing pattern.
* Touching the ground or taking an enemy bullet destroys the ship and ends the run.
* Score is awarded per enemy removed: **3 points** for an enemy that is shot down,
  **1 point** for one that left the play area on its own.
* Death opens the end screen; pressing the button restarts every system in place — no
  scene reload.

### Controls

| Action | Key |
| --- | --- |
| Jump / thrust | `Space` (or gamepad button 3) |
| Shoot | `E` |