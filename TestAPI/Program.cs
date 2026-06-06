using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        string token = "m4EgC9t9eI4rc44YXUQ7UmeuVDI9bx2q";
        string endpoint = "https://api-whatsapp.api-alisson.com.br/api/v1/chat/check-number?token=" + token;

        using (HttpClient client = new HttpClient())
        {
            // Monta o JSON para enviar
            var body = new
            {
                number = "5511999999999" // Troque pelo número que quiser testar
            };

            string jsonBody = System.Text.Json.JsonSerializer.Serialize(body);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            // Envia o POST
            HttpResponseMessage response = await client.PostAsync(endpoint, content);

            string responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Status Code: " + response.StatusCode);
            Console.WriteLine("Resposta: " + responseContent);
        }
    }
}
