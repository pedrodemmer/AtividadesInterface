using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade01
{
    internal class Passaro : IAnimal
    {
        public void Falar()
        {
            Console.WriteLine("Piu Piu");
        }

        public void Mover()
        {
            Console.WriteLine("Pássaro está voando");
        }
    }
}
