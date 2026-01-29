using System;
using System.Collections.Generic;
using System.IO;

namespace Car_Rental
{
    // this class inherit from traffic class and from the mainInterface that the inherted class inherit
    internal class Tranffic_offence : Accident_Class
    // مخالفة قانون المرور
    {
        private string Tranffic_offence_Type;
        private string file_Name_Tranffic_offence = "Tranffic file.txt";
        private int paymenyCase;
        private Client_Account cli;
        public double allCoasts { set; get; }
        public Tranffic_offence()
        {
            cli = new Client_Account();
        }
        
            //Registting_Accident_Data
        public override void Regstting_data()// rigesting the traffic offence
        {
            Car n = new Car();
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Car_Id = int.Parse(Console.ReadLine());
            if (n.Test_Car_Status(Car_Id) == 2)
            {
                if (Car.Search_ForID((Car_Id)))
                {
                    var objecte = new Renter_class();
                    // Get the data of the person that rent the car 
                    List<string> data = new List<string>();
                    data = objecte.Get_renter_Data(Car_Id);
                    // display the personn data
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\n\t\t\t-Person NAme : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{data[0]}");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\n\t\t\t-The Person SSN : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{data[1]}");
                    // get the Tranffic offence type and coast
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter The type of Tranffic offence : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Tranffic_offence_Type = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Tranffic offence Coast : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Accident_Coast = double.Parse(Console.ReadLine());
                    TheDateInput();
                    paymenyCase = 0;
                    AllData = $"{Car_Id},{data[0]},{data[1]},{Tranffic_offence_Type},{Accident_Coast},{paymenyCase},{Accident_date}";
                    SafeToFile();
                    //IncreaseTrafficOFfenceNum(data[1]);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\t\t\tThe Car is not found.");
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\n\t\t\tPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Program.Tranffic_Offence_menu();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\tCar is not rented !");
            }


        }
        public override void Display_Details()
        {

            using (StreamReader reader = new StreamReader(file_Name_Tranffic_offence))
            {
                bool found = false;
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Length > 0)// this for ignoring the empty lines in the file
                    {
                        string[] TRAFFIC_OFFENCE_DATA_FROM_FILE = line.Split(',');
                        if (TRAFFIC_OFFENCE_DATA_FROM_FILE.Length >= 7)
                        {
                            this.Car_Id = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[0]);
                            this.PersonName = TRAFFIC_OFFENCE_DATA_FROM_FILE[1];
                            this.Person_Snn = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[2]);
                            this.Tranffic_offence_Type = TRAFFIC_OFFENCE_DATA_FROM_FILE[3];
                            this.Accident_Coast = double.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[4]);

                            this.paymenyCase = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[5]);
                            this.Accident_date = DateTime.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[6]);
                            found = true;

                        }
                    }
                }
                if (found == true)
                {
                    show_Data();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- No Traffic Offence found\n");
                }
            }
        }
        public override void Search_For()
        {
            bool found = false;
            int id;
            do
            {
                Console.WriteLine("Enter the Car ID:");
                id = int.Parse(Console.ReadLine());

                using (StreamReader reader = new StreamReader(file_Name_Tranffic_offence))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Length > 0)// this for ignoring the empty lines in the file
                        {
                            string[] TRAFFIC_OFFENCE_DATA_FROM_FILE = line.Split(',');
                            if (TRAFFIC_OFFENCE_DATA_FROM_FILE.Length >= 7)
                            {
                                this.Car_Id = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[0]);
                                if (id == this.Car_Id)
                                {
                                    this.PersonName = TRAFFIC_OFFENCE_DATA_FROM_FILE[1];
                                    this.Person_Snn = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[2]);
                                    this.Tranffic_offence_Type = TRAFFIC_OFFENCE_DATA_FROM_FILE[3];
                                    this.Accident_Coast = double.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[4]);
                                    this.Accident_date = DateTime.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[6]);
                                    this.paymenyCase = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[5]);
                                    show_Data();
                                    found = true;
                                    //break;
                                }

                            }
                        }

                    }
                }
                if (found == false && id != 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t\tCar not exist with id {0}", id);
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\t\t\tTry again, or press 0 to exit");
                }
            } while (found == false && id != 0);
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\n\t\t\tPress Any Key To Continue.....");
            Console.ReadKey();
            Console.Clear();
            Program.Tranffic_Offence_menu();
        }
        public List<string> CheckRForTrsfficE(int id)
        {// returning the traffic offence type and coast

            List<string> remain = new List<string>();
            string TempAccident_Coast = "";
            string line, num = "0", TemppaymenyCase = "1";
            double losses = 0;

            using (StreamReader Reader = new StreamReader(file_Name_Tranffic_offence))
                while ((line = Reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    if (Data.Length > 0)
                    {// if the car found assign the traffic offence type and coast
                        this.Car_Id = int.Parse(Data[0]);
                        if (Car_Id == id && Data[5] != "1")
                        {
                            this.Tranffic_offence_Type = Data[3];
                            TempAccident_Coast = Data[4];
                            TemppaymenyCase = Data[5];
                            losses = double.Parse(Data[4]);
                            num = "1";
                            // Deduct from client's account the traffic offence coast
                            break;
                        }
                    }
                }

            remain.Add(num);
            remain.Add(this.Tranffic_offence_Type);
            remain.Add(TempAccident_Coast);
            remain.Add(TemppaymenyCase);
            return remain;
        }
        public void DisplayAllTraffic(int id)
        {
            // this function works when the clenit return the car the function display the traffic offence type and
            // coast and assin the totall coast of traffic offence to the property 
            List<string> all = new List<string>();
            List<double> allCoast = new List<double>();
            string line;
            double sum = 0;

            using (StreamReader Reader = new StreamReader(file_Name_Tranffic_offence))
                while ((line = Reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    if (Data.Length > 0)
                    {// if the car found assign the traffic offence type and coast
                        this.Car_Id = int.Parse(Data[0]);
                        if (Car_Id == id && Data[5] != "1")
                        {
                            this.Tranffic_offence_Type = Data[3];
                            this.Accident_Coast = double.Parse(Data[4]);
                            all.Add(Tranffic_offence_Type);
                            allCoast.Add(Accident_Coast);
                        }
                    }
                }
            if (all.Count > 0)
            {// if the lists is no empty
                Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
                Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\t\t -Have a traffic offence :");
                for (var i = 0; i < all.Count; i++)
                {// display the traffic offence and thier coast

                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t-Type : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{all[i]} \t");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\t-Coast : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${allCoast[i]} \n\n");
                }
                // get the total coast of the traffic offence
                foreach (var item in allCoast)
                {
                    sum += item;
                }
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\tTotal Coast : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{sum}");
                this.allCoasts = sum;
                cli.TakingBalance(id, sum);
            }
            else
            {

                Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\t\t-No traffic Offence :");
            }
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
        }
        public override void SafeToFile()
        {
            if (!File.Exists(file_Name_Tranffic_offence))// create the file if it's not exist
            {
                try
                {
                    //File.Create("Tranffic file.txt");
                    using (FileStream fs = File.Create(file_Name_Tranffic_offence)) { }
                }
                catch
                {
                    Console.WriteLine($"Faild To create File {file_Name_Tranffic_offence}");
                }
            }
            if (File.Exists(file_Name_Tranffic_offence))
            {// if the file is found write the data
                using (StreamWriter traffic = File.AppendText(file_Name_Tranffic_offence))// open the file in append mode
                {
                    traffic.WriteLine(AllData);// writting the data in the file
                    traffic.Close();
                }
            }

        }
        public void Pay_The_Fine(int ssn)
        {

            using (StreamReader reader = new StreamReader(file_Name_Tranffic_offence))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    // if the line of car id not found write the data to the temp file
                    if (objectData.Length >= 7 && int.Parse(objectData[2]) != ssn)
                    {
                        writer.WriteLine(line);
                    }
                    else if (objectData.Length >= 7 && int.Parse(objectData[2]) == ssn)
                    {// else if the car id found update the data

                        string te = $"{objectData[0]},{objectData[1]},{objectData[2]},{objectData[3]},{objectData[4]},{1},{objectData[6]}";
                        writer.WriteLine(te);
                    }
                    this.allCoasts = double.Parse(objectData[4]);
                }
            }

            // replace the original file with the update file
            File.Delete(file_Name_Tranffic_offence);
            File.Move("Temp file.txt", file_Name_Tranffic_offence);

        }

        public override void show_Data()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Car name : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Car_Id}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"Person Name: "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"  {PersonName}\n ");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Person SSN : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Person_Snn} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Traffic offence Type : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Tranffic_offence_Type} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Traffic offence data : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${this.Accident_date.ToShortDateString()} Per Day \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Traffic offence Coast : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Accident_Coast}\n");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Payment : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{((paymenyCase == 0) ? "Unpaied" : (paymenyCase == 1) ? "Paid" : "None")}\n");

            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
        }
    }
}
