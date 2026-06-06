using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ConversordeTemperaturas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Digite a temperatura em °C: ");
            string c = Console.ReadLine();
            Console.WriteLine($"Celsius: {c} °C\nFahrenheit: {double.Parse(c)* 1.8 + 32} °F \n" +
                $"Kelvin: {double.Parse(c) + 273.15} K");



        }
    }
}
