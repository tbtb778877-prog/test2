using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test2
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadStudentJmbagsAsync();
        }

        private async Task LoadStudentJmbagsAsync()
        {
            // Update this with your actual API port number
            string apiUrl = "https://localhost:7005/api/Student/Jmbag";

            try
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback += (se, cert, chain, sslerror) => true;

                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();
                    List<string> jmbags = JsonSerializer.Deserialize<List<string>>(jsonResponse);

                    if (jmbags == null || jmbags.Count == 0)
                    {
                        MessageBox.Show("API returned successfully, but the list of JMBAGs is empty.", "Status");
                    }
                    else
                    {
                        comboBoxJmbags.DataSource = jmbags;
                    }
                }
                else
                {
                    MessageBox.Show($"API Error: {response.StatusCode}\nDetails: {response.ReasonPhrase}", "Error");
                }
            }
            catch (Exception ex)
            {
                // This will print out exactly what went wrong (e.g., Connection Refused, Bad URL)
                MessageBox.Show($"Connection Error:\n{ex.Message}\n\nInner Exception:\n{ex.InnerException?.Message}", "Error Details");
            }
        }
    }
}