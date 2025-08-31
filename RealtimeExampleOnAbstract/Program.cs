using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealtimeExampleOnAbstract
{
    //Wap real time example on abstract class

    abstract class Bank
    {
        public abstract void RateOfInterest();
    }
    class SBI : Bank
    {
        public override void RateOfInterest()
        {
            Console.WriteLine("SBI Rate of Interest is 8.4%");
        }
    }
    class PNB : Bank
    {
        public override void RateOfInterest()
        {
            Console.WriteLine("PNB Rate of Interest is 7.3%");
        }
    }





    internal class Program
    {
        static void Main(string[] args)
        {
            Bank b;
            b = new SBI();
            b.RateOfInterest();
            b = new PNB();
            b.RateOfInterest();
            Console.ReadLine();
        }
    }
}
