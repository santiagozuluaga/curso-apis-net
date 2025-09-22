namespace restapi.Services;

public class BooksService: IBooksService
{
    BooksContext context;

    public BooksService(BooksContext _context)
    {
        context = _context;
    }

    public async Task<Book> Create(CreateBook _book)
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = _book.Title,
            Author = _book.Author,
            YearPublished = _book.YearPublished,
        };

        context.Books.Add(book);
        await context.SaveChangesAsync();

        return book;
    }

    public IEnumerable<Book> Read()
    {
        return context.Books;
    }

    public Book? Read(Guid id)
    {
        var book = context.Books.Find(id);
         if (book == null)
        {
            return null;
        }

        return book;
    }

    public async Task<Book?> Update(Guid id, UpdateBook _book)
    {
        var book = context.Books.Find(id);

        if (book == null)
        {
            return null;
        }

        if (_book.Title != null)
        {
            book.Title = _book.Title;
        }

        if (_book.Author != null)
        {
            book.Author = _book.Author;
        }

        if (_book.YearPublished != null)
        {
            book.YearPublished = (int)_book.YearPublished;
        }

        await context.SaveChangesAsync();

        return book;
    }

    public async Task Delete(Guid id)
    {
        var book = context.Books.Find(id);

        if (book == null)
        {
            return;
        }

        context.Remove(book);
        await context.SaveChangesAsync();
    }
}

public interface IBooksService
{
    Task<Book> Create(CreateBook _book);
    IEnumerable<Book> Read();
    Book? Read(Guid id);
    Task<Book?> Update(Guid id, UpdateBook _book);
    Task Delete(Guid id);
}