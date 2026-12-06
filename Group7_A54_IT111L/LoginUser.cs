using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Group7_A54_IT111L
{
    // Gawa ni Stephen
    abstract class Menu
    {
        public abstract void ShowMenu();
    }
    class LoginUser : Menu
    {
        public override void ShowMenu()
        {
            string inputName, correctPass, correctName;
            bool isNameFound = false;

            while (true)
            {
                Console.Write("\n\t\t\t\t\t\tUSER LOGIN\n");
                Console.Write("\n\t\t\t\t      Username : ");
                inputName = Console.ReadLine();
                FileStream fs = new FileStream("LogIn.txt", FileMode.Open);
                StreamReader stm = new StreamReader(fs);
                string txtLine = stm.ReadLine();
                while (txtLine != null)
                {
                    string[] line = { txtLine.Split('|')[0], txtLine.Split('|')[1] };
                    if (line[0] == inputName)
                    {
                        isNameFound = true;
                        break;
                    }
                    txtLine = stm.ReadLine();
                }
                fs.Close();
                stm.Close();
                if (isNameFound)
                {
                    correctPass = txtLine.Split('|')[1];
                    correctName = txtLine.Split('|')[0];
                    break;
                }
                stm.DiscardBufferedData();
                string username = "Invalid username. Please try again.";
                MessageBox.Show(username);
                Console.Clear();
            }

            while (true)
            {
                Console.Write("\n\t\t\t\t      Password : ");
                string inputPass = Console.ReadLine();
                if (inputPass == correctPass)
                {
                    break;
                }
                string pass = "Invalid password. Please try again.";
                MessageBox.Show(pass);
                Console.Clear();
                Console.Write("\n\t\t\t\t\t\tUSER LOGIN\n");
                Console.WriteLine("\n\t\t\t\t      Username : " + correctName);

            }
        }
    }
}

