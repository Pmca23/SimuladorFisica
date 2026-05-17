using System;
using System.Globalization;

namespace SimuladorFisica.Views
{
    public class SimulationView
    {
        private const string Separator = "==================================================";
        private const string ParticleLine = "------------------------------------------------";

        public void ShowNoProjectSelected()
        {
            Console.WriteLine("Nenhum projeto selecionado.");
        }

        public void ShowNoParticles()
        {
            Console.WriteLine("Nenhuma partícula registada.");
        }

        public void ShowInvalidSimulationParameters()
        {
            Console.WriteLine("O valor da duração da simulação ou do passo temporal inválido.");
        }

        public void ShowStepExceedsDuration()
        {
            Console.WriteLine("Passo invalido. O passo não pode ser superior ao tempo total.");
        }

        public void ShowInvalidSyntaxSMC()
        {
            Console.WriteLine("Comando inválido. Sintaxe correta: SMC <DuracaoSimulacao> <PassoTemporal>.");
        }

        public void ShowInvalidSyntaxSMD()
        {
            Console.WriteLine("Comando inválido. Sintaxe correta: SMC <NomeParticula> <DuracaoSimulacao> <PassoTemporal>.");
        }

        public void ShowParticleNotFoundInProject(string name)
        {
            Console.WriteLine($"Particula {name} não se encontra registada no projeto atualmente ativo.");
        }

        public void ShowKinematicHeader(double duration, double step, int iterations)
        {
            Console.WriteLine("Simulação cinemática iniciada.");
            Console.WriteLine($"Tempo total: {FormatDouble(duration)}s");
            Console.WriteLine($"Passo: {FormatDouble(step)}s");
            Console.WriteLine($"Número de iterações: {iterations}");
        }

        public void ShowDynamicHeader(double duration, double step, int iterations, string particleName)
        {
            Console.WriteLine("Simulação dinâmica iniciada.");
            Console.WriteLine($"Tempo total: {FormatDouble(duration)}s");
            Console.WriteLine($"Passo: {FormatDouble(step)}s");
            Console.WriteLine($"Número de iterações: {iterations}");
            Console.WriteLine($"Partícula: {particleName}");
        }

        public void ShowTimeInstant(double t)
        {
            Console.WriteLine(Separator);
            Console.WriteLine($"INSTANTE DE TEMPO: {FormatDouble(t)} s");
            Console.WriteLine(Separator);
        }

        public void ShowParticleSeparator()
        {
            Console.WriteLine(ParticleLine);
        }

        public void ShowKinematicParticleData(
            string name,
            double posX, double posY,
            double velX, double velY,
            double accX, double accY,
            double displacement,
            double distance)
        {
            double posMag = Magnitude(posX, posY);
            double posAng = AngleDeg(posX, posY);
            double velMag = Magnitude(velX, velY);
            double velAng = AngleDeg(velX, velY);
            double accMag = Magnitude(accX, accY);
            double accAng = AngleDeg(accX, accY);

            Console.WriteLine($"Partícula: {name}");
            Console.WriteLine(
                $"Posição:     ({FormatDouble(posX)}, {FormatDouble(posY)}) m" +
                $"     | módulo = {FormatDouble(posMag)} m" +
                $"     | ângulo = {FormatDouble(posAng)} graus");
            Console.WriteLine(
                $"Velocidade:  ({FormatDouble(velX)}, {FormatDouble(velY)}) m/s" +
                $"  | módulo = {FormatDouble(velMag)} m/s" +
                $"  | ângulo = {FormatDouble(velAng)} graus");
            Console.WriteLine(
                $"Aceleração:  ({FormatDouble(accX)}, {FormatDouble(accY)}) m/s^2" +
                $" | módulo = {FormatDouble(accMag)} m/s^2" +
                $" | ângulo = {FormatDouble(accAng)} graus");
            Console.WriteLine($"Deslocamento no intervalo: {FormatDouble(displacement)} m");
            Console.WriteLine($"Distância percorrida no intervalo: {FormatDouble(distance)} m");
        }

        public void ShowDynamicParticleData(
            double posX, double posY,
            double velX, double velY,
            double accX, double accY,
            double frX, double frY)
        {
            double posMag = Magnitude(posX, posY);
            double posAng = AngleDeg(posX, posY);
            double velMag = Magnitude(velX, velY);
            double velAng = AngleDeg(velX, velY);
            double accMag = Magnitude(accX, accY);
            double accAng = AngleDeg(accX, accY);
            double frMag  = Magnitude(frX, frY);
            double frAng  = AngleDeg(frX, frY);

            Console.WriteLine(
                $"Posição:     ({FormatDouble(posX)}, {FormatDouble(posY)}) m" +
                $"     | módulo = {FormatDouble(posMag)} m" +
                $"     | ângulo = {FormatDouble(posAng)} graus");
            Console.WriteLine(
                $"Velocidade:  ({FormatDouble(velX)}, {FormatDouble(velY)}) m/s" +
                $"  | módulo = {FormatDouble(velMag)} m/s" +
                $"  | ângulo = {FormatDouble(velAng)} graus");
            Console.WriteLine(
                $"Aceleração:  ({FormatDouble(accX)}, {FormatDouble(accY)}) m/s^2" +
                $" | módulo = {FormatDouble(accMag)} m/s^2" +
                $" | ângulo = {FormatDouble(accAng)} graus");
            Console.WriteLine(
                $"Força resultante: ({FormatDouble(frX)}, {FormatDouble(frY)}) N" +
                $" | módulo = {FormatDouble(frMag)} N" +
                $" | ângulo = {FormatDouble(frAng)} graus");
        }

        public void ShowKinematicFooter()
        {
            Console.WriteLine("Simulação cinemática concluída.");
        }

        public void ShowDynamicFooter()
        {
            Console.WriteLine("Simulação dinâmica concluída.");
        }


        private double Magnitude(double x, double y)
        {
            return Math.Sqrt(x * x + y * y);
        }

        private double AngleDeg(double x, double y)
        {
            if (x == 0 && y == 0) return 0.0;
            return Math.Atan2(y, x) * (180.0 / Math.PI);
        }

        private string FormatDouble(double value)
        {
            return value.ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
