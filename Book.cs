using System;

namespace LibraryManager;

public class Book(string title, string author, int pages)
{
  public string Title { get; set; } = title;
  public string Author { get; set; } = author;
  public int Pages { get; set; } = pages;
  public string ID {get;} = Guid.NewGuid().ToString();
  public bool IsBorrowed {get; set;} = false;
  public string? BorrowedByID {get; set;} = null;
  public DateTime? DueDate {get; set;} = null;

  public string GetDisplayText()
  {
    if (!IsBorrowed)
    {
      return $"{Title} | {Author} | AVAILABLE | id: {ID}";
    }

    return $"{Title} | {Author} | BORROWED | by: {BorrowedByID} | due: {DueDate} | id: {ID}";
  }
}
