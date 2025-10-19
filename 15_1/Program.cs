using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Арифметическая прогрессия");
            ArithProgression arProg = new ArithProgression();
            arProg.SetStart(10);
            arProg.SetStep(2);            
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            arProg.Reset();
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine(arProg.GetNext());
            Console.WriteLine("Геометрическая прогрессия");
            GeomProgression geomProg = new GeomProgression();
            geomProg.SetStart(10);
            geomProg.SetStep(2);
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
            geomProg.Reset();
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
            Console.WriteLine(geomProg.GetNext());
        }
    }
}
