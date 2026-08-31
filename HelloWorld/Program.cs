namespace ConsoleApplication1
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            System.Console.WriteLine("Hello World!");
            var p = new Person("Todd", "Keff");
            System.Console.WriteLine(p.Name);
            p.setFirst("Jeff");
            p.setLast("Jefferson");
            System.Console.WriteLine(p.Name);
            p.setName("Please Work");
            System.Console.WriteLine(p.Name);
            
            
        }
    }
}