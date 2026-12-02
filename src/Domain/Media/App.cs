namespace TeamBytes;

public class App:Media
{
   public string version { get; private set; }
   public List<string> platforms { get; private set; }
   public double fileSize { get; private set; }
   
   public App(int id, string title, string version, List<string> platforms, double fileSize) : base(id, title)
   {
       this.version = version;
       this.platforms = platforms;
       this.fileSize = fileSize;
   }

   public void Execute()
   {
       Console.WriteLine("Executing the app: " + Title);
   }
   public override string GetDetails()
   {
       return "ID: " + Id + ", Title: " + Title + ", Version: " + version
              + ", Platforms: " + string.Join(", ", platforms) + ", File Size: " + fileSize;
   }
}