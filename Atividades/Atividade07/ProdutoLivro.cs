using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade07
{
    internal class ProdutoLivro : IFretavel
    {
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public ProdutoLivro(string Nome, decimal PrecoBase)
        {
            this.Nome = Nome;
            this.PrecoBase = PrecoBase;
        }

        public decimal CalcularFrete(decimal distancia)
        {
            decimal frete = 5;
            Console.WriteLine($"O frete para o produto {Nome} é: R${frete}");
            return frete;
        }
    }
}
