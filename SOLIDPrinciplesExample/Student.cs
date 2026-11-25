namespace SOLIDPrinciplesExample;

public class Student : IMember
{
    public string Name { get; }
    public List<Book> BorrowedBooks { get; }

    public void AccessCatalogue()
    {
        throw new NotImplementedException();
    }

    public void Borrow(Book book)
    {
        if (!book.CanBorrow) return;
        BorrowedBooks.Add(book);
        book.CanBorrow = false;
    }

    public void Return(Book book)
    {
        if (!BorrowedBooks.Contains(book)) return;
        book.CanBorrow = true;
        BorrowedBooks.Remove(book);
    }
}