using System;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using Clipboard = System.Windows.Clipboard;

namespace Object3
{
    public partial class Object3 : Form
    {
        public Object3()
        {
            InitializeComponent();
        }
        private string lastClipboardData;

        private double[,] parseMatrix(string data)
        {
            string[] rows = data.Split('\n');
            int n = rows.Length;
            double[,] mat = new double[n, n];
            for (int i = 0; i < rows.Length; i++)
            {
                string[] row = rows[i].Split(' ');
                for (int j = 0; j < row.Length; j++)
                {
                    if (row[j].Length > 0)
                    {
                        mat[i, j] = double.Parse(row[j]);
                    }
                    
                }
            }
            return mat;
        }

        static double determinant(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            double[,] a = (double[,])matrix.Clone();   // копія, щоб не зіпсувати оригінал
            double det = 1;                            // сюди збираємо результат

            for (int i = 0; i < n; i++)                // i = номер діагонального елемента
            {
                // Крок 1: якщо на діагоналі 0, шукаємо нижче рядок без нуля й міняємо місцями
                if (a[i, i] == 0)
                {
                    for (int r = i + 1; r < n; r++)
                    {
                        if (a[r, i] != 0)
                        {
                            SwapRows(a, i, r);
                            det = -det;                // обмін рядків міняє знак
                            break;
                        }
                    }
                }

                // Якщо нуль так і лишився, детермінант = 0
                if (a[i, i] == 0)
                    return 0;

                // Крок 2: занулюємо все під діагональним елементом
                for (int r = i + 1; r < n; r++)
                {
                    double factor = a[r, i] / a[i, i];
                    for (int c = i; c < n; c++)
                        a[r, c] = a[r, c] - factor * a[i, c];
                }

                // Крок 3: множимо результат на діагональний елемент
                det = det * a[i, i];
            }

            return det;
        }

        static void SwapRows(double[,] a, int row1, int row2)
        {
            int n = a.GetLength(0);
            for (int c = 0; c < n; c++)
            {
                double tmp = a[row1, c];
                a[row1, c] = a[row2, c];
                a[row2, c] = tmp;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            string currentData = Clipboard.GetText();
            if (currentData != lastClipboardData)
            {
                lastClipboardData = currentData;
                try
                {
                    string data = Clipboard.GetText();
                    double[,] mat = parseMatrix(data);
                    int n = mat.GetLength(0);
                    //richTextBox1.Text = "";
                    //for (int i = 0; i < n; i++)
                    //{
                    //    for (int j = 0; j < n; j++)
                    //    {
                    //        richTextBox1.Text += mat[i, j] + " ";
                    //    }
                    //    if (i != n - 1)
                    //        richTextBox1.Text += "\n";
                    //}
                    double det = determinant(mat);
                    textBox1.Text = det.ToString();
                }
                catch (FormatException ex)
                {
                    // ignored
                }
            }
        }

        private void Object3_Load(object sender, EventArgs e)
        {
            lastClipboardData = Clipboard.GetText();
        }
    }
}
