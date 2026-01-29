using System;
using System.Collections.Generic;
using System.IO;



namespace Car_Rental
{
    public class Department_class :  Main_Interface
    {
        private int Department_number;
        private string Department_name;
        private int numberOF_Emoloyees;
        public Employee_Class Employees; // the department has emplyees
        private string All_data;

       
        //Add_Department
        public void Regstting_data() 
        {
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t ADDING DEPARTMENT PART ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Department Name : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Department_name = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the department number : ");
            Console.ForegroundColor = ConsoleColor.Yellow; Department_number = int.Parse(Console.ReadLine());
            numberOF_Emoloyees = 0;// it's zero employe becouse the department is new
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t\t\t\tDepartment Added Successfully.");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        public void WriteToFile()
        {
            All_data = $"{Department_name},{Department_number},{numberOF_Emoloyees}";

            if (!File.Exists("Department File.txt"))// create the file if it's not exist
            {
                try
                { 
                    using (FileStream fs = File.Create("Department File.txt")) { }
                }
                catch
                {
                    Console.WriteLine("Faild to Create File");
                }
            }

            if (File.Exists("Department File.txt"))
            {
                using (StreamWriter DepartFile = File.AppendText("Department File.txt"))// open the file in append mode
                {
                    DepartFile.WriteLine(All_data);// writting the data in the file
                    DepartFile.Close();
                }
            }

        }
        public void Display_Details()
        {
            StreamReader depart = new StreamReader("Department File.txt");
            string lines;
            while ((lines = depart.ReadLine()) != null)
            {
                if (lines.Length > 0)
                {
                    string[] departmentData = lines.Split(',');
                    this.Department_name = departmentData[0];
                    this.Department_number = int.Parse(departmentData[1]);
                    this.numberOF_Emoloyees = int.Parse(departmentData[2]);
                    show_Data();
                }
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
        public void increaseNumberOfEmployee(string depNum)
        {
            // this function only works when the admin add an employee to depcific department
            // the function check the department number then increase the number of employee 
            // each time the admin add an employee to that department

            if (!File.Exists("Department File.txt"))// create the file if it's not exist
            {
                try
                {
                    using (FileStream fs = File.Create("Department File.txt")) { }
                }
                catch
                {
                    Console.WriteLine("Faild to Create File");
                }
            }
            using (StreamReader reader = new StreamReader("Department File.txt"))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    // if the line of car id not found write the data to the temp file
                    if (objectData.Length >= 3 && objectData[1] != depNum)
                    {
                        writer.WriteLine(line);
                    }
                    else if (objectData.Length >= 3 && objectData[1] == depNum)
                    {
                        int incr = int.Parse(objectData[2]);
                        incr += 1;
                        string all = $"{objectData[0]},{objectData[1]},{incr}";
                        writer.WriteLine(all);
                    }
                }
            }

                // replace the original file with the update file
                File.Delete("Department File.txt");
                File.Move("Temp file.txt", "Department File.txt");
            }
        public void Search_For() 
        {
            int temp;
            bool found = false;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t SEARCHING EMPLOYEE IN DEPARTMENT PART ");

            string[] lines = File.ReadAllLines("Employee file.txt");
            do
            {
                
                // dictionary to store departmet number and employees
                Dictionary<int, List<string>> departments = new Dictionary<int, List<string>>();

                foreach (var item in lines)
                {
                    string[] value = item.Split(',');

                    int departmetNumber = int.Parse(value[5].Trim());// the departmet number in the index 5
                    string EmployeeName = value[0].Trim() + " " + value[1].Trim();

                    // if the department number exist in the dictionary, add the employee to the corsponding list
                    if (departments.ContainsKey(departmetNumber))
                    {
                        departments[departmetNumber].Add(EmployeeName);

                    }
                    // else create another list and add the employee to it
                    else
                    {
                        departments[departmetNumber] = new List<string> { EmployeeName };
                    }

                }

                Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\n\n\t\t\t\t\tEnter the departmet number : ");
                Console.CursorLeft = 20;
                Console.ForegroundColor = ConsoleColor.Yellow;  temp = int.Parse(Console.ReadLine());

                // chick if the departmet exist in the dictionary
                if (departments.ContainsKey(temp))
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t SEARCHING EMPLOYEE IN DEPARTMENT PART ");
                    List<string> employeesf = departments[temp];
                    int employeeCount = employeesf.Count;
                    found = true;
                    // display the resulet
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine($"\n\n\t    Employees in the departmet {temp} :");
                    int i = 1;
                    foreach (var employee in employeesf)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine($"\n\t\t({i}). {employee}");
                        i++;
                    }
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"\n\t\tTotal Employees : {employeesf.Count}");

                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tThere is no employee in this departmet.");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\t\t\tPress any key to continue...");
                    Console.ReadKey();
                    found = true;
                }
            } while (found == false && temp!=0);
            Console.Clear();
        }
        public void show_Data()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Department Name : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Department_name} \n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Department Number :"); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {this.Department_number}\n ");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n----------->");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($" Number of employee : "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.numberOF_Emoloyees} \n");
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********************\n");
        }
   
    }
}
