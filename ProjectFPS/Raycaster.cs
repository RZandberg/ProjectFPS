using System;
using System.Collections.Generic;
using System.Text;

// the purpose of raycaster is to actually turn what is happening into frames
// so far we have a class for the frames, the map and the player. All keeping track of those individual parts
// but you cant actually see it

// the core idea here is to project a "ray" from the player and calculate how that will show up on the frame.
// since the map is a 2D plane the hights of all walls will be decided here. This means i'll only need to calculate the wall and the distance for every column (not every pixel)

// alot of the logic for the angles will be similiar to the player class

// depending on the distance, shades will change with ASCII characters (█, ▓, ▒, ░)

namespace ProjectFPS
{

    public class Raycaster
    {
        //variables
        private double x, y, angle; //x and y are the player coordinates
        private const double FOV = Math.PI / 3;//radiant for 60 degrees

        private Player player;
        private Map map;

        //constructor
        public Raycaster(Player player, Map map)
        {
            this.player = player;
            this.map = map;
        }

        //getter


        //other
        public double GetDistance(double fromAngle) // return distance from a wall
        {
            //Im going to use the physics formula d = sqrt((x2 - x1)^2 + (y2 - y1)^2)
            // x1 y1 is the player
            //x2 y2  is the point on the wall

            //to get x2 and y2 we need to send a ray from where the player is in the attributed angles direction untill it hits a wall
            // so starting from x and y and slowly moving in fromAngles direction until IsWall = true

            double rayX = player.GetX(), rayY = player.GetY(); // starting position of ray

            double dirX = Math.Cos(fromAngle);
            double dirY = Math.Sin(fromAngle);

            bool flag = true;

            while (flag)
            {
                if (map.IsWall((int)rayX, (int)rayY) == false)
                {
                    rayX += dirX * 0.05;
                    rayY += dirY * 0.05;
                }
                else { 
                    flag  = false; // ray hit wall and now is at the furthest point + end loop
                }
            }

            // rayX and rayY now indicate points x2 and y2

            double distance = Math.Sqrt(Math.Pow(rayX - x, 2) + Math.Pow(rayY - y,2));

            return distance;

        }


        public void GenerateCol()
        {

        }
    }
}
