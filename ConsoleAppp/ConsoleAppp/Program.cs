namespace ConsoleAppp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Podaj jak masz być nazwany");
            //string nazwa = Console.ReadLine();
            //Console.Clear();

            //Console.WriteLine("Witaj, " + nazwa);

            //Console.WriteLine("Jaki wiek masz mieć zapisany?");

            //String input = Console.ReadLine();
            //int wiek = Convert.ToInt32(input);
            //Console.WriteLine("Czy masz " + wiek + " lat?");
            //String takwiek = Console.ReadLine();

            Console.WriteLine("hello");

            Car samochod = new Car("BMW", "X5", "Czarny", 2025);
            Car auto = new Car("BM", "X", "arny", 2020);
            samochod.Go();
            auto.Go();

            Console.WriteLine(samochod);


        }
    }
}
