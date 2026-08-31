namespace ConsoleApplication1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            System.Console.WriteLine("Hello World!");
            PersonTesting();
            TemperatureTesting();


        }

        private static void PersonTesting()
        {
            var p = new Person("Todd", "Keff");
            System.Console.WriteLine(p.Name);
            p.setFirst("Jeff");
            p.setLast("Jefferson");
            System.Console.WriteLine(p.Name);
            p.setName("Please Work");
            System.Console.WriteLine(p.Name);
        }
        
        private static void TemperatureTesting()
        {
            var t = new Temperature(20);
            System.Console.WriteLine($"F: {t.GetFahrenheit()},  C: {t.GetCelsius()},   K: {t.GetKelvin()}");
        }
    }
}