namespace TechExpress.Classes
{
    public class ProdutoDigital : Produto
    {
        public ProdutoDigital(string nome, decimal precoBase) : base(nome, precoBase)
        {
        }

        public override decimal CalcularPrecoFinal()
        {
            return PrecoBase * 0.90m;
        }

        public override string ToString()
        {
            return Nome + " (Digital) - " + CalcularPrecoFinal().ToString("C");
        }
    }
}