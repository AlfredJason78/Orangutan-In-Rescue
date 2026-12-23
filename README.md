<h1 align="center">🦧🔥 Orangutan In Rescue</h1>

<p align="center">
  <a href="docs/trailer.mp4">
    <img src="docs/preview.gif" alt="Orangutan In Rescue – gameplay trailer" width="720">
  </a>
  <br>
  <b><a href="docs/trailer.mp4">▶ Watch the full trailer (1:30)</a></b>
</p>

<video src="docs/trailer.mp4" poster="docs/trailer-thumbnail.jpg" controls muted width="720"></video>

<p align="center">
  A 2D platformer made in Unity where you play a firefighter racing through a burning rainforest to save orangutans.
</p>

---

## 📖 About

The rainforest is on fire and the orangutans are trapped. You are the firefighter with a water hose, and you are their only hope. Climb, jump and spray your way through the jungle, put out the blocking flames, avoid the spikes, and **rescue all 3 orangutans** before the forest is lost.

Fire trucks scattered across the map act as **checkpoints**, so a mistake only sends you back to the last truck you touched.

## 🎯 Objectives

- Find and rescue **all 3 orangutans** hidden around the level (tracked by the `0/3` counter in the HUD).
- Put out the fires that block your path (you can't walk through them).
- Avoid spikes and don't fall off the map.
- Rescue the last orangutan to win.

## 🎮 How to Play

| Key | Action |
| --- | --- |
| **A / D** | Move left / right |
| **W** | Jump (hold for a high jump, tap for a short hop) |
| **Space** (hold) | Spray water |
| **↑ / ↓** | Aim the hose up / down |
| **Esc** | Pause menu |

## ⚙️ Game Mechanics

- **Water hose** – Hold `Space` to shoot a stream of water. The stream droops with gravity, has a limited range, and stops when it hits a wall or object. Aim with the arrow keys (from -45° to +75°).
- **Fires** – Solid blocks of flame that block your way. Aim water at them to put them out; they shrink as they take damage. **Blue fires** are tougher and take longer to extinguish.
- **Spikes & pits** – Touching spikes or falling below the map kills you and sends you back to your last checkpoint.
- **Fire truck checkpoints** – Touch a fire truck to save your spot. Its siren flashes red and blue while it is the active checkpoint.
- **Rescuing orangutans** – Just walk into an orangutan to save it. Rescue all 3 to finish the level.
- **Platforming feel** – Includes *coyote time* (you can still jump just after leaving a ledge), *jump buffering* (pressing jump slightly before landing still counts) and variable jump height.
- **Camera** – Smoothly follows the player and never shows beyond the edges of the map.
- **Menus** – Main menu, pause menu (resume / restart / quit to menu) and a win screen.

## 🛠️ Built With

- **Unity 6** (editor version `6000.6.6f1`)
- Universal Render Pipeline (2D lights for the fire truck sirens)
- TextMeshPro, Unity Input System package, 2D physics

## 💻 Run It in Unity

### Requirements

- [Unity Hub](https://unity.com/download)
- Unity Editor **6000.6.6f1** (the version in `ProjectSettings/ProjectVersion.txt`; Unity Hub will offer to install it)
- [Git](https://git-scm.com/)

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/AlfredJason78/Orangutan-In-Rescue.git
   ```
2. Open **Unity Hub** → **Add** → **Add project from disk**, and select the cloned `Orangutan-In-Rescue` folder.
3. Open the project with Unity `6000.6.6f1`. The first import may take a few minutes.
4. In the **Project** window, open `Assets/Scenes/Main Menu.unity`.
5. Press the **▶ Play** button at the top of the editor and click **Play** in the menu.

### Build a standalone game

1. Go to **File → Build Profiles** (or **Build Settings**).
2. Make sure both `Main Menu` and `Game` scenes are in the scene list (Main Menu first).
3. Pick your platform (Windows / macOS / Linux / WebGL) and click **Build**.

## 📁 Project Structure

```
Assets/
├── Scenes/      Main Menu, Game
├── Scripts/     PlayerMovement, WaterSprayer, Fire, Orangutan, Checkpoint,
│                DeathZone, GameManager, CameraFollow, MainMenu
├── Sprites/     Player, orangutan, fire, fire truck, spikes, trees, background, UI
└── TextMesh Pro/
docs/            Trailer and README media
```

## 🤝 Contributing

Ideas and pull requests are welcome! Fork the repo, create a branch, and open a PR.

## 📜 License

No license has been specified yet. Add a `LICENSE` file to tell others how they can use this project.
