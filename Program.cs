using System;
namespace Uppgift_3._9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv ett matematiskt uttryck");
            string uttryck = Console.ReadLine();
            string[] delar = uttryck.Split('+');
            uttryck = uttryck.Replace(" ", "");
            double sum = 0;
            foreach (string del in delar)
                
            { 
                double tal = Convert.ToDouble(del);
                sum += tal;
            }
            Console.WriteLine("Summan är: " + sum);
        }
    }
}
