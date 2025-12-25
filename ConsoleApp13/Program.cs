using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WhileLoop
    {
        internal class Program
        {
            static void Main(string[] args)
            {

                string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad. I like shit.", "I like all four of the menu choices." };
                int periodLocation = 0;

                foreach (string myString in myStrings)
                {
                    periodLocation = myString.IndexOf('.');
                    string currStr = myString;

                    while (periodLocation != -1)
                    {
                        string cutString = currStr.Remove(periodLocation);
                        Console.WriteLine(cutString);

                        currStr = currStr.Substring(periodLocation + 1).TrimStart();
                        periodLocation = currStr.IndexOf(".");
                    }
                }

            }
        }
    }


