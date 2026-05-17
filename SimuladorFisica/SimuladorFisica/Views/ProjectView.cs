using System;
using System.Collections.Generic;
using SimuladorFisica.Models;

namespace SimuladorFisica.Views
{

    public class ProjectView
    {
        public void ShowProjectRegistered()
        {
            Console.WriteLine("Projeto registado com sucesso.");
        }

        public void ShowProjectAlreadyExists(string name)
        {
            Console.WriteLine($"Já existe um projeto registado com o nome {name}.");
        }

        public void ShowInvalidCommandSyntax(string syntax)
        {
            Console.WriteLine($"Comando inválido. Sintaxe correta: {syntax}.");
        }

        public void ShowInvalidCommandSyntaxColon(string syntax)
        {
            Console.WriteLine($"Comando inválido: Sintaxe correta: {syntax}.");
        }

        public void ShowNoProjectsRegistered()
        {
            Console.WriteLine("Não existem projetos registados.");
        }

        public void ShowProjectList(IEnumerable<SimulationProject> projects)
        {
            Console.WriteLine("Lista de projetos:");
            foreach (var p in projects)
            {
                string status = p.IsActive ? "Ativo" : "Inativo";
                Console.WriteLine($"{p.Name} | Estado: {status}");
            }
        }

        public void ShowProjectNotFound(string name)
        {
            Console.WriteLine($"Projeto {name} não encontrado.");
        }

        public void ShowProjectAlreadySelected(string name)
        {
            Console.WriteLine($"Projeto {name} já se encontra selecionado.");
        }

        public void ShowProjectSelected(string name)
        {
            Console.WriteLine($"Projeto {name} selecionado com sucesso.");
        }
    }
}
