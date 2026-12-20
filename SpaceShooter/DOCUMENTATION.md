# Space Shooter — Windows Forms (C#, .NET Framework 4.8)

**Run:** Visual Studio → open `SpaceShooter.sln` → `F5`.
**Controls:** Arrows / WASD move, **Space** fire, **P / Esc** pause, **M** mute/unmute sound.
**Game:** 3 waves (2, 4, 6 enemies). Meteors fall randomly (+5 score). Power-ups: green `+` = +30 health, orange `R` = rapid fire. Health 0 → Game Over; all waves cleared → You Win. End screen has Exit / Restart.

---
## Part A — Step-by-step documentation (procedural → OOP)

Format per step: Problem · Procedural solution · Pseudo-code · Demerit · OOP design (decision, merit/demerit).

### 1. Environment setup (background + player)
- **Problem:** Show a space background and the player ship.
- **Procedural:** Form `BackgroundImage` + PictureBox for the ship.
- **Pseudo:** `form.Background = space.png; pbPlayer.Image = ship.png`
- **Demerit:** Needs PNG files; every object is a heavyweight control.
- **OOP / Our solution:** Everything is drawn with GDI+ in `Game.Draw()` (gradient + scrolling stars + vector ships). No external assets needed. *Merit:* no missing-file errors, parallax stars. *Demerit:* sprites are simple shapes (can be swapped for PNGs via `Graphics.DrawImage`).

### 2. Asynchronous keyboard input
- **Problem:** Move ship smoothly while keys are held.
- **Procedural:** EZInput `Keyboard.IsKeyPressed(...)` inside timer.
- **Pseudo:** `every tick: if Right pressed → x += 25; if Left → x -= 25`
- **Demerit:** External NuGet dependency.
- **OOP:** `InputState` class (HashSet of held keys) fed by `KeyDown/KeyUp`. *Merit:* no dependency, several keys at once (move + fire). *Demerit:* must clear on focus loss (done in `OnDeactivate`).

### 3. Game loop
- **Problem:** Where to run continuous code?
- **Procedural:** Timer `Tick` event (slides use 500 ms).
- **Pseudo:** `Tick: Update(); Draw();`
- **Demerit:** 500 ms = 2 FPS (choppy).
- **OOP:** `GameForm.TimeGameLoop_Tick` runs `game.Update()` then `Refresh()` every **16 ms (~60 FPS)**. Form only does UI; logic lives in `Game`.

### 4. Transparent background & jitter
- **Problem:** Grey box around ship; flicker.
- **Procedural:** `BackColor = Transparent`, `DoubleBuffered = true`.
- **Our solution:** Custom painting + `OptimizedDoubleBuffer/AllPaintingInWmPaint` styles. No PictureBox, so no grey box.

### 5. Player firing
- **Problem:** Create bullets at ship centre on Space.
- **Procedural:** New PictureBox per bullet, add to `playerFires` list.
- **Pseudo:** `if Space and cooldown==0: bullets.Add(new at (ship.centerX, ship.top)); cooldown=14`
- **Demerit:** Holding Space spawns a bullet every tick (no cooldown).
- **OOP:** `Bullet : GameObject, IMovable` with `BulletOwner`. `Player.Fire()` adds via `Game.Add`. *Merit:* cooldown, double-shot in rapid-fire mode.

### 6. Removing off-screen bullets
- **Problem:** Bullets leaving screen stay in memory.
- **Procedural:** `for` loop + `Remove` (forward `for` skips elements).
- **Pseudo:** `for i from count-1 down to 0: if bullet.bottom<0: remove`
- **OOP:** Each object sets `IsAlive=false` when out of bounds; `Game.Update` does one `objects.RemoveAll(o => !o.IsAlive)`. *Merit:* one cleanup point, no modify-while-iterating bugs (new objects go to a `pending` list first).

### 7. Creating & moving multiple enemies
- **Problem:** Duplicate code for `enemyBlack`, `enemyBlue`, direction strings.
- **Procedural:** `createEnemy(img)`, `moveEnemy(enemy, ref string dir)`.
- **Pseudo:** `x += dir*speed; if x+w>=W → dir=-1; if x<=0 → dir=+1`
- **Demerit:** Separate variables per enemy (`isBlackLive`, `enemyBlueLastTimeToFire`…) doesn't scale.
- **OOP — design decision:** (a) subclass per enemy colour *or* (b) one `Enemy` class with `EnemyType` enum. Chosen **(b)**: only colour/HP differ, behaviour is identical. *Merit:* any number of enemies, data-driven waves. *Demerit:* if behaviours diverge later, use subclasses.

### 8. Reusable fire (player + enemy)
- **Procedural:** `createFire(image, source)`.
- **OOP:** Same `Bullet` class, `Owner` decides direction/damage/colour. Enemy fire timer is a field in `Enemy` (`fireTimer`, `fireDelay`) instead of global counters.

### 9. Collision detection
- **Problem:** Bullet–ship, bullet–enemy, meteor–ship etc.
- **Procedural:** `bullet.Bounds.IntersectsWith(ship.Bounds)` in nested foreach.
- **Pseudo:** `for each pair (a,b): if a.rect ∩ b.rect: a.OnCollision(b); b.OnCollision(a)`
- **Demerit:** Giant if-chain in the form.
- **OOP — design decision:** `CollisionSystem` only *detects*; each class decides the *response* in `OnCollision` (polymorphism). Smaller hit-boxes (`Bounds` override) make collisions fairer. *Demerit:* O(n²) pair check (fine for < 100 objects; use grid if it grows).

### 10. Player health, game over
- Procedural: ProgressBar −10 per hit. OOP: `Player.Health`, `TakeDamage()` with 30-tick invincibility (no instant multi-hit), health bar drawn under ship and in HUD. `Health<=0 → IsAlive=false → GameState.Lost`.

### 11. Destroy enemy & win
- Procedural: `Hide()` + `isBlackLive=false`, win when both false.
- OOP: `Enemy.Hp`, `Die()` (+50 score, explosion, 20 % power-up). Win rule: `no Enemy objects left` → next wave, after wave 3 → `GameState.Won`. Works for any enemy count.

### 12. Meteors + scoring
- Procedural: timer counter, random x, `Top = Height+2000` hack to "remove".
- OOP: `Meteor : GameObject, IPhysicsObject` (gravity `AccelerationY`, random drift/spin). Hit by player bullet → `+5` score, explosion. Hit player → −15 HP. `PhysicsSystem.Step` moves every `IPhysicsObject`.

### 13. End screen & restart
- **Problem:** Show Game Over / Win and let user choose.
- **Procedural:** Dialog form + `DialogResult` (Yes = Exit, No = Restart), `Restart()` clears controls and re-creates everything.
- **OOP:** `frmGameEnd` shows a snapshot of the last frame behind a dim overlay. `Game.Restart()` just clears the object list and resets fields — player is created in code, so restart is trivial. *Merit:* no `Controls.Clear()` / re-adding controls.

### 14. Sound effects
- **Problem:** Add audio feedback (fire, explosion, hit, power-up, wave start, win, lose) without external files.
- **Procedural:** `SoundPlayer.Play()` for a WAV file per event.
- **Pseudo:** `on event: play(sound[event])`
- **Demerit:** `SoundPlayer` plays one sound at a time (new sound cuts the old one) and needs WAV files shipped with the game.
- **OOP — design decision:** static `SoundManager` + `Sfx` enum. (a) `SoundPlayer` per sound, (b) Windows MCI with a small pool of channels per effect. Chosen **(b)** so shots and explosions overlap. All sounds are synthesized in code (sine/square/saw sweeps + filtered noise), written as WAV to a temp folder at start and deleted on exit. Objects just call `SoundManager.Play(Sfx.X)` at the moment of the event. *Merit:* no asset files, overlapping sounds, mute key, game still runs if audio fails (`Enabled=false`). *Demerit:* Windows-only (`winmm.dll`), retro-style sounds; static class is harder to unit-test.

---
## Part B — Architecture (matches the framework slides)

```
SpaceShooter/
 Program.cs, GameForm.cs (UI + loop), frmGameEnd.cs
 Core/        Game.cs, GameObject.cs, InputState.cs, SoundManager.cs
 Entities/    Player.cs, Enemy.cs, Meteor.cs
 Extensions/  Bullet.cs, PowerUp.cs, Explosion.cs
 Systems/     PhysicsSystem.cs, CollisionSystem.cs
 Interfaces/  IMovable.cs, ICollidable.cs, IPhysicsObject.cs
```

### UML class diagram (paste into mermaid.live or draw.io to export an image)
```mermaid
classDiagram
 class IMovable { <<interface>> +Move() }
 class ICollidable { <<interface>> +Bounds : Rectangle +IsSolid : bool +OnCollision(other) }
 class IPhysicsObject { <<interface>> +VelocityX +VelocityY +AccelerationY +MaxSpeed }
 class GameObject { <<abstract>> +X +Y +Width +Height +IsAlive +Game +Update() +Draw(g)* +OnCollision(other) }
 class Player { +Health +Move() +TakeDamage(n) +Heal(n) +ActivateRapidFire(t) }
 class Enemy { +Type +Hp +Move() }
 class Meteor
 class Bullet { +Owner +Damage +Move() }
 class PowerUp { +Type }
 class Explosion
 class Game { +Objects +Score +Wave +State +Update() +Draw(g) +Restart() +Add(obj) }
 class PhysicsSystem { +Step(objects) }
 class CollisionSystem { +Resolve(objects) }
 class InputState { +IsDown(keys) }
 class GameForm { -Timer timeGameLoop }
 ICollidable <|.. GameObject
 GameObject <|-- Player
 GameObject <|-- Enemy
 GameObject <|-- Meteor
 GameObject <|-- Bullet
 GameObject <|-- PowerUp
 GameObject <|-- Explosion
 IMovable <|.. Player
 IMovable <|.. Enemy
 IMovable <|.. Bullet
 IPhysicsObject <|.. Meteor
 IPhysicsObject <|.. PowerUp
 Game o-- GameObject
 Game --> PhysicsSystem
 Game --> CollisionSystem
 Game --> InputState
 GameForm --> Game
```

### Design decisions (summary)
| Decision | Merit | Demerit |
|---|---|---|
| Inheritance from `GameObject` + interfaces for abilities | New object types need little code; polymorphic `Update/Draw/OnCollision` | Deep hierarchies can get rigid |
| Systems (Physics/Collision) separate from objects | Single responsibility, testable | Extra indirection |
| One `Enemy` class + enum | No duplication | Needs subclasses if AI differs a lot |
| `pending` list + `IsAlive` flag | Safe add/remove during update | One-frame delay for new objects |
| GDI+ drawing instead of PictureBoxes | Fast, no flicker, no asset files | No sprite art by default |

### Optional: use your own PNGs
In `Draw()` of any class replace the polygon code with `g.DrawImage(Properties.Resources.playerShip1_blue, X, Y, Width, Height);` after adding the PNG under Project → Properties → Resources.
