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
    public partial class FormListaProdutos : Form
    {
        public FormListaProdutos()
        {
            InitializeComponent();
        }

        private void Carregar()
        {
            grid.DataSource = new ProdutoDAO().Listar();
        }
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
            new ProdutoDAO().Deletar(id);

            Carregar();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            Form1 tela = new Form1();
            tela.Show();
            this.Close();
        }
    }
}
