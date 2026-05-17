using System.Collections.Generic;

namespace SimuladorFisica.Models
{
    public class SimulationProject
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public bool GravityEnabled { get; set; }
        public Dictionary<string, Particle> Particles { get; set; }

        public SimulationProject(string name)
        {
            Name = name;
            IsActive = false;
            GravityEnabled = false;
            Particles = new Dictionary<string, Particle>();
        }
    }
}
