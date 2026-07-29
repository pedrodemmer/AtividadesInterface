using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividades.Atividade09
{
    internal class ExportadorCSV : IExportar
    {
        public void Exportar(string dados)
        {
            Console.WriteLine("Exportando para CSV...");
            Console.WriteLine(dados);
        }
    }
}
