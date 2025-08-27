using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace DeepSeekChatSimple
{
    public partial class Form1 : Form
    {
        private const string API_URL = "https://api.deepseek.com/v1/chat/completions";
        private string apiKey = "";

        public Form1()
        {
            InitializeComponent();
            LoadApiKey();
        }

        private void LoadApiKey()
        {
         
            if (File.Exists("apikey.txt"))
            {
                apiKey = File.ReadAllText("apikey.txt").Trim();
            }
            else
            {
              
                File.WriteAllText("apikey.txt", "Вставьте сюда ваш API ключ DeepSeek");
                MessageBox.Show("Файл apikey.txt создан. Вставьте в него ваш API ключ и перезапустите программу.");
                Application.Exit();
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestion.Text))
            {
                MessageBox.Show("Введите вопрос!");
                return;
            }

            btnSend.Enabled = false;
            txtQuestion.Text = "Отправка запроса...";

            try
            {
                string response = await SendMessageToDeepSeek(txtQuestion.Text);
                txtQuestion.Text = response;
            }
            catch (Exception ex)
            {
                txtQuestion.Text = $"Ошибка: {ex.Message}";
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }

        private async Task<string> SendMessageToDeepSeek(string message)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var requestData = new
                {
                    model = "deepseek-chat",
                    messages = new[]
                    {
                        new { role = "user", content = message }
                    },
                    max_tokens = 1000,
                    temperature = 0.7
                };

                var json = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(API_URL, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Ошибка API: {response.StatusCode}");
                }

                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(responseString);
                return apiResponse.choices[0].message.content;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtQuestion.Clear();
            txtQuestion.Clear();
        }

        //Класс для десериализации ответа
        public class ApiResponse
        {
            public Choice[] choices { get; set; }
        }

        public class Choice
        {
            public Message message { get; set; }
        }

        public class Message
        {
            public string content { get; set; }
        }
    }
}