using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade01
{
    internal class Cachorro : IAnimal
    {
        public void Falar()
        {
            Console.WriteLine("Au Au");
        }

        public void Mover()
        {
            Console.WriteLine("Cachorro está correndo");
        }
    }
}
