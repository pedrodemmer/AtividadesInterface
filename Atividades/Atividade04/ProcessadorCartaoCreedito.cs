using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade04
{
    internal class ProcessadorCartaoCreedito : IProcessadorPagamento
    {
        public void ProcessadorPagamento(double valor)
        {
            Console.WriteLine($"Processando pagamento de R$ {valor} com cartão de crédito.");
        }

        public void CancelarPagamento()
        {
            Console.WriteLine("Cancelando pagamento com cartão de crédito.");
        }
    }
}
