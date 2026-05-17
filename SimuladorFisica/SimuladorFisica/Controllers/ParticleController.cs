using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SimuladorFisica.Data;
using SimuladorFisica.Models;
using SimuladorFisica.Views;

namespace SimuladorFisica.Controllers
{

    public class ParticleController
    {
        private readonly ProjectRepository _repository;
        private readonly ParticleView _view;

        public ParticleController(ProjectRepository repository, ParticleView view)
        {
            _repository = repository;
            _view = view;
        }

        public void RegisterParticle(string[] args)
        {
            if (args.Length != 9)
            {
                _view.ShowInvalidSyntaxRP();
                return;
            }

            var project = _repository.GetActiveProject();
            if (project == null)
            {
                _view.ShowNoProjectSelected();
                return;
            }

            string name = args[1];

            if (project.Particles.ContainsKey(name))
            {
                _view.ShowParticleAlreadyExists(name);
                return;
            }

            // Parse numeric parameters
            double px = 0, py = 0, vx = 0, vy = 0, ax = 0, ay = 0, mass = 0;
            bool parsed = double.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out px)
                       && double.TryParse(args[3], NumberStyles.Float, CultureInfo.InvariantCulture, out py)
                       && double.TryParse(args[4], NumberStyles.Float, CultureInfo.InvariantCulture, out vx)
                       && double.TryParse(args[5], NumberStyles.Float, CultureInfo.InvariantCulture, out vy)
                       && double.TryParse(args[6], NumberStyles.Float, CultureInfo.InvariantCulture, out ax)
                       && double.TryParse(args[7], NumberStyles.Float, CultureInfo.InvariantCulture, out ay)
                       && double.TryParse(args[8], NumberStyles.Float, CultureInfo.InvariantCulture, out mass);

            if (!parsed)
            {
                _view.ShowInvalidNumericParameters();
                return;
            }

            if (mass <= 0)
            {
                _view.ShowInvalidMass();
                return;
            }

            var particle = new Particle(name, px, py, vx, vy, ax, ay, mass);
            project.Particles[name] = particle;
            _view.ShowParticleRegistered(name);
        }

        public void RegisterForce(string[] args)
        {
            if (args.Length != 4)
            {
                _view.ShowInvalidSyntaxRF();
                return;
            }

            var project = _repository.GetActiveProject();
            if (project == null)
            {
                _view.ShowNoProjectSelected();
                return;
            }

            string name = args[1];

            if (!project.Particles.ContainsKey(name))
            {
                _view.ShowParticleNotFound(name);
                return;
            }

            double fx = 0, fy = 0;
            bool parsed = double.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out fx)
                       && double.TryParse(args[3], NumberStyles.Float, CultureInfo.InvariantCulture, out fy);

            if (!parsed)
            {
                _view.ShowInvalidNumericParameters();
                return;
            }

            project.Particles[name].Forces.Add(new Force(fx, fy));
            _view.ShowForceRegistered(name);
        }
        public void ListParticles(string[] args)
        {
            if (args.Length > 1)
            {
                _view.ShowInvalidSyntaxLP();
                return;
            }

            var project = _repository.GetActiveProject();
            if (project == null)
            {
                _view.ShowNoProjectSelected();
                return;
            }

            if (project.Particles.Count == 0)
            {
                _view.ShowNoParticles();
                return;
            }

            var sorted = project.Particles.Values.OrderBy(p => p.Name).ToList();
            _view.ShowParticleList(sorted);
        }

        public void ToggleGravity(string[] args)
        {
            if (args.Length != 2 || (args[1] != "ON" && args[1] != "OFF"))
            {
                _view.ShowInvalidSyntaxTG();
                return;
            }

            var project = _repository.GetActiveProject();
            if (project == null)
            {
                _view.ShowNoProjectSelected();
                return;
            }

            bool enable = args[1] == "ON";
            project.GravityEnabled = enable;
            _view.ShowGravityStatus(enable);
        }
    }
}
