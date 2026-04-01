// See https://aka.ms/new-console-template for more information
using System;
<<<<<<< HEAD
=======

namespace Modul5_103022400031
{
    public class SimpleDatabase
    {
        public void storedData<T>
        {
        }

        public void inputDates<Date>
        {
        }

        public SimpleDatabase();
        public void storedData<T>
        {

        }
        public void AddNewData(T)
        {

        }
        public void PrintAllData()
        {

        }
    }
    class program
    {
        static void Main(string[] args) 
        {
            Console.WriteLine();
        }
    }
}
>>>>>>> implementasi-generic-class

namespace Modul5_103022400031
{
    public class PemrosesData
    {
        public void DapatkanNilaiTerbesar<T>(T Input, T Output, T Furap)
        {
            dynamic np = Input;
            dynamic ou = Output;
            dynamic fu = Furap;

            if (np > ou && np > fu)
            {
                Console.WriteLine("Nilai terbesar: " + np);
            }
            else if (ou > np && ou > fu)
            {
                Console.WriteLine("Nilai terbesar: " + ou);
            }
            else if (fu > np && fu > ou)
            {
                Console.WriteLine("Nilai terbesar: " + fu);
            }
        }
    }
    public class program
    {
        static void Main(string[] args) 
        { 
            PemrosesData data = new PemrosesData();
            data.DapatkanNilaiTerbesar<float>(03.0f, 24.0f, 31.0f);
        }
    }
}