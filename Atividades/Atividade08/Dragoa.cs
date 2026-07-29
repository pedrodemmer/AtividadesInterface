using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade08
{
    internal class Dragoa : IVoar, IAtacar
    {
        public void Atacar()
        {
            Console.WriteLine("O dragão está atacando com fogo!");
        }
        public void Voar()
        {
            Console.WriteLine("O dragão está voando pelos céus!");
        }
    }
}
