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
The goal of this class is to create a frame. To make the frame, each "Pixel" is a character on the console window. I decided to use a 1D array of characters for this as Console.Write can display it in one call, this then acts as one seamless frame. The method ResolutionCalc() is used to calculate the size of the 1D array using width * height. The method DrawScreen() sets the cursor position to (0,0) and then prints the entire array. The method ChangeAt() changes a single character/pixel at the specified X and Y attributes. The Clear() method resets the entire frame to ' ' characters. And lastly the FpsCounter() method displays a given fps value at the top right of the frame.

The biggest issue I had when building and testing this class was when the resolution(width x height) mismatched with the size of the console window. When this happened the screen would flicker and some parts would be cut off. By initializing values in the constructor it is possible to scale the "screen" size to the window size of the console. All i had to do was add the window sizes as parameters when initializing the class.

```
Renderer render = new Renderer(Console.WindowWidth,Console.WindowHeight);
```

#### Class: Map
The map is actually really simple in concept. It's a 2D plane with walls. So in the Map class I used a 2D jagged array of characters to create a grid and for testing purposes made all the edges walls. In code walls are represented by # and open space is represented as '.'. Then a method called IsWall(x,y) can check a certain cell to see if it's a wall or not.

<img width="400" alt="image" src="https://github.com/user-attachments/assets/05e9ccd7-badb-4c0e-bae6-00899fd9d233" />

#### Class: Player
This class is responsible for tracking the player position and where the player is facing. It also has methods for looking and moving around the map grid. I stored the angle of the player in radians since C# trig functions use radians. Each time MoveForward() or MoveBackward() is called the GetDirX() and GetDirY() methods calculate how much the player needs to move on the x and y axis based off the angle, afterwards the new position is checked using IsWall(x,y) to block the player from walking into walls. All of the player's actions still happen on a 2D plane. 

<img width="400" alt="image" src="https://github.com/user-attachments/assets/b3bc623e-22ba-4781-bf49-49eb0e42a0b6" />

#### Class: Raycaster
This class transforms the 2D logic into a 3D world and uses all the previous classes to achieve this. Raycaster uses a method named GetDistance(angle) that calculates based on the angle the distance to the intercepting wall. It achieves that by simulating a ray that moves in the direction of the given angle until the IsWall() method reads true. 

<img width="400" alt="image" src="https://github.com/user-attachments/assets/f9760fa6-9d7e-473d-b8f1-7185a31171d6" />

Then the DrawColumn() method uses the distance to determine the height of the wall. WallHeight = ScreenHeight/Distance -> so the further the wall is the smaller it is. The gap (where the wall is not) can be divided into two and placed above and below the wall (creating the sky and ground). Now for every column in our renderer I need to use ChangeAt(x,y) to change one whole column to "░░░░░███████░░░░░". This is achieved with three loops, one for the sky/wall/ground (sky and ground will always be the same size).

This is the point where I could test the whole thing for the first time.
The edges were jagged and visibility was bad. I also encountered an issue where when I faced a wall head-on, the center was bigger than the sides.

<img width="400" alt="Fisheye distortion" src="https://github.com/user-attachments/assets/3d95237f-2d07-4eda-b5d9-aafc972c7790" />

This was caused due to the ray traveling further when at an angle compared to straight ahead of the player. 

<img width="400" alt="Fisheye_Fix_Logic" src="https://github.com/user-attachments/assets/0cc1e4eb-27e4-4006-8f8e-31ae5f29c379" />

As shown in the picture the solution is to multiply the distance with Cos(Ray angle - Player angle). 

I also found that there are different size unicode blocks ▁▂▃▄▅▆▇█. I used these to fix the blocky edges and decided to add them above the floor as well. This adds the illusion that all the edges are smoother. In order to use them on console I had to set the console's output encoding to UTF-8 in Program.cs :

```
Console.OutputEncoding = System.Text.Encoding.UTF8;
```
The downside of these steps is that I can't use the other shades(░▒▓█) to show the distance as the steps are only solid. So I am currently trying to use the shades as lighting and keeping the walls solid. I tried shading the floor around the player but removed it since it looked bad. But while trying it I learned how floor casting works:

<img width="400" alt="Floorcasting" src="https://github.com/user-attachments/assets/1f4adc63-0dac-43b0-8855-11dd023c5e53" />

Using the eye height of the player(C) it is possible to calculate a certain point on the floor. This is useful since the floor is not an actual object. So tan θ = HeightOfPlayer / Distance. The height of the player remains constant and the distance changes depending on the input. I also learned that the distance isn't linear: rows near the horizon jump a lot (20, 10, 6.7…), while rows near the bottom of the screen barely change. The further away, the more floor distance each row covers.


### What's next
- Edge and corner lines : I want to clearly differentiate between the walls.
- Use the shading to make the floor look textured/ different.
- The player movement is very awkward: better movement.
- Map maze generation, I want to use algorithms to create a maze for the player to walk through.
- Also want to try and add an enemy.




