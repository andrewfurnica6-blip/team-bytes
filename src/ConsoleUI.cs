namespace TeamBytes;

public class ConsoleUI
{
  private Library library=new Library();

  public void Start()
  {
    LoadMedia();
    Console.WriteLine("1. Borrower 2. Employee 3. Admin");
    string choice = Console.ReadLine()??"";
    Console.Write("Name: ");
    string name = Console.ReadLine()??"";
    Console.Write("Age: ");
    int age = int.Parse(Console.ReadLine()??"0");
    Console.Write("SSN: ");
    string ssn = Console.ReadLine()??"";
    User? user = null;
    if (choice == "1")
    {
      user = new Borrower(name, age, ssn);
    }
    else if (choice == "2")
    {
      user = new Employee(name, age, ssn, library);
    }
    else if (choice == "3")
    {
      user = new Admin(name, age, ssn, library);
    }
  if (user != null) 
    Menu(user);
  }

  private void Menu(User user)
  {
    string choice = "";
    while (choice != "0")
    {
      Console.WriteLine("\n1. List media");
      Console.WriteLine("2. Preview media");
      if (user is Borrower)
        Console.WriteLine("3. Borrow 4. Rate 5. Download");
      if (user is Employee)
        Console.WriteLine("3. Add media 4. Remove media");
      if (user is Admin)
        Console.WriteLine("5. List users 6. Create user 7. Delete user 8. Update user");
      Console.WriteLine("0. Exit");
      choice = Console.ReadLine()??"";

      switch (choice)
      {
        case "1":
          ListMedia();
          break;

        case "2":
        {
          Media? item = FindMedia();
          if (item != null)
            Console.WriteLine(item.GetDetails());
          break;
        }

        case "3":
        {
          if (user is Borrower borrower)
          {
            Media? item = FindMedia();
            if (item != null)
              borrower.Borrow(item);
          }
          else if (user is Employee employee)
          {
            Media? media = CreateMedia();
            if (media != null)
              employee.AddMedia(media);
          }
          break;
        }

        case "4":
        {
          if (user is Borrower borrower)
          {
            Media? item = FindMedia();
            if (item != null)
            {
              Console.Write("Rating: ");
              borrower.rate(item, int.Parse(Console.ReadLine()??"0"));
            }
          }
          else if (user is Employee employee)
          {
            Console.Write("Media ID: ");
            employee.RemoveMedia(int.Parse(Console.ReadLine()??"0"));
          }

          break;
        }

        case "5":
        {
          if (user is Borrower borrower)
          {
            Media? item = FindMedia();
            if (item != null)
              item.Download();
          }
          else if (user is Admin adminForList)
          {
            foreach (User u in adminForList.ListUsers())
              Console.WriteLine(u.name+" "+u.age+" "+u.ssn+" "+u.Role);
          }
          break;
        }

        case "6":
          if (user is Admin adminForCreate)
            CreateUser(adminForCreate);
          break;

        case "7":
          if (user is Admin adminForDelete)
          {
            Console.Write("SSN: ");
            adminForDelete.DeleteUser(Console.ReadLine()??"");
          }

          break;

        case "8":
          if (user is Admin adminForUpdate)
          {
            Console.Write("SSN: ");
            string userSsn = Console.ReadLine()??"";
            Console.Write("New name: ");
            string newName = Console.ReadLine()??"";
            Console.Write("New age: ");
            int newAge = int.Parse(Console.ReadLine()??"0");
            
            adminForUpdate.UpdateUser(userSsn, newName, newAge);
          }

          break;
      }
    }
  }

  private void ListMedia()
  {
    Type[] types=
    {
      typeof(EBook),
      typeof(Movie),
      typeof(Song),
      typeof(Podcast),
      typeof(VideoGame),
      typeof(App),
      typeof(Image)
    };
    Console.WriteLine("1. EBook 2. Movie 3. Song 4. Podcast 5. VideoGame 6. App 7. Image");
    
    string choice = Console.ReadLine()??"";
    int number = int.Parse(choice);
    if (number >= 1 && number <= 7)
    {
      foreach(Media media in library.ListByType(types[number-1]))
        Console.WriteLine(media.GetDetails());
    }
  }

  private Media? FindMedia()
  {
    Console.Write("Media ID: ");
    return library.FindMedia(int.Parse(Console.ReadLine()??"0"));
  }

  private void CreateUser(Admin admin)
  {
    Console.WriteLine("1. Borrower 2. Employee 3. Admin");
    string choice = Console.ReadLine()??"";
    Console.Write("Name: ");
    string name = Console.ReadLine()??"";
    Console.Write("Age: ");
    int age = int.Parse(Console.ReadLine()??"0");
    Console.Write("SSN: ");
    string ssn = Console.ReadLine()??"";
    User? user = null;
    if (choice == "1")
      user = new Borrower(name, age, ssn);
    else if (choice == "2")
      user = new Employee(name, age, ssn, library);
    else if (choice == "3")
      user = new Admin(name, age, ssn, library);
    if (user != null)
      admin.CreateUser(user);
  }

  private Media? CreateMedia()
  {
    Console.WriteLine("1. EBook 2. Movie 3. Song 4. Podcast 5. VideoGame 6. App 7. Image");
    string choice = Console.ReadLine()??"";
    Console.Write("Title: ");
    string title = Console.ReadLine()??"";

    int id = 1;
    while (library.FindMedia(id) != null)
      id++;

    switch (choice)
    {
      case "1":
      {
        Console.Write("Author: ");
        string author = Console.ReadLine()??"";
        Console.Write("ISBN: ");
        string isbn = Console.ReadLine()??"";
        Console.Write("Pages: ");
        int pages = int.Parse(Console.ReadLine()??"0");
        return new EBook(id, title, author, isbn, pages);
      }

      case "2":
      {
        Console.Write("Director: ");
        string director = Console.ReadLine()??"";
        Console.Write("Genre: ");
        string genre = Console.ReadLine()??"";
        Console.Write("Duration: ");
        return new Movie(id, title, director, genre, TimeSpan.FromMinutes(double.Parse(Console.ReadLine()??"0")));
      }

      case "3":
      {
        Console.Write("Singer: ");
        string singer = Console.ReadLine()??"";
        Console.Write("Genre: ");
        string genre = Console.ReadLine()??"";
        Console.Write("Duration: ");
        return new Song(id, title, singer, genre,
          TimeSpan.FromSeconds(double.Parse(Console.ReadLine()??"0")));
      }

      case "4":
      {
        Console.Write("Host: ");
        string host = Console.ReadLine()??"";
        Console.Write("Episode: ");
        return new Podcast(id, title, new List<string> { host }, int.Parse(Console.ReadLine()??"0"), false);
      }

      case "5":
      {
        Console.Write("Genre: ");
        string genre = Console.ReadLine()??"";
        Console.Write("Platform: ");
        string platform = Console.ReadLine()??"";
        return new VideoGame(id, title, genre, new List<string> { platform }, false);
      }

      case "6":
      {
        Console.Write("Version: ");
        string version = Console.ReadLine()??"";
        Console.Write("Platform: ");
        string platform = Console.ReadLine()??"";
        Console.Write("File size: ");
        return new App(id, title, version, new List<string> { platform }, double.Parse(Console.ReadLine()??"0"));
      }

      case "7":
      {
        Console.Write("Resolution: ");
        string resolution = Console.ReadLine()??"";
        Console.Write("Date: ");
        DateTime date = DateTime.Parse(Console.ReadLine()??"");
        Console.Write("File size: ");
        return new Image(id, title, resolution, date, double.Parse(Console.ReadLine()??"0"));
      }
    }

    return null;
  }

  private void LoadMedia()
  {
    try
    {
      StreamReader reader = new StreamReader("../var/data.csv");
      reader.ReadLine();

      string? line;
      int id = 1;
      while ((line = reader.ReadLine()) != null)
      {
        string[] v = line.Split(',');
        Media? media = null;

        switch (v[0])
        {
          case "EBook":
            media = new EBook(id, v[1], v[2], v[6], int.Parse(v[8]));
            break;
          case "Movie":
            media = new Movie(id, v[1], v[3], v[4], TimeSpan.FromMinutes(double.Parse(v[9])));
            break;
          case "Song":
            media = new Song(id, v[1], v[10], v[4], TimeSpan.FromSeconds(double.Parse(v[9])));
            break;
          case "Podcast":
            media = new Podcast(id, v[1], new List<string> { v[20] }, int.Parse(v[22]), false);
            break;
          case "VideoGame":
            media = new VideoGame(id, v[1], v[4], new List<string> { v[14] }, false);
            break;
          case "App":
            media = new App(id, v[1], v[15], new List<string> { v[14] }, double.Parse(v[16]));
            break;
          case "Image":
            media = new Image(id, v[1], v[17], DateTime.Parse(v[19]), double.Parse(v[16]));
            break;
        }

        if (media != null)
        {
          library.AddMedia(media);
          id++;
        }
      }

      reader.Close();
    }
    catch (Exception e)
    {
      Console.WriteLine(e.Message);
    }
  }
}