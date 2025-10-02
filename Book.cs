using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryActivity
{
    internal class Book
    {
        protected string title;
        protected string author;
        protected string genre;
        protected bool goodCondition;
        protected bool isCheckedOut;
        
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
        #region GettersSetters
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
        #endregion
    }

    //Derived class (child)
    class CoverType : Book
    {
        public bool hardCover = false; //New attribute: hard cover or paperback
    }

    //Derived class
    class EBook : Book 
    {
        protected int audioLength = 3; //New attribute: length of audio book in hours
        public string NarratorGender = "Male";
        public string NarratorName = "John";

        public int AudioLength
        {
            get { return audioLength; }
            set { audioLength = value; }
        }
    }

    class Magazine : Book
    {
        public int issueNumber = 1; //New attribute: issue number of magazine
        public string monthIssue = "December"; //New attribute: month of magazine issue
        public string publisher = "Unknown Publisher"; //New attribute: publisher of magazine

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {title}, Issue Number: {issueNumber}, Month: {monthIssue}, Publisher: {publisher}");
        }
    }
}
