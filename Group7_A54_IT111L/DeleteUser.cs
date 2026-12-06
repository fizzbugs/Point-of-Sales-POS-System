using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Group7_A54_IT111L
{
    class DeleteUser
    {
        public void Delete()
        {
            Validation vs = new Validation();
            string[] record = File.ReadAllLines("LogIn.txt");

            string user = vs.InputString("\n\t\t\t\t\tEnter the Username : ");

            int i;

            for (i = 0; i < record.Length; i++)
            {
                string[] lineSplit = record[i].Split('|');
                if (user.Contains(lineSplit[0]))
                {
                    StreamWriter sw = new StreamWriter("LogIn.txt");
                    for (int o = 0; o < record.Length; o++)
                    {
                        //write blank to txt
                        if (o == i)
                        {
                            //used to remove characters from text file when appending strings with backspaces
                            sw.WriteLine("\b");
                            Console.WriteLine("\n\n\t\t\t\t\tThe Username has been deleted.");
                        }
                        //it writes to txt file for those text that are not modified
                        else
                            sw.WriteLine(record[o]);
                    }
                    sw.Close();
                    //to stop the index if product user is found
                    break;
                }
            }
        }
    }
}
