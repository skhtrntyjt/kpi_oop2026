using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            TcpClient client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 2525);
            NetworkStream stream = client.GetStream();
            byte[] data = Encoding.UTF8.GetBytes(textBox1.Text + " "
                + textBox2.Text + " " + textBox3.Text);
            stream.WriteAsync(data, 0, data.Length);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Process.Start(@"Object2.exe");
            Process.Start(@"Object3.exe");
        }
           private void Form1_FormClosing(object sender, FormClosingEventArgs e)
   {
       foreach (Process p in Process.GetProcessesByName("Object2"))
           p.Kill();

       foreach (Process p in Process.GetProcessesByName("Object3"))
           p.Kill();
   }
    }
}
