# 🔧 Fix Anything — Gametopia Hanoi 2026

<div align="center">

![Unity](https://img.shields.io/badge/Unity-6000.3.9f1-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Pipeline](https://img.shields.io/badge/Render%20Pipeline-URP%203D-blue?style=for-the-badge)
![Event](https://img.shields.io/badge/Game%20Jam-Gametopia%20Hanoi%202026%20(PTIT)-orange?style=for-the-badge)

**A 3D first-person puzzle prototype built during the Gametopia Hanoi 2026 Game Jam (PTIT), centered around environmental interaction, item inspection, timed events, and a pipe-rotation repair minigame.**

</div>

---

## 🎮 Overview

Built under game jam time constraints for **Gametopia Hanoi 2026 by PTIT (March 2026)**, **Fix Anything** is a first-person 3D prototype where players explore an environment, gather repair tools, inspect objects, survive timed door/NPC sequences, and repair broken fixtures through an interactive pipe-rotation puzzle.

---

## ✨ Implemented Features

* **First-Person Controller & Flashlight:** 3D movement (`FirstPersonMovement`, sprint, crouch, jump, zoom), smoothed camera look (`FirstPersonLook`), and toggleable flashlight (`FlashLight`, `PickupFlashLight`).
* **Raycast Interaction & 3D Object Inspection:** Center-screen Physics Raycast (`PlayerInteraction`, `FPDoorInteractor`) with `QuickOutline` visual hover highlights, `UnityEvent`-driven `Interactable` hooks, and 3D object inspection (`Object_Interact`: lerps props to camera inspect point with mouse rotation).
* **Tool-Gated Pipe-Rotation Minigame:** Collecting the hammer (`HammerItem` → `InventoryManager` + `HUDController` notifications) unlocks the repair station (`ToiletController`), switching to a dedicated puzzle camera (`puzzleCamera`) to solve the rotating pipe alignment puzzle (`PipeScript`, `GameManager`).
* **Doors & Timed Chase Sequence:** Smooth rotating doors (`DoorControler`, `DoorTrigger`) paired with a timed countdown trigger (`DoorTriggerAndTimeRem`) that locks camera focus, disables player movement scripts, and launches an `NPCController` waypoint sequence.

---

## 🕹️ Controls

| Key | Action |
| :--- | :--- |
| `W A S D` + Mouse | Move & Look |
| `Left Shift` | Sprint |
| `E` | Interact / Open Doors / Pick Up Tools |
| `F` | Toggle Flashlight |
| `Left Click` | Rotate inspected item / Rotate puzzle pipes |
| `Q` / `Escape` | Exit inspection or puzzle view |

---

## 📁 Project Structure

```text
Assets/
├── Scenes/
│   └── SampleScene.unity           # Main jam prototype scene
└── Scripts/
    ├── FirstPersonMovement.cs      # Rigidbody FPS movement & speed overrides
    ├── FirstPersonLook.cs          # Clamped smoothed camera look
    ├── Components/                 # Crouch, Jump, Zoom, GroundCheck, FirstPersonAudio
    ├── PlayerInteraction.cs        # Raycast interaction + QuickOutline feedback
    ├── Interactable.cs             # UnityEvent-based interactable component
    ├── Object_Interact.cs          # 3D item inspection & mouse rotation
    ├── FPDoorInteractor.cs         # Door raycast interactor
    ├── DoorControler.cs            # Smooth door rotation + SFX
    ├── DoorTrigger.cs              # Proximity door trigger (Player/NPC)
    ├── DoorTriggerAndTimeRem.cs    # Countdown timer, camera lock & NPC event trigger
    ├── NPCController.cs            # Waypoint chase & dialogue display
    ├── HammerItem.cs               # Collectible repair tool
    ├── InventoryManager.cs         # Tool possession state & HUD icon
    ├── HUDController.cs            # Interaction prompts & notifications
    ├── ToiletController.cs         # Puzzle camera switcher & completion state
    ├── PipeScript.cs               # Interactive pipe rotation & alignment check
    ├── GameManager.cs              # Pipe puzzle win-condition tracker
    └── FlashLight.cs / PickupFlashLight.cs
```

---

## 🚀 Getting Started

1. Clone this repository:
   ```bash
   git clone https://github.com/Towie1206/Gametopia2026.git
   ```
2. Open the project folder in **Unity Hub** using **Unity 6 (`6000.3.9f1`)** or newer.
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

---

## 👤 Author

**Nguyen Cong Bang** — Game Developer / Game Designer  
GitHub: [@Towie1206](https://github.com/Towie1206) • Itch.io: [towie1206.itch.io](https://towie1206.itch.io)
