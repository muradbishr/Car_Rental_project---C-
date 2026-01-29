using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace Car_Rental
{
    public class Company_class
    {
        private string passWord;
        private string Copmpany_Name;
        private string Copmany_managerf, Copmany_managerL;
   
        private int Copmany_Phone;
        private string Company_website;
        private string All_Data;
        private double CompanyBalance;
        private string fileName = "Company Data.txt";
        //constructor given default values for the company data
        public void CompanyDataSefsultSet()
        {
            this.passWord = "00000";
            this.Copmpany_Name = "Cars Rentting Company";
            this.Copmany_managerf = "Unkown";
            this.Copmany_managerL = "Unkown";
            this.Copmany_Phone = 00000;
            this.Company_website = "WWW.@GhaiCar.Com";
            Show_company_data();
        }

      //*********************************************************************
        public void Edit_Copmany_Info() 
        {
            int num = 0;
            Console.ForegroundColor = ConsoleColor.White; Console.WriteLine("\n\n\n\t\t\t\t\t COMPANY PART ");
            bool found = false;
            do
            {
          
                Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\n\n\t\tEnter the Company passWord : ");
                passWord = Console.ReadLine();
                if ((checkFile() && checkPassword(passWord)) || (!(checkFile() == false) && passWord == "00000"))
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Company Name : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Copmpany_Name = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Company Manager's first name : ");
                    Console.ForegroundColor = ConsoleColor.Yellow; Copmany_managerf = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Company Manager's first name:");
                    Console.ForegroundColor = ConsoleColor.Yellow; Copmany_managerL = Console.ReadLine();
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Compsny Phone Number :");
                    Console.ForegroundColor = ConsoleColor.Yellow; Copmany_Phone = int.Parse(Console.ReadLine());
                    Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\tEnter the Company Web Site");
                    Console.ForegroundColor = ConsoleColor.Yellow; Company_website = Console.ReadLine();
                    found = true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\n\n\t\t- Password does not match ,Try agin");
                    num++;
                }
            } while (found == false && num !=3);
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write("\n\t\t\tPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }
        public bool checkPassword(string pass)
        {
            bool found = false;
            StreamReader Com = new StreamReader(fileName);
            string lines;

            while ((lines = Com.ReadLine()) != null)
            {
                string[] data = lines.Split(','); // The data seprate by comma split all and assign the data into the array
                if (data.Length >= 6 && data[0] == pass)
                {
                    found = true;
                    break;
                }
            }
            Com.Close();
            return found;
        }
        public void WriteToFile()
        {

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
                All_Data = $"{passWord},{this.Copmpany_Name},{this.Copmany_managerf}" +
                    $",{this.Copmany_managerL},{Copmany_Phone},{Company_website},{CompanyBalance}";
                File.Delete(fileName);// delet old data the update the data
                using (StreamWriter ff = File.AppendText(fileName))// open the file in append mode
                {
                    ff.WriteLine(All_Data);// writting the data in the file
                    ff.Close();
                }
            } 
           
     
        }
        
        public bool checkFile()
        {
// this function check if the password is empty or has data stored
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
            bool found = false;
            StreamReader Com = new StreamReader(fileName);
            string lines;

            while ((lines = Com.ReadLine()) != null)
            {
                string[] data = lines.Split(',');
                if (data.Length >0)
                {
                    found = true;
                    break;
                }
            }
            Com.Close();
            return found;

        }
        public void ReadingData()
        {// reading the company data
            if (!File.Exists(fileName))// create the file if it's not exist
            {
                StreamReader DepartFile = new StreamReader(fileName);
            }
            StreamReader CompData = new StreamReader(fileName);
           
           
            string lines;
            bool found = false;
            while ((lines = CompData.ReadLine()) != null)
            {// reading the data of the company from the file
                if (lines.Length > 0)
                {// this for ignoring the empty lines in the file
                    string[] data = lines.Split(',');
                    this.passWord = data[0];
                    this.Copmpany_Name = data[1];
                    this.Copmany_managerf = data[2];
                    this.Copmany_managerL = data[3];
                    this.Copmany_Phone = int.Parse(data[4]);
                    this.Company_website = data[5];
                    this.CompanyBalance = double.Parse(data[6]);
                    if(passWord !="0")
                    found = true;
                }
            }
            if (found == false)
            {
                Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine("\n\t\t\t\t\tNo data foound....");

                CompanyDataSefsultSet();
            }
        }
       
        public void displayBalance()
        {
            ReadingData();
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t|-------------------------------------------|");

            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\n\n\t\t\tCompany Balance id = ");
            Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" ${CompanyBalance}\n");

            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n\t\t|-------------------------------------------|\n");
        }

        public void Show_company_data()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\t Company Name :     "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Copmpany_Name}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tCompany Manager :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Copmany_managerf} {Copmany_managerL}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tCompany Phone :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($" {this.Copmany_Phone}\n");


            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tCompanay Website: "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.Company_website}\n");

            Console.ForegroundColor = ConsoleColor.Gray; Console.Write("\n-----------> ");
            Console.ForegroundColor = ConsoleColor.Cyan; Console.Write($"\tCompany Balance :   "); Console.ForegroundColor = ConsoleColor.Yellow; Console.Write($"{this.CompanyBalance} \n");

            Console.ForegroundColor = ConsoleColor.DarkRed; Console.Write("\n********** ^^^^ *************"); Console.ForegroundColor = ConsoleColor.White; Console.Write("********** ^^^^ **********\n");
           
        }

        //***************************** Company Account Part ******************
        public void SetAccount(double account)
        {
            if (!File.Exists(fileName))// create the file if it's not exist
            {
                StreamReader DepartFile = new StreamReader(fileName);
            }
            else
            {
                double pro = 0;
                using (StreamReader reader = new StreamReader(fileName))
                using (StreamWriter writer = new StreamWriter("Temp file.txt"))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] objectData = line.Split(',');
                        // if the line of car id not found write the data to the temp file
                        if (objectData.Length > 0)
                        {
                            if (double.TryParse(objectData[6], out double num))
                                pro = num;
                            pro += account;
                            string all = $"{objectData[0]},{objectData[1]},{objectData[2]},{objectData[3]},{objectData[4]},{objectData[5]},{pro}";
                            writer.WriteLine(all);
                        }

                    }
                }
                // replace the original file with the update file
                File.Delete(fileName);
                File.Move("Temp file.txt", fileName);
            }
        }

        //*********************************************************************

    }
}
