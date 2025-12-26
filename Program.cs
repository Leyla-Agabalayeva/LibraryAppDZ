namespace LibraryApp
{
    public class Program
    {
        static string filePath = "records.txt";
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n1. Show books");
                Console.WriteLine("2. Add book");
                Console.WriteLine("3. Borrow book");
                Console.WriteLine("4. Show history");
                Console.WriteLine("5. Monthly stats");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowBooks(); break;
                    case "2": AddBook(); break;
                    case "3": BorrowBook(); break;
                    case "4": ShowHistory(); break;
                    case "5": ShowStatistics(); break;
                    case "0": return;
                    default: Console.WriteLine("Wrong choice"); break;
                }
            }
        }
       static  void ShowBooks()
        {
            List<string> books = new List<string>();
            List<string> authors = new List<string>();
            List<int> quantities = new List<int>();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("No records.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] p = line.Split('|');

                string book = p[0];
                string author = p[1];
                int qty = int.Parse(p[2]);
                string type = p[4];

                int index = -1;

                for (int i = 0; i < books.Count; i++)
                {
                    if (books[i] == book && authors[i] == author)
                    {
                        index = i;
                        break;
                    }
                }

                if (index == -1)
                {
                    books.Add(book);
                    authors.Add(author);
                    quantities.Add(0);
                    index = quantities.Count - 1;
                }

                if (type == "ADD") quantities[index] += qty;
                else quantities[index] -= qty;
            }

            Console.WriteLine("\nCurrent stock:");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{books[i]} - {authors[i]} : {quantities[i]}");
            }
        }

        // ---------------- ADD BOOK ----------------
        static void AddBook()
        {
            Console.Write("Book name: ");
            string book = Console.ReadLine();

            Console.Write("Author: ");
            string author = Console.ReadLine();

            Console.Write("Quantity: ");
            int qty = int.Parse(Console.ReadLine());

            string line = $"{book}|{author}|{qty}|{DateTime.Now}|ADD";
            File.AppendAllText(filePath, line + "\n");

            Console.WriteLine("Book added.");
        }

        // ---------------- BORROW BOOK ----------------
      static void BorrowBook()
{
    Console.Clear();
    Console.WriteLine("=== BORROW BOOK ===\n");
    
    // Сначала получаем список доступных книг
    var availableBooks = GetAvailableBooksList();
    
    if (availableBooks.Count == 0)
    {
        Console.WriteLine("No books available for borrowing.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    // Показываем список доступных книг
    Console.WriteLine("Available books:");
    Console.WriteLine("----------------");
    for (int i = 0; i < availableBooks.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {availableBooks[i].BookName} by {availableBooks[i].Author} - {availableBooks[i].Quantity} available");
    }
    
    Console.WriteLine("\n0. Back to main menu");
    Console.Write("\nSelect a book number: ");
    
    if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > availableBooks.Count)
    {
        Console.WriteLine("\nInvalid selection!");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    if (choice == 0) return;
    
    var selectedBook = availableBooks[choice - 1];
    
    Console.WriteLine($"\nSelected: {selectedBook.BookName} by {selectedBook.Author}");
    Console.WriteLine($"Available: {selectedBook.Quantity}");
    
    Console.Write($"\nHow many copies to borrow (1-{selectedBook.Quantity})? ");
    
    if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0 || qty > selectedBook.Quantity)
    {
        Console.WriteLine($"\nInvalid quantity! Must be between 1 and {selectedBook.Quantity}.");
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
        return;
    }
    
    try
    {
        var operation = new BorrowOperation(selectedBook.BookName, selectedBook.Author, qty);
        FileService.Save(operation);
        Console.WriteLine($"\n✓ Successfully borrowed {qty} copy(s) of '{selectedBook.BookName}'.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError: {ex.Message}");
    }
    
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

// Новый вспомогательный метод для получения списка доступных книг
static List<BookInfo> GetAvailableBooksList()
{
    var books = new List<string>();
    var authors = new List<string>();
    var quantities = new List<int>();
    var result = new List<BookInfo>();

    var lines = FileService.ReadAll();

    foreach (string line in lines)
    {
        string[] p = line.Split('|');

        if (p.Length < 5) continue;

        string book = p[0];
        string author = p[1];
        int qty = int.Parse(p[2]);
        string type = p[4];

        int index = -1;

        for (int i = 0; i < books.Count; i++)
        {
            if (books[i] == book && authors[i] == author)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            books.Add(book);
            authors.Add(author);
            quantities.Add(0);
            index = quantities.Count - 1;
        }

        if (type == "ADD") 
            quantities[index] += qty;
        else 
            quantities[index] -= qty;
    }

    // Создаем список только книг с положительным количеством
    for (int i = 0; i < books.Count; i++)
    {
        if (quantities[i] > 0)
        {
            result.Add(new BookInfo 
            { 
                BookName = books[i], 
                Author = authors[i], 
                Quantity = quantities[i] 
            });
        }
    }

    return result;
}

// Класс для хранения информации о книге
public class BookInfo
{
    public string BookName { get; set; }
    public string Author { get; set; }
    public int Quantity { get; set; }
}

// Также нужно обновить метод GetAvailable чтобы он использовал правильные имена
static int GetAvailable(string book, string author)
{
    int total = 0;
    var lines = FileService.ReadAll();

    foreach (string line in lines)
    {
        string[] p = line.Split('|');

        if (p.Length < 5) continue;

        // Убираем лишние пробелы для сравнения
        if (p[0].Trim() == book.Trim() && p[1].Trim() == author.Trim())
        {
            int qty = int.Parse(p[2]);
            if (p[4] == "ADD") 
                total += qty;
            else 
                total -= qty;
        }
    }
    return total;
}

       

        // ---------------- HISTORY ----------------
        static void ShowHistory()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("No history.");
                return;
            }

            foreach (string line in File.ReadAllLines(filePath))
            {
                Console.WriteLine(line);
            }
        }

        // ---------------- STATISTICS ----------------
        static void ShowStatistics()
        {
            int added = 0;
            int borrowed = 0;
            int operations = 0;

            if (!File.Exists(filePath))
            {
                Console.WriteLine("No data.");
                return;
            }

            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] p = line.Split('|');
                int qty = int.Parse(p[2]);

                if (p[4] == "ADD") added += qty;
                else borrowed += qty;

                operations++;
            }

            Console.WriteLine($"Added: {added}");
            Console.WriteLine($"Borrowed: {borrowed}");
            Console.WriteLine($"Operations: {operations}");

            if (added > borrowed)
                Console.WriteLine("Library closed month with growth");
            else if (borrowed > added)
                Console.WriteLine("Library closed month with decrease");
            else
                Console.WriteLine("No changes");
        }
    }
}
