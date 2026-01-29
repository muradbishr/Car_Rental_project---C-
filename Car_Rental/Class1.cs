using System;
using System.IO;
// this class has done
namespace Car_Rental
{
    public class Car :Main_Interface
    {

        private string Car_name;
        private int Car_ID;
        private string Model;
        private string Type;
        private double Rental_Rate;
        private int Car_Numbers;
        private enum Status { Rented=2, Reserved=4, Available=1, Unkown=0 }
        private Status Car_Status = Status.Available;
        static private string FileName = "Cars file.txt";

        // Functions
        public Car(string carName = "", int ID = 0, string Model = "",
        string Type = "", double Rental_Rate = 0.0, int Car_Numbers = 0)
        {
            
            this.Car_name = carName;
            IDPro = ID;
            this.Model = Model;
            this.Type = Type;
            Rental_Rate_Pro = Rental_Rate;
            Car_NumbersPro = Car_Numbers;
            //AddToFile();// Storing the data into the car file
        }
        //Regest_Car
        public  void Regstting_data()
        {
            try
            {
                
                Console.ForegroundColor = ConsoleColor.Cyan;  Console.Write("\n\n\n\t\tEnter the car name :  ");
                Console.ForegroundColor = ConsoleColor.Yellow; Car_name = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Car IP :  ");
                Console.ForegroundColor = ConsoleColor.Yellow; IDPro = int.Parse(Console.ReadLine());
                if (!Search_ForID(IDPro))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the car model : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Model = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the car Type :");
                    Console.ForegroundColor = ConsoleColor.Yellow; Type = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the car Rental Rate Per Day : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Rental_Rate_Pro = double.Parse(Console.ReadLine());
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the car number : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Car_NumbersPro = int.Parse(Console.ReadLine());
                    Car_Status = Status.Available;
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t\t\t\tCar Added Successfully.");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if(Search_ForID(IDPro))
                {
                    Console.WriteLine("Sory,You can't Use this id,it's already exist!");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Program.Cars_Menue();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Program.Cars_Menue(); // if an exception ocure go to the main menu
            }
        }
        public int IDPro
        {
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                       "must be positive number.");
                }
                Car_ID = value;
            }
            get { return this.Car_ID; }
        }
        public double Rental_Rate_Pro
        {
            get { return this.Rental_Rate; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        " must be positive rate.");
                }
                this.Rental_Rate = value;
            }
        }
        public int Car_NumbersPro
        {
            get { return this.Car_NumbersPro; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        " must be bigger than 0.\n");
                }
                this.Car_Numbers = value;
            }
        }
        public void AddToFile()
        {
            string te = $"{this.Car_name},{this.Car_ID},{this.Type},{this.Model},{this.Car_Numbers},{this.Rental_Rate},{this.Car_Status}";

            if (!File.Exists("Cars file.txt"))// create the file if it's not exist
            {
                try
                {
                    File.Create("Cars file.txt");
                    using (FileStream fs = File.Create("Cars file.txt")) { }
                }
                catch 
                {
                    Console.WriteLine("Faild to Create File");
                }
            }

            if (File.Exists("Cars file.txt"))
            {
                using (StreamWriter ff = File.AppendText("Cars file.txt"))// open the file in append mode
                {
                    ff.WriteLine(te);// writting the data in the file
                    ff.Close();
                }
            }
            Program.Cars_Menue();
        }
        public void Display_Details()
        {
            string lines;
          
            using (StreamReader carFileR = new StreamReader(FileName))
            {
                
                while ((lines = carFileR.ReadLine()) != null)
                {
                    if (lines.Length > 0)// this for ignoring the empty lines in the file
                    {
                        string[] data = lines.Split(','); // The data seprate by comma split all and assign the data into the array
                        this.Car_name = data[0];
                        this.Car_ID = int.Parse(data[1]);
                        this.Type = data[2];
                        this.Model = data[3];
                        this.Car_Numbers = int.Parse(data[4]);
                        this.Rental_Rate = double.Parse(data[5]);

                        if (data[6] == "Rented")
                            Car_Status = Status.Rented;
                        else if (data[6] == "Reserved")
                            Car_Status = Status.Reserved;
                        else if (data[6] == "Available")
                            Car_Status = Status.Available;
                        else
                            Car_Status = Status.Unkown;
                        show_Data();// calling the ToString to display the content in each iteration
                    }
                }
            }
            
        }
        static public double Get_Rented_Rate(int IdCar)
        {
            double ret = 0.0f;
            if (!File.Exists(FileName))// create the file if it's not exist
            {
                StreamReader carFile = new StreamReader(FileName);
            }
            using (StreamReader reader = new StreamReader(FileName))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split(',');
                    if (data.Length >= 7 && int.Parse(data[1]) == IdCar)
                    {
                        ret = double.Parse(data[5]);
                    }
                }
            }
            return ret;
        }
        public void Search_For()
        {
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t SEARCHING CAR PART ");
 A:         Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow;
        int temp = int.Parse(Console.ReadLine());
            do
            {
                using (StreamReader reader = new StreamReader(FileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 7 && int.Parse(data[1]) == temp)
                        {
                            this.Car_name = data[0];
                            this.Car_ID = int.Parse(data[1]);
                            this.Type = data[2];
                            this.Model = data[3];
                            this.Car_Numbers = int.Parse(data[4]);
                            this.Rental_Rate = double.Parse(data[5]);
                            if (data[6] == "Rented")
                                Car_Status = Status.Rented;
                            else if (data[6] == "Rented")
                                Car_Status = Status.Reserved;
                            else if (data[6] == "Available")
                                Car_Status = Status.Available;
                            else
                                Car_Status = Status.Unkown;

                            found = true;
                            show_Data();
                            break;
                        }
                    }
                }
                if (found == false && temp != 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tNot found,Try agin or press 0 to exit");
                    goto A;
                }
            } while (found == false && temp != 0);
           
        }
        static public bool Search_ForID(int temp)
        {
            bool found = false;
          
                using (StreamReader reader = new StreamReader(FileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 7 && int.Parse(data[1]) == temp)
                        {
                            found = true;
                            break;
                        }
                    }
                }
                
            
            return found;
        }
        public int Test_Car_Status(int temp)
        {
            if (!File.Exists(FileName))// create the file if it's not exist
            {
                StreamReader carFile = new StreamReader(FileName);
            }
            if(File.Exists(FileName)) {
                using (StreamReader reader = new StreamReader(FileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 7 && int.Parse(data[1]) == temp)
                        {
                            if (data[6] == "Rented")
                                return 2;
                            else if (data[6] == "Reserved")
                                return 4;
                            else if (data[6] == "Available")
                                return 1;
                            else
                                return 0;
                        }
                    }
                }
                }

            return 0;
        }
        public void Delete_Car()
        {
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t ADDING CAR PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            string Car_ID_Temp = Console.ReadLine();
            if (Test_Car_Status(int.Parse(Car_ID_Temp)) == 0 || Test_Car_Status(int.Parse(Car_ID_Temp)) == 1)
            {
                using (StreamReader reader = new StreamReader(FileName))
                using (StreamWriter writer = new StreamWriter("Tem p file.txt"))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] objectData = line.Split(',');
                        if (objectData.Length >= 7 && objectData[1] != Car_ID_Temp)
                        {
                            writer.WriteLine(line);
                        }
                        else if (objectData.Length >= 7 && objectData[2] == Car_ID_Temp)
                        {
                            found = true;
                        }
                    }
                }
                // replace the original file with the update file
                File.Delete(FileName);
                File.Move("Temp file.txt",  FileName);

                string message = (found == true) ? "Car not found" : "Car deleted successfully";
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t"+message);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tCan't Delet The Car , Until It Returns.\n");
            }
        }

        public void Edit_Car_Info()
        {
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t EDITTING A CAR PART ");
  A:         Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Car ID : ");
            Console.ForegroundColor = ConsoleColor.Yellow; string Car_ID_Temp = Console.ReadLine();
           
            if(Test_Car_Status(int.Parse(Car_ID_Temp)) == 0 || Test_Car_Status(int.Parse(Car_ID_Temp)) == 1) {
                using (StreamReader reader = new StreamReader(FileName))
                using (StreamWriter writer = new StreamWriter("Temp file.txt"))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] objectData = line.Split(',');
                        // if the line of car id not found write the data to the temp file
                        if (objectData.Length >= 7 && objectData[1] != Car_ID_Temp)
                        {
                            writer.WriteLine(line);
                        }
                        else if (objectData.Length >= 7 && objectData[1] == Car_ID_Temp)
                        {// else if the car id found update the data
                            found = true;
                            this.Regstting_data();
                            string te = $"{this.Car_name},{this.Car_ID},{this.Type},{this.Model},{this.Car_Numbers},{this.Rental_Rate},{this.Car_Status}";
                            writer.WriteLine(te);
                        }
                    }
                }
               
         
           
                // replace the original file with the update file
                File.Delete(FileName);
                File.Move("Temp file.txt", FileName);   
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tCan't edit The Car Data,Until It Returns");
                
            }
            if (found == false & Car_ID_Temp!="0")
            {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tUnvalid input,Try agin or press 0 to exit");
                    goto A;
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();

            Program.Cars_Menue();
        }
        public void show_Data()
        {
         
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Car name : ");      Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Car_name} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Car ID : ");        Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"  {this.Car_ID}\n ");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Car Type : ");      Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Type} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Car Model : ");     Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Model} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Car Rental_Rate: ");Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"${this.Rental_Rate} Per Day \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Car Status : ");    Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{((Car_Status == Status.Available) ? "    Available\n" : (Car_Status == Status.Rented) ? "   Rented\n" : (Car_Status == Status.Reserved) ? "    Reserved" : "   Unkown")}\n");
            Console.ForegroundColor = ConsoleColor.DarkRed;  Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
        }
        public void Display_Any_car_Status(int status)
        {
            StreamReader carFileR = new StreamReader(FileName);
            string lines;
            bool[] found = { false, false, false };

            while ((lines = carFileR.ReadLine()) != null)
            {
                if (lines.Length > 0)// this for ignoring the empty lines in the file
                {
                    string[] data = lines.Split(','); // The data seprate by comma split all and assign the data into the array
                    this.Car_name = data[0];
                    this.Car_ID = int.Parse(data[1]);
                    this.Type = data[2];
                    this.Model = data[3];
                    this.Car_Numbers = int.Parse(data[4]);
                    this.Rental_Rate = double.Parse(data[5]);

                    if (status == 1 && data[6] == "Rented")
                    {
                        Car_Status = Status.Rented;
                        show_Data(); found[0] = true;
                    }
                     if (status == 2 && data[6] == "Reserved")
                    {
                        Car_Status = Status.Reserved;
                        show_Data(); found[1] = true;
                    }

                    if (status == 3 && data[6] == "Available")
                    {
                        Car_Status = Status.Available;
                        show_Data(); found[2] = true;
                    }
                }
            }
            carFileR.Close();
            if (found[0] == false && status == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\tThere is no car that is Rented");
            }
            if (found[1] == false && status == 2)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("There is no car that is Reversed");
            }
            if (found[2] == false && status == 3)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("There is no car that is available");
            }

        }
         public void Edit_Car_Status(int Car_ID_Temp,int forRentORReser)
        {
// this function works to change the status of the car, for examle if the car is available and a customer rent or reverve ir
// this function will change the status of the  car to the mode of rentting or reserving
            using (StreamReader reader = new StreamReader(FileName))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    // if the line of car id not found write the data to the temp file
                    if (objectData.Length >= 7 && int.Parse(objectData[1]) != Car_ID_Temp)
                    {
                        writer.WriteLine(line);
                    }
                    else if (objectData.Length >= 7 && int.Parse(objectData[1]) == Car_ID_Temp)
                    {// else if the car id found update the data
                        this.Car_name = objectData[0];
                        this.Car_ID = int.Parse(objectData[1]);
                        this.Type = objectData[2];
                        this.Model = objectData[3];
                        this.Car_Numbers = int.Parse(objectData[4]);
                        this.Rental_Rate = double.Parse(objectData[5]);
                        if (forRentORReser == 2)
                            this.Car_Status = Status.Rented;
                           
                         if (forRentORReser == 4)
                            this.Car_Status = Status.Reserved;
                        
                         if (forRentORReser == 1)
                            this.Car_Status = Status.Available;
                        
                        if(forRentORReser == 0)
                            this.Car_Status = Status.Unkown;
                        
                        string te = $"{this.Car_name},{this.Car_ID},{this.Type},{this.Model},{this.Car_Numbers},{this.Rental_Rate},{this.Car_Status}";
                        writer.WriteLine(te);
                        
                    }
                }
            }
            // replace the original file with the update file
            File.Delete(FileName);
            File.Move("Temp file.txt", FileName);

           
        }
    }
}