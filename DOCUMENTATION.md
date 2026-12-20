# Space Shooter - Windows Forms (C#, .NET Framework 4.8)

Open `SpaceShooter.sln` in Visual Studio and press F5. Form1 and frmGameEnd open in the Designer.

Controls: Arrow keys / WASD to move, Space to fire, P or Esc to pause, M to mute.

Game: 3 waves (2, 4 and 6 enemies). Enemies move left and right and shoot. Meteors fall at random (+5 score each, enemy = +50). Player health is a ProgressBar under the ship. Health 0 = Game Over, all waves cleared = You Win. Exit and Restart buttons on the end screen.

## Controls placed in the Designer (Form1)
| Control | Name | Main properties |
|---|---|---|
| Form | Form1 | BackgroundImage = background, ClientSize 900x650, KeyPreview = True, FixedSingle |
| PictureBox | pbPlayerShip | Image = playerShip1_blue, BackColor = Transparent, SizeMode = StretchImage |
| ProgressBar | pbPlayerHealth | Value = 100, Size 60x10 |
| Label | lblScore, lblWave, lblHint | BackColor = Transparent |
| Timer | timeGameLoop | Interval = 20 |

frmGameEnd has two Buttons (cmdExit, cmdRestart) and a Label (lblFinalScore). Images are in Properties > Resources. Sound files are in the Sounds folder and are copied next to the exe.

## Steps

### 1. Setup (background and player)
Problem: show a space background and the player ship.
Solution: form BackgroundImage and a PictureBox with a Transparent BackColor.
Pseudo-code: `form.Background = background; pbPlayerShip.Image = ship`
Demerit: needs PNG files.

### 2. Keyboard input
Problem: move the ship while a key is held.
Solution: KeyDown sets a flag to true, KeyUp sets it to false. The timer reads the flags.
Pseudo-code: `KeyDown(Left) -> GoLeft = true; KeyUp(Left) -> GoLeft = false; tick: if GoLeft then ship.Left -= 8`
Demerit: if the window loses focus a key can stay "pressed" (we reset flags on Restart).

### 3. Game loop
Problem: where to put code that runs again and again.
Solution: Timer control, code inside the Tick event (`timeGameLoop_Tick`). Interval is 20 ms, because 500 ms makes the game very slow.
Pseudo-code: `tick: move player, move enemies, move bullets, check collisions, remove dead objects`

### 4. Transparent background and jitter
Solution: BackColor = Transparent on every PictureBox, `DoubleBuffered = true` on the form.
Demerit: many transparent PictureBoxes are slower than drawing with GDI+.

### 5. Player firing
Problem: create a bullet in the middle of the ship when Space is pressed.
Solution: create a PictureBox at runtime, set its position, add it to `playerFires` and to `Controls`.
Pseudo-code: `if space and fireDelay == 0: bullet = new Bullet(ship.centerX, ship.top); playerFires.Add(bullet); Controls.Add(bullet.Box)`
Demerit: without fireDelay a bullet is created on every tick.

### 6. Removing bullets that left the screen
Problem: bullets outside the screen still stay in memory and in the list.
Solution: a bullet marks itself dead (`IsAlive = false`). At the end of the tick `RemoveDead` loops the list backwards, removes the PictureBox from the form, disposes it and removes it from the list. A normal foreach cannot be used because the list changes.
Pseudo-code: `for i = count-1 down to 0: if not list[i].IsAlive: Controls.Remove(box); box.Dispose(); list.RemoveAt(i)`

### 7. Enemies
Problem: two enemies need the same code (create, move left/right, fire).
Procedural solution: createEnemy(img) and moveEnemy(enemy, ref direction).
Pseudo-code: `left += direction * speed; if right edge: direction = -1; if left edge: direction = 1`
Demerit: separate variables for each enemy (enemyBlackDirection, isBlackLive ...) do not scale.
OOP solution: one Enemy class with an `EnemyType` (Black / Blue). Design decision: one class with an enum instead of two subclasses, because only the picture and hit points are different. Merit: any number of enemies. Demerit: if their behaviour changes later, subclasses will be needed.

### 8. Enemy fire
Solution: each Enemy has its own fire timer (`fireTimer`). When `ReadyToFire()` is true the form creates a Bullet that moves down. Player and enemy bullets use the same Bullet class with a different speed sign (negative = up, positive = down).

### 9. Collision detection
Problem: bullet hits ship, bullet hits enemy, meteor hits ship.
Solution: `Bounds.IntersectsWith`. Player and Meteor override `Bounds` to give a slightly smaller hit box.
Pseudo-code: `for each bullet: for each target: if bullet.Bounds intersects target.Bounds: handle hit`
Demerit: loops inside loops (n x m), fine for a small game.

### 10. Player health and Game Over
Solution: ProgressBar value goes down by 10 (bullet), 15 (meteor) or 20 (enemy touch). After a hit the ship blinks for 30 ticks and cannot be hit again. When the value reaches 0 the game ends.

### 11. Destroying enemies and winning
Solution: `Enemy.Hit()` reduces Hp and returns true when dead. When the enemy list is empty the next wave starts. After wave 3 the game is won.

### 12. Meteors and score
Solution: a timer counter creates a Meteor at a random x position. The Meteor falls with a small speed increase. A bullet hit gives +5 score, the label is updated.

### 13. Game end screen and Restart
Solution: `frmGameEnd` is shown with ShowDialog. Exit button returns DialogResult.Yes, Restart returns DialogResult.No. `Restart()` removes all runtime PictureBoxes, resets the numbers and the ship, and starts the timer again.

### 14. Sound
Problem: play sounds without stopping the game.
Solution: WAV files opened with the Windows `mciSendString` function (winmm.dll). Each sound has its own alias so different sounds can play together.
Demerit: only works on Windows.

## OOP design

```
Form1 (UI + game loop) uses  Player, Enemy, Bullet, Meteor, Explosion
GameObject (abstract) <- Player, Enemy, Bullet, Meteor, Explosion
IMovable <- Player, Enemy, Bullet, Meteor
```

```mermaid
classDiagram
 class IMovable { <<interface>> +Move() }
 class GameObject { <<abstract>> +Box : PictureBox +IsAlive +Bounds +Update() +Destroy() }
 class Player { +Health +Move() +CanFire() +TakeDamage(n) +Reset() }
 class Enemy { +Type +Hp +Move() +ReadyToFire() +Hit() }
 class Bullet { +Move() }
 class Meteor { +Move() }
 class Explosion
 class Form1 { -timeGameLoop : Timer -enemies -playerFires -enemyFires -meteorsList }
 GameObject <|-- Player
 GameObject <|-- Enemy
 GameObject <|-- Bullet
 GameObject <|-- Meteor
 GameObject <|-- Explosion
 IMovable <|.. Player
 IMovable <|.. Enemy
 IMovable <|.. Bullet
 IMovable <|.. Meteor
 Form1 o-- GameObject
```

| Decision | Merit | Demerit |
|---|---|---|
| Common base class GameObject (PictureBox + IsAlive) | Common code in one place, same removal code for all lists | Every object is a real control (heavier than drawing) |
| Player wraps the PictureBox and ProgressBar from the Designer | Layout can still be changed by drag and drop | Player depends on Windows Forms controls |
| One Enemy class | No duplicate code | Need subclasses for very different enemies |
| Objects mark `IsAlive = false`, form removes them later | No changing a list while looping over it | Removed one tick later |
