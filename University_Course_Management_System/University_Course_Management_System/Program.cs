using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Management_System
{
    class Book
    {
        private string title;
        private string author;
        private int yearPublished;
        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public string Author
        {
            get { return author; }
            set { author = value; }
        }
        public int YearPublished
        {
            get { return yearPublished; }
            set { yearPublished = value; }
        }
        public Book(string title,string author,int yearPublished)
        {
            Title = title;
            Author = author;
            YearPublished = yearPublished;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine("==Show Book Information==");
            Console.WriteLine($"Book title:{title}\nAuthor:{author}\nPublished Year:{yearPublished}");
            Description();
        }
        public void Description()
        {
            Console.WriteLine();
        }
    }
    class Fiction:Book
    {
        private string genre;
        public string Genre
        {
            get { return genre; }
            set { genre = value; }
        }
        public Fiction(string title, string author, int yearPublished,string genre):base(title,author,yearPublished)
        {
            Genre = genre;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Conosle.WriteLine()
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
