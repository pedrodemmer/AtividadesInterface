using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade05
{
    internal interface ITransporte
    {
        void IniciarViagem(string destino);
        void FinalizarViagem();
    }
}
