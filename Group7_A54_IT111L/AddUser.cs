using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Group7_A54_IT111L
{
    class AddUser
    {
        //Gawa ni Frank
        public void UserAdd()
        {

            string Firstname, Lastname, Username;
            double ContacNum;
            bool validate, validation_Contactnum, Pinvalid;
            string code;
            do
            {
                Console.Write("\n\t\t\t\t\tFirst Name: ");
                Firstname = Console.ReadLine();
                validate = ValidateUser(Firstname);
            } while (validate == false);

            do
            {
                Console.Write("\n\t\t\t\t\tLast Name: ");
                Lastname = Console.ReadLine();
                validate = ValidateUser(Lastname);
            }
            while (validate == false);



            do
            {
                Console.Write("\n\t\t\t\t\tContact Number: ");
                string ContactNum_Validate = Console.ReadLine();
                validation_Contactnum = double.TryParse(ContactNum_Validate, out ContacNum);
            }
            while (validation_Contactnum == false);



            Console.Write("\n\t\t\t\t\tEmail: ");
            string UserEmail = Console.ReadLine();

            Console.Write("\n\t\t\t\t\tUsername or ID: ");
            Username = Console.ReadLine();

            do
            {

                //Console.Write("\n\t\t\t\t\tEnter code: ");
                Console.Write("\n\t\t\t\t\tEnter Password: ");
                
                code = Console.ReadLine();
                Pinvalid = false;

                if (string.IsNullOrEmpty(code))
                    Pinvalid = true;

            } while (Pinvalid);

            //open/creat the file text
            FileStream fs = new FileStream("LogIn.txt", FileMode.Append);

            //enable you to write in the text
            StreamWriter sw = new StreamWriter(fs);

            //write the infos in the text file
            //format in the textfile
            //sw.WriteLine("Username | Pin | FirstName | Lastname | Contact NUmber | Email \n");
            sw.WriteLine(Username + '|' + code + '|' + Firstname + '|' + Lastname + '|' + UserEmail + '|' + ContacNum + '|');




            //close the file
            sw.Close();
            fs.Close();


            //show the inputted infos
            //Console.Clear();
            Console.WriteLine("\n\t\t\t\t\tEntries that you inputted\n");
            Console.WriteLine("\n\t\t\t\t\tFullName: {0} {1}", Firstname, Lastname);
            Console.WriteLine("\t\t\t\t\tContact Number: " + ContacNum);
            Console.WriteLine("\t\t\t\t\tUser Email: " + UserEmail);
            //Console.WriteLine("Press any key to exit, thankyou!");






        }

        public static bool ValidateUser(string a)
        {
            if (string.IsNullOrEmpty(a))
            {
                return false;
            }

            foreach (char c in a)
            {
                while (char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
