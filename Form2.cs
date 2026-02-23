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

namespace _68859_t4
{
    public partial class Form2 : Form
    {
        List<Products> products = new List<Products>();
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            string path = openFileDialog1.FileName;

            if (path != null)
            {
                ReadDataAndCreateProduct(path);
                AddNamesToListbox();
            }
        }

        private void ReadDataAndCreateProduct(string path)
        {
            products.Clear();

            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);
            string line;

            while (!sr.EndOfStream)
            {
                line = sr.ReadLine();
                Products p = new Products(line);
                products.Add(p);
            }

            //string[] rawData = sr.ReadToEnd().Split('\n');
            sr.Close();
            fs.Close();

        }

        private void AddNamesToListbox()
        {

            listBox1.Items.Clear();

            for (int i = 0; i < products.Count; i++)
            {
                listBox1.Items.Add(products[i].ReadData());
            }
        }


        /// <summary>
        /// Read All data from file and create  person from them, and add them to the list.
        /// </summary>

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }
    }
}
