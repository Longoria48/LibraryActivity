namespace LibraryActivity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", "Fiction", true, false);

            Console.WriteLine("OGBook " + book.Title);
           // book.Title = "New Title"; // This line will cause a compile-time error because Title has no setter
            Console.WriteLine("Book1 checked out? " + book1.IsCheckedOut);
            book1.IsCheckedOut = true;
            Console.WriteLine("Is Book1 checked out? " + book1.IsCheckedOut);
        }
    }
}
