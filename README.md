# Unicorn Jungle Dash 🦄🌴

A side-scrolling 3D runner for Android, made with **Unity 6**. A unicorn gallops left to right along giant jungle branches, jumping the gaps, dodging snakes, beehives, thorns and rolling coconuts, and collecting crystals.

> 📘 বাংলা গাইড: [docs/GUIDE_bn.md](docs/GUIDE_bn.md)

![Concept art](docs/concept.png)
*Concept art of the target look. The in-game stand-in shapes are simpler until you add real models.*

## Features

- **One-touch controls**: tap to jump, tap again in the air to double jump, hold to glide with the wings. Mouse and Space/Up arrow work in the editor.
- **5 jungle levels**, each with its own look and difficulty:
  1. Morning Jungle
  2. Rainy Jungle: rain, slippery branches
  3. Waterfall Jungle: bigger gaps
  4. Sunset Jungle: faster
  5. Firefly Night: the hardest
- **Endless-style generation**: branches, gaps, hazards and crystals are generated fresh every run. Every level was checked with a simulated player over 1,000 random runs to make sure all jumps are possible.
- **Hazards**: coiled snakes, thorny vines, hanging beehives (run under them) and coconuts that roll at you.
- **Pickups**: crystals (currency), golden fruit (bonus), and power-ups: Shield, Magnet and Rainbow Run.
- **Progress**: unlock levels, best score per level, and 4 unicorns to buy with crystals. Saved on the device.
- **Screens**: title, level select, unicorn shop, HUD with a level progress bar, pause, game over and level complete.
- **Sound effects generated in code**, so no audio files are needed.
- **Real art slots**: drop realistic models (horse, trees, snake...) into one asset and the game uses them. Until then it builds stand-in shapes in code, so it runs immediately.

## Getting started

1. Install **Unity Hub** and **Unity 6** (6000.0 LTS) with **Android Build Support**.
2. In Unity Hub, click **Add → Add project from disk** and choose this folder.
3. Open it. On first open, the project sets itself up automatically. It creates `Assets/Scenes/Main.unity`, the `GameArt` slots asset and the sky material, adds the scene to Build Settings and sets landscape orientation. You can run this again from the menu: **Unicorn Jungle → Set Up Project**.
4. Press **Play**.

> If Unity asks to enable the new Input System backends, click **Yes**. The game supports both input systems.

## Adding realistic art

1. Import models from the Asset Store, Sketchfab or Fab.
2. Select **Assets/Resources/GameArt** and drag prefabs into its slots:

| Slot | What to put there |
|---|---|
| Unicorn Prefab | A horse or unicorn model **facing +Z**. Adjust `Unicorn Scale` / `Unicorn Yaw Offset` if needed. |
| Branch Prefab | A straight log or branch **1 unit long along X**, top surface at Y = 0 (it gets stretched). |
| Tree / Bush Prefabs | Background vegetation. |
| Snake, Thorn, Beehive, Coconut | Hazards (pivot at the bottom). |
| Crystal, Fruit | Pickups. |
| Skybox | Any skybox material (an HDRI looks great). |

If your horse has an **Animator**, the game drives these parameters when they exist: `Speed` (float), `Grounded` (bool), `Gliding` (bool), `Jump` (trigger) and `Hit` (trigger).

### URP (optional)

The project uses the Built-in render pipeline, which works with most assets. If your assets need URP, create a new project from the **Universal 3D** template and copy this project's `Assets` folder into it. The code works in both pipelines.

## Build for Google Play

1. Open **File → Build Profiles** (Build Settings in older versions), choose **Android** and click **Switch Platform**.
2. In **Player Settings**:
   - Set **Company Name** and **Product Name**.
   - Set **Package Name**, for example `com.yourname.unicornjungle`.
   - Set **Minimum API Level** to 24 or higher, **Target API Level** to the highest installed, and **Scripting Backend** to **IL2CPP** with **ARM64** checked.
3. Under **Publishing Settings**, create a **Keystore** and keep it safe. It is ignored by git on purpose.
4. Check **Build App Bundle (Google Play)** and click **Build** to get the `.aab` file.

## Project structure

```
Assets/
  Scripts/
    GameManager.cs        game loop, camera, lighting per level, all screens
    World.cs              branch/gap generation, hazards, pickups, background, rain, fireflies
    UnicornController.cs  run, jump, double jump, glide, collisions, power-ups, animation
    LevelTheme.cs         the 5 levels: colors, speed, gaps, hazard chance (add more here)
    Shapes.cs             stand-in models built from primitives
    GameArt.cs            slots for your own models
    UIKit.cs              rounded UI built in code
    SaveData.cs           progress saved with PlayerPrefs
    InputHelper.cs        touch/mouse/keyboard, old and new Input System
    Sfx.cs                generated sound effects
    Editor/ProjectSetup.cs  one-time project setup
  Resources/Fonts/Fredoka.ttf
Packages/manifest.json
ProjectSettings/ProjectVersion.txt
```

## Tuning

- **Difficulty per level** (speed, gap sizes, hazard chance, length): `LevelTheme.cs`.
- **Jump height and glide**: constants at the top of `UnicornController.cs`.
- **Skin prices**: `GameManager.SkinPrices`.

## License

- Code: MIT ([LICENSE](LICENSE))
- Font: Fredoka, SIL Open Font License 1.1 ([Assets/Resources/Fonts/Fredoka-OFL.txt](Assets/Resources/Fonts/Fredoka-OFL.txt))
