namespace TeamBytes;

public class Movie:Media
{
    public string director { get; private set; }
    public string genre { get; private set; }
    public TimeSpan duration { get; private set; }

    public Movie(int id, string title, string director, string genre, TimeSpan duration) : base(id, title)
    {
        this.director = director;
        this.genre = genre;
        this.duration = duration;
    }

    public void Watch()
    {
        Console.WriteLine("Playing the movie: " + Title);
    }

    public override string GetDetails()
    {
        return "ID: " + Id + ", Title: " + Title + ", Director: " + director
               + ", Genre: " + genre + ", Duration: " + duration;
    }
}