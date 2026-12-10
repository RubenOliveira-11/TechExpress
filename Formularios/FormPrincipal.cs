using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TechExpress.Classes;

namespace TechExpress.Formularios
{
    public class FormPrincipal : Form
    {
        private List<Cliente> clientes = new List<Cliente>();
        private List<Produto> produtos = new List<Produto>();
        private List<Encomenda> encomendas = new List<Encomenda>();
        private int proximoNumero = 1;

        private ListBox lstClientes = new ListBox();
        private ListBox lstProdutos = new ListBox();
        private ListBox lstEncomendas = new ListBox();
        private Label lblDetalhes = new Label();

        public FormPrincipal()
        {
            Text = "TechExpress - Gestão";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(750, 450);

            CriarInterface();
            AdicionarDadosExemplo();
            AtualizarListas();
        }

        private void CriarInterface()
        {
            Label titulo = new Label();
            titulo.Text = "TechExpress | Sistema de Gestão";
            titulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            titulo.Dock = DockStyle.Top;
            titulo.Height = 55;
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            Controls.Add(titulo);

            TabControl abas = new TabControl();
            abas.Dock = DockStyle.Fill;
            Controls.Add(abas);

            TabPage tabClientes = new TabPage("Clientes");
            TabPage tabProdutos = new TabPage("Produtos");
            TabPage tabEncomendas = new TabPage("Encomendas");
            abas.TabPages.Add(tabClientes);
            abas.TabPages.Add(tabProdutos);
            abas.TabPages.Add(tabEncomendas);

            PrepararSeparador(tabClientes, lstClientes);
            PrepararSeparador(tabProdutos, lstProdutos);
            PrepararSeparador(tabEncomendas, lstEncomendas);

            Button btnNovoCliente = CriarBotao("Adicionar cliente");
            btnNovoCliente.Click += (s, e) => AdicionarCliente();
            tabClientes.Controls.Add(btnNovoCliente);

            Button btnProdutoFisico = CriarBotao("Adicionar produto físico");
            btnProdutoFisico.Top = 15;
            btnProdutoFisico.Left = 170;
            btnProdutoFisico.Width = 190;
            btnProdutoFisico.Click += (s, e) => AdicionarProdutoFisico();
            tabProdutos.Controls.Add(btnProdutoFisico);

            Button btnProdutoDigital = CriarBotao("Adicionar produto digital");
            btnProdutoDigital.Top = 15;
            btnProdutoDigital.Left = 370;
            btnProdutoDigital.Width = 190;
            btnProdutoDigital.Click += (s, e) => AdicionarProdutoDigital();
            tabProdutos.Controls.Add(btnProdutoDigital);

            Button btnNovaEncomenda = CriarBotao("Criar encomenda");
            btnNovaEncomenda.Click += (s, e) => CriarEncomenda();
            tabEncomendas.Controls.Add(btnNovaEncomenda);

            Button btnCancelar = CriarBotao("Cancelar encomenda");
            btnCancelar.Top = 15;
            btnCancelar.Left = 170;
            btnCancelar.Width = 180;
            btnCancelar.Click += (s, e) => CancelarEncomenda();
            tabEncomendas.Controls.Add(btnCancelar);

            lblDetalhes.Text = "Seleciona uma encomenda para consultar os detalhes.";
            lblDetalhes.Dock = DockStyle.Bottom;
            lblDetalhes.Height = 65;
            lblDetalhes.Padding = new Padding(10);
            lblDetalhes.BorderStyle = BorderStyle.FixedSingle;
            tabEncomendas.Controls.Add(lblDetalhes);
            lstEncomendas.SelectedIndexChanged += (s, e) => MostrarDetalhes();
        }

        private void PrepararSeparador(TabPage pagina, ListBox lista)
        {
            lista.Left = 15;
            lista.Top = 60;
            lista.Width = 820;
            lista.Height = 420;
            lista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pagina.Controls.Add(lista);
        }

        private Button CriarBotao(string texto)
        {
            Button botao = new Button();
            botao.Text = texto;
            botao.Left = 15;
            botao.Top = 15;
            botao.Width = 140;
            botao.Height = 32;
            return botao;
        }

        private void AdicionarDadosExemplo()
        {
            clientes.Add(new Cliente("Cliente Exemplo", "cliente@email.com"));
            produtos.Add(new ProdutoFisico("Rato gaming", 25m, 0.5));
            produtos.Add(new ProdutoDigital("Antivírus", 30m));
        }

        private void AdicionarCliente()
        {
            string nome = Microsoft.VisualBasic.Interaction.InputBox("Nome do cliente:", "Novo cliente");
            if (string.IsNullOrWhiteSpace(nome)) return;

            string email = Microsoft.VisualBasic.Interaction.InputBox("Email do cliente:", "Novo cliente");
            if (string.IsNullOrWhiteSpace(email)) return;

            clientes.Add(new Cliente(nome, email));
            AtualizarListas();
        }

        private void AdicionarProdutoFisico()
        {
            string nome = Microsoft.VisualBasic.Interaction.InputBox("Nome do produto:", "Produto físico");
            if (string.IsNullOrWhiteSpace(nome)) return;

            if (!decimal.TryParse(Microsoft.VisualBasic.Interaction.InputBox("Preço base:", "Produto físico"), out decimal preco) || preco < 0)
            {
                MessageBox.Show("Indica um preço válido.");
                return;
            }

            if (!double.TryParse(Microsoft.VisualBasic.Interaction.InputBox("Peso em kg:", "Produto físico"), out double peso) || peso < 0)
            {
                MessageBox.Show("Indica um peso válido.");
                return;
            }

            produtos.Add(new ProdutoFisico(nome, preco, peso));
            AtualizarListas();
        }

        private void AdicionarProdutoDigital()
        {
            string nome = Microsoft.VisualBasic.Interaction.InputBox("Nome do produto:", "Produto digital");
            if (string.IsNullOrWhiteSpace(nome)) return;

            if (!decimal.TryParse(Microsoft.VisualBasic.Interaction.InputBox("Preço base:", "Produto digital"), out decimal preco) || preco < 0)
            {
                MessageBox.Show("Indica um preço válido.");
                return;
            }

            produtos.Add(new ProdutoDigital(nome, preco));
            AtualizarListas();
        }

        private void CriarEncomenda()
        {
            if (clientes.Count == 0 || produtos.Count == 0)
            {
                MessageBox.Show("É necessário ter pelo menos um cliente e um produto.");
                return;
            }

            using (Form escolha = new Form())
            {
                escolha.Text = "Criar encomenda";
                escolha.Width = 560;
                escolha.Height = 470;
                escolha.StartPosition = FormStartPosition.CenterParent;
                escolha.FormBorderStyle = FormBorderStyle.FixedDialog;
                escolha.MaximizeBox = false;
                escolha.MinimizeBox = false;

                Label lblCliente = new Label { Text = "Cliente:", Left = 15, Top = 20, Width = 100 };
                ComboBox cmbClientes = new ComboBox
                {
                    Left = 120, Top = 17, Width = 400,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DataSource = new List<Cliente>(clientes)
                };

                Label lblProduto = new Label { Text = "Produto:", Left = 15, Top = 65, Width = 100 };
                ComboBox cmbProdutos = new ComboBox
                {
                    Left = 120, Top = 62, Width = 400,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DataSource = new List<Produto>(produtos)
                };

                Label lblQuantidade = new Label { Text = "Quantidade:", Left = 15, Top = 108, Width = 100 };
                NumericUpDown numQuantidade = new NumericUpDown
                {
                    Left = 120, Top = 105, Width = 90,
                    Minimum = 1, Maximum = 1000, Value = 1
                };

                Button btnAdicionarLinha = new Button
                {
                    Text = "Adicionar produto", Left = 230, Top = 103,
                    Width = 150, Height = 30
                };

                Label lblLinhas = new Label
                {
                    Text = "Produtos incluídos na encomenda:",
                    Left = 15, Top = 150, Width = 300
                };

                ListBox lstLinhas = new ListBox
                {
                    Left = 15, Top = 178, Width = 505, Height = 165
                };

                List<Produto> produtosEscolhidos = new List<Produto>();
                List<int> quantidadesEscolhidas = new List<int>();

                btnAdicionarLinha.Click += (s, e) =>
                {
                    if (cmbProdutos.SelectedItem == null)
                        return;

                    Produto produtoSelecionado = (Produto)cmbProdutos.SelectedItem;
                    int quantidade = (int)numQuantidade.Value;

                    produtosEscolhidos.Add(produtoSelecionado);
                    quantidadesEscolhidas.Add(quantidade);

                    lstLinhas.Items.Add(produtoSelecionado.ToString() +
                        " | Quantidade: " + quantidade);

                    numQuantidade.Value = 1;
                };

                Button btnCriar = new Button
                {
                    Text = "Criar encomenda", Left = 285, Top = 360,
                    Width = 125, Height = 32, DialogResult = DialogResult.OK
                };

                Button btnFechar = new Button
                {
                    Text = "Cancelar", Left = 420, Top = 360,
                    Width = 100, Height = 32, DialogResult = DialogResult.Cancel
                };

                escolha.Controls.AddRange(new Control[]
                {
                    lblCliente, cmbClientes, lblProduto, cmbProdutos,
                    lblQuantidade, numQuantidade, btnAdicionarLinha,
                    lblLinhas, lstLinhas, btnCriar, btnFechar
                });

                escolha.AcceptButton = btnCriar;
                escolha.CancelButton = btnFechar;

                if (escolha.ShowDialog(this) == DialogResult.OK)
                {
                    if (produtosEscolhidos.Count == 0)
                    {
                        MessageBox.Show("Adiciona pelo menos um produto à encomenda.");
                        return;
                    }

                    Cliente cliente = (Cliente)cmbClientes.SelectedItem;
                    Encomenda encomenda = new Encomenda(proximoNumero++, cliente);

                    for (int i = 0; i < produtosEscolhidos.Count; i++)
                    {
                        encomenda.AdicionarLinha(produtosEscolhidos[i], quantidadesEscolhidas[i]);
                    }

                    encomendas.Add(encomenda);
                    cliente.HistoricoEncomendas.Add(encomenda);
                    AtualizarListas();

                    MessageBox.Show("Encomenda criada. Total: " +
                        encomenda.CalcularTotal().ToString("C"));
                }
            }
        }

        private void CancelarEncomenda()
        {
            if (lstEncomendas.SelectedItem is Encomenda encomenda)
            {
                // A encomenda sai da lista ativa, mas permanece no histórico do cliente.
                encomendas.Remove(encomenda);
                AtualizarListas();
                lblDetalhes.Text = "Encomenda cancelada. Mantida no histórico do cliente.";
            }
            else
            {
                MessageBox.Show("Seleciona primeiro uma encomenda.");
            }
        }

        private void MostrarDetalhes()
        {
            if (lstEncomendas.SelectedItem is Encomenda encomenda)
            {
                string texto = "Encomenda #" + encomenda.Numero + " | Cliente: " + encomenda.Cliente.Nome + Environment.NewLine;
                foreach (LinhaEncomenda linha in encomenda.Linhas)
                    texto += linha.ToString() + "   ";
                texto += " | Total: " + encomenda.CalcularTotal().ToString("C");
                lblDetalhes.Text = texto;
            }
        }

        private void AtualizarListas()
        {
            lstClientes.DataSource = null;
            lstClientes.DataSource = new List<Cliente>(clientes);

            lstProdutos.DataSource = null;
            lstProdutos.DataSource = new List<Produto>(produtos);

            lstEncomendas.DataSource = null;
            lstEncomendas.DataSource = new List<Encomenda>(encomendas);
        }
    }
}
