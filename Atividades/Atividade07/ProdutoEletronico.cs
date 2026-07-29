using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade07
{
    internal class ProdutoEletronico : IFretavel
    {
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public ProdutoEletronico(string Nome, decimal PrecoBase)
        {
            this.Nome = Nome;
            this.PrecoBase = PrecoBase;
        }

        public decimal CalcularFrete(decimal distancia)
        {
            decimal frete = distancia * 1m; 
            Console.WriteLine($"O frete para o produto {Nome} é: R${frete}");
            return frete;
        }
    }
}
