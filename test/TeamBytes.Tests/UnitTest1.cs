using NUnit.Framework;
using TeamBytes;

namespace TeamBytes.Tests;

public class LibraryTests
{
    private Library library = null!;

    [SetUp]
    public void Setup()
    {
        library = new Library();
    }

    [Test]
    public void AddMedia_WhenAdded_CanBeRetrievedById()
    {
        var book = new EBook(1, "Title", "Author", "ISBN", 100);

        library.AddMedia(book);

        Assert.That(library.FindMedia(1), Is.SameAs(book));
    }

    [Test]
    public void AddMedia_WhenIdAlreadyExists_ThrowsException()
    {
        library.AddMedia(new EBook(1, "Title1", "Author1", "ISBN1", 100));

        Assert.Throws<Exception>(() =>
            library.AddMedia(new EBook(1, "Title2", "Author2", "ISBN2", 200)));
    }

    [Test]
    public void FindMedia_WhenIdDoesNotExist_ReturnsNull()
    {
        Assert.That(library.FindMedia(999), Is.Null);
    }

    [Test]
    public void RemoveMedia_WhenIdExists_RemovesMedia()
    {
        library.AddMedia(new EBook(1, "Title", "Author", "ISBN", 100));

        library.RemoveMedia(1);

        Assert.That(library.FindMedia(1), Is.Null);
    }

    [Test]
    public void AddUser_WhenAdded_CanBeRetrievedBySsn()
    {
        var user = new Borrower("John Doe", 20, "123");

        library.AddUser(user);

        Assert.That(library.FindUser("123"), Is.SameAs(user));
    }

    [Test]
    public void AddUser_WhenSsnAlreadyExists_ThrowsException()
    {
        library.AddUser(new Borrower("John Doe", 20, "123"));

        Assert.Throws<Exception>(() =>
            library.AddUser(new Borrower("Jane Doe", 25, "123")));
    }

    [Test]
    public void RemoveUser_WhenSsnExists_RemovesUser()
    {
        library.AddUser(new Borrower("John Doe", 20, "123"));

        library.RemoveUser("123");

        Assert.That(library.FindUser("123"), Is.Null);
    }
}