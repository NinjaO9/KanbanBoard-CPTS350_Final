namespace SOLIDPrinciplesExample;

public interface IMember
{
    string Name { get; }
    List<Book> BorrowedBooks { get; }
    void AccessCatalogue();
    void Borrow(Book book);
    void Return(Book book);
}