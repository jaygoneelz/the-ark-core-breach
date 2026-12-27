# The Ark: Core Breach

A first-person sci-fi prototype built in Unity 6. The reactor on the Ark is failing. Find the missing power cores in the supply room and install all four in the reactor sockets to stabilise it.

The station reacts to your progress. While the reactor is unstable, the alarm loops, the alarm lighting is on and the camera shakes. Each installed core powers up its node, and once all four are in, the station switches to its stable lighting and the alarm stops. The objective UI tracks what's left.

Built for INM375 (Game Design) at City St George's, University of London.

![The reactor chamber in its red alarm state, with the reactor core and empty power sockets](docs/reactor-chamber-alarm.jpg)

## Controls

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Look |
| Space | Jump |
| E | Pick up a core / install it in a socket |

You can carry one core at a time.

## Opening the project

1. Install Unity **6.3 LTS (6000.3.0f1)** with Unity Hub.
2. Import the two environment packs from the Unity Asset Store (see below) into the project root so they land in `Assets/Sci Fi Modular Pack` and `Assets/Sci-Fi Styled Modular Pack`.
3. Open `Assets/Scenes/MainChamber.unity` and press Play.

### Asset Store packs

The level art uses two third-party packs. Their licence doesn't allow redistribution, so they aren't in this repo:

- [Sci-Fi Styled Modular Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913)
- [Modular Sci-Fi Corridor](https://assetstore.unity.com/packages/3d/environments/sci-fi/modular-sci-fi-corridor-142811)

The scripts, scene, materials, lighting and settings are all here. Without the packs, the scene opens with missing meshes: you'll only see the reactor sockets in an empty space. The screenshot above shows the level as built, and there's more on [my portfolio](https://jaygoneelz.github.io/?track=games#games).

## Scripts

All gameplay code is in `Assets/Scripts`:

- `MissionManager` runs the objective flow and UI
- `ReactorController`, `ReactorSocket` and `PowerNodeController` handle the alarm and stable states and core installation
- `PlayerController` and `Playerinteraction` handle movement and raycast interaction
- `PickupCore`, `BatteryCoreEffect`, `DoorAutoSlide`, `ReactorRoomTrigger` and `CameraShake` handle pickups, doors, triggers and feedback

## Credits

- Sound effects from Pixabay: [Energy Hum](https://pixabay.com/sound-effects/energy-hum-29083/), [Alarm Siren](https://pixabay.com/sound-effects/alarm-siren-sound-effect-type-01-294194/)
- Environment art from the Asset Store packs listed above

## Licence

[PolyForm Noncommercial 1.0.0](LICENSE). You're free to use, study and change this code for any noncommercial purpose. Commercial use needs my written permission. The third-party art packs aren't included and stay under their own licences.
