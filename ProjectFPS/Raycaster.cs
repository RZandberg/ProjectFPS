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
        private Renderer render;

        //constructor
        public Raycaster(Player player, Map map, Renderer render)
        {
            this.player = player;
            this.map = map;
            this.render = render;
        }

        //getter


        //other
        public double GetDistance(double fromAngle) // return distance from a wall
        {
            //Im going to use the pythagoras formula d = sqrt((x2 - x1)^2 + (y2 - y1)^2)
            // x1 y1 is the player
            //x2 y2  is the point on the wall

            //to get x2 and y2 we need to send a ray from where the player is in the attributed angles direction untill it hits a wall
            // so starting from x and y and slowly moving in fromAngles direction until IsWall = true

            double rayX = player.GetX(), rayY = player.GetY(); // starting position of ray
            double startX = player.GetX(), starty = player.GetY(); // start for distance purposes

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

            double distance = Math.Sqrt(Math.Pow(rayX - startX, 2) + Math.Pow(rayY - starty, 2));

            return distance;

        }


        public void DrawColumn()
        {
            // method to generate a collumn based on the GetDistance result
            // so here we loop through every angle that will be on sceen and generate what the collumn would be
            // since the box is 16x16 and i have 4 shades, every 4 units of distance is a different shade

            // i also need to know where the angle is on the sceen in order to update it

            // Based on my FOV of 60 degrees and the player angle i should be able to map it 
            // the screen doesnt have a set resolution

            double sceneWidth = render.GetWidth();
            double column = player.GetAngle() - FOV / 2; // this should be the left most angle
            double angleInc = FOV / sceneWidth; // this creates a increment value to the next angle
            double wallHeight = render.GetHeight();
            double wall = 0; 
            string shade = "░▒▓█", ramp = " ▁▂▃▄▅▆▇█",ramp2 = "████▀▀▀▀ ";

            for (int i =0; i< sceneWidth; i++)// so it loops for every column in render
            {
                double distance = (GetDistance(column)); //calculate it once per column

                //Convert ray distance to true forward distance
                distance = Math.Cos(column-player.GetAngle()) * distance;

                wall = wallHeight/distance; // so the wall shrinks the further away it is
                double gap = (wallHeight - wall)/2; // this is the space needed above and below the wall to center it

                //loop for blank upper area/ ceiling
                for (int j = 0; j < gap; j++)
                {
                    render.ChangeAt(i, j, ' ');
                }
                int index = (int)Math.Min(Math.Round((1 - gap % 1 ) * 8), 8);
                render.ChangeAt(i, (int)gap, ramp[index]);

                // choose a shade based on distance

                index = (int)((distance / 16)*(shade.Length-1));
                index = Math.Min(index, shade.Length - 1);
                

                //loop for shaded wall
                for (int j = (int)gap+1; j < (int)(gap + wall); j++)
                {
                    render.ChangeAt(i, j, '█');
                }

                //loop for blank lower area
                //the lower area is the floor, we can try to shade it aswell
                index = (int)Math.Min(Math.Round((1 - (gap + wall) % 1) * 8), 8);
                render.ChangeAt(i, (int)(gap + wall), ramp[index]);
                render.ChangeAt(i, (int)(gap + wall)-1, ramp2[index]);

                //i want the floor the be shaded depending on the players position
                


                for (int j = (int)(gap + wall)+1; j < wallHeight; j++)
                {
                   

                    render.ChangeAt(i, j, shade[index]); // using █ for floor
                }

                column += angleInc;//next angle
            }
            

            
        }
    }
}
