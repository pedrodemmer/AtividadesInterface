using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade08
{
    internal class Mago : IAtacar, ICurar
    {
        public void Atacar()
        {
            Console.WriteLine("O mago está lançando um feitiço!");
        }

        public void Curar()
        {
            Console.WriteLine("O mago está curando os aliados!");
        }
    }
}
