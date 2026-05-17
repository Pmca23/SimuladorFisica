using System;
using System.Collections.Generic;
using System.Linq;
using SimuladorFisica.Data;
using SimuladorFisica.Models;
using SimuladorFisica.Views;

namespace SimuladorFisica.Controllers
{
    public class ProjectController
    {




        private readonly ProjectRepository _repository;
        private readonly ProjectView _view;

        public ProjectController(ProjectRepository repository, ProjectView view)
        {
            _repository = repository;
            _view = view;




        }
        public void RegisterProject(string[] args)
        {
            if (args.Length < 2)
            {
                _view.ShowInvalidCommandSyntax("RPJ <NomeProjeto>");
                return;
            }
            if (args.Length > 2)
            {
                _view.ShowInvalidCommandSyntax("RPJ <NomeProjeto>");
                return;
            }

            string name = args[1];

            if (!_repository.AddProject(name))
            {
                _view.ShowProjectAlreadyExists(name);
                return;
            }

            _view.ShowProjectRegistered();
        }

        public void ListProjects(string[] args)
        {
            if (args.Length > 1)
            {
                _view.ShowInvalidCommandSyntaxColon("LPJ");
                return;
            }

            if (!_repository.HasProjects())
            {
                _view.ShowNoProjectsRegistered();
                return;
            }

            var projects = _repository.GetAllProjects().ToList();
            _view.ShowProjectList(projects);
        }

        public void SelectProject(string[] args)
        {
            if (args.Length < 2)
            {
                _view.ShowInvalidCommandSyntaxColon("SPJ <NomeProjeto>");
                return;
            }
            if (args.Length > 2)
            {
                _view.ShowInvalidCommandSyntaxColon("SPJ <NomeProjeto>");
                return;
            }

            string name = args[1];

            if (_repository.GetProject(name) == null)
            {
                _view.ShowProjectNotFound(name);
                return;
            }

            if (_repository.IsProjectSelected(name))
            {
                _view.ShowProjectAlreadySelected(name);
                return;
            }

            _repository.SelectProject(name);
            _view.ShowProjectSelected(name);
        }
    }
}
