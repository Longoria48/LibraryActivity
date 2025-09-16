using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryActivity
{
    internal class Book
    {
        private string title;
        private string author;
        private string genre;
        private bool goodCondition;
        private bool isCheckedOut;
        
        public Book()
        {
            //Default attribute values
            title = "Unknown Title";
            author = "Unknown Auther";
            genre = "Unspecified Genre";
            goodCondition = true;
            isCheckedOut = false;
        }
        public Book(string curTitle, string curAuthor, string CurGenre, bool curCondition, bool curIsCheckedOut)
        {
            //Setting attributes to user provided values
            title = curTitle;
            author = curAuthor;
            genre = CurGenre;
            goodCondition = curCondition;
            isCheckedOut = curIsCheckedOut;
        }

        //Getters and Setters
        public string Title
        {
            //Return title of book
            get { return title; }
        }
        public string Author
        {
            //Return author of book
            get { return author; }
        }
        public string Genre
        {
            //Return genre of book
            get { return genre; }
        }

        public bool GoodCondition
        {
            //Return and set condition of book
            get { return goodCondition; }
            set { goodCondition = value; }
        }
        public bool IsCheckedOut
        {
            //Return and set condition of book
            get { return isCheckedOut; }
            set { isCheckedOut = value; }
        }
    }
}
