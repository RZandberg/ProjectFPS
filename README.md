# ProjectFPS

A 3D raycaster built from scratch in a C# console app. No game engine or graphics library.

---

### Why I'm Building This
I've always enjoyed making video games and I have always been fascinated by them. Over the years I have used and experimented with multiple game engines (Godot, Unity and Unreal, some more briefly than others). However, I have never understood how 3D games actually work without the abstraction these engines give us. Out of a genuine curiosity and in order to improve as a developer I am taking on this project. This also gives me an opportunity to bring OOP fundamentals and C# together and use C# without event handlers and GUIs which I have more experience with. For me this is more than a side project, it's a test and an exercise.

---
### Currently it looks like this
(2026/12/19)
<img width="700" alt="capture_20261219_233516" src="https://github.com/user-attachments/assets/38c37343-661d-4159-893f-ecd1765e81c8" />
<details>
<summary>Earlier progress</summary>
(2026/12/18)
<img width="700" alt="capture_20261219_010012" src="https://github.com/user-attachments/assets/8ba84bd0-53f3-40a0-8dd8-8ac4d111e0cb" />
</details>

---
### How to run it for yourself

**Requirements:** Windows and the .NET 10 SDK (or a recent Visual Studio with .NET 10 installed).

**Visual Studio:** clone the repo, open `ProjectFPS.slnx` and press Run.

**Command line:**
    git clone https://github.com/RZandberg/ProjectFPS.git
    cd ProjectFPS/ProjectFPS
    dotnet run

**Controls**
- `W` / `S`: move forward / backward
- `Q` / `E`: turn left / right

---
### How It Works / What I have learned

#### Class: Renderer
The goal of this class is to create a frame. To make the frame, each "Pixel" is a character on the console window. I decided to use a 1D array of characters for this as console.write can display it in one call, this then acts as one seemless frame. The method ResolutionCalc() is used to calculate the size of the 1D array using width * height. The method DrawScreen() sets the users cursor position to (0,0) and then prints the entire array. The method ChangeAt() changes a single character/pixel at the specified X and Y attributes. The Clear() method resets the entire frame to ' ' characters. And Lastly the FpsCounter() method displays a given fps value at the top right of the frame.

The biggest issue i had when building and testing this class was when the resolution(width x height) mismatched with the size of the console window. When this happened the screen would flicker and some parts would be cut off. By initializing values in the constructor it is possible to scale the "screen" size to the window size of the console. All i had to do was add the window sizes as parameters when initializing the class.

```
Renderer render = new Renderer(Console.WindowWidth,Console.WindowHeight);
```







