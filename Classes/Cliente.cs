using System.Collections.Generic;

namespace TechExpress.Classes
{
    public class Cliente
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public List<Encomenda> HistoricoEncomendas { get; set; }

        public Cliente(string nome, string email)
        {
            Nome = nome;
            Email = email;
            HistoricoEncomendas = new List<Encomenda>();
        }

        public override string ToString()
        {
            return Nome + " (" + Email + ")";
        }
    }
}