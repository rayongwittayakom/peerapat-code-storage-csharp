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
        int counter = 0;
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

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("ยินดีต้อนรับ");
        }
    }
}
