using System;
namespace Car_Rental
{
    internal interface Safe_To_file_Interface
    {
        void WriteToFile(string filename,int saveStatus);
    }
}
