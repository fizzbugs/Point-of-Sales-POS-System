using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Group7_A54_IT111L
{
    class ViewProduct : Data
    {
        public override void Product()
        {
            if (File.Exists("Product.txt"))
            {
                FileStream fs = new FileStream("Product.txt", FileMode.Open);
                StreamReader sr = new StreamReader(fs);
                string record = sr.ReadLine();
                string[] recordContent = record.Split('|');

                Console.WriteLine("\n\n\t\t\t\tInventory\n\n");
                Console.WriteLine("\t\t\t\tLIST OF ITEMS");
                Console.WriteLine("\t\t\t\t========================================================");
                Console.WriteLine("\t\t\t\tCODE\tITEM NAME\tDESCRIPTION\tPRICE\tQUANTITY");
                Console.WriteLine("\t\t\t\t========================================================");

                while (record != null)
                {
                    recordContent = record.Split('|');
                    Console.WriteLine("\t\t\t\t{0}\t{1}\t{2}\t{3}\t{4}",
                        recordContent[0], recordContent[1], recordContent[2],
                        recordContent[3], recordContent[4]);
                    record = sr.ReadLine();
                }

                sr.Close();
                fs.Close();

            }
            else
                MessageBox.Show("File does not exist.", "ERROR");
        }
    }
    abstract class Data
    {
        public abstract void Product();
    }
}
