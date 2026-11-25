namespace SOLIDPrinciplesExample;

public abstract class Book
{
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }
    
    public string Title { get; private set; }
    public string Author { get; private set; }
    
    public bool CanBorrow {get; set;} = true;
}