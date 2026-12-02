namespace TeamBytes;

public class Image:Media
{
    public string Resolution { get; private set; }
    public DateTime dateTaken { get; private set; }
    public double fileSize { get; private set; }

    public Image(int id, string title, string resolution, DateTime dateTaken, double fileSize) : base(id, title)
    {
        this.Resolution = resolution;
        this.dateTaken = dateTaken;
        this.fileSize = fileSize;
    }
    public void Display()
    {
        Console.WriteLine("Displaying the image: "+ Title);
    }
    public override string GetDetails()
    {
        return "ID: " + Id + ", Title: " + Title + ", Resolution: " + Resolution
               + ", Date Taken: " + dateTaken.ToShortDateString() + ", File Size: " + fileSize;
    }
}