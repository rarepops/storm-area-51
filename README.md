# storm-area-51

A meme kart game from September 2019: they can't stop all of us. Drive a kart
across a low-poly Area 51 desert and rescue as many aliens as you can before the
timer runs out. Built in Unity (2018.4) on top of the official Karting
Microgame.

## How it works

- **Kart through the desert.** Movement is a customized version of the Unity
  Karting Microgame (`KartMovementV2`, `WheelParticles`, engine audio) driving a
  kart around an open low-poly desert terrain.
- **Save the aliens.** Aliens (including **Howard the Alien**) wander the map and
  get abducted by UFOs / flying saucers. Reach them in time and you rescue them —
  `AlienManager` keeps the world stocked, and each save bumps your score.
- **Beat the clock.** `GameManager` is a persistent singleton holding your
  **Score** (aliens saved) and a ~3-minute countdown; when it ends you go to the
  end screen, which spawns one celebratory alien per point you scored
  (`AlienSpawnerEnd`) and shows your "Aliens Saved" tally.
- **Vibes.** A bobbing "Luminati" UFO with particles and audio, spinning props
  (`Rotator`), and the desert pack set the meme tone.

## Project layout

```
Assets/
  Scripts/
    GameManager.cs                 # persistent score + countdown
    Alien.cs / AlienManager.cs /
      AlienEnd.cs / AlienSpawnerEnd.cs   # the aliens to rescue
    Kart Movement/KartMovementV2.cs / WheelParticles.cs   # custom kart handling
    Luminati.cs / Rotator.cs / ScoreAndTime.cs / GameOverText.cs
  Scenes/      # Main (the game), EndGame (results)
  Models/      # Howard The Alien, UFO / flying saucer
  Packs/       # Unity Karting Microgame + Free Low Poly Desert Pack
  Prefabs/ , Materials/ , Sounds/ , Gizmos/ (Cinemachine)
Packages/ , ProjectSettings/        # Unity 2018.4 project
```

## Running it

Open the folder with **Unity 2018.4** (`ProjectSettings/ProjectVersion.txt` pins
`2018.4.8f1`) and load `Assets/Scenes/Main.unity`. Binary assets use **Git LFS**,
so run `git lfs install` before cloning to pull the models, textures, and terrain.

## License

Copyright © 2019–2026 Rares-Sebastian Popa.

Licensed under the [PolyForm Strict License 1.0.0](LICENSE.md) — you may read and
run the software for noncommercial purposes, but may not distribute it or
distribute modified versions. See [LICENSE.md](LICENSE.md) for the full terms.
