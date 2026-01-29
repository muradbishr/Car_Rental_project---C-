using System;
using System.IO;
namespace Car_Rental
{
    public class Program
    {
        static public int UserChoice;
        static void Main(string[] args)
        {
            SystemView();
            Main_Menu();
            Console.ReadKey();
        }

        static public void SystemView()
        {
           

            Console.SetCursorPosition(1,1);    
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\n\t----------------------------------- System View -----------------------------------");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\t\tThis System essentially reflect the car rental system in the real life\n\n" +
                "\t\tbut there is a significant difference in how\n\n \t\tconditions and constraints are imposed to\n\n" +
                "\t\tmeet the needs of the owning company.\n\n \t\tAmong these constraints in this system are the following :  \n");
            Console.ForegroundColor = ConsoleColor.DarkGreen; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.WriteLine("\t\tCompany constraints are : ");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\t\t    - The company has specified number of departments, When adding any\n\t\t\temployee to this company" +
                "they must belong to\n\t\t\tone of these departments\n");
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\t\t    - All the cars owned by the company have a uniqu identification number that\n\t\t\t distinguishes" +
                "them from other cars.\n\t\t\t therefore, when adding a car, the system does not allow any duplication.\n" +
                "\t\t\t of these identification numbers\n\n");
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\t\t    - Any Customer who wishes to rent a car must have a bank account to\n" +
                "\t\t\tguarantee the payment process.thier bank account information (ATM card)\n\t\t\twill be requested" +
                " during the car rental procedure.\n\t\t\tAnd You can't rent a car if your account less than the rental coast.\n\n");
           
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\t\t   -This system ensures that You are not deprived of renting a car.therefore,\n\t\t\tif you do not have" +
                "a bank account ,you can use any of your relatives' accounts to\n\t\t\t avail yourself of the rental service.");
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");
            
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\t\t\tGuidelnes On How To Use The System : \n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\t\t  - To access the company's system for managing departments,employees,\n\t\t\t cars and " +
                "recording accident  and violations,\n\t\t\t please go to the managment part.\n");
            Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\t\t  - To make reservation,inquire,search,and erntting car\n" +
                "\t\t\tplease go to the Rental employee part.\n");
            Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n\t\t  - To create a bank account or opening and increase your\n\t\t\t bank account" +
                "please go to the client part.\n");
            Console.ForegroundColor = ConsoleColor.Blue; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\t\t\t\t!!!!! Note !!!!!\n\n" +
                "\n\t\t\t\n" +
                "\t\t\t- When rentting a car it store the current data of that day,\n\t\t\t   you just will specify the end date." +
                "\n\n\t\t\t- Make sure when input the data , becouse wrong date input will\n\t\t\t  generate wrong data stored in file.\n\n");
            Console.ForegroundColor = ConsoleColor.DarkGreen; Console.WriteLine("\n\t\t\t---------------------------------------------------------------\n");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n\n\t\t\tAs you know we will not view all the system information,\n\t\t\t" +
                "but we have view the main and important things.\n");


            Console.BackgroundColor = ConsoleColor.DarkGray; Console.ForegroundColor = ConsoleColor.Black; Console.Write("\nThis system have done by :");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" Ahmed ghaithan\n");

            Console.BackgroundColor = ConsoleColor.DarkGray; Console.ForegroundColor = ConsoleColor.Black; Console.Write("\nGmail :");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.Write(" Ghaithanahmed691@gmail.com\n");
            
            Console.BackgroundColor = ConsoleColor.DarkGray; Console.ForegroundColor = ConsoleColor.Black; Console.Write("\nTo Communicate :");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write(" 774209287\n");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n\n\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
        static public void Main_Menu()
        {

            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\n\n\n\t\t\t\t\t\t(1). MANAGMENT");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\t\t\t\t\t\t(2). RENTAL EMPLOYEE");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t\t\t\t\t(3). CLIENT");
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t\t\t\t(4). Exit");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow;  UserChoice = int.Parse(Console.ReadLine());
          
            Console.Clear();
            switch (UserChoice)
            {
                case 1: Managment_Menu();    break;
                case 2: Rental_Employee_section(); break;
                case 3: ClientMenue(); break;
                case 4: Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("Exit program...");Console.ResetColor(); Environment.Exit(0); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Main_Menu(); break;
            }
        }
        // ********************* start managment part *********************
        static void Managment_Menu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\n\t\t\t\t\t\t* MANAGMENT PART\n");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\t\t(1). Registing main System Data");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(2). Registing The Tranffic Offence");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t(3). Registing An Accident Data");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\t\t(4). Reset the System");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\t\t(5). Back");
            Console.CursorLeft=25;
            Console.ForegroundColor = ConsoleColor.Yellow;  UserChoice = int.Parse(Console.ReadLine());
          
            Console.Clear();
            switch(UserChoice)
            {
                case 1: Company_Menu(); break;
                case 2: Tranffic_Offence_menu(); break;
                case 3: Accident_Menue(); break;
                case 4:
                    Reset_System();
                    Console.WriteLine(""); break;
                case 5: Main_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Main_Menu(); break;

            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            Managment_Menu();
        }
        static void Reset_System()
        {
            string[] files = { "Tranffic file.txt", "Account File.txt", "Cars file.txt", "Client File.txt", "Company Data.txt",
                "Department File.txt","Employee file.txt","Rent file.txt",
                "Reservation file.txt","temp.txt","Tranffic file.txt","Old file.txt" };
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\t\t\t!!!!!!!!!! Warning !!!!!!!!!!");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\t\tThis process will delete all stored data about this system.");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\t\tDo you agree.");
            Console.ForegroundColor = ConsoleColor.Green; Console.Write("\n\t\t(1). YES");
            Console.ForegroundColor = ConsoleColor.Red; Console.Write("\t\t(2). NO");
            int age = int.Parse(Console.ReadLine());
            foreach (string file in files)
            {
                if (age == 1)
                {
                    //File.Replace("Old file.txt",);
                    using (FileStream fil = new FileStream(file, FileMode.Truncate, FileAccess.Write))
                    {
                        fil.SetLength(0);
                    }
                }
            }
        }
        static void Accident_Menue()
        {
            Accident_Class Accident = new Accident_Class();
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\n\n\t\t\t\t* Registing An Accident Data PART");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(1). Registting a Accident ");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\t\t(2). Display all Accidents");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\t\t(3). Search for Accident ");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\n\t\t(4). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow;     UserChoice = int.Parse(Console.ReadLine());
       
            Console.Clear();
            switch (UserChoice)
            {
                case 1: Accident.Regstting_data(); break;
                case 2: Accident.Display_Details(); break;
                case 3:Accident.Search_For(); break;
                case 4: Managment_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;  Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Managment_Menu(); break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue..."); 
            Console.ReadKey();
            Console.Clear();
            Accident_Menue();

        }
         static public void Tranffic_Offence_menu() 
        {
           Tranffic_offence Traffic = new Tranffic_offence();
            Console.ForegroundColor = ConsoleColor.White;  Console.WriteLine("\n\n\n\t\t\t\t* Registing The Tranffic Offence PART");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\t(1). Registting a Tranffic offence ");
            Console.ForegroundColor = ConsoleColor.Green;  Console.WriteLine("\n\t\t(2). Display all Tranffic offence");
            Console.ForegroundColor = ConsoleColor.Cyan;   Console.WriteLine("\n\t\t(3). Search for Tranffic offence");
            Console.ForegroundColor = ConsoleColor.Red;    Console.WriteLine("\n\t\t(4). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow; UserChoice = int.Parse(Console.ReadLine());
           

            switch (UserChoice)
            {
                case 1: Traffic.Regstting_data(); break;
                case 2: Traffic.Display_Details(); break;
                case 3: Traffic.Search_For(); break;
                case 4: Managment_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;  Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Managment_Menu(); break;
            }

            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
            Tranffic_Offence_menu();
        }

        // ********************* end managment part *********************

        // ********************* start company part *********************
        static public void Company_Menu()
        {
          
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\n\t\t\t\t\t* Registing Main System Data PART\n");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(1). About Cars");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(2). About Employees");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\t\t(3). About Departments");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t(4). About Copmamy");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\t\t(5). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow; UserChoice = int.Parse(Console.ReadLine());
            Console.Clear();
            switch (UserChoice)
            {
                case 1: Cars_Menue(); break;
                case 2: EmployeeMenue(); break;
                case 3: Departments_Menue(); break;
                case 4: CompanyMainMenu(); break;
                case 5:Managment_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;  Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Company_Menu(); break;
            }
        }
       static  public void Cars_Menue()
        {
            int UserChoice = 0;
            Car car = new Car();
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\n\t\t\t\t* About Cars PART");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\t\t(1). Add a Car");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(2). Display All Cars");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t(3). Search a Car");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\t\t(4). Edit a Car information");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(5). Delet a Car");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\t\t(6). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow; UserChoice = int.Parse(Console.ReadLine());
            Console.Clear();
            switch (UserChoice)
            {
                case 1:
                    Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t ADDING CAR PART ");
                    car.Regstting_data(); car.AddToFile(); break; // input the car data and then store the data in the file
                case 2: car.Display_Details(); break;
                case 3:
                    //   Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t SEARCHING CAR PART ");
                    //   Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Car ID : ");
                    //   Console.ForegroundColor = ConsoleColor.Yellow;
                    //int temp = int.Parse(Console.ReadLine());
                    car.Search_For();
                    break;
                case 4: car.Edit_Car_Info(); break;
                case 5: car.Delete_Car(); break;
                case 6: Company_Menu(); break;// calling static finction from another class
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Cars_Menue(); break;

            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            Cars_Menue();
        }
        static public void EmployeeMenue()
        {
            Employee_Class employee_Class = new Employee_Class();
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t* About Employees PART");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\t\t(1). Add an Employee");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\t\t(2). Display all Employees");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t(3). Search an Employee");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(4). Edit an Employee Data");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\t\t(5). Delete an Employee");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\t\t(6). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow;  int choice = int.Parse(Console.ReadLine());
          
            Console.Clear();
            switch (choice)
            {
                case 1:
                    employee_Class.Regstting_data();
                    employee_Class.WriteToFile(); break;

                case 2: employee_Class.Display_Details(); break;

                case 3: employee_Class.Search_For(); break;

                case 4: employee_Class.Edit_Data(); break;

                case 5: employee_Class.Deleete_employee(); break;
                case 6: Company_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan;  Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    EmployeeMenue(); break;
            }
            EmployeeMenue();
        }
        static public void Departments_Menue()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\n\t\t\t\t* About Departments PART");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\t\t(1). Add a Department");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\t\t(2). Display Departmets");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(3). Display Employee in Specific Department");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\t\t(4). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow; var choice = int.Parse(Console.ReadLine());
           
            Console.Clear();
            Department_class depart = new Department_class();
            switch (choice)
            {
                case 1:
                    depart.Regstting_data();
                    depart.WriteToFile(); break;
                case 2:
                    depart.Display_Details(); break;
                case 3:
                    depart.Search_For(); break;
                case 4: Company_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;  Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Company_Menu(); break;
            }
            Departments_Menue();
        }
        static public void CompanyMainMenu()
        {

            Company_class j = new Company_class();
            bool found = false;
            string passWord;
            do
            {
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Company passWord : ");
                passWord = Console.ReadLine();
                if ((j.checkFile() && j.checkPassword(passWord)) || (!(j.checkFile() == false) && passWord == "00000"))
                {
                    found = true;
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\n\n\t\t\t* About Copmamy");
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\t(1). Display Company Data");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\t\t(2). Edit Company Data");
                    Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\t\t(3). Show Company Balance ");
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t(4). Back");
                    Console.CursorLeft = 25;
                    Console.ForegroundColor = ConsoleColor.Yellow; int choice = int.Parse(Console.ReadLine());

                    Console.Clear();
                    switch (choice)
                    {
                        case 1:
                            j.ReadingData();
                            j.Show_company_data(); break;
                        case 2:
                            j.Edit_Copmany_Info();
                            j.WriteToFile(); break;
                        case 3: j.displayBalance(); break;
                        case 4: Company_Menu(); break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t- Invalid choice , Try agin\n");
                            break;
                    }
                   
                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t- Password does not match if password not set yet enter the defalut password 00000.\n\n\t" +
                       "\t Try agin or press 0 to exit\n");
                }
            } while (found == false && passWord !="0");

            if(passWord == "0")
            {
                Console.Clear();
                Company_Menu();
            }
            
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
            CompanyMainMenu();
        }

        // ********************* end company part *********************
        // ********************* start Rental Employee part *********************
        static void Rental_Employee_section()
        {
            var car = new Car();
            var tenter_ = new Renter_class();
            var reservation_ = new Reservation_class();
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\n\n\t\t\t\t\t* RENTAL EMPLOYEE PART");

            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(1). Display Cars List");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\t\t(2). Seach Car Status");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\t\t(3). Rent a Car");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(4). Reservation a Car");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\t\t(5). Canceling Reservation");
            Console.ForegroundColor = ConsoleColor.Gray;  Console.WriteLine("\n\n\t\t(6). Display Specsifc Car Statue");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\n\t\t(7). Search for Specsifc Car Renter");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(8). Regist Return data");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(9).Display previus rentting data");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\n\t\t(0). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow;   UserChoice = int.Parse(Console.ReadLine());
         
            Console.Clear();
            switch(UserChoice)
            {
                case 1: car.Display_Details(); break;
                case 2:Search_For_Car_Status();break; // display the car status
                case 3: tenter_.Renting_Data(2, "Rent file.txt"); break; // 2 fro car status
                case 4: reservation_.Renting_Data(4, "Reservation file.txt"); break;
                case 5: reservation_.Cancel_Reservation(); break;
                case 6: DisplayStatusType(); break;
                case 7:
                    tenter_.Search_For_Renter(); break;
                case 8: Return_Data_Menue(); break;
                case 9: tenter_.display_previus_data(); break;
                case 0:
                case 10: Main_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Rental_Employee_section(); break;
            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\t\tPress amy key to continue...");
            Console.ReadKey();
            Console.Clear();
            Rental_Employee_section();
        }
        static void DisplayStatusType()
        {
            Car car = new Car();
            Console.ForegroundColor = ConsoleColor.Gray;  Console.WriteLine("\n\n\n\t\t\t\t* Display Specsifc Car Statue PART");
            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\t(1). Rented Cars");
            Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine("\n\n\t\t(2). Reserved Cars");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine("\n\n\t\t(3). Available Cars");
            Console.ForegroundColor = ConsoleColor.Red;   Console.WriteLine("\n\n\t\t(4). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow;   UserChoice = int.Parse(Console.ReadLine());
            Console.Clear();
            if (UserChoice != 4)
            { // if the user chose any status display it
                car.Display_Any_car_Status(UserChoice);
            }
            else if (UserChoice == 4) {
                Rental_Employee_section();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                DisplayStatusType();
            }

            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            DisplayStatusType();
        }
        static public void Search_For_Car_Status() {
            Car car = new Car();
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\t\tEnter the Car ID:");
            Console.ForegroundColor = ConsoleColor.Yellow; int temp = int.Parse(Console.ReadLine());
            int state = car.Test_Car_Status(temp);
           string messag = (state == 2) ? "Rented" : (state == 4)? "Reserved" : (state == 1)? "Available" : "Unkown";

            Console.ForegroundColor = ConsoleColor.Cyan;  Console.WriteLine("\n\n\t\tCar status is ");
            Console.ForegroundColor = ConsoleColor.Yellow;Console.WriteLine($"{messag}");
        }
        // ********************* End Rental Employee part *********************

        // ********************* Start client part *********************
        static public void ClientMenue()
        {
            Client_Account client_Account = new Client_Account();
             Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* CLIENT PART\n");
            Console.ForegroundColor = ConsoleColor.Cyan;   Console.WriteLine("\n\n\n\t\t\t(1). Login My Account");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\t\t(2). Create New Account");
            Console.ForegroundColor = ConsoleColor.Red;    Console.WriteLine("\n\t\t\t(3). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow; UserChoice = int.Parse(Console.ReadLine());

            switch (UserChoice)
            {
                case 1: client_Account.login(); break;
                case 2:
                    client_Account.Create_account(); break;
                case 3: Main_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    ClientMenue(); break;
            }
        }
        
        // ********************* End client part *********************
        static public void Return_Data_Menue()
        {
            Car car = new Car();
            Returned_Car_class retur = new Returned_Car_class();
            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\n\n\t\t\t\t* Return Car Part");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\n\t\t(1). Display Rented Cars");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\t\t(2). Returning a car");
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\t\t(3). Back");
            Console.CursorLeft = 25;
            Console.ForegroundColor = ConsoleColor.Yellow;   UserChoice = int.Parse(Console.ReadLine());
         
            Console.Clear();

            switch (UserChoice)
            {
                case 1: car.Display_Any_car_Status(1); break;
                case 2: retur.Returning_Car(); break;
                case 3: Main_Menu(); break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    Return_Data_Menue(); break;

            }
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            Return_Data_Menue();
        }
        // ********************* End client part *********************
    }
}
