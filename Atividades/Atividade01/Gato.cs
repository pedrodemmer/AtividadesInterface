using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade01
{
    internal class Gato : IAnimal
    {
        public void Falar()
        {
            Console.WriteLine("Miau Miau");
        }

        public void Mover()
        {
            Console.WriteLine("Gato está correndo");
        }
    }
}
