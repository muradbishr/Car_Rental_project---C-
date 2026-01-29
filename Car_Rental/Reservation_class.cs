using System;
using System.Collections.Generic;
using System.IO;

namespace Car_Rental
{
    internal class Reservation_class : Renter_class
    {

        private double cancel_coast;// it will require the time of canceling
        // if the cancel was in the first 24 houre no coast,and if more than 24 hourse 50% of the coast
        private double remaining_Money;
        static private string FileName = "Reservation file.txt";
        Client_Account Client_Account;
        private Car car;

        public Reservation_class()
        {
            Client_Account = new Client_Account();
            car = new Car();
        }
        public void Cancel_Reservation()
        {
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* CANCELLING BOOKed CAR PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Car_ID = int.Parse(Console.ReadLine());
            GetDataFromFile(Car_ID, FileName);// get all data
           
            if (car.Test_Car_Status(Car_ID) ==4 )// if the car is reserved
            {
                Console.ForegroundColor = ConsoleColor.Cyan;Console.Write($"\n\t\tReserver name : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.First_name} {this.Last_name}");
                int  number_Of_day = GetDaysNumber(Car_ID);
                // if the Reservation is exist display the Reservater name 
                // and calculate the calncel coast

                // get the first payment from file
                List<double> days = new List<double>();
                days=GetRemainingMonay(Car_ID);
                First_Payment = days[0];

                if (number_Of_day < 1)
                {
                    cancel_coast = First_Payment * 0; // deducated 10%}
                }
                if (number_Of_day == 1)
                {
                    cancel_coast = First_Payment * 0.1; // deducated 10%}
                }
                if (number_Of_day > 1 && number_Of_days <= 2)
                {
                    cancel_coast = First_Payment * 0.4;// deducated 40%
                }
                if (number_Of_day > 2 && number_Of_days <= 3)
                {
                    cancel_coast = First_Payment * 0.6;// deducated 60%
                }
                if (number_Of_day > 3 && number_Of_days <= 4)
                {
                    cancel_coast = First_Payment * 0.8;// deducated 80%
                }
                if(number_Of_day > 4)
                {
                    cancel_coast = First_Payment * 1;
                }
                remaining_Money = First_Payment - cancel_coast;
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\n\t\tThe Cancel coast is =  ");
                Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${cancel_coast} ");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"has been deducated from your balance\n");

                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\n\t\tYour Remaining money is = ");
                Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"4{remaining_Money}");


                // now add the remaining money for the client to his account
                Client_Account.AddingBalamce(Renter_SSN, remaining_Money);
                Car n = new Car();
                n.Edit_Car_Status(Car_ID, 1);// Change car status to available

            }    
            else if(car.Test_Car_Status(Car_ID) == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tThe Car is not reserved ,it's available");
            }
            else if (car.Test_Car_Status(Car_ID) == 2)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tThe Car is not reserved ,it's Rented");
            }

        }

        public int GetDaysNumber(int carId)
        {
            Car car = new Car();    
            int num=0;
            using (StreamReader Reader = new StreamReader(FileName))
            {
                string line;
                while ((line = Reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    this.Car_ID = int.Parse(Data[1]);
                    if (Data.Length >= 0)
                    {
                        if (carId == this.Car_ID && car.Test_Car_Status(Car_ID) == 4)
                        {
                            this.Rental_Date = DateTime.Parse(Data[5]);
                            Returned_date = DateTime.Now;
                            TimeSpan Day_Number = Returned_date.Subtract(Rental_Date);
                            number_Of_days = Day_Number.Days;
                            num = number_Of_days;
                            break;
                        }
                    }
                }
            }
            
            num++;
            Console.WriteLine(num);
            return num;
        }
            

    }
}
