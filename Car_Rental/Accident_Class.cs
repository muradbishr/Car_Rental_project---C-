using System;
using System.Collections.Generic;
using System.IO;


namespace Car_Rental
{
    internal class Accident_Class :Main_Interface
    {
        private string Accident_Place;
        protected int Car_Id;
        protected string PersonName;
        protected int Person_Snn;
        private int Death_number;
        private int Injury_number;
        protected int Tenter_Snn;
        public double Accident_Coast { get; set; }
        protected DateTime Accident_date;
        private DateTime Accident_Time;
        private string AccidentDay;
        protected string AllData;
        private string file_Name_Accident = "Accident File.txt";

        //Registting_Accident_Data
        public virtual void Regstting_data()
        {
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* REGISTTING ACCIDENT PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Car_Id = int.Parse(Console.ReadLine());

            if (Car.Search_ForID((Car_Id)))
            {
                var objecte = new Renter_class();
                // Get the data of the person that rent the car 
                List<string> data = new List<string>();
                data = objecte.Get_renter_Data(Car_Id);
                // display the personn data




                Console.ForegroundColor = ConsoleColor.Green; Console.Write($"\n\t\t\tPerson Name : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine($"{data[0]}\n");

                Console.ForegroundColor = ConsoleColor.Green; Console.Write($"\n\t\t\tThe Person Id : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{data[1]}\n");


                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Accident place : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Accident_Place = Console.ReadLine();

                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the injury cases number : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Injury_number = int.Parse(Console.ReadLine());

                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Death cases number : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Death_number = int.Parse(Console.ReadLine());

                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Accident Coast : ");
                Console.ForegroundColor = ConsoleColor.Yellow; Accident_Coast = double.Parse(Console.ReadLine());

                TheDateInput();
              
                DayOfWeek DayOF = Accident_date.DayOfWeek;// get the day name
                AccidentDay = DayOF.ToString();

                AllData = $"{Car_Id},{data[0]},{data[1]},{Accident_Place},{Accident_date},{AccidentDay},{Injury_number},{Death_number},{Accident_Coast}";
                SafeToFile();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tThe Car is not found.");
                Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\tPress any key to continue.");
                Console.ReadKey();
                Console.Clear();
                Program.Tranffic_Offence_menu();
            }
        }
        public virtual void SafeToFile()
        {
            if (!File.Exists(file_Name_Accident))// create the file if it's not exist
            {
                try
                {
                  
                    using (FileStream fs = File.Create(file_Name_Accident)) { }
                }
                catch 
                {
                    Console.WriteLine($"Faild To create File {file_Name_Accident}");
                }
            }
            if (File.Exists(file_Name_Accident))
            {// if the file is found write the data
                using (StreamWriter accident = File.AppendText(file_Name_Accident))// open the file in append mode
                {
                    accident.WriteLine(AllData);// writting the data in the file
                    accident.Close();
                }
            }
        }
        public void TheDateInput()// Input the date in the correct format
        {
            bool pass = false;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Accident date in the format DD/MM/YYYY : ");
                Console.ForegroundColor = ConsoleColor.Yellow; string input = Console.ReadLine();

                DateTime date;
                if (DateTime.TryParse(input, out date))
                {
                    pass = true;
                    Accident_date= date;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\t\tinvalid input,try agin");
                }
            } while (pass == false);
        }

        public virtual void Search_For()
        {
            bool found = false;
            int id;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Car ID : ");
                Console.ForegroundColor = ConsoleColor.Yellow; id = int.Parse(Console.ReadLine());

               
                StreamReader traffic = new StreamReader(file_Name_Accident);
                string line;
                while ((line = traffic.ReadLine()) != null)
                {
                    if (line.Length > 0)// this for ignoring the empty lines in the file
                    {

                        string[] TRAFFIC_OFFENCE_DATA_FROM_FILE = line.Split(',');
                        this.Car_Id = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[0]);
                        if (id == this.Car_Id)
                        {
                            this.PersonName = TRAFFIC_OFFENCE_DATA_FROM_FILE[1];
                            this.Person_Snn = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[2]);
                            this.Accident_Place = TRAFFIC_OFFENCE_DATA_FROM_FILE[3];
                           this.Accident_date = DateTime.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[4]);
                            this.AccidentDay = TRAFFIC_OFFENCE_DATA_FROM_FILE[5];
                            this.Injury_number = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[6]);
                            this.Death_number = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[7]);
                            this.Accident_Coast = double.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[8]);
                            Console.WriteLine(ToString());
                            found = true;
                            break;
                        }
                    }
                }
                if (found == false && id != 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tCar not exist with id {0}", id);
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\tTry again, or press 0 to exit");
                }
            } while (found == false && id != 0);
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\tPress Any Key To Continue.....");
            Console.ReadKey();
            Console.Clear();
            Program.Tranffic_Offence_menu();
        }
        public virtual void Display_Details()
        {
            StreamReader traffic = new StreamReader(file_Name_Accident);
            string line;
            while ((line = traffic.ReadLine()) != null)
            {
                if (line.Length > 0)// this for ignoring the empty lines in the file
                {
                    string[] TRAFFIC_OFFENCE_DATA_FROM_FILE = line.Split(',');
                    this.Car_Id = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[0]);
                    this.PersonName = TRAFFIC_OFFENCE_DATA_FROM_FILE[1];
                    this.Person_Snn = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[2]);
                    this.Accident_Place = TRAFFIC_OFFENCE_DATA_FROM_FILE[3];
                    this.Accident_date = DateTime.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[4]);
                    this.AccidentDay = TRAFFIC_OFFENCE_DATA_FROM_FILE[5];
                    this.Injury_number = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[6]);
                    this.Death_number = int.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[7]);
                    this.Accident_Coast = double.Parse(TRAFFIC_OFFENCE_DATA_FROM_FILE[8]);
                    show_Data(); 
                }
            }

        }
        public virtual void show_Data()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t CCar ID :  : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Car_Id}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\"Perso Name  : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.PersonName}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tPerson SSN :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {this.Person_Snn}\n");


            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tAccident Place: "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Accident_date}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tAccident Date :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Accident_date.ToShortDateString()} \n");



            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t\"Accident Day : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.AccidentDay}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t The death Rate :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {this.Death_number}\n");


            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tThe Injury rate : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Injury_number}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tAccident Coast :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{Accident_Coast}\n");

            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");

        }
 
    }
}
