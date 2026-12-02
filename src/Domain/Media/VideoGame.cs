namespace TeamBytes;

public class VideoGame:Media, IPlayable, ICompletable
{
    public string genre { get; private set; }
    public List<string> platforms { get; private set; }
    public bool isCompleted { get; private set; }

    public VideoGame(int id, string title, string genre, List<string> platforms, bool isCompleted) : base(id, title)
    {
        this.genre = genre;
        this.platforms = platforms;
        this.isCompleted = isCompleted;
    }

    public void Complete()
    {
        isCompleted = true;
    }

    public void Play()
    {
        Console.WriteLine("Playing the video game: " + Title);
    }
    public override string GetDetails()
    {
        return "ID: " + Id + ", Title: " + Title + ", Genre: " + genre
               + ", Platforms: " + string.Join(", ", platforms) + ", Completion: " + isCompleted;
    }
}