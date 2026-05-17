using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SimuladorFisica.Data;
using SimuladorFisica.Models;
using SimuladorFisica.Views;

namespace SimuladorFisica.Controllers
{

    public class SimulationController
    {
        private const double G = 9.80;

        private readonly ProjectRepository _repository;
        private readonly SimulationView _view;

        public SimulationController(ProjectRepository repository, SimulationView view)
        {
            _repository = repository;
            _view = view;
        }

        public void RunKinematicSimulation(string[] args)
        {
            if (args.Length != 3)
            {
                _view.ShowInvalidSyntaxSMC();
                return;
            }

            var project = _repository.GetActiveProject();
            if (project == null) { _view.ShowNoProjectSelected(); return; }
            if (project.Particles.Count == 0) { _view.ShowNoParticles(); return; }

            double duration, step;
            if (!TryParsePositive(args[1], out duration) || !TryParsePositive(args[2], out step))
            {
                _view.ShowInvalidSimulationParameters();
                return;
            }

            if (step > duration) { _view.ShowStepExceedsDuration(); return; }

            int iterations = (int)Math.Round(duration / step);
            _view.ShowKinematicHeader(duration, step, iterations);

            var particles = project.Particles.Values.OrderBy(p => p.Name).ToList();

            for (int i = 0; i <= iterations; i++)
            {
                double t = i * step;
                _view.ShowTimeInstant(t);

                bool firstParticle = true;
                foreach (var p in particles)
                {
                    if (!firstParticle) _view.ShowParticleSeparator();
                    firstParticle = false;

                    double effAccX = p.AccX;
                    double effAccY = p.AccY + (project.GravityEnabled ? -G : 0);

                    double posX = p.PosX + p.VelX * t + 0.5 * effAccX * t * t;
                    double posY = p.PosY + p.VelY * t + 0.5 * effAccY * t * t;
                    double velX = p.VelX + effAccX * t;
                    double velY = p.VelY + effAccY * t;

                    double displacement = 0, distance = 0;
                    if (i > 0)
                    {
                        double tPrev = (i - 1) * step;
                        double prevPosX = p.PosX + p.VelX * tPrev + 0.5 * effAccX * tPrev * tPrev;
                        double prevPosY = p.PosY + p.VelY * tPrev + 0.5 * effAccY * tPrev * tPrev;
                        double dX = posX - prevPosX;
                        double dY = posY - prevPosY;
                        displacement = Math.Sqrt(dX * dX + dY * dY);
                        distance = displacement;
                    }

                    _view.ShowKinematicParticleData(p.Name, posX, posY, velX, velY, effAccX, effAccY, displacement, distance);
                }
            }

            _view.ShowKinematicFooter();
        }

        public void RunDynamicSimulation(string[] args)
        {
            if (args.Length != 4)
            {
                _view.ShowInvalidSyntaxSMD();
                return;
            }

            var project = _repository.GetActiveProject();
            if (project == null) { _view.ShowNoProjectSelected(); return; }

            string particleName = args[1];

            double duration, step;
            if (!TryParsePositive(args[2], out duration) || !TryParsePositive(args[3], out step))
            {
                _view.ShowInvalidSimulationParameters();
                return;
            }

            if (step > duration) { _view.ShowStepExceedsDuration(); return; }

            if (!project.Particles.ContainsKey(particleName))
            {
                _view.ShowParticleNotFoundInProject(particleName);
                return;
            }

            var p = project.Particles[particleName];
            int iterations = (int)Math.Round(duration / step);
            double frX = 0, frY = 0;
            foreach (var f in p.Forces)
            {
                frX += f.Fx;
                frY += f.Fy;
            }
            if (project.GravityEnabled)
                frY += -p.Mass * G;
                
            double effAccX = frX / p.Mass;
            double effAccY = frY / p.Mass;

            _view.ShowDynamicHeader(duration, step, iterations, particleName);

            for (int i = 0; i <= iterations; i++)
            {
                double t = i * step;
                _view.ShowTimeInstant(t);

                double posX = p.PosX + p.VelX * t + 0.5 * effAccX * t * t;
                double posY = p.PosY + p.VelY * t + 0.5 * effAccY * t * t;
                double velX = p.VelX + effAccX * t;
                double velY = p.VelY + effAccY * t;

                _view.ShowDynamicParticleData(posX, posY, velX, velY, effAccX, effAccY, frX, frY);
            }

            _view.ShowDynamicFooter();
        }

        private bool TryParsePositive(string s, out double value)
        {
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return value > 0;
            return false;
        }
    }
}
