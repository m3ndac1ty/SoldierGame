# Soldier Rush — Hyper-Casual 3D Runner/Shooter

A mobile-first (portrait) 3D runner/shooter in the style of the "squad runs forward,
shoots numbered objects, and picks number gates to grow the army" ads. Built in
**Unity + C#** for **iOS and Android**.

The core gameplay is real and complete: auto-run, auto-shoot, drag steering, number
gates that actually change squad size, destructible numbered barrels, enemies, a boss
fight with a health bar, win/lose flow, coins, and an upgrade shop.

---

## How to open and play (60 seconds)

1. Install **Unity 2022.3 LTS** (any 2022.3.x patch) via Unity Hub. Include the
   **Android** and/or **iOS** build modules if you want device builds.
2. In Unity Hub: **Add ▸ Add project from disk** → select this repository folder.
   Open it. Unity will import and generate its `Library/` (first open takes a minute).
3. Open the scene **`Assets/Scenes/Main.unity`**.
4. In the **Game** view, set the aspect to a **portrait** ratio (e.g. add a
   `1080x1920 Portrait` resolution in the aspect dropdown).
5. Press **Play**. Click **PLAY** on the start screen.
6. **Drag left/right with the mouse** (or finger on device) to steer the squad.

That's it — there is nothing to wire up in the Inspector. The scene contains a single
`Bootstrap` GameObject; everything else (road, squad, camera, UI, level content) is
constructed at runtime by `GameBootstrap`. This makes the project robust and diff-able,
and it drops straight into a real art/prefab pass later.

---

## What you can do in the prototype

- **Move**: drag horizontally to slide the whole squad across the road.
- **Shoot**: soldiers auto-fire forward; more soldiers = more bullets = more damage.
- **Gates**: run through `+15`, `x2`, `-34`, `÷2`, `+40`… Green = good, red = bad. The
  squad count changes instantly and the formation grows/shrinks.
- **Barrels**: numbered barrels (e.g. `76`) lose their number as you shoot them, then
  explode. Some reward reinforcements.
- **Enemies**: an enemy group blocks the path — shoot it or lose soldiers on contact.
- **Boss**: at the finish the squad stops, a boss health bar appears, and it's a race —
  kill the boss before it grinds your squad down.
- **Win/Lose**: victory pays coins (with a bonus multiplier for big squads); wipeout
  shows a retry screen.
- **Upgrades**: spend coins on Fire Rate, Damage, Starting Squad, and Move Speed. These
  persist between sessions and apply to your next run.

Two levels are included; beating one advances you to the next.

---

## Controls

| Context | Input |
|---|---|
| Steer squad | Mouse drag (editor) / touch drag (device) |
| Menus | Click / tap buttons |

Movement is drag-relative and clamped to the road width.

---

## Project structure

```
Assets/
  Scenes/Main.unity            # single-GameObject bootstrap scene
  Scripts/
    Core/                      # GameManager, GameBootstrap, pooling, helpers, audio
    Player/                    # PlayerInputController, CameraController
    Squad/                     # SquadController, Soldier, FormationManager, AutoShooter
    Gates/                     # Gate, GateType
    Combat/                    # IDamageable, Damageable, Bullet, EffectsManager, FloatingText
    Enemies/                   # Barrel, Enemy, Boss
    Levels/                    # LevelData, LevelLibrary, LevelManager
    UI/                        # UIManager, WorldLabel
    Upgrades/                  # UpgradeManager, CurrencyManager, SaveManager, UpgradeType
    Config/                    # LevelConfigSO (ScriptableObject authoring)
  Prefabs/ Materials/          # reserved for the art pass
ProjectSettings/               # portrait orientation, mobile physics, build scene list
Packages/manifest.json         # minimal package set
```

### Key systems

- **`GameBootstrap`** — builds and wires the whole game on Play.
- **`GameManager`** — owns game state (`Ready/Playing/Win/Lose`) and broadcasts changes.
- **`SquadController`** — the heart: authoritative squad count, auto-run, steering,
  formation sync, and gate/hazard routing. The *number* is the source of truth; soldier
  avatars (capped for performance) visualise it.
- **`FormationManager`** — computes the centred grid formation for any count.
- **`AutoShooter` + `Bullet`** — pooled projectiles; damage scales with squad size.
- **`Gate` / `GateType`** — `Add / Subtract / Multiply / Divide`, clamped at zero.
- **`Damageable` / `IDamageable`** — shared health for barrels, enemies, and the boss.
- **`LevelManager` + `LevelData` + `LevelLibrary`** — builds the world from data and
  drives boss activation and win/lose.
- **`UIManager`** — builds the entire HUD and all screens in code (no fonts required).
- **`UpgradeManager` / `CurrencyManager` / `SaveManager`** — coins, upgrades, PlayerPrefs.

---

## Design notes / how it stays faithful to the ad

- **Real number gates**: `count = op(count, value)`, clamped ≥ 0; hitting zero loses.
- **Center-based lane selection**: the squad's *hitbox* is deliberately narrow so a
  centred squad only triggers the lane it steers into — you genuinely choose a gate.
- **Damage scales with squad**: every soldier contributes bullets, so growing the army
  visibly increases DPS, exactly like the ads.
- **Fun in 10 seconds**: Level 1 opens with an immediate three-gate choice, then a
  shootable barrel, an enemy group, a second gate choice, and the boss.

---

## Adding more levels

Two ways, both supported:

1. **In code (fastest):** add a `BuildLevelN()` method in
   `Assets/Scripts/Levels/LevelLibrary.cs` and bump `Count`. Levels are plain data:
   gate rows, barrels, enemies, boss stats.
2. **As assets (designer-friendly):** `Create ▸ SoldierGame ▸ Level Config` makes a
   `LevelConfigSO` you can edit in the Inspector. Assign an array of them to the
   `LevelManager`'s `levelConfigs` field and they take priority over the code levels.
   `LevelConfigSO.ToLevelData()` converts to the runtime format.

---

## Building for mobile

- **Portrait** orientation is set in `ProjectSettings` and forced at runtime in
  `GameBootstrap`.
- **Android**: `File ▸ Build Settings ▸ Android ▸ Switch Platform`, then `Build`.
  Application id is `com.soldiergame.app` (change in `Player Settings`).
- **iOS**: switch platform to iOS, `Build`, then open the Xcode project and sign it with
  your team.
- Performance choices already in place: **bullet pooling**, **kinematic trigger physics**
  (no expensive rigidbody resolution), **unlit flat materials**, **shadows off**, and a
  **cap on visible soldiers** while the true count is unbounded.

---

## Known simplifications (intentional MVP scope)

- Visuals are coloured primitives (capsules/cubes/cylinders). The code is structured so a
  prefab/art pass replaces `PrimitiveFactory` calls without touching gameplay.
- Audio is wired through `AudioManager` with placeholder hooks — drop clips onto its
  fields to enable SFX.
- Hit sparks currently instantiate small effects; pooling them is a good next perf step.

---

## Roadmap (suggested next steps)

1. Art pass: replace primitives with low-poly prefabs; add a soldier run animation.
2. More levels + a simple procedural generator using the existing `LevelData` shape.
3. Real SFX/music, haptics.
4. More gate/hazard variety (spikes, rotating blades, moving enemies, falling rocks).
5. Meta progression: daily rewards, offline income, more upgrade tracks.
