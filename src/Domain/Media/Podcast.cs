namespace TeamBytes;

public class Podcast:Media, IPlayable, ICompletable
{
    public List<string> hosts { get; private set; }
    public int episodeNumber { get; private set; }
    public bool isCompleted { get; private set; }

    public Podcast(int id, string title, List<string> hosts, int episodeNumber, bool isCompleted) : base(id, title)
    {
        this.hosts = hosts;
        this.episodeNumber = episodeNumber;
        this.isCompleted = isCompleted;
    }

    public void Play()
    {
        Console.WriteLine("Playing the podcast: " + Title);
    }

    public void Complete()
    {
        isCompleted = true;
    }
    public override string GetDetails()
    {
        return "ID: " + Id + ", Title: " + Title + ", Hosts: " + string.Join(", ", hosts)
               + ", Episode Number: " + episodeNumber + ", Completion: " + isCompleted;
    }
}