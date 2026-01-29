using System;
using System.Collections.Generic;
using System.IO;

namespace Car_Rental
{
    public class Renter_class  : Safe_To_file_Interface
    {
        protected string First_name;
        protected string Last_name;
        protected string fullName;
        protected string Renter_Address_name;
        protected long Renter_SSN;
        protected long ATM_card;
        protected int Renter_Phone_number;
        protected DateTime Rental_Date;
        protected DateTime Returned_date;
        protected int Car_ID;
        protected double First_Payment;
        protected double Scond_Payment;
        protected double All_Rental_Coast;
        protected int number_Of_days;
        protected string AllData;
        static private string fileNAme = "Rent file.txt";
        protected Company_class company_Class;
        protected Client_Account client_Account1;
        private Car car;

        public Renter_class()
        {
            company_Class = new Company_class();
            client_Account1 = new Client_Account();
            car = new Car();
        }
        
        public long SSN_Prper
        {
            get { return Renter_SSN; }
            private set
            {
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value),
                        value, $"{nameof(SSN_Prper)} must be positive value");
                }
                Renter_SSN = value;
            }
        }
        public int Car_ID_Proper
        {
            get { return Car_ID; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value),
                        value, $"{nameof(Car_ID_Proper)} must be positive value");
                }
                Car_ID = value;
            }
        }
        public double First_Payment_Prper
        {
            get { return First_Payment; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value),
                        value, $"{nameof(First_Payment_Prper)} must be positive value");
                }
                First_Payment = value;
            }
        }
        public  void Renting_Data(int status,string NAmeFile)//تسجيل بيانات الايجار
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* RENTTING & BOOKING A CAR PART ");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the car ID : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Car_ID_Proper = int.Parse(Console.ReadLine());
                
                if (car.Test_Car_Status(Car_ID_Proper) == 1)
                {// if the car is available 

                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the first name of client : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; First_name = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the last name of client : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Last_name = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the client's SSN :  ");
                    Console.ForegroundColor = ConsoleColor.Yellow; SSN_Prper = int.Parse(Console.ReadLine());
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the client's ATM card : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; ATM_card = long.Parse(Console.ReadLine());

                    if (client_Account1.Check_ATM_card(ATM_card)) 
                    {
                        Rental_Date = DateTime.Now;
                        TheDateInput();

                        // claculate the number of day betwenn the current day and the returned day
                        TimeSpan Day_Number = Returned_date.Subtract(Rental_Date);
                        number_Of_days = Day_Number.Days;
                        number_Of_days++;
                       
                        // calculate the All_Rental_Coast form the car file (Rental_rate* number_Of_days)
                        All_Rental_Coast = (Car.Get_Rented_Rate(Car_ID_Proper) * number_Of_days);
                        double ret = client_Account1.GetBalance(SSN_Prper);
                        if (ret > All_Rental_Coast)
                        {

                            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the client's phone number : ");
                            Console.ForegroundColor = ConsoleColor.Yellow; Renter_Phone_number = int.Parse(Console.ReadLine());
                            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the client's address : ");
                            Console.ForegroundColor = ConsoleColor.Yellow; Renter_Address_name = Console.ReadLine();

                            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"\n\t\t\t** Total Rental Price = $ {All_Rental_Coast} **");
                            // Get the first payment 
                  again:          Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the First payment :");

                            Console.ForegroundColor = ConsoleColor.Yellow; First_Payment = double.Parse(Console.ReadLine());
                            if(First_Payment > All_Rental_Coast)
                            {
                                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tSorry You entered much than required, try agin");
                                goto again;
                            }
                            // set the first payment to the company account
                            company_Class.SetAccount(First_Payment);

                            //calculate the second payment that it is (All_Rental_Coast - first_paymen)
                            Scond_Payment = (All_Rental_Coast - First_Payment);

                            // now take the amount of money from the clint file 
                            client_Account1.TakingBalance(SSN_Prper, First_Payment);

                            WriteToFile(NAmeFile, status);  
                        }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tSorry Your Balance is not enough, try again latter.");
                            }
                    }
                        else
                        {

                            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"\n\t\tSory , Client  Data does not match , or You may have no account Try again later.");
                        }

                }
                else if(car.Test_Car_Status(Car_ID_Proper) == 2)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.Write("\t\tSory the car is ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("Rented.\n");
                }
                else if(car.Test_Car_Status(Car_ID_Proper) == 6)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.Write("\t\tSory the car is ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.Write("Reserved.\n");
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t"+ex.Message);
            }
            
        }

        public void display_previus_data()
        {
            using (StreamReader Reader = new StreamReader("Old file.txt"))
            {
                string line;
                while ((line = Reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    if (Data.Length >= 11 )
                    {
                        this.First_name = Data[0];
                        this.Car_ID = int.Parse(Data[1]);
                        this.Last_name = Data[2];
                        this.Renter_SSN = int.Parse(Data[3]);
                        this.Renter_Phone_number = int.Parse(Data[4]);
                        this.Rental_Date = DateTime.Parse(Data[5]);
                        this.First_Payment = double.Parse(Data[6]);
                        this.Scond_Payment = double.Parse(Data[7]);
                        this.All_Rental_Coast = double.Parse(Data[8]);
                        this.number_Of_days = int.Parse(Data[9]);
                        this.Renter_Address_name = Data[10];
                        DisplayData();
                    }
                }
            }
        }
        public virtual void WriteToFile(string FileName, int changStatusTo)
        {
            // first write data to the file then change the car statue in the car file
         AllData = $"{this.First_name},{this.Car_ID},{this.Last_name},{this.Renter_SSN},{this.Renter_Phone_number},{this.Rental_Date}," +
                $"{this.First_Payment},{this.Scond_Payment},{this.All_Rental_Coast},{this.number_Of_days},{this.Renter_Address_name}";
            if (!File.Exists(FileName))// create the file if it's not exist
            {
                try
                {
                    using(FileStream fs = File.Create(FileName)) { }
                }
                catch
                {
                    Console.WriteLine("Faild to Create File");
                }
            }

            if (File.Exists(FileName))
            {
                using (StreamWriter ff = File.AppendText(FileName))// open the file in append mode
                {
                    ff.WriteLine(AllData);// writting the data in the file
                    ff.Close();
                }
            }

            // second change the car status
            Car n  = new Car();
            n.Edit_Car_Status(Car_ID, changStatusTo);
        }
        private void TheDateInput()// Input the date in the correct format
        {
            bool pass = false;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Contract end date in the format DD/MM/YYYY : ");
                Console.ForegroundColor = ConsoleColor.Yellow; string input = Console.ReadLine();

                DateTime date;
                if (DateTime.TryParse(input, out date))
                {
                    pass = true;
                    Returned_date = date;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tinvalid input,try agin :");
                }
            } while (pass == false);
        }
        public void Search_For_Renter() // by the Tenter SSn or the car id
        {
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t SEARCHING FOR A CAR PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\tEnter the car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow; int id = int.Parse(Console.ReadLine());
            GetDataFromFile(id, fileNAme);// assign data from file to the varibles
            if (SSN_Prper != 0)
            {
                DisplayData();// display the data
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\tThere is no Car rented eith this id");
            }
        }
        public void DisplayData()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tCar Renter        |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{First_name} {Last_name}\n");
            
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRenter SSN        |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Renter_SSN}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRenter Phone      |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Renter_Phone_number}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRenter Address    |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Renter_Address_name}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tCar ID            |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Car_ID}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRenting Data      |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Rental_Date.ToShortDateString()} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRentting Duration |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{number_Of_days} Days\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRenting Coast     |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${All_Rental_Coast} \n");


            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->  ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tMoney Paid        |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${First_Payment}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tRemaining Money   |-> "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${Scond_Payment}\n");

            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
        }
        public void GetDataFromFile(int id, string FileName)
        {
            using (StreamReader Reader = new StreamReader(FileName))
            {
                string line;
                while ((line = Reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    if (Data.Length >= 11 && int.Parse(Data[1]) == id)
                    {
                        this.First_name = Data[0];
                        this.Car_ID = id;
                        this.Last_name = Data[2];
                        this.Renter_SSN = int.Parse(Data[3]);
                        this.Renter_Phone_number = int.Parse(Data[4]);
                        this.Rental_Date = DateTime.Parse(Data[5]);
                        this.First_Payment = double.Parse(Data[6]);
                        this.Scond_Payment = double.Parse(Data[7]);
                        this.All_Rental_Coast = double.Parse(Data[8]);
                        this.number_Of_days = int.Parse(Data[9]);
                        this.Renter_Address_name = Data[10];    
                        break;
                    }
                }
            }
        }
         public List<string> Get_renter_Data(int id)
        {
            List<string> data = new List<string>();
            string line,ssn="";
            using (StreamReader Reader = new StreamReader(fileNAme))
                while ((line = Reader.ReadLine()) != null)
            {
                string[] Data = line.Split(',');
                if (Data.Length >= 11 && int.Parse(Data[1]) == id)
                {
                    this.First_name = Data[0];
                    this.Last_name = Data[2];
                     ssn= Data[3];
                    break;
                }
            }
            string fullName = this.First_name +" "+ this.Last_name;
           data.Add(fullName);
            data.Add(ssn);
            return data;
        }
        public List<double> GetRemainingMonay(int id)
        {
            List<double> remain = new List<double>();

            string line;
            using (StreamReader Reader = new StreamReader(fileNAme))
                while ((line = Reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    if (Data.Length >= 11 && int.Parse(Data[1]) == id)
                    {
                        this.First_Payment = double.Parse(Data[6]);
                        this.All_Rental_Coast = double.Parse(Data[8]);
                      
                        break;
                    }
                }
            remain.Add(this.First_Payment);
            remain.Add(this.All_Rental_Coast);
            return remain;
        }
    
    }

}
