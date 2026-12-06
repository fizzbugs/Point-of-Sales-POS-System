using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Group7_A54_IT111L
{
    class PurchaseProduct
    {
        //Gawa nila James
        public void PurchaseProd()
        {
            string productOne;
            bool itemValidate;
            int repeat = 0;
            while (repeat != 3)
            {
                do
                {
                    Console.Write("\n\t\t\t\t\tBuy a product:");
                    productOne = Console.ReadLine().Trim();
                    itemValidate = Itemvalid(productOne);
                } while (itemValidate == false);
                repeat++;
            }
        }

        public static bool Itemvalid(string item)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                Console.WriteLine("\n\t\t\t\t\tInput an item!");
                return false;
            }
            else if (item.Length > 20)
            {
                Console.WriteLine("\n\t\t\t\t\tMaximum characters exceeded!");
                return false;
            }

            return true;
        }
    }
}
