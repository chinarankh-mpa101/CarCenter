using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Center_App
{
    public class Bank
    {
        public int Id { get; set; }
        public string Password {  get; set; }

        public static void CreateAccount()
        {
            Console.WriteLine("Enter your name: ");
            string name=Console.ReadLine();

            Console.WriteLine("Enter your name: ");
            string password=Console.ReadLine();


        }

        public static void ExistAccount()
        {
            Console.WriteLine("Enter id of your account");
            int id = Convert.ToInt32(Console.ReadLine());
            if()

        }


    }
}
