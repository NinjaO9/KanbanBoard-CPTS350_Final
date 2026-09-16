namespace HelloWorldFileStream;

internal class Program
{
    public static void Main(string[] args)
    {
        string? fileName = null;
        string? fileContent = null;
        var res = 0;
        
        do
        {
            res = 0;
            Console.WriteLine("Enter the filename to write in: ");
            fileName = Console.ReadLine();

            Console.WriteLine("Enter the content for the file: ");
            fileContent = Console.ReadLine();
            if ((fileName == null || fileContent == null) || StreamOutputs.Save(fileContent, fileName) == 1)
            {
                Console.WriteLine($"An error occured writing to file: \"{fileName}\". Please try again.");
                res = 1;
            }
        } while (res == 1);
    }
}