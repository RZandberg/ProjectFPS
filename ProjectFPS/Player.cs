using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using System.Diagnostics;

// this class will only contain player actions/positions in reference to the map


namespace ProjectFPS
{
    public class Player
    {
        //variables
        private double x, y , angle;

        //these are radiants of a circle, north and south are swapped since y is inverted due to array.
        private const double NORTH = 3 * Math.PI / 2, SOUTH = Math.PI / 2, WEST = Math.PI, EAST = 0, MOVE_SPEED=1, TURN_SPEED = 1, FOV= Math.PI / 3; 

        private Map map; // add and initialize map to use the iswall call

        //constructors
        public Player(Map map)// i realised that if i create a new map here i will be working with 2 map objects
        {                        // so instead ill pass map object as a parameter
            x = 8.5;
            y= 8.5;
            angle = NORTH;
            this.map = map;
        }


        //Getters
        public double GetX()
        {
            return x;
        }

        public double GetY()
        {
            return y;
        }

        public double GetAngle()
        {
            return angle;
        }


        // calculate the amount of X and amount of Y needed based on the angle
        public double GetDirX()
        {
            double dirX = Math.Cos(angle); 
            return dirX;
        }

        public double GetDirY()
        {
            double dirY = Math.Sin(angle);
            return dirY;
        }


        //Move directionally
        public void MoveForward(double deltatime)
        {
            double distance = MOVE_SPEED * deltatime;// if i dont sync it on the deltatime the user would move too fast

            double valueX = x + GetDirX() * distance;
            double valueY = y + GetDirY() * distance;
            
            if (map.IsWall((int)valueX, (int)valueY) == false)// check if inside wall if not move x and y
            {
                x=valueX; 
                y=valueY;
            }
            
        }

        public void MoveBackward(double deltatime)
        {
            double distance = MOVE_SPEED * deltatime;

            double valueX = x - GetDirX() * distance;
            double valueY = y - GetDirY() * distance;

            if (map.IsWall((int)valueX, (int)valueY) == false)
            {
                x = valueX;
                y = valueY;
            }
        }


        //Look directionally
        
        public void LookRight(double deltatime)
        {
            angle += TURN_SPEED * deltatime;
        }

        public void LookLeft(double deltatime)
        {
            angle -= TURN_SPEED * deltatime;
        }
    }
}
