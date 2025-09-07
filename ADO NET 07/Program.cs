using ADO_NET_07;
using Microsoft.EntityFrameworkCore;


#region Eager Loading
//using var db = new LibraryContext();


//var booksByTheme = db.Books
//    .Include(b => b.IdThemesNavigation)
//    .Where(b => b.IdThemesNavigation.Name == "Bases of data")
//    .ToList();

//Console.WriteLine("Books:");
//foreach (var book in booksByTheme)
//    Console.WriteLine($"{book.Name} - {book.IdThemesNavigation.Name}");


//var booksByCategory = db.Books
//    .Include(b => b.IdCategoryNavigation)
//    .Where(b => b.IdCategoryNavigation.Name == "SQL Language")
//    .ToList();

//Console.WriteLine("\nBooks by Category:");
//foreach (var book in booksByCategory)
//    Console.WriteLine($"{book.Name} - {book.IdCategoryNavigation.Name}");


//var booksByAuthor = db.Books
//    .Include(b => b.IdAuthorNavigation)
//    .Where(b => b.IdAuthorNavigation.LastName == "Korol")
//    .ToList();

//Console.WriteLine("\nBooks by Author:");
//foreach (var book in booksByAuthor)
//    Console.WriteLine($"{book.Name} - {book.IdAuthorNavigation.FirstName} {book.IdAuthorNavigation.LastName}");

#endregion


#region Lazy Loading
//using var db = new LibraryContext();

//var books = db.Books.ToList();

//var lazyThemeBooks = books.Where(b => b.IdThemesNavigation.Name == "Bases of data").ToList();
//Console.WriteLine("\nBooks by Theme:");
//foreach (var book in lazyThemeBooks)
//    Console.WriteLine($"{book.Name} - {book.IdThemesNavigation.Name}");

//var lazyCategoryBooks = books.Where(b => b.IdCategoryNavigation.Name == "SQL Language").ToList();
//Console.WriteLine("\nBooks by Category:");
//foreach (var book in lazyCategoryBooks)
//    Console.WriteLine($"{book.Name} - {book.IdCategoryNavigation.Name}");


//var lazyAuthorBooks = books.Where(b => b.IdAuthorNavigation.LastName == "Korol").ToList();
//Console.WriteLine("\nBooks by Author:");
//foreach (var book in lazyAuthorBooks)
//    Console.WriteLine($"{book.Name} - {book.IdAuthorNavigation.FirstName} {book.IdAuthorNavigation.LastName}");



#endregion


#region Explicit Loading

//using var db = new LibraryContext();

//var books = db.Books.ToList();

//foreach (var book in books)
//{
//    db.Entry(book).Reference(b => b.IdThemesNavigation).Load();
//}
//var themeBooks = books.Where(b => b.IdThemesNavigation.Name == "Bases of data").ToList();

//Console.WriteLine("\nBooks by Theme:");
//foreach (var book in themeBooks)
//    Console.WriteLine($"{book.Name} - {book.IdThemesNavigation.Name}");


//foreach (var book in books)
//{
//    db.Entry(book).Reference(b => b.IdCategoryNavigation).Load();
//}
//var categoryBooks = books.Where(b => b.IdCategoryNavigation.Name == "SQL Language").ToList();

//Console.WriteLine("\nBooks by Category:");
//foreach (var book in categoryBooks)
//    Console.WriteLine($"{book.Name} - {book.IdCategoryNavigation.Name}");

//foreach (var book in books)
//{
//    db.Entry(book).Reference(b => b.IdAuthorNavigation).Load();
//}
//var authorBooks = books.Where(b => b.IdAuthorNavigation.LastName == "Korol").ToList();

//Console.WriteLine("\nBooks by Author:");
//foreach (var book in authorBooks)
//    Console.WriteLine($"{book.Name} - {book.IdAuthorNavigation.FirstName} {book.IdAuthorNavigation.LastName}");


#endregion