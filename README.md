# ProjectFPS

A Doom-style **3D ASCII raycaster** built from scratch in a plain C# console app—no Unity, no Godot, and no graphics libraries.

---

### Why I'm Building This
I've made games using engines before, so I wanted to strip away the safety net and figure out how 3D perspective actually works under the hood. It's a fun excuse to satisfy my curiosity, brush up on my C# and OOP fundamentals, and see what happens when you turn raw trigonometry and 2D arrays into a playable 3D hallway inside a terminal window.

---

### How It Works
- **Custom Console Renderer:** Uses a flat 1D `char` buffer (`y * width + x`) to overwrite the terminal in one single pass per frame—keeping things smooth and flicker-free without `Console.Clear()`.
- **Frame-Independent Loop:** Driven by `System.Diagnostics.Stopwatch` and `deltaTime` so movement and frame timing stay consistent.
- **Pure C# Raycasting:** Casts rays across a 2D grid map for every column on screen, calculates wall distances, fixes fisheye distortion, and shades walls with ASCII characters (`█`, `▓`, `▒`, `░`) based on depth.
- **Modular Structure:** Built with clean separation between rendering, map data, player state, and raycasting logic.


