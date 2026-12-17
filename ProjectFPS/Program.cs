
using ProjectFPS;
using System.Diagnostics;


Renderer screentest = new Renderer(Console.WindowWidth,Console.WindowHeight);// by matching the width and height to the window it removes flickering
Stopwatch sw = new Stopwatch();

sw.Start();
Console.CursorVisible = false;

double deltatime;
int fps=0;

while (true)
{
    deltatime = sw.Elapsed.TotalSeconds;
    sw.Restart();// restarting after saving deltatime starts the timer immediately for the next frame

    if (deltatime > 0 )
    {
        fps =(int)Math.Round(1.0 / deltatime);
    }

    screentest.Clear();
    screentest.FpsCounter(fps);
    screentest.DrawScreen();

    //each loop is a frame
}
