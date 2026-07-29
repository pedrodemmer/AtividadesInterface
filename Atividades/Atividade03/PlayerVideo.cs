using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade03
{
    internal class PlayerVideo : IReprodutorMultimidia
    {
        public void AvancarSegundos(int segundos)
        {
            Console.WriteLine($"Avançando {segundos} segundos no vídeo.");
        }
        public void Pause()
        {
            Console.WriteLine("Pausando o vídeo.");
        }
        public void Play()
        {
            Console.WriteLine("Reproduzindo o vídeo.");
        }
        public void Stop()
        {
            Console.WriteLine("Parando o vídeo.");
        }
    }
}
