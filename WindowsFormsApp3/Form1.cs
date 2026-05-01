using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
            button1.Cursor = Cursors.Hand;
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Dock= DockStyle.Top;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            Form yeni = new Form();
            yeni.Text = "Yeni Form";
            yeni.Show();
            yeni.Width=500;
            yeni.Height=500;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.TabIndex = 0;
            textBox1.Cursor = Cursors.IBeam;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.TabIndex = 1;
        }
    }
}
