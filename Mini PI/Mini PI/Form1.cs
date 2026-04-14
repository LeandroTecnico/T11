namespace Mini_PI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Produto p = new Produto
            {
                Nome = txtNome.Text,
                Tipo = txtTipo.Text,
                Estoque = int.Parse(txtEstoque.Text),
                Preco = decimal.Parse(txtPreco.Text)
            };

            new ProdutoDAO().Inserir(p);

            MessageBox.Show("Salvo!");
        }
    }
}
