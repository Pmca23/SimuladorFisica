using System;
using SimuladorFisica.Controllers;
using SimuladorFisica.Data;
using SimuladorFisica.Views;

namespace SimuladorFisica
{

    class Program
    {
        static void Main(string[] args)
        {
            var repository = new ProjectRepository();

            var projectView    = new ProjectView();
            var particleView   = new ParticleView();
            var simulationView = new SimulationView();

            var projectController    = new ProjectController(repository, projectView);
            var particleController   = new ParticleController(repository, particleView);
            var simulationController = new SimulationController(repository, simulationView);

            string line;
            while ((line = Console.ReadLine()) != null)
            {

                string trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed))
                    continue;

                string[] tokens = trimmed.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string command = tokens[0];

                switch (command)
                {
                    case "RPJ":
                        projectController.RegisterProject(tokens);
                        break;

                    case "LPJ":
                        projectController.ListProjects(tokens);
                        break;

                    case "SPJ":
                        projectController.SelectProject(tokens);
                        break;

                    case "RP":
                        particleController.RegisterParticle(tokens);
                        break;

                    case "RF":
                        particleController.RegisterForce(tokens);
                        break;

                    case "LP":
                        particleController.ListParticles(tokens);
                        break;

                    case "TG":
                        particleController.ToggleGravity(tokens);
                        break;

                    case "SMC":
                        simulationController.RunKinematicSimulation(tokens);
                        break;

                    case "SMD":
                        simulationController.RunDynamicSimulation(tokens);
                        break;

                    case "Exit":
                        if (tokens.Length > 1)
                        {
                            Console.WriteLine("Comando inválido. Sintaxe correta: Exit");
                        }
                        else
                        {
                            Console.WriteLine("Programa terminado com sucesso!");
                            return;
                        }
                        break;

                    default:
                        Console.WriteLine("Instrução inválida.");
                        break;
                }
            }
        }
    }
}
