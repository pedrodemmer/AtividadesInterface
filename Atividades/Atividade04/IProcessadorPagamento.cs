using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade04
{
    internal interface IProcessadorPagamento
    {
        void ProcessadorPagamento(double valor);

        void CancelarPagamento();
    }
}
