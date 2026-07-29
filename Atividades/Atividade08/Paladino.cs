using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade08
{
    internal class Paladino : IAtacar, ICurar, IVoar
    {
        public void Atacar()
        {
            Console.WriteLine("O paladino ataca com sua espada sagrada!");
        }
        public void Curar()
        {
            Console.WriteLine("O paladino reza pelos doentes!");
        }
        public void Voar()
        {
            Console.WriteLine("O paladino voa pelos céus com sua montaria alada!");
        }
    }
}
