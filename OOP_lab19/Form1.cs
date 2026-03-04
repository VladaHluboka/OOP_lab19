using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace OOP_lab19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttCount_Click(object sender, EventArgs e)
        {
            string text = txtChar.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Будь ласка, введіть текст для підрахунку символів");
                return;
            }
            CharCount analiz = new CharCount();
            var result = analiz.CountChars(text);

            txtShow.Clear();
            StringBuilder sb = new StringBuilder();
           
            foreach (var kvp in result)
            {
                sb.AppendLine($"Символ: '{kvp.Key}' - Кількість: {kvp.Value}");
            }
            txtShow.Text = sb.ToString();
        }
    }
}
