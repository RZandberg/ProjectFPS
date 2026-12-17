using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

// So for the map i plan on using the same concepts in renderer.
// a predefined grid we dont need to ever change.
// since the map is only going to determine where walls need to be rendered and how far they are
// i will represent walls using # and open space using .

// the biggest difference from renderer is that it uses a 2D array

//   ################   <-- example of map
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   #..............#
//   ################

namespace ProjectFPS
{
    public class Map
    {
        //variables
        private readonly int x, y;
        private readonly char[][] grid;

        //constructors
        public Map()
        {
            x = 16;
            y = 16;
            grid = new char[y][];

            FillGrid(); // calling it here so that the map fills when called.aa
        }

        //getters

        public int GetX()
        {
            return x;
        }

        public int GetY()
        {
            return y;
        }
        
        
        public void FillGrid()
        {
            //populate array grid[y] with arrays.
            // every first and last value turns into #, this makes it a room/cube
            for (int i = 0; i < y; i++)
            {
                grid[i] = new char[x];

                for (int k  = 0; k < x; k++)
                {
                    if(i == 0 || i == y-1 || k == 0 || k == x-1  )
                    {
                        grid[i][k] = '#';
                    }
                    else
                    {
                        grid[i][k] = '.';
                    }
                }
            }
        }

        public bool IsWall(int x1, int y1)
        {
            if (x1 >= 0 && y1 >= 0 && x1 < x && y1 < y)
            {
                if (grid[y1][x1] == '#')
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else 
            { 
                return true; // this is out of bounds but this could be seen as a wall?
            }
            
        }

        //just to test what the map actually looks like
        public void ShowMap()
        {
            for (int i = 0; i < y; i++)
            {
                Console.WriteLine(grid[i]);
            }
                
        }
        
    }
}
