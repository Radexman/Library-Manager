using System;

namespace LibraryManager;

public class Library
{
  private readonly List<Book> books = [];
  private readonly List<Reader> readers = [];

  public void AddBook(string title, string author, int pages, int quantity)
  {
    if (quantity >= 1)
    {
      for (int i = 0; i < quantity; i++)
      {
        Book book = new(title, author, pages);
        books.Add(book);
      }
    }
  }

  public List<Book> GetAllBooks()
  {
    return books;
  }

  public void AddReader(string firstName, string secondName, Gender gender)
  {
    Reader reader = new(firstName, secondName, gender);
    readers.Add(reader);
  }

  public List<Reader> GetAllReaders()
  {
    return readers;
  }

  public bool BorrowBook(string readerID, string bookID, int weeks)
  {
    Reader? reader = readers.FirstOrDefault(r => r.ID == readerID);
    Book? book = books.FirstOrDefault(b => b.ID == bookID);

    if (reader == null || book == null || book.IsBorrowed)
    {
      return false;
    }

    if (!reader.CanBorrowBook())
    {
      return false;
    }

    book.IsBorrowed = true;
    book.BorrowedByID = readerID;
    book.DueDate = DateTime.Now.AddDays(weeks * 7);

    reader.BorrowBook(book);
    
    return true;
  }

  public bool ReturnBook(string readerID, string bookID)
  {
    Reader? reader = FindReader(readerID);
    if (reader == null)
    {
      return false;
    }
    
    Book? book = books.FirstOrDefault(b => b.ID == bookID);
    if (book == null || !book.IsBorrowed || book.BorrowedByID != readerID)
    {
      return false;
    }

    book.IsBorrowed = false;
    book.BorrowedByID = null;
    book.DueDate = null;

    var borrowedBooks = reader.GetBorrowedBooks();
    borrowedBooks.Remove(book);

    return true;
  }

  public Reader? FindReader(string readerID)
  {
    Reader? reader = readers.FirstOrDefault(r => r.ID == readerID);
    return reader;
  }
}
