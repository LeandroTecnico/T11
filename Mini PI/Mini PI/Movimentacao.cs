using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_PI
{
     class Movimentacao
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string Tipo { get; set; } // entrada ou saida
        public int Quantidade { get; set; }
        public DateTime Data { get; set; }
    }
}
