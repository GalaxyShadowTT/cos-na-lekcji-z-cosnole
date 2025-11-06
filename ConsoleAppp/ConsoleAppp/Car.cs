using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppp
{
    internal class Car
    {
        String color;
        String brand;
        String model;
        int mileage;
        int yearOfProduction;

        public Car(String brand, String model, String color, int yearOfProduction)
        {
            this.brand = brand;
            this.model = model;
            this.color = color;
            this.yearOfProduction = yearOfProduction;

            mileage = 0;
        }
        public void Go()
        {
            //Console.WriteLine(color + " Samochód marki " + brand + " zaczyna jechać");
            Console.WriteLine($"{color} samochód marki {brand} zaczyna jechać");
        }

        public override String ToString() 
        {
            return $"""
                Samochód: 
                Marka: {brand}
                Model: {model}
                Kolor: {color}
                Przebieg: {mileage}
                """;
        };
                
    }
}
