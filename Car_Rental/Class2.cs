using Car_Rental;
using System;
using System.Collections.Generic;
using System.IO;
namespace Car_Rental
{
    public class Returned_Car_class : Renter_class
    {
        private Tranffic_offence traffic;
        private Company_class comp;
        private Client_Account cli;
       public Returned_Car_class()
        {
            traffic= new Tranffic_offence();
            comp = new Company_class(); 
            cli = new Client_Account();
        }
        public void Returning_Car()
        {
            Car car = new Car();
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* RETURNING A CAR PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Car_ID = int.Parse(Console.ReadLine());

            // First check if the car is rented or not
            if (car.Test_Car_Status(Car_ID) == 2)
            {
                
                // Get the data of the person that rent the car 
                List<string> data = new List<string>();
                data = Get_renter_Data(Car_ID);
                Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
                Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\t\tThe Renter :");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t\t- Person Name :"); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {data[0]}\n");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t\t- The Person SSN : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {data[1]}\n\n");

                // list to resive the all coast and the first payment
                List<double> remain = new List<double>();
                remain = GetRemainingMonay(Car_ID);

                Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\t\tThe Payment :");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t\t- All Renting Coast : $"); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {remain[1]}\n");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t\t- Previus Paied : $"); Console.ForegroundColor = ConsoleColor.Yellow; ; Console.Write($" {remain[0]}\n");

                // calculate the remaining money that should the renter pay it
                double rem = remain[1] - remain[0];
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t\t- Remaining Money : $"); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {rem}\n\n");

                Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\t\tNote:");
                Console.ForegroundColor = ConsoleColor.Cyan;   Console.WriteLine($"\n\t\tThe Remaining amount of money will be withdrawn from \n" +
                    $"\t\tYour account, includeing the losses if any\n\n");
                Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");

                Client_Account client_Account = new Client_Account();
                client_Account.TakingBalance(long.Parse(data[1]),rem);
                comp.SetAccount(rem);
                //List to recive data to check if there is any trffic offence

                traffic.DisplayAllTraffic(Car_ID);
                // while displaying the traffic offence take the losses from client account

                // now change the car status to available  
                car.Edit_Car_Status(Car_ID, 1);

                // now change the traffice offence case to 1 whitch is paid
                traffic.Pay_The_Fine(int.Parse(data[1]));
                
                // takking from client accout for traffic offence
                cli.TakingBalance(long.Parse(data[1]), traffic.allCoasts);
                
                // now move the old data to the old file 
                WriteToOldFile(Car_ID);

            }

            // show message if the car is not rented 
            else if (car.Test_Car_Status(Car_ID) == 4)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t- This Car is not rented , it's Reserved\n");
            }
            else if (car.Test_Car_Status(Car_ID) == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t- This Car is not rented , it's Available\n");
            }

        }
        public void WriteToOldFile(int carId)
        {
            if (!File.Exists("Old file.txt"))// create the file if it's not exist
            {
                try
                {
                    using (FileStream fs = File.Create("Old file.txt")) { }
                }
                catch 
                {
                    Console.WriteLine("Fail Create File");
                }
            }

            using (StreamReader reader = new StreamReader("Rent file.txt"))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    // if the line of car id not found write the data to the temp file
                    if (objectData.Length >= 10 && int.Parse(objectData[1]) != carId)
                    {
                        writer.WriteLine(line);
                    }
                    else if (objectData.Length >= 10 && int.Parse(objectData[1]) == carId)
                    {// else if the car id found update the data
                        using (StreamWriter ff = File.AppendText("Old file.txt"))// open the file in append mode
                        {
                            ff.WriteLine(line);// writting the data in the file
                            ff.Close();
                        }
                    }
                }
            }
            File.Delete("Rent file.txt");
            File.Move("Temp file.txt", "Rent file.txt");





        }
    }
    }

