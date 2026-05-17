namespace SimuladorFisica.Models
{
    public class Force
    {
        public double Fx { get; set; }
        public double Fy { get; set; }

        public Force(double fx, double fy)
        {
            Fx = fx;
            Fy = fy;
        }
    }
}
