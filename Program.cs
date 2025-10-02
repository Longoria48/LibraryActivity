namespace LibraryActivity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book0 = new Book();
            Book book1 = new Book("The Great Gatsby", "F. Scott Fitzgerald", "Fiction", true, false);

            Console.WriteLine("Book0 " + book0.Title);
           // book.Title = "New Title"; // This line will cause a compile-time error because Title has no setter
            Console.WriteLine("Book1 checked out? " + book1.IsCheckedOut);
            book1.IsCheckedOut = true;
            Console.WriteLine("Is Book1 checked out? " + book1.IsCheckedOut);

            //First Inheritance Example
            CoverType book2 = new CoverType();
            book2.hardCover = true;
            book2.IsCheckedOut = true;
            Console.WriteLine("Is book2 a hardcover? "+book2.hardCover);
            CoverType bannedBook = new CoverType();
            bannedBook.hardCover = false;
            bannedBook.IsCheckedOut = true;
            bannedBook.GoodCondition = false;

            //2nd Inheritance Example
            EBook eBook = new EBook();
            Console.WriteLine(eBook.Title);
            eBook.AudioLength = 2;
            eBook.NarratorName = "Curious George";
            eBook.NarratorGender = "Female";
            Console.WriteLine("Ebook Audio Length: "+eBook.AudioLength+ "\nNarrator Name: "+eBook.NarratorName + "\nNarrator Name: "+eBook.NarratorGender);

            //3rd Inheritance Example
            Magazine magazine = new Magazine();
            Console.WriteLine("Magazine Title: "+magazine.Title);
            //Magazine.AudioLength = 4;         //Throws error bc its not an audioBook
            magazine.issueNumber = 5;
            Console.WriteLine("Original Magazine Month Issue: "+magazine.monthIssue);
            magazine.monthIssue = "April";
            Console.WriteLine("Updated Magazine Month Issue: " + magazine.monthIssue);
            magazine.IsCheckedOut = true;

            Console.WriteLine("Magazine Issue Number: "+magazine.issueNumber + "\nIs Magazine Checked Out? "+magazine.IsCheckedOut);
            magazine.DisplayInfo();

        }
    }
}
