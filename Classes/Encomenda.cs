using System.Collections.Generic;

namespace TechExpress.Classes
{
    public class Encomenda
    {
        public int Numero { get; set; }
        public Cliente Cliente { get; set; }
        public List<LinhaEncomenda> Linhas { get; set; }

        public Encomenda(int numero, Cliente cliente)
        {
            Numero = numero;
            Cliente = cliente;
            Linhas = new List<LinhaEncomenda>();
        }

        public void AdicionarLinha(Produto produto, int quantidade)
        {
            Linhas.Add(new LinhaEncomenda(produto, quantidade));
        }

        public decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (LinhaEncomenda linha in Linhas)
                total += linha.CalcularSubtotal();
            return total;
        }

        public override string ToString()
        {
            return "Encomenda #" + Numero + " - " + Cliente.Nome + " - " + CalcularTotal().ToString("C");
        }
    }
}