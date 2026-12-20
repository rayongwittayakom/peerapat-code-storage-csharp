using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exception
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void indexersfeav() {
            Random a = new Random();

            if (a.Next(0, 101) == 1)
            {
                new Form1().ShowDialog();
            }
            else
            {
                Application.Exit();
            }

         }

        private void button1_Click(object sender, EventArgs e)
        {
            indexersfeav();
        }

        private string Score()
        {
            string score1 = "25";
            string score2 = "30";
            string score3 = "35";

            if (int.TryParse(score1, out int value1) &&
                int.TryParse(score2, out int value2) &&
                int.TryParse(score3, out int value3))
            {
                int sum = value1 + value2 + value3;
                double average = sum / 3.0;
                return average.ToString();
            }

            return "Invalid score";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("ยินดีต้อนรับ");
            MessageBox.Show(Score());
        }
    }
}
