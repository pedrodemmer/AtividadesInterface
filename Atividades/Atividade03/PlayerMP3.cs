using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade03
{
    internal class PlayerMP3 : IReprodutorMultimidia 
    {
        public void AvancarSegundos(int segundos)
        {
            Console.WriteLine($"Avançando {segundos} segundos no Player MP3.");
        }
        public void Pause()
        {
            Console.WriteLine("Pausando o Player MP3.");
        }
        public void Play()
        {
            Console.WriteLine("Reproduzindo música no Player MP3.");
        }
        public void Stop()
        {
            Console.WriteLine("Parando a reprodução no Player MP3.");
        }
    }
}
