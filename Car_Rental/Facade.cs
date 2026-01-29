using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental
{
    class Facade
    {
        private Car _one;
        private Client_Account _tow;
        private Employee_Class _three;

        public Facade()
        {
            _one = new Car();
            _tow = new Client_Account();
            _three = new Employee_Class();
        }

        public void MethodA_HR_Details()
        {
            Console.WriteLine("\n MethodA() Human Resourses: --------");
            _tow.DisplayMyAccountInformation();
            _three.Display_Details();
        }
        public void MethodB_Cars_Details()
        {
            Console.WriteLine("\n MethodB() Objects: --------");
            _one.Display_Details();

        }

    }

    class Report
    {
        static void Main(string[] args)
        {
            Facade facade = new Facade();

            facade.MethodA_HR_Details();
            facade.MethodB_Cars_Details();

        
            Console.ReadLine();
        }
    }


}

