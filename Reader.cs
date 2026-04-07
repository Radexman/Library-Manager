using System;

namespace LibraryManager;

public enum Gender
{
  Male,
  Female
}

public class Reader(string firstName, string lastName, Gender gender)
{
  public string FirstName { get; set; } = firstName;
  public string LastName {get; set;} = lastName;
  public string ID { get; } = Guid.NewGuid().ToString();
  public Gender Gender { get; set; } = gender;

  private readonly List<Book> books = [];

  public void BorrowBook(Book book)
  {
    books.Add(book);
  }

  public List<Book> GetBorrowedBooks()
  {
    return books;
  }

  public bool CanBorrowBook()
  {
    if (books.Count >= 4)
    {
      return false;
    }

    if (books.Any(b => b.DueDate.HasValue && b.DueDate.Value < DateTime.Now))
    {
      return false;
    }

    return true;
  }

  public string GetDisplayText()
  {
    return $"{FirstName} {LastName} | gender: {Gender} | books: {books.Count} | id: {ID}";
  }
}
