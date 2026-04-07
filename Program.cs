using LibraryManager;

Console.WriteLine("Welcome to the library!");

Library library = new();

static void AddBookChoice(Library library)
{
    Console.Write("Enter title: ");
    string? title = Console.ReadLine();

    Console.Write("Enter author: ");
    string? author = Console.ReadLine();

    Console.Write("Enter pages: ");
    if (!int.TryParse(Console.ReadLine(), out int pages))
    {
      Console.WriteLine("Invalid number!");
      return;
    }

    Console.Write("Enter quantity: ");
    if (!int.TryParse(Console.ReadLine(), out int quantity))
    {
      Console.WriteLine("Invalid number!");
      return;
    }

    if (title != null && author != null)
    {
      library.AddBook(title, author, pages, quantity);
      Console.WriteLine("\nBook added\n");
    } else
    {
      Console.WriteLine("\nSomething went wrong adding book\n");
    }
}

static void ShowBooksChoice(Library library)
{
    Console.WriteLine("\nAll avialable books: \n");
    var books = library.GetAllBooks();

    if (books.Count == 0)
    {
      Console.WriteLine("\nNo books in library");
      return;
    }
    
    foreach (var book in books)
    {
      Console.WriteLine(book.GetDisplayText());
    }
}

static void AddReaderChoice(Library library)
{
      Console.Write("Enter first name: ");
      string? firstName = Console.ReadLine();

      Console.Write("Enter last name: ");
      string? lastName = Console.ReadLine();

      Console.Write("Enter gender (m/f): ");
      string? genderInput = Console.ReadLine();

      if (firstName != null && lastName != null && genderInput != null)
      {
        Gender gender;
        string input = genderInput.Trim().ToLower();

        if (input == "m")
        {
          gender = Gender.Male;
        } else if (input == "f")
        {
          gender = Gender.Female;
        } else
        {
          Console.WriteLine("\nInvalid gender input!");
          return;
        }
        
        library.AddReader(firstName, lastName, gender);
        Console.WriteLine("\nReader added");
      } else
      {
        Console.WriteLine("\nSomething went wrong adding reader\n");
      }
}

static void ShowReadersChoice(Library library)
{
    Console.WriteLine("All readers: \n");
    var readers = library.GetAllReaders();

    if (readers.Count == 0)
    {
      Console.WriteLine("\nNo readers in library");
      return;
    }

  foreach (var reader in readers)
  {
    Console.WriteLine(reader.GetDisplayText());
  }
}

static void BorrowBookChoice(Library library)
{
  Console.WriteLine("Enter user id and book id to borrow");
  ShowReadersChoice(library);

  Console.Write("\nEnter reader id: ");
  string? readerID = Console.ReadLine();

  ShowBooksChoice(library);

  Console.Write("\nEnter book id: ");
  string? bookID = Console.ReadLine();

  Console.Write("\nFor how many weeks do you want to borrow the book? (1-4): ");
  string? weeksInput = Console.ReadLine();
  if (!int.TryParse(weeksInput, out int weeks) || weeks < 1 || weeks > 4)
  {
    Console.WriteLine("Invalid input. You must enter a number from 1 to 4");
    return;
  }

  if (readerID != null && bookID != null)
  {
    bool success = library.BorrowBook(readerID, bookID, weeks);

    if (!success)
    {
      Console.WriteLine("Borrowing failed");
    } else
    {
      Console.WriteLine("\nBook borrowed successfully!");
    }
  }
}

static void ReturnBookChoice(Library library)
{
  var readers = library.GetAllReaders();
  if (readers.Count == 0)
  {
    Console.WriteLine("No readers in library");
    return;
  }

  Console.WriteLine("Who returns book?");
  ShowReadersChoice(library);

  Console.Write("\nEnter reader id: ");
  string? readerId = Console.ReadLine();
  if (readerId == null)
  {
    Console.WriteLine("Invalid input");
    return;
  }

  var reader = library.FindReader(readerId);
  if (reader == null)
  {
    Console.WriteLine("Reader not found");
    return;
  }

  var borrowedBooks = reader.GetBorrowedBooks();
  if (borrowedBooks.Count == 0)
  {
    Console.WriteLine("No books to return");
    return;
  }

  Console.WriteLine("\nBorrowed books:\n");
  foreach (var book in borrowedBooks)
  {
    Console.WriteLine(book.GetDisplayText());
  }

  Console.Write("\nEnter book id to return: ");
  string? bookId = Console.ReadLine();
  if (bookId == null)
  {
    Console.WriteLine("Invalid input");
    return;
  }

  bool success = library.ReturnBook(readerId, bookId);
  if (success)
  {
    Console.WriteLine("Book returned successfully!");
  } else
  {
    Console.WriteLine("Failed to return book. Check the ID's");
  }
}

while(true)
{
  Console.WriteLine("\nWhat do you want to do?\n");
  Console.WriteLine("Choose a number");
  Console.WriteLine("1 - Add book\n2 - Show books\n3 - Add reader\n4 - Show readers\n5 - Borrow book\n6 - Return book\n7 - Exit");

  try
  {    
    Console.Write("\nYour answer: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
      case 1:
        AddBookChoice(library);
        break;
      case 2:
        ShowBooksChoice(library);
        break;
      case 3:
        AddReaderChoice(library);
        break;
      case 4:
        ShowReadersChoice(library);
        break;
      case 5:
        BorrowBookChoice(library);
        break;
      case 6:
        ReturnBookChoice(library);
        break;
      case 7:
        Console.WriteLine("Goodbye");
        return;
      default:
        Console.WriteLine("Unknown input");
        break;
    }
    
  } catch (FormatException)  {
    Console.WriteLine($"\nPlease enter a valid number.\n");
  }

}
