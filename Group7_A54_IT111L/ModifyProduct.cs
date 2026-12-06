using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Group7_A54_IT111L
{
    class ModifyProduct
    {
        public void modify()
        {
            //Instance validation
            Validation vs = new Validation();

            //declaration of variables
            string code, newProduct, newDesc, newPrice, newQuantity;
            int i; bool ifExists = true;

            while (ifExists)
            {
                if (File.Exists("Product.txt"))
                {
                    string[] record = File.ReadAllLines("Product.txt");

                    code = vs.InputInt("\n\t\t\t\t\tEnter the Product code: ", 5);

                    for (i = 0; i < record.Length; i++)
                    {
                        string[] lineSplit = record[i].Split('|');
                        if (code.Contains(lineSplit[0]))
                        {
                            newProduct = vs.InputString("\n\n\t\t\t\t\tEnter your new Product Name: ");
                            newDesc = vs.InputString("\n\t\t\t\t\tEnter your new Product Description: ");
                            newPrice = vs.Price_Input("\n\t\t\t\t\tEnter your new Product Price: ");
                            newQuantity = vs.InputInt("\n\t\t\t\t\tEnter your new Product Quantity: ");
                            StreamWriter sw = new StreamWriter("Product.txt");
                            for (int o = 0; o < record.Length; o++)
                            {
                                //writes to txt file that is been modified
                                if (o == i)
                                    sw.WriteLine("{0}|{1}|{2}|{3}|{4}", code, newProduct, newDesc, newPrice, newQuantity);
                                //it writes to txt file for those text that are not modified
                                else
                                    sw.WriteLine(record[o]);
                                ifExists = false;
                            }
                            sw.Close();
                            //to stop the index if the product code is found
                            break;
                        }
                    }
                }
                else
                    MessageBox.Show("File does not exist.", "ERROR");
            }
        }
    }
}
