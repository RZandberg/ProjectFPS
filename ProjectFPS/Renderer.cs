using System;
using System.Collections.Generic;
using System.Text;

// In order to make the console act as a screen with 3D elements
// i will neet to establish a class that will use an array of pixels
// to represent the screen and then use a method to draw the pixels on the console.

// Each character will act as a pixel
// instead of using a 2D array for vertical and horizontal pixels
// i will instead use a 1D array that will fill the entire grid.
// this is because 1D array's display quicker/ use less processing power

// Therefor the length of the array is equal to WIDTH * HEIGHT

//class renderer will be responsible for creating the pixel screen.

namespace ProjectFPS
{
    public class Renderer
    {
        //variables
        private readonly int width, height;
        private char [] pixels;

        //Constructors
        public Renderer()
        {
            // this is just a default
            width = 120;
            height = 30; 
            pixels = new char[ResolutionCalc()];
        }

        public Renderer(int w, int h)
        {
            // this is custom resolutions
            width = w; 
            height = h; 
            pixels = new char[ResolutionCalc()];
        }

        //getters
        public int GetWidth()
        {
            return width;
        }

        public int GetHeight()
        {
            return height;
        }
        
        
        public int ResolutionCalc()
        {
            int size = width * height;

            return size;//this is the size needed for the 1D array
        }

        public void DrawScreen()
        {
            // This methods entire purpose is printing the screen

            Console.SetCursorPosition(0, 0);
            Console.Write(pixels);
        }

        //next we need a way to change certain pixels and clear pixels
        // clear resets all pixels to space
        // ChangeAt replaces a specific pixel with a given char

        public void ChangeAt(int x, int y , char c)
        {
            //check if pixel is in bounds
            if (x >= 0 && x < width && y >= 0 && y < height)
            {

                // now we have to calculate what char in the array is equal the the (x,y) coordinates
                int point = y * width + x; // 0.... Value ..... 4 800

                //pixels[point] = '▓'; decided to pass in char
                pixels[point] = c;
            }
        }

        public void Clear()
        {
            // we will loop through the array and replace every value
            int i = ResolutionCalc();

            for (int j = 0; j < i; j++)
            {
                pixels[j] = ' ';
            }
        }

        //The fps counter object is just for displaying the fps on the top right
        // fps will be calculated else where
        public void FpsCounter(int fps)
        {
            string fpsCounter = "FPS : N/A";

            if (fps < 9999)
            {
                fpsCounter = "FPS : " + fps.ToString(); 
            }

            
            for (int j = 0; j < fpsCounter.Length; j++)
            {
                ChangeAt(110 + j, 1, fpsCounter[j]);
            }

        }
    }
}
