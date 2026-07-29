using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade03
{
    internal class PlayerStreaming : IReprodutorMultimidia
    {
        public void AvancarSegundos(int segundos)
        {
            Console.WriteLine($"Avançando {segundos} segundos na Live do Alanzoka.");
        }
        public void Pause()
        {
            Console.WriteLine("Pausando a Live do Alanzoka.");
        }
        public void Play()
        {
            Console.WriteLine("Reproduzindo a Live do Alanzoka.");
        }
        public void Stop()
        {
            Console.WriteLine("Parando a Live do Alanzoka.");
        }
    }
}
