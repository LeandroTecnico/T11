using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mini_PI
{
    public partial class FormMovimentacao : Form
    {
        public FormMovimentacao()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            int produtoId = (int)cmbProduto.SelectedValue;
            string tipo = cmbTipo.Text;
            int quantidade = int.Parse(txtQuantidade.Text);

            Movimentacao m = new Movimentacao
            {
                ProdutoId = produtoId,
                Tipo = tipo,
                Quantidade = quantidade,
                Data = DateTime.Now
            };

            MovimentacaoDAO dao = new MovimentacaoDAO();
            dao.Registrar(m);

            MessageBox.Show("Movimentação realizada com sucesso!");
        }


        private void CarregarProdutos()
        {
            ProdutoDAO dao = new ProdutoDAO();

            cmbProduto.DataSource = dao.Listar();
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "Id";
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Form1 tela = new Form1();
            tela.Show();
            this.Close();
        }
    }

}

      
