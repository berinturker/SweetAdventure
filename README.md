# SweetAdventure

![Unity](https://img.shields.io/badge/Unity-6000.0.69f1-000000?logo=unity)
![Status](https://img.shields.io/badge/status-prototype-orange)
![License](https://img.shields.io/badge/license-Unlicensed-lightgrey)

SweetAdventure is a small 2D Unity game project focused on simple movement, collectible mechanics, health management, and win/lose conditions. It is a lightweight prototype with a start scene, a main gameplay level, and basic UI feedback.

## Screenshots

<img width="962" height="544" alt="Ekran Resmi 2026-07-04 20 45 49" src="https://github.com/user-attachments/assets/8d4bd91b-cfb8-421d-b903-202b427cec5e" />
<img width="960" height="544" alt="Ekran Resmi 2026-07-04 20 45 33" src="https://github.com/user-attachments/assets/deaabaf0-ebb6-4b19-a8ca-50a9e81585ce" />

## Features

- Move the player with the WASD keys
- Collect items to increase your score and progress toward victory
- Collect refreshment items to restore health
- Lose the game when health reaches zero
- Pause and resume gameplay with the Escape key
- Switch between a start scene and the main game scene

## How to Play

1. Open the project in Unity 6000.0.69f1 or a compatible version.
2. Open the StartScene scene.
3. Press Play.
4. Use the WASD keys to move around the level.
5. Collect the required items to win.
6. Avoid letting your health drop to zero.
7. Press Escape to pause or resume the game.

## Controls

- W / A / S / D — Move the character
- Escape — Pause or resume the game

## Project Structure

- Assets/Scripts/PlayerController.cs — Handles player movement, health, win/lose logic, and pause behavior
- Assets/Scripts/UIManager.cs — Updates the HUD, health bar, and collectible counter
- Assets/Scripts/SceneLoader.cs — Loads scenes and exits the game
- Assets/Scripts/Collactable.cs — Defines collectible item behavior
- Assets/Scenes/StartScene.unity — The opening/start screen
- Assets/Scenes/Level1.unity — The main gameplay level

## Development Notes

This project uses Unity’s built-in 2D systems and standard Unity UI components. It is currently a compact prototype that can be expanded with more levels, enemies, animations, and sound effects.

## License

This project is currently unlicensed.

## Contributing

Feel free to fork the project, improve the mechanics, or add new content. If you make changes, open a pull request with a clear description of what was added or fixed.
