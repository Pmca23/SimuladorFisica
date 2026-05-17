using System;
using System.Collections.Generic;

namespace SimuladorFisica.Models
{
    public class Particle
    {
        public string Name { get; set; }
        public double PosX { get; set; }
        public double PosY { get; set; }
        public double VelX { get; set; }
        public double VelY { get; set; }
        public double AccX { get; set; }
        public double AccY { get; set; }
        public double Mass { get; set; }
        public List<Force> Forces { get; set; }

        public Particle(string name, double posX, double posY,
                        double velX, double velY,
                        double accX, double accY,
                        double mass)
        {
            Name = name;
            PosX = posX;
            PosY = posY;
            VelX = velX;
            VelY = velY;
            AccX = accX;
            AccY = accY;
            Mass = mass;
            Forces = new List<Force>();
        }
    }
}
