
using ProjectFPS;
using System.Diagnostics;


/*test map
Map map = new Map();
map.ShowMap();
Console.Write(map.IsWall(0,0));
Console.Write(map.IsWall(16, 16));
Console.Write(map.IsWall(5, 5));
Console.Write(map.IsWall(-1, 3));
Console.Write(map.IsWall(100, 100));

*/
Console.ReadKey(true);

Renderer render = new Renderer(Console.WindowWidth,Console.WindowHeight);// by matching the width and height to the window it removes flickering
Stopwatch sw = new Stopwatch();
Map map = new Map();
Player player = new Player(map);
Raycaster ray = new Raycaster(player,map,render);


sw.Start();
Console.CursorVisible = false;
Console.OutputEncoding = System.Text.Encoding.UTF8;

double deltatime;
int fps=0;

while (true)
{
    deltatime = sw.Elapsed.TotalSeconds;
    

    if (Console.KeyAvailable)
    {
        ConsoleKey key = Console.ReadKey(true).Key;

        switch (key)
        {
            case ConsoleKey.W:
                player.MoveForward(0.2);
                break;
            case ConsoleKey.S:
                player.MoveBackward(0.2);
                break;
           case ConsoleKey.Q:
                player.LookLeft(0.2);
                break;
            case ConsoleKey.E:
                player.LookRight(0.2);
                break;


        }
    }


    
    sw.Restart();// restarting after saving deltatime starts the timer immediately for the next frame

    if (deltatime > 0 )
    {
        fps =(int)Math.Round(1.0 / deltatime);
    }

    render.Clear();


    ray.DrawColumn();

    render.FpsCounter(fps);
    render.DrawScreen();

    //each loop is a frame
}


