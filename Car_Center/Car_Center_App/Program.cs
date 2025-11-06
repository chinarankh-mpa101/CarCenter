namespace Car_Center_App
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Console.Write("Zehmet olmasa seciminizi daxil edin: ");
            //int choice = Convert.ToInt32(Console.ReadLine());
            //switch (choice)
            //{
            //    case 1:
            //        Console.WriteLine("Car sale");
            //        break;
            //    case 2:
            //        Console.WriteLine("Rent a cae");
            //        break;
            //    case 3:
            //        Console.WriteLine("Bank");
            //        break;
            //    default:
            //        Console.WriteLine("Bele bir secim yoxdur");
            //        break;
            //}
            List<Bank> banks = new List<Bank>();
            while (true)
            {
                Console.Write("Zehmet olmasa seciminizi daxil edin: ");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Create account");
                        break;
                    case 2:
                        Console.WriteLine("Find existing account");
                        break;
                    case 3:
                        Console.WriteLine("Deposit money");
                        break;

                    case 4:
                        Console.WriteLine("Withdraw money");
                        break;
                    default:
                        Console.WriteLine("This is not correct choice");
                        break;
                }
            }
        }
    }
}
