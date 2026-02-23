using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace _68859_t4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Products p1 = new Products(tbName.Text, tbBrand.Text, tbPrice.Text);
            string id = p1.GetId();
            label5.Text = $"{id}";

            Products p = CreateProducts();
            WriteOnFile(p);
            tbName.Text = "";
            tbBrand.Text = "";
            tbPrice.Text = "";

        }

        private Products CreateProducts()
        {
            return new Products(tbName.Text, tbBrand.Text, tbPrice.Text);
        }

        /// <summary>
        /// Write the products as string on the file.
        /// </summary>
        /// <param name="p">Product Object</param>

        private void WriteOnFile(Products p)
        {
            FileStream fs = new FileStream("Products.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine(p.ReadData());

            sw.Close();
            fs.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }
    }
}
