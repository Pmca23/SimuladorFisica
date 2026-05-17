using System.Collections.Generic;
using SimuladorFisica.Models;

namespace SimuladorFisica.Data
{

    public class ProjectRepository
    {

        private readonly Dictionary<string, SimulationProject> _projects;

        private readonly List<string> _insertionOrder;

        private string? _activeProjectName;

        public ProjectRepository()
        {
            _projects = new Dictionary<string, SimulationProject>();
            _insertionOrder = new List<string>();
            _activeProjectName = null!;
        }

        public bool AddProject(string name)
        {
            if (_projects.ContainsKey(name))
                return false;

            _projects[name] = new SimulationProject(name);
            _insertionOrder.Add(name);
            return true;
        }

        public SimulationProject GetProject(string name)
        {
            return _projects.TryGetValue(name, out var project) ? project : null;
        }

        public IEnumerable<SimulationProject> GetAllProjects()
        {
            foreach (var name in _insertionOrder)
                yield return _projects[name];
        }
                public bool HasProjects() => _projects.Count > 0;

        public bool SelectProject(string name)
        {
            if (!_projects.ContainsKey(name))
                return false;

            if (_activeProjectName != null && _projects.ContainsKey(_activeProjectName))
                _projects[_activeProjectName].IsActive = false;

            _activeProjectName = name;
            _projects[name].IsActive = true;
            return true;
        }
        public SimulationProject GetActiveProject()
        {
            if (_activeProjectName == null)
                return null;
            return _projects.TryGetValue(_activeProjectName, out var p) ? p : null;
        }

        public bool IsProjectSelected(string name)
        {
            return _activeProjectName == name;
        }
    }
}
