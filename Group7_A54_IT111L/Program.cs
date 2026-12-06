using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Group7_A54_IT111L
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration of classes
            LoginUser lu = new LoginUser(); //startup
            AddUser ua = new AddUser(); //Added Users to Login.txt // option 1
            DeleteUser du = new DeleteUser(); //Deleted Users to Login.txt // option 2
            AddProduct ap = new AddProduct(); //add product to Product.txt // option 3
            ViewProduct vp = new ViewProduct(); //from Product.txt // option 4
            ModifyProduct mp = new ModifyProduct(); // option 5
            Validation vs = new Validation();

            // Login user
            lu.ShowMenu();

            //declaration of variables
            string code, name, description, price, quantity;
            int selection; bool valid;

            Console.Clear();

            while (true)
            {
                //time in
                DateTime timein = DateTime.Now;
                Console.WriteLine("\n\t\t\t\t\t\tTimed in : " + timein);
                //Main Menu
                if (File.Exists("Menu.txt"))
                {
                    StreamReader sr = new StreamReader("Menu.txt");
                    string content = sr.ReadToEnd();
                    Console.WriteLine("{0}", content);
                    sr.Close();
                }
                else
                    MessageBox.Show("File Does Not Exist", "NOTICE");

                Console.Write("\t\t\t\t\tEnter Your Selection : ");

                // Selection
                valid = int.TryParse(Console.ReadLine(), out selection);

                if (selection == 1)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t\t\t\t\t\tAdd a User");

                    ua.UserAdd();

                    Console.Write("\n\t\t\t\t\tPress Enter to continue....");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (selection == 2)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t\t\t\t\t\tDelete a User");

                    du.Delete();

                    Console.Write("\n\t\t\t\t\tPress Enter to continue....");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (selection == 3)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t\t\t\t\t\tAdd a Product");

                    code = vs.InputInt("\n\t\t\t\t\tEnter the Product Code: ", 5);
                    name = vs.InputString("\n\t\t\t\t\tEnter the Product Name: ");
                    description = vs.InputString("\n\t\t\t\t\tEnter the Product Description: ");
                    price = vs.Price_Input("\n\t\t\t\t\tEnter the Product Price: ");
                    quantity = vs.InputInt("\n\t\t\t\t\tEnter the Product Quantity: ");

                    //record data to Product.txt
                    ap.ToTextFile(code, name, description, price, quantity);

                    Console.Write("\n\t\t\t\t\tPress Enter to continue....");
                    Console.ReadLine();

                    Console.Clear();
                }
                else if (selection == 4)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t\t\t\t\t\t  View a Product");

                    vp.Product();

                    Console.Write("\n\t\t\t\t\t\tPress Enter to continue....");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (selection == 5)
                {
                    Console.Clear();
                    Console.WriteLine("\n\t\t\t\t\t\tChange or Modify a Product");

                    mp.modify();

                    Console.Write("\n\t\t\t\t\t\tPress Enter to continue....");
                    Console.ReadLine();
                    Console.Clear();
                }
                else if (selection == 6)
                    break;
                else
                {
                    Console.Clear();
                    Console.WriteLine("Note: Please input options: [1,2,3,4,5,6]");
                    valid = true;
                }
            }
            //time out
            Console.Clear();
            DateTime timeout = DateTime.Now;
            Console.Write("\n\t\t\t\t\tTimed out : " + timeout +
                "\n\n\t\t\t\t\t     System Terminated\n\n\t\t\t\t\tPress Enter to continue....");
            Console.ReadLine();
        }
    }
}