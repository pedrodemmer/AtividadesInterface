using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade07
{
    internal class CarrinhosDeCompra
    {
        public List<IFretavel> Itens { get; set; }

        public CarrinhosDeCompra()
        {
            Itens = new List<IFretavel>();
        }

        public decimal CalcularFreteTotal(decimal distanciaKm)
        {
            decimal total = 0;

            foreach (IFretavel item in Itens)
            {
                total += item.CalcularFrete(distanciaKm);
            }

            return total;
        }
    }
}
