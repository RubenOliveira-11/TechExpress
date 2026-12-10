namespace TechExpress.Classes
{
    public class LinhaEncomenda
    {
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }

        public LinhaEncomenda(Produto produto, int quantidade)
        {
            Produto = produto;
            Quantidade = quantidade;
        }

        public decimal CalcularSubtotal()
        {
            return Produto.CalcularPrecoFinal() * Quantidade;
        }

        public override string ToString()
        {
            return Produto.Nome + " x " + Quantidade + " = " + CalcularSubtotal().ToString("C");
        }
    }
}