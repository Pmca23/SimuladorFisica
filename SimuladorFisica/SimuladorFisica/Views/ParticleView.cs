using System;
using System.Collections.Generic;
using SimuladorFisica.Models;

namespace SimuladorFisica.Views
{

    public class ParticleView
    {
        public void ShowNoProjectSelected()
        {
            Console.WriteLine("Nenhum projeto selecionado.");
        }

        public void ShowParticleRegistered(string name)
        {
            Console.WriteLine($"Partícula {name} registada com sucesso.");
        }

        public void ShowParticleAlreadyExists(string name)
        {
            Console.WriteLine($"Já existe uma partícula neste projeto registada com o nome {name}.");
        }

        public void ShowInvalidSyntaxRP()
        {
            Console.WriteLine("Comando invalido. Sintaxe correta: RP NomeParticula PosicaoInicialX PosicaoInicialY VelocidadeInicialX VelocidadeInicialY AceleracaoX AceleracaoY Massa");
        }

        public void ShowInvalidMass()
        {
            Console.WriteLine("Massa invalida. O valor da massa deve se superior a 0.");
        }

        public void ShowInvalidNumericParameters()
        {
            Console.WriteLine("Parâmetros numéricos inválidos.");
        }

        public void ShowForceRegistered(string name)
        {
            Console.WriteLine($"Força registada na partícula: {name}.");
        }

        public void ShowParticleNotFound(string name)
        {
            Console.WriteLine($"Partícula {name} não encontrada.");
        }

        public void ShowInvalidSyntaxRF()
        {
            Console.WriteLine("Comando inválido. Sintaxe correta: RF NomeParticula ForcaX ForcaY.");
        }

        public void ShowNoParticles()
        {
            Console.WriteLine("Não existem partículas registadas no projeto atual.");
        }

        public void ShowInvalidSyntaxLP()
        {
            Console.WriteLine("Comando inválido. Sintaxe correta: LP.");
        }

        public void ShowParticleList(IEnumerable<Particle> particles)
        {
            Console.WriteLine("Lista de partículas do projeto atualmente selecionado:");
            bool first = true;
            foreach (var p in particles)
            {
                if (!first) Console.WriteLine();
                first = false;
                Console.WriteLine($"Partícula: {p.Name}");
                Console.WriteLine($"Posicao inicial: ({FormatDouble(p.PosX)}, {FormatDouble(p.PosY)}) m");
                Console.WriteLine($"Velocidade inicial: ({FormatDouble(p.VelX)}, {FormatDouble(p.VelY)}) m/s");
                Console.WriteLine($"Aceleração: ({FormatDouble(p.AccX)}, {FormatDouble(p.AccY)}) m/s^2");
                Console.WriteLine($"Massa: {FormatDouble(p.Mass)} kg");
                Console.WriteLine($"Número de forcas aplicadas: {p.Forces.Count}");
            }
        }

        public void ShowGravityStatus(bool enabled)
        {
            if (enabled)
                Console.WriteLine("Gravidade ativada (g = 9.80 m/s^2).");
            else
                Console.WriteLine("Gravidade desativada.");
        }

        public void ShowInvalidSyntaxTG()
        {
            Console.WriteLine("Comando inválido. Sintaxe correta: TG ON ou TG OFF.");
        }

        private string FormatDouble(double value)
        {
            return value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
