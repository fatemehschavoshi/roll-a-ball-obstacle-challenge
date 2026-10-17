# Roll-a-Ball: Obstacle Challenge

![Unity](https://img.shields.io/badge/Unity-6-222222?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Gameplay-512BD4?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows%20x64-0078D4?logo=windows&logoColor=white)
![Version](https://img.shields.io/badge/Version-1.0.0-28a745)
![License](https://img.shields.io/badge/License-MIT-blue)

**Roll-a-Ball: Obstacle Challenge** is a 3D arcade game made with **Unity 6 and C#**. Guide a rolling ball through an obstacle course, collect five required Gold Orbs to open the exit gate, earn points, and make your way to the finish area.

This repository includes the Unity project source, gameplay screenshots, and project documentation. A standalone Windows x64 build is also available through GitHub Releases.

## Project Preview

![Starting area and gameplay HUD](docs/images/start-area-gameplay.png)

The HUD shows the current score and Gold Orb progress. Collect all five required Gold Orbs to open the gate and continue through the course.

## Gameplay

| Collecting orbs | Gate unlocked |
|:---:|:---:|
| <img src="docs/images/score-progress-and-closed-gate.png" width="480" alt="Collecting orbs"> | <img src="docs/images/gate-opened-after-orb-collection.png" width="480" alt="Gate unlocked"> |
| The gate stays closed while the objective is incomplete. | Collecting all five required Gold Orbs opens the gate. |
| **Obstacle course** | **Final area** |
| <img src="docs/images/obstacle-course-path.png" width="480" alt="Obstacle course"> | <img src="docs/images/final-maze-area.png" width="480" alt="Final maze"> |
| Navigate narrow paths and elevated platforms. | Continue through the final section of the level. |


### Level Complete

![Level cleared screen](docs/images/level-cleared-final-screen.jpg)

Reach the finish area to complete the level and display the final completion message.

## Features

- **Physics-based movement:** control the ball using Unity Rigidbody physics.
- **Camera-relative controls:** move through the level using directional input.
- **Collectibles and scoring:** collect Gold Orbs and other items to progress and increase the score.
- **Unlockable gate:** collect the five required Gold Orbs to open the progression gate.
- **Gameplay HUD:** view the score, collection progress, and in-game messages.
- **Obstacle course:** travel across elevated paths, narrow platforms, and the final maze area.
- **Fall recovery:** recover the player after falling from the course.
- **Level completion:** reach the finish trigger to complete the level.
- **Audio settings:** background music, sound effects, an Audio Mixer, and separate Music/SFX sliders.
- **Saved audio preferences:** volume settings are stored with Unity `PlayerPrefs`.

The project also contains supporting timer and checkpoint scripts that can be used when extending the gameplay.

## Controls

| Action | Input |
|---|---|
| Move the ball | `W`, `A`, `S`, `D` |
| Alternative movement | Arrow keys |
| Adjust music volume | Music slider in the game UI |
| Adjust sound effects | SFX slider in the game UI |
| Exit the Windows build | `Alt + F4` |

## How the Game Works

1. Start in the arena with a score of `0` and Gold Orb progress at `0/5`.
2. Collect the five required Gold Orbs while navigating the starting area.
3. Once the counter reaches `5/5`, the exit gate opens.
4. Continue through the obstacle paths and avoid falling from elevated platforms.
5. Reach the final area and enter the finish zone.
6. The game displays the level-completion message.

The main gameplay route has been tested, including collectible progress, gate opening, the obstacle sections, and the finish screen. The level is built as one Unity scene, with sections named `A_Arena`, `B_Path`, `C_Path`, and `D_Arena`.

## Built With

- **Unity:** `6000.0.58f1` (Unity 6)
- **C#:** gameplay and UI logic
- **Rigidbody physics:** ball movement and physical interactions
- **Unity UI and TextMesh Pro:** score, progress, and messages
- **Unity AudioSource and Audio Mixer:** music and sound effects
- **PlayerPrefs:** saving audio preferences
- **Cinemachine:** virtual camera setup

## Project Structure

```text
roll-a-ball-obstacle-challenge/
├── Assets/
│   ├── Audio/
│   ├── Materials/
│   ├── Prefabs/
│   ├── Scenes/
│   │   └── SampleScene.unity
│   ├── Scripts/
│   │   ├── Gameplay/
│   │   └── Systems/
│   ├── Settings/
│   └── TextMesh Pro/
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
├── ProjectSettings/
├── docs/
│   └── images/
├── .gitignore
├── LICENSE
├── README.md
└── THIRD_PARTY_NOTICES.md
```

Unity `.meta` files are included with their corresponding assets to preserve references between scenes, scripts, materials, and other project files. Unity's generated cache and local editor settings are excluded from version control.

## Main Gameplay Scripts

The project includes 16 custom C# scripts under `Assets/Scripts/`.

| Script / component | Responsibility |
|---|---|
| `PlayerController` | Reads movement input and controls the ball using Rigidbody physics. |
| `GameManager` | Tracks collectible progress, score, game events, and the win state. |
| `Collectible` | Handles collectible interactions, score updates, and pickup effects. |
| `GateController` | Opens the progression gate when the required collectible count is reached. |
| `UIHud` | Updates the score, Gold Orb counter, and gameplay messages. |
| `FailOnFall` | Detects when the player falls below the configured level height. |
| `RespawnManager` | Handles player recovery and resets Rigidbody movement. |
| `Checkpoint` | Contains checkpoint-related logic for extending the recovery system. |
| `BTimer` | Provides a countdown timer component for timed gameplay sections. |
| `FinishZone` | Handles the finish trigger and level-completion feedback. |
| `FinishTriggerBuilder` | Sets up the trigger area used to detect level completion. |
| `AudioManager` | Manages background music and sound-effect playback. |
| `AudioOptions` | Connects the Music/SFX sliders to mixer settings and saved preferences. |
| `PlayerBumpSFX` | Supports sound effects for collisions with obstacles. |
| `SFXHub` | Provides a helper for playing sound effects. |
| `SpinY` | Rotates objects around the vertical axis. |

## Download and Play on Windows

Download the latest Windows build from the [GitHub Releases page](https://github.com/fatemehschavoshi/roll-a-ball-obstacle-challenge/releases).

For version `1.0.0`, the build archive is named:

`Roll-a-Ball-Obstacle-Challenge-v1.0.0-Windows.zip`

To play:

1. Download the Windows ZIP from the release.
2. Extract the archive.
3. Open the extracted `Roll-a-Ball-Obstacle-Challenge-v1.0.0-Windows` folder.
4. Run **`Roll-a-Ball - Obstacle Challenge.exe`**.

Keep the executable and its accompanying `_Data` folder and runtime files together. Do not move the `.exe` out of the build folder.

**You do not need Unity installed to play the Windows build.** This build targets Windows x64.

## Open the Project in Unity

### Requirements

- Unity Hub
- Unity Editor `6000.0.58f1` (Unity 6)

### Clone the repository

```bash
git clone https://github.com/fatemehschavoshi/roll-a-ball-obstacle-challenge.git
cd roll-a-ball-obstacle-challenge
```

### Open and run

1. Open Unity Hub.
2. Select **Add project from disk** and choose the cloned repository folder.
3. Open the project with Unity `6000.0.58f1`.
4. Let Unity import the assets and resolve the project packages.
5. Open `Assets/Scenes/SampleScene.unity`.
6. Press **Play** to run the game in the Editor.

## Build for Windows

To create your own Windows build from the Unity project:

1. Open **File → Build Profiles**.
2. Select **Windows** and the **Intel 64-bit** architecture.
3. Make sure `Assets/Scenes/SampleScene.unity` is included in the Scene List.
4. Keep **Development Build** disabled for a normal player release.
5. Select **Build** and choose an output folder outside the Unity project.
6. Run the generated executable from its build folder.

## Unity Development Screenshots

These screenshots show the project setup and level layout inside Unity.

| Unity Editor | Scene layout |
|:---:|:---:|
| ![Unity Editor overview](docs/images/unity-editor-overview.png) | ![Unity scene overview](docs/images/unity-scene-overview.png) |
| Project hierarchy, Scene, Project, and Inspector views. | Layout of the arena and obstacle paths. |

| Player setup | Game view |
|:---:|:---:|
| ![Player Inspector overview](docs/images/player-inspector-overview.png) | ![Unity Game view preview](docs/images/game-view-preview.png) |
| Player physics and related components. | The game running in Unity with its HUD. |

## Possible Future Improvements

- Add more levels and obstacle types.
- Expand timer and checkpoint gameplay.
- Add a restart option and an in-game menu.
- Add configurable controls.

## License and Third-Party Assets

The original project code and documentation are provided under the [MIT License](LICENSE), copyright © 2026 **fatemehschavoshi**.

The project also uses third-party assets and packages. Their original licenses and terms still apply; see [`THIRD_PARTY_NOTICES.md`](THIRD_PARTY_NOTICES.md) for details. The MIT license does not replace the licenses of third-party content.

## Developer

Developed by **[fatemehschavoshi](https://github.com/fatemehschavoshi)** as a Unity and C# game-development project.
