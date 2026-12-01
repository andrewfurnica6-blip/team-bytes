namespace TeamBytes;

public class EBook:Media
{
    public string author { get; private set; }
    public string isbn { get; private set; }
    public int pages { get; private set; }

    public EBook(int id, string title, string author, string isbn, int pages) : base(id, title)
    {
        this.author = author;
        this.isbn = isbn;
        this.pages = pages;
    }

    public void Read()
    {
        Console.WriteLine("Reading the eBook: " + Title);
    }

    public override string GetDetails()
    {
        return "ID: " + Id + ", Title: " + Title + ", Author: " + author
            + ", ISBN: " + isbn + ", Pages: " + pages;
    }
}