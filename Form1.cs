using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WinFormsRickandMorty.Models;

namespace WinFormsRickandMorty
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _client = new HttpClient();
        private string jwtToken = "";
        public class LoginRequest
        {
            public string Username { get; set; } = "";
            public string Password { get; set; } = "";
        }

        public class LoginResponse
        {
            public string access_token { get; set; } = "";
            public string token_type { get; set; } = "";
        }

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ URL del endpoint de login (CÁMBIALA)
                string url = "https://tuservidor.com/api/login";

                // 2️⃣ Crear objeto con usuario y contraseña del formulario
                var loginData = new LoginRequest
                {
                    Username = txtUser.Text,
                    Password = txtPass.Text
                };

                // 3️⃣ Convertir a JSON
                string json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // 4️⃣ Enviar POST
                var response = await _client.PostAsync(url, content);

                // 5️⃣ Validar si fue correcto
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 6️⃣ Deserializar la respuesta
                var result = JsonSerializer.Deserialize<LoginResponse>(
                    await response.Content.ReadAsStringAsync(),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                // 7️⃣ Guardar token para usarlo después
                jwtToken = result.access_token;

                MessageBox.Show("Inicio de sesión exitoso");

                // 8️⃣ Opcional: Configurar el HttpClient para futuras peticiones
                _client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwtToken);
                await CargarAPI_Publica();

                // Aquí puedes abrir otro formulario si quieres
                // new Form2(jwtToken).Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvPublic_CellContentClick(object sender, DataGridViewCellEventArgs e)
        { }
            private async Task CargarAPI_Publica()
        {
            try
            {
                string url = "https://rickandmortyapi.com/api/character";

                var response = await _client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("No se pudieron cargar los datos públicos.");
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();

                var data = JsonSerializer.Deserialize<RickAndMortyResponse>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                dgvPublic.DataSource = data.results;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error cargando API pública: " + ex.Message);
            }
        }
    }
    }


