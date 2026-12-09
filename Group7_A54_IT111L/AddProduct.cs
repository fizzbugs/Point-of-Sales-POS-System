using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Group7_A54_IT111L
{
    class AddProduct : Add
    {
        public override void ToTextFile(string code, string item, string description, string price, string quantity)
        {
            //write data in text file
            string product;
            product = code + "|" + item + "|" + description + "|" + price + "|" + quantity + "|";
            
            //if text exists
            if (File.Exists("Product.txt"))
            {
                //if text file is available but has no content
                if (new FileInfo("Product.txt").Length == 0)
                {
                    StreamWriter sr = new StreamWriter("Product.txt");
                    // between 100 to 200
                    if (double.Parse(price) >= 100 && double.Parse(price) <= 200)
                        sr.WriteLine(product);
                    else
                        sr.WriteLine("");
                        
                    sr.Close();
                    Console.WriteLine("\n\t\t\t\t\tThe Product has been addedd Successfully.");
                }
                else
                {
                    using (StreamWriter sr = new StreamWriter("Product.txt", true))
                    {
                        sr.WriteLine(product);
                        Console.WriteLine("\n\t\t\t\t\tThe Product has been addedd Successfully.");
                    }
                }
            }
            else
                MessageBox.Show("File Does not exist", "ERROR");
        }
    }
    abstract class Add
    {
        public abstract void ToTextFile(string code, string item, string description, string price, string quantity);
    }
}
