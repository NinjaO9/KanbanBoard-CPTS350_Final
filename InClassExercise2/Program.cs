namespace InClassExercise2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Angle a = new Angle(50, Angle.MODE.degrees);
            AngleStruct ast = new AngleStruct(0, 25);
            Console.WriteLine($"Before function: struct {ast.Degrees}      class: {a.Degree}");
            Structvclass(ast, a);
            Console.WriteLine($"After function: struct {ast.Degrees}      class: {a.Degree}");
            
            // Create an instance of BasicMessage with "Hello World!"
            BasicMessage myMessage = new BasicMessage("Hello World!");

            // Modified ShowMessage function to write to either Console or File, based on user input.
            Console.WriteLine("Message shown on console:");
            myMessage.ShowMessage();
            Console.WriteLine("Message being written to file...");
            myMessage.ShowMessage(BasicMessage.WriteMode.ToFile);
            

            Console.WriteLine("Message has also been saved to myFirstFile.txt.");


            // Test the linked list
            LinkedList myList = new LinkedList();

            myList.Add(10);
            myList.Add(20);
            myList.Add(30);

            Console.WriteLine("\nLinked List:");

            myList.ShowList();
        }
        
        public static void Structvclass(AngleStruct ast, Angle a)
        {
            ast.Degrees = 5;
            a.Degree = 3;
        
            Console.WriteLine($"In function:  struct: {ast.Degrees}      class: {a.Degree}");
        }
    }


    
}