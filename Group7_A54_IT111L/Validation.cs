using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace Group7_A54_IT111L
{
    class Validation : AbstractValue
    {
        //declaration of variables
        private int inputInt; // Encapsulation - only be modfied in class
        public bool checkValue = false;
        //constructor - if instance is created in main it will run
        public Validation()
        { inputInt = 0; }
        //property
        public string inputString //get - access on my private field // set - to store it on my private field
        { get; set; }

        //Validation for int i.e. Code, Quantity
        public override string InputInt(string message, int min)
        {
            do //PostTest while statement
            {
                try
                {
                    Console.Write(message);
                    inputInt = int.Parse(Console.ReadLine().Trim());
                    checkValue = false;
                    if (inputInt.ToString().Length != min)
                    {
                        MessageBox.Show("\tInvalid Value \nPLease enter 5 digit character.", "ERROR");
                        checkValue = true;
                    }
                    else if (inputInt.ToString().Length == 0)
                    {
                        MessageBox.Show("Please enter something.", "ERROR");
                        checkValue = true;
                    }
                }
                catch
                {
                    MessageBox.Show("\tInvalid Value \nPLease enter 5 digit character.", "ERROR");
                    checkValue = true;
                }
            } while (checkValue);
            return inputInt.ToString();
        }
        public override string InputInt(string message)
        {
            do //PostTest while statement
            {
                try
                {
                    Console.Write(message);
                    inputInt = int.Parse(Console.ReadLine().Trim());
                    checkValue = false;
                    
                    if (inputInt.ToString().Length == 0)
                    {
                        MessageBox.Show("Please enter something.", "ERROR");
                        checkValue = true;
                    }
                }
                catch
                {
                    MessageBox.Show("Invalid Value.", "ERROR");
                    checkValue = true;
                }
            } while (checkValue);
            return inputInt.ToString();
        }
        public override string Price_Input(string message)
        {
            double input;
            bool checkInput;
            do
            {
                Console.Write(message);
                checkInput = double.TryParse(Console.ReadLine(), out input);
                if (!checkInput)
                    MessageBox.Show("Invalid input, try again.", "ERROR");
                else if (input < 0)
                    MessageBox.Show("Please Input a non-negative value.", "ERROR");
            } while (!checkInput || input < 0);
            return input.ToString();
        }
        //Validation for string i.e. name, description
        public override string InputString(string message)
        {
            do //PostTest while statement
            {
                try
                {
                    Console.Write(message);
                    inputString = Console.ReadLine().Trim();
                    checkValue = false;
                    if (string.IsNullOrEmpty(inputString))
                        throw new FormatException();
                }
                catch (FormatException error)
                {
                    MessageBox.Show(error.Message, "ERROR");
                    checkValue = true;
                }
            } while (checkValue);
            return inputString.ToString();
        }
    }
    //Data cannot be accessible to the outside
    abstract class AbstractValue
    {
        public abstract string InputInt(string message, int min);
        public abstract string InputInt(string message);
        public abstract string Price_Input(string message);
        public abstract string InputString(string message);
    }
}
