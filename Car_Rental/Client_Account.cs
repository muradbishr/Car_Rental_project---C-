using System;
using System.IO;

namespace Car_Rental
{
    public class Client_Account
    {
        protected string FullName;
        private string passWord;
        private long ATM_card;
        protected long SSN;
        protected double Balance;
        private const string fileName = "Account File.txt";
        private Car CarCoposite;

        public Client_Account()
        {
            CarCoposite = new Car();
        }
        public long ATM
        {
            get { return ATM_card; }
             set   { 
                if(value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                       $"{nameof(ATM_card)} must be positive number.");
                }
                ATM_card = value;
            }
        }
        public long SSNPro
        {
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                       $"{nameof(SSNPro)} must be positive number.");
                }
                SSN = value;
            }
            get { return this.SSN; }
        }

        public double BalanncePro
        {
            get { return Balance; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value,
                       $"{nameof(BalanncePro)} must be positive number.");
                }
                Balance = value;
            }
        }
        public void Create_account()
        {
            try
            {

                Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* CREATE ACCOUNT PART ");
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter Your full name : ");
                Console.ForegroundColor = ConsoleColor.Yellow; FullName = Console.ReadLine();

again1:                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter Your SSN : ");
                Console.ForegroundColor = ConsoleColor.Yellow; SSNPro = long.Parse(Console.ReadLine());

                if (!check_ssn(SSN))
                { // check if the ssn is used by another person

 again2:             Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter Your ATM card : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; ATM = long.Parse(Console.ReadLine());

                    if (!Check_ATM_card(ATM))
                    {// check if the ssn is used by another account

                        Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter Your Bank account balance : ");
                        Console.ForegroundColor = ConsoleColor.Yellow; BalanncePro = double.Parse( Console.ReadLine());

                        Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tCreate Your PassWord : ");
                        Console.ForegroundColor = ConsoleColor.Yellow; passWord = Console.ReadLine();

                        addToFile();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\t\tThis ATM is curently Used... !");
                        goto again2;

                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\t\t\tThis ATM is curently Used... !");
                    goto again1;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
            MyMenue();
        }
        public bool check_Password(string tempPassword)
        {
            if (File.Exists(fileName))
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 5 && data[4] == tempPassword)
                        {// if the password match return true alse return false
                            this.FullName = data[0];
                            this.SSN = long.Parse(data[1]);
                            this.Balance = double.Parse(data[3]);
                            this.ATM = long.Parse(data[2]);
                            this.passWord = data[4];
                            return true;
                        }
                    }
                }
            }
            return false;

        }
        public bool check_ssn(long tempssn)
        {
            if (File.Exists(fileName))
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 5 && long.Parse(data[1]) == tempssn)
                        {// if the ATM card match return true alse return false
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        public double GetBalance(long ssn)
        {
            double balanceReturned = 0;
            if (File.Exists(fileName))
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 5 && long.Parse(data[1]) == ssn)
                        {// if the ATM card match return true alse return false
                            balanceReturned = double.Parse(data[3]);
                            return balanceReturned;
                           
                        }
                    }
                }
            }
            return balanceReturned;
        }
        public string GetName(long ssn)
        {
            string balanceReturned = "";
            if (File.Exists(fileName))
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 5 && long.Parse(data[1]) == ssn)
                        {// if the ATM card match return true alse return false
                            balanceReturned = data[0];
                            break;
                        }
                    }
                }
            }
            return balanceReturned;
        }
        public bool Check_ATM_card(long tempATM)
        {

            if (File.Exists(fileName))
            {
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 5 && long.Parse(data[2]) == tempATM  )
                        {// if the ATM card match return true alse return false
                            return true;
                        }
                    }
                }
            }

            return false;
        }
        public void addToFile()
        {
            string te = $"{this.FullName},{this.SSNPro},{this.ATM},{this.Balance},{this.passWord}";

            if (!File.Exists(fileName))// create the file if it's not exist
            {
                try
                {
                    
                    using (FileStream fs = File.Create(fileName)) { }
                }
                catch
                {
                    Console.WriteLine("Faild to Create File");
                }
            }

            if (File.Exists(fileName))
            {
                using (StreamWriter ff = File.AppendText(fileName))// open the file in append mode
                {
                    ff.WriteLine(te);// writting the data in the file
                    ff.Close();
                }
            }
        }
        public void login()
        {
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t* LOGIN PART ");

            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter Your PassWord : ");
           
            string temp;
            bool found = false;
            do
            {
                Console.ForegroundColor = ConsoleColor.Yellow; temp = Console.ReadLine();
                Console.CursorLeft = 18;
                if (check_Password(temp))
                {
                    found = true;
                    MyMenue();

                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Wrong passWord , Try agin or press 0 to exit\n");
                }
            } while (temp != "0" && found == false);

            Console.ResetColor();
            Program.Main_Menu();

        }
        public void TakingBalance(long ssn, double decrese)
        {
            using (StreamReader reader = new StreamReader(fileName))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    // if the line of car id not found write the data to the temp file
                    if (objectData.Length >= 5 && long.Parse(objectData[1]) != ssn)
                    {
                        writer.WriteLine(line);
                    }
                    else if (objectData.Length >= 5 && long.Parse(objectData[1]) == ssn)
                    {// else if the car id found update the data

                        this.Balance = double.Parse(objectData[3]) - decrese;
                        string All = $"{objectData[0]},{objectData[1]},{objectData[2]},{Balance},{objectData[4]}";
                        writer.WriteLine(All);
                    }
                }
            }
            // replace the original file with the update file
            File.Delete(fileName);
            File.Move("Temp file.txt", fileName);
        }
        public void AddingBalamce(long ssn,double tempBalance)
        {
            using (StreamReader reader = new StreamReader(fileName))
            using (StreamWriter writer = new StreamWriter("Temp file.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] objectData = line.Split(',');
                    // if the line of car id not found write the data to the temp file
                    if (objectData.Length >= 5 && long.Parse(objectData[1]) != ssn)
                    {
                        writer.WriteLine(line);
                    }
                     if (objectData.Length >= 5 && long.Parse(objectData[1]) == ssn)
                    {// else if the car id found update the data
                        
                        this.Balance = double.Parse(objectData[3]) + tempBalance;
                        string All = $"{objectData[0]},{objectData[1]},{objectData[2]},{this.Balance},{objectData[4]}";
                        writer.WriteLine(All);
                        break;
                    }
                }
            }
            // replace the original file with the update file
            File.Delete(fileName);
            File.Move("Temp file.txt", fileName);
        }
        public void MyMenue()
        {
            Console.WriteLine($"Hello {FullName}");
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t* MY Account PART");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\n\t\t(1). Show Cars List");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\n\t\t(2). Asking for Car");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine("\n\n\t\t(3).Adding Balance to my Bank Account");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\n\t\t(4). Show My Account Information");
            Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\t\t(5). Logout");
            Console.ForegroundColor = ConsoleColor.Yellow;
            int UserChoice = int.Parse(Console.ReadLine());
            switch(UserChoice)
            {
                case 1:
                    CarCoposite.Display_Details(); break;
                case 2:
                    Program.Search_For_Car_Status(); break;
                case 3:
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\n\t\tEnter Your ATM : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; long tempATM = long.Parse(Console.ReadLine());
                    if (tempATM == ATM)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine("\n\t\tPlease, Write the amount of money added to Your account");
                        Console.ForegroundColor = ConsoleColor.Yellow; double tempBalance = double.Parse(Console.ReadLine());
                        AddingBalamce(SSNPro, tempBalance);
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\tDoes not match , try again latter\n");
                    }
                            break;// we have token the ssn when we sinin to the account
                case 4:
                   
                    DisplayMyAccountInformation(); break;
                case 5:
                    string temp;
                    
                        Console.WriteLine("Enter Your passWord");
                         temp = Console.ReadLine();
                        if (check_Password(temp))
                        {
                            Console.WriteLine("Loging out...");
                            Program.Main_Menu();
                        }
                       
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t\t\t- Invalid choice , Try agin\n");
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    MyMenue(); break;
            }
            
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\t\t\t\t Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            MyMenue(); 

        }
        public void DisplayMyAccountInformation()
        {
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split(',');
                    if (data.Length >= 5 && long.Parse(data[2]) == SSNPro)
                    {// if the ATM card match return true alse return false
                        this.FullName = data[0];
                        this.SSNPro = long.Parse(data[1]);
                        this.ATM = long.Parse(data[2]);
                        this.BalanncePro = double.Parse(data[3]);
                    }
                }
            }

            Console.WriteLine($"My Name : {FullName}");
            Console.WriteLine($"My SSN : {SSNPro}");
            Console.WriteLine($"My ATM card : {ATM}");
            Console.WriteLine($"My balance {BalanncePro}");
        }
    }
}
