using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Object2
{
    public partial class Object2 : Form
    {
        public Object2()
        {
            InitializeComponent();
        }
        TcpListener server = new TcpListener(IPAddress.Loopback, 2525);
        private void Object2_Load(object sender, EventArgs e)
        {
            server.Start();
            isListening = true;
            StartServerAsync();
        }
        bool isListening = false;
        int n;
        int min;
        int max;

        private double[,] generateMatrix(int n, int min, int max)
        {
            double[,] mat = new double[n, n];
            Random random = new Random();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    mat[i,j] = random.Next(min, max);
                }
            }
            return mat;
        }

        private async Task StartServerAsync()
        {
            //Task.Run(() => MessageBox.Show("Server started. Waiting for connections..."));

            while (isListening)
            {
                try
                {
                    TcpClient client = await server.AcceptTcpClientAsync();
                    _ = HandleClientAsync(client);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void processMatrix(string message)
        {
            string[] data = message.Split(' ');
            n = int.Parse(data[0]);
            min = int.Parse(data[1]);
            max = int.Parse(data[2]);

            textBox1.Text = n.ToString();
            textBox2.Text = min.ToString();
            textBox3.Text = max.ToString();
            double[,] mat = generateMatrix(n, min, max);
            richTextBox1.Text = "";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    richTextBox1.Text += mat[i, j] + " ";
                }
                if (i != n - 1)
                    richTextBox1.Text += "\n";
            }
            Clipboard.SetText(richTextBox1.Text);
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[256];
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    processMatrix(message);

                    return;
                }
            }
            catch (Exception ex)
            {
                //requests.Enqueue($"Client error: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }
    }
}
