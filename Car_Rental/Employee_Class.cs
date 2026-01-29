using System;
using System.IO;

namespace Car_Rental
{
    public class Employee_Class : Main_Interface
    {
        private string Department_number;// type string for expectting number or string data
        private double Emoloyee_salary;
        static private string File_name = "Employee file.txt";
        protected string All_Data;
        //private  int Employee_count;
        private  int SSN;
        private int phone_number;
        public string first_name { get; set; }
        public string last_name { get; set; }
        public int SSNProper
        {
            get { return SSN; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                            $"{nameof(SSNProper)} must be positive number."); ;
                }
                SSN = value;
            }

        }

       
        protected int phone_numberProper
        {
            get { return phone_number; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                            $"{nameof(phone_numberProper)} must be positive number."); ;
                }
                phone_number = value;
            }
        }
        public void Regstting_data()
        {
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t ADDING EMPLOYEE PART ");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.Write("\n\n\n\t\tEnter The Employee First name : ");
            Console.ForegroundColor = ConsoleColor.Yellow; first_name = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter The Employee Last name : ");
            Console.ForegroundColor = ConsoleColor.Yellow; last_name = Console.ReadLine();
A:          Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Employee SSN : ");
            Console.ForegroundColor = ConsoleColor.Yellow; SSNProper = int.Parse(Console.ReadLine());
            if(checkSSn(SSNProper))
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tThis SSN is used, try agin.");
                goto A;
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the employee Phone Number : ");
            Console.ForegroundColor = ConsoleColor.Yellow; phone_numberProper = int.Parse(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the employee salary : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Emoloyee_salary = double.Parse(Console.ReadLine());
B:          Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Employee Department Number : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Department_number = Console.ReadLine();
            if (!checkDepart(Department_number))
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.Write($"\n\t\tSory, There is no department number {Department_number}");
                goto B;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t\t\t\tEmployee Added Successfully.");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
                Department_class n = new Department_class();
                n.increaseNumberOfEmployee(Department_number);
            }
           

            
           
        }
        public bool checkSSn(int snn)
        {
            bool found = false;
            StreamReader carFileR = new StreamReader("Employee file.txt");
            string lines;

            while ((lines = carFileR.ReadLine()) != null)
            {
                string[] data = lines.Split(','); // The data seprate by comma split all and assign the data into the array
                if (data.Length >= 6 && int.Parse(data[2]) == snn)
                {
                    found = true;
                    break;
                }
            }
            carFileR.Close();
            return found;
        }
        public bool checkDepart(string dep) {
            bool found = false;
            StreamReader depFileR = new StreamReader("Department File.txt");
            string lines;

            while ((lines = depFileR.ReadLine()) != null)
            {
                string[] data = lines.Split(','); // The data seprate by comma split all and assign the data into the array
                if (data.Length >= 3 && data[1] == dep)
                {
                    found = true;
                    break;
                }
            }
            depFileR.Close();
            return found;
        }
     
        public void WriteToFile()
        {
            All_Data = $"{this.first_name},{this.last_name},{this.SSNProper},{this.phone_numberProper},{this.Emoloyee_salary},{this.Department_number}";
                                        
            if (!File.Exists("Employee file.txt"))// create the file if it's not exist
            {
                try
                {
                    using (FileStream fs = File.Create("Employee file.txt")) { }
                }
                catch
                {
                    Console.WriteLine("Faild to Create File");
                }
            }
            if (File.Exists("Employee file.txt"))
            {
                using (StreamWriter employee = File.AppendText("Employee file.txt"))
                {
                    employee.WriteLine(All_Data);
                    employee.Close();
                }
            }

        }

       
        public  void Search_For()
        {
            string temp;
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t SEARCHING EMPLOYEE PART ");
        A: Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnetr the Employee SSN : ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            temp = Console.ReadLine();
            using (StreamReader Reader = new StreamReader("Employee file.txt"))
            {
                string line;
                while((line = Reader.ReadLine()) != null) 
                {
                    string[] Data = line.Split(',');
                    if (Data.Length >= 6 && Data[2] == temp)
                    {

                        this.first_name = Data[0];
                        this.last_name = Data[1];
                        this.SSNProper = int.Parse(Data[2]);
                        this.phone_numberProper = int.Parse(Data[3]);
                        this.Emoloyee_salary = double.Parse(Data[4]);
                        this.Department_number = Data[5];
                        found = true;
                        this.show_Data();
                        break;
                    }
                }
            }
            if (found == false && int.Parse(temp) != 0)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\t\tEmployee Not found,Try agin or enter 0 to exit");
                goto A;
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();

        }
        public void Deleete_employee() 
        {
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t DELETING EMPLOYEE PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnetr the Employee SSN : ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            string TempEmployeeSSN = Console.ReadLine();

            using (StreamReader reader = new StreamReader("Employee file.txt"))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    if (objectData.Length >= 6 && objectData[2] != TempEmployeeSSN)
                    {
                        writer.WriteLine(line);
                    }
                     else if (objectData.Length >= 6 && objectData[2] == TempEmployeeSSN)
                    {
                        found = true;
                    }
                }
            }
            // replace the original file with the update file
            File.Delete("Employee file.txt");
            File.Move("Temp file.txt", "Employee file.txt");

            string message = (found == true) ? "Employee deleted successfully" : "Employee not found";
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t\t\t"+message);

        }
        public  void Display_Details()
        {
            StreamReader EmploeeFileR = new StreamReader("Employee file.txt");
            string Lines;
            int count = 0;
            while((Lines= EmploeeFileR.ReadLine()) != null) 
            {
                if(Lines.Length > 0)// this for ignoring the empty lines in the file
                {
                    string[] Data = Lines.Split(',');
                    this.first_name = Data[0];
                    this.last_name = Data[1];
                    this.SSNProper = int.Parse(Data[2]);
                    this.phone_numberProper = int.Parse(Data[3]);
                    this.Emoloyee_salary = double.Parse(Data[4]);
                    this.Department_number = Data[5];
                    this.show_Data();
                    count++;
                }
                
            }
            if (count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.Write("\n\t\t\t\t No Employee found...\n");
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            Program.EmployeeMenue();
        }
        public void Edit_Data()
        {
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t EDITTING EMPLOYEE PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnetr the Employee SSN : ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            string ssnTemp = Console.ReadLine();

            using(StreamReader reader =  new StreamReader("Employee file.txt")) 
            using(StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while((line = reader.ReadLine()) != null)
                {
                    string[] Data = line.Split(',');
                    if(Data.Length >= 6 && Data[2] != ssnTemp) 
                    {
                        writer.WriteLine(line) ;
                    }
                     if(Data.Length>=6 && Data[2] == ssnTemp)
                    {
                        found = true;
                        this.Regstting_data();
                        writer.WriteLine(All_Data);
                    }
                }
            }
            // replace the original file with the update file
            File.Delete("Employee file.txt");
            File.Move("Temp file.txt", "Employee file.txt");

            if(found == false)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tEmployee Not found,Try agin or enter 0 to exit\n");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        public void show_Data()
        {


            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" First Name\t\t| "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.first_name} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Last Name\t\t| "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {this.last_name}\n ");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Employee SSN\t| "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.SSNProper} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Phone Number\t| "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.phone_numberProper} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Employee Salary\t| "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Emoloyee_salary} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Department Number\t| "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Department_number} \n");

            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");

            //Company_class.EmployeeMenue();
        }
    }
}
