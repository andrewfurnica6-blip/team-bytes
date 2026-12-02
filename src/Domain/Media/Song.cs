namespace TeamBytes;

public class Song:Media, IPlayable
{
    public string singer { get; private set; }
    public string genre { get; private set; }
    public TimeSpan duration { get; private set; }

    public Song(int id, string title, string singer, string genre, TimeSpan duration) : base(id, title)
    {
        this.singer = singer;
        this.genre = genre;
        this.duration = duration;
    }

    public void Play()
    {
        Console.WriteLine("Playing the song: " + Title);
    }

    public override string GetDetails()
    {
        return "ID: " + Id + ", Title: " + Title + ", Singer: " + singer
               + ", Genre: " + genre + ", Duration: " + duration;
    }
}