namespace TechExpress.Classes
{
    public class ProdutoFisico : Produto
    {
        public double Peso { get; set; }

        public ProdutoFisico(string nome, decimal precoBase, double peso)
            : base(nome, precoBase)
        {
            Peso = peso;
        }

        public override decimal CalcularPrecoFinal()
        {
            return PrecoBase + (decimal)Peso * 2.50m;
        }

        public override string ToString()
        {
            return Nome + " (Físico, " + Peso + " kg) - " + CalcularPrecoFinal().ToString("C");
        }
    }
}