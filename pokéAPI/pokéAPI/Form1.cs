using System.Net.Http;
using Newtonsoft.Json;

namespace pokéAPI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string nome = txtPokemon.Text.ToLower();
            string url = $"https://pokeapi.co/api/v2/pokemon/{nome}";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var resposta = await client.GetAsync(url);

                    if (resposta.IsSuccessStatusCode)
                    {
                        string json = await resposta.Content.ReadAsStringAsync();
                        dynamic dados = JsonConvert.DeserializeObject(json);

                        lblNome.Text = "Nome: " + dados.name;
                        lblAltura.Text = "Altura: " + dados.height;
                        lblPeso.Text = "Peso: " + dados.weight;

                        
                        string imagemUrl = dados.sprites.front_default;


                        using (var http = new HttpClient())
                        {
                            var stream = await http.GetStreamAsync(imagemUrl);
                            picPokemon.Image = Image.FromStream(stream);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Pokémon não encontrado!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }
    }
}
