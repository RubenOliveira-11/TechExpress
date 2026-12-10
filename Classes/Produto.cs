namespace TechExpress.Classes
{
    public class Produto
    {
        public string Nome { get; set; }
        public decimal PrecoBase { get; set; }

        public Produto(string nome, decimal precoBase)
        {
            Nome = nome;
            PrecoBase = precoBase;
        }

        public virtual decimal CalcularPrecoFinal()
        {
            return PrecoBase;
        }

        public override string ToString()
        {
            return Nome + " - " + CalcularPrecoFinal().ToString("C");
        }
    }
}