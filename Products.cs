using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;

namespace _68859_t4
{
    internal class Products
    {
        public string ProductName;
        public string ProductBrand;
        public string Price;

        private string id;

        /// <summary>
        /// Constructor for creating a person object from string form.
        /// </summary>
        /// <param name="ProductName">name of products.</param>
        /// <param name="ProductBrand">brand of products.</param>
        /// <param name="Price">email of person.</param>

        public Products(string ProductName, string ProductBrand, string Price)
        {
            this.ProductName = ProductName;
            this.ProductBrand = ProductBrand;
            this.Price = Price;
            this.id = GenerateId();
        }
        private string GenerateId()
        {
            Random rnd = new Random();
            int rand = rnd.Next(1000, 10000);
            string text = ProductName;
            int index1 = rnd.Next(0, text.Length);
            int index2 = rnd.Next(0, text.Length);

            return $"{ProductName[index1]}{ProductName[index2]}_{rand}";
        }
        public string GetId()
        {
            return id;
        }
        public Products(string data)
        {
            string[] splitedData = data.Split('$');
            id = splitedData[0];
            ProductName = splitedData[1];
            ProductBrand = splitedData[2];
            Price = splitedData[3];
        }

        /// <summary>
        /// Convert the object to a string for saving on file.
        /// </summary>
        /// <returns>The string variation of the object</returns>
        public string ReadData()
        {
            return $"{GetId()}\t{ProductName}\t{ProductBrand}\t{Price}";
        }
        public string WriteData()
        {
            return $"{GetId()}${ProductName}${ProductBrand}${Price}";
        }
    }
}
